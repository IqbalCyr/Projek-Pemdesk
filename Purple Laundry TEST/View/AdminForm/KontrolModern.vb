Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' =====================================================================
'  KontrolModern.vb
'  Kontrol & palet bersama untuk dialog bergaya modern.
'  Tambahkan file ini ke project (satu folder dengan DialogEditPelanggan),
'  lalu Build sekali supaya Designer mengenali kontrolnya.
' =====================================================================

''' <summary>Palet warna. Satu aksen (ungu) untuk elemen interaktif, sisanya netral.</summary>
Friend Module Warna
    Friend ReadOnly Aksen As Color = Color.FromArgb(108, 60, 233)       ' kontras 6:1 dengan putih
    Friend ReadOnly AksenHover As Color = Color.FromArgb(91, 46, 214)
    Friend ReadOnly AksenTekan As Color = Color.FromArgb(76, 36, 185)
    Friend ReadOnly AksenLembut As Color = Color.FromArgb(240, 235, 254)

    Friend ReadOnly Permukaan As Color = Color.FromArgb(248, 249, 251)  ' footer
    Friend ReadOnly GarisHalus As Color = Color.FromArgb(222, 225, 234) ' border form & pemisah
    Friend ReadOnly TepiTombol As Color = Color.FromArgb(208, 213, 224)
    Friend ReadOnly BorderInput As Color = Color.FromArgb(136, 143, 160) ' >= 3:1 untuk batas kolom

    Friend ReadOnly TeksUtama As Color = Color.FromArgb(30, 34, 48)
    Friend ReadOnly TeksSekunder As Color = Color.FromArgb(96, 103, 120) ' >= 4.5:1 di atas putih
    Friend ReadOnly TeksNonaktif As Color = Color.FromArgb(150, 156, 170)

    Friend ReadOnly Sukses As Color = Color.FromArgb(21, 128, 61)
    Friend ReadOnly Galat As Color = Color.FromArgb(185, 28, 28)

    Friend ReadOnly HoverNetral As Color = Color.FromArgb(240, 241, 245)
    Friend ReadOnly TekanNetral As Color = Color.FromArgb(228, 230, 236)
End Module

Friend Module GambarHelper

    ''' <summary>Skalakan nilai piksel (basis 96 DPI) sesuai DPI kontrol.</summary>
    Friend Function Skala(kontrol As Control, nilai As Integer) As Integer
        Return CInt(Math.Round(nilai * kontrol.DeviceDpi / 96.0))
    End Function

    Friend Function PathBulat(r As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Single = Math.Min(radius * 2.0F, Math.Min(r.Width, r.Height))
        If d <= 0.0F Then
            path.AddRectangle(r)
            Return path
        End If
        path.AddArc(r.X, r.Y, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

End Module

Friend Enum GayaTombol
    Utama      ' diisi aksen, untuk aksi utama
    Sekunder   ' putih + garis tepi, untuk aksi pendukung
    Ikon       ' tanpa latar, ikon silang (tutup)
End Enum

''' <summary>Tombol datar dengan sudut membulat, state hover/tekan, dan cincin fokus keyboard.</summary>
<DesignerCategory("Code")>
Friend Class TombolModern
    Inherits Button

    Private _gaya As GayaTombol = GayaTombol.Utama
    Private _hover As Boolean
    Private _ditekan As Boolean

    <DefaultValue(GayaTombol.Utama)>
    Public Property Gaya As GayaTombol
        Get
            Return _gaya
        End Get
        Set(value As GayaTombol)
            _gaya = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Cursor = Cursors.Hand
    End Sub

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

    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        MyBase.OnMouseDown(mevent)
        If mevent.Button = MouseButtons.Left Then
            _ditekan = True
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        MyBase.OnMouseUp(mevent)
        _ditekan = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        Dim g As Graphics = pevent.Graphics
        g.Clear(BackColor)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim warnaIsi As Color
        Dim warnaTeks As Color
        Dim warnaTepi As Color = Warna.TepiTombol
        Dim adaTepi As Boolean = False

        If Not Enabled Then
            If _gaya = GayaTombol.Utama Then
                warnaIsi = Color.FromArgb(200, 188, 244)
                warnaTeks = Color.White
            Else
                warnaIsi = BackColor
                warnaTeks = Warna.TeksNonaktif
            End If
        ElseIf _gaya = GayaTombol.Utama Then
            warnaIsi = If(_ditekan, Warna.AksenTekan, If(_hover, Warna.AksenHover, Warna.Aksen))
            warnaTeks = Color.White
        ElseIf _gaya = GayaTombol.Sekunder Then
            warnaIsi = If(_ditekan, Warna.TekanNetral, If(_hover, Warna.HoverNetral, Color.White))
            warnaTeks = Warna.TeksUtama
            adaTepi = True
        Else
            warnaIsi = If(_ditekan, Warna.TekanNetral, If(_hover, Warna.HoverNetral, BackColor))
            warnaTeks = Warna.TeksSekunder
        End If

        Dim radius As Single = Skala(Me, 8)
        Dim rect As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)

        Using path As GraphicsPath = PathBulat(rect, radius),
              sikat As New SolidBrush(warnaIsi)
            g.FillPath(sikat, path)
            If adaTepi Then
                Using pena As New Pen(warnaTepi, 1.0F)
                    g.DrawPath(pena, path)
                End Using
            End If
        End Using

        If _gaya = GayaTombol.Ikon Then
            Dim setengah As Single = Skala(Me, 5)
            Dim cx As Single = Width / 2.0F
            Dim cy As Single = Height / 2.0F
            Using pena As New Pen(warnaTeks, 1.6F)
                pena.StartCap = LineCap.Round
                pena.EndCap = LineCap.Round
                g.DrawLine(pena, cx - setengah, cy - setengah, cx + setengah, cy + setengah)
                g.DrawLine(pena, cx - setengah, cy + setengah, cx + setengah, cy - setengah)
            End Using
        Else
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, warnaTeks,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                                  TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or
                                  TextFormatFlags.NoPrefix)
        End If

        ' Cincin fokus keyboard (selalu terlihat saat Tab)
        If Focused AndAlso ShowFocusCues Then
            If _gaya = GayaTombol.Utama Then
                Dim inset As Single = Skala(Me, 3)
                Dim rr As New RectangleF(inset, inset, Width - inset * 2.0F, Height - inset * 2.0F)
                Using pr As GraphicsPath = PathBulat(rr, Math.Max(2.0F, radius - inset)),
                      pena As New Pen(Color.White, Skala(Me, 2))
                    g.DrawPath(pena, pr)
                End Using
            Else
                Dim tebal As Single = Skala(Me, 2)
                Dim rr As New RectangleF(tebal / 2.0F, tebal / 2.0F, Width - tebal, Height - tebal)
                Using pr As GraphicsPath = PathBulat(rr, radius),
                      pena As New Pen(Warna.Aksen, tebal)
                    g.DrawPath(pena, pr)
                End Using
            End If
        End If
    End Sub

End Class

''' <summary>
''' Kolom teks dengan sudut membulat. Border berubah menjadi aksen saat fokus
''' dan merah saat ada pesan error. TextBox asli ada di dalamnya sehingga
''' keyboard, clipboard, dan screen reader tetap bekerja normal.
''' </summary>
<DesignerCategory("Code")>
Friend Class KolomTeksModern
    Inherits UserControl


    Private WithEvents _teks As New TextBox()
    Private _pesanError As String = String.Empty
    Private _petunjuk As String = String.Empty

    Public Event Masuk As EventHandler
    Public Event Keluar As EventHandler

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Cursor = Cursors.IBeam
        _teks.BorderStyle = BorderStyle.None
        _teks.BackColor = Color.White
        _teks.ForeColor = Warna.TeksUtama
        Controls.Add(_teks)
        TataLetak()
    End Sub

#Region "Properti"

    Public Overrides Property Text As String
        Get
            If _teks Is Nothing Then Return MyBase.Text
            Return _teks.Text
        End Get
        Set(value As String)
            If _teks Is Nothing Then
                MyBase.Text = value
            Else
                _teks.Text = value
            End If
        End Set
    End Property

    <DefaultValue(False)>
    Public Property Multiline As Boolean
        Get
            Return _teks.Multiline
        End Get
        Set(value As Boolean)
            _teks.Multiline = value
            _teks.AcceptsReturn = value
            _teks.WordWrap = True
            _teks.ScrollBars = ScrollBars.None
            TataLetak()
        End Set
    End Property

    ''' <summary>Contoh format (bukan pengganti label). Hanya untuk kolom satu baris.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Petunjuk As String
        Get
            Return _petunjuk
        End Get
        Set(value As String)
            _petunjuk = If(value, String.Empty)
            TextBoxPlaceholder.SetCueBanner(_teks, _petunjuk)
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property NamaAksesibel As String
        Get
            Return _teks.AccessibleName
        End Get
        Set(value As String)
            _teks.AccessibleName = value
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DeskripsiAksesibel As String
        Get
            Return _teks.AccessibleDescription
        End Get
        Set(value As String)
            _teks.AccessibleDescription = value
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property PesanError As String
        Get
            Return _pesanError
        End Get
        Set(value As String)
            _pesanError = If(value, String.Empty)
            Invalidate()
        End Set
    End Property

#End Region

    Public Sub FokusDanPilih()
        _teks.Focus()
        _teks.SelectAll()
    End Sub

#Region "Event TextBox internal"

    Private Sub Teks_Enter(sender As Object, e As EventArgs) Handles _teks.Enter
        Invalidate()
        RaiseEvent Masuk(Me, EventArgs.Empty)
    End Sub

    Private Sub Teks_Leave(sender As Object, e As EventArgs) Handles _teks.Leave
        Invalidate()
        RaiseEvent Keluar(Me, EventArgs.Empty)
    End Sub

    Private Sub Teks_TextChanged(sender As Object, e As EventArgs) Handles _teks.TextChanged
        OnTextChanged(EventArgs.Empty)
    End Sub

#End Region

#Region "Layout & gambar"

    Private Sub TataLetak()
        If _teks Is Nothing Then Return
        Dim px As Integer = Skala(Me, 12)
        Dim lebar As Integer = Math.Max(10, Width - px * 2)
        If _teks.Multiline Then
            Dim py As Integer = Skala(Me, 10)
            _teks.SetBounds(px, py, lebar, Math.Max(10, Height - py * 2))
        Else
            _teks.Width = lebar
            _teks.Left = px
            _teks.Top = Math.Max(0, (Height - _teks.Height) \ 2)
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        TataLetak()
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        If _teks IsNot Nothing Then
            _teks.Font = Font
            TataLetak()
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        _teks.Focus()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim fokus As Boolean = _teks.Focused
        Dim adaError As Boolean = Not String.IsNullOrEmpty(_pesanError)
        Dim warnaGaris As Color = If(adaError, Warna.Galat, If(fokus, Warna.Aksen, Warna.BorderInput))
        Dim tebal As Single = If(fokus OrElse adaError, Skala(Me, 2), Skala(Me, 1))

        Dim r As New RectangleF(tebal / 2.0F, tebal / 2.0F, Width - tebal, Height - tebal)
        Using path As GraphicsPath = PathBulat(r, Skala(Me, 8)),
              pena As New Pen(warnaGaris, tebal)
            g.DrawPath(pena, path)
        End Using
    End Sub

#End Region

End Class

''' <summary>Lingkaran berisi inisial nama (penanda identitas pelanggan).</summary>
<DesignerCategory("Code")>
Friend Class AvatarInisial
    Inherits Control

    Private _inisial As String = "?"

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        TabStop = False
    End Sub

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

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(BackColor)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit

        Using sikatLatar As New SolidBrush(Warna.AksenLembut)
            g.FillEllipse(sikatLatar, 0.0F, 0.0F, Width - 1.0F, Height - 1.0F)
        End Using

        Using sikatTeks As New SolidBrush(Warna.Aksen),
              format As New StringFormat()
            format.Alignment = StringAlignment.Center
            format.LineAlignment = StringAlignment.Center
            g.DrawString(_inisial, Font, sikatTeks, New RectangleF(0.0F, 0.0F, Width, Height), format)
        End Using
    End Sub

End Class