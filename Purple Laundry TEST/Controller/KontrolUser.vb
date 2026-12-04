Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' =====================================================================
'  KontrolUser.vb
'  Kontrol tambahan khusus menu Kelola User. Memakai ulang:
'    - Module Warna   (KontrolModern.vb)  : Aksen, GarisHalus, TeksUtama, ...
'    - Module GambarHelper (KontrolModern.vb) : Skala(kontrol, nilai), PathBulat(rect, radius)
'    - Module WarnaUser (WarnaUser.vb)    : token warna tambahan
'
'  Status tahap (perbarui di KELOLA_USER_HANDOFF.md bagian 13):
'    [x] F2.1  LencanaPill, AvatarInisialWarna
'    [x] F2.2  KartuKpi
'    [x] F2.3  ComboModern, TombolAksi (+ enum GayaAksi)
'    [ ] F2.4  BarisUser
'    [ ] F2.5  ToastPanel, KartuPanduanRole
'
'  Konvensi semua kontrol di sini:
'    - <DesignerCategory("Code")>, dibuat lewat kode (bukan Designer)
'    - ukuran piksel lewat Skala() agar DPI-aware (basis 96 DPI)
'    - latar BELAKANG transparan (BackColor = Transparent) sehingga ikut
'      warna induk (mis. baris yang sedang di-hover). Karena itu induk
'      harus mengubah BackColor-nya saat hover, bukan menggambar warna
'      hover di OnPaint.
' =====================================================================

' =====================================================================
'  TAHAP F2.1
' =====================================================================

''' <summary>
''' Badge bentuk pil (role Admin/Kasir, status Aktif/Tidak aktif, "Akun Anda").
''' Ukuran otomatis mengikuti teks. Tidak fokusable (hanya penanda visual).
''' </summary>
<DesignerCategory("Code")>
Friend Class LencanaPill
    Inherits Control

    Private Const FlagTeks As TextFormatFlags =
        TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
        TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix Or
        TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis

    Private _latar As Color = WarnaUser.NonaktifLatar
    Private _warnaTeks As Color = WarnaUser.NonaktifTeks

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, False)
        BackColor = Color.Transparent
        TabStop = False
        AutoSize = True
        AccessibleRole = AccessibleRole.StaticText
        Perbarui()
    End Sub

#Region "Properti"

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Teks As String
        Get
            Return Text
        End Get
        Set(value As String)
            Text = If(value, String.Empty)
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WarnaLatar As Color
        Get
            Return _latar
        End Get
        Set(value As Color)
            _latar = value
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WarnaTeks As Color
        Get
            Return _warnaTeks
        End Get
        Set(value As Color)
            _warnaTeks = value
            Invalidate()
        End Set
    End Property

#End Region

