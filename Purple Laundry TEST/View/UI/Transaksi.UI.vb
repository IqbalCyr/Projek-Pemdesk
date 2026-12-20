#Disable Warning WFO1000
' ============================================================================
'  Transaksi.UI.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 7, berkas 1 dari 2)
'  Isi : pembangun kontrol tab Input dan tab Daftar (partial class Transaksi).
'        TANPA logika bisnis dan TANPA akses DB: hanya membuat kontrol, mengatur
'        tata letak, dan menyediakan beberapa pembantu tampilan.
'        Pengisian data + handler = Unit 8 (Input) dan Unit 11 (Daftar).
'  Butuh : Transaksi.vb (Px, titik sambung, palet), TrxKontrolUi.vb, UiHelper.vb,
'          TrxModels.vb (hanya konstanta tampilan; tidak ada).
'  Catatan desain (lihat HANDOFF.md):
'    - K2  : kontrol dibangun lewat kode.
'    - A30 : semua ukuran piksel lewat Px().
'    - Tata letak tab Input dihitung manual di SusunUlangInput (bukan AutoSize/TableLayoutPanel)
'      agar hasilnya deterministik; Unit 8 memanggil SusunUlangInput setelah menambah/menghapus
'      kartu layanan atau tile bahan.
'    - Hanya teks ASCII di berkas ini; simbol khusus lewat ChrW.
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms

