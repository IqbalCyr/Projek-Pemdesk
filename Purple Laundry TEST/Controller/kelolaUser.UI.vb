Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' =====================================================================
'  KelolaUser.UI.vb   (tahap F3.1)
'  Bagian TAMPILAN halaman Kelola User. Tanpa Designer, tanpa logika data.
'  Pasangannya: KelolaUser.vb (F3.2) = konstruktor, data, filter, Render.
'
'  Kedua berkas memakai "Partial Class KelolaUser". "Inherits Form" HANYA
'  ditulis di berkas ini.
'
'  Dependensi: KontrolModern.vb (Warna, GambarHelper, TombolModern,
'  KolomTeksModern, GayaTombol), WarnaUser.vb, KontrolUser.vb (KartuKpi,
'  ComboModern), BarisUser.vb, KontrolUser2.vb (ToastPanel, KartuPanduanRole).
'
'  KONTRAK untuk F3.2 (KelolaUser.vb):
'   - Konstruktor: atur Font (bila ada) DULU, lalu BangunUI(), lalu PasangEvent
'     milik F3.2 sendiri. Atur juga AutoScaleMode=Dpi, BackColor=LatarHalaman.
'   - Tidak ada event yang dipasang di sini. Pasang di F3.2:
'       _btnTambah.Click, _btnResetFilter.Click, _txtCari.TextChanged,
'       _cmbRole.PilihanBerubah, _cmbStatus.PilihanBerubah (Handles bisa dipakai,
'       field-nya WithEvents) dan _kpi(i).Klik (lewat AddHandler, karena array).
'   - Baris user ditambahkan ke _pnlBaris (Dock=Top, tinggi BarisUser.TinggiBaris).
'     Dock=Top menumpuk dari yang ditambahkan TERAKHIR di paling atas, jadi
'     tambahkan dari bawah ke atas (atau BringToFront), dan isi TabIndex naik.
'   - Setelah baris diisi: panggil TampilkanKosong(jumlahTampil = 0). Sub itu
'     sekaligus menyusun ulang halaman (TataLetakHalaman).
'   - Teks footer: _lblFooterKiri.Text = "Menampilkan X dari Y user".
'   - Hapus sumber daya milik F3.2 (mis. Timer) di:  Private Sub SaatDispose()
'   - Toast ada di Form ini (_toast), bukan di panel scroll.
' =====================================================================