#Region "Gaya siap pakai (sesuai prototipe web)"

    ''' <summary>"Admin" (ungu lembut) atau "Kasir" (biru muda).</summary>
    Friend Sub AturSebagaiRole(isAdmin As Boolean)
        If isAdmin Then
            Atur("Admin", WarnaUser.AdminLatar, WarnaUser.AdminTeks)
        Else
            Atur("Kasir", WarnaUser.KasirLatar, WarnaUser.KasirTeks)
        End If
    End Sub

    ''' <summary>"Aktif" (hijau) atau "Tidak aktif" (abu-abu).</summary>
    Friend Sub AturSebagaiStatus(aktif As Boolean)
        If aktif Then
            Atur("Aktif", WarnaUser.AktifLatar, WarnaUser.AktifTeks)
        Else
            Atur("Tidak aktif", WarnaUser.NonaktifLatar, WarnaUser.NonaktifTeks)
        End If
    End Sub

    ''' <summary>Penanda "Akun Anda" (kuning).</summary>
    Friend Sub AturSebagaiAkunAnda()
        Atur("Akun Anda", WarnaUser.AkunAndaLatar, WarnaUser.AkunAndaTeks)
    End Sub

    Private Sub Atur(teks As String, latar As Color, warnaTeks As Color)
        _latar = latar
        _warnaTeks = warnaTeks
        Text = teks
        Perbarui()
    End Sub

#End Region

#Region "Ukuran & gambar"

    Private Function BuatFont() As Font
        ' 8,5 pt tebal, tidak mengikuti font induk (konsisten di semua baris).
        Return New Font(Font.FontFamily, 8.5F, FontStyle.Bold, GraphicsUnit.Point)
    End Function

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim besar As New Size(Integer.MaxValue, Integer.MaxValue)
        Using f As Font = BuatFont(), g As Graphics = CreateGraphics()
            Dim lebarTeks As Integer = 0
            If Text.Length > 0 Then
                lebarTeks = TextRenderer.MeasureText(g, Text, f, besar, FlagTeks).Width
            End If
            Dim tinggiTeks As Integer = TextRenderer.MeasureText(g, "Ag", f, besar, FlagTeks).Height
            Return New Size(lebarTeks + Skala(Me, 20), tinggiTeks + Skala(Me, 6))
        End Using
    End Function

    Private Sub Perbarui()
        If AutoSize Then Size = GetPreferredSize(Size.Empty)
        Invalidate()
    End Sub

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        Perbarui()
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        Perbarui()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim r As New RectangleF(0.0F, 0.0F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(r, r.Height / 2.0F),
              sikat As New SolidBrush(_latar)
            g.FillPath(sikat, path)
        End Using

        Using f As Font = BuatFont()
            TextRenderer.DrawText(g, Text, f, ClientRectangle, _warnaTeks, _latar, FlagTeks)
        End Using
    End Sub

#End Region

End Class

''' <summary>
''' Avatar lingkaran berisi inisial, dengan warna yang bisa diatur
''' (Admin = ungu lembut, Kasir = biru muda). Pengganti AvatarInisial
''' (yang selalu ungu) tanpa mengubah KontrolModern.vb.
''' Ukuran bawaan 36 px (basis 96 DPI); huruf mengikuti tinggi kontrol.
''' </summary>
<DesignerCategory("Code")>
Friend Class AvatarInisialWarna
    Inherits Control

    Private _inisial As String = "?"
    Private _latar As Color = WarnaUser.AdminLatar
    Private _warnaTeks As Color = WarnaUser.AdminTeks

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, False)
        BackColor = Color.Transparent
        TabStop = False
        AccessibleRole = AccessibleRole.Graphic
        Size = New Size(Skala(Me, 36), Skala(Me, 36))
    End Sub

#Region "Properti"

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Inisial As String
        Get
            Return _inisial
        End Get
        Set(value As String)
            _inisial = If(String.IsNullOrEmpty(value), "?", value)
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WarnaLatar As Color
        Get
            Return _latar
        End Get
        Set(value As Color)
            _latar = value
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WarnaTeks As Color
        Get
            Return _warnaTeks
        End Get
        Set(value As Color)
            _warnaTeks = value
            Invalidate()
        End Set
    End Property

#End Region

    ''' <summary>Atur inisial + warna menurut role (admin: ungu lembut, kasir: biru muda).</summary>
    Friend Sub AturSebagaiRole(isAdmin As Boolean, inisial As String)
        If isAdmin Then
            _latar = WarnaUser.AdminLatar
            _warnaTeks = WarnaUser.AdminTeks
        Else
            _latar = WarnaUser.KasirLatar
            _warnaTeks = WarnaUser.KasirTeks
        End If
        Me.Inisial = inisial   ' memicu Invalidate
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit

        Using sikatLatar As New SolidBrush(_latar)
            g.FillEllipse(sikatLatar, 0.0F, 0.0F, Width - 1.0F, Height - 1.0F)
        End Using

        ' Tinggi huruf = 36% tinggi kontrol (36 px -> ~13 px ~ 9,7 pt), sudah ikut DPI karena ukuran kontrol.
        Dim pxFont As Single = Math.Max(8.0F, Height * 0.36F)
        Using f As New Font(Font.FontFamily, pxFont, FontStyle.Bold, GraphicsUnit.Pixel),
              sikatTeks As New SolidBrush(_warnaTeks),
              format As New StringFormat(StringFormat.GenericTypographic)
            format.Alignment = StringAlignment.Center
            format.LineAlignment = StringAlignment.Center
            g.DrawString(_inisial, f, sikatTeks, New RectangleF(0.0F, 0.0F, Width, Height), format)
        End Using
    End Sub

End Class

' =====================================================================
'  TAHAP F2.2
' =====================================================================