Partial Class Transaksi

    ' ------------------------------------------------------------------ Palet tambahan
    ' (WarnaLatar, WarnaAksen, WarnaTeks*, WarnaSwitch*, WarnaSukses, WarnaGagal, WarnaBadge* ada di Transaksi.vb)
    Friend ReadOnly WarnaTepiKartu As Color = Color.FromArgb(226, 232, 240)
    Friend ReadOnly WarnaInputTepi As Color = Color.FromArgb(203, 213, 225)
    Friend ReadOnly WarnaAksenLembut As Color = Color.FromArgb(243, 232, 247)
    Friend ReadOnly WarnaNetralLembut As Color = Color.FromArgb(248, 250, 252)
    Friend ReadOnly WarnaHijau As Color = Color.FromArgb(16, 185, 129)
    Friend ReadOnly WarnaHijauLatar As Color = Color.FromArgb(209, 250, 229)
    Friend ReadOnly WarnaHijauTepi As Color = Color.FromArgb(167, 243, 208)
    Friend ReadOnly WarnaHijauTeks As Color = Color.FromArgb(6, 95, 70)
    Friend ReadOnly WarnaKuning As Color = Color.FromArgb(245, 158, 11)
    Friend ReadOnly WarnaKuningLatar As Color = Color.FromArgb(254, 243, 199)
    Friend ReadOnly WarnaKuningTepi As Color = Color.FromArgb(252, 211, 77)
    Friend ReadOnly WarnaKuningTeks As Color = Color.FromArgb(146, 64, 14)
    Friend ReadOnly WarnaMerah As Color = Color.FromArgb(225, 29, 72)
    Friend ReadOnly WarnaMerahLatar As Color = Color.FromArgb(255, 228, 230)
    Friend ReadOnly WarnaMerahTepi As Color = Color.FromArgb(253, 164, 175)
    Friend ReadOnly WarnaMerahTeks As Color = Color.FromArgb(159, 18, 57)
    Friend ReadOnly WarnaBiru As Color = Color.FromArgb(59, 130, 246)
    Friend ReadOnly WarnaBiruLatar As Color = Color.FromArgb(219, 234, 254)
    Friend ReadOnly WarnaBiruTepi As Color = Color.FromArgb(147, 197, 253)
    Friend ReadOnly WarnaBiruTeks As Color = Color.FromArgb(30, 64, 175)

    ' ------------------------------------------------------------------ Tab Input: kartu & status tata letak
    Private kartuNota As TrxKartu
    Private kartuLayanan As TrxKartu
    Private kartuBahan As TrxKartu
    Private kartuRingkasan As TrxKartu

    Private _menyusun As Boolean = False
    Private _tampilBoxBayar As Boolean = True
    Private _tampilPecahan As Boolean = True
    Private _ofsX As Integer = 0
    Private _ofsY As Integer = 0

    ' --- Kartu 1: Nota & pelanggan ---
    Friend lblNoNotaPreview As Label
    Friend lblNoNotaInfo As Label
    Friend lblWaktuTrx As Label
    Private lblPelangganJudul As Label
    Friend WithEvents lnkPelangganBaru As LinkLabel
    Friend WithEvents txtFilterPelanggan As TextBox
    Friend WithEvents cboPelanggan As ComboBox
    Friend kotakInfoPelanggan As TrxKartu
    Friend lblInfoNama As Label
    Friend lblInfoHp As Label
    Friend lblInfoAlamat As Label
    Friend lblInfoKosong As Label

    ' --- Kartu 2: Layanan ---
    Private lblLayananJudul As Label
    Private lblLayananSub As Label
    Friend WithEvents btnExpress As TrxTombol
    ''' <summary>Host kartu layanan (TrxKartuLayananUi). Unit 8 menambah kartu lalu memanggil SusunUlangInput.</summary>
    Friend pnlGridLayanan As Panel
    Friend lblQtyJudul As Label
    Friend WithEvents btnQtyKurangSetengah As TrxTombol
    Friend WithEvents nudQty As NumericUpDown
    Friend WithEvents btnQtyTambahSetengah As TrxTombol
    Friend WithEvents btnQtyTambahSatu As TrxTombol
    Private lblDiskonJudul As Label
    ''' <summary>Diskon (Rp): hanya digit, pemisah ribuan otomatis (menggantikan NumericUpDown, sesi #14).</summary>
    Friend WithEvents txtDiskon As TrxKotakAngka
    Private kotakEstimasi As TrxKartu
    Private lblEstimasiJudul As Label
    Friend lblEstimasiTanggal As Label
    Friend lblEstimasiDurasi As Label
    Private lblCatatanJudul As Label
    Friend WithEvents txtCatatan As TextBox
    Friend WithEvents btnChipPutih As TrxTombol
    Friend WithEvents btnChipPewangi As TrxTombol
    Friend WithEvents btnChipPelunasan As TrxTombol

    ' --- Kartu 3: Pemakaian bahan ---
    Private lblBahanJudul As Label
    Private lblBahanSub As Label
    ''' <summary>Badge "Stok Mencukupi" / "Peringatan: Stok Kurang!" (isi lewat Text, BackColor, ForeColor).</summary>
    Friend badgeStok As TrxKartu
    ''' <summary>Host tile bahan (lihat BuatTileBahan). Unit 8 mengosongkan/menambah lalu memanggil SusunUlangInput.</summary>
    Friend pnlDaftarBahan As Panel

    ' --- Panel kanan: Ringkasan & pembayaran ---
    Private lblRingkasanJudul As Label
    Friend WithEvents btnResetForm As TrxTombol
    Private keySumLayanan As Label
    Friend lblSumLayanan As Label
    Private keySumHargaQty As Label
    Friend lblSumHargaQty As Label
    Private keySumDiskon As Label
    Friend lblSumDiskon As Label
    Private sepRingkasan As Panel
    Private keySumTotal As Label
    Friend lblSumTotal As Label
    Private lblSkemaJudul As Label
    Friend WithEvents btnSkemaLunas As TrxTombol
    Friend WithEvents btnSkemaDp As TrxTombol
    Friend WithEvents btnSkemaNanti As TrxTombol
    ''' <summary>Berisi metode + nominal; disembunyikan untuk skema Bayar Nanti (AturTampilanBayar).</summary>
    Friend pnlBoxBayar As Panel
    Private lblMetodeJudul As Label
    Friend WithEvents btnMetodeTunai As TrxTombol
    Friend WithEvents btnMetodeQris As TrxTombol
    Friend WithEvents btnMetodeTransfer As TrxTombol
    Private lblNominalJudul As Label
    ''' <summary>Nominal uang diterima (Rp): hanya digit, pemisah ribuan otomatis (menggantikan NumericUpDown, sesi #14).</summary>
    Friend WithEvents txtNominal As TrxKotakAngka
    Friend WithEvents btnUangPas As TrxTombol
    Friend pnlPecahan As Panel
    Friend WithEvents btnPecah20 As TrxTombol
    Friend WithEvents btnPecah50 As TrxTombol
    Friend WithEvents btnPecah100 As TrxTombol
    Friend kotakStatus As TrxKartu
    Friend lblStatusKecil As Label
    Friend lblStatusBayar As Label
    Friend lblSelisihLabel As Label
    Friend lblSelisihNilai As Label
    Private kotakPanduan As TrxKartu
    Private lblPanduanJudul As Label
    Friend lblWaTarget As Label
    Private lblPanduanTeks As Label
    Friend WithEvents btnSimpanSaja As TrxTombol
    Friend WithEvents btnSimpanCetak As TrxTombol

    ' ------------------------------------------------------------------ Tab Daftar
    Private pnlFilterDaftar As Panel
    Private flpFilterOrder As FlowLayoutPanel
    Friend WithEvents btnFilterSemua As TrxTombol
    ''' <summary>Teks tombol = "Belum Kirim WA"; Unit 11 menambahkan jumlah, mis. "Belum Kirim WA (1)".</summary>
    Friend WithEvents btnFilterBelumWa As TrxTombol
    Friend WithEvents btnFilterProses As TrxTombol
    Friend WithEvents btnFilterSelesai As TrxTombol
    Friend WithEvents btnFilterDiambil As TrxTombol
    Friend WithEvents btnFilterBatal As TrxTombol
    ''' <summary>Item (urutan = indeks): Semua Status Bayar, Lunas, Cicilan / DP, Belum Lunas.</summary>
    Friend WithEvents cboFilterBayar As ComboBox
    Friend WithEvents txtCariDaftar As TextBox
    Friend lblJumlahNota As Label
    Private pnlGridHost As TrxKartu
    ''' <summary>Kolom: colNota, colPelanggan, colLayanan, colTotal, colBayar, colStatusBayar, colStatusOrder, colStatusWa.</summary>
    Friend WithEvents dgvNota As DataGridView
    ''' <summary>Label di atas grid (Dock Fill). Tampilkan (Visible=True) untuk daftar kosong.</summary>
    Friend lblDaftarKosong As Label
    Private pnlAksiDaftar As Panel
    Private kartuAksi As TrxKartu
    Friend lblAksiTerpilih As Label
    Private flpAksi As FlowLayoutPanel
    Friend WithEvents btnAksiNota As TrxTombol
    Friend WithEvents btnAksiKirimWa As TrxTombol
    Friend WithEvents btnAksiBayar As TrxTombol
    Friend WithEvents btnAksiSelesai As TrxTombol
    Friend WithEvents btnAksiSerahkan As TrxTombol
    Friend WithEvents btnAksiBatal As TrxTombol

    ' ================================================================== Titik sambung (implementasi)

    ''' <summary>Membuat seluruh kontrol tab Input ke dalam host (= pnlInput). Dipanggil sekali di konstruktor.</summary>
    Private Sub BangunUiInput(host As Panel)
        host.SuspendLayout()
        host.AutoScroll = True
        host.AutoScrollMargin = New Size(0, Px(16))

        BangunKartuNota()
        BangunKartuLayanan()
        BangunKartuBahan()
        BangunKartuRingkasan()

        host.Controls.Add(kartuNota)
        host.Controls.Add(kartuLayanan)
        host.Controls.Add(kartuBahan)
        host.Controls.Add(kartuRingkasan)

        AddHandler host.Resize, AddressOf PnlInputUi_Resize
        host.ResumeLayout(False)

        SusunUlangInput()
    End Sub

    ''' <summary>Membuat seluruh kontrol tab Daftar ke dalam host (= pnlDaftar). Dipanggil sekali di konstruktor.</summary>
    Private Sub BangunUiDaftar(host As Panel)
        host.SuspendLayout()

        ' --- Bar filter (atas) ---
        pnlFilterDaftar = New Panel With {
            .Dock = DockStyle.Top,
            .Height = Px(88),
            .BackColor = WarnaLatar}

        flpFilterOrder = New FlowLayoutPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .BackColor = WarnaLatar,
            .Margin = New Padding(0),
            .Padding = New Padding(0)}

        btnFilterSemua = BuatPilFilter("Semua")
        btnFilterBelumWa = BuatPilFilter("Belum Kirim WA")
        btnFilterProses = BuatPilFilter("Proses")
        btnFilterSelesai = BuatPilFilter("Selesai")
        btnFilterDiambil = BuatPilFilter("Diambil")
        btnFilterBatal = BuatPilFilter("Batal")
        btnFilterSemua.Terpilih = True
        flpFilterOrder.Controls.AddRange(New Control() {
            btnFilterSemua, btnFilterBelumWa, btnFilterProses,
            btnFilterSelesai, btnFilterDiambil, btnFilterBatal})

        cboFilterBayar = BuatCombo()
        cboFilterBayar.Items.AddRange(New Object() {"Semua Status Bayar", "Lunas", "Cicilan / DP", "Belum Lunas"})
        cboFilterBayar.SelectedIndex = 0

        txtCariDaftar = BuatKotakTeks("Cari no. nota, pelanggan, HP, layanan...")
        lblJumlahNota = BuatLabel("0 nota", 10.0F, True, WarnaTeksRedup, WarnaLatar, ContentAlignment.MiddleRight)

        pnlFilterDaftar.Controls.AddRange(New Control() {flpFilterOrder, cboFilterBayar, txtCariDaftar, lblJumlahNota})
        AddHandler pnlFilterDaftar.Resize, AddressOf PnlFilterDaftarUi_Resize

        ' --- Grid (tengah) ---
        pnlGridHost = New TrxKartu With {
            .Dock = DockStyle.Fill,
            .Radius = Px(10),
            .WarnaLatarLuar = WarnaLatar,
            .Padding = New Padding(Px(2))}

        lblDaftarKosong = BuatLabel("Tidak ada transaksi yang sesuai dengan filter pencarian.",
                                    11.0F, False, WarnaTeksRedup, Color.White, ContentAlignment.MiddleCenter)
        lblDaftarKosong.AutoEllipsis = False
        lblDaftarKosong.Dock = DockStyle.Fill
        lblDaftarKosong.Visible = False

        dgvNota = BuatGridNota()

        ' Urutan Add: label dulu (indeks 0 = paling depan), grid di belakangnya.
        pnlGridHost.Controls.Add(lblDaftarKosong)
        pnlGridHost.Controls.Add(dgvNota)

        ' --- Bar aksi (bawah) ---
        pnlAksiDaftar = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = Px(76),
            .BackColor = WarnaLatar,
            .Padding = New Padding(0, Px(12), 0, 0)}

        kartuAksi = New TrxKartu With {
            .Dock = DockStyle.Fill,
            .Radius = Px(12),
            .WarnaLatarLuar = WarnaLatar}

        lblAksiTerpilih = BuatLabel("Pilih satu nota pada tabel untuk menampilkan aksi.",
                                    10.0F, False, WarnaTeksRedup, Color.White)
        lblAksiTerpilih.Dock = DockStyle.Fill
        lblAksiTerpilih.Padding = New Padding(Px(16), 0, 0, 0)

        flpAksi = New FlowLayoutPanel With {
            .Dock = DockStyle.Right,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .BackColor = Color.White,
            .Padding = New Padding(0, Px(13), Px(14), 0),
            .Margin = New Padding(0)}

        btnAksiNota = BuatTombolAksi("Nota", GayaTrxTombol.Sekunder, 76)
        btnAksiKirimWa = BuatTombolAksi("Kirim WA", GayaTrxTombol.Sekunder, 96)
        btnAksiBayar = BuatTombolAksi("Bayar", GayaTrxTombol.Sekunder, 76)
        btnAksiSelesai = BuatTombolAksi("Selesai", GayaTrxTombol.Utama, 86)
        btnAksiSerahkan = BuatTombolAksi("Serahkan", GayaTrxTombol.Utama, 96)
        btnAksiBatal = BuatTombolAksi("Batal", GayaTrxTombol.Bahaya, 76)
        flpAksi.Controls.AddRange(New Control() {
            btnAksiNota, btnAksiKirimWa, btnAksiBayar, btnAksiSelesai, btnAksiSerahkan, btnAksiBatal})

        ' Urutan Add: Fill dulu, lalu Right.
        kartuAksi.Controls.Add(lblAksiTerpilih)
        kartuAksi.Controls.Add(flpAksi)
        pnlAksiDaftar.Controls.Add(kartuAksi)

        ' Urutan Add pada host: Fill dulu, lalu Bottom, lalu Top.
        host.Controls.Add(pnlGridHost)
        host.Controls.Add(pnlAksiDaftar)
        host.Controls.Add(pnlFilterDaftar)

        host.ResumeLayout(True)
        SusunFilterDaftar()
    End Sub

    ' ================================================================== Pembantu publik (tampilan saja)

    ''' <summary>
    ''' Menyusun ulang tata letak tab Input. Panggil setelah menambah/menghapus kartu layanan
    ''' atau tile bahan, dan setelah AturTampilanBayar (sudah dipanggil otomatis di sana).
    ''' </summary>
    Friend Sub SusunUlangInput()
        If _menyusun Then Return
        If pnlInput Is Nothing OrElse kartuRingkasan Is Nothing Then Return

        _menyusun = True
        Try
            Dim putaran As Integer = 0
            Dim lebarAwal As Integer
            Do
                lebarAwal = pnlInput.ClientSize.Width
                SusunInputDenganLebar(lebarAwal)
                putaran += 1
            Loop While pnlInput.ClientSize.Width <> lebarAwal AndAlso putaran < 3
        Finally
            _menyusun = False
        End Try
    End Sub

    ''' <summary>Tampilkan/sembunyikan kotak pembayaran (Bayar Nanti = False) dan baris pecahan uang.</summary>
    Friend Sub AturTampilanBayar(boxBayar As Boolean, pecahan As Boolean)
        _tampilBoxBayar = boxBayar
        _tampilPecahan = pecahan
        pnlBoxBayar.Visible = boxBayar
        pnlPecahan.Visible = pecahan
        SusunUlangInput()
    End Sub

    ''' <summary>True = tampilkan pesan merah "Pilih pelanggan..."; False = tampilkan nama, HP, alamat.</summary>
    Friend Sub TampilkanInfoPelangganKosong(kosong As Boolean)
        lblInfoKosong.Visible = kosong
        lblInfoNama.Visible = Not kosong
        lblInfoHp.Visible = Not kosong
        lblInfoAlamat.Visible = Not kosong
    End Sub

    ''' <summary>
    ''' Mewarnai kotak status pembayaran beserta isinya sekaligus.
    ''' Contoh: LUNAS = (WarnaHijauLatar, WarnaHijauTepi, WarnaHijauTeks);
    ''' CICILAN = kuning; BELUM LUNAS = merah.
    ''' </summary>
    Friend Sub TerapkanWarnaKotakStatus(latar As Color, tepi As Color, teks As Color)
        kotakStatus.BackColor = latar
        kotakStatus.WarnaTepi = tepi
        For Each l As Label In New Label() {lblStatusKecil, lblStatusBayar, lblSelisihLabel, lblSelisihNilai}
            l.BackColor = latar
            l.ForeColor = teks
        Next
    End Sub

    ''' <summary>Membuat kartu pilihan layanan (belum ditambahkan ke pnlGridLayanan).</summary>
    Friend Function BuatKartuLayanan(nama As String, teksHarga As String, teksInfo As String) As TrxKartuLayananUi
        Dim k As New TrxKartuLayananUi()
        k.BackColor = Color.White
        k.NamaLayanan = nama
        k.TeksHarga = teksHarga
        k.TeksInfo = teksInfo
        Return k
    End Function

    ''' <summary>
    ''' Membuat satu tile bahan (nama, kebutuhan, stok). kurang=True mewarnai tile merah.
    ''' Tambahkan ke pnlDaftarBahan lalu panggil SusunUlangInput.
    ''' </summary>
    Friend Function BuatTileBahan(nama As String, teksKebutuhan As String, teksStok As String,
                                  kurang As Boolean) As Control
        Dim latar As Color = If(kurang, WarnaMerahLatar, WarnaNetralLembut)
        Dim tile As New TrxKartu With {
            .Radius = Px(10),
            .BackColor = latar,
            .WarnaTepi = If(kurang, WarnaMerahTepi, WarnaTepiKartu),
            .WarnaLatarLuar = Color.White,
            .Size = New Size(Px(160), Px(58))}

        Dim teksUtama As Color = If(kurang, WarnaMerahTeks, WarnaTeksUtama)
        Dim teksKecil As Color = If(kurang, WarnaMerahTeks, WarnaTeksSekunder)
        Dim ip As Integer = Px(10)
        Dim lebar As Integer = tile.Width - ip * 2

        Dim lNama As Label = BuatLabel(nama, 10.0F, True, teksUtama, latar)
        lNama.SetBounds(ip, Px(5), lebar, Px(18))
        Dim lButuh As Label = BuatLabel(teksKebutuhan, 9.0F, False, teksKecil, latar)
        lButuh.SetBounds(ip, Px(23), lebar, Px(16))
        Dim lStok As Label = BuatLabel(teksStok, 9.0F, False, teksKecil, latar)
        lStok.SetBounds(ip, Px(39), lebar, Px(16))
        For Each l As Label In New Label() {lNama, lButuh, lStok}
            l.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Next

        tile.Controls.AddRange(New Control() {lNama, lButuh, lStok})
        Return tile
    End Function

    ' ================================================================== Pembangun kartu Input

    Private Sub BangunKartuNota()
        kartuNota = NewKartu()

        lblNoNotaPreview = BuatLabel("INV-........-...", 10.5F, True, WarnaAksen, WarnaAksenLembut,
                                     ContentAlignment.MiddleCenter)
        lblNoNotaPreview.Font = New Font("Consolas", 10.5F, FontStyle.Bold)
        lblNoNotaInfo = BuatLabel("Auto-generate Nota", 9.0F, False, WarnaTeksRedup, Color.White)
        lblWaktuTrx = BuatLabel("0000-00-00 00:00:00", 10.0F, False, WarnaTeksSekunder, Color.White,
                                ContentAlignment.MiddleRight)

        lblPelangganJudul = BuatLabel("Pelanggan *", 10.5F, True, WarnaTeksUtama, Color.White)

        lnkPelangganBaru = New LinkLabel()
        lnkPelangganBaru.AutoSize = False
        lnkPelangganBaru.Text = "+ Pelanggan Baru"
        lnkPelangganBaru.Font = Fnt(10.0F, True)
        lnkPelangganBaru.TextAlign = ContentAlignment.MiddleRight
        lnkPelangganBaru.LinkColor = WarnaAksen
        lnkPelangganBaru.ActiveLinkColor = Color.FromArgb(108, 52, 131)
        lnkPelangganBaru.VisitedLinkColor = WarnaAksen
        lnkPelangganBaru.LinkBehavior = LinkBehavior.HoverUnderline
        lnkPelangganBaru.BackColor = Color.White
        lnkPelangganBaru.Cursor = Cursors.Hand

        txtFilterPelanggan = BuatKotakTeks("Filter nama / no. HP...")
        cboPelanggan = BuatCombo()

        kotakInfoPelanggan = NewKotak(WarnaNetralLembut, WarnaTepiKartu)
        lblInfoNama = BuatLabel("-", 11.0F, True, WarnaTeksUtama, WarnaNetralLembut)
        lblInfoHp = BuatLabel("-", 10.0F, False, WarnaTeksSekunder, WarnaNetralLembut, ContentAlignment.MiddleRight)
        lblInfoHp.Font = New Font("Consolas", 10.0F, FontStyle.Regular)
        lblInfoAlamat = BuatLabel("-", 10.0F, False, WarnaTeksSekunder, WarnaNetralLembut)
        lblInfoKosong = BuatLabel("Pilih pelanggan atau klik ""+ Pelanggan Baru"" untuk menambahkan.",
                                  10.0F, True, WarnaGagal, WarnaNetralLembut)
        lblInfoKosong.AutoEllipsis = False
        kotakInfoPelanggan.Controls.AddRange(New Control() {lblInfoNama, lblInfoHp, lblInfoAlamat, lblInfoKosong})
        TampilkanInfoPelangganKosong(True)

        kartuNota.Controls.AddRange(New Control() {
            lblNoNotaPreview, lblNoNotaInfo, lblWaktuTrx, lblPelangganJudul, lnkPelangganBaru,
            txtFilterPelanggan, cboPelanggan, kotakInfoPelanggan})
    End Sub

    Private Sub BangunKartuLayanan()
        kartuLayanan = NewKartu()

        lblLayananJudul = BuatLabel("PILIH LAYANAN CUCIAN", 10.5F, True, WarnaTeksUtama, Color.White)
        lblLayananSub = BuatLabel("Klik kartu layanan sesuai kebutuhan pelanggan", 9.5F, False,
                                  WarnaTeksRedup, Color.White)
        btnExpress = BuatTombolUi(ChrW(&H26A1) & " Mode Express", GayaTrxTombol.Toggle)

        pnlGridLayanan = New Panel With {.BackColor = Color.White}

        lblQtyJudul = BuatLabel("Kuantitas (kg) *", 10.0F, True, WarnaTeksUtama, Color.White)
        btnQtyKurangSetengah = BuatTombolUi("-0,5", GayaTrxTombol.Sekunder)
        btnQtyTambahSetengah = BuatTombolUi("+0,5", GayaTrxTombol.Sekunder)
        btnQtyTambahSatu = BuatTombolUi("+1", GayaTrxTombol.Sekunder)

        nudQty = BuatNud()
        nudQty.DecimalPlaces = 1
        nudQty.Increment = 0.5D
        nudQty.Maximum = 9999D
        nudQty.Minimum = 0.5D
        nudQty.Value = 3D

        lblDiskonJudul = BuatLabel("Diskon Promo (Rp)", 10.0F, True, WarnaTeksUtama, Color.White)
        txtDiskon = BuatKotakAngka()

        kotakEstimasi = NewKotak(WarnaBiruLatar, WarnaBiruTepi)
        lblEstimasiJudul = BuatLabel("ESTIMASI SELESAI", 8.5F, True, WarnaBiruTeks, WarnaBiruLatar)
        lblEstimasiTanggal = BuatLabel("-", 11.0F, True, WarnaBiruTeks, WarnaBiruLatar)
        lblEstimasiDurasi = BuatLabel("-", 10.0F, False, WarnaBiruTeks, WarnaBiruLatar, ContentAlignment.MiddleRight)
        kotakEstimasi.Controls.AddRange(New Control() {lblEstimasiJudul, lblEstimasiTanggal, lblEstimasiDurasi})

        lblCatatanJudul = BuatLabel("Catatan Khusus (Opsional)", 10.0F, True, WarnaTeksUtama, Color.White)
        txtCatatan = BuatKotakTeks("Contoh: Pisahkan baju putih, lipat rapi, dll...")
        txtCatatan.Multiline = True
        txtCatatan.AcceptsReturn = False
        txtCatatan.ScrollBars = ScrollBars.None
        txtCatatan.MaxLength = 255

        btnChipPutih = BuatTombolUi("+ Pisahkan baju putih", GayaTrxTombol.Lembut, 9.5F, False)
        btnChipPewangi = BuatTombolUi("+ Pewangi lembut", GayaTrxTombol.Lembut, 9.5F, False)
        btnChipPelunasan = BuatTombolUi("+ Pelunasan saat ambil", GayaTrxTombol.Lembut, 9.5F, False)

        kartuLayanan.Controls.AddRange(New Control() {
            lblLayananJudul, lblLayananSub, btnExpress, pnlGridLayanan,
            lblQtyJudul, btnQtyKurangSetengah, nudQty, btnQtyTambahSetengah, btnQtyTambahSatu,
            lblDiskonJudul, txtDiskon, kotakEstimasi,
            lblCatatanJudul, txtCatatan, btnChipPutih, btnChipPewangi, btnChipPelunasan})
    End Sub

    Private Sub BangunKartuBahan()
        kartuBahan = NewKartu()

        lblBahanJudul = BuatLabel("Kalkulasi Pemakaian Stok Bahan Otomatis", 10.5F, True, WarnaTeksUtama, Color.White)
        lblBahanSub = BuatLabel("Berdasarkan resep layanan_stok x kuantitas order", 9.5F, False,
                                WarnaTeksRedup, Color.White)

        badgeStok = New TrxKartu With {
            .Radius = Px(13),
            .BackColor = WarnaHijauLatar,
            .WarnaTepi = WarnaHijauLatar,
            .WarnaLatarLuar = Color.White,
            .ForeColor = WarnaHijauTeks,
            .Font = Fnt(9.5F, True),
            .Text = "Stok Mencukupi"}

        pnlDaftarBahan = New Panel With {.BackColor = Color.White}

        kartuBahan.Controls.AddRange(New Control() {lblBahanJudul, lblBahanSub, badgeStok, pnlDaftarBahan})
    End Sub

    Private Sub BangunKartuRingkasan()
        kartuRingkasan = NewKartu()

        lblRingkasanJudul = BuatLabel("Ringkasan & Pembayaran", 12.0F, True, WarnaTeksUtama, Color.White)
        btnResetForm = BuatTombolUi("Reset Form", GayaTrxTombol.Sekunder, 10.0F, True)

        keySumLayanan = BuatLabel("Layanan Terpilih", 10.0F, False, WarnaTeksRedup, Color.White)
        lblSumLayanan = BuatLabel("-", 10.5F, True, WarnaTeksUtama, Color.White, ContentAlignment.MiddleRight)
        keySumHargaQty = BuatLabel("Harga Satuan " & ChrW(215) & " Qty", 10.0F, False, WarnaTeksRedup, Color.White)
        lblSumHargaQty = BuatLabel("-", 10.5F, False, WarnaTeksUtama, Color.White, ContentAlignment.MiddleRight)
        keySumDiskon = BuatLabel("Diskon", 10.0F, False, WarnaTeksRedup, Color.White)
        lblSumDiskon = BuatLabel("- Rp 0", 10.5F, True, WarnaMerah, Color.White, ContentAlignment.MiddleRight)

        sepRingkasan = New Panel With {.BackColor = WarnaTepiKartu, .Height = 1}
        keySumTotal = BuatLabel("Total Tagihan", 11.0F, True, WarnaTeksUtama, Color.White)
        lblSumTotal = BuatLabel("Rp 0", 17.0F, True, WarnaAksen, Color.White, ContentAlignment.MiddleRight)

        lblSkemaJudul = BuatLabel("Skema Pembayaran", 10.0F, True, WarnaTeksUtama, Color.White)
        btnSkemaLunas = BuatTombolUi("Bayar Lunas", GayaTrxTombol.Toggle, 10.0F, True)
        btnSkemaDp = BuatTombolUi("DP / Cicilan", GayaTrxTombol.Toggle, 10.0F, True)
        btnSkemaNanti = BuatTombolUi("Bayar Nanti", GayaTrxTombol.Toggle, 10.0F, True)
        btnSkemaLunas.Terpilih = True

        ' --- kotak pembayaran (metode + nominal) ---
        pnlBoxBayar = New Panel With {.BackColor = Color.White}
        lblMetodeJudul = BuatLabel("Metode Pembayaran", 10.0F, True, WarnaTeksUtama, Color.White)
        btnMetodeTunai = BuatTombolUi("Tunai", GayaTrxTombol.Toggle, 10.0F, True)
        btnMetodeQris = BuatTombolUi("QRIS", GayaTrxTombol.Toggle, 10.0F, True)
        btnMetodeTransfer = BuatTombolUi("Transfer", GayaTrxTombol.Toggle, 10.0F, True)
        btnMetodeTunai.Terpilih = True

        lblNominalJudul = BuatLabel("Nominal Uang Diterima (Rp)", 10.0F, True, WarnaTeksUtama, Color.White)
        txtNominal = BuatKotakAngka()
        btnUangPas = BuatTombolUi("Uang Pas", GayaTrxTombol.Sekunder, 10.0F, True)

        pnlPecahan = New Panel With {.BackColor = Color.White}
        btnPecah20 = BuatTombolUi("Rp 20.000", GayaTrxTombol.Lembut, 9.5F, True)
        btnPecah50 = BuatTombolUi("Rp 50.000", GayaTrxTombol.Lembut, 9.5F, True)
        btnPecah100 = BuatTombolUi("Rp 100.000", GayaTrxTombol.Lembut, 9.5F, True)
        pnlPecahan.Controls.AddRange(New Control() {btnPecah20, btnPecah50, btnPecah100})

        pnlBoxBayar.Controls.AddRange(New Control() {
            lblMetodeJudul, btnMetodeTunai, btnMetodeQris, btnMetodeTransfer,
            lblNominalJudul, txtNominal, btnUangPas, pnlPecahan})
        pnlBoxBayar.Visible = _tampilBoxBayar
        pnlPecahan.Visible = _tampilPecahan

        ' --- kotak status ---
        kotakStatus = NewKotak(WarnaHijauLatar, WarnaHijauTepi)
        lblStatusKecil = BuatLabel("STATUS PEMBAYARAN", 8.5F, True, WarnaHijauTeks, WarnaHijauLatar)
        lblStatusBayar = BuatLabel("LUNAS", 14.0F, True, WarnaHijauTeks, WarnaHijauLatar)
        lblSelisihLabel = BuatLabel("Kembalian", 9.5F, True, WarnaHijauTeks, WarnaHijauLatar, ContentAlignment.MiddleRight)
        lblSelisihNilai = BuatLabel("Rp 0", 14.0F, True, WarnaHijauTeks, WarnaHijauLatar, ContentAlignment.MiddleRight)
        kotakStatus.Controls.AddRange(New Control() {lblStatusKecil, lblStatusBayar, lblSelisihLabel, lblSelisihNilai})

        ' --- kotak panduan WA ---
        kotakPanduan = NewKotak(WarnaNetralLembut, WarnaTepiKartu)
        lblPanduanJudul = BuatLabel(ChrW(&HD83D) & ChrW(&HDCCB) & " Alur Print & WA (wa.me)",
                                    10.0F, True, WarnaTeksUtama, WarnaNetralLembut)
        lblWaTarget = BuatLabel("Tujuan: Belum ada pelanggan dipilih", 9.0F, True, WarnaHijauTeks, WarnaHijauLatar)
        lblWaTarget.Font = New Font("Consolas", 9.0F, FontStyle.Bold)
        lblPanduanTeks = BuatLabel("Setelah simpan, muncul dialog 2 Langkah: 1) Cetak Struk & 2) Buka wa.me. " &
                                   "Jika antrean ramai, tutup dialog & kirim lewat tab Belum Kirim WA nanti.",
                                   9.0F, False, WarnaTeksSekunder, WarnaNetralLembut)
        lblPanduanTeks.AutoEllipsis = False
        kotakPanduan.Controls.AddRange(New Control() {lblPanduanJudul, lblWaTarget, lblPanduanTeks})

        btnSimpanSaja = BuatTombolUi("Simpan Saja", GayaTrxTombol.Sekunder, 10.5F, True)
        btnSimpanCetak = BuatTombolUi("Simpan & Cetak Struk", GayaTrxTombol.Utama, 10.5F, True)

        kartuRingkasan.Controls.AddRange(New Control() {
            lblRingkasanJudul, btnResetForm,
            keySumLayanan, lblSumLayanan, keySumHargaQty, lblSumHargaQty, keySumDiskon, lblSumDiskon,
            sepRingkasan, keySumTotal, lblSumTotal,
            lblSkemaJudul, btnSkemaLunas, btnSkemaDp, btnSkemaNanti,
            pnlBoxBayar, kotakStatus, kotakPanduan, btnSimpanSaja, btnSimpanCetak})
    End Sub

    ' ================================================================== Tata letak tab Input

    Private Sub PnlInputUi_Resize(sender As Object, e As EventArgs)
        SusunUlangInput()
    End Sub

    Private Sub SusunInputDenganLebar(w As Integer)
        If w < Px(300) Then Return

        Dim gap As Integer = Px(14)
        Dim dua As Boolean = (w >= Px(860))
        Dim wKiri As Integer = If(dua, CInt((w - gap) * 0.58), w)
        Dim wKanan As Integer = If(dua, w - gap - wKiri, w)

        Dim ofs As Point = pnlInput.AutoScrollPosition
        _ofsX = ofs.X
        _ofsY = ofs.Y

        pnlInput.SuspendLayout()

        Dim y As Integer = 0
        y = SusunKartuNota(0, y, wKiri) + gap
        y = SusunKartuLayanan(0, y, wKiri) + gap
        y = SusunKartuBahan(0, y, wKiri)

        If dua Then
            SusunKartuRingkasan(wKiri + gap, 0, wKanan)
        Else
            SusunKartuRingkasan(0, y + gap, wKanan)
        End If

        pnlInput.ResumeLayout(True)
    End Sub

    ' Setiap Susun* mengembalikan koordinat Y bawah kartu (tanpa offset scroll).

    Private Function SusunKartuNota(x As Integer, y As Integer, w As Integer) As Integer
        Dim pad As Integer = Px(16)
        Dim inner As Integer = w - pad * 2
        Dim cy As Integer = pad

        lblNoNotaPreview.SetBounds(pad, cy, Px(190), Px(28))
        lblNoNotaInfo.SetBounds(pad + Px(190) + Px(10), cy, Px(140), Px(28))
        lblWaktuTrx.SetBounds(w - pad - Px(190), cy, Px(190), Px(28))
        cy += Px(28) + Px(18)

        lblPelangganJudul.SetBounds(pad, cy, Px(200), Px(22))
        lnkPelangganBaru.SetBounds(w - pad - Px(160), cy, Px(160), Px(22))
        cy += Px(26)

        Dim hIn As Integer = txtFilterPelanggan.PreferredHeight
        Dim wFilter As Integer = CInt((inner - Px(10)) * 0.38)
        txtFilterPelanggan.SetBounds(pad, cy, wFilter, hIn)
        cboPelanggan.SetBounds(pad + wFilter + Px(10), cy, inner - wFilter - Px(10), hIn)
        cy += hIn + Px(12)

        Dim hKotak As Integer = Px(62)
        kotakInfoPelanggan.SetBounds(pad, cy, inner, hKotak)
        Dim ip As Integer = Px(12)
        Dim wk As Integer = inner - ip * 2
        Dim wNama As Integer = CInt(wk * 0.6)
        lblInfoNama.SetBounds(ip, Px(8), wNama, Px(22))
        lblInfoHp.SetBounds(ip + wNama, Px(8), wk - wNama, Px(22))
        lblInfoAlamat.SetBounds(ip, Px(32), wk, Px(22))
        lblInfoKosong.SetBounds(ip, Px(8), wk, hKotak - Px(16))
        cy += hKotak + pad

        kartuNota.SetBounds(x + _ofsX, y + _ofsY, w, cy)
        Return y + cy
    End Function

    Private Function SusunKartuLayanan(x As Integer, y As Integer, w As Integer) As Integer
        Dim pad As Integer = Px(16)
        Dim inner As Integer = w - pad * 2
        Dim cy As Integer = pad

        Dim wExpress As Integer = Px(150)
        lblLayananJudul.SetBounds(pad, cy, Math.Max(Px(100), inner - wExpress - Px(10)), Px(22))
        lblLayananSub.SetBounds(pad, cy + Px(22), Math.Max(Px(100), inner - wExpress - Px(10)), Px(20))
        btnExpress.SetBounds(w - pad - wExpress, cy + Px(2), wExpress, Px(36))
        cy += Px(50)

        Dim hGrid As Integer = SusunGrid(pnlGridLayanan, pad, cy, inner, If(inner >= Px(540), 3, 2), Px(80), Px(10))
        cy += hGrid + Px(16)

        ' --- Qty (kiri) + Diskon (kanan) ---
        lblQtyJudul.SetBounds(pad, cy, Px(270), Px(20))
        Dim yc As Integer = cy + Px(24)
        Dim hb As Integer = Px(32)
        Dim wb As Integer = Px(52)
        Dim wn As Integer = Px(86)
        Dim xx As Integer = pad
        btnQtyKurangSetengah.SetBounds(xx, yc, wb, hb)
        xx += wb + Px(6)
        nudQty.SetBounds(xx, yc + (hb - nudQty.Height) \ 2, wn, nudQty.Height)
        xx += wn + Px(6)
        btnQtyTambahSetengah.SetBounds(xx, yc, wb, hb)
        xx += wb + Px(6)
        btnQtyTambahSatu.SetBounds(xx, yc, wb, hb)
        xx += wb

        Dim xd As Integer = xx + Px(20)
        Dim wd As Integer = Math.Max(Px(110), w - pad - xd)
        lblDiskonJudul.SetBounds(xd, cy, wd, Px(20))
        txtDiskon.SetBounds(xd, yc + (hb - txtDiskon.Height) \ 2, wd, txtDiskon.Height)
        cy = yc + hb + Px(16)

        ' --- Estimasi ---
        Dim hEst As Integer = Px(52)
        kotakEstimasi.SetBounds(pad, cy, inner, hEst)
        Dim ip As Integer = Px(12)
        Dim wk As Integer = inner - ip * 2
        lblEstimasiJudul.SetBounds(ip, Px(6), CInt(wk * 0.55), Px(18))
        lblEstimasiTanggal.SetBounds(ip, Px(24), CInt(wk * 0.55), Px(22))
        lblEstimasiDurasi.SetBounds(ip + CInt(wk * 0.55), 0, wk - CInt(wk * 0.55), hEst)
        cy += hEst + Px(16)

        ' --- Catatan + chip ---
        lblCatatanJudul.SetBounds(pad, cy, inner, Px(20))
        cy += Px(24)
        txtCatatan.SetBounds(pad, cy, inner, Px(58))
        cy += Px(58) + Px(10)

        Dim hChip As Integer = Px(28)
        Dim xc As Integer = pad
        For Each chip As TrxTombol In New TrxTombol() {btnChipPutih, btnChipPewangi, btnChipPelunasan}
            Dim wChip As Integer = TextRenderer.MeasureText(chip.Text, chip.Font).Width + Px(26)
            If xc > pad AndAlso xc + wChip > pad + inner Then
                xc = pad
                cy += hChip + Px(6)
            End If
            chip.SetBounds(xc, cy, wChip, hChip)
            xc += wChip + Px(8)
        Next
        cy += hChip + pad

        kartuLayanan.SetBounds(x + _ofsX, y + _ofsY, w, cy)
        Return y + cy
    End Function

    Private Function SusunKartuBahan(x As Integer, y As Integer, w As Integer) As Integer
        Dim pad As Integer = Px(16)
        Dim inner As Integer = w - pad * 2
        Dim cy As Integer = pad

        Dim wBadge As Integer = Px(190)
        lblBahanJudul.SetBounds(pad, cy, Math.Max(Px(100), inner - wBadge - Px(10)), Px(22))
        lblBahanSub.SetBounds(pad, cy + Px(22), Math.Max(Px(100), inner - wBadge - Px(10)), Px(20))
        badgeStok.SetBounds(w - pad - wBadge, cy + Px(3), wBadge, Px(26))
        cy += Px(52)

        Dim hGrid As Integer = SusunGrid(pnlDaftarBahan, pad, cy, inner, If(inner >= Px(540), 3, 2), Px(58), Px(8))
        cy += hGrid + pad

        kartuBahan.SetBounds(x + _ofsX, y + _ofsY, w, cy)
        Return y + cy
    End Function

    Private Function SusunKartuRingkasan(x As Integer, y As Integer, w As Integer) As Integer
        Dim pad As Integer = Px(16)
        Dim inner As Integer = w - pad * 2
        Dim cy As Integer = pad

        ' --- header ---
        Dim wReset As Integer = Px(104)
        lblRingkasanJudul.SetBounds(pad, cy, Math.Max(Px(100), inner - wReset - Px(8)), Px(30))
        btnResetForm.SetBounds(w - pad - wReset, cy, wReset, Px(30))
        cy += Px(30) + Px(12)

        ' --- baris ringkasan ---
        Dim hr As Integer = Px(26)
        Dim wKey As Integer = CInt(inner * 0.42)
        keySumLayanan.SetBounds(pad, cy, wKey, hr)
        lblSumLayanan.SetBounds(pad + wKey, cy, inner - wKey, hr)
        cy += hr
        keySumHargaQty.SetBounds(pad, cy, wKey, hr)
        lblSumHargaQty.SetBounds(pad + wKey, cy, inner - wKey, hr)
        cy += hr
        keySumDiskon.SetBounds(pad, cy, wKey, hr)
        lblSumDiskon.SetBounds(pad + wKey, cy, inner - wKey, hr)
        cy += hr + Px(6)

        sepRingkasan.SetBounds(pad, cy, inner, 1)
        cy += Px(8)
        Dim hTotal As Integer = Px(36)
        keySumTotal.SetBounds(pad, cy, wKey, hTotal)
        lblSumTotal.SetBounds(pad + wKey, cy, inner - wKey, hTotal)
        cy += hTotal + Px(14)

        ' --- skema ---
        lblSkemaJudul.SetBounds(pad, cy, inner, Px(20))
        cy += Px(24)
        Dim hBtn As Integer = Px(36)
        Dim jarak As Integer = Px(6)
        Dim wBtn As Integer = (inner - jarak * 2) \ 3
        btnSkemaLunas.SetBounds(pad, cy, wBtn, hBtn)
        btnSkemaDp.SetBounds(pad + wBtn + jarak, cy, wBtn, hBtn)
        btnSkemaNanti.SetBounds(pad + (wBtn + jarak) * 2, cy, inner - (wBtn + jarak) * 2, hBtn)
        cy += hBtn + Px(14)

        ' --- kotak pembayaran (hanya bila tampil) ---
        If _tampilBoxBayar Then
            Dim yb As Integer = 0
            lblMetodeJudul.SetBounds(0, yb, inner, Px(20))
            yb += Px(24)
            btnMetodeTunai.SetBounds(0, yb, wBtn, hBtn)
            btnMetodeQris.SetBounds(wBtn + jarak, yb, wBtn, hBtn)
            btnMetodeTransfer.SetBounds((wBtn + jarak) * 2, yb, inner - (wBtn + jarak) * 2, hBtn)
            yb += hBtn + Px(14)

            lblNominalJudul.SetBounds(0, yb, inner, Px(20))
            yb += Px(24)
            Dim hNom As Integer = Px(34)
            Dim wPas As Integer = Px(104)
            txtNominal.SetBounds(0, yb + (hNom - txtNominal.Height) \ 2, inner - wPas - Px(8), txtNominal.Height)
            btnUangPas.SetBounds(inner - wPas, yb, wPas, hNom)
            yb += hNom

            If _tampilPecahan Then
                yb += Px(8)
                Dim hPec As Integer = Px(32)
                pnlPecahan.SetBounds(0, yb, inner, hPec)
                Dim wp As Integer = (inner - jarak * 2) \ 3
                btnPecah20.SetBounds(0, 0, wp, hPec)
                btnPecah50.SetBounds(wp + jarak, 0, wp, hPec)
                btnPecah100.SetBounds((wp + jarak) * 2, 0, inner - (wp + jarak) * 2, hPec)
                yb += hPec
            End If

            pnlBoxBayar.SetBounds(pad, cy, inner, yb)
            cy += yb + Px(14)
        End If

        ' --- kotak status ---
        Dim hStatus As Integer = Px(66)
        kotakStatus.SetBounds(pad, cy, inner, hStatus)
        Dim ip As Integer = Px(14)
        Dim wk As Integer = inner - ip * 2
        Dim wSetengah As Integer = wk \ 2
        lblStatusKecil.SetBounds(ip, Px(8), wSetengah, Px(18))
        lblStatusBayar.SetBounds(ip, Px(28), wSetengah, Px(30))
        lblSelisihLabel.SetBounds(ip + wSetengah, Px(8), wk - wSetengah, Px(18))
        lblSelisihNilai.SetBounds(ip + wSetengah, Px(28), wk - wSetengah, Px(30))
        cy += hStatus + Px(14)

        ' --- kotak panduan WA ---
        Dim ipp As Integer = Px(12)
        Dim wkp As Integer = inner - ipp * 2
        Dim hTeks As Integer = TextRenderer.MeasureText(lblPanduanTeks.Text, lblPanduanTeks.Font,
                                   New Size(wkp, 0), TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix).Height + Px(4)
        Dim hPanduan As Integer = Px(8) + Px(22) + Px(6) + Px(24) + Px(6) + hTeks + Px(10)
        kotakPanduan.SetBounds(pad, cy, inner, hPanduan)
        lblPanduanJudul.SetBounds(ipp, Px(8), wkp, Px(22))
        lblWaTarget.SetBounds(ipp, Px(8) + Px(22) + Px(6), wkp, Px(24))
        lblPanduanTeks.SetBounds(ipp, Px(8) + Px(22) + Px(6) + Px(24) + Px(6), wkp, hTeks)
        cy += hPanduan + Px(14)

        ' --- tombol simpan ---
        Dim hSimpan As Integer = Px(44)
        Dim wSimpan As Integer = (inner - Px(8)) \ 2
        btnSimpanSaja.SetBounds(pad, cy, wSimpan, hSimpan)
        btnSimpanCetak.SetBounds(pad + wSimpan + Px(8), cy, inner - wSimpan - Px(8), hSimpan)
        cy += hSimpan + pad

        kartuRingkasan.SetBounds(x + _ofsX, y + _ofsY, w, cy)
        Return y + cy
    End Function

    ' Menata anak-anak sebuah host dalam grid kolom x baris; mengembalikan tinggi host.
    Private Function SusunGrid(host As Panel, x As Integer, y As Integer, w As Integer,
                               kolom As Integer, tinggi As Integer, jarak As Integer) As Integer
        Dim n As Integer = host.Controls.Count
        Dim lebar As Integer = Math.Max(Px(60), (w - jarak * (kolom - 1)) \ kolom)
        Dim baris As Integer = If(n = 0, 0, (n + kolom - 1) \ kolom)
        Dim h As Integer = If(baris = 0, Px(8), baris * tinggi + (baris - 1) * jarak)

        host.SetBounds(x, y, w, h)
        For i As Integer = 0 To n - 1
            Dim c As Control = host.Controls(i)
            c.SetBounds((i Mod kolom) * (lebar + jarak), (i \ kolom) * (tinggi + jarak), lebar, tinggi)
        Next
        Return h
    End Function

    ' ================================================================== Tata letak tab Daftar

    Private Sub PnlFilterDaftarUi_Resize(sender As Object, e As EventArgs)
        SusunFilterDaftar()
    End Sub

    Private Sub SusunFilterDaftar()
        If pnlFilterDaftar Is Nothing OrElse txtCariDaftar Is Nothing Then Return

        Dim w As Integer = pnlFilterDaftar.ClientSize.Width
        flpFilterOrder.Location = New Point(0, Px(2))

        Dim y2 As Integer = Px(46)
        Dim hIn As Integer = txtCariDaftar.PreferredHeight
        cboFilterBayar.SetBounds(0, y2, Px(200), cboFilterBayar.Height)
        lblJumlahNota.SetBounds(Math.Max(Px(210), w - Px(110)), y2, Px(110), hIn)
        Dim xTxt As Integer = cboFilterBayar.Right + Px(10)
        txtCariDaftar.SetBounds(xTxt, y2, Math.Max(Px(120), lblJumlahNota.Left - Px(10) - xTxt), hIn)
    End Sub

    ' ================================================================== Pabrik kontrol kecil

    Private Function Fnt(pt As Single, Optional tebal As Boolean = False) As Font
        Return New Font("Calibri", pt, If(tebal, FontStyle.Bold, FontStyle.Regular))
    End Function

    ' Label tanpa AutoSize; ukuran diatur oleh fungsi Susun*.
    Private Function BuatLabel(teks As String, pt As Single, tebal As Boolean, warna As Color,
                               latar As Color,
                               Optional rata As ContentAlignment = ContentAlignment.MiddleLeft) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.Text = teks
        l.Font = Fnt(pt, tebal)
        l.ForeColor = warna
        l.BackColor = latar
        l.TextAlign = rata
        l.UseMnemonic = False
        l.AutoEllipsis = True
        Return l
    End Function

    Private Function BuatTombolUi(teks As String, gaya As GayaTrxTombol,
                                  Optional pt As Single = 10.5F,
                                  Optional tebal As Boolean = True) As TrxTombol
        Dim b As New TrxTombol()
        b.Gaya = gaya
        b.Text = teks
        b.Font = Fnt(pt, tebal)
        b.Radius = Px(10)
        Return b
    End Function

    Private Function BuatPilFilter(teks As String) As TrxTombol
        Dim b As TrxTombol = BuatTombolUi(teks, GayaTrxTombol.Pil, 10.0F, True)
        b.Radius = Px(16)
        b.AutoSize = True
        b.AutoSizeMode = AutoSizeMode.GrowAndShrink
        b.MinimumSize = New Size(0, Px(34))
        b.Padding = New Padding(Px(14), 0, Px(14), 0)
        b.Margin = New Padding(0, 0, Px(6), 0)
        Return b
    End Function

    Private Function BuatTombolAksi(teks As String, gaya As GayaTrxTombol, lebar As Integer) As TrxTombol
        Dim b As TrxTombol = BuatTombolUi(teks, gaya, 10.0F, True)
        b.Size = New Size(Px(lebar), Px(36))
        b.Margin = New Padding(Px(6), 0, 0, 0)
        b.Enabled = False
        Return b
    End Function

    Private Function BuatKotakTeks(petunjuk As String) As TextBox
        Dim t As New TextBox()
        t.BorderStyle = BorderStyle.FixedSingle
        t.Font = Fnt(11.0F)
        t.ForeColor = WarnaTeksUtama
        t.BackColor = Color.White
        TextBoxPlaceholder.SetCueBanner(t, petunjuk)
        Return t
    End Function

    Private Function BuatCombo() As ComboBox
        Dim c As New ComboBox()
        c.DropDownStyle = ComboBoxStyle.DropDownList
        c.FlatStyle = FlatStyle.Flat
        c.Font = Fnt(11.0F)
        c.ForeColor = WarnaTeksUtama
        c.BackColor = Color.White
        Return c
    End Function

    Private Function BuatKotakAngka() As TrxKotakAngka
        Dim k As New TrxKotakAngka()
        k.Font = Fnt(12.0F, True)
        k.ForeColor = WarnaTeksUtama
        k.BackColor = Color.White
        k.MaksDigit = 9
        k.Nilai = 0D
        Return k
    End Function

    Private Function BuatNud() As NumericUpDown
        Dim n As New NumericUpDown()
        n.Font = Fnt(12.0F, True)
        n.ForeColor = WarnaTeksUtama
        n.BackColor = Color.White
        n.BorderStyle = BorderStyle.FixedSingle
        n.TextAlign = HorizontalAlignment.Center
        Return n
    End Function

    ' Kartu putih tingkat atas (di atas latar halaman).
    Private Function NewKartu() As TrxKartu
        Dim k As New TrxKartu()
        k.Radius = Px(12)
        k.BackColor = Color.White
        k.WarnaTepi = WarnaTepiKartu
        k.WarnaLatarLuar = WarnaLatar
        Return k
    End Function

    ' Kotak berwarna di dalam kartu putih.
    Private Function NewKotak(isi As Color, tepi As Color) As TrxKartu
        Dim k As New TrxKartu()
        k.Radius = Px(10)
        k.BackColor = isi
        k.WarnaTepi = tepi
        k.WarnaLatarLuar = Color.White
        Return k
    End Function

    Private Function BuatGridNota() As DataGridView
        Dim g As New DataGridView()
        g.Dock = DockStyle.Fill
        g.BackgroundColor = Color.White
        g.BorderStyle = BorderStyle.None
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.GridColor = WarnaTepiKartu
        g.AllowUserToAddRows = False
        g.AllowUserToDeleteRows = False
        g.AllowUserToResizeRows = False
        g.AllowUserToOrderColumns = False
        g.ReadOnly = True
        g.MultiSelect = False
        g.RowHeadersVisible = False
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        g.AutoGenerateColumns = False
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        g.ColumnHeadersHeight = Px(40)
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.RowTemplate.Height = Px(62)
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        With g.ColumnHeadersDefaultCellStyle
            .BackColor = WarnaNetralLembut
            .ForeColor = WarnaTeksSekunder
            .SelectionBackColor = WarnaNetralLembut
            .SelectionForeColor = WarnaTeksSekunder
            .Font = Fnt(9.5F, True)
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(Px(10), 0, 0, 0)
        End With

        With g.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = WarnaTeksUtama
            .SelectionBackColor = Color.FromArgb(243, 232, 247)
            .SelectionForeColor = WarnaTeksUtama
            .Font = Fnt(10.0F)
            .WrapMode = DataGridViewTriState.True
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(Px(10), Px(4), Px(6), Px(4))
        End With

        TambahKolomNota(g, "colNota", "No. Nota & Waktu", 17)
        TambahKolomNota(g, "colPelanggan", "Pelanggan", 15)
        TambahKolomNota(g, "colLayanan", "Layanan & Qty", 18)
        TambahKolomNota(g, "colTotal", "Total Tagihan", 11)
        TambahKolomNota(g, "colBayar", "Terbayar / Sisa", 13)
        TambahKolomNota(g, "colStatusBayar", "Status Bayar", 10)
        TambahKolomNota(g, "colStatusOrder", "Status Order", 9)
        TambahKolomNota(g, "colStatusWa", "Status WA", 10)

        AktifkanDoubleBuffer(g)
        Return g
    End Function

    Private Sub TambahKolomNota(g As DataGridView, nama As String, judul As String, bobot As Single)
        Dim kol As New DataGridViewTextBoxColumn()
        kol.Name = nama
        kol.HeaderText = judul
        kol.FillWeight = bobot
        kol.MinimumWidth = Px(70)
        kol.SortMode = DataGridViewColumnSortMode.NotSortable
        kol.ReadOnly = True
        g.Columns.Add(kol)
    End Sub
    ' DoubleBuffered pada DataGridView bersifat protected; diaktifkan lewat refleksi (jebakan 11).
    Private Shared Sub AktifkanDoubleBuffer(kontrol As Control)
        Dim p As PropertyInfo = GetType(Control).GetProperty("DoubleBuffered",
                                    BindingFlags.Instance Or BindingFlags.NonPublic)
        If p IsNot Nothing Then p.SetValue(kontrol, True)
    End Sub

End Class