' ============================================================================
'  Transaksi.Input.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 8)
'  Isi : logika tab Input (partial class Transaksi): muat master data, pilih
'        pelanggan/layanan, hitung ringkasan & pembayaran, preview bahan,
'        validasi + simpan nota. TANPA membangun kontrol (lihat Transaksi.UI.vb).
'  Butuh : Transaksi.vb (titik sambung, Px, TampilkanToast, JalankanAman, IdKasir),
'          Transaksi.UI.vb (kontrol + pembantu), TrxModels.vb, TrxHelper.vb,
'          TrxRepository.vb, TrxRepository.Tulis.vb.
'  Catatan desain (lihat HANDOFF.md):
'    - K4  : Decimal untuk uang & qty.   - K11 : toast; MessageBox hanya konfirmasi.
'    - K17 : tanpa "Subtotal".           - P3  : total hanya dari TrxHelper.HitungTotal.
'    - P4  : Express hanya bila layanan mendukung.   - A5 : stok kurang -> konfirmasi.
'    - A23 : total 0 = lunas.            - Jebakan 7 : flag _sedangMengisi mencegah event berantai.
'    - Hanya teks ASCII di berkas ini; simbol khusus lewat ChrW.
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms

Partial Class Transaksi

    Private Const SkemaLunas As String = "LUNAS"
    Private Const SkemaDp As String = "DP"
    Private Const SkemaNanti As String = "NANTI"
    Private Const IdLayananBawaan As Integer = 2        ' Cuci + Setrika (HANDOFF 6.2)
    Private Const PanjangHpMaksWa As Integer = 20       ' sama dengan TrxRepositoryTulis.PanjangHpMaks

    ' --- Data & pilihan saat ini ---
    Private _customers As New List(Of CustomerItem)()
    Private _layananList As New List(Of LayananItem)()
    Private _layananTerpilih As LayananItem = Nothing
    Private _pelangganTerpilih As CustomerItem = Nothing
    Private _resep As New List(Of BahanResep)()

    ' --- Keadaan form ---
    Private _skema As String = SkemaLunas
    Private _metode As String = TrxKonstanta.MetodeTunai
    Private _express As Boolean = False
    Private _nominalOtomatis As Boolean = True          ' True = nominal diatur sistem (uang pas / DP bawaan)
    Private _totalKini As Decimal = 0D
    Private _stokKurang As Boolean = False
    Private _bahanKunci As String = Nothing             ' qty terakhir untuk tile bahan (hindari bangun ulang tiap ketikan)

    ' --- Pengaman ---
    Private _sedangMengisi As Boolean = False
    Private _sedangMemperbarui As Boolean = False
    Private _sedangMenyimpan As Boolean = False
    Private _tmrFilter As System.Windows.Forms.Timer = Nothing

    ' ================================================================== Titik sambung baru (implementasi di unit lain)

    ''' <summary>Unit 9: tampilkan dialog pelanggan baru; sukses -> panggil SetelahPelangganBaru.</summary>
    Partial Private Sub BukaDialogPelangganBaru()
    End Sub

    ''' <summary>Unit 10: tampilkan dialog struk 2 langkah. cetakOtomatis=True memicu cetak setelah dialog tampil.</summary>
    Partial Private Sub TampilkanStruk(noNota As String, cetakOtomatis As Boolean)
    End Sub

    ''' <summary>Unit 11: muat ulang daftar nota (dipanggil dari MuatUlangData dan setelah simpan).</summary>
    Partial Private Sub MuatUlangDaftar()
    End Sub

    ' ================================================================== Titik sambung (Unit 6) - implementasi

    ''' <summary>Muat ulang master data (layanan, pelanggan) dengan mempertahankan pilihan; lalu daftar (Unit 11).</summary>
    Private Sub MuatUlangData()
        Try
            Dim idLay As Integer = If(_layananTerpilih Is Nothing, 0, _layananTerpilih.IdLayanan)
            Dim idCust As Integer = If(_pelangganTerpilih Is Nothing, 0, _pelangganTerpilih.IdCust)
            _layananList = TrxRepository.GetLayananAktif()
            BangunKartuLayananData(idLay)
            MuatPelanggan(idCust, False)
        Catch ex As Exception
            TampilkanToast(ex.Message, True)
        End Try

        JalankanAman(Sub() MuatUlangDaftar())
    End Sub

    ''' <summary>Kosongkan form Input (F2, tombol Reset, kasir berganti, setelah simpan).</summary>
    Private Sub ResetFormInput()
        _sedangMengisi = True
        Try
            txtFilterPelanggan.Text = ""
            txtDiskon.Nilai = 0D
            txtCatatan.Text = ""
            nudQty.Minimum = 0.5D
            nudQty.Value = 3D
            _express = False
            btnExpress.Terpilih = False
            _nominalOtomatis = True
            AturSkemaMetode(SkemaLunas, TrxKonstanta.MetodeTunai)
        Finally
            _sedangMengisi = False
        End Try

        JalankanAman(Sub() MuatPelanggan(0, False))

        Dim bawaan As LayananItem = _layananList.FirstOrDefault(Function(l) l.IdLayanan = IdLayananBawaan)
        If bawaan Is Nothing AndAlso _layananList.Count > 0 Then bawaan = _layananList(0)
        PilihLayanan(bawaan)

        PerbaruiNoNota()
        PerbaruiWaktu()
    End Sub

    ''' <summary>Beri fokus ke kotak filter pelanggan (setelah F2).</summary>
    Private Sub FokusAwalInput()
        txtFilterPelanggan.Focus()
        txtFilterPelanggan.SelectAll()
    End Sub

    ''' <summary>Dipanggil tiap tab Input ditampilkan: segarkan nomor nota, waktu, dan stok bahan.</summary>
    Private Sub SaatTabInputDibuka()
        PerbaruiNoNota()
        PerbaruiWaktu()
        If _layananTerpilih IsNot Nothing Then
            MuatResep()
            PerbaruiRingkasan()
        End If
    End Sub

    ''' <summary>Dipanggil Unit 9 setelah pelanggan baru tersimpan: pilih langsung pelanggan itu.</summary>
    Friend Sub SetelahPelangganBaru(idCust As Integer, nama As String)
        _sedangMengisi = True
        Try
            txtFilterPelanggan.Text = ""
        Finally
            _sedangMengisi = False
        End Try
        JalankanAman(Sub() MuatPelanggan(idCust, False))
        TampilkanToast("Pelanggan """ & nama & """ berhasil ditambahkan dan dipilih.")
    End Sub

    ' ================================================================== Pelanggan

    Private Function UiInputSiap() As Boolean
        Return kartuRingkasan IsNot Nothing AndAlso btnSimpanCetak IsNot Nothing
    End Function

    Private Sub MuatPelanggan(idPilih As Integer, autoPilihPertama As Boolean)
        Dim kata As String = txtFilterPelanggan.Text.Trim()
        Dim daftar As List(Of CustomerItem) = TrxRepository.GetCustomers(kata)

        Dim lama As Boolean = _sedangMengisi
        _sedangMengisi = True
        cboPelanggan.BeginUpdate()
        Try
            _customers = daftar
            cboPelanggan.Items.Clear()
            If daftar.Count = 0 Then
                cboPelanggan.Items.Add("-- Pelanggan tidak ditemukan --")
                cboPelanggan.SelectedIndex = 0
            Else
                cboPelanggan.Items.AddRange(daftar.ToArray())
                Dim idx As Integer = -1
                If idPilih > 0 Then idx = daftar.FindIndex(Function(c) c.IdCust = idPilih)
                If idx < 0 AndAlso autoPilihPertama AndAlso kata.Length > 0 Then idx = 0
                cboPelanggan.SelectedIndex = idx
            End If
        Finally
            cboPelanggan.EndUpdate()
            _sedangMengisi = lama
        End Try

        PelangganBerubah()
    End Sub

    Private Sub PelangganBerubah()
        _pelangganTerpilih = TryCast(cboPelanggan.SelectedItem, CustomerItem)
        Dim c As CustomerItem = _pelangganTerpilih

        If c Is Nothing Then
            TampilkanInfoPelangganKosong(True)
            SetLabelWa("Tujuan: Belum ada pelanggan dipilih", WarnaNetralLembut, WarnaTeksSekunder)
            Return
        End If

        TampilkanInfoPelangganKosong(False)
        lblInfoNama.Text = c.Nama
        lblInfoHp.Text = c.Hp
        lblInfoAlamat.Text = If(String.IsNullOrWhiteSpace(c.Alamat), "Alamat belum diisi", c.Alamat)

        Dim nomor As String = TrxHelper.FormatHpWa(c.Hp)
        If nomor.Length = 0 OrElse nomor.Length > PanjangHpMaksWa Then
            SetLabelWa("Tanpa No. WA", WarnaKuningLatar, WarnaKuningTeks)
        Else
            SetLabelWa("WA: " & nomor, WarnaHijauLatar, WarnaHijauTeks)
        End If
    End Sub

    Private Sub SetLabelWa(teks As String, latar As Color, warnaTeks As Color)
        lblWaTarget.Text = teks
        lblWaTarget.BackColor = latar
        lblWaTarget.ForeColor = warnaTeks
    End Sub

    Private Function PelangganPunyaWa() As Boolean
        If _pelangganTerpilih Is Nothing Then Return False
        Dim nomor As String = TrxHelper.FormatHpWa(_pelangganTerpilih.Hp)
        Return nomor.Length > 0 AndAlso nomor.Length <= PanjangHpMaksWa
    End Function

    Private Sub txtFilterPelanggan_TextChanged(sender As Object, e As EventArgs) Handles txtFilterPelanggan.TextChanged
        If _sedangMengisi Then Return
        If _tmrFilter Is Nothing Then
            _tmrFilter = New System.Windows.Forms.Timer()
            _tmrFilter.Interval = 250
            AddHandler _tmrFilter.Tick, AddressOf TmrFilter_Tick
        End If
        _tmrFilter.Stop()
        _tmrFilter.Start()
    End Sub

    Private Sub TmrFilter_Tick(sender As Object, e As EventArgs)
        _tmrFilter.Stop()
        Dim idKini As Integer = If(_pelangganTerpilih Is Nothing, 0, _pelangganTerpilih.IdCust)
        JalankanAman(Sub() MuatPelanggan(idKini, True))
    End Sub

    Private Sub cboPelanggan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPelanggan.SelectedIndexChanged
        If _sedangMengisi Then Return
        PelangganBerubah()
    End Sub

    Private Sub lnkPelangganBaru_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkPelangganBaru.LinkClicked
        BukaDialogPelangganBaru()
    End Sub

    ' ================================================================== Layanan

    Private Sub BangunKartuLayananData(idPilih As Integer)
        pnlGridLayanan.SuspendLayout()
        Dim lama As New List(Of Control)()
        For Each c As Control In pnlGridLayanan.Controls
            lama.Add(c)
        Next
        pnlGridLayanan.Controls.Clear()
        For Each c As Control In lama
            c.Dispose()
        Next

        Dim pilih As LayananItem = Nothing
        For Each lay As LayananItem In _layananList
            Dim k As TrxKartuLayananUi = BuatKartuLayanan(lay.NamaLayanan, "", "")
            k.Tag = lay
            AddHandler k.Dipilih, AddressOf KartuLayanan_Dipilih
            pnlGridLayanan.Controls.Add(k)
            If lay.IdLayanan = idPilih Then pilih = lay
        Next
        pnlGridLayanan.ResumeLayout(False)

        If pilih Is Nothing Then pilih = _layananList.FirstOrDefault(Function(l) l.IdLayanan = IdLayananBawaan)
        If pilih Is Nothing AndAlso _layananList.Count > 0 Then pilih = _layananList(0)

        PerbaruiTeksKartuLayanan()
        PilihLayanan(pilih)
    End Sub

    Private Sub KartuLayanan_Dipilih(sender As Object, e As EventArgs)
        Dim k As TrxKartuLayananUi = TryCast(sender, TrxKartuLayananUi)
        If k Is Nothing Then Return
        PilihLayanan(TryCast(k.Tag, LayananItem))
    End Sub

    Private Sub PilihLayanan(lay As LayananItem)
        _layananTerpilih = lay

        For Each c As Control In pnlGridLayanan.Controls
            Dim k As TrxKartuLayananUi = TryCast(c, TrxKartuLayananUi)
            If k IsNot Nothing Then k.Terpilih = (k.Tag Is lay)
        Next

        If lay IsNot Nothing Then
            If _express AndAlso Not lay.BisaExpress() Then
                _express = False
                btnExpress.Terpilih = False
                TampilkanToast("Layanan " & lay.NamaLayanan & " tidak mendukung Express; mode Express dimatikan.")
            End If
            TerapkanUnitQty(lay)
            JalankanAman(Sub() MuatResep())
        Else
            _resep = New List(Of BahanResep)()
        End If

        PerbaruiRingkasan()
    End Sub

    ' Satuan layanan menentukan aturan qty (6.2): pcs = bulat min 1; kg = langkah 0,5 min 0,5.
    Private Sub TerapkanUnitQty(lay As LayananItem)
        Dim lama As Boolean = _sedangMengisi
        _sedangMengisi = True
        Try
            If lay.IsPcs Then
                nudQty.Minimum = 1D
                If nudQty.Value <> Math.Truncate(nudQty.Value) Then nudQty.Value = 1D
                nudQty.DecimalPlaces = 0
                nudQty.Increment = 1D
            Else
                nudQty.Minimum = 0.5D
                nudQty.DecimalPlaces = 1
                nudQty.Increment = 0.5D
            End If
            lblQtyJudul.Text = "Kuantitas (" & lay.Unit & ") *"
        Finally
            _sedangMengisi = lama
        End Try
    End Sub

    Private Sub PerbaruiTeksKartuLayanan()
        For Each c As Control In pnlGridLayanan.Controls
            Dim k As TrxKartuLayananUi = TryCast(c, TrxKartuLayananUi)
            If k Is Nothing Then Continue For
            Dim lay As LayananItem = TryCast(k.Tag, LayananItem)
            If lay Is Nothing Then Continue For
            Dim exp As Boolean = _express AndAlso lay.BisaExpress()
            k.TeksHarga = TrxHelper.FormatRupiah(lay.HargaEfektif(exp)) & " / " & lay.Unit
            k.TeksInfo = lay.Unit & "  |  " & TeksHari(lay.HariEfektif(exp))
        Next
    End Sub

    Private Function TeksHari(hari As Integer) As String
        If hari <= 0 Then Return "Hari ini"
        Return hari.ToString(CultureInfo.InvariantCulture) & " hari"
    End Function

    Private Sub btnExpress_Click(sender As Object, e As EventArgs) Handles btnExpress.Click
        If _layananTerpilih Is Nothing Then Return
        If Not _express AndAlso Not _layananTerpilih.BisaExpress() Then
            TampilkanToast("Layanan " & _layananTerpilih.NamaLayanan & " tidak mendukung Express.", True)
            Return
        End If
        _express = Not _express
        btnExpress.Terpilih = _express
        PerbaruiRingkasan()
    End Sub

    ' ================================================================== Qty, diskon, catatan

    Private Function LangkahQty() As Decimal
        If _layananTerpilih IsNot Nothing AndAlso _layananTerpilih.IsPcs Then Return 1D
        Return 0.5D
    End Function

    Private Sub UbahQty(selisih As Decimal)
        Dim baru As Decimal = nudQty.Value + selisih
        nudQty.Value = Math.Min(nudQty.Maximum, Math.Max(nudQty.Minimum, baru))
    End Sub

    Private Sub btnQtyKurangSetengah_Click(sender As Object, e As EventArgs) Handles btnQtyKurangSetengah.Click
        UbahQty(-LangkahQty())
    End Sub

    Private Sub btnQtyTambahSetengah_Click(sender As Object, e As EventArgs) Handles btnQtyTambahSetengah.Click
        UbahQty(LangkahQty())
    End Sub

    Private Sub btnQtyTambahSatu_Click(sender As Object, e As EventArgs) Handles btnQtyTambahSatu.Click
        UbahQty(1D)
    End Sub

    Private Sub nudQty_ValueChanged(sender As Object, e As EventArgs) Handles nudQty.ValueChanged
        If _sedangMengisi OrElse Not UiInputSiap() Then Return
        PerbaruiRingkasan()
    End Sub

    Private Sub txtDiskon_NilaiBerubah(sender As Object, e As EventArgs) Handles txtDiskon.NilaiBerubah
        If _sedangMengisi OrElse Not UiInputSiap() Then Return
        PerbaruiRingkasan()
    End Sub

    Private Sub TambahCatatan(teks As String)
        Dim sekarang As String = txtCatatan.Text.Trim()
        If sekarang.IndexOf(teks, StringComparison.OrdinalIgnoreCase) >= 0 Then Return
        txtCatatan.Text = If(sekarang.Length = 0, teks, sekarang & ", " & teks)
    End Sub

    Private Sub btnChipPutih_Click(sender As Object, e As EventArgs) Handles btnChipPutih.Click
        TambahCatatan("Pisahkan baju putih")
    End Sub

    Private Sub btnChipPewangi_Click(sender As Object, e As EventArgs) Handles btnChipPewangi.Click
        TambahCatatan("Jangan pakai pewangi menyengat")
    End Sub

    Private Sub btnChipPelunasan_Click(sender As Object, e As EventArgs) Handles btnChipPelunasan.Click
        TambahCatatan("Pelunasan saat pengambilan")
    End Sub

    Private Sub btnResetForm_Click(sender As Object, e As EventArgs) Handles btnResetForm.Click
        JalankanAman(Sub() ResetFormInput())
        JalankanAman(Sub() FokusAwalInput())
    End Sub

    ' ================================================================== Skema, metode, nominal

    Private Sub AturSkemaMetode(skema As String, metode As String)
        _skema = skema
        _metode = metode
        btnSkemaLunas.Terpilih = (skema = SkemaLunas)
        btnSkemaDp.Terpilih = (skema = SkemaDp)
        btnSkemaNanti.Terpilih = (skema = SkemaNanti)
        btnMetodeTunai.Terpilih = (metode = TrxKonstanta.MetodeTunai)
        btnMetodeQris.Terpilih = (metode = TrxKonstanta.MetodeQris)
        btnMetodeTransfer.Terpilih = (metode = TrxKonstanta.MetodeTransfer)
    End Sub

    Private Sub PilihSkema(skema As String)
        AturSkemaMetode(skema, _metode)
        _nominalOtomatis = True
        PerbaruiRingkasan()
    End Sub

    Private Sub PilihMetode(metode As String)
        AturSkemaMetode(_skema, metode)
        If metode <> TrxKonstanta.MetodeTunai Then _nominalOtomatis = True
        PerbaruiRingkasan()
    End Sub

    Private Sub btnSkemaLunas_Click(sender As Object, e As EventArgs) Handles btnSkemaLunas.Click
        PilihSkema(SkemaLunas)
    End Sub

    Private Sub btnSkemaDp_Click(sender As Object, e As EventArgs) Handles btnSkemaDp.Click
        PilihSkema(SkemaDp)
    End Sub

    Private Sub btnSkemaNanti_Click(sender As Object, e As EventArgs) Handles btnSkemaNanti.Click
        PilihSkema(SkemaNanti)
    End Sub

    Private Sub btnMetodeTunai_Click(sender As Object, e As EventArgs) Handles btnMetodeTunai.Click
        PilihMetode(TrxKonstanta.MetodeTunai)
    End Sub

    Private Sub btnMetodeQris_Click(sender As Object, e As EventArgs) Handles btnMetodeQris.Click
        PilihMetode(TrxKonstanta.MetodeQris)
    End Sub

    Private Sub btnMetodeTransfer_Click(sender As Object, e As EventArgs) Handles btnMetodeTransfer.Click
        PilihMetode(TrxKonstanta.MetodeTransfer)
    End Sub

    Private Sub btnUangPas_Click(sender As Object, e As EventArgs) Handles btnUangPas.Click
        _nominalOtomatis = True
        PerbaruiRingkasan()
    End Sub

    Private Sub TetapkanNominalManual(nilai As Decimal)
        _nominalOtomatis = False
        SetNilaiAngka(txtNominal, nilai)
        NormalkanNominal()
        PerbaruiStatusBayar()
    End Sub

    Private Sub btnPecah20_Click(sender As Object, e As EventArgs) Handles btnPecah20.Click
        TetapkanNominalManual(20000D)
    End Sub

    Private Sub btnPecah50_Click(sender As Object, e As EventArgs) Handles btnPecah50.Click
        TetapkanNominalManual(50000D)
    End Sub

    Private Sub btnPecah100_Click(sender As Object, e As EventArgs) Handles btnPecah100.Click
        TetapkanNominalManual(100000D)
    End Sub

    ' Tiap ketikan: hanya perbarui status (jangan menormalkan, kasir masih mengetik).
    Private Sub txtNominal_NilaiBerubah(sender As Object, e As EventArgs) Handles txtNominal.NilaiBerubah
        If _sedangMengisi OrElse Not UiInputSiap() Then Return
        _nominalOtomatis = False
        PerbaruiStatusBayar()
    End Sub

    ' Saat selesai mengetik (fokus pindah / Enter): terapkan aturan nominal (6.2).
    Private Sub txtNominal_NilaiDikonfirmasi(sender As Object, e As EventArgs) Handles txtNominal.NilaiDikonfirmasi
        If _sedangMengisi OrElse Not UiInputSiap() Then Return
        NormalkanNominal()
        PerbaruiStatusBayar()
    End Sub

    ' Aturan 6.2: Lunas + tunai -> nominal < total dinaikkan ke total; non-tunai -> nominal <= total.
    Private Sub NormalkanNominal()
        Dim nilai As Decimal = txtNominal.Nilai
        Dim baru As Decimal = nilai
        If _skema = SkemaLunas AndAlso nilai < _totalKini Then baru = _totalKini
        If _metode <> TrxKonstanta.MetodeTunai AndAlso baru > _totalKini Then baru = _totalKini
        If baru <> nilai Then SetNilaiAngka(txtNominal, baru)
    End Sub

    ' Mengisi kotak angka tanpa memicu handler (flag disimpan/dipulihkan agar aman bersarang).
    Private Sub SetNilaiAngka(kotak As TrxKotakAngka, nilai As Decimal)
        Dim lama As Boolean = _sedangMengisi
        _sedangMengisi = True
        Try
            kotak.Nilai = nilai
        Finally
            _sedangMengisi = lama
        End Try
    End Sub

    ' DP bawaan (P8): setengah total dibulatkan ke 1.000, tidak melebihi total.
    Private Function DpBawaan(total As Decimal) As Decimal
        Dim setengah As Decimal = Math.Round(total / 2D / 1000D, 0, MidpointRounding.AwayFromZero) * 1000D
        Return Math.Min(total, setengah)
    End Function

    Private Function NominalEfektif() As Decimal
        If _skema = SkemaNanti Then Return 0D
        Return txtNominal.Nilai
    End Function

    ' ================================================================== Ringkasan (satu-satunya tempat hitung tampilan)

    Private Sub PerbaruiRingkasan()
        If Not UiInputSiap() OrElse _sedangMemperbarui Then Return
        _sedangMemperbarui = True
        Try
            Dim lay As LayananItem = _layananTerpilih
            If lay Is Nothing Then
                lblSumLayanan.Text = "-"
                lblSumHargaQty.Text = "-"
                lblSumDiskon.Text = "- Rp 0"
                lblSumTotal.Text = TrxHelper.FormatRupiah(0D)
                lblEstimasiTanggal.Text = "-"
                lblEstimasiDurasi.Text = "-"
                _totalKini = 0D
                BersihkanTileBahan()
                _bahanKunci = Nothing
                Return
            End If

            Dim exp As Boolean = _express AndAlso lay.BisaExpress()
            Dim qty As Decimal = nudQty.Value
            Dim harga As Decimal = lay.HargaEfektif(exp)
            Dim diskon As Decimal = txtDiskon.Nilai
            Dim total As Decimal = TrxHelper.HitungTotal(qty, harga, diskon)
            _totalKini = total

            lblSumLayanan.Text = lay.NamaLayanan & " (" & If(exp, "Express", "Reguler") & ")"
            lblSumHargaQty.Text = TrxHelper.FormatRupiah(harga) & " " & ChrW(215) & " " &
                                  TrxHelper.FormatQty(qty) & " " & lay.Unit
            lblSumDiskon.Text = "- " & TrxHelper.FormatRupiah(diskon)
            lblSumTotal.Text = TrxHelper.FormatRupiah(total)

            Dim hari As Integer = lay.HariEfektif(exp)
            lblEstimasiTanggal.Text = TrxHelper.FormatEstimasiPendek(TrxHelper.HitungEstimasi(DateTime.Now, hari))
            lblEstimasiDurasi.Text = If(exp, "Express", "Reguler") & " (" &
                                     If(hari <= 0, "hari ini", hari.ToString(CultureInfo.InvariantCulture) & " hari") & ")"

            PerbaruiTeksKartuLayanan()
            AturNominal(total)
            PerbaruiStatusBayarDari(total)
            PerbaruiBahanUi(qty)
        Finally
            _sedangMemperbarui = False
        End Try
    End Sub

    Private Sub AturNominal(total As Decimal)
        Dim tunai As Boolean = (_metode = TrxKonstanta.MetodeTunai)
        Dim kunci As Boolean = (_skema = SkemaLunas AndAlso Not tunai)
        Dim tampilBox As Boolean = (_skema <> SkemaNanti)
        Dim tampilPecahan As Boolean = tampilBox AndAlso tunai

        Dim target As Decimal = txtNominal.Nilai
        Select Case _skema
            Case SkemaNanti
                target = 0D
            Case SkemaLunas
                If Not tunai OrElse _nominalOtomatis OrElse target < total Then target = total
            Case Else
                If _nominalOtomatis Then target = DpBawaan(total)
                If Not tunai AndAlso target > total Then target = total
        End Select
        SetNilaiAngka(txtNominal, target)

        txtNominal.ReadOnly = kunci
        txtNominal.BackColor = If(kunci, WarnaNetralLembut, Color.White)
        btnUangPas.Enabled = Not kunci

        If tampilBox <> _tampilBoxBayar OrElse tampilPecahan <> _tampilPecahan Then
            AturTampilanBayar(tampilBox, tampilPecahan)
        End If
    End Sub

    Private Sub PerbaruiStatusBayar()
        PerbaruiStatusBayarDari(_totalKini)
    End Sub

    Private Sub PerbaruiStatusBayarDari(total As Decimal)
        Dim nominal As Decimal = NominalEfektif()
        Dim tunai As Boolean = (_metode = TrxKonstanta.MetodeTunai)

        Select Case TrxHelper.TentukanStatusBayar(total, nominal)
            Case TrxKonstanta.BayarLunas
                TerapkanWarnaKotakStatus(WarnaHijauLatar, WarnaHijauTepi, WarnaHijauTeks)
                lblStatusBayar.Text = "LUNAS"
                lblSelisihLabel.Text = "Kembalian"
                lblSelisihNilai.Text = TrxHelper.FormatRupiah(If(tunai, Math.Max(0D, nominal - total), 0D))
            Case TrxKonstanta.BayarCicilan
                TerapkanWarnaKotakStatus(WarnaKuningLatar, WarnaKuningTepi, WarnaKuningTeks)
                lblStatusBayar.Text = "CICILAN / DP"
                lblSelisihLabel.Text = "Sisa Tagihan"
                lblSelisihNilai.Text = TrxHelper.FormatRupiah(total - nominal)
            Case Else
                TerapkanWarnaKotakStatus(WarnaMerahLatar, WarnaMerahTepi, WarnaMerahTeks)
                lblStatusBayar.Text = "BELUM LUNAS"
                lblSelisihLabel.Text = "Sisa Tagihan"
                lblSelisihNilai.Text = TrxHelper.FormatRupiah(total)
        End Select
    End Sub

    ' ================================================================== Bahan

    Private Sub MuatResep()
        If _layananTerpilih Is Nothing Then
            _resep = New List(Of BahanResep)()
        Else
            _resep = TrxRepository.GetResep(_layananTerpilih.IdLayanan)
        End If
        _bahanKunci = Nothing
    End Sub

    Private Function FormatBahan(nilai As Decimal) As String
        Return nilai.ToString("0.###", CultureInfo.GetCultureInfo("id-ID"))
    End Function

    Private Sub BersihkanTileBahan()
        Dim lama As New List(Of Control)()
        For Each c As Control In pnlDaftarBahan.Controls
            lama.Add(c)
        Next
        pnlDaftarBahan.Controls.Clear()
        For Each c As Control In lama
            c.Dispose()
        Next
    End Sub

    Private Sub PerbaruiBahanUi(qty As Decimal)
        Dim kunci As String = qty.ToString(CultureInfo.InvariantCulture)
        If kunci = _bahanKunci Then Return
        _bahanKunci = kunci
        BersihkanTileBahan()

        Dim adaKurang As Boolean = False
        For Each b As BahanResep In _resep
            Dim butuh As Decimal
            If String.Equals(b.NamaBarang.Trim(), "Plastik Kemasan", StringComparison.OrdinalIgnoreCase) Then
                butuh = 1D
            Else
                butuh = Math.Round(b.QtyPerUnit * qty, 2, MidpointRounding.AwayFromZero)
            End If
            Dim kurang As Boolean = b.StokSaatIni < butuh
            If kurang Then adaKurang = True
            pnlDaftarBahan.Controls.Add(BuatTileBahan(
                b.NamaBarang,
                "Butuh: " & FormatBahan(butuh) & " " & b.Satuan,
                "Stok: " & FormatBahan(b.StokSaatIni) & " " & b.Satuan,
                kurang))
        Next
        _stokKurang = adaKurang

        If adaKurang Then
            badgeStok.Text = "Peringatan: Stok Kurang!"
            badgeStok.BackColor = WarnaMerahLatar
            badgeStok.WarnaTepi = WarnaMerahTepi
            badgeStok.ForeColor = WarnaMerahTeks
        Else
            badgeStok.Text = "Stok Mencukupi"
            badgeStok.BackColor = WarnaHijauLatar
            badgeStok.WarnaTepi = WarnaHijauLatar
            badgeStok.ForeColor = WarnaHijauTeks
        End If

        SusunUlangInput()
    End Sub

    ' ================================================================== Nomor nota & waktu

    Private Sub PerbaruiNoNota()
        Try
            lblNoNotaPreview.Text = TrxRepository.GenerateNoNotaPreview()
        Catch ex As Exception
            lblNoNotaPreview.Text = "INV-........-..."
            TampilkanToast(ex.Message, True)
        End Try
    End Sub

    Private Sub PerbaruiWaktu()
        lblWaktuTrx.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
    End Sub

    ' ================================================================== Simpan

    Private Sub btnSimpanSaja_Click(sender As Object, e As EventArgs) Handles btnSimpanSaja.Click
        SimpanNota(False)
    End Sub

    Private Sub btnSimpanCetak_Click(sender As Object, e As EventArgs) Handles btnSimpanCetak.Click
        SimpanNota(True)
    End Sub

    ' Urutan validasi mengikuti 6.2 (layanan belum dipilih disisipkan setelah qty).
    Private Function ValidasiInput(ByRef pesan As String) As Boolean
        If _pelangganTerpilih Is Nothing Then
            pesan = "Silakan pilih pelanggan terlebih dahulu!"
            Return False
        End If
        If nudQty.Value <= 0D Then
            pesan = "Kuantitas order harus lebih dari 0!"
            Return False
        End If
        If _layananTerpilih Is Nothing Then
            pesan = "Layanan belum dipilih."
            Return False
        End If

        Dim exp As Boolean = _express AndAlso _layananTerpilih.BisaExpress()
        Dim harga As Decimal = _layananTerpilih.HargaEfektif(exp)
        Dim total As Decimal = TrxHelper.HitungTotal(nudQty.Value, harga, txtDiskon.Nilai)

        If _skema = SkemaLunas AndAlso NominalEfektif() < total Then
            pesan = "Nominal uang diterima kurang dari Total Tagihan. Gunakan skema DP/Cicilan jika membayar sebagian."
            Return False
        End If
        If txtDiskon.Nilai > TrxHelper.HitungBiayaLayanan(nudQty.Value, harga) Then
            pesan = "Diskon tidak boleh melebihi biaya layanan."
            Return False
        End If
        If KasirAktif Is Nothing OrElse IdKasir <= 0 Then
            pesan = "Sesi kasir tidak ditemukan. Silakan login ulang."
            Return False
        End If
        Return True
    End Function

    Private Sub SimpanNota(cetakOtomatis As Boolean)
        If _sedangMenyimpan Then Return

        Dim pesan As String = ""
        If Not ValidasiInput(pesan) Then
            TampilkanToast(pesan, True)
            Return
        End If

        ' A5: stok kurang -> boleh lanjut setelah konfirmasi (saldo tidak dibuat negatif).
        If _stokKurang Then
            Dim jawab As DialogResult = MessageBox.Show(
                "Stok bahan tidak mencukupi untuk order ini. Saldo stok tidak akan menjadi negatif (dicatat 0)." &
                vbCrLf & vbCrLf & "Tetap simpan transaksi?",
                "Stok Kurang", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            If jawab <> DialogResult.Yes Then Return
        End If

        Dim input As New TransaksiBaruInput With {
            .IdCust = _pelangganTerpilih.IdCust,
            .IdLayanan = _layananTerpilih.IdLayanan,
            .IdUser = IdKasir,
            .Qty = nudQty.Value,
            .IsExpress = _express AndAlso _layananTerpilih.BisaExpress(),
            .Diskon = txtDiskon.Nilai,
            .Catatan = txtCatatan.Text.Trim(),
            .NominalDiterima = NominalEfektif(),
            .Metode = _metode}

        Dim adaWa As Boolean = PelangganPunyaWa()
        Dim noNota As String = ""

        _sedangMenyimpan = True
        btnSimpanSaja.Enabled = False
        btnSimpanCetak.Enabled = False
        Try
            noNota = TrxRepositoryTulis.SimpanTransaksi(input)
        Catch ex As ApplicationException
            TampilkanToast(ex.Message, True)
            Return
        Catch ex As Exception
            TampilkanToast("Gagal menyimpan nota: " & ex.Message, True)
            Return
        Finally
            _sedangMenyimpan = False
            btnSimpanSaja.Enabled = True
            btnSimpanCetak.Enabled = True
        End Try

        ' Sukses: reset form, segarkan badge & daftar, lalu dialog struk (Unit 10).
        TampilkanToast("Nota " & noNota & " tersimpan" &
                       If(adaWa, " (masuk antrean Belum Kirim WA).", "."))
        JalankanAman(Sub() ResetFormInput())
        PerbaruiBadgeWa()
        JalankanAman(Sub() MuatUlangDaftar())
        JalankanAman(Sub() TampilkanStruk(noNota, cetakOtomatis))
    End Sub

End Class