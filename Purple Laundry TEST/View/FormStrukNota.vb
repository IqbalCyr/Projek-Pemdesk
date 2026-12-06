#Disable Warning WFO1000
' ============================================================================
'  FormStrukNota.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 10)
'  Isi : dialog modal 2 langkah: (1) cetak struk thermal 80 mm via PrintDocument,
'        (2) kirim nota ke WhatsApp lewat wa.me. Dibangun lewat kode (K2), gaya overlay
'        seperti TambahPelangganDialog (A43). TANPA MsgBox (K11): pesan = toast kecil.
'        Di akhir berkas ada blok Partial Class Transaksi: penyambung TampilkanStruk
'        (dipanggil Transaksi.Input.vb) dan titik sambung BukaDialogBayar (Unit 12).
'  Butuh : TrxModels.vb, TrxHelper.vb, TrxKontrolUi.vb (TrxKartu, TrxTombol),
'          TrxRepository.vb (GetTransaksi), TrxRepository.Tulis.vb (TandaiWaTerkirim),
'          UiHelper.vb (dipakai TrxKontrolUi), Sesi.vb (KasirAktif).
'  Catatan desain (lihat HANDOFF.md: K8, K9, K11, K12, K16, A12, A43, A44):
'    - Teks struk dibuat SATU kali (BuatBarisStruk) dan dipakai pratinjau layar + cetak.
'    - "Sudah Dicetak" hanya keadaan dialog (A12), tidak disimpan di DB.
'    - Tombol "Buka WhatsApp" menandai terkirim saat ditekan (K9) hanya bila masih ada
'      baris pending (StatusWa = "belum").
'    - Hanya teks ASCII di berkas ini; karakter khusus lewat ChrW.
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Windows.Forms