''' <summary>
''' Kartu ringkasan (KPI) yang juga berfungsi sebagai tombol filter.
''' Tampilan: titik berwarna + judul, angka besar, keterangan kecil.
''' Border: 2 px aksen bila <see cref="Terpilih"/>, selain itu 1 px abu halus
''' (berubah ke <see cref="WarnaHover"/> saat kursor di atasnya).
''' Keyboard: Tab untuk fokus (cincin fokus), Enter / Spasi memicu <see cref="Klik"/>.
''' </summary>
<DesignerCategory("Code")>
<DefaultEvent("Klik")>
Friend Class KartuKpi
    Inherits Control

    Private Const FlagTeks As TextFormatFlags =
        TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.SingleLine Or
        TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis

    Private Shared ReadOnly KulturId As New Globalization.CultureInfo("id-ID")

    Private _judul As String = String.Empty
    Private _nilai As Integer
    Private _keterangan As String = String.Empty
    Private _warnaTitik As Color = Warna.Aksen
    Private _warnaHover As Color = WarnaUser.KpiHoverTotal
    Private _terpilih As Boolean
    Private _hover As Boolean
    Private _ditekan As Boolean

    ''' <summary>Dipicu saat kartu diklik mouse atau ditekan Enter/Spasi.</summary>
    Public Event Klik As EventHandler

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, True)
        BackColor = Color.Transparent
        TabStop = True
        Cursor = Cursors.Hand
        AccessibleRole = AccessibleRole.PushButton
        AccessibleDefaultActionDescription = "Terapkan filter"
        Size = New Size(Skala(Me, 200), Skala(Me, 108))
        PerbaruiAksesibel()
    End Sub

#Region "Properti"

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Judul As String
        Get
            Return _judul
        End Get
        Set(value As String)
            _judul = If(value, String.Empty)
            PerbaruiAksesibel()
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Nilai As Integer
        Get
            Return _nilai
        End Get
        Set(value As Integer)
            _nilai = value
            PerbaruiAksesibel()
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Keterangan As String
        Get
            Return _keterangan
        End Get
        Set(value As String)
            _keterangan = If(value, String.Empty)
            PerbaruiAksesibel()
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WarnaTitik As Color
        Get
            Return _warnaTitik
        End Get
        Set(value As Color)
            _warnaTitik = value
            Invalidate()
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WarnaHover As Color
        Get
            Return _warnaHover
        End Get
        Set(value As Color)
            _warnaHover = value
            Invalidate()
        End Set
    End Property

    ''' <summary>True = kartu ini adalah filter yang sedang aktif (border aksen 2 px).</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            PerbaruiAksesibel()
            Invalidate()
        End Set
    End Property

#End Region

    ''' <summary>Atur teks & warna sekaligus (nilai angka diisi terpisah lewat Nilai).</summary>
    Friend Sub Atur(judul As String, keterangan As String, warnaTitik As Color, warnaHover As Color)
        _judul = If(judul, String.Empty)
        _keterangan = If(keterangan, String.Empty)
        _warnaTitik = warnaTitik
        _warnaHover = warnaHover
        PerbaruiAksesibel()
        Invalidate()
    End Sub

    Private Sub PerbaruiAksesibel()
        AccessibleName = _judul & ": " & _nilai.ToString(KulturId) & If(_terpilih, ", filter aktif", "")
        AccessibleDescription = _keterangan
    End Sub

#Region "Font & ukuran"

    Private Function FontJudul() As Font
        Return New Font(Font.FontFamily, 9.0F, FontStyle.Regular, GraphicsUnit.Point)
    End Function

    Private Function FontNilai() As Font
        Return New Font(Font.FontFamily, 22.0F, FontStyle.Bold, GraphicsUnit.Point)
    End Function

    Private Function FontKeterangan() As Font
        Return New Font(Font.FontFamily, 9.0F, FontStyle.Regular, GraphicsUnit.Point)
    End Function

    Private Shared Function Tinggi(f As Font, g As Graphics) As Integer
        Return CInt(Math.Ceiling(f.GetHeight(g)))
    End Function

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Using g As Graphics = CreateGraphics(),
              fj As Font = FontJudul(), fn As Font = FontNilai(), fk As Font = FontKeterangan()
            Dim isi As Integer = Tinggi(fj, g) + Skala(Me, 8) + Tinggi(fn, g) + Skala(Me, 4) + Tinggi(fk, g)
            Return New Size(Skala(Me, 180), isi + Skala(Me, 16) * 2)
        End Using
    End Function

#End Region

