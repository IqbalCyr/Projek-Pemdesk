' ============================================================================
'  Transaksi.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 6: shell)
'  Isi : kerangka form (header, dua sub-tab, badge "n Belum WA", toast, F2,
'        muat ulang di VisibleChanged). TANPA isi tab; isi tab dibuat unit
'        berikutnya lewat "titik sambung" (Partial Private Sub) di bagian bawah.
'  Butuh : Transaksi.Designer.vb, TrxRepository.vb (CountBelumWa, FilterSemua,
'          FilterBelumWa), Module Sesi (KasirAktif), UiHelper (BuatRoundedPath).
'  Catatan desain (lihat HANDOFF.md):
'    - K2  : kontrol dibangun lewat kode; Designer minimal.
'    - K10 : TopLevel=False, FormBorderStyle=None, Dock=Fill di konstruktor.
'    - B3  : form default instance hidup terus -> data dimuat ulang di
'            VisibleChanged, bukan hanya Load.
'    - K11 : tanpa MsgBox; pesan lewat toast.
'    - Ukuran kontrol diskalakan lewat Px() (DPI), AutoScaleMode = None.
' ============================================================================
Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Windows.Forms

Public Class Transaksi

    Private Enum NamaTab
        TabInput
        TabDaftar
    End Enum

    ' --- Palet (A1: teal aplikasi; §6.9) ---
    Private ReadOnly WarnaLatar As Color = Color.FromArgb(245, 247, 250)
    Private ReadOnly WarnaAksen As Color = Color.FromArgb(142, 68, 173)
    Private ReadOnly WarnaTeksUtama As Color = Color.FromArgb(15, 23, 42)
    Private ReadOnly WarnaTeksSekunder As Color = Color.FromArgb(71, 85, 105)
    Private ReadOnly WarnaTeksRedup As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly WarnaSwitch As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly WarnaSwitchHover As Color = Color.FromArgb(203, 213, 225)
    Private ReadOnly WarnaSukses As Color = Color.FromArgb(30, 41, 59)
    Private ReadOnly WarnaGagal As Color = Color.FromArgb(225, 29, 72)
    Private ReadOnly WarnaBadgeLatar As Color = Color.FromArgb(254, 243, 199)
    Private ReadOnly WarnaBadgeTeks As Color = Color.FromArgb(146, 64, 14)

    ' --- Kontrol kerangka (dibuat di BangunKerangka) ---
    Private WithEvents pnlHeader As Panel
    Private WithEvents pnlSwitch As FlowLayoutPanel
    Private WithEvents btnTabInput As Button
    Private WithEvents btnTabDaftar As Button
    Private WithEvents lblBadgeWa As Label
    Private lblJudul As Label
    Private lblSubjudul As Label
    Private lblHintF2 As Label
    Private pnlIsi As Panel
    Private WithEvents lblToast As Label
    Private WithEvents tmrToast As System.Windows.Forms.Timer

    ''' <summary>Panel isi tab Input (diisi Unit 7).</summary>
    Friend pnlInput As Panel
    ''' <summary>Panel isi tab Daftar (diisi Unit 7/11).</summary>
    Friend pnlDaftar As Panel

    Private _tabAktif As NamaTab = NamaTab.TabInput
    Private _sedangMemuat As Boolean = False
    Private _idKasirTerakhir As Integer = -1
    Private _jumlahBelumWa As Integer = 0

    ' ------------------------------------------------------------------ Konstruktor

    Public Sub New()
        InitializeComponent()

        ' K10: diatur sendiri sebagai pengaman walau MenuUtama.TampilkanForm juga mengaturnya.
        TopLevel = False
        FormBorderStyle = FormBorderStyle.None
        Dock = DockStyle.Fill
        BackColor = WarnaLatar
        DoubleBuffered = True

        BangunKerangka()
        BangunUiInput(pnlInput)
        BangunUiDaftar(pnlDaftar)
        TerapkanTab()
    End Sub

    ' ------------------------------------------------------------------ API publik / Friend

    ''' <summary>Skalakan piksel (basis 96 DPI) menurut DPI form. Dipakai juga unit UI berikutnya.</summary>
    Friend Function Px(nilai As Integer) As Integer
        Return CInt(Math.Round(nilai * DeviceDpi / 96.0))
    End Function

    ''' <summary>users.id_user kasir aktif; 0 bila tidak ada sesi (repository menolak 0).</summary>
    Friend ReadOnly Property IdKasir As Integer
        Get
            If KasirAktif Is Nothing Then Return 0
            Return KasirAktif.Id_Kasir
        End Get
    End Property

    ''' <summary>Nama lengkap kasir aktif; "" bila tidak ada sesi.</summary>
    Friend ReadOnly Property NamaKasir As String
        Get
            If KasirAktif Is Nothing Then Return ""
            Return If(KasirAktif.Namalengkap, "")
        End Get
    End Property

    ''' <summary>Jumlah nota non-batal dengan pesan WA pending (nilai terakhir dari PerbaruiBadgeWa).</summary>
    Friend ReadOnly Property JumlahBelumWa As Integer
        Get
            Return _jumlahBelumWa
        End Get
    End Property

    ''' <summary>True bila tab Input sedang aktif.</summary>
    Friend ReadOnly Property DiTabInput As Boolean
        Get
            Return _tabAktif = NamaTab.TabInput
        End Get
    End Property

    ''' <summary>Dipakai F2 dan tombol sub-tab: tampilkan tab Input (tidak mengosongkan form).</summary>
    Public Sub BukaTabInput()
        PindahTab(NamaTab.TabInput, "")
    End Sub

    ''' <summary>
    ''' Tampilkan tab Daftar. filter: FilterSemua | FilterBelumWa | proses | selesai | diambil | batal
    ''' (nilai yang dipahami TrxRepository.GetDaftar).
    ''' </summary>
    Public Sub BukaTabDaftar(Optional filter As String = TrxRepository.FilterSemua)
        PindahTab(NamaTab.TabDaftar, filter)
    End Sub

    ''' <summary>
    ''' Hitung ulang badge "n Belum WA" dari DB. Panggil setelah simpan nota, Selesai,
    ''' pelunasan, Kirim WA, atau Batal. Kegagalan DB ditampilkan sebagai toast.
    ''' </summary>
    Friend Sub PerbaruiBadgeWa()
        Try
            Dim n As Integer = TrxRepository.CountBelumWa()
            _jumlahBelumWa = n
            lblBadgeWa.Text = n.ToString(CultureInfo.InvariantCulture) & " Belum WA"
            lblBadgeWa.Visible = n > 0
        Catch ex As Exception
            lblBadgeWa.Visible = False
            TampilkanToast(ex.Message, True)
        End Try
    End Sub

    ''' <summary>Toast kecil di bawah form (K11). gagal=True memakai warna merah dan tampil lebih lama.</summary>
    Public Sub TampilkanToast(pesan As String, Optional gagal As Boolean = False)
        If String.IsNullOrWhiteSpace(pesan) Then Return

        lblToast.BackColor = If(gagal, WarnaGagal, WarnaSukses)
        lblToast.Text = pesan

        Dim sisiPadding As Integer = Px(16)
        Dim maks As Integer = Math.Max(Px(240), Math.Min(Px(640), ClientSize.Width - Px(40)))
        Dim ukuran As Size = TextRenderer.MeasureText(pesan, lblToast.Font,
                                 New Size(maks - sisiPadding * 2, 0),
                                 TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
        lblToast.Size = New Size(Math.Min(maks, ukuran.Width + sisiPadding * 2 + 2),
                                 ukuran.Height + Px(20) + 2)
        PosisiToast()
        lblToast.Visible = True
        lblToast.BringToFront()

        tmrToast.Stop()
        tmrToast.Interval = If(gagal, 5000, 3000)
        tmrToast.Start()
    End Sub

    ' ------------------------------------------------------------------ Pembangun kerangka

    Private Sub BangunKerangka()
        SuspendLayout()

        ' --- Panel isi (menampung dua panel tab) ---
        pnlIsi = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = WarnaLatar,
            .Padding = New Padding(Px(20), 0, Px(20), Px(16))}

        pnlInput = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = WarnaLatar,
            .AutoScroll = True,
            .Name = "pnlInput"}
        pnlDaftar = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = WarnaLatar,
            .Visible = False,
            .Name = "pnlDaftar"}
        pnlIsi.Controls.Add(pnlInput)
        pnlIsi.Controls.Add(pnlDaftar)

        ' --- Header ---
        pnlHeader = New Panel With {
            .Dock = DockStyle.Top,
            .Height = Px(110),
            .BackColor = WarnaLatar}

        lblJudul = New Label With {
            .AutoSize = True,
            .Text = "Transaksi Kasir (POS)",
            .Font = New Font("Calibri", 20.0F, FontStyle.Bold),
            .ForeColor = WarnaTeksUtama,
            .UseMnemonic = False,
            .Location = New Point(Px(20), Px(10))}

        lblSubjudul = New Label With {
            .AutoSize = False,
            .Text = "Simpan & cetak nota terlebih dahulu, lalu kirim WhatsApp (wa.me) langsung " &
                    "atau simpan ke antrean WA saat counter ramai",
            .Font = New Font("Calibri", 10.5F),
            .ForeColor = WarnaTeksRedup,
            .UseMnemonic = False,
            .Location = New Point(Px(20), Px(52)),
            .Size = New Size(Px(480), Px(42))}

        pnlSwitch = New FlowLayoutPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .BackColor = WarnaSwitch,
            .Padding = New Padding(Px(4)),
            .Margin = New Padding(0)}

        btnTabInput = BuatTombolTab("Input Transaksi Baru (POS)")
        btnTabDaftar = BuatTombolTab("Daftar & Manajemen Nota")

        lblBadgeWa = New Label With {
            .AutoSize = True,
            .Text = "0 Belum WA",
            .Font = New Font("Calibri", 9.0F, FontStyle.Bold),
            .ForeColor = WarnaBadgeTeks,
            .BackColor = WarnaBadgeLatar,
            .Padding = New Padding(Px(8), Px(2), Px(8), Px(2)),
            .Margin = New Padding(Px(8), Px(8), Px(8), 0),
            .UseMnemonic = False,
            .Cursor = Cursors.Hand,
            .Visible = False}

        pnlSwitch.Controls.Add(btnTabInput)
        pnlSwitch.Controls.Add(btnTabDaftar)
        pnlSwitch.Controls.Add(lblBadgeWa)

        lblHintF2 = New Label With {
            .AutoSize = True,
            .Text = "Tekan F2 untuk Transaksi Baru",
            .Font = New Font("Calibri", 9.0F),
            .ForeColor = WarnaTeksRedup,
            .UseMnemonic = False}

        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Controls.Add(lblSubjudul)
        pnlHeader.Controls.Add(pnlSwitch)
        pnlHeader.Controls.Add(lblHintF2)

        ' --- Toast (melayang; tidak di-dock) ---
        lblToast = New Label With {
            .AutoSize = False,
            .Visible = False,
            .Font = New Font("Calibri", 11.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .BackColor = WarnaSukses,
            .Padding = New Padding(Px(16), Px(10), Px(16), Px(10)),
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseMnemonic = False}
        tmrToast = New System.Windows.Forms.Timer()

        ' Urutan Add penting untuk docking: Fill dulu, lalu Top.
        Controls.Add(pnlIsi)
        Controls.Add(pnlHeader)
        Controls.Add(lblToast)

        ResumeLayout(True)
        TataLetakHeader()
    End Sub

    Private Function BuatTombolTab(teks As String) As Button
        Dim b As New Button()
        b.AutoSize = True
        b.AutoSizeMode = AutoSizeMode.GrowAndShrink
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0
        b.Font = New Font("Calibri", 10.5F, FontStyle.Bold)
        b.Margin = New Padding(0)
        b.MinimumSize = New Size(0, Px(38))
        b.Padding = New Padding(Px(16), 0, Px(16), 0)
        b.Text = teks
        b.TextAlign = ContentAlignment.MiddleCenter
        b.UseMnemonic = False
        b.UseVisualStyleBackColor = False
        b.Cursor = Cursors.Hand
        Return b
    End Function

    ' Switcher & hint rata kanan; subjudul mengisi sisa lebar di kiri (membungkus ke 2 baris).
    Private Sub TataLetakHeader()
        If pnlHeader Is Nothing OrElse pnlSwitch Is Nothing Then Return

        Dim kanan As Integer = pnlHeader.ClientSize.Width - Px(20)
        pnlSwitch.Location = New Point(kanan - pnlSwitch.Width, Px(10))
        lblHintF2.Location = New Point(kanan - lblHintF2.Width, pnlSwitch.Bottom + Px(6))
        lblSubjudul.Width = Math.Max(Px(240), pnlSwitch.Left - Px(40) - lblSubjudul.Left)
    End Sub

    Private Sub TerapkanTab()
        Dim input As Boolean = (_tabAktif = NamaTab.TabInput)
        GayaTab(btnTabInput, input)
        GayaTab(btnTabDaftar, Not input)
        pnlInput.Visible = input
        pnlDaftar.Visible = Not input
    End Sub

    Private Sub GayaTab(btn As Button, aktif As Boolean)
        Dim latar As Color = If(aktif, WarnaAksen, WarnaSwitch)
        Dim hover As Color = If(aktif, WarnaAksen, WarnaSwitchHover)
        btn.BackColor = latar
        btn.ForeColor = If(aktif, Color.White, WarnaTeksSekunder)
        btn.FlatAppearance.MouseOverBackColor = hover
        btn.FlatAppearance.MouseDownBackColor = hover
    End Sub

    Private Sub PosisiToast()
        If lblToast Is Nothing Then Return
        lblToast.Left = Math.Max(0, (ClientSize.Width - lblToast.Width) \ 2)
        lblToast.Top = Math.Max(0, ClientSize.Height - lblToast.Height - Px(24))
    End Sub

    ' Pindah tab. filter hanya berarti untuk tab Daftar; "" = pertahankan filter terakhir.
    Private Sub PindahTab(tab As NamaTab, filter As String)
        _tabAktif = tab
        TerapkanTab()
        If tab = NamaTab.TabInput Then
            JalankanAman(Sub() SaatTabInputDibuka())
        Else
            JalankanAman(Sub() SaatTabDaftarDibuka(filter))
        End If
    End Sub

    ' Pengaman: kegagalan di unit lain tidak boleh menjatuhkan form; tampilkan sebagai toast.
    Private Sub JalankanAman(aksi As Action)
        Try
            aksi()
        Catch ex As Exception
            TampilkanToast(ex.Message, True)
        End Try
    End Sub

    ' ------------------------------------------------------------------ Muat ulang (B3)

    Private Sub Transaksi_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Not Visible Then Return
        MuatUlang()
    End Sub

    Private Sub MuatUlang()
        If _sedangMemuat Then Return
        _sedangMemuat = True
        Try
            Dim idKini As Integer = IdKasir
            Dim kasirBerganti As Boolean = (idKini <> _idKasirTerakhir)
            _idKasirTerakhir = idKini

            If KasirAktif Is Nothing Then
                TampilkanToast("Sesi kasir tidak ditemukan. Silakan login ulang.", True)
            End If

            If kasirBerganti Then _tabAktif = NamaTab.TabInput
            TerapkanTab()

            PerbaruiBadgeWa()
            JalankanAman(Sub() MuatUlangData())
            If kasirBerganti Then JalankanAman(Sub() ResetFormInput())
        Finally
            _sedangMemuat = False
        End Try
    End Sub

    ' ------------------------------------------------------------------ Event kerangka

    Private Sub btnTabInput_Click(sender As Object, e As EventArgs) Handles btnTabInput.Click
        BukaTabInput()
    End Sub

    Private Sub btnTabDaftar_Click(sender As Object, e As EventArgs) Handles btnTabDaftar.Click
        PindahTab(NamaTab.TabDaftar, "")
    End Sub

    ' Klik badge = pintasan ke antrean "Belum Kirim WA".
    Private Sub lblBadgeWa_Click(sender As Object, e As EventArgs) Handles lblBadgeWa.Click
        BukaTabDaftar(TrxRepository.FilterBelumWa)
    End Sub

    Private Sub lblBadgeWa_SizeChanged(sender As Object, e As EventArgs) Handles lblBadgeWa.SizeChanged
        If lblBadgeWa.Width <= 2 OrElse lblBadgeWa.Height <= 2 Then Return
        Dim rect As New Rectangle(0, 0, lblBadgeWa.Width, lblBadgeWa.Height)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, lblBadgeWa.Height \ 2)
            Dim lama As Region = lblBadgeWa.Region
            lblBadgeWa.Region = New Region(path)
            If lama IsNot Nothing Then lama.Dispose()
        End Using
    End Sub

    Private Sub pnlHeader_Resize(sender As Object, e As EventArgs) Handles pnlHeader.Resize
        TataLetakHeader()
    End Sub

    Private Sub pnlSwitch_SizeChanged(sender As Object, e As EventArgs) Handles pnlSwitch.SizeChanged
        TataLetakHeader()
    End Sub

    Private Sub tmrToast_Tick(sender As Object, e As EventArgs) Handles tmrToast.Tick
        tmrToast.Stop()
        lblToast.Visible = False
    End Sub

    Private Sub Transaksi_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If lblToast IsNot Nothing AndAlso lblToast.Visible Then PosisiToast()
    End Sub

    ' F2 = transaksi baru: buka tab Input, kosongkan form, fokus ke pencarian pelanggan (§6.2, §10).
    ' Hanya aktif saat kontrol di dalam form ini punya fokus (jebakan 12); dialog modal punya rantai tombol sendiri.
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.F2 AndAlso Visible Then
            BukaTabInput()
            JalankanAman(Sub() ResetFormInput())
            JalankanAman(Sub() FokusAwalInput())
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ' ------------------------------------------------------------------ Titik sambung (Unit 7 / 8 / 11)
    ' Deklarasi kosong. Unit berikutnya menulis implementasi dengan signature SAMA di berkas partial lain,
    ' tanpa kata "Partial", mis.:   Private Sub MuatUlangData()  ...  End Sub
    ' Selama belum ada implementasi, pemanggilnya dibuang oleh compiler sehingga shell bisa di-build sendiri.

    ''' <summary>Unit 7: isi panel tab Input (host = pnlInput). Dipanggil sekali di konstruktor.</summary>
    Partial Private Sub BangunUiInput(host As Panel)
    End Sub

    ''' <summary>Unit 7: isi panel tab Daftar (host = pnlDaftar). Dipanggil sekali di konstruktor.</summary>
    Partial Private Sub BangunUiDaftar(host As Panel)
    End Sub

    ''' <summary>Unit 8/11: muat ulang master data (pelanggan, layanan, daftar nota) tiap form tampil (B3).</summary>
    Partial Private Sub MuatUlangData()
    End Sub

    ''' <summary>Unit 8: kosongkan form Input (dipanggil F2 dan saat kasir berganti).</summary>
    Partial Private Sub ResetFormInput()
    End Sub

    ''' <summary>Unit 8: beri fokus ke kotak filter pelanggan (dipanggil setelah F2).</summary>
    Partial Private Sub FokusAwalInput()
    End Sub

    ''' <summary>Unit 8: dipanggil tiap tab Input ditampilkan.</summary>
    Partial Private Sub SaatTabInputDibuka()
    End Sub

    ''' <summary>Unit 11: dipanggil tiap tab Daftar ditampilkan. filter = "" berarti pertahankan filter terakhir.</summary>
    Partial Private Sub SaatTabDaftarDibuka(filter As String)
    End Sub

    Private Sub Transaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class