''' <summary>
''' Dialog "Detail Transaksi &amp; Tindak Lanjut Nota (Print + WA)". Pemakaian:
'''   Using dlg As New FormStrukNota(noNota, cetakOtomatis) : dlg.ShowDialog(TopLevelControl)
''' Setelah ShowDialog, pemanggil membaca MintaPelunasan dan ButuhSegarkan.
''' </summary>
<DesignerCategory("Code")>
Friend Class FormStrukNota
    Inherits Form

    ' ------------------------------------------------------------------ Konstanta
    Private Const LebarKolom As Integer = 40          ' karakter per baris struk (Consolas 9 pada kertas 80 mm)
    Private Const LebarKertas As Integer = 315        ' 1/100 inci (K8)
    Private Const TinggiBarisCetak As Integer = 15    ' perkiraan tinggi baris, 1/100 inci
    Private Const PanjangHpMaksWa As Integer = 20     ' sama dengan TrxRepositoryTulis.PanjangHpMaks (A40)

    ' Karakter di luar ASCII (aman dari masalah encoding berkas)
    Private Shared ReadOnly TandaCentang As String = ChrW(&H2713)
    Private Shared ReadOnly TandaPanah As String = ChrW(&H2192)
    Private Shared ReadOnly TandaTitik As String = ChrW(&H2022)
    Private Shared ReadOnly TandaKali As String = ChrW(&HD7)

    ' ------------------------------------------------------------------ Palet (A1, 6.9)
    Private Shared ReadOnly PalAksen As Color = Color.FromArgb(13, 115, 119)
    Private Shared ReadOnly PalAksenLembut As Color = Color.FromArgb(230, 244, 244)
    Private Shared ReadOnly PalLatar As Color = Color.FromArgb(248, 250, 252)
    Private Shared ReadOnly PalTepi As Color = Color.FromArgb(226, 232, 240)
    Private Shared ReadOnly PalTeks As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly PalRedup As Color = Color.FromArgb(100, 116, 139)
    Private Shared ReadOnly PalHijauLatar As Color = Color.FromArgb(209, 250, 229)
    Private Shared ReadOnly PalHijauTepi As Color = Color.FromArgb(167, 243, 208)
    Private Shared ReadOnly PalHijauTeks As Color = Color.FromArgb(4, 120, 87)
    Private Shared ReadOnly PalKuningLatar As Color = Color.FromArgb(254, 243, 199)
    Private Shared ReadOnly PalKuningTepi As Color = Color.FromArgb(253, 230, 138)
    Private Shared ReadOnly PalKuningTeks As Color = Color.FromArgb(146, 64, 14)
    Private Shared ReadOnly PalMerahLatar As Color = Color.FromArgb(255, 241, 242)
    Private Shared ReadOnly PalMerahTepi As Color = Color.FromArgb(253, 164, 175)
    Private Shared ReadOnly PalMerahTeks As Color = Color.FromArgb(190, 18, 60)
    Private Shared ReadOnly PalBiruLatar As Color = Color.FromArgb(219, 234, 254)
    Private Shared ReadOnly PalBiruTepi As Color = Color.FromArgb(147, 197, 253)
    Private Shared ReadOnly PalBiruTeks As Color = Color.FromArgb(29, 78, 216)
    Private Shared ReadOnly PalUnguLatar As Color = Color.FromArgb(237, 233, 254)
    Private Shared ReadOnly PalUnguTepi As Color = Color.FromArgb(221, 214, 254)
    Private Shared ReadOnly PalUnguTeks As Color = Color.FromArgb(108, 60, 233)
    Private Shared ReadOnly PalAbuLatar As Color = Color.FromArgb(241, 245, 249)
    Private Shared ReadOnly PalAbuTepi As Color = Color.FromArgb(203, 213, 225)
    Private Shared ReadOnly PalAbuTeks As Color = Color.FromArgb(71, 85, 105)
    Private Shared ReadOnly PalChatLatar As Color = Color.FromArgb(239, 234, 226)
    Private Shared ReadOnly PalChatBubble As Color = Color.FromArgb(217, 253, 211)
    Private Shared ReadOnly PalChatBubbleTepi As Color = Color.FromArgb(187, 235, 180)
    Private Shared ReadOnly PalToast As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly PalToastGagal As Color = Color.FromArgb(190, 18, 60)

    ' ------------------------------------------------------------------ Keadaan
    Private ReadOnly _noNota As String
    Private ReadOnly _cetakOtomatis As Boolean
    Private _trx As TransaksiItem
    Private _pesanGagalMuat As String = ""
    Private _baris As New List(Of String)()
    Private _indeksCetak As Integer
    Private _sudahDicetak As Boolean
    Private _nomorWa As String = ""
    Private _teksWa As String = ""
    Private _siap As Boolean
    Private _sedangMenyusun As Boolean
    Private _tmrCetak As System.Windows.Forms.Timer
    Private _tmrToast As System.Windows.Forms.Timer

    ''' <summary>True bila status WA nota diubah di DB oleh dialog ini (pemanggil menyegarkan badge/daftar).</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Friend Property ButuhSegarkan As Boolean

    ''' <summary>True bila kasir menekan "+ Input Pelunasan"; pemanggil lalu membuka dialog bayar (Unit 12).</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Friend Property MintaPelunasan As Boolean

    ' ------------------------------------------------------------------ Font
    Private ReadOnly _fReg As New Font("Calibri", 10.0F, FontStyle.Regular)
    Private ReadOnly _fBold As New Font("Calibri", 10.0F, FontStyle.Bold)
    Private ReadOnly _fKecil As New Font("Calibri", 9.0F, FontStyle.Regular)
    Private ReadOnly _fKecilBold As New Font("Calibri", 9.0F, FontStyle.Bold)
    Private ReadOnly _fJudul As New Font("Calibri", 13.0F, FontStyle.Bold)
    Private ReadOnly _fMono As New Font("Consolas", 9.0F, FontStyle.Regular)
    Private ReadOnly _fMonoBold As New Font("Consolas", 10.0F, FontStyle.Bold)
    Private ReadOnly _fChat As New Font("Segoe UI", 9.5F, FontStyle.Regular)
    Private ReadOnly _fTombolX As New Font("Calibri", 14.0F, FontStyle.Bold)

    ' ------------------------------------------------------------------ Kontrol
    Private kartuUtama As TrxKartu
    Private pnlHeader As Panel
    Private lblJudul As Label
    Private lblSubJudul As Label
    Private WithEvents btnTutupX As TrxTombol
    Private pnlBody As Panel
    Private pnlFooter As Panel
    Private WithEvents btnPelunasan As TrxTombol
    Private WithEvents btnSelesai As TrxTombol
    Private kartuToast As TrxKartu
    Private tipAlat As ToolTip

    ' Langkah 1
    Private kartuStruk As TrxKartu
    Private badgeNomor1 As TrxKartu
    Private lblJudul1 As Label
    Private badgeCetak As TrxKartu
    Private boxStruk As TrxKartu
    Private lblStruk As Label
    Private WithEvents btnCetak As TrxTombol
    Private WithEvents btnPratinjau As TrxTombol

    ' Langkah 2
    Private kartuWa As TrxKartu
    Private badgeNomor2 As TrxKartu
    Private lblJudul2 As Label
    Private lblSub2 As Label
    Private pillWa As TrxKartu
    Private kotakTujuan As TrxKartu
    Private lblTujuanCap As Label
    Private lblTujuanNomor As Label
    Private badgeTemplate As TrxKartu
    Private kotakChat As TrxKartu
    Private lblChatCap As Label
    Private lblChatHint As Label
    Private bubbleWa As TrxKartu
    Private txtPesanWa As TextBox
    Private WithEvents btnSalin As TrxTombol
    Private WithEvents btnBukaWa As TrxTombol
    Private garisWa As Panel
    Private lblTandaiCap As Label
    Private WithEvents lnkTandai As LinkLabel

    ' Informasi order & riwayat bayar
    Private kartuInfo As TrxKartu
    Private lblInfoJudul As Label
    Private tlpInfo As TableLayoutPanel
    Private valNoNota As Label
    Private valPelanggan As Label
    Private valLayanan As Label
    Private badgeStatusOrder As TrxKartu
    Private kartuBayar As TrxKartu
    Private lblBayarJudul As Label
    Private badgeJmlBayar As TrxKartu
    Private pnlRiwayat As Panel
    Private tblRiwayat As TableLayoutPanel

    ' ================================================================== Konstruktor

    Friend Sub New(noNota As String, cetakOtomatis As Boolean)
        _noNota = If(noNota, "")
        _cetakOtomatis = cetakOtomatis
        BangunUi()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        MyBase.Dispose(disposing)
        If disposing Then
            If _tmrCetak IsNot Nothing Then _tmrCetak.Dispose()
            If _tmrToast IsNot Nothing Then _tmrToast.Dispose()
            If tipAlat IsNot Nothing Then tipAlat.Dispose()
            _fReg.Dispose()
            _fBold.Dispose()
            _fKecil.Dispose()
            _fKecilBold.Dispose()
            _fJudul.Dispose()
            _fMono.Dispose()
            _fMonoBold.Dispose()
            _fChat.Dispose()
            _fTombolX.Dispose()
        End If
    End Sub

    Private Function Px(nilai As Integer) As Integer
        Return CInt(Math.Round(nilai * DeviceDpi / 96.0))
    End Function

    ' ================================================================== Pembangun UI

    Private Sub BangunUi()
        SuspendLayout()
        AutoScaleMode = AutoScaleMode.None
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.Manual
        ShowInTaskbar = False
        KeyPreview = True
        BackColor = Color.Black
        Opacity = 0.88
        DoubleBuffered = True
        Font = _fReg
        Text = "Detail Transaksi & Tindak Lanjut Nota"

        tipAlat = New ToolTip()

        _tmrCetak = New System.Windows.Forms.Timer()
        _tmrCetak.Interval = 180
        AddHandler _tmrCetak.Tick, AddressOf SaatTimerCetak

        _tmrToast = New System.Windows.Forms.Timer()
        _tmrToast.Interval = 3000
        AddHandler _tmrToast.Tick, AddressOf SaatTimerToast

        ' ---- kartu utama (padding 6 px agar sudut kontrol anak tidak menutupi sudut bulat) ----
        kartuUtama = New TrxKartu()
        kartuUtama.BackColor = Color.White
        kartuUtama.WarnaLatarLuar = Color.Black
        kartuUtama.AdaTepi = False
        kartuUtama.Radius = Px(18)
        kartuUtama.Padding = New Padding(Px(6))
        kartuUtama.Size = New Size(Px(940), Px(690))
        Controls.Add(kartuUtama)

        ' Urutan Controls.Add: Fill dulu, lalu Bottom, lalu Top (pola docking proyek)
        pnlBody = New Panel()
        pnlBody.Dock = DockStyle.Fill
        pnlBody.AutoScroll = True
        pnlBody.BackColor = PalLatar
        pnlBody.AutoScrollMargin = New Size(Px(16), Px(16))
        kartuUtama.Controls.Add(pnlBody)

        pnlFooter = New Panel()
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Height = Px(62)
        pnlFooter.BackColor = Color.White
        kartuUtama.Controls.Add(pnlFooter)

        pnlHeader = New Panel()
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = Px(64)
        pnlHeader.BackColor = Color.White
        kartuUtama.Controls.Add(pnlHeader)

        BangunHeader()
        BangunFooter()
        BangunKartuStruk()
        BangunKartuWa()
        BangunKartuInfo()
        BangunKartuBayar()
        BangunToast()

        CancelButton = btnTutupX
        btnTutupX.DialogResult = DialogResult.Cancel
        btnSelesai.DialogResult = DialogResult.OK

        AddHandler pnlBody.Resize, AddressOf SaatUkuranBerubah
        AddHandler pnlHeader.Resize, AddressOf SusunHeader
        AddHandler pnlFooter.Resize, AddressOf SusunFooter

        ResumeLayout(False)
        _siap = True
    End Sub

    Private Sub BangunHeader()
        Dim garis As New Panel()
        garis.Dock = DockStyle.Bottom
        garis.Height = 1
        garis.BackColor = PalTepi
        pnlHeader.Controls.Add(garis)

        lblJudul = Lb("Detail Transaksi & Tindak Lanjut Nota (Print + WA)", _fJudul, PalTeks, Color.White)
        lblJudul.AutoEllipsis = True
        lblJudul.Location = New Point(Px(18), Px(9))
        pnlHeader.Controls.Add(lblJudul)

        lblSubJudul = Lb("Selesaikan cetak nota & kirim WhatsApp, atau langsung input transaksi berikutnya jika antrean ramai",
                         _fKecil, PalRedup, Color.White)
        lblSubJudul.AutoEllipsis = True
        lblSubJudul.Location = New Point(Px(18), lblJudul.Bottom)
        pnlHeader.Controls.Add(lblSubJudul)

        btnTutupX = New TrxTombol()
        btnTutupX.Text = TandaKali
        btnTutupX.Font = _fTombolX
        btnTutupX.Gaya = GayaTrxTombol.Lembut
        btnTutupX.Radius = Px(10)
        btnTutupX.Size = New Size(Px(34), Px(34))
        pnlHeader.Controls.Add(btnTutupX)
        tipAlat.SetToolTip(btnTutupX, "Tutup (Esc)")
    End Sub

    Private Sub BangunFooter()
        Dim garis As New Panel()
        garis.Dock = DockStyle.Top
        garis.Height = 1
        garis.BackColor = PalTepi
        pnlFooter.Controls.Add(garis)

        btnPelunasan = New TrxTombol()
        btnPelunasan.Text = "+ Input Pelunasan"
        btnPelunasan.Gaya = GayaTrxTombol.Sekunder
        btnPelunasan.Radius = Px(10)
        btnPelunasan.Visible = False
        pnlFooter.Controls.Add(btnPelunasan)

        btnSelesai = New TrxTombol()
        btnSelesai.Text = "Selesai & Input Transaksi Berikutnya " & TandaPanah
        btnSelesai.Gaya = GayaTrxTombol.Utama
        btnSelesai.Radius = Px(10)
        pnlFooter.Controls.Add(btnSelesai)
    End Sub

    Private Sub BangunKartuStruk()
        kartuStruk = BuatKartuPutih(PalLatar)
        pnlBody.Controls.Add(kartuStruk)

        badgeNomor1 = BuatBadge("1", PalAksen, PalAksen, Color.White, Color.White, Px(10))
        kartuStruk.Controls.Add(badgeNomor1)

        lblJudul1 = Lb("Cetak Struk Thermal", _fBold, PalTeks, Color.White)
        kartuStruk.Controls.Add(lblJudul1)

        badgeCetak = BuatBadge("Belum Dicetak", PalKuningLatar, PalKuningTepi, PalKuningTeks, Color.White, Px(10))
        kartuStruk.Controls.Add(badgeCetak)

        boxStruk = BuatKartuPutih(Color.White)
        boxStruk.Radius = Px(8)
        kartuStruk.Controls.Add(boxStruk)

        lblStruk = New Label()
        lblStruk.AutoSize = True
        lblStruk.UseMnemonic = False
        lblStruk.Font = _fMono
        lblStruk.ForeColor = PalTeks
        lblStruk.BackColor = Color.White
        lblStruk.Text = "Memuat nota..."
        boxStruk.Controls.Add(lblStruk)

        btnCetak = New TrxTombol()
        btnCetak.Text = "Print Struk Nota (80mm)"
        btnCetak.Gaya = GayaTrxTombol.Utama
        btnCetak.Radius = Px(10)
        kartuStruk.Controls.Add(btnCetak)

        btnPratinjau = New TrxTombol()
        btnPratinjau.Text = "Pratinjau"
        btnPratinjau.Gaya = GayaTrxTombol.Sekunder
        btnPratinjau.Radius = Px(10)
        kartuStruk.Controls.Add(btnPratinjau)
        tipAlat.SetToolTip(btnPratinjau, "Lihat hasil cetak tanpa mengirim ke printer")
    End Sub

    Private Sub BangunKartuWa()
        kartuWa = BuatKartuPutih(PalLatar)
        pnlBody.Controls.Add(kartuWa)

        badgeNomor2 = BuatBadge("2", PalHijauTeks, PalHijauTeks, Color.White, Color.White, Px(10))
        kartuWa.Controls.Add(badgeNomor2)

        lblJudul2 = Lb("Kirim Nota ke WhatsApp (wa.me)", _fBold, PalTeks, Color.White)
        lblJudul2.AutoEllipsis = True
        kartuWa.Controls.Add(lblJudul2)

        lblSub2 = Lb("Nomor otomatis diformat 62... " & TandaTitik & " Template menyesuaikan status order",
                     _fKecil, PalRedup, Color.White)
        lblSub2.AutoEllipsis = True
        kartuWa.Controls.Add(lblSub2)

        pillWa = BuatBadge("Belum Dikirim", PalKuningLatar, PalKuningTepi, PalKuningTeks, Color.White, Px(10))
        kartuWa.Controls.Add(pillWa)

        ' Bar tujuan + template
        kotakTujuan = BuatKartuPutih(Color.White)
        kotakTujuan.BackColor = PalLatar
        kotakTujuan.Radius = Px(10)
        kartuWa.Controls.Add(kotakTujuan)

        lblTujuanCap = Lb("Tujuan WhatsApp Pelanggan:", _fKecil, PalRedup, PalLatar)
        kotakTujuan.Controls.Add(lblTujuanCap)

        lblTujuanNomor = Lb("-", _fMonoBold, PalTeks, PalLatar)
        kotakTujuan.Controls.Add(lblTujuanNomor)

        badgeTemplate = BuatBadge("Template: Nota Masuk", PalUnguLatar, PalUnguTepi, PalUnguTeks, PalLatar, Px(10))
        kotakTujuan.Controls.Add(badgeTemplate)

        ' Pratinjau gelembung chat
        kotakChat = BuatKartuPutih(Color.White)
        kotakChat.BackColor = PalChatLatar
        kotakChat.Radius = Px(10)
        kartuWa.Controls.Add(kotakChat)

        lblChatCap = Lb("Preview Pesan WhatsApp:", _fKecilBold, PalRedup, PalChatLatar)
        kotakChat.Controls.Add(lblChatCap)

        lblChatHint = Lb("Siap kirim 1 klik", _fKecil, PalRedup, PalChatLatar)
        kotakChat.Controls.Add(lblChatHint)

        bubbleWa = BuatKartuPutih(PalChatLatar)
        bubbleWa.BackColor = PalChatBubble
        bubbleWa.WarnaTepi = PalChatBubbleTepi
        bubbleWa.Radius = Px(10)
        kotakChat.Controls.Add(bubbleWa)

        txtPesanWa = New TextBox()
        txtPesanWa.Multiline = True
        txtPesanWa.ReadOnly = True
        txtPesanWa.WordWrap = True
        txtPesanWa.BorderStyle = BorderStyle.None
        txtPesanWa.ScrollBars = ScrollBars.Vertical
        txtPesanWa.BackColor = PalChatBubble
        txtPesanWa.ForeColor = PalTeks
        txtPesanWa.Font = _fChat
        txtPesanWa.TabStop = False
        bubbleWa.Controls.Add(txtPesanWa)

        btnSalin = New TrxTombol()
        btnSalin.Text = "Salin Teks Nota"
        btnSalin.Gaya = GayaTrxTombol.Sekunder
        btnSalin.Radius = Px(10)
        kartuWa.Controls.Add(btnSalin)
        tipAlat.SetToolTip(btnSalin, "Salin teks nota ke clipboard untuk ditempel di WA Desktop")

        btnBukaWa = New TrxTombol()
        btnBukaWa.Text = "Buka WhatsApp & Kirim (wa.me)"
        btnBukaWa.Gaya = GayaTrxTombol.Utama
        btnBukaWa.Radius = Px(10)
        kartuWa.Controls.Add(btnBukaWa)

        garisWa = New Panel()
        garisWa.BackColor = PalTepi
        kartuWa.Controls.Add(garisWa)

        lblTandaiCap = Lb("Sudah kirim via WA Desktop setelah salin teks?", _fKecil, PalRedup, Color.White)
        lblTandaiCap.AutoEllipsis = True
        kartuWa.Controls.Add(lblTandaiCap)

        lnkTandai = New LinkLabel()
        lnkTandai.AutoSize = False
        lnkTandai.UseMnemonic = False
        lnkTandai.Font = _fKecilBold
        lnkTandai.BackColor = Color.White
        lnkTandai.LinkColor = PalAksen
        lnkTandai.ActiveLinkColor = PalAksen
        lnkTandai.VisitedLinkColor = PalAksen
        lnkTandai.DisabledLinkColor = PalAbuTepi
        lnkTandai.LinkBehavior = LinkBehavior.HoverUnderline
        lnkTandai.Text = "Tandai Sudah WA " & TandaCentang
        UkurLabel(lnkTandai)
        kartuWa.Controls.Add(lnkTandai)
    End Sub

    Private Sub BangunKartuInfo()
        kartuInfo = BuatKartuPutih(PalLatar)
        pnlBody.Controls.Add(kartuInfo)

        lblInfoJudul = Lb("Informasi Order", _fBold, PalTeks, Color.White)
        kartuInfo.Controls.Add(lblInfoJudul)

        tlpInfo = New TableLayoutPanel()
        tlpInfo.BackColor = Color.White
        tlpInfo.Margin = Padding.Empty
        tlpInfo.ColumnCount = 2
        tlpInfo.RowCount = 4
        tlpInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.0F))
        tlpInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 64.0F))
        For i As Integer = 0 To 3
            tlpInfo.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(Px(24))))
        Next

        valNoNota = LabelTlp("-", _fMonoBold, PalAksen, True)
        valPelanggan = LabelTlp("-", _fBold, PalTeks, True)
        valLayanan = LabelTlp("-", _fReg, PalTeks, True)

        tlpInfo.Controls.Add(LabelTlp("No. Nota", _fReg, PalRedup, False), 0, 0)
        tlpInfo.Controls.Add(valNoNota, 1, 0)
        tlpInfo.Controls.Add(LabelTlp("Pelanggan", _fReg, PalRedup, False), 0, 1)
        tlpInfo.Controls.Add(valPelanggan, 1, 1)
        tlpInfo.Controls.Add(LabelTlp("Layanan", _fReg, PalRedup, False), 0, 2)
        tlpInfo.Controls.Add(valLayanan, 1, 2)
        tlpInfo.Controls.Add(LabelTlp("Status", _fReg, PalRedup, False), 0, 3)

        badgeStatusOrder = BuatBadge("-", PalAbuLatar, PalAbuTepi, PalAbuTeks, Color.White, Px(9))
        badgeStatusOrder.Anchor = AnchorStyles.Right
        badgeStatusOrder.Margin = Padding.Empty
        badgeStatusOrder.Size = New Size(Px(70), Px(20))
        tlpInfo.Controls.Add(badgeStatusOrder, 1, 3)

        kartuInfo.Controls.Add(tlpInfo)
    End Sub

    Private Sub BangunKartuBayar()
        kartuBayar = BuatKartuPutih(PalLatar)
        pnlBody.Controls.Add(kartuBayar)

        lblBayarJudul = Lb("Riwayat Bayar", _fBold, PalTeks, Color.White)
        kartuBayar.Controls.Add(lblBayarJudul)

        badgeJmlBayar = BuatBadge("0x", PalHijauLatar, PalHijauTepi, PalHijauTeks, Color.White, Px(9))
        kartuBayar.Controls.Add(badgeJmlBayar)

        pnlRiwayat = New Panel()
        pnlRiwayat.AutoScroll = True
        pnlRiwayat.BackColor = Color.White
        kartuBayar.Controls.Add(pnlRiwayat)

        tblRiwayat = New TableLayoutPanel()
        tblRiwayat.BackColor = Color.White
        tblRiwayat.Margin = Padding.Empty
        tblRiwayat.Dock = DockStyle.Top
        tblRiwayat.ColumnCount = 2
        tblRiwayat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
        tblRiwayat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
        pnlRiwayat.Controls.Add(tblRiwayat)
    End Sub

    Private Sub BangunToast()
        kartuToast = New TrxKartu()
        kartuToast.BackColor = PalToast
        kartuToast.WarnaTepi = PalToast
        kartuToast.WarnaLatarLuar = PalLatar
        kartuToast.ForeColor = Color.White
        kartuToast.Font = _fBold
        kartuToast.Radius = Px(10)
        kartuToast.Visible = False
        kartuUtama.Controls.Add(kartuToast)
    End Sub

    ' ------------------------------------------------------------------ Pabrik kecil

    Private Function BuatKartuPutih(latarLuar As Color) As TrxKartu
        Dim k As New TrxKartu()
        k.BackColor = Color.White
        k.WarnaTepi = PalTepi
        k.WarnaLatarLuar = latarLuar
        k.Radius = Px(12)
        Return k
    End Function

    Private Function BuatBadge(teks As String, latar As Color, tepi As Color, warnaTeks As Color,
                               latarLuar As Color, radius As Integer) As TrxKartu
        Dim b As New TrxKartu()
        b.BackColor = latar
        b.WarnaTepi = tepi
        b.WarnaLatarLuar = latarLuar
        b.ForeColor = warnaTeks
        b.Font = _fKecilBold
        b.Radius = radius
        b.Text = teks
        Return b
    End Function

    Private Sub TerapkanBadge(b As TrxKartu, teks As String, latar As Color, tepi As Color, warnaTeks As Color)
        b.BackColor = latar
        b.WarnaTepi = tepi
        b.ForeColor = warnaTeks
        b.Text = teks
    End Sub

    Private Function LebarBadge(b As TrxKartu) As Integer
        Return TextRenderer.MeasureText(b.Text, b.Font).Width + Px(22)
    End Function

    ''' <summary>Label satu baris (AutoSize False) berukuran sesuai teks.</summary>
    Private Function Lb(teks As String, f As Font, warna As Color, latar As Color) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.UseMnemonic = False
        l.Font = f
        l.ForeColor = warna
        l.BackColor = latar
        l.Text = teks
        UkurLabel(l)
        Return l
    End Function

    Private Sub UkurLabel(l As Label)
        Dim contoh As String = If(String.IsNullOrEmpty(l.Text), "Ag", l.Text)
        Dim ukuran As Size = TextRenderer.MeasureText(contoh, l.Font)
        l.Size = New Size(ukuran.Width + Px(6), ukuran.Height + Px(2))
    End Sub

    ''' <summary>Label untuk sel TableLayoutPanel (isi sel penuh, elipsis).</summary>
    Private Function LabelTlp(teks As String, f As Font, warna As Color, kanan As Boolean) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.Dock = DockStyle.Fill
        l.Margin = Padding.Empty
        l.UseMnemonic = False
        l.AutoEllipsis = True
        l.Font = f
        l.ForeColor = warna
        l.BackColor = Color.White
        l.TextAlign = If(kanan, ContentAlignment.MiddleRight, ContentAlignment.MiddleLeft)
        l.Text = teks
        Return l
    End Function

    ' ================================================================== Tata letak

    Private Sub SaatUkuranBerubah(sender As Object, e As EventArgs)
        If _siap Then SusunUlang()
    End Sub

    Private Sub SusunHeader(sender As Object, e As EventArgs)
        If Not _siap Then Return
        btnTutupX.Location = New Point(pnlHeader.ClientSize.Width - Px(16) - btnTutupX.Width, Px(14))
        Dim lebar As Integer = Math.Max(Px(100), btnTutupX.Left - Px(18) - Px(10))
        lblJudul.Width = lebar
        lblSubJudul.Width = lebar
    End Sub

    Private Sub SusunFooter(sender As Object, e As EventArgs)
        If Not _siap Then Return
        Dim w As Integer = pnlFooter.ClientSize.Width
        Dim tinggi As Integer = Px(40)
        Dim y As Integer = (pnlFooter.ClientSize.Height - tinggi) \ 2 + 1
        Dim lebarSelesai As Integer = Math.Min(Px(320), (w - Px(48)) \ 2)
        Dim lebarPelunasan As Integer = Math.Min(Px(270), w - Px(48) - lebarSelesai)
        btnSelesai.SetBounds(w - Px(16) - lebarSelesai, y, lebarSelesai, tinggi)
        btnPelunasan.SetBounds(Px(16), y, Math.Max(Px(100), lebarPelunasan), tinggi)
    End Sub

    Private Sub PosisikanKartu()
        If kartuUtama Is Nothing Then Return
        Dim lebar As Integer = Math.Max(Px(360), Math.Min(Px(940), ClientSize.Width - Px(32)))
        Dim tinggi As Integer = Math.Max(Px(360), Math.Min(Px(700), ClientSize.Height - Px(32)))
        kartuUtama.Size = New Size(lebar, tinggi)
        kartuUtama.Location = New Point(Math.Max(0, (ClientSize.Width - lebar) \ 2),
                                        Math.Max(0, (ClientSize.Height - tinggi) \ 2))
    End Sub

    ''' <summary>Susun 4 kartu di pnlBody: 2 kolom (kiri 5/12) bila lebar cukup, selain itu 1 kolom.</summary>
    Private Sub SusunUlang()
        If Not _siap OrElse _sedangMenyusun Then Return
        _sedangMenyusun = True
        pnlBody.SuspendLayout()
        Try
            pnlBody.AutoScrollPosition = New Point(0, 0)

            Dim m As Integer = Px(16)
            Dim gap As Integer = Px(14)
            Dim tersedia As Integer = pnlBody.ClientSize.Width
            If Not pnlBody.VerticalScroll.Visible Then tersedia -= SystemInformation.VerticalScrollBarWidth
            Dim lebar As Integer = Math.Max(Px(320), tersedia - 2 * m)

            Dim duaKolom As Boolean = (lebar >= Px(840))
            Dim lebarKiri As Integer = lebar
            Dim lebarKanan As Integer = lebar
            If duaKolom Then
                lebarKiri = CInt(Math.Round((lebar - gap) * 5.0 / 12.0))
                lebarKanan = lebar - gap - lebarKiri
            End If

            Dim hKiri As Integer = SusunKartuKiri(lebarKiri)
            Dim hWa As Integer = SusunKartuWa(lebarKanan)

            Dim sebelahan As Boolean = (lebarKanan >= Px(480))
            Dim lebarInfo As Integer = lebarKanan
            Dim lebarBayar As Integer = lebarKanan
            If sebelahan Then
                lebarInfo = (lebarKanan - gap) \ 2
                lebarBayar = lebarKanan - gap - lebarInfo
            End If
            Dim hInfo As Integer = SusunKartuInfo(lebarInfo)
            Dim hBayar As Integer = SusunKartuBayar(lebarBayar, hInfo)

            If duaKolom Then
                Dim xKanan As Integer = m + lebarKiri + gap
                Dim yInfo As Integer = m + hWa + gap
                kartuStruk.Location = New Point(m, m)
                kartuWa.Location = New Point(xKanan, m)
                kartuInfo.Location = New Point(xKanan, yInfo)
                If sebelahan Then
                    kartuBayar.Location = New Point(xKanan + lebarInfo + gap, yInfo)
                Else
                    kartuBayar.Location = New Point(xKanan, yInfo + hInfo + gap)
                End If
            Else
                Dim y As Integer = m
                kartuStruk.Location = New Point(m, y)
                y += hKiri + gap
                kartuWa.Location = New Point(m, y)
                y += hWa + gap
                kartuInfo.Location = New Point(m, y)
                If sebelahan Then
                    kartuBayar.Location = New Point(m + lebarInfo + gap, y)
                Else
                    kartuBayar.Location = New Point(m, y + hInfo + gap)
                End If
            End If
        Finally
            pnlBody.ResumeLayout(True)
            _sedangMenyusun = False
        End Try
    End Sub

    Private Function SusunKartuKiri(w As Integer) As Integer
        Dim pad As Integer = Px(14)
        Dim y As Integer = pad

        badgeNomor1.SetBounds(pad, y, Px(22), Px(22))
        lblJudul1.Location = New Point(pad + Px(30), y + (Px(22) - lblJudul1.Height) \ 2)
        Dim lebarCetak As Integer = LebarBadge(badgeCetak)
        badgeCetak.SetBounds(w - pad - lebarCetak, y, lebarCetak, Px(22))
        y += Px(22) + Px(12)

        Dim ukuran As Size = lblStruk.PreferredSize
        Dim lebarBox As Integer = Math.Max(Px(200), Math.Min(w - 2 * pad, ukuran.Width + Px(24)))
        Dim tinggiBox As Integer = ukuran.Height + Px(20)
        boxStruk.SetBounds((w - lebarBox) \ 2, y, lebarBox, tinggiBox)
        lblStruk.Location = New Point(Px(12), Px(10))
        y += tinggiBox + Px(12)

        Dim tinggiTombol As Integer = Px(40)
        Dim lebarPratinjau As Integer = Px(108)
        btnCetak.SetBounds(pad, y, w - 2 * pad - lebarPratinjau - Px(8), tinggiTombol)
        btnPratinjau.SetBounds(w - pad - lebarPratinjau, y, lebarPratinjau, tinggiTombol)
        y += tinggiTombol + pad

        kartuStruk.Size = New Size(w, y)
        Return y
    End Function

    Private Function SusunKartuWa(w As Integer) As Integer
        Dim pad As Integer = Px(14)
        Dim y As Integer = pad

        badgeNomor2.SetBounds(pad, y + Px(2), Px(22), Px(22))
        Dim xJudul As Integer = pad + Px(30)
        Dim lebarPill As Integer = LebarBadge(pillWa)
        pillWa.SetBounds(w - pad - lebarPill, y + Px(2), lebarPill, Px(22))
        Dim lebarTeks As Integer = Math.Max(Px(80), pillWa.Left - Px(8) - xJudul)
        lblJudul2.SetBounds(xJudul, y - Px(1), lebarTeks, lblJudul2.Height)
        lblSub2.SetBounds(xJudul, lblJudul2.Bottom, lebarTeks, lblSub2.Height)
        y += Math.Max(Px(26), lblJudul2.Height + lblSub2.Height) + Px(10)

        ' Bar tujuan + template
        Dim hTujuan As Integer = Px(50)
        kotakTujuan.SetBounds(pad, y, w - 2 * pad, hTujuan)
        lblTujuanCap.Location = New Point(Px(12), Px(6))
        Dim lebarTemplate As Integer = LebarBadge(badgeTemplate)
        badgeTemplate.SetBounds(kotakTujuan.Width - Px(12) - lebarTemplate, (hTujuan - Px(22)) \ 2, lebarTemplate, Px(22))
        lblTujuanNomor.SetBounds(Px(12), Px(6) + lblTujuanCap.Height,
                                 Math.Max(Px(60), badgeTemplate.Left - Px(20)), lblTujuanNomor.Height)
        y += hTujuan + Px(10)

        ' Gelembung chat
        Dim wChat As Integer = w - 2 * pad
        Dim hCap As Integer = lblChatCap.Height
        Dim hBubble As Integer = Px(140)
        Dim hChat As Integer = Px(8) + hCap + Px(6) + hBubble + Px(10)
        kotakChat.SetBounds(pad, y, wChat, hChat)
        lblChatCap.Location = New Point(Px(10), Px(8))
        lblChatHint.Location = New Point(wChat - Px(10) - lblChatHint.Width, Px(8))
        bubbleWa.SetBounds(Px(10), Px(8) + hCap + Px(6), wChat - Px(20), hBubble)
        txtPesanWa.SetBounds(Px(10), Px(8), bubbleWa.Width - Px(20), bubbleWa.Height - Px(16))
        y += hChat + Px(10)

        ' Tombol Salin + Buka wa.me
        Dim wBtn As Integer = w - 2 * pad - Px(8)
        Dim wSalin As Integer = CInt(Math.Round(wBtn * 5.0 / 12.0))
        btnSalin.SetBounds(pad, y, wSalin, Px(40))
        btnBukaWa.SetBounds(pad + wSalin + Px(8), y, wBtn - wSalin, Px(40))
        y += Px(40) + Px(12)

        ' Baris "Tandai Sudah WA"
        garisWa.SetBounds(pad, y, w - 2 * pad, 1)
        y += Px(9)
        lnkTandai.Location = New Point(w - pad - lnkTandai.Width, y)
        lblTandaiCap.SetBounds(pad, y, Math.Max(Px(60), lnkTandai.Left - pad - Px(6)), lblTandaiCap.Height)
        y += Math.Max(lblTandaiCap.Height, lnkTandai.Height) + pad

        kartuWa.Size = New Size(w, y)
        Return y
    End Function

    Private Function SusunKartuInfo(w As Integer) As Integer
        Dim pad As Integer = Px(14)
        lblInfoJudul.Location = New Point(pad, pad - Px(2))
        tlpInfo.SetBounds(pad, lblInfoJudul.Bottom + Px(6), w - 2 * pad, Px(24) * 4)
        Dim h As Integer = tlpInfo.Bottom + pad
        kartuInfo.Size = New Size(w, h)
        Return h
    End Function

    Private Function SusunKartuBayar(w As Integer, hTarget As Integer) As Integer
        Dim pad As Integer = Px(14)
        lblBayarJudul.Location = New Point(pad, pad - Px(2))
        Dim lebarJml As Integer = LebarBadge(badgeJmlBayar)
        badgeJmlBayar.SetBounds(w - pad - lebarJml, pad - Px(2), lebarJml, Px(20))
        Dim yList As Integer = lblBayarJudul.Bottom + Px(6)
        pnlRiwayat.SetBounds(pad, yList, w - 2 * pad, Math.Max(Px(40), hTarget - yList - pad))
        kartuBayar.Size = New Size(w, hTarget)
        Return hTarget
    End Function

    ' ================================================================== Siklus form

    Protected Overrides Sub OnLoad(e As EventArgs)
        If Owner IsNot Nothing Then
            Bounds = Owner.Bounds
        Else
            Bounds = Screen.FromControl(Me).WorkingArea
        End If
        MyBase.OnLoad(e)
        PosisikanKartu()
        SusunHeader(Me, EventArgs.Empty)
        SusunFooter(Me, EventArgs.Empty)
        MuatData()
        SusunUlang()
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        PosisikanKartu()
        SusunUlang()
        If _trx IsNot Nothing Then
            ActiveControl = btnCetak
            If _cetakOtomatis Then _tmrCetak.Start()   ' cetak +-180 ms setelah dialog tampil
        Else
            ActiveControl = btnSelesai
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If _siap Then PosisikanKartu()
    End Sub

    Private Sub SaatTimerCetak(sender As Object, e As EventArgs)
        _tmrCetak.Stop()
        JalankanCetak()
    End Sub

    Private Sub SaatTimerToast(sender As Object, e As EventArgs)
        _tmrToast.Stop()
        kartuToast.Visible = False
    End Sub

    ' ================================================================== Data

    Private Sub MuatData()
        _trx = Nothing
        Try
            _trx = TrxRepository.GetTransaksi(_noNota)
        Catch ex As Exception
            _pesanGagalMuat = ex.Message
        End Try

        If _trx Is Nothing Then
            TampilkanKosong()
        Else
            IsiSemua()
        End If
    End Sub

    Private Sub TampilkanKosong()
        Dim pesan As String = If(_pesanGagalMuat.Length > 0, _pesanGagalMuat, "Nota " & _noNota & " tidak ditemukan.")
        lblStruk.MaximumSize = New Size(Px(300), 0)
        lblStruk.Text = "Nota tidak dapat ditampilkan." & vbCrLf & vbCrLf & pesan

        btnCetak.Enabled = False
        btnPratinjau.Enabled = False
        btnSalin.Enabled = False
        btnBukaWa.Enabled = False
        lnkTandai.Enabled = False
        btnPelunasan.Visible = False

        TerapkanBadge(badgeCetak, "Tidak Tersedia", PalAbuLatar, PalAbuTepi, PalAbuTeks)
        TerapkanBadge(pillWa, "Tidak Tersedia", PalAbuLatar, PalAbuTepi, PalAbuTeks)
        SusunUlang()
    End Sub

    Private Sub IsiSemua()
        _baris = BuatBarisStruk(_trx)
        lblStruk.Text = String.Join(vbCrLf, _baris)

        If Not _sudahDicetak Then
            TerapkanBadge(badgeCetak, "Belum Dicetak", PalKuningLatar, PalKuningTepi, PalKuningTeks)
        End If

        _nomorWa = TrxHelper.FormatHpWa(_trx.HpCust)
        Dim tipe As String = TrxHelper.TipePesanUntuk(_trx.Status)
        _teksWa = TrxHelper.BuatPesanWa(_trx, Nothing, Nothing, tipe)   ' baris dipisah vbLf (jebakan 9)

        If tipe = TrxHelper.PesanSiapDiambil Then
            TerapkanBadge(badgeTemplate, "Template: Siap Diambil", PalBiruLatar, PalBiruTepi, PalBiruTeks)
        Else
            TerapkanBadge(badgeTemplate, "Template: Nota Masuk", PalUnguLatar, PalUnguTepi, PalUnguTeks)
        End If
        txtPesanWa.Text = _teksWa.Replace(vbLf, Environment.NewLine)

        IsiInfo()
        IsiRiwayat()
        IsiTombolPelunasan()
        IsiStatusWa()
    End Sub

    Private Sub IsiInfo()
        valNoNota.Text = _trx.NoNota

        Dim plg As String = _trx.NamaCust
        If Not String.IsNullOrWhiteSpace(_trx.HpCust) Then plg &= " (" & _trx.HpCust & ")"
        valPelanggan.Text = plg
        tipAlat.SetToolTip(valPelanggan, plg)

        Dim lay As String = _trx.NamaLayanan & " - " & TrxHelper.FormatQty(_trx.Qty) & " " & _trx.UnitLayanan
        If _trx.IsExpress Then lay &= " (Express)"
        valLayanan.Text = lay
        tipAlat.SetToolTip(valLayanan, lay)

        Select Case _trx.Status
            Case TrxKonstanta.StatusProses
                TerapkanBadge(badgeStatusOrder, "PROSES", PalUnguLatar, PalUnguTepi, PalUnguTeks)
            Case TrxKonstanta.StatusSelesai
                TerapkanBadge(badgeStatusOrder, "SELESAI", PalBiruLatar, PalBiruTepi, PalBiruTeks)
            Case TrxKonstanta.StatusDiambil
                TerapkanBadge(badgeStatusOrder, "DIAMBIL", PalHijauLatar, PalHijauTepi, PalHijauTeks)
            Case TrxKonstanta.StatusBatal
                TerapkanBadge(badgeStatusOrder, "BATAL", PalMerahLatar, PalMerahTepi, PalMerahTeks)
            Case Else
                TerapkanBadge(badgeStatusOrder, _trx.Status.ToUpperInvariant(), PalAbuLatar, PalAbuTepi, PalAbuTeks)
        End Select
        badgeStatusOrder.Width = LebarBadge(badgeStatusOrder)
    End Sub

    Private Sub IsiRiwayat()
        Dim daftar As List(Of PembayaranItem) = _trx.Pembayaran
        TerapkanBadge(badgeJmlBayar, daftar.Count.ToString(CultureInfo.InvariantCulture) & "x",
                      PalHijauLatar, PalHijauTepi, PalHijauTeks)

        tblRiwayat.SuspendLayout()
        Do While tblRiwayat.Controls.Count > 0
            tblRiwayat.Controls(0).Dispose()
        Loop
        tblRiwayat.RowStyles.Clear()

        If daftar.Count = 0 Then
            tblRiwayat.RowCount = 1
            tblRiwayat.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(Px(24))))
            Dim kosong As Label = LabelTlp("Belum ada pembayaran tercatat.", _fKecil, PalRedup, False)
            tblRiwayat.Controls.Add(kosong, 0, 0)
            tblRiwayat.SetColumnSpan(kosong, 2)
            tblRiwayat.Height = Px(24)
        Else
            tblRiwayat.RowCount = daftar.Count * 2
            For i As Integer = 0 To daftar.Count - 1
                Dim p As PembayaranItem = daftar(i)
                Dim metode As String = If(String.IsNullOrEmpty(p.Metode), "-", p.Metode.ToUpperInvariant())
                Dim kiri As Label = LabelTlp("#" & (i + 1).ToString(CultureInfo.InvariantCulture) & " " & TandaTitik & " " & metode,
                                             _fBold, PalTeks, False)
                Dim kanan As Label = LabelTlp(TrxHelper.FormatRupiah(p.Jumlah), _fBold, PalHijauTeks, True)
                Dim meta As String = p.TanggalBayar.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
                If Not String.IsNullOrWhiteSpace(p.Kasir) Then meta &= " " & TandaTitik & " " & p.Kasir
                Dim lm As Label = LabelTlp(meta, _fKecil, PalRedup, False)

                tblRiwayat.Controls.Add(kiri, 0, i * 2)
                tblRiwayat.Controls.Add(kanan, 1, i * 2)
                tblRiwayat.Controls.Add(lm, 0, i * 2 + 1)
                tblRiwayat.SetColumnSpan(lm, 2)
                tblRiwayat.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(Px(20))))
                tblRiwayat.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(Px(18))))
            Next
            tblRiwayat.Height = daftar.Count * (Px(20) + Px(18))
        End If
        tblRiwayat.ResumeLayout(True)
    End Sub

    Private Sub IsiTombolPelunasan()
        Dim tampil As Boolean = (_trx.SisaBayar > 0D AndAlso _trx.Status <> TrxKonstanta.StatusBatal)
        btnPelunasan.Visible = tampil
        If tampil Then
            btnPelunasan.Text = "+ Input Pelunasan (" & TrxHelper.FormatRupiah(_trx.SisaBayar) & ")"
        End If
    End Sub

    ''' <summary>Pill status WA, nomor tujuan, dan keadaan tombol WA dari _trx + _nomorWa.</summary>
    Private Sub IsiStatusWa()
        If _trx Is Nothing Then Return

        Dim batal As Boolean = (_trx.Status = TrxKonstanta.StatusBatal)
        Dim adaNomor As Boolean = (_nomorWa.Length > 0 AndAlso _nomorWa.Length <= PanjangHpMaksWa)

        If batal Then
            TerapkanBadge(pillWa, "Nota Dibatalkan", PalAbuLatar, PalAbuTepi, PalAbuTeks)
        ElseIf _trx.StatusWa = TrxKonstanta.WaBelum Then
            TerapkanBadge(pillWa, "Belum Dikirim", PalKuningLatar, PalKuningTepi, PalKuningTeks)
        ElseIf _trx.StatusWa = TrxKonstanta.WaTerkirim Then
            TerapkanBadge(pillWa, "Terkirim" & TeksJamKirim(), PalHijauLatar, PalHijauTepi, PalHijauTeks)
        Else
            TerapkanBadge(pillWa, "Tanpa WA", PalAbuLatar, PalAbuTepi, PalAbuTeks)
        End If

        lblTujuanNomor.Text = If(adaNomor, _nomorWa, "Tanpa No. WA")
        lblTujuanNomor.ForeColor = If(adaNomor, PalTeks, PalMerahTeks)

        btnBukaWa.Enabled = (adaNomor AndAlso Not batal)
        lnkTandai.Enabled = (adaNomor AndAlso Not batal AndAlso _trx.StatusWa = TrxKonstanta.WaBelum)
        SusunUlang()
    End Sub

    Private Function TeksJamKirim() As String
        If Not _trx.WaSentAt.HasValue Then Return ""
        Dim d As DateTime = _trx.WaSentAt.Value
        If d.Date = DateTime.Now.Date Then
            Return " " & d.ToString("HH:mm", CultureInfo.InvariantCulture) & " WIB"
        End If
        Return " " & TrxHelper.FormatEstimasiPendek(d) & " WIB"
    End Function

    ' ================================================================== Teks struk

    ''' <summary>Seluruh baris struk (HANDOFF 6.4), lebar LebarKolom. Dipakai pratinjau layar dan cetak.</summary>
    Private Shared Function BuatBarisStruk(t As TransaksiItem) As List(Of String)
        Dim b As New List(Of String)()
        Dim garis As String = New String("-"c, LebarKolom)

        TambahTengah(b, TrxHelper.OutletNama)
        TambahTengah(b, TrxHelper.OutletAlamat)
        TambahTengah(b, "WA Outlet: " & TrxHelper.OutletWa)
        b.Add(garis)

        TambahBungkus(b, "Nota   : ", t.NoNota)
        TambahBungkus(b, "Masuk  : ", FormatWaktu(t.TanggalTrx))
        TambahBungkus(b, "Selesai: ", If(t.TanggalEstimasi.HasValue, FormatWaktu(t.TanggalEstimasi.Value), "-"))
        TambahBungkus(b, "Plg    : ", t.NamaCust)
        TambahBungkus(b, "Kasir  : ", t.NamaKasir)
        b.Add(garis)

        TambahBungkus(b, "", t.NamaLayanan & If(t.IsExpress, " [EXPRESS]", ""))
        Dim biaya As Decimal = TrxHelper.HitungBiayaLayanan(t.Qty, t.HargaSatuan)
        b.Add(KiriKanan(TrxHelper.FormatQty(t.Qty) & " " & t.UnitLayanan & " x " & TrxHelper.FormatRupiah(t.HargaSatuan),
                        TrxHelper.FormatRupiah(biaya)))
        b.Add(KiriKanan("Diskon", "- " & TrxHelper.FormatRupiah(t.Diskon)))
        b.Add(garis)

        b.Add(KiriKanan("TOTAL TAGIHAN", TrxHelper.FormatRupiah(t.TotalHarga)))
        Dim metode As String = TrxHelper.MetodeTerakhir(t)
        Dim labelBayar As String = "Dibayar"
        If metode.Length > 0 Then labelBayar &= " (" & metode.ToUpperInvariant() & ")"
        b.Add(KiriKanan(labelBayar, TrxHelper.FormatRupiah(t.TotalBayar)))
        If t.SisaBayar > 0D Then
            b.Add(KiriKanan("Sisa Tagihan", TrxHelper.FormatRupiah(t.SisaBayar)))
        Else
            b.Add(KiriKanan("Kembalian", TrxHelper.FormatRupiah(t.Kembalian)))
        End If
        b.Add(Tengah(TeksStempel(t)))

        If Not String.IsNullOrWhiteSpace(t.Catatan) Then TambahBungkus(b, "Catatan: ", t.Catatan)
        b.Add(garis)

        TambahTengah(b, "Simpan nota ini saat pengambilan.")
        TambahTengah(b, "Terima kasih telah mempercayakan cucian Anda!")
        Return b
    End Function

    Private Shared Function TeksStempel(t As TransaksiItem) As String
        If t.Status = TrxKonstanta.StatusBatal Then Return "[DIBATALKAN]"
        Select Case t.StatusPembayaran
            Case TrxKonstanta.BayarLunas
                Return "[LUNAS]"
            Case TrxKonstanta.BayarCicilan
                Return "[CICILAN / DP]"
            Case Else
                Return "[BELUM LUNAS]"
        End Select
    End Function

    Private Shared Function FormatWaktu(d As DateTime) As String
        Return d.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    End Function

    ''' <summary>Kiri rata kiri, kanan rata kanan, total lebar LebarKolom (kiri dipotong bila terlalu panjang).</summary>
    Private Shared Function KiriKanan(kiri As String, kanan As String) As String
        Dim ruang As Integer = Math.Max(1, LebarKolom - kanan.Length)
        If kiri.Length >= ruang Then kiri = kiri.Substring(0, Math.Max(0, ruang - 1))
        Return kiri.PadRight(ruang) & kanan
    End Function

    Private Shared Function Tengah(teks As String) As String
        If teks.Length >= LebarKolom Then Return teks
        Return New String(" "c, (LebarKolom - teks.Length) \ 2) & teks
    End Function

    Private Shared Sub TambahTengah(daftar As List(Of String), teks As String)
        Dim potongan As New List(Of String)()
        TambahBungkus(potongan, "", teks)
        For Each s As String In potongan
            daftar.Add(Tengah(s))
        Next
    End Sub

    ''' <summary>Tambah teks dengan awalan; bila melebihi LebarKolom dibungkus per kata, lanjutan sejajar awalan.</summary>
    Private Shared Sub TambahBungkus(daftar As List(Of String), awalan As String, teks As String)
        Dim sisa As String = If(teks, "").Replace(vbCrLf, " ").Replace(vbCr, " ").Replace(vbLf, " ").Trim()
        If sisa.Length = 0 Then
            daftar.Add(awalan.TrimEnd())
            Return
        End If

        Dim lanjut As String = New String(" "c, awalan.Length)
        Dim prefiks As String = awalan
        Do While sisa.Length > 0
            Dim ruang As Integer = Math.Max(8, LebarKolom - prefiks.Length)
            Dim potong As Integer
            If sisa.Length <= ruang Then
                potong = sisa.Length
            Else
                potong = sisa.LastIndexOf(" "c, ruang)
                If potong <= 0 Then potong = ruang
            End If
            daftar.Add(prefiks & sisa.Substring(0, potong).TrimEnd())
            sisa = sisa.Substring(potong).TrimStart()
            prefiks = lanjut
        Loop
    End Sub

    ' ================================================================== Cetak (K8)

    Private Function BuatDokumenCetak() As PrintDocument
        Dim doc As New PrintDocument()
        doc.DocumentName = "Nota " & _trx.NoNota
        Dim tinggi As Integer = Math.Max(300, _baris.Count * TinggiBarisCetak + 80)
        doc.DefaultPageSettings.PaperSize = New PaperSize("Thermal80", LebarKertas, tinggi)
        doc.DefaultPageSettings.Margins = New Margins(10, 10, 10, 10)
        AddHandler doc.BeginPrint, AddressOf SaatMulaiCetak
        AddHandler doc.PrintPage, AddressOf SaatCetakHalaman
        Return doc
    End Function

    Private Sub SaatMulaiCetak(sender As Object, e As PrintEventArgs)
        _indeksCetak = 0
    End Sub

    Private Sub SaatCetakHalaman(sender As Object, e As PrintPageEventArgs)
        Using f As New Font("Consolas", 9.0F, FontStyle.Regular)
            Using sf As StringFormat = StringFormat.GenericTypographic
                Dim tinggiBaris As Single = f.GetHeight(e.Graphics)
                Dim x As Single = e.MarginBounds.Left
                Dim y As Single = e.MarginBounds.Top
                Do While _indeksCetak < _baris.Count
                    If y > e.MarginBounds.Top AndAlso y + tinggiBaris > e.MarginBounds.Bottom Then
                        e.HasMorePages = True
                        Return
                    End If
                    e.Graphics.DrawString(_baris(_indeksCetak), f, Brushes.Black, x, y, sf)
                    y += tinggiBaris
                    _indeksCetak += 1
                Loop
            End Using
        End Using
        e.HasMorePages = False
    End Sub

    Private Sub JalankanCetak()
        If _trx Is Nothing OrElse _baris.Count = 0 Then Return
        Try
            If PrinterSettings.InstalledPrinters.Count = 0 Then
                TampilkanToastLokal("Tidak ada printer terpasang. Pasang printer lalu coba lagi.", True)
                Return
            End If

            Using doc As PrintDocument = BuatDokumenCetak()
                If Not doc.PrinterSettings.IsValid Then
                    TampilkanToastLokal("Printer default Windows tidak valid. Atur printer default lalu coba lagi.", True)
                    Return
                End If
                doc.PrintController = New StandardPrintController()
                TampilkanToastLokal("Mencetak struk thermal (80mm)...", False)
                doc.Print()
            End Using
            TandaiDicetak()
        Catch ex As Exception
            TampilkanToastLokal("Gagal mencetak: " & ex.Message, True)
        End Try
    End Sub

    Private Sub TandaiDicetak()
        _sudahDicetak = True
        TerapkanBadge(badgeCetak, "Sudah Dicetak " & TandaCentang, PalHijauLatar, PalHijauTepi, PalHijauTeks)
        SusunUlang()
    End Sub

    ' ================================================================== Handler tombol

    Private Sub btnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
        JalankanCetak()
    End Sub

    Private Sub btnPratinjau_Click(sender As Object, e As EventArgs) Handles btnPratinjau.Click
        If _trx Is Nothing Then Return
        Try
            Using doc As PrintDocument = BuatDokumenCetak()
                Using dlgPratinjau As New PrintPreviewDialog()
                    dlgPratinjau.Document = doc
                    dlgPratinjau.StartPosition = FormStartPosition.CenterScreen
                    dlgPratinjau.Size = New Size(Px(560), Px(760))
                    dlgPratinjau.ShowDialog(Me)
                End Using
            End Using
        Catch ex As Exception
            TampilkanToastLokal("Pratinjau gagal: " & ex.Message, True)
        End Try
    End Sub

    Private Sub btnSalin_Click(sender As Object, e As EventArgs) Handles btnSalin.Click
        If _trx Is Nothing OrElse _teksWa.Length = 0 Then Return
        Try
            Clipboard.SetText(_teksWa.Replace(vbLf, Environment.NewLine))
            TampilkanToastLokal("Teks nota disalin! Silakan paste (Ctrl+V) di WhatsApp Desktop.", False)
        Catch ex As Exception
            TampilkanToastLokal("Gagal menyalin teks: " & ex.Message, True)
        End Try
    End Sub

    Private Sub btnBukaWa_Click(sender As Object, e As EventArgs) Handles btnBukaWa.Click
        If _trx Is Nothing OrElse _nomorWa.Length = 0 Then Return

        ' wa.me: nomor hanya digit; teks lewat Uri.EscapeDataString (newline -> %0A), jebakan 9
        Dim url As String = "https://wa.me/" & _nomorWa & "?text=" & Uri.EscapeDataString(_teksWa)
        Try
            Process.Start(New ProcessStartInfo(url) With {.UseShellExecute = True})
        Catch ex As Exception
            TampilkanToastLokal("Tidak bisa membuka WhatsApp: " & ex.Message, True)
            Return
        End Try

        ' K9: penandaan terkirim terjadi saat tombol ditekan, hanya bila masih ada baris pending
        If _trx.StatusWa = TrxKonstanta.WaBelum Then
            TandaiTerkirimDiDb("Membuka WhatsApp. Nota ditandai sudah dikirim.")
        Else
            TampilkanToastLokal("Membuka WhatsApp...", False)
        End If
    End Sub

    Private Sub lnkTandai_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkTandai.LinkClicked
        If _trx Is Nothing Then Return
        TandaiTerkirimDiDb("Nota ditandai sudah dikirim via WhatsApp.")
    End Sub

    Private Sub btnPelunasan_Click(sender As Object, e As EventArgs) Handles btnPelunasan.Click
        MintaPelunasan = True
        DialogResult = DialogResult.OK
    End Sub

    ''' <summary>UPDATE baris pending transaksi_wa lewat repository (K9/K16), lalu segarkan pill/tombol.</summary>
    Private Sub TandaiTerkirimDiDb(pesanSukses As String)
        If KasirAktif Is Nothing Then
            TampilkanToastLokal("Sesi kasir tidak ditemukan. Silakan login ulang.", True)
            Return
        End If

        Try
            TrxRepositoryTulis.TandaiWaTerkirim(_noNota, KasirAktif.Id_Kasir)
            ButuhSegarkan = True
        Catch ex As Exception
            TampilkanToastLokal(ex.Message, True)
            Return
        End Try

        Try
            Dim baru As TransaksiItem = TrxRepository.GetTransaksi(_noNota)
            If baru IsNot Nothing Then _trx = baru
        Catch ex As Exception
            TampilkanToastLokal("Tersimpan, tetapi gagal memuat ulang status: " & ex.Message, True)
            Return
        End Try

        IsiStatusWa()
        TampilkanToastLokal(pesanSukses, False)
    End Sub

    ' ================================================================== Toast lokal (K11)

    Private Sub TampilkanToastLokal(pesan As String, Optional gagal As Boolean = False)
        If kartuToast Is Nothing Then Return
        Dim warna As Color = If(gagal, PalToastGagal, PalToast)
        kartuToast.BackColor = warna
        kartuToast.WarnaTepi = warna
        kartuToast.Text = pesan

        Dim lebarMaks As Integer = Math.Max(Px(200), kartuUtama.ClientSize.Width - Px(60))
        Dim lebar As Integer = Math.Min(lebarMaks, TextRenderer.MeasureText(pesan, kartuToast.Font).Width + Px(36))
        Dim tinggi As Integer = Px(36)
        kartuToast.SetBounds((kartuUtama.ClientSize.Width - lebar) \ 2,
                             kartuUtama.ClientSize.Height - pnlFooter.Height - tinggi - Px(20),
                             lebar, tinggi)
        kartuToast.Visible = True
        kartuToast.BringToFront()

        _tmrToast.Stop()
        _tmrToast.Interval = If(gagal, 5000, 3000)
        _tmrToast.Start()
    End Sub

End Class

' ============================================================================
'  Penyambung ke form Transaksi (Partial Class; tanpa Inherits)
' ============================================================================
Partial Class Transaksi

    ''' <summary>
    ''' Titik sambung dari Transaksi.Input.vb (setelah simpan) dan Unit 11 (tombol Nota).
    ''' Pemilik dialog = TopLevelControl (A44): form ini tertanam di panel MenuUtama.
    ''' </summary>
    Private Sub TampilkanStruk(noNota As String, cetakOtomatis As Boolean)
        Dim mintaBayar As Boolean = False
        Using dlg As New FormStrukNota(noNota, cetakOtomatis)
            dlg.ShowDialog(TopLevelControl)
            mintaBayar = dlg.MintaPelunasan
        End Using

        Try
            PerbaruiBadgeWa()
            MuatUlangDaftar()
        Catch ex As Exception
            TampilkanToast(ex.Message, True)
        End Try

        If mintaBayar Then BukaDialogBayar(noNota)
    End Sub

    ' Titik sambung Unit 12 (FormBayarCicilan): implementasi = Private Sub bersignature SAMA di berkas lain.
    Partial Private Sub BukaDialogBayar(noNota As String)
    End Sub

End Class