#Region "Interaksi"

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        _ditekan = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button = MouseButtons.Left Then
            _ditekan = True
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        Dim adalahKlik As Boolean = _ditekan AndAlso e.Button = MouseButtons.Left AndAlso
                                    ClientRectangle.Contains(e.Location)
        _ditekan = False
        Invalidate()
        If adalahKlik Then RaiseEvent Klik(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        If keyData = Keys.Enter OrElse keyData = Keys.Space Then Return True
        Return MyBase.IsInputKey(keyData)
    End Function

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
            e.Handled = True
            e.SuppressKeyPress = True
            RaiseEvent Klik(Me, EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

#End Region

#Region "Gambar"

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim tebal As Single = If(_terpilih, Skala(Me, 2), Skala(Me, 1))
        Dim warnaTepi As Color = If(_terpilih, Warna.Aksen, If(_hover, _warnaHover, Warna.GarisHalus))
        Dim isi As Color = If(_ditekan, WarnaUser.HoverBaris, Color.White)

        ' Kartu (isi + border; border digambar di dalam batas agar tidak terpotong)
        Dim r As New RectangleF(tebal / 2.0F, tebal / 2.0F, Width - tebal, Height - tebal)
        Using path As GraphicsPath = PathBulat(r, Skala(Me, 14)),
              sikat As New SolidBrush(isi),
              pena As New Pen(warnaTepi, tebal)
            g.FillPath(sikat, path)
            g.DrawPath(pena, path)
        End Using

        ' Isi: blok [judul] [angka] [keterangan] dipusatkan vertikal
        Dim padX As Integer = Skala(Me, 16)
        Dim jarak1 As Integer = Skala(Me, 8)
        Dim jarak2 As Integer = Skala(Me, 4)
        Dim garis As Integer = Skala(Me, 8)   ' diameter titik

        Using fj As Font = FontJudul(), fn As Font = FontNilai(), fk As Font = FontKeterangan()
            Dim hJ As Integer = Tinggi(fj, g)
            Dim hN As Integer = Tinggi(fn, g)
            Dim hK As Integer = Tinggi(fk, g)
            Dim total As Integer = hJ + jarak1 + hN + jarak2 + hK
            Dim y As Integer = Math.Max(Skala(Me, 8), (Height - total) \ 2)

            ' Titik berwarna + judul
            Using sikatTitik As New SolidBrush(_warnaTitik)
                g.FillEllipse(sikatTitik, CSng(padX), y + (hJ - garis) / 2.0F, CSng(garis), CSng(garis))
            End Using
            Dim xJudul As Integer = padX + garis + jarak1
            TextRenderer.DrawText(g, _judul, fj,
                                  New Rectangle(xJudul, y, Math.Max(1, Width - xJudul - padX), hJ),
                                  Warna.TeksSekunder, isi, FlagTeks)
            y += hJ + jarak1

            ' Angka besar
            TextRenderer.DrawText(g, _nilai.ToString("N0", KulturId), fn,
                                  New Rectangle(padX, y, Math.Max(1, Width - padX * 2), hN),
                                  Warna.TeksUtama, isi, FlagTeks)
            y += hN + jarak2

            ' Keterangan
            TextRenderer.DrawText(g, _keterangan, fk,
                                  New Rectangle(padX, y, Math.Max(1, Width - padX * 2), hK),
                                  Warna.TeksSekunder, isi, FlagTeks)
        End Using

        ' Cincin fokus keyboard (di dalam border, selalu terlihat saat Tab)
        If Focused AndAlso ShowFocusCues Then
            Dim inset As Single = Skala(Me, 4) + tebal
            Dim rr As New RectangleF(inset, inset, Width - inset * 2.0F, Height - inset * 2.0F)
            Using pr As GraphicsPath = PathBulat(rr, Math.Max(2.0F, Skala(Me, 14) - inset)),
                  pena As New Pen(Warna.Aksen, Skala(Me, 2))
                g.DrawPath(pena, pr)
            End Using
        End If
    End Sub

#End Region

End Class

' =====================================================================
'  TAHAP F2.3
' =====================================================================

''' <summary>Gaya tombol aksi pada baris tabel (sesuai prototipe web).</summary>
Friend Enum GayaAksi
    Ubah          ' ungu lembut, teks tebal
    Netral        ' putih + tepi abu (mis. "Reset Sandi")
    Nonaktifkan   ' putih; hover merah lembut
    Aktifkan      ' hijau lembut, teks tebal
End Enum

''' <summary>
''' Tombol kecil (tinggi ~30 px) untuk kolom Aksi pada baris user.
''' Turunan Control (bukan Button) agar latar transparan & sudut membulat menyatu dengan baris.
'''
''' Mode "Mati" (soft-disabled) dipakai untuk akun sendiri: tampil redup, klik diabaikan,
''' TETAP bisa fokus/hover sehingga tooltip alasan muncul (kontrol dengan Enabled=False
''' tidak menampilkan tooltip) dan pembaca layar tetap membacakan alasannya.
''' </summary>
<DesignerCategory("Code")>
Friend Class TombolAksi
    Inherits Control

    Private Const FlagTeks As TextFormatFlags =
        TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
        TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix Or
        TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis

    Private _gaya As GayaAksi = GayaAksi.Netral
    Private _hover As Boolean
    Private _ditekan As Boolean
    Private _mati As Boolean
    Private _alasanMati As String = String.Empty
    Private _konteks As String = String.Empty
    Private ReadOnly _tip As New ToolTip()

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, True)
        BackColor = Color.Transparent
        TabStop = True
        Cursor = Cursors.Hand
        AccessibleRole = AccessibleRole.PushButton
        AutoSize = True
        Perbarui()
    End Sub

#Region "Properti"

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Gaya As GayaAksi
        Get
            Return _gaya
        End Get
        Set(value As GayaAksi)
            _gaya = value
            Perbarui()
        End Set
    End Property

    ''' <summary>True = tampil redup & klik diabaikan (tetap bisa difokuskan, tooltip tetap muncul).</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Mati As Boolean
        Get
            Return _mati
        End Get
        Set(value As Boolean)
            _mati = value
            _ditekan = False
            Cursor = If(value, Cursors.Default, Cursors.Hand)
            PerbaruiTeksBantu()
            Invalidate()
        End Set
    End Property

    ''' <summary>Alasan tombol mati (tooltip + deskripsi aksesibel).</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property AlasanMati As String
        Get
            Return _alasanMati
        End Get
        Set(value As String)
            _alasanMati = If(value, String.Empty)
            PerbaruiTeksBantu()
        End Set
    End Property

    ''' <summary>
    ''' Konteks untuk pembaca layar, mis. nama user: tombol "Ubah" dibacakan "Ubah Budi Santoso".
    ''' </summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property KonteksAksesibel As String
        Get
            Return _konteks
        End Get
        Set(value As String)
            _konteks = If(value, String.Empty)
            PerbaruiTeksBantu()
        End Set
    End Property

#End Region

#Region "Ukuran, tooltip, aksesibilitas"

    Private Function BuatFont() As Font
        Dim gayaFont As FontStyle =
            If(_gaya = GayaAksi.Ubah OrElse _gaya = GayaAksi.Aktifkan, FontStyle.Bold, FontStyle.Regular)
        Return New Font(Font.FontFamily, 9.0F, gayaFont, GraphicsUnit.Point)
    End Function

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim besar As New Size(Integer.MaxValue, Integer.MaxValue)
        Using f As Font = BuatFont(), g As Graphics = CreateGraphics()
            Dim lebarTeks As Integer = 0
            If Text.Length > 0 Then
                lebarTeks = TextRenderer.MeasureText(g, Text, f, besar, FlagTeks).Width
            End If
            Return New Size(Math.Max(Skala(Me, 64), lebarTeks + Skala(Me, 28)), Skala(Me, 30))
        End Using
    End Function

    Private Sub Perbarui()
        If AutoSize Then Size = GetPreferredSize(Size.Empty)
        PerbaruiTeksBantu()
        Invalidate()
    End Sub

    Private Sub PerbaruiTeksBantu()
        Dim nama As String = Text
        If _konteks.Length > 0 Then nama &= " " & _konteks
        If _mati Then nama &= " (tidak tersedia)"
        AccessibleName = nama
        AccessibleDescription = If(_mati, _alasanMati, String.Empty)
        _tip.SetToolTip(Me, If(_mati, _alasanMati, String.Empty))
    End Sub

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        Perbarui()
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        Perbarui()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _tip.Dispose()
        MyBase.Dispose(disposing)
    End Sub

#End Region

#Region "Interaksi"

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        _ditekan = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button = MouseButtons.Left AndAlso Not _mati Then
            _ditekan = True
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        _ditekan = False
        Invalidate()
    End Sub

    ''' <summary>Klik mouse (StandardClick) dan keyboard berakhir di sini; diabaikan bila Mati.</summary>
    Protected Overrides Sub OnClick(e As EventArgs)
        If _mati Then Return
        MyBase.OnClick(e)
    End Sub

    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        If keyData = Keys.Enter OrElse keyData = Keys.Space Then Return True
        Return MyBase.IsInputKey(keyData)
    End Function

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
            e.Handled = True
            e.SuppressKeyPress = True
            If Not _mati Then
                _ditekan = True
                Invalidate()
            End If
        End If
    End Sub

    Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
        MyBase.OnKeyUp(e)
        If (e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space) AndAlso _ditekan Then
            _ditekan = False
            Invalidate()
            OnClick(EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        _ditekan = False
        Invalidate()
    End Sub

#End Region

#Region "Gambar"

    Private Sub AmbilWarna(ByRef isi As Color, ByRef tepi As Color, ByRef teks As Color)
        If _mati Then
            isi = WarnaUser.TombolMatiLatar
            tepi = WarnaUser.TombolMatiTepi
            teks = Warna.TeksNonaktif
            Return
        End If

        Select Case _gaya
            Case GayaAksi.Ubah
                isi = If(_ditekan, Color.FromArgb(226, 220, 253), If(_hover, WarnaUser.UbahHover, WarnaUser.UbahLatar))
                tepi = WarnaUser.UbahTepi
                teks = WarnaUser.UbahTeks
            Case GayaAksi.Aktifkan
                isi = If(_ditekan, Color.FromArgb(187, 247, 208), If(_hover, WarnaUser.AktifkanHover, WarnaUser.AktifkanLatar))
                tepi = WarnaUser.AktifkanTepi
                teks = WarnaUser.AktifTeks
            Case GayaAksi.Nonaktifkan
                If _ditekan Then
                    isi = WarnaUser.BahayaLatar
                    tepi = WarnaUser.NonaktifkanHoverTepi
                    teks = Warna.Galat
                ElseIf _hover Then
                    isi = WarnaUser.NonaktifkanHoverLatar
                    tepi = WarnaUser.NonaktifkanHoverTepi
                    teks = Warna.Galat
                Else
                    isi = Color.White
                    tepi = Warna.GarisHalus
                    teks = WarnaUser.TeksIsi
                End If
            Case Else   ' Netral
                isi = If(_ditekan, Warna.TekanNetral, If(_hover, Warna.HoverNetral, Color.White))
                tepi = Warna.GarisHalus
                teks = WarnaUser.TeksIsi
        End Select
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim isi As Color, tepi As Color, warnaTeks As Color
        AmbilWarna(isi, tepi, warnaTeks)

        Dim radius As Single = Skala(Me, 8)
        Dim r As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(r, radius),
              sikat As New SolidBrush(isi),
              pena As New Pen(tepi, 1.0F)
            g.FillPath(sikat, path)
            g.DrawPath(pena, path)
        End Using

        Using f As Font = BuatFont()
            TextRenderer.DrawText(g, Text, f, ClientRectangle, warnaTeks, isi, FlagTeks)
        End Using

        ' Cincin fokus keyboard (di dalam tepi)
        If Focused AndAlso ShowFocusCues Then
            Dim tebal As Single = Skala(Me, 2)
            Dim rr As New RectangleF(tebal / 2.0F, tebal / 2.0F, Width - tebal, Height - tebal)
            Using pr As GraphicsPath = PathBulat(rr, radius),
                  pena As New Pen(Warna.Aksen, tebal)
                g.DrawPath(pena, pr)
            End Using
        End If
    End Sub

#End Region

End Class

''' <summary>
''' Dropdown pilihan (DropDownList) bergaya modern: border membulat, border berubah aksen saat
''' fokus, dan panah ▾ digambar jelas. Di dalamnya ComboBox asli sehingga keyboard
''' (Tab, panah, F4, Alt+Bawah, ketik huruf awal) dan pembaca layar bekerja normal.
'''
''' Cara kerja tampilan: ComboBox diletakkan di dalam panel pemotong yang menyembunyikan
''' border bawaannya; tombol panah bawaan ditutup kontrol panah buatan sendiri.
''' Latar putih (tanpa transparansi), sama seperti KolomTeksModern: letakkan di atas kartu putih.
'''
''' Penggunaan:
'''   combo.TambahItem("Semua role", "all") : combo.TambahItem("Role: Admin", "admin")
'''   combo.IndeksTerpilih = 0
'''   AddHandler combo.PilihanBerubah, Sub() ... combo.NilaiTerpilih ...
''' PilihanBerubah HANYA dipicu oleh pilihan pengguna, tidak oleh kode (IndeksTerpilih,
''' PilihBerdasarkanNilai, BersihkanItem) sehingga tidak terjadi putaran event.
''' </summary>
<DesignerCategory("Code")>
Friend Class ComboModern
    Inherits UserControl

    Private Const FlagItem As TextFormatFlags =
        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or
        TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis

    ''' <summary>Satu pilihan: teks tampil + nilai.</summary>
    Private Class ItemCombo
        Friend ReadOnly Teks As String
        Friend ReadOnly Nilai As String

        Friend Sub New(teks As String, nilai As String)
            Me.Teks = teks
            Me.Nilai = nilai
        End Sub

        Public Overrides Function ToString() As String
            Return Teks
        End Function
    End Class

    ''' <summary>Panah ▾ yang menutup tombol panah bawaan ComboBox.</summary>
    Private Class PanahBawah
        Inherits Control

        Public Event Ditekan As EventHandler

        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            SetStyle(ControlStyles.Selectable, False)
            BackColor = Color.White
            TabStop = False
            Cursor = Cursors.Hand
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If e.Button = MouseButtons.Left Then RaiseEvent Ditekan(Me, EventArgs.Empty)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g As Graphics = e.Graphics
            g.Clear(BackColor)
            g.SmoothingMode = SmoothingMode.AntiAlias

            Dim cx As Single = Width / 2.0F
            Dim cy As Single = Height / 2.0F
            Dim setengahLebar As Single = Skala(Me, 5)
            Dim setengahTinggi As Single = Skala(Me, 3)

            Using pena As New Pen(Warna.TeksSekunder, 1.8F)
                pena.StartCap = LineCap.Round
                pena.EndCap = LineCap.Round
                pena.LineJoin = LineJoin.Round
                g.DrawLines(pena, New PointF() {
                    New PointF(cx - setengahLebar, cy - setengahTinggi),
                    New PointF(cx, cy + setengahTinggi),
                    New PointF(cx + setengahLebar, cy - setengahTinggi)
                })
            End Using
        End Sub
    End Class

    Private WithEvents _combo As New ComboBox()
    Private ReadOnly _klip As New Panel()
    Private WithEvents _panah As New PanahBawah()
    Private _diam As Boolean            ' True = perubahan dari kode, jangan picu PilihanBerubah
    Private _tutupTerakhir As Integer   ' TickCount saat daftar terakhir menutup

    ''' <summary>Dipicu hanya saat PENGGUNA mengganti pilihan.</summary>
    Public Event PilihanBerubah As EventHandler

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        TabStop = False
        Size = New Size(Skala(Me, 160), Skala(Me, 38))

        _klip.BackColor = Color.White
        _klip.TabStop = False

        With _combo
            .DropDownStyle = ComboBoxStyle.DropDownList
            .FlatStyle = FlatStyle.Flat
            .DrawMode = DrawMode.OwnerDrawFixed
            .ItemHeight = Skala(Me, 18)
            .IntegralHeight = False
            .BackColor = Color.White
            .ForeColor = Warna.TeksUtama
        End With

        _klip.Controls.Add(_combo)
        Controls.Add(_klip)
        Controls.Add(_panah)
        _panah.BringToFront()
        TataLetak()
    End Sub

