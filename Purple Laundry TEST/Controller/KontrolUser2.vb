Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' =====================================================================
'  KontrolUser2.vb   (tahap F2.5 - kontrol terakhir untuk menu Kelola User)
'
'  Isi berkas ini:
'    - Friend Enum JenisToast   { Sukses, [Error], Netral }
'    - Friend Class ToastPanel          notifikasi kapsul gelap kanan-bawah
'    - Friend Enum VarianPanduan { Admin, Kasir }
'    - Friend Class KartuPanduanRole    kartu "Panduan Hak Akses Role"
'
'  Dependensi (semua sudah ada di proyek):
'    - Module Warna / GambarHelper (KontrolModern.vb)  : Skala, PathBulat, Warna.*
'    - Module WarnaUser (WarnaUser.vb)                  : token Toast*, Hint*, Admin*, Kasir*
'    - LencanaPill (KontrolUser.vb)                     : dipakai KartuPanduanRole
'
'  Konvensi sama dengan KontrolUser.vb: <DesignerCategory("Code")>, dibuat lewat
'  kode (bukan Designer), semua ukuran lewat Skala() (basis 96 DPI).
' =====================================================================

' =====================================================================
'  TOAST
' =====================================================================

''' <summary>Jenis toast menentukan warna titik di kiri pesan.</summary>
Friend Enum JenisToast
    Sukses      ' titik hijau
    [Error]     ' titik merah muda (Error adalah kata kunci VB, jadi pakai kurung siku saat mendeklarasikan)
    Netral      ' titik ungu
End Enum

''' <summary>
''' Notifikasi kecil (kapsul gelap) di pojok KANAN-BAWAH induknya.
'''
''' Penggunaan (di KelolaUser):
'''   _toast = New ToastPanel()
'''   Me.Controls.Add(_toast)                       ' taruh di FORM / wadah yang TIDAK ikut scroll
'''   _toast.Tampil("Akun @elly dinonaktifkan.", JenisToast.Netral)
'''
''' Perilaku:
'''   - Tidak mengambil fokus (tidak ikut urutan Tab, tidak mencuri fokus dari dialog/kolom).
'''   - Hilang sendiri setelah DurasiMs (bawaan 2800 ms). Selama kursor berada di atas toast,
'''     hitungan berhenti (pengguna sempat membaca); klik pada toast = tutup segera.
'''   - Pemanggilan berurutan MENGGANTI pesan yang sedang tampil (tidak ada antrean) dan
'''     memulai ulang hitungan.
'''   - Pesan panjang dipotong dengan "..." pada lebar maks. 420 px; teks penuh ada di tooltip.
'''   - AccessibleRole.Alert + notifikasi Alert ke pembaca layar saat muncul.
'''   - Posisi mengikuti perubahan ukuran induk secara otomatis (offset 20 px dari tepi).
''' </summary>
<DesignerCategory("Code")>
Friend Class ToastPanel
    Inherits Control

    Private Const FlagTeks As TextFormatFlags =
        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or
        TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis

    Private Const LebarMaksDasar As Integer = 420   ' px basis 96 DPI (seluruh kapsul)
    Private Const PadXDasar As Integer = 16
    Private Const PadYDasar As Integer = 10
    Private Const TitikDasar As Integer = 8
    Private Const JarakDasar As Integer = 10        ' titik -> teks
    Private Const RadiusDasar As Integer = 12
    Private Const OffsetDasar As Integer = 20       ' jarak dari tepi kanan & bawah induk

    Private ReadOnly _waktu As New System.Windows.Forms.Timer()
    Private ReadOnly _tip As New ToolTip()
    Private _pesan As String = String.Empty
    Private _jenis As JenisToast = JenisToast.Netral
    Private _durasi As Integer = 2800
    Private _induk As Control

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        BackColor = WarnaUser.ToastLatar
        TabStop = False
        AccessibleRole = AccessibleRole.Alert
        Visible = False
        _waktu.Interval = _durasi
        AddHandler _waktu.Tick, AddressOf Waktu_Tick
    End Sub

#Region "API publik"

    ''' <summary>Lama toast tampil (ms). Bawaan 2800; minimal 500.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DurasiMs As Integer
        Get
            Return _durasi
        End Get
        Set(value As Integer)
            _durasi = Math.Max(500, value)
        End Set
    End Property

    ''' <summary>Tampilkan pesan. Bila toast sedang tampil, pesannya diganti dan hitungan diulang.</summary>
    Friend Sub Tampil(pesan As String, Optional jenis As JenisToast = JenisToast.Netral)
        If String.IsNullOrWhiteSpace(pesan) Then Return

        _waktu.Stop()
        _pesan = pesan.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbCr, " ").Trim()
        _jenis = jenis
        AccessibleName = _pesan

        HitungUkuran()
        Posisikan()
        Visible = True
        BringToFront()
        Invalidate()

        _waktu.Interval = _durasi
        _waktu.Start()
        AccessibilityNotifyClients(AccessibleEvents.SystemAlert, -1)
    End Sub

    ''' <summary>Sembunyikan toast sekarang juga.</summary>
    Friend Sub Sembunyikan()
        _waktu.Stop()
        Visible = False
    End Sub