<DesignerCategory("Code")>
Partial Public Class KelolaUser
    Inherits Form

    ' ---- Kerangka halaman ----
    Private ReadOnly _halaman As New HalamanGulir()        ' scroll vertikal seluruh halaman
    Private ReadOnly _isi As New KanvasUser()              ' kanvas berukuran penuh isi di dalam _halaman

    ' ---- Header halaman ----
    Private _lblJudul As Label
    Private _lblSubjudul As Label
    Private WithEvents _btnTambah As New TombolModern()

    ' ---- KPI ----
    Private ReadOnly _kpi(3) As KartuKpi

    ' ---- Kartu tabel ----
    Private ReadOnly _kartuTabel As New KanvasUser()
    Private WithEvents _txtCari As New KolomTeksModern()
    Private WithEvents _cmbRole As New ComboModern()
    Private WithEvents _cmbStatus As New ComboModern()
    Private ReadOnly _sepToolbar As New Panel()
    Private ReadOnly _pnlDaftar As New PanelGulirMendatar()   ' scroll horizontal bila sempit
    Private ReadOnly _isiTabel As New KanvasUser()           ' lebar = Max(wadah, LebarMinimum)
    Private ReadOnly _pnlHeaderKolom As New KanvasUser()
    Private ReadOnly _lblKolom(5) As Label
    Private ReadOnly _pnlBaris As New KanvasUser()           ' tempat BarisUser
    Private ReadOnly _pnlKosong As New KanvasUser()
    Private ReadOnly _ikonKosong As New IkonKacaPembesar()
    Private _lblKosongJudul As Label
    Private _lblKosongTeks As Label
    Private WithEvents _btnResetFilter As New TombolModern()
    Private _lblFooterKiri As Label
    Private _lblFooterKanan As Label

    ' ---- Panduan role ----
    Private ReadOnly _kartuPanduan As New KanvasUser()
    Private _lblSeksiJudul As Label
    Private _lblSeksiSub As Label
    Private ReadOnly _kartuAdmin As New KartuPanduanRole()
    Private ReadOnly _kartuKasir As New KartuPanduanRole()

    ' ---- Toast (ditambahkan ke Form, BUKAN ke panel scroll) ----
    Private ReadOnly _toast As New ToastPanel()

    ' ---- Font (dibuat sekali, di-Dispose di Dispose) ----
    Private _fJudul As Font
    Private _fSub As Font
    Private _fHeader As Font
    Private _fSeksi As Font
    Private _fKosongJudul As Font
    Private _fFooter As Font
    Private _fTombol As Font

    Private _kosong As Boolean
    Private _uiSiap As Boolean
    Private _sedangTataLetak As Boolean

    ''' <summary>Dikerjakan F3.2 (bila ada sumber daya yang harus dibuang). Tanpa isi, tidak dipanggil.</summary>
    Partial Private Sub SaatDispose()
    End Sub

#Region "Membangun UI"

    Private Sub BangunUI()
        SuspendLayout()
        BuatFont()

        ' Kerangka
        _halaman.Dock = DockStyle.Fill
        _halaman.AutoScroll = True
        _halaman.BackColor = WarnaUser.LatarHalaman
        _halaman.AccessibleName = "Halaman Kelola User"
        _isi.BackColor = WarnaUser.LatarHalaman
        _halaman.Controls.Add(_isi)
        Controls.Add(_halaman)

        BangunHeader()
        BangunKpi()
        BangunKartuTabel()
        BangunPanduan()

        ' Urutan Tab di kanvas: Tambah -> 4 KPI -> kartu tabel -> panduan
        _btnTambah.TabIndex = 0
        For i As Integer = 0 To 3
            _kpi(i).TabIndex = i + 1
        Next
        _kartuTabel.TabIndex = 5
        _kartuPanduan.TabIndex = 6

        ' Toast di Form (di atas semua), tidak ikut scroll
        Controls.Add(_toast)

        AddHandler _halaman.Resize, AddressOf Halaman_Resize

        ResumeLayout(False)
        _uiSiap = True
    End Sub

    Private Sub BuatFont()
        Dim fam As FontFamily = Font.FontFamily
        _fJudul = New Font(fam, 22.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fSub = New Font(fam, 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        _fHeader = New Font(fam, 9.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fSeksi = New Font(fam, 12.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fKosongJudul = New Font(fam, 11.5F, FontStyle.Bold, GraphicsUnit.Point)
        _fFooter = New Font(fam, 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        _fTombol = New Font(fam, 9.5F, FontStyle.Bold, GraphicsUnit.Point)
    End Sub

    Private Shared Function BuatLabel(teks As String, f As Font, warna As Color, latar As Color,
                                      rata As ContentAlignment) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.AutoEllipsis = True
        l.UseMnemonic = False          ' teks berisi "&" (mis. "Pengguna & Username")
        l.Text = teks
        l.Font = f
        l.ForeColor = warna
        l.BackColor = latar
        l.TextAlign = rata
        Return l
    End Function

    Private Sub BangunHeader()
        _lblJudul = BuatLabel("Kelola User", _fJudul, Warna.TeksUtama, WarnaUser.LatarHalaman, ContentAlignment.MiddleLeft)
        _lblSubjudul = BuatLabel("Kelola akun staf, pembagian hak akses (Admin & Kasir), serta reset kata sandi",
                                 _fSub, Warna.TeksSekunder, WarnaUser.LatarHalaman, ContentAlignment.MiddleLeft)

        _btnTambah.Text = "+ Tambah user"
        _btnTambah.Gaya = GayaTombol.Utama
        _btnTambah.Font = _fTombol
        _btnTambah.BackColor = WarnaUser.LatarHalaman   ' TombolModern memakai g.Clear(BackColor)

        _isi.Controls.AddRange(New Control() {_lblJudul, _lblSubjudul, _btnTambah})
    End Sub

    Private Function BuatKpi(judul As String, keterangan As String, titik As Color, hover As Color) As KartuKpi
        Dim k As New KartuKpi()
        k.Atur(judul, keterangan, titik, hover)
        Return k
    End Function

    Private Sub BangunKpi()
        _kpi(0) = BuatKpi("Total user", "Akun terdaftar", WarnaUser.KpiTitikTotal, WarnaUser.KpiHoverTotal)
        _kpi(1) = BuatKpi("Role Admin", "Akses penuh sistem", WarnaUser.KpiTitikAdmin, WarnaUser.KpiHoverAdmin)
        _kpi(2) = BuatKpi("Role Kasir", "Operasional transaksi", WarnaUser.KpiTitikKasir, WarnaUser.KpiHoverKasir)
        _kpi(3) = BuatKpi("Akun aktif", "Dapat login ke aplikasi", WarnaUser.KpiTitikAktif, WarnaUser.KpiHoverAktif)
        _isi.Controls.AddRange(New Control() {_kpi(0), _kpi(1), _kpi(2), _kpi(3)})
    End Sub

    Private Sub BangunKartuTabel()
        _kartuTabel.BerbentukKartu = True
        _kartuTabel.BackColor = WarnaUser.LatarHalaman

        ' Toolbar
        _txtCari.Petunjuk = "Cari nama lengkap, username, atau nomor HP..."
        _txtCari.NamaAksesibel = "Cari user"

        _cmbRole.NamaAksesibel = "Filter role"
        _cmbRole.TambahItem("Semua role", "all")
        _cmbRole.TambahItem("Role: Admin", "admin")
        _cmbRole.TambahItem("Role: Kasir", "kasir")
        _cmbRole.IndeksTerpilih = 0

        _cmbStatus.NamaAksesibel = "Filter status"
        _cmbStatus.TambahItem("Semua status", "all")
        _cmbStatus.TambahItem("Status: Aktif", "1")
        _cmbStatus.TambahItem("Status: Nonaktif", "0")
        _cmbStatus.IndeksTerpilih = 0

        _sepToolbar.BackColor = WarnaUser.PemisahBaris
        _sepToolbar.TabStop = False

        ' Header kolom (di dalam wadah scroll horizontal yang sama dengan baris)
        _pnlHeaderKolom.BackColor = Warna.Permukaan
        Dim judulKolom As String() = {"Pengguna & Username", "Kontak & Alamat", "Role",
                                      "Aktivitas Sistem", "Status", "Aksi"}
        For i As Integer = 0 To 5
            _lblKolom(i) = BuatLabel(judulKolom(i), _fHeader, Warna.TeksSekunder, Warna.Permukaan,
                                     If(i = 5, ContentAlignment.MiddleRight, ContentAlignment.MiddleLeft))
            _pnlHeaderKolom.Controls.Add(_lblKolom(i))
        Next

        _pnlBaris.BackColor = Color.White
        _pnlBaris.AccessibleRole = AccessibleRole.Table
        _pnlBaris.AccessibleName = "Daftar user"

        _isiTabel.BackColor = Color.White
        _isiTabel.Controls.Add(_pnlBaris)
        _isiTabel.Controls.Add(_pnlHeaderKolom)

        _pnlDaftar.BackColor = Color.White
        _pnlDaftar.Controls.Add(_isiTabel)

        ' Empty state
        _pnlKosong.BackColor = Color.White
        _pnlKosong.Visible = False
        _lblKosongJudul = BuatLabel("User tidak ditemukan", _fKosongJudul, Warna.TeksUtama, Color.White,
                                    ContentAlignment.MiddleCenter)
        _lblKosongTeks = BuatLabel("Tidak ada akun yang cocok dengan pencarian atau filter role/status.",
                                   _fSub, Warna.TeksSekunder, Color.White, ContentAlignment.MiddleCenter)
        _btnResetFilter.Text = "Reset Filter"
        _btnResetFilter.Gaya = GayaTombol.Sekunder
        _btnResetFilter.Font = _fTombol
        _btnResetFilter.BackColor = Color.White
        _pnlKosong.Controls.AddRange(New Control() {_ikonKosong, _lblKosongJudul, _lblKosongTeks, _btnResetFilter})

        ' Footer
        _lblFooterKiri = BuatLabel("Menampilkan 0 dari 0 user", _fFooter, Warna.TeksSekunder, Color.White,
                                   ContentAlignment.MiddleLeft)
        _lblFooterKanan = BuatLabel("Keamanan: Kata sandi tidak pernah ditampilkan dalam teks biasa",
                                    _fFooter, Warna.TeksSekunder, Color.White, ContentAlignment.MiddleRight)

        _kartuTabel.Controls.AddRange(New Control() {
            _txtCari, _cmbRole, _cmbStatus, _sepToolbar, _pnlDaftar, _pnlKosong,
            _lblFooterKiri, _lblFooterKanan
        })

        ' Urutan Tab di dalam kartu
        _txtCari.TabIndex = 0
        _cmbRole.TabIndex = 1
        _cmbStatus.TabIndex = 2
        _pnlDaftar.TabIndex = 3
        _pnlKosong.TabIndex = 4

        _isi.Controls.Add(_kartuTabel)
    End Sub

    Private Sub BangunPanduan()
        _kartuPanduan.BerbentukKartu = True
        _kartuPanduan.BackColor = WarnaUser.LatarHalaman

        _lblSeksiJudul = BuatLabel("Panduan Hak Akses Role", _fSeksi, Warna.TeksUtama, Color.White,
                                   ContentAlignment.MiddleLeft)
        _lblSeksiSub = BuatLabel("Referensi pembagian kewenangan agar admin tidak salah memberikan role kepada staf baru",
                                 _fSub, Warna.TeksSekunder, Color.White, ContentAlignment.MiddleLeft)

        _kartuAdmin.AturBawaan(VarianPanduan.Admin)
        _kartuKasir.AturBawaan(VarianPanduan.Kasir)

        _kartuPanduan.Controls.AddRange(New Control() {_lblSeksiJudul, _lblSeksiSub, _kartuAdmin, _kartuKasir})
        _isi.Controls.Add(_kartuPanduan)
    End Sub

#End Region

#Region "Tata letak halaman (dihitung lewat kode)"

    Private Sub Halaman_Resize(sender As Object, e As EventArgs)
        TataLetakHalaman()
    End Sub

    ''' <summary>
    ''' Menyusun ulang seluruh halaman menurut lebar area scroll. Dipanggil saat ukuran berubah
    ''' dan oleh TampilkanKosong (setelah baris diisi). Aman dipanggil berulang.
    ''' </summary>
    Private Sub TataLetakHalaman()
        If Not _uiSiap OrElse _sedangTataLetak Then Return
        _sedangTataLetak = True
        Try
            ' Scrollbar vertikal dapat muncul/hilang dan mengubah lebar; ulangi sampai stabil.
            For percobaan As Integer = 1 To 3
                Dim w As Integer = _halaman.ClientSize.Width
                If w <= 0 Then Exit For
                Dim tinggi As Integer = SusunIsi(w)
                _isi.Size = New Size(w, tinggi)
                _halaman.PerformLayout()
                If _halaman.ClientSize.Width = w Then Exit For
            Next
        Finally
            _sedangTataLetak = False
        End Try
    End Sub

    ''' <summary>Tampilkan/sembunyikan empty state lalu susun ulang halaman.</summary>
    Private Sub TampilkanKosong(nilai As Boolean)
        _kosong = nilai
        _pnlKosong.Visible = nilai
        TataLetakHalaman()
    End Sub

    ''' <summary>Menempatkan semua bagian; mengembalikan tinggi total isi.</summary>
    Private Function SusunIsi(lebarHalaman As Integer) As Integer
        Dim pad As Integer = Skala(Me, 28)
        Dim jarakSeksi As Integer = Skala(Me, 20)
        Dim lebar As Integer = Math.Max(Skala(Me, 320), lebarHalaman - pad * 2)
        Dim y As Integer = pad

        ' --- Header halaman ---
        Dim hJudul As Integer = _fJudul.Height
        Dim hSub As Integer = _fSub.Height
        Dim jarakTeks As Integer = Skala(Me, 4)
        Dim hBlokTeks As Integer = hJudul + jarakTeks + hSub
        Dim hTombol As Integer = Skala(Me, 40)
        Dim wTombol As Integer = Skala(Me, 150)
        Dim hHeader As Integer = Math.Max(hBlokTeks, hTombol)
        Dim wTeks As Integer = Math.Max(Skala(Me, 100), lebar - wTombol - Skala(Me, 16))
        Dim atasTeks As Integer = y + (hHeader - hBlokTeks) \ 2
        _lblJudul.SetBounds(pad, atasTeks, wTeks, hJudul)
        _lblSubjudul.SetBounds(pad, atasTeks + hJudul + jarakTeks, wTeks, hSub)
        _btnTambah.SetBounds(pad + lebar - wTombol, y + (hHeader - hTombol) \ 2, wTombol, hTombol)
        y += hHeader + jarakSeksi

        ' --- Empat kartu KPI ---
        Dim jarakKpi As Integer = Skala(Me, 16)
        Dim hKpi As Integer = Math.Max(Skala(Me, 108), _kpi(0).GetPreferredSize(Size.Empty).Height)
        Dim wKpi As Integer = (lebar - jarakKpi * 3) \ 4
        For i As Integer = 0 To 3
            Dim x As Integer = pad + i * (wKpi + jarakKpi)
            Dim wi As Integer = If(i = 3, lebar - 3 * (wKpi + jarakKpi), wKpi)
            _kpi(i).SetBounds(x, y, wi, hKpi)
        Next
        y += hKpi + jarakSeksi

        ' --- Kartu tabel ---
        Dim hTabel As Integer = SusunKartuTabel(lebar)
        _kartuTabel.SetBounds(pad, y, lebar, hTabel)
        y += hTabel + jarakSeksi

        ' --- Panduan role ---
        Dim hPanduan As Integer = SusunPanduan(lebar)
        _kartuPanduan.SetBounds(pad, y, lebar, hPanduan)
        y += hPanduan

        Return y + pad
    End Function

    ''' <summary>Menyusun isi kartu tabel (koordinat relatif kartu); mengembalikan tinggi kartu.</summary>
    Private Function SusunKartuTabel(lebarKartu As Integer) As Integer
        Dim tepi As Integer = 1                       ' border kartu digambar KanvasUser; isi di dalamnya
        Dim dalam As Integer = lebarKartu - tepi * 2
        Dim padX As Integer = Skala(Me, 20)
        Dim padAtas As Integer = Skala(Me, 16)
        Dim hKolom As Integer = Skala(Me, 38)
        Dim hToolbar As Integer = padAtas * 2 + hKolom
        Dim jarakCombo As Integer = Skala(Me, 12)
        Dim wCombo As Integer = Skala(Me, 170)

        ' Toolbar
        Dim wCari As Integer = Math.Max(Skala(Me, 160), dalam - padX * 2 - (wCombo + jarakCombo) * 2)
        Dim yToolbar As Integer = tepi + padAtas
        _txtCari.SetBounds(tepi + padX, yToolbar, wCari, hKolom)
        _cmbRole.SetBounds(_txtCari.Right + jarakCombo, yToolbar, wCombo, hKolom)
        _cmbStatus.SetBounds(_cmbRole.Right + jarakCombo, yToolbar, wCombo, hKolom)
        _sepToolbar.SetBounds(tepi, tepi + hToolbar, dalam, 1)
        Dim y As Integer = tepi + hToolbar + 1

        ' Header kolom + baris (satu wadah scroll horizontal)
        Dim lebarTabel As Integer = Math.Max(dalam, BarisUser.LebarMinimum(Me))
        Dim adaGulir As Boolean = lebarTabel > dalam
        Dim hHeaderKolom As Integer = Skala(Me, 40)
        Dim hBaris As Integer = _pnlBaris.Controls.Count * BarisUser.TinggiBaris(Me)
        _pnlHeaderKolom.SetBounds(0, 0, lebarTabel, hHeaderKolom)
        _pnlBaris.SetBounds(0, hHeaderKolom, lebarTabel, hBaris)
        _isiTabel.Size = New Size(lebarTabel, hHeaderKolom + hBaris)   ' lokasi dibiarkan (dikelola scroll)
        SusunHeaderKolom(lebarTabel, hHeaderKolom)
        Dim hGulir As Integer = hHeaderKolom + hBaris + If(adaGulir, Skala(Me, 20), 0)
        _pnlDaftar.SetBounds(tepi, y, dalam, hGulir)
        y += hGulir

        ' Empty state
        If _kosong Then
            Dim hKosong As Integer = Skala(Me, 240)
            _pnlKosong.SetBounds(tepi, y, dalam, hKosong)
            SusunKosong(dalam, hKosong)
            y += hKosong
        End If

        ' Footer
        Dim hFooter As Integer = Skala(Me, 48)
        Dim wKanan As Integer = TextRenderer.MeasureText(_lblFooterKanan.Text, _fFooter).Width + Skala(Me, 4)
        wKanan = Math.Min(wKanan, Math.Max(Skala(Me, 120), dalam - padX * 2 - Skala(Me, 200)))
        _lblFooterKanan.SetBounds(tepi + dalam - padX - wKanan, y, wKanan, hFooter)
        _lblFooterKiri.SetBounds(tepi + padX, y, Math.Max(Skala(Me, 100), dalam - padX * 2 - wKanan - Skala(Me, 12)), hFooter)
        y += hFooter

        Return y + tepi
    End Function

    Private Sub SusunHeaderKolom(lebarTabel As Integer, tinggi As Integer)
        Dim kol As Rectangle() = BarisUser.HitungKolom(lebarTabel, Me)   ' geometri yang sama dengan baris
        Dim sela As Integer = Skala(Me, 8)
        For i As Integer = 0 To 5
            Dim w As Integer = If(i = 5, kol(i).Width, Math.Max(10, kol(i).Width - sela))
            _lblKolom(i).SetBounds(kol(i).X, 0, w, tinggi)
        Next
    End Sub

    Private Sub SusunKosong(w As Integer, h As Integer)
        Dim ikon As Integer = Skala(Me, 56)
        Dim hJudul As Integer = _fKosongJudul.Height
        Dim hTeks As Integer = _fSub.Height
        Dim hTombol As Integer = Skala(Me, 38)
        Dim wTombol As Integer = Skala(Me, 130)
        Dim j1 As Integer = Skala(Me, 12)
        Dim j2 As Integer = Skala(Me, 4)
        Dim j3 As Integer = Skala(Me, 16)
        Dim total As Integer = ikon + j1 + hJudul + j2 + hTeks + j3 + hTombol
        Dim y As Integer = Math.Max(Skala(Me, 8), (h - total) \ 2)
        Dim sisi As Integer = Skala(Me, 20)

        _ikonKosong.SetBounds((w - ikon) \ 2, y, ikon, ikon) : y += ikon + j1
        _lblKosongJudul.SetBounds(sisi, y, Math.Max(10, w - sisi * 2), hJudul) : y += hJudul + j2
        _lblKosongTeks.SetBounds(sisi, y, Math.Max(10, w - sisi * 2), hTeks) : y += hTeks + j3
        _btnResetFilter.SetBounds((w - wTombol) \ 2, y, wTombol, hTombol)
    End Sub

    ''' <summary>Menyusun kartu panduan; mengembalikan tinggi kartu putih pembungkusnya.</summary>
    Private Function SusunPanduan(lebarKartu As Integer) As Integer
        Dim tepi As Integer = 1
        Dim padK As Integer = Skala(Me, 24)
        Dim lebarDalam As Integer = Math.Max(Skala(Me, 200), lebarKartu - tepi * 2 - padK * 2)
        Dim x As Integer = tepi + padK
        Dim y As Integer = tepi + padK

        Dim hJudul As Integer = _fSeksi.Height
        Dim hSub As Integer = _fSub.Height
        _lblSeksiJudul.SetBounds(x, y, lebarDalam, hJudul) : y += hJudul + Skala(Me, 2)
        _lblSeksiSub.SetBounds(x, y, lebarDalam, hSub) : y += hSub + Skala(Me, 16)

        Dim jarak As Integer = Skala(Me, 16)
        Dim wA As Integer = (lebarDalam - jarak) \ 2
        Dim wB As Integer = lebarDalam - jarak - wA
        Dim hK As Integer = Math.Max(_kartuAdmin.TinggiUntukLebar(wA), _kartuKasir.TinggiUntukLebar(wB))
        _kartuAdmin.SetBounds(x, y, wA, hK)
        _kartuKasir.SetBounds(x + wA + jarak, y, wB, hK)
        y += hK + padK

        Return y + tepi
    End Function

#End Region

#Region "Dispose"

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then SaatDispose()
        MyBase.Dispose(disposing)
        If disposing Then
            For Each f As Font In New Font() {_fJudul, _fSub, _fHeader, _fSeksi, _fKosongJudul, _fFooter, _fTombol}
                If f IsNot Nothing Then f.Dispose()
            Next
        End If
    End Sub

#End Region

End Class

' =====================================================================
'  Kontrol pendukung khusus halaman ini (Friend, dibuat lewat kode)
' =====================================================================

''' <summary>
''' Wadah ringan. Sengaja turunan Control (bukan Panel): Panel/ScrollableControl dapat "menelan"
''' roda mouse sehingga scroll halaman macet saat kursor di atas tabel.
''' Bila BerbentukKartu = True: menggambar kartu putih radius 14 + border GarisHalus di atas BackColor
''' (BackColor diisi warna halaman supaya sudut membulat menyatu).
''' </summary>
<DesignerCategory("Code")>
Friend Class KanvasUser
    Inherits Control

    Private _kartu As Boolean

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
    End Sub

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property BerbentukKartu As Boolean
        Get
            Return _kartu
        End Get
        Set(value As Boolean)
            _kartu = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If Not _kartu Then Return
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim r As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(r, Skala(Me, 14)),
              sikat As New SolidBrush(Color.White),
              pena As New Pen(Warna.GarisHalus, 1.0F)
            g.FillPath(sikat, path)
            g.DrawPath(pena, path)
        End Using
    End Sub

End Class

''' <summary>Pembungkus scroll vertikal seluruh halaman (UserControl agar fokus Tab ikut menggulir).</summary>
<DesignerCategory("Code")>
Friend Class HalamanGulir
    Inherits UserControl

    Public Sub New()
        AutoScroll = True
        TabStop = False
    End Sub

