' ============================================================================
'  Transaksi.Daftar.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 11)
'  Isi : logika tab "Daftar & Manajemen Nota" (partial class Transaksi) dan
'        modul TrxDaftarTeks (teks sel tabel, pesan konfirmasi, toast, uji).
'        TIDAK membangun kontrol: semua kontrol dibuat Transaksi.UI.vb (Unit 7).
'  Butuh : Transaksi.vb (Px, TampilkanToast, PerbaruiBadgeWa, IdKasir, DiTabInput,
'          JumlahBelumWa, palet), Transaksi.UI.vb (kontrol Friend WithEvents),
'          TrxKontrolUi.vb (TrxTombol.Terpilih), TrxModels.vb, TrxHelper.vb,
'          TrxRepository.vb (GetDaftar, GetTransaksi, Filter*),
'          TrxRepository.Tulis.vb (UbahStatus, BatalkanTransaksi, TandaiWaTerkirim),
'          FormStrukNota.vb (TampilkanStruk, BukaDialogBayar), Module Sesi (KasirAktif).
'  Catatan desain (lihat HANDOFF.md):
'    - K6  : DataGridView read-only + bar aksi di bawah untuk baris terpilih.
'    - K9  : Kirim WA di tabel = buka wa.me LANGSUNG (prototipe: kirimWaManualDariTabel
'            -> eksekusiBukaWaMe) lalu tandai terkirim; TANPA dialog (A54 dikoreksi).
'    - K11 : tanpa MsgBox; toast untuk pesan, MessageBox hanya untuk konfirmasi.
'    - K16 : antrean/badge WA berasal dari transaksi_wa lewat TrxRepository.
'    - MuatUlangDaftar dilewati bila tab Input yang aktif (dimuat saat tab Daftar dibuka).
'    - Hanya teks ASCII di berkas ini; simbol khusus lewat ChrW.
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Globalization
Imports System.Reflection
Imports System.Text
Imports System.Windows.Forms