#Region "API publik"

    ''' <summary>Hapus semua pilihan (tidak memicu PilihanBerubah).</summary>
    Friend Sub BersihkanItem()
        _diam = True
        _combo.Items.Clear()
        _diam = False
        Invalidate()
    End Sub

    Friend Sub TambahItem(teks As String, nilai As String)
        _combo.Items.Add(New ItemCombo(teks, nilai))
    End Sub

    ''' <summary>Indeks terpilih (-1 = kosong). Mengubahnya lewat kode TIDAK memicu PilihanBerubah.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property IndeksTerpilih As Integer
        Get
            Return _combo.SelectedIndex
        End Get
        Set(value As Integer)
            _diam = True
            _combo.SelectedIndex = value
            _diam = False
        End Set
    End Property

    ''' <summary>Nilai item terpilih ("" bila tidak ada).</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property NilaiTerpilih As String
        Get
            Dim item As ItemCombo = TryCast(_combo.SelectedItem, ItemCombo)
            Return If(item Is Nothing, String.Empty, item.Nilai)
        End Get
    End Property

    ''' <summary>Teks tampil item terpilih ("" bila tidak ada).</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property TeksTerpilih As String
        Get
            Dim item As ItemCombo = TryCast(_combo.SelectedItem, ItemCombo)
            Return If(item Is Nothing, String.Empty, item.Teks)
        End Get
    End Property

    ''' <summary>Pilih item dengan nilai tertentu (tidak memicu event). False bila tidak ditemukan.</summary>
    Friend Function PilihBerdasarkanNilai(nilai As String) As Boolean
        For i As Integer = 0 To _combo.Items.Count - 1
            Dim item As ItemCombo = TryCast(_combo.Items(i), ItemCombo)
            If item IsNot Nothing AndAlso String.Equals(item.Nilai, nilai, StringComparison.Ordinal) Then
                IndeksTerpilih = i
                Return True
            End If
        Next
        Return False
    End Function

    ''' <summary>Nama untuk pembaca layar (wajib diisi, mis. "Filter role").</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property NamaAksesibel As String
        Get
            Return _combo.AccessibleName
        End Get
        Set(value As String)
            _combo.AccessibleName = value
        End Set
    End Property

    ''' <summary>Fokuskan ComboBox di dalamnya.</summary>
    Friend Sub FokusKan()
        _combo.Focus()
    End Sub

#End Region

#Region "Event internal"

    Private Sub Combo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles _combo.SelectedIndexChanged
        If Not _diam Then RaiseEvent PilihanBerubah(Me, EventArgs.Empty)
    End Sub

    Private Sub Combo_Enter(sender As Object, e As EventArgs) Handles _combo.Enter
        Invalidate()
    End Sub

    Private Sub Combo_Leave(sender As Object, e As EventArgs) Handles _combo.Leave
        Invalidate()
    End Sub

    Private Sub Combo_DropDownClosed(sender As Object, e As EventArgs) Handles _combo.DropDownClosed
        _tutupTerakhir = Environment.TickCount
        Invalidate()
    End Sub

    Private Sub Panah_Ditekan(sender As Object, e As EventArgs) Handles _panah.Ditekan
        _combo.Focus()
        ' Klik pada panah saat daftar terbuka menutup daftar lebih dulu (kehilangan capture);
        ' jangan langsung membukanya lagi.
        If Environment.TickCount - _tutupTerakhir < 250 Then Return
        _combo.DroppedDown = Not _combo.DroppedDown
    End Sub

    Private Sub Combo_DrawItem(sender As Object, e As DrawItemEventArgs) Handles _combo.DrawItem
        If e.Index < 0 Then Return

        Dim bagianEdit As Boolean = (e.State And DrawItemState.ComboBoxEdit) = DrawItemState.ComboBoxEdit
        Dim disorot As Boolean = Not bagianEdit AndAlso (e.State And DrawItemState.Selected) = DrawItemState.Selected
        Dim latar As Color = If(disorot, Warna.AksenLembut, Color.White)
        Dim pad As Integer = If(bagianEdit, Skala(Me, 3), Skala(Me, 8))

        Using sikat As New SolidBrush(latar)
            e.Graphics.FillRectangle(sikat, e.Bounds)
        End Using

        Dim area As New Rectangle(e.Bounds.X + pad, e.Bounds.Y, Math.Max(1, e.Bounds.Width - pad), e.Bounds.Height)
        TextRenderer.DrawText(e.Graphics, _combo.Items(e.Index).ToString(), e.Font, area,
                              Warna.TeksUtama, latar, FlagItem)
    End Sub

#End Region

#Region "Tata letak & gambar"

    Private Sub TataLetak()
        If _combo Is Nothing Then Return

        Dim px As Integer = Skala(Me, 10)
        Dim lebarPanah As Integer = Skala(Me, 34)   ' lebih lebar dari tombol panah bawaan di semua DPI
        Dim tepi As Integer = Skala(Me, 2)

        Dim tinggiCombo As Integer = _combo.Height
        Dim tinggiKlip As Integer = Math.Max(4, tinggiCombo - 2)
        Dim lebarKlip As Integer = Math.Max(10, Width - px - tepi)

        ' Panel pemotong: border 1 px ComboBox jatuh di luar area potong sehingga tak terlihat.
        _klip.SetBounds(px, (Height - tinggiKlip) \ 2, lebarKlip, tinggiKlip)
        _combo.SetBounds(-1, -1, lebarKlip + 2, tinggiCombo)
        _combo.DropDownWidth = Math.Max(Width, 10)

        _panah.SetBounds(Width - lebarPanah - tepi, tepi, lebarPanah, Math.Max(4, Height - tepi * 2))
        _panah.BringToFront()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        TataLetak()
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        If _combo IsNot Nothing Then
            _combo.Font = Font
            TataLetak()
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        _combo.Focus()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim fokus As Boolean = _combo.Focused
        Dim warnaGaris As Color = If(fokus, Warna.Aksen, Warna.BorderInput)
        Dim tebal As Single = If(fokus, Skala(Me, 2), Skala(Me, 1))

        Dim r As New RectangleF(tebal / 2.0F, tebal / 2.0F, Width - tebal, Height - tebal)
        Using path As GraphicsPath = PathBulat(r, Skala(Me, 10)),
              pena As New Pen(warnaGaris, tebal)
            g.DrawPath(pena, path)
        End Using
    End Sub

#End Region

End Class

' >>> TAMBAHKAN TAHAP BERIKUTNYA (F2.4 dst.) DI BAWAH GARIS INI, JANGAN MENULIS ULANG KELAS DI ATAS <<<