#End Region

#Region "Ukuran & posisi"

    Private Function BuatFont() As Font
        Return New Font(Font.FontFamily, 9.5F, FontStyle.Regular, GraphicsUnit.Point)
    End Function

    Private Sub HitungUkuran()
        Dim besar As New Size(Integer.MaxValue, Integer.MaxValue)
        Dim padX As Integer = Skala(Me, PadXDasar)
        Dim padY As Integer = Skala(Me, PadYDasar)
        Dim titik As Integer = Skala(Me, TitikDasar)
        Dim jarak As Integer = Skala(Me, JarakDasar)
        Dim maksTeks As Integer = Math.Max(Skala(Me, 40),
                                           Skala(Me, LebarMaksDasar) - padX * 2 - titik - jarak)

        Using f As Font = BuatFont(), g As Graphics = CreateGraphics()
            Dim ukuran As Size = TextRenderer.MeasureText(g, _pesan, f, besar, FlagTeks)
            Dim terpotong As Boolean = ukuran.Width > maksTeks
            Dim lebarTeks As Integer = Math.Min(ukuran.Width + Skala(Me, 2), maksTeks)

            Size = New Size(padX * 2 + titik + jarak + lebarTeks, ukuran.Height + padY * 2)
            _tip.SetToolTip(Me, If(terpotong, _pesan, String.Empty))
        End Using
    End Sub

    Private Sub Posisikan()
        If _induk Is Nothing Then Return
        Dim offset As Integer = Skala(Me, OffsetDasar)
        Dim x As Integer = Math.Max(0, _induk.ClientSize.Width - Width - offset)
        Dim y As Integer = Math.Max(0, _induk.ClientSize.Height - Height - offset)
        If Left <> x OrElse Top <> y Then Location = New Point(x, y)
    End Sub

    Private Sub PerbaruiRegion()
        If Width <= 0 OrElse Height <= 0 Then Return
        ' Sudut membulat sungguhan (area di luar kapsul tidak ikut tergambar,
        ' sehingga yang terlihat di sudut adalah kontrol di bawahnya).
        Using path As GraphicsPath = PathBulat(New RectangleF(0.0F, 0.0F, Width, Height), Skala(Me, RadiusDasar))
            Region = New Region(path)
        End Using
    End Sub

    Protected Overrides Sub OnSizeChanged(e As EventArgs)
        MyBase.OnSizeChanged(e)
        PerbaruiRegion()
    End Sub

    Protected Overrides Sub OnParentChanged(e As EventArgs)
        MyBase.OnParentChanged(e)
        If _induk IsNot Nothing Then RemoveHandler _induk.SizeChanged, AddressOf Induk_SizeChanged
        _induk = Parent
        If _induk IsNot Nothing Then AddHandler _induk.SizeChanged, AddressOf Induk_SizeChanged
        Posisikan()
    End Sub

    Private Sub Induk_SizeChanged(sender As Object, e As EventArgs)
        Posisikan()
    End Sub