Partial Class Transaksi

    ' --- Status tab Daftar ---
    Private _filterOrder As String = TrxRepository.FilterSemua
    ''' <summary>Salinan data yang tampil; indeksnya sama dengan indeks baris dgvNota.</summary>
    Private _daftarData As New List(Of TransaksiItem)()
    Private _daftarMemuat As Boolean = False
    Private _daftarMengisi As Boolean = False
    Private _aksiBerjalan As Boolean = False
    Private _gridDaftarSiap As Boolean = False

    ' Debounce kotak cari (dibuat saat pertama dibutuhkan; PastikanTimerCari).
    Private WithEvents tmrCariDaftar As System.Windows.Forms.Timer

    ' Font lencana dibuat sekali (CellFormatting dipanggil sangat sering).
    Private ReadOnly _fontLencanaDaftar As New Font("Calibri", 9.5F, FontStyle.Bold)
    ' PROSES = ungu (HANDOFF 6.3); bukan bagian palet Transaksi.UI.vb.
    Private ReadOnly WarnaOrderProses As Color = Color.FromArgb(91, 33, 182)

    ''' <summary>Batas digit nomor WA (disamakan dengan batas di repository dan Transaksi.Input.vb, A40).</summary>
    Private Const BatasDigitWaDaftar As Integer = 20

    ' ================================================================== Titik sambung (implementasi)

    ''' <summary>Implementasi titik sambung Transaksi.vb: tab Daftar dibuka. filter "" = pertahankan filter terakhir.</summary>
    Private Sub SaatTabDaftarDibuka(filter As String)
        If Not String.IsNullOrEmpty(filter) AndAlso TrxDaftarTeks.FilterDikenal(filter) Then
            _filterOrder = filter
        End If
        TerapkanPilFilter()
        MuatUlangDaftar()
    End Sub

    ''' <summary>
    ''' Implementasi titik sambung Transaksi.Input.vb: muat ulang daftar dari DB, perbarui badge
    ''' dan teks pil "Belum Kirim WA (n)". Dilewati bila tab Input yang aktif (daftar selalu
    ''' dimuat ulang oleh SaatTabDaftarDibuka saat tab Daftar dibuka).
    ''' </summary>
    Private Sub MuatUlangDaftar()
        If dgvNota Is Nothing OrElse cboFilterBayar Is Nothing OrElse txtCariDaftar Is Nothing Then Return
        If DiTabInput Then Return
        If _daftarMemuat Then Return

        _daftarMemuat = True
        Try
            SiapkanGridDaftar()

            Dim data As List(Of TransaksiItem)
            Try
                data = TrxRepository.GetDaftar(_filterOrder, FilterBayarTerpilih(), txtCariDaftar.Text.Trim())
            Catch ex As Exception
                TampilkanToast(ex.Message, True)
                Return
            End Try

            IsiGridDaftar(data)
            PerbaruiBadgeWa()
            PerbaruiTeksPilBelumWa()
        Finally
            _daftarMemuat = False
        End Try
    End Sub

    ' ================================================================== Grid

    ' Perataan kolom angka/status; dikerjakan sekali karena kolom dibuat di Transaksi.UI.vb.
    Private Sub SiapkanGridDaftar()
        If _gridDaftarSiap Then Return
        _gridDaftarSiap = True

        AturKolomDaftar("colTotal", DataGridViewContentAlignment.MiddleRight)
        AturKolomDaftar("colBayar", DataGridViewContentAlignment.MiddleRight)
        AturKolomDaftar("colStatusBayar", DataGridViewContentAlignment.MiddleCenter)
        AturKolomDaftar("colStatusOrder", DataGridViewContentAlignment.MiddleCenter)
        AturKolomDaftar("colStatusWa", DataGridViewContentAlignment.MiddleCenter)
    End Sub

    Private Sub AturKolomDaftar(nama As String, rata As DataGridViewContentAlignment)
        Dim kol As DataGridViewColumn = dgvNota.Columns(nama)
        If kol Is Nothing Then Return

        kol.DefaultCellStyle.Alignment = rata
        kol.HeaderCell.Style.Alignment = rata
        If rata = DataGridViewContentAlignment.MiddleRight Then
            kol.HeaderCell.Style.Padding = New Padding(0, 0, Px(6), 0)
        Else
            kol.HeaderCell.Style.Padding = New Padding(0)
        End If
    End Sub

    Private Sub IsiGridDaftar(data As List(Of TransaksiItem))
        Dim terpilih As String = NoNotaTerpilih()
        Dim ofsBaris As Integer = -1
        If dgvNota.RowCount > 0 Then ofsBaris = dgvNota.FirstDisplayedScrollingRowIndex

        _daftarData = If(data Is Nothing, New List(Of TransaksiItem)(), New List(Of TransaksiItem)(data))
        Dim hariIni As DateTime = DateTime.Today

        _daftarMengisi = True
        Try
            dgvNota.SuspendLayout()
            dgvNota.Rows.Clear()

            For Each t As TransaksiItem In _daftarData
                Dim idx As Integer = dgvNota.Rows.Add(New Object() {
                    TrxDaftarTeks.TeksNota(t),
                    TrxDaftarTeks.TeksPelanggan(t),
                    TrxDaftarTeks.TeksLayanan(t),
                    TrxDaftarTeks.TeksTotal(t),
                    TrxDaftarTeks.TeksBayar(t),
                    TrxDaftarTeks.TeksStatusBayar(t),
                    TrxDaftarTeks.TeksStatusOrder(t),
                    TrxDaftarTeks.TeksStatusWa(t, hariIni)})
                dgvNota.Rows(idx).Tag = t.NoNota
            Next

            dgvNota.ResumeLayout(True)

            ' Pulihkan baris terpilih bila nota yang sama masih ada di daftar.
            Dim ditemukan As Boolean = False
            If terpilih.Length > 0 Then
                For Each r As DataGridViewRow In dgvNota.Rows
                    If TypeOf r.Tag Is String AndAlso CStr(r.Tag) = terpilih Then
                        Try
                            dgvNota.CurrentCell = r.Cells(0)
                            r.Selected = True
                            ditemukan = True
                        Catch
                            ' Gagal memilih sel (mis. grid belum tampil): biarkan tanpa pilihan.
                        End Try
                        Exit For
                    End If
                Next
            End If

            If Not ditemukan Then
                dgvNota.ClearSelection()
                Try
                    dgvNota.CurrentCell = Nothing
                Catch
                    ' Tidak berbahaya.
                End Try
            End If

            If ofsBaris >= 0 AndAlso ofsBaris < dgvNota.RowCount Then
                Try
                    dgvNota.FirstDisplayedScrollingRowIndex = ofsBaris
                Catch
                    ' Semua baris muat di layar atau indeks tidak valid: abaikan.
                End Try
            End If
        Finally
            _daftarMengisi = False
        End Try

        lblJumlahNota.Text = _daftarData.Count.ToString(CultureInfo.InvariantCulture) & " nota"
        lblDaftarKosong.Text = TrxDaftarTeks.TeksDaftarKosong(_filterOrder)
        lblDaftarKosong.Visible = (_daftarData.Count = 0)
        PerbaruiBarAksi()
    End Sub

    Private Function NotaTerpilih() As TransaksiItem
        If dgvNota Is Nothing OrElse dgvNota.SelectedRows.Count = 0 Then Return Nothing
        Dim idx As Integer = dgvNota.SelectedRows(0).Index
        If idx < 0 OrElse idx >= _daftarData.Count Then Return Nothing
        Return _daftarData(idx)
    End Function

    Private Function NoNotaTerpilih() As String
        Dim t As TransaksiItem = NotaTerpilih()
        If t Is Nothing Then Return ""
        Return t.NoNota
    End Function

    Private Sub dgvNota_SelectionChanged(sender As Object, e As EventArgs) Handles dgvNota.SelectionChanged
        If _daftarMengisi Then Return
        PerbaruiBarAksi()
    End Sub

    ' Dobel klik baris = buka nota (sama dengan tombol Nota).
    Private Sub dgvNota_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNota.CellDoubleClick
        If e.RowIndex < 0 OrElse e.RowIndex >= _daftarData.Count Then Return
        Dim noNota As String = _daftarData(e.RowIndex).NoNota
        JalankanAksiDaftar(Sub() TampilkanStruk(noNota, False))
    End Sub

    ' Warna lencana status (HANDOFF 6.3). Baris nota batal diredupkan.
    Private Sub dgvNota_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvNota.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.RowIndex >= _daftarData.Count Then Return

        Dim t As TransaksiItem = _daftarData(e.RowIndex)
        Dim warna As Color
        Dim lencana As Boolean = True

        Select Case dgvNota.Columns(e.ColumnIndex).Name
            Case "colStatusBayar"
                warna = WarnaLencanaBayar(t.StatusPembayaran)
            Case "colStatusOrder"
                warna = WarnaLencanaOrder(t.Status)
            Case "colStatusWa"
                warna = WarnaLencanaWa(t)
            Case Else
                lencana = False
                warna = WarnaTeksRedup
        End Select

        If lencana Then
            e.CellStyle.ForeColor = warna
            e.CellStyle.SelectionForeColor = warna
            e.CellStyle.Font = _fontLencanaDaftar
        ElseIf t.Status = TrxKonstanta.StatusBatal Then
            e.CellStyle.ForeColor = warna
            e.CellStyle.SelectionForeColor = warna
        End If
    End Sub

    Private Function WarnaLencanaBayar(statusBayar As String) As Color
        Select Case statusBayar
            Case TrxKonstanta.BayarLunas
                Return WarnaHijauTeks
            Case TrxKonstanta.BayarCicilan
                Return WarnaKuningTeks
            Case Else
                Return WarnaMerahTeks
        End Select
    End Function

    Private Function WarnaLencanaOrder(status As String) As Color
        Select Case status
            Case TrxKonstanta.StatusProses
                Return WarnaOrderProses
            Case TrxKonstanta.StatusSelesai
                Return WarnaBiruTeks
            Case TrxKonstanta.StatusDiambil
                Return WarnaHijauTeks
            Case Else
                Return WarnaMerahTeks
        End Select
    End Function

    Private Function WarnaLencanaWa(t As TransaksiItem) As Color
        If t.StatusWa = TrxKonstanta.WaBelum Then
            If t.Status = TrxKonstanta.StatusBatal Then Return WarnaTeksRedup
            Return WarnaKuningTeks
        End If
        If t.StatusWa = TrxKonstanta.WaTerkirim Then Return WarnaHijauTeks
        Return WarnaTeksRedup
    End Function

    ' ================================================================== Filter & cari

    Private Function FilterBayarTerpilih() As String
        Select Case cboFilterBayar.SelectedIndex
            Case 1
                Return TrxKonstanta.BayarLunas
            Case 2
                Return TrxKonstanta.BayarCicilan
            Case 3
                Return TrxKonstanta.BayarBelum
            Case Else
                Return TrxRepository.FilterSemua
        End Select
    End Function

    Private Sub TerapkanPilFilter()
        btnFilterSemua.Terpilih = (_filterOrder = TrxRepository.FilterSemua)
        btnFilterBelumWa.Terpilih = (_filterOrder = TrxRepository.FilterBelumWa)
        btnFilterProses.Terpilih = (_filterOrder = TrxKonstanta.StatusProses)
        btnFilterSelesai.Terpilih = (_filterOrder = TrxKonstanta.StatusSelesai)
        btnFilterDiambil.Terpilih = (_filterOrder = TrxKonstanta.StatusDiambil)
        btnFilterBatal.Terpilih = (_filterOrder = TrxKonstanta.StatusBatal)
    End Sub

    ' Jumlah diambil dari JumlahBelumWa (sudah dihitung PerbaruiBadgeWa): tanpa query tambahan.
    Private Sub PerbaruiTeksPilBelumWa()
        btnFilterBelumWa.Text = "Belum Kirim WA (" & JumlahBelumWa.ToString(CultureInfo.InvariantCulture) & ")"
    End Sub

    Private Sub PilihFilterOrder(nilai As String)
        If _daftarMengisi Then Return
        _filterOrder = nilai
        TerapkanPilFilter()
        MuatUlangDaftar()
    End Sub

    Private Sub btnFilterSemua_Click(sender As Object, e As EventArgs) Handles btnFilterSemua.Click
        PilihFilterOrder(TrxRepository.FilterSemua)
    End Sub

    Private Sub btnFilterBelumWa_Click(sender As Object, e As EventArgs) Handles btnFilterBelumWa.Click
        PilihFilterOrder(TrxRepository.FilterBelumWa)
    End Sub

    Private Sub btnFilterProses_Click(sender As Object, e As EventArgs) Handles btnFilterProses.Click
        PilihFilterOrder(TrxKonstanta.StatusProses)
    End Sub

    Private Sub btnFilterSelesai_Click(sender As Object, e As EventArgs) Handles btnFilterSelesai.Click
        PilihFilterOrder(TrxKonstanta.StatusSelesai)
    End Sub

    Private Sub btnFilterDiambil_Click(sender As Object, e As EventArgs) Handles btnFilterDiambil.Click
        PilihFilterOrder(TrxKonstanta.StatusDiambil)
    End Sub

    Private Sub btnFilterBatal_Click(sender As Object, e As EventArgs) Handles btnFilterBatal.Click
        PilihFilterOrder(TrxKonstanta.StatusBatal)
    End Sub

    Private Sub cboFilterBayar_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterBayar.SelectedIndexChanged
        If _daftarMengisi Then Return
        MuatUlangDaftar()
    End Sub

    Private Sub PastikanTimerCari()
        If tmrCariDaftar IsNot Nothing Then Return

        Dim t As System.Windows.Forms.Timer
        If components IsNot Nothing Then
            t = New System.Windows.Forms.Timer(components)
        Else
            t = New System.Windows.Forms.Timer()
        End If
        t.Interval = 250
        tmrCariDaftar = t
    End Sub

    Private Sub txtCariDaftar_TextChanged(sender As Object, e As EventArgs) Handles txtCariDaftar.TextChanged
        PastikanTimerCari()
        tmrCariDaftar.Stop()
        tmrCariDaftar.Start()
    End Sub

    Private Sub txtCariDaftar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCariDaftar.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.Handled = True
        e.SuppressKeyPress = True
        If tmrCariDaftar IsNot Nothing Then tmrCariDaftar.Stop()
        MuatUlangDaftar()
    End Sub

    Private Sub tmrCariDaftar_Tick(sender As Object, e As EventArgs) Handles tmrCariDaftar.Tick
        tmrCariDaftar.Stop()
        MuatUlangDaftar()
    End Sub

    ' ================================================================== Bar aksi

    Private Sub PerbaruiBarAksi()
        Dim t As TransaksiItem = NotaTerpilih()

        If t Is Nothing Then
            lblAksiTerpilih.Text = "Pilih satu nota pada tabel untuk menampilkan aksi."
            btnAksiNota.Enabled = False
            btnAksiKirimWa.Enabled = False
            btnAksiBayar.Enabled = False
            btnAksiSelesai.Enabled = False
            btnAksiSerahkan.Enabled = False
            btnAksiBatal.Enabled = False
            Return
        End If

        Dim aktif As Boolean = (t.Status <> TrxKonstanta.StatusBatal)
        lblAksiTerpilih.Text = "Nota terpilih: " & t.NoNota & "  -  " & t.NamaCust

        btnAksiNota.Enabled = True
        btnAksiKirimWa.Enabled = aktif AndAlso t.StatusWa = TrxKonstanta.WaBelum
        btnAksiBayar.Enabled = aktif AndAlso t.SisaBayar > 0D
        btnAksiSelesai.Enabled = (t.Status = TrxKonstanta.StatusProses)
        btnAksiSerahkan.Enabled = (t.Status = TrxKonstanta.StatusSelesai)
        btnAksiBatal.Enabled = (t.Status = TrxKonstanta.StatusProses)
    End Sub

    ' Pembungkus semua aksi: cegah klik ganda/berantai dan tampilkan kegagalan sebagai toast.
    Private Sub JalankanAksiDaftar(aksi As Action)
        If _aksiBerjalan Then Return
        _aksiBerjalan = True
        Try
            aksi()
        Catch ex As Exception
            TampilkanToast(ex.Message, True)
            MuatUlangDaftar()
        Finally
            _aksiBerjalan = False
        End Try
    End Sub

    Private Function SesiKasirAda() As Boolean
        If KasirAktif Is Nothing Then
            TampilkanToast("Sesi kasir tidak ditemukan. Silakan login ulang.", True)
            Return False
        End If
        Return True
    End Function

    ' Data segar dari DB (daftar bisa sudah basi); nota hilang -> ApplicationException.
    Private Function AmbilNotaSegar(noNota As String) As TransaksiItem
        Dim trx As TransaksiItem = TrxRepository.GetTransaksi(noNota)
        If trx Is Nothing Then
            Throw New ApplicationException("Nota " & noNota & " tidak ditemukan.")
        End If
        Return trx
    End Function

    Private Sub btnAksiNota_Click(sender As Object, e As EventArgs) Handles btnAksiNota.Click
        Dim noNota As String = NoNotaTerpilih()
        If noNota.Length = 0 Then Return
        JalankanAksiDaftar(Sub() TampilkanStruk(noNota, False))
    End Sub

    Private Sub btnAksiKirimWa_Click(sender As Object, e As EventArgs) Handles btnAksiKirimWa.Click
        Dim noNota As String = NoNotaTerpilih()
        If noNota.Length = 0 Then Return
        JalankanAksiDaftar(Sub() AksiKirimWa(noNota))
    End Sub

    Private Sub btnAksiBayar_Click(sender As Object, e As EventArgs) Handles btnAksiBayar.Click
        Dim noNota As String = NoNotaTerpilih()
        If noNota.Length = 0 Then Return
        JalankanAksiDaftar(Sub() AksiBayar(noNota))
    End Sub

    Private Sub btnAksiSelesai_Click(sender As Object, e As EventArgs) Handles btnAksiSelesai.Click
        Dim noNota As String = NoNotaTerpilih()
        If noNota.Length = 0 Then Return
        JalankanAksiDaftar(Sub() AksiSelesai(noNota))
    End Sub

    Private Sub btnAksiSerahkan_Click(sender As Object, e As EventArgs) Handles btnAksiSerahkan.Click
        Dim noNota As String = NoNotaTerpilih()
        If noNota.Length = 0 Then Return
        JalankanAksiDaftar(Sub() AksiSerahkan(noNota))
    End Sub

    Private Sub btnAksiBatal_Click(sender As Object, e As EventArgs) Handles btnAksiBatal.Click
        Dim noNota As String = NoNotaTerpilih()
        If noNota.Length = 0 Then Return
        JalankanAksiDaftar(Sub() AksiBatal(noNota))
    End Sub

    ' ------------------------------------------------------------------ Aksi: Kirim WA (langsung wa.me)

    ' Meniru prototipe (kirimWaManualDariTabel -> eksekusiBukaWaMe): buka wa.me, lalu tandai
    ' semua baris pending nota itu terkirim (K9). Browser dibuka lebih dulu; bila gagal, tidak ditandai.
    Private Sub AksiKirimWa(noNota As String)
        If Not SesiKasirAda() Then Return

        Dim trx As TransaksiItem = AmbilNotaSegar(noNota)
        If trx.Status = TrxKonstanta.StatusBatal Then
            TampilkanToast("Nota batal tidak dapat dikirim ke WhatsApp.", True)
            MuatUlangDaftar()
            Return
        End If

        Dim nomor As String = TrxHelper.FormatHpWa(trx.HpCust)
        If nomor.Length = 0 OrElse nomor.Length > BatasDigitWaDaftar Then
            TampilkanToast("Pelanggan tidak memiliki nomor HP valid.", True)
            Return
        End If

        Dim teks As String = TrxHelper.BuatPesanWa(trx, Nothing, Nothing, TrxHelper.TipePesanUntuk(trx.Status))
        Dim url As String = "https://wa.me/" & nomor & "?text=" & Uri.EscapeDataString(teks)

        Try
            Process.Start(New ProcessStartInfo(url) With {.UseShellExecute = True})
        Catch ex As Exception
            TampilkanToast("Gagal membuka WhatsApp: " & ex.Message, True)
            Return
        End Try

        If trx.StatusWa = TrxKonstanta.WaBelum Then
            Try
                TrxRepositoryTulis.TandaiWaTerkirim(noNota, IdKasir)
            Catch ex As Exception
                TampilkanToast("WhatsApp dibuka, tetapi gagal menandai terkirim: " & ex.Message, True)
                MuatUlangDaftar()
                Return
            End Try
        End If

        TampilkanToast(TrxDaftarTeks.ToastWa(trx.NamaCust, nomor))
        MuatUlangDaftar()
    End Sub

    ' ------------------------------------------------------------------ Aksi: Bayar (dialog Unit 12)

    ' Dialog pelunasan (Unit 12) mengimplementasikan Private Sub BukaDialogBayar(noNota As String)
    ' (titik sambung dideklarasikan di FormStrukNota.vb). Selama belum ada, pemanggilnya dibuang
    ' compiler, jadi keberadaan implementasi diperiksa lewat refleksi agar tombol tidak "mati diam-diam".
    Private Function PelunasanTersedia() As Boolean
        Dim m As MethodInfo = GetType(Transaksi).GetMethod("BukaDialogBayar",
                                  BindingFlags.Instance Or BindingFlags.NonPublic)
        Return m IsNot Nothing
    End Function

    Private Sub AksiBayar(noNota As String)
        If Not PelunasanTersedia() Then
            TampilkanToast("Fitur pelunasan belum tersedia.", True)
            Return
        End If

        BukaDialogBayar(noNota)
        MuatUlangDaftar()
    End Sub

    ' ------------------------------------------------------------------ Aksi: Selesai

    Private Sub AksiSelesai(noNota As String)
        If Not SesiKasirAda() Then Return

        TrxRepositoryTulis.UbahStatus(noNota, TrxKonstanta.StatusSelesai, IdKasir)

        ' Hanya menentukan kalimat toast: kegagalan membaca ulang tidak boleh membatalkan hasil.
        Dim adaAntrean As Boolean = False
        Try
            Dim trx As TransaksiItem = TrxRepository.GetTransaksi(noNota)
            adaAntrean = (trx IsNot Nothing AndAlso trx.StatusWa = TrxKonstanta.WaBelum)
        Catch
            ' Diabaikan.
        End Try

        TampilkanToast(TrxDaftarTeks.ToastSelesai(noNota, adaAntrean))
        MuatUlangDaftar()
    End Sub

    ' ------------------------------------------------------------------ Aksi: Serahkan

    Private Sub AksiSerahkan(noNota As String)
        If Not SesiKasirAda() Then Return

        Dim trx As TransaksiItem = AmbilNotaSegar(noNota)
        If trx.Status <> TrxKonstanta.StatusSelesai Then
            TampilkanToast("Nota " & noNota & " tidak lagi berstatus SELESAI. Daftar dimuat ulang.", True)
            MuatUlangDaftar()
            Return
        End If

        ' P6/A7: ada sisa tagihan -> konfirmasi (bukan blokir); bawaan tombol Tidak.
        If trx.SisaBayar > 0D Then
            Dim jawab As DialogResult = MessageBox.Show(Me, TrxDaftarTeks.PesanKonfirmasiSerahkan(trx),
                "Serahkan Cucian", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)
            If jawab <> DialogResult.Yes Then Return
        End If

        TrxRepositoryTulis.UbahStatus(noNota, TrxKonstanta.StatusDiambil, IdKasir)
        TampilkanToast(TrxDaftarTeks.ToastDiserahkan(noNota))
        MuatUlangDaftar()
    End Sub

    ' ------------------------------------------------------------------ Aksi: Batal

    Private Sub AksiBatal(noNota As String)
        If Not SesiKasirAda() Then Return

        Dim trx As TransaksiItem = AmbilNotaSegar(noNota)
        If trx.Status <> TrxKonstanta.StatusProses Then
            TampilkanToast("Nota " & noNota & " tidak lagi berstatus PROSES. Daftar dimuat ulang.", True)
            MuatUlangDaftar()
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(Me, TrxDaftarTeks.PesanKonfirmasiBatal(trx),
            "Batalkan Transaksi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2)
        If jawab <> DialogResult.Yes Then Return

        TrxRepositoryTulis.BatalkanTransaksi(noNota, IdKasir)
        TampilkanToast(TrxDaftarTeks.ToastBatal(noNota))
        MuatUlangDaftar()
    End Sub

End Class

''' <summary>
''' Teks murni untuk tab Daftar (sel tabel, konfirmasi, toast) tanpa UI/DB sehingga bisa diuji:
'''   ?TrxDaftarTeks.Jalankan()
''' </summary>
Friend Module TrxDaftarTeks

    ''' <summary>Tanda Express pada kolom Layanan (U+26A1 lewat ChrW; ganti "[EXPRESS]" bila tampil kotak).</summary>
    Public ReadOnly TandaExpress As String = ChrW(&H26A1) & " Express"

    Private Const MaksCatatanGrid As Integer = 28

    ''' <summary>True bila nilai filter order dipahami TrxRepository.GetDaftar.</summary>
    Public Function FilterDikenal(filter As String) As Boolean
        Select Case filter
            Case TrxRepository.FilterSemua, TrxRepository.FilterBelumWa,
                 TrxKonstanta.StatusProses, TrxKonstanta.StatusSelesai,
                 TrxKonstanta.StatusDiambil, TrxKonstanta.StatusBatal
                Return True
        End Select
        Return False
    End Function

    ' ------------------------------------------------------------------ Teks sel (kolom HANDOFF 6.3)

    Public Function TeksNota(t As TransaksiItem) As String
        Return t.NoNota & vbLf & t.TanggalTrx.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    End Function

    Public Function TeksPelanggan(t As TransaksiItem) As String
        Dim hp As String = If(String.IsNullOrWhiteSpace(t.HpCust), "-", t.HpCust.Trim())
        Return t.NamaCust & vbLf & hp
    End Function

    Public Function TeksLayanan(t As TransaksiItem) As String
        Dim baris1 As String = t.NamaLayanan & " (" & TrxHelper.FormatQty(t.Qty) & " " & t.UnitLayanan & ")"

        Dim bagian As New List(Of String)()
        If t.IsExpress Then bagian.Add(TandaExpress)
        If Not String.IsNullOrWhiteSpace(t.Catatan) Then
            bagian.Add("""" & PotongCatatan(t.Catatan) & """")
        End If

        If bagian.Count = 0 Then Return baris1
        Return baris1 & vbLf & String.Join(" ", bagian)
    End Function

    ''' <summary>Catatan dijadikan satu baris dan dipotong (maks. 28 karakter, akhiran "...").</summary>
    Public Function PotongCatatan(teks As String) As String
        If teks Is Nothing Then Return ""
        Dim satu As String = teks.Replace(vbCrLf, " ").Replace(vbCr, " ").Replace(vbLf, " ").Trim()
        If satu.Length <= MaksCatatanGrid Then Return satu
        Return satu.Substring(0, MaksCatatanGrid - 3).TrimEnd() & "..."
    End Function

    Public Function TeksTotal(t As TransaksiItem) As String
        Return TrxHelper.FormatRupiah(t.TotalHarga)
    End Function

    ''' <summary>"Rp terbayar" + baris "Sisa: Rp ..." bila masih ada sisa dan nota tidak batal.</summary>
    Public Function TeksBayar(t As TransaksiItem) As String
        Dim s As String = TrxHelper.FormatRupiah(t.TotalBayar)
        If t.Status <> TrxKonstanta.StatusBatal AndAlso t.SisaBayar > 0D Then
            s &= vbLf & "Sisa: " & TrxHelper.FormatRupiah(t.SisaBayar)
        End If
        Return s
    End Function

    ''' <summary>LUNAS (+ baris metode terakhir) | CICILAN | BELUM LUNAS.</summary>
    Public Function TeksStatusBayar(t As TransaksiItem) As String
        Select Case t.StatusPembayaran
            Case TrxKonstanta.BayarLunas
                Dim metode As String = TrxHelper.MetodeTerakhir(t)
                If metode.Length > 0 Then Return "LUNAS" & vbLf & metode.ToUpperInvariant()
                Return "LUNAS"
            Case TrxKonstanta.BayarCicilan
                Return "CICILAN"
            Case Else
                Return "BELUM LUNAS"
        End Select
    End Function

    Public Function TeksStatusOrder(t As TransaksiItem) As String
        Return If(t.Status, "").ToUpperInvariant()
    End Function

    ''' <summary>
    ''' Belum | Terkirim (+ jam) | Tanpa WA (K16). Nota batal yang masih punya baris pending lama
    ''' ditampilkan "-" (tidak akan pernah dikirim, B8). hariIni dipakai untuk memilih format jam.
    ''' </summary>
    Public Function TeksStatusWa(t As TransaksiItem, hariIni As DateTime) As String
        If t.StatusWa = TrxKonstanta.WaBelum Then
            If t.Status = TrxKonstanta.StatusBatal Then Return "-"
            Return "Belum"
        End If

        If t.StatusWa = TrxKonstanta.WaTerkirim Then
            If Not t.WaSentAt.HasValue Then Return "Terkirim"
            Dim w As DateTime = t.WaSentAt.Value
            Dim jam As String
            If w.Date = hariIni.Date Then
                jam = w.ToString("HH:mm", CultureInfo.InvariantCulture)
            Else
                jam = TrxHelper.FormatEstimasiPendek(w)
            End If
            Return "Terkirim" & vbLf & jam
        End If

        Return "Tanpa WA"
    End Function

    Public Function TeksDaftarKosong(filterOrder As String) As String
        If filterOrder = TrxRepository.FilterBelumWa Then
            Return "Semua nota aktif sudah dikirim ke WhatsApp pelanggan! " & ChrW(&HD83C) & ChrW(&HDF89)
        End If
        Return "Tidak ada transaksi yang sesuai dengan filter pencarian."
    End Function

    ' ------------------------------------------------------------------ Konfirmasi & toast

    ''' <summary>Konfirmasi batal (P5/A6): No. Nota + Pelanggan; peringatan uang yang harus dikembalikan manual.</summary>
    Public Function PesanKonfirmasiBatal(t As TransaksiItem) As String
        Dim s As String = "Batalkan transaksi " & t.NoNota & "?" & vbCrLf &
                          "Pelanggan: " & t.NamaCust & vbCrLf &
                          "Stok bahan akan dikembalikan."
        ' Uang yang perlu dikembalikan = yang sudah dibayar, tidak termasuk kembalian tunai.
        Dim dibayar As Decimal = Math.Min(t.TotalBayar, t.TotalHarga)
        If dibayar > 0D Then
            s &= vbCrLf & vbCrLf & "Peringatan: " & TrxHelper.FormatRupiah(dibayar) &
                 " sudah dibayar, kembalikan manual."
        End If
        Return s
    End Function

    ''' <summary>Konfirmasi serahkan dengan sisa tagihan (P6/A7).</summary>
    Public Function PesanKonfirmasiSerahkan(t As TransaksiItem) As String
        Return "Nota " & t.NoNota & " masih memiliki sisa tagihan " & TrxHelper.FormatRupiah(t.SisaBayar) & "." &
               vbCrLf & "Tetap serahkan cucian kepada pelanggan?"
    End Function

    Public Function ToastSelesai(noNota As String, adaAntrean As Boolean) As String
        If adaAntrean Then Return "Nota " & noNota & " SELESAI & masuk antrean WA Siap Diambil."
        Return "Nota " & noNota & " SELESAI."
    End Function

    Public Function ToastDiserahkan(noNota As String) As String
        Return "Nota " & noNota & " telah DISERAHKAN / DIAMBIL pelanggan."
    End Function

    Public Function ToastBatal(noNota As String) As String
        Return "Transaksi " & noNota & " dibatalkan & stok bahan dikembalikan."
    End Function

    Public Function ToastWa(nama As String, nomor As String) As String
        Return "Membuka wa.me untuk " & nama & " (" & nomor & ") & menandai WA Terkirim."
    End Function

    ' ------------------------------------------------------------------ Uji kecil

    Private Function Contoh() As TransaksiItem
        Dim t As New TransaksiItem With {
            .NoNota = "INV-20261205-001", .NamaCust = "Budi", .HpCust = "0812",
            .NamaLayanan = "Cuci + Setrika", .UnitLayanan = "kg", .Qty = 3D,
            .TotalHarga = 24000D, .TotalBayar = 10000D, .SisaBayar = 14000D,
            .TanggalTrx = New DateTime(2026, 12, 5, 5, 35, 0),
            .Status = TrxKonstanta.StatusProses,
            .StatusPembayaran = TrxKonstanta.BayarCicilan,
            .StatusWa = TrxKonstanta.WaBelum}
        t.Pembayaran.Add(New PembayaranItem With {
            .TanggalBayar = t.TanggalTrx, .Jumlah = 10000D, .Metode = TrxKonstanta.MetodeQris})
        Return t
    End Function

    ''' <summary>Uji tanpa UI/DB. Immediate Window: ?TrxDaftarTeks.Jalankan()</summary>
    Public Function Jalankan() As String
        Dim sb As New StringBuilder()
        Dim gagal As Integer = 0
        Dim hariIni As New DateTime(2026, 12, 5)

        Dim t As TransaksiItem = Contoh()

        Cek(sb, gagal, "TeksNota", TeksNota(t) = "INV-20261205-001" & vbLf & "2026-12-05 05:35")
        Cek(sb, gagal, "TeksPelanggan + HP kosong",
            TeksPelanggan(t) = "Budi" & vbLf & "0812" AndAlso
            TeksPelanggan(New TransaksiItem With {.NamaCust = "Siti", .HpCust = " "}) = "Siti" & vbLf & "-")

        Cek(sb, gagal, "TeksLayanan polos", TeksLayanan(t) = "Cuci + Setrika (3 kg)")
        Dim t2 As TransaksiItem = Contoh()
        t2.Qty = 2.5D : t2.IsExpress = True : t2.Catatan = "Lipat rapi" & vbCrLf & "pisahkan putih"
        Cek(sb, gagal, "TeksLayanan express + catatan satu baris",
            TeksLayanan(t2) = "Cuci + Setrika (2,5 kg)" & vbLf & TandaExpress & " ""Lipat rapi pisahkan putih""")

        Dim panjang As String = PotongCatatan(New String("a"c, 40))
        Cek(sb, gagal, "PotongCatatan 40 -> 28 berakhiran ...", panjang.Length = 28 AndAlso panjang.EndsWith("...", StringComparison.Ordinal))
        Cek(sb, gagal, "PotongCatatan pendek/Nothing", PotongCatatan("  ok  ") = "ok" AndAlso PotongCatatan(Nothing) = "")

        Cek(sb, gagal, "TeksTotal", TeksTotal(t) = "Rp 24.000")
        Cek(sb, gagal, "TeksBayar cicilan (ada Sisa)", TeksBayar(t) = "Rp 10.000" & vbLf & "Sisa: Rp 14.000")
        Dim t3 As TransaksiItem = Contoh()
        t3.TotalBayar = 50000D : t3.SisaBayar = 0D : t3.StatusPembayaran = TrxKonstanta.BayarLunas
        Cek(sb, gagal, "TeksBayar lunas (tanpa Sisa)", TeksBayar(t3) = "Rp 50.000")
        Dim t4 As TransaksiItem = Contoh()
        t4.Status = TrxKonstanta.StatusBatal
        Cek(sb, gagal, "TeksBayar batal (tanpa Sisa)", TeksBayar(t4) = "Rp 10.000")

        Cek(sb, gagal, "StatusBayar cicilan", TeksStatusBayar(t) = "CICILAN")
        Cek(sb, gagal, "StatusBayar lunas + metode", TeksStatusBayar(t3) = "LUNAS" & vbLf & "QRIS")
        Cek(sb, gagal, "StatusBayar belum lunas", TeksStatusBayar(New TransaksiItem()) = "BELUM LUNAS")
        Cek(sb, gagal, "StatusOrder", TeksStatusOrder(t) = "PROSES")

        Cek(sb, gagal, "StatusWa belum", TeksStatusWa(t, hariIni) = "Belum")
        Cek(sb, gagal, "StatusWa batal + pending lama -> -", TeksStatusWa(t4, hariIni) = "-")
        Cek(sb, gagal, "StatusWa tanpa_wa", TeksStatusWa(New TransaksiItem(), hariIni) = "Tanpa WA")
        Dim t5 As TransaksiItem = Contoh()
        t5.StatusWa = TrxKonstanta.WaTerkirim
        Cek(sb, gagal, "StatusWa terkirim tanpa waktu", TeksStatusWa(t5, hariIni) = "Terkirim")
        t5.WaSentAt = New DateTime(2026, 12, 5, 8, 7, 0)
        Cek(sb, gagal, "StatusWa terkirim hari ini -> jam", TeksStatusWa(t5, hariIni) = "Terkirim" & vbLf & "08:07")
        t5.WaSentAt = New DateTime(2026, 1, 2, 9, 7, 0)
        Cek(sb, gagal, "StatusWa terkirim hari lain -> tanggal", TeksStatusWa(t5, hariIni) = "Terkirim" & vbLf & "02 Jan 09:07")

        Cek(sb, gagal, "TeksDaftarKosong dua varian",
            TeksDaftarKosong(TrxRepository.FilterBelumWa).StartsWith("Semua nota aktif sudah dikirim", StringComparison.Ordinal) AndAlso
            TeksDaftarKosong(TrxRepository.FilterSemua) = "Tidak ada transaksi yang sesuai dengan filter pencarian.")
        Cek(sb, gagal, "FilterDikenal", FilterDikenal("ALL") AndAlso FilterDikenal("BELUM_WA") AndAlso FilterDikenal("batal") AndAlso Not FilterDikenal("lunas") AndAlso Not FilterDikenal(""))

        Cek(sb, gagal, "Konfirmasi batal dengan pembayaran (dibatasi total)",
            PesanKonfirmasiBatal(t3).Contains("Peringatan: Rp 24.000 sudah dibayar, kembalikan manual.") AndAlso
            PesanKonfirmasiBatal(t3).StartsWith("Batalkan transaksi INV-20261205-001?", StringComparison.Ordinal))
        Dim t6 As TransaksiItem = Contoh()
        t6.TotalBayar = 0D
        Cek(sb, gagal, "Konfirmasi batal tanpa pembayaran", Not PesanKonfirmasiBatal(t6).Contains("Peringatan"))
        Cek(sb, gagal, "Konfirmasi serahkan", PesanKonfirmasiSerahkan(t).Contains("sisa tagihan Rp 14.000."))

        Cek(sb, gagal, "Toast selesai",
            ToastSelesai("INV-X", True) = "Nota INV-X SELESAI & masuk antrean WA Siap Diambil." AndAlso
            ToastSelesai("INV-X", False) = "Nota INV-X SELESAI.")
        Cek(sb, gagal, "Toast diserahkan/batal/wa",
            ToastDiserahkan("INV-X") = "Nota INV-X telah DISERAHKAN / DIAMBIL pelanggan." AndAlso
            ToastBatal("INV-X") = "Transaksi INV-X dibatalkan & stok bahan dikembalikan." AndAlso
            ToastWa("Budi", "62812") = "Membuka wa.me untuk Budi (62812) & menandai WA Terkirim.")

        sb.AppendLine(If(gagal = 0, "SEMUA UJI LULUS", gagal & " UJI GAGAL"))
        Return sb.ToString()
    End Function

    Private Sub Cek(sb As StringBuilder, ByRef gagal As Integer, nama As String, kondisi As Boolean)
        If kondisi Then
            sb.AppendLine("OK     " & nama)
        Else
            gagal += 1
            sb.AppendLine("GAGAL  " & nama)
        End If
    End Sub

End Module