End Class

''' <summary>
''' Wadah scroll HORIZONTAL untuk tabel. Bila tidak ada scroll vertikal, roda mouse tidak
''' ditangani di sini (Handled tetap False) sehingga diteruskan ke halaman di atasnya.
''' </summary>
<DesignerCategory("Code")>
Friend Class PanelGulirMendatar
    Inherits UserControl

    Public Sub New()
        AutoScroll = True
        TabStop = False
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        If VScroll OrElse (HScroll AndAlso (ModifierKeys And Keys.Shift) = Keys.Shift) Then
            MyBase.OnMouseWheel(e)
        End If
    End Sub

End Class

''' <summary>Ikon kaca pembesar di dalam lingkaran lembut (empty state "User tidak ditemukan").</summary>
<DesignerCategory("Code")>
Friend Class IkonKacaPembesar
    Inherits Control

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
        BackColor = Color.White
        AccessibleRole = AccessibleRole.Graphic
        Size = New Size(Skala(Me, 56), Skala(Me, 56))
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(BackColor)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Using sikat As New SolidBrush(Warna.AksenLembut)
            g.FillEllipse(sikat, 0.0F, 0.0F, Width - 1.0F, Height - 1.0F)
        End Using

        Dim r As Single = Width * 0.15F
        Dim cx As Single = Width * 0.46F
        Dim cy As Single = Height * 0.46F
        Dim tebal As Single = Math.Max(2.0F, Width * 0.055F)
        Dim awalX As Single = cx + r * 0.7071F
        Dim awalY As Single = cy + r * 0.7071F
        Dim panjang As Single = Width * 0.14F

        Using pena As New Pen(Warna.Aksen, tebal)
            pena.StartCap = LineCap.Round
            pena.EndCap = LineCap.Round
            g.DrawEllipse(pena, cx - r, cy - r, r * 2.0F, r * 2.0F)
            g.DrawLine(pena, awalX, awalY, awalX + panjang, awalY + panjang)
        End Using
    End Sub

End Class