#End Region

#Region "Waktu & interaksi"

    Private Sub Waktu_Tick(sender As Object, e As EventArgs)
        Sembunyikan()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _waktu.Stop()   ' jeda selama kursor di atas toast
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If Visible Then
            _waktu.Stop()
            _waktu.Start()
        End If
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        Sembunyikan()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            If _induk IsNot Nothing Then
                RemoveHandler _induk.SizeChanged, AddressOf Induk_SizeChanged
                _induk = Nothing
            End If
            _waktu.Stop()
            _waktu.Dispose()
            _tip.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

#End Region

#Region "Gambar"

    Private Function WarnaTitik() As Color
        Select Case _jenis
            Case JenisToast.Sukses
                Return WarnaUser.ToastTitikSukses
            Case JenisToast.[Error]
                Return WarnaUser.ToastTitikError
            Case Else
                Return WarnaUser.ToastTitikNetral
        End Select
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If _pesan.Length = 0 Then Return

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim padX As Integer = Skala(Me, PadXDasar)
        Dim titik As Integer = Skala(Me, TitikDasar)
        Dim jarak As Integer = Skala(Me, JarakDasar)

        ' Tepi tipis (latar kapsul sudah diisi BackColor)
        Dim r As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(r, Skala(Me, RadiusDasar)),
              pena As New Pen(WarnaUser.ToastTepi, 1.0F)
            g.DrawPath(pena, path)
        End Using

        ' Titik jenis pesan
        Using sikat As New SolidBrush(WarnaTitik())
            g.FillEllipse(sikat, CSng(padX), (Height - titik) / 2.0F, CSng(titik), CSng(titik))
        End Using

        ' Teks
        Dim xTeks As Integer = padX + titik + jarak
        Using f As Font = BuatFont()
            TextRenderer.DrawText(g, _pesan, f,
                                  New Rectangle(xTeks, 0, Math.Max(1, Width - xTeks - padX), Height),
                                  WarnaUser.ToastTeks, WarnaUser.ToastLatar, FlagTeks)
        End Using
    End Sub

#End Region

End Class

' =====================================================================
'  KARTU PANDUAN ROLE
' =====================================================================

''' <summary>Varian warna & isi kartu panduan hak akses.</summary>
Friend Enum VarianPanduan
    Admin
    Kasir
End Enum

''' <summary>
''' Kartu berwarna lembut berisi pil role + subjudul + daftar butir hak akses
''' ("Panduan Hak Akses Role" di bagian bawah halaman Kelola User).
'''
''' Cara pakai paling singkat (isi & warna persis prototipe, bagian 6.4):
'''   Dim k As New KartuPanduanRole()
'''   k.AturBawaan(VarianPanduan.Admin)     ' atau VarianPanduan.Kasir
'''   k.Width = 480 : k.SesuaikanTinggi()   ' tinggi mengikuti isi pada lebar itu
'''
''' Tinggi kartu BERGANTUNG lebar (teks dibungkus per baris). Setelah lebar berubah
''' (Resize wadah, ganti isi) panggil <see cref="SesuaikanTinggi"/>, atau pakai
''' <see cref="TinggiUntukLebar"/> untuk mengatur tinggi baris wadah (mis. dua kartu
''' berdampingan: tinggi baris = Max(a.TinggiUntukLebar(wa), b.TinggiUntukLebar(wb))).
'''
''' Kontrol ini hanya tampilan: tidak fokusable. Pembaca layar membaca satu teks
''' gabungan (AccessibleName = judul + subjudul, AccessibleDescription = semua butir).
''' </summary>
<DesignerCategory("Code")>
Friend Class KartuPanduanRole
    Inherits Control

    Private Const FlagJudul As TextFormatFlags =
        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or
        TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis

    Private Const FlagButir As TextFormatFlags =
        TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or
        TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding

    ' Ukuran dasar (px pada 96 DPI)
    Private Const PadXDasar As Integer = 20
    Private Const PadYDasar As Integer = 18
    Private Const RadiusDasar As Integer = 12
    Private Const JarakPillDasar As Integer = 10       ' pil -> subjudul
    Private Const JarakHeaderDasar As Integer = 12     ' header -> butir pertama
    Private Const JarakButirDasar As Integer = 6       ' antar-butir
    Private Const IndentDasar As Integer = 16          ' tepi kiri -> teks butir
    Private Const TitikButirDasar As Integer = 5       ' diameter titik butir

    Private ReadOnly _pill As New LencanaPill()
    Private _varian As VarianPanduan = VarianPanduan.Admin
    Private _judul As String = String.Empty
    Private _subjudul As String = String.Empty
    Private _butir As String() = New String() {}

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, False)
        BackColor = Color.Transparent
        TabStop = False
        AccessibleRole = AccessibleRole.StaticText
        Size = New Size(Skala(Me, 480), Skala(Me, 160))

        Controls.Add(_pill)
        AddHandler _pill.SizeChanged, AddressOf Pill_SizeChanged
        TerapkanVarian()
    End Sub

#Region "Properti"

    ''' <summary>Warna kartu & gaya pil (Admin = ungu lembut, Kasir = biru muda). Tidak mengubah teks.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Varian As VarianPanduan
        Get
            Return _varian
        End Get
        Set(value As VarianPanduan)
            _varian = value
            TerapkanVarian()
        End Set
    End Property

    ''' <summary>Teks pil. Kosong (bawaan) = "Admin" / "Kasir" sesuai Varian.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Judul As String
        Get
            Return _judul
        End Get
        Set(value As String)
            _judul = If(value, String.Empty)
            TerapkanVarian()
        End Set
    End Property

    ''' <summary>Teks di kanan pil, berwarna role (mis. "Akses Operasional Harian").</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Subjudul As String
        Get
            Return _subjudul
        End Get
        Set(value As String)
            _subjudul = If(value, String.Empty)
            PerbaruiAksesibel()
            Invalidate()
        End Set
    End Property

    ''' <summary>Daftar butir hak akses (satu string per butir). Getter mengembalikan salinan.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Butir As String()
        Get
            Return DirectCast(_butir.Clone(), String())
        End Get
        Set(value As String())
            If value Is Nothing Then
                _butir = New String() {}
            Else
                _butir = DirectCast(value.Clone(), String())
            End If
            PerbaruiAksesibel()
            Invalidate()
        End Set
    End Property

#End Region

#Region "API publik"

    ''' <summary>
    ''' Isi kartu dengan teks persis prototipe (bagian 6.4 handoff) untuk varian tertentu.
    ''' Setelah ini panggil SesuaikanTinggi() karena jumlah baris teks berubah.
    ''' </summary>
    Friend Sub AturBawaan(varian As VarianPanduan)
        _varian = varian
        _judul = String.Empty
        If varian = VarianPanduan.Admin Then
            _subjudul = "Akses Penuh (Pemilik / Kepala Toko)"
            _butir = New String() {
                "Mengelola seluruh Data Master (Layanan, Harga, Stok Bahan, Pelanggan)",
                "Mencatat pembelian stok & melihat Laporan Keuangan / Laba Rugi",
                "Menambah user baru, mengubah role, reset password, dan menonaktifkan akun"
            }
        Else
            _subjudul = "Akses Operasional Harian"
            _butir = New String() {
                "Membuat transaksi laundry baru, memperbarui status cucian & pembayaran",
                "Mendaftarkan pelanggan baru dan menghubungi pelanggan via WhatsApp",
                "Tidak dapat mengubah tarif layanan, menghapus data, atau mengelola user lain"
            }
        End If
        TerapkanVarian()
    End Sub

    ''' <summary>Tinggi (px) yang dibutuhkan isi kartu bila lebarnya <paramref name="lebar"/> px.</summary>
    Friend Function TinggiUntukLebar(lebar As Integer) As Integer
        If lebar <= 0 Then lebar = Width
        Using g As Graphics = CreateGraphics(), fj As Font = FontJudul(), fb As Font = FontButir()
            Return HitungTinggi(g, fj, fb, lebar)
        End Using
    End Function

    ''' <summary>Atur Height menurut isi pada lebar saat ini.</summary>
    Friend Sub SesuaikanTinggi()
        Dim t As Integer = TinggiUntukLebar(Width)
        If Height <> t Then Height = t
    End Sub

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim lebar As Integer = proposedSize.Width
        If lebar <= 0 OrElse lebar = Integer.MaxValue Then lebar = Skala(Me, 480)
        Return New Size(lebar, TinggiUntukLebar(lebar))
    End Function

#End Region

#Region "Warna menurut varian"

    Private Function LatarKartu() As Color
        Return If(_varian = VarianPanduan.Admin, WarnaUser.HintAdminLatar, WarnaUser.HintKasirLatar)
    End Function

    Private Function TepiKartu() As Color
        Return If(_varian = VarianPanduan.Admin, WarnaUser.HintAdminTepi, WarnaUser.HintKasirTepi)
    End Function

    Private Function WarnaRole() As Color
        Return If(_varian = VarianPanduan.Admin, WarnaUser.AdminTeks, WarnaUser.KasirTeks)
    End Function

#End Region

#Region "Terapkan varian, aksesibilitas, tata letak"

    Private Sub TerapkanVarian()
        _pill.AturSebagaiRole(_varian = VarianPanduan.Admin)
        If _judul.Length > 0 Then _pill.Teks = _judul
        PerbaruiAksesibel()
        PosisikanPill()
        Invalidate()
    End Sub

    Private Sub PerbaruiAksesibel()
        Dim nama As String = If(_judul.Length > 0, _judul, If(_varian = VarianPanduan.Admin, "Admin", "Kasir"))
        If _subjudul.Length > 0 Then nama &= ": " & _subjudul
        AccessibleName = nama
        AccessibleDescription = String.Join("; ", _butir)
    End Sub

    Private Sub Pill_SizeChanged(sender As Object, e As EventArgs)
        PosisikanPill()
        Invalidate()
    End Sub

    Private Function FontJudul() As Font
        Return New Font(Font.FontFamily, 9.5F, FontStyle.Bold, GraphicsUnit.Point)
    End Function

    Private Function FontButir() As Font
        Return New Font(Font.FontFamily, 9.0F, FontStyle.Regular, GraphicsUnit.Point)
    End Function

    Private Function TinggiHeader(g As Graphics, fj As Font) As Integer
        Return Math.Max(_pill.Height, CInt(Math.Ceiling(fj.GetHeight(g))))
    End Function

    Private Sub PosisikanPill()
        Using g As Graphics = CreateGraphics(), fj As Font = FontJudul()
            Dim h As Integer = TinggiHeader(g, fj)
            _pill.Location = New Point(Skala(Me, PadXDasar), Skala(Me, PadYDasar) + (h - _pill.Height) \ 2)
        End Using
    End Sub

    ''' <summary>Tinggi tiap butir (sudah dibungkus) pada lebar teks tertentu.</summary>
    Private Function UkurButir(g As Graphics, fb As Font, lebarTeks As Integer) As Integer()
        Dim hasil(_butir.Length - 1) As Integer
        For i As Integer = 0 To _butir.Length - 1
            hasil(i) = TextRenderer.MeasureText(g, _butir(i), fb,
                                                New Size(lebarTeks, Integer.MaxValue), FlagButir).Height
        Next
        Return hasil
    End Function

    Private Function HitungTinggi(g As Graphics, fj As Font, fb As Font, lebar As Integer) As Integer
        Dim padX As Integer = Skala(Me, PadXDasar)
        Dim padY As Integer = Skala(Me, PadYDasar)
        Dim lebarTeks As Integer = Math.Max(Skala(Me, 40), lebar - padX * 2 - Skala(Me, IndentDasar))

        Dim total As Integer = padY + TinggiHeader(g, fj)
        If _butir.Length > 0 Then
            total += Skala(Me, JarakHeaderDasar)
            Dim tinggi As Integer() = UkurButir(g, fb, lebarTeks)
            For i As Integer = 0 To tinggi.Length - 1
                total += tinggi(i)
                If i < tinggi.Length - 1 Then total += Skala(Me, JarakButirDasar)
            Next
        End If
        Return total + padY
    End Function

    Protected Overrides Sub OnParentChanged(e As EventArgs)
        MyBase.OnParentChanged(e)
        PosisikanPill()   ' DPI induk bisa berbeda dari saat konstruksi
        Invalidate()
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        PosisikanPill()
        Invalidate()
    End Sub

    Protected Overrides Sub OnDpiChangedAfterParent(e As EventArgs)
        MyBase.OnDpiChangedAfterParent(e)
        PosisikanPill()
        Invalidate()
    End Sub

#End Region

#Region "Gambar"

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim latar As Color = LatarKartu()

        ' Kartu: isi + tepi 1 px (digambar di dalam batas)
        Dim r As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(r, Skala(Me, RadiusDasar)),
              sikat As New SolidBrush(latar),
              pena As New Pen(TepiKartu(), 1.0F)
            g.FillPath(sikat, path)
            g.DrawPath(pena, path)
        End Using

        Dim padX As Integer = Skala(Me, PadXDasar)
        Dim padY As Integer = Skala(Me, PadYDasar)
        Dim indent As Integer = Skala(Me, IndentDasar)
        Dim lebarTeks As Integer = Math.Max(Skala(Me, 40), Width - padX * 2 - indent)

        Using fj As Font = FontJudul(), fb As Font = FontButir()
            Dim hHeader As Integer = TinggiHeader(g, fj)

            ' Subjudul di kanan pil (pil sendiri adalah kontrol anak)
            If _subjudul.Length > 0 Then
                Dim xSub As Integer = padX + _pill.Width + Skala(Me, JarakPillDasar)
                TextRenderer.DrawText(g, _subjudul, fj,
                                      New Rectangle(xSub, padY, Math.Max(1, Width - xSub - padX), hHeader),
                                      WarnaRole(), latar, FlagJudul)
            End If

            ' Butir: titik kecil berwarna role + teks dibungkus
            If _butir.Length > 0 Then
                Dim tinggi As Integer() = UkurButir(g, fb, lebarTeks)
                Dim tinggiBaris As Integer = CInt(Math.Ceiling(fb.GetHeight(g)))
                Dim diameter As Integer = Skala(Me, TitikButirDasar)
                Dim y As Integer = padY + hHeader + Skala(Me, JarakHeaderDasar)

                Using sikatTitik As New SolidBrush(WarnaRole())
                    For i As Integer = 0 To _butir.Length - 1
                        g.FillEllipse(sikatTitik, CSng(padX + Skala(Me, 2)),
                                      y + (tinggiBaris - diameter) / 2.0F, CSng(diameter), CSng(diameter))
                        TextRenderer.DrawText(g, _butir(i), fb,
                                              New Rectangle(padX + indent, y, lebarTeks, tinggi(i)),
                                              WarnaUser.TeksIsi, latar, FlagButir)
                        y += tinggi(i) + Skala(Me, JarakButirDasar)
                    Next
                End Using
            End If
        End Using
    End Sub

#End Region

End Class