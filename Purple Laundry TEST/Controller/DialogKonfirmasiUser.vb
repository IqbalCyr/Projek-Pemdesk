Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' =====================================================================
'  DialogKonfirmasiUser.vb   (tahap F5, bagian 2 dari 2)
'  Dialog konfirmasi Nonaktifkan / Aktifkan kembali akun (handoff 6.7).
'  Tanpa Designer. Berisi:
'    - TombolKonfirmasi      : tombol berwarna (merah / hijau)
'    - IkonStatusDialog      : lingkaran + ikon peringatan / centang
'    - DialogKonfirmasiUser  : dialog modal
'
'  Pemakaian (dari KelolaUser.BukaDialogToggle):
'    Using dlg As New DialogKonfirmasiUser(u, u.IsActive, IdAkunLogin())
'      If dlg.ShowDialog(IndukDialog()) = DialogResult.OK Then
'          SelesaiAksi(dlg.PesanToast, dlg.JenisToastHasil)
'      End If
'    End Using
'  (u.IsActive = True berarti aksinya NONAKTIFKAN.)
'
'  Dialog menyimpan sendiri lewat UserAdminDAO.SetAktif dan hanya ditutup
'  setelah sukses. Penolakan DAO (akun sendiri, admin terakhir) tampil di
'  baris galat di dalam dialog.
' =====================================================================

''' <summary>Tombol berisi warna penuh (mis. merah "Ya, Nonaktifkan"), pola sama dengan TombolModern.</summary>
<DesignerCategory("Code")>
Friend Class TombolKonfirmasi
    Inherits Button

    Private _isi As Color = Warna.Aksen
    Private _isiHover As Color = Warna.AksenHover
    Private _hover As Boolean
    Private _ditekan As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Cursor = Cursors.Hand
    End Sub

    ''' <summary>Atur warna isi normal dan hover (teks selalu putih).</summary>
    Friend Sub AturWarna(isi As Color, isiHover As Color)
        _isi = isi
        _isiHover = isiHover
        Invalidate()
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
        If Not Enabled Then
            warnaIsi = ControlPaint.Light(_isi, 0.6F)
        ElseIf _ditekan Then
            warnaIsi = ControlPaint.Dark(_isiHover, 0.1F)
        ElseIf _hover Then
            warnaIsi = _isiHover
        Else
            warnaIsi = _isi
        End If

        Dim radius As Single = Skala(Me, 8)
        Dim rect As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(rect, radius),
              sikat As New SolidBrush(warnaIsi)
            g.FillPath(sikat, path)
        End Using

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, Color.White,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                              TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or
                              TextFormatFlags.NoPrefix)

        ' Cincin fokus keyboard (putih di dalam, seperti tombol Utama)
        If Focused AndAlso ShowFocusCues Then
            Dim inset As Single = Skala(Me, 3)
            Dim rr As New RectangleF(inset, inset, Width - inset * 2.0F, Height - inset * 2.0F)
            Using pr As GraphicsPath = PathBulat(rr, Math.Max(2.0F, radius - inset)),
                  pena As New Pen(Color.White, Skala(Me, 2))
                g.DrawPath(pena, pr)
            End Using
        End If
    End Sub

End Class

''' <summary>Lingkaran lembut berisi ikon peringatan (merah) atau centang (hijau).</summary>
<DesignerCategory("Code")>
Friend Class IkonStatusDialog
    Inherits Control

    Private _peringatan As Boolean = True

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
        BackColor = Color.White
        AccessibleRole = AccessibleRole.Graphic
        Size = New Size(Skala(Me, 56), Skala(Me, 56))
    End Sub

    ''' <summary>True = peringatan (merah), False = centang (hijau).</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Peringatan As Boolean
        Get
            Return _peringatan
        End Get
        Set(value As Boolean)
            _peringatan = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(BackColor)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim latar As Color = If(_peringatan, WarnaUser.BahayaLatar, WarnaUser.SuksesLatar)
        Dim warnaIkon As Color = If(_peringatan, WarnaUser.Bahaya, Warna.Sukses)
        Dim tebal As Single = Math.Max(2.0F, Width * 0.055F)

        Using sikat As New SolidBrush(latar)
            g.FillEllipse(sikat, 0.0F, 0.0F, Width - 1.0F, Height - 1.0F)
        End Using

        Using pena As New Pen(warnaIkon, tebal)
            pena.StartCap = LineCap.Round
            pena.EndCap = LineCap.Round
            pena.LineJoin = LineJoin.Round

            If _peringatan Then
                ' Segitiga peringatan + tanda seru
                Dim cx As Single = Width / 2.0F
                Dim atas As Single = Height * 0.27F
                Dim bawah As Single = Height * 0.71F
                Dim setengah As Single = Width * 0.21F
                g.DrawPolygon(pena, New PointF() {
                    New PointF(cx, atas),
                    New PointF(cx + setengah, bawah),
                    New PointF(cx - setengah, bawah)
                })
                g.DrawLine(pena, cx, Height * 0.43F, cx, Height * 0.56F)
                Using sikatTitik As New SolidBrush(warnaIkon)
                    Dim d As Single = tebal * 1.1F
                    g.FillEllipse(sikatTitik, cx - d / 2.0F, Height * 0.62F - d / 2.0F, d, d)
                End Using
            Else
                ' Tanda centang
                g.DrawLines(pena, New PointF() {
                    New PointF(Width * 0.3F, Height * 0.52F),
                    New PointF(Width * 0.45F, Height * 0.66F),
                    New PointF(Width * 0.71F, Height * 0.36F)
                })
            End If
        End Using
    End Sub

End Class

''' <summary>Dialog modal konfirmasi Nonaktifkan / Aktifkan kembali akun user.</summary>
<DesignerCategory("Code")>
Friend Class DialogKonfirmasiUser
    Inherits Form

    Private ReadOnly _data As UserRow
    Private ReadOnly _nonaktifkan As Boolean
    Private ReadOnly _idPemanggil As Integer
    Private _pesanToast As String = String.Empty
    Private _jenisToast As JenisToast = JenisToast.Netral

    Private ReadOnly _ikon As New IkonStatusDialog()
    Private ReadOnly _lblJudul As Label
    Private ReadOnly _lblIsi As Label
    Private ReadOnly _lblGalat As Label
    Private ReadOnly _btnBatal As New TombolModern()
    Private WithEvents _btnYa As New TombolKonfirmasi()

    Private ReadOnly _fJudul As Font
    Private ReadOnly _fIsi As Font
    Private ReadOnly _fKecil As Font
    Private ReadOnly _fTombol As Font

    ''' <summary>Pesan toast hasil (terisi setelah DialogResult.OK).</summary>
    Friend ReadOnly Property PesanToast As String
        Get
            Return _pesanToast
        End Get
    End Property

    ''' <summary>Jenis toast hasil: Netral untuk nonaktifkan, Sukses untuk aktifkan.</summary>
    Friend ReadOnly Property JenisToastHasil As JenisToast
        Get
            Return _jenisToast
        End Get
    End Property

    ''' <param name="data">User yang diubah statusnya (wajib).</param>
    ''' <param name="nonaktifkan">True = menonaktifkan akun; False = mengaktifkan kembali.</param>
    ''' <param name="idPemanggil">Id akun yang sedang login.</param>
    Public Sub New(data As UserRow, nonaktifkan As Boolean, idPemanggil As Integer)
        MyBase.New()
        If data Is Nothing Then Throw New ArgumentNullException(NameOf(data))
        _data = data
        _nonaktifkan = nonaktifkan
        _idPemanggil = idPemanggil

        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterParent
        ShowInTaskbar = False

        Dim fam As FontFamily = Font.FontFamily
        _fJudul = New Font(fam, 12.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fIsi = New Font(fam, 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        _fKecil = New Font(fam, 8.5F, FontStyle.Regular, GraphicsUnit.Point)
        _fTombol = New Font(fam, 9.5F, FontStyle.Bold, GraphicsUnit.Point)

        Dim judul As String
        Dim isi As String
        If nonaktifkan Then
            judul = "Nonaktifkan Akun " & data.NamaLengkap & "?"
            isi = "User @" & data.Username & " tidak akan dapat login ke aplikasi, " &
                  "namun riwayat transaksi sebelumnya tetap tersimpan aman."
        Else
            judul = "Aktifkan Kembali " & data.NamaLengkap & "?"
            isi = "Akun @" & data.Username & " akan diaktifkan kembali dan dapat login sesuai role " &
                  If(data.IsAdmin, "Admin", "Kasir") & "."
        End If

        _lblJudul = BuatLabel(judul, _fJudul, Warna.TeksUtama)
        _lblIsi = BuatLabel(isi, _fIsi, Warna.TeksSekunder)
        _lblGalat = BuatLabel(String.Empty, _fKecil, Warna.Galat)

        BangunKontrol()
        Susun()
    End Sub

    Private Shared Function BuatLabel(teks As String, f As Font, warna As Color) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.UseMnemonic = False
        l.Text = teks
        l.Font = f
        l.ForeColor = warna
        l.BackColor = Color.White
        l.TextAlign = ContentAlignment.TopCenter     ' teks dibungkus per baris, rata tengah
        Return l
    End Function

    Private Function Px(n As Integer) As Integer
        Return Skala(Me, n)
    End Function

    Private Function TinggiTeks(teks As String, f As Font, lebar As Integer) As Integer
        Dim flag As TextFormatFlags = TextFormatFlags.WordBreak Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix
        Return TextRenderer.MeasureText(teks, f, New Size(Math.Max(10, lebar - Px(6)), Integer.MaxValue), flag).Height + Px(4)
    End Function

#Region "Bangun & tata letak"

    Private Sub BangunKontrol()
        Text = _lblJudul.Text                        ' nama jendela untuk pembaca layar
        _ikon.Peringatan = _nonaktifkan
        _ikon.AccessibleName = If(_nonaktifkan, "Peringatan", "Konfirmasi")

        _btnBatal.Text = "Batal"
        _btnBatal.Gaya = GayaTombol.Sekunder
        _btnBatal.Font = _fTombol
        _btnBatal.BackColor = Color.White
        _btnBatal.DialogResult = DialogResult.Cancel

        _btnYa.Font = _fTombol
        _btnYa.BackColor = Color.White
        If _nonaktifkan Then
            _btnYa.Text = "Ya, Nonaktifkan"
            _btnYa.AturWarna(WarnaUser.Bahaya, WarnaUser.BahayaHover)
        Else
            _btnYa.Text = "Ya, Aktifkan"
            _btnYa.AturWarna(WarnaUser.SuksesTombol, WarnaUser.SuksesTombolHover)
        End If
        ' DialogResult dibiarkan None: ditutup hanya setelah DAO sukses.

        ' Aksi yang merusak (nonaktifkan): Batal lebih dulu di urutan Tab dan menjadi tombol Enter.
        If _nonaktifkan Then
            _btnBatal.TabIndex = 0
            _btnYa.TabIndex = 1
            AcceptButton = _btnBatal
        Else
            _btnYa.TabIndex = 0
            _btnBatal.TabIndex = 1
            AcceptButton = _btnYa
        End If
        CancelButton = _btnBatal

        Controls.AddRange(New Control() {_ikon, _lblJudul, _lblIsi, _lblGalat, _btnBatal, _btnYa})
    End Sub

    Private Sub Susun()
        Dim lebar As Integer = Px(384)
        Dim pad As Integer = Px(28)
        Dim lc As Integer = lebar - pad * 2

        Dim y As Integer = Px(28)
        Dim ukuranIkon As Integer = Px(56)
        _ikon.SetBounds((lebar - ukuranIkon) \ 2, y, ukuranIkon, ukuranIkon)
        y += ukuranIkon + Px(16)

        Dim hJudul As Integer = TinggiTeks(_lblJudul.Text, _fJudul, lc)
        _lblJudul.SetBounds(pad, y, lc, hJudul)
        y += hJudul + Px(8)

        Dim hIsi As Integer = TinggiTeks(_lblIsi.Text, _fIsi, lc)
        _lblIsi.SetBounds(pad, y, lc, hIsi)
        y += hIsi + Px(8)

        ' Baris galat: ruang tetap dua baris (pesan DAO bisa panjang)
        Dim hGalat As Integer = _fKecil.Height * 2 + Px(4)
        _lblGalat.SetBounds(pad, y, lc, hGalat)
        y += hGalat + Px(12)

        Dim gap As Integer = Px(12)
        Dim wTombol As Integer = (lc - gap) \ 2
        Dim hTombol As Integer = Px(40)
        _btnBatal.SetBounds(pad, y, wTombol, hTombol)
        _btnYa.SetBounds(pad + wTombol + gap, y, lc - wTombol - gap, hTombol)
        y += hTombol + Px(24)

        ClientSize = New Size(lebar, y)
    End Sub

    Protected Overrides Sub OnSizeChanged(e As EventArgs)
        MyBase.OnSizeChanged(e)
        If Width > 0 AndAlso Height > 0 Then
            Using path As GraphicsPath = PathBulat(New RectangleF(0.0F, 0.0F, Width, Height), Px(16))
                Region = New Region(path)
            End Using
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim r As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(r, Px(16)),
              pena As New Pen(Warna.GarisHalus, 1.0F)
            g.DrawPath(pena, path)
        End Using
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        ' Fokus awal: Batal untuk aksi merusak, tombol Ya untuk mengaktifkan kembali.
        If _nonaktifkan Then _btnBatal.Focus() Else _btnYa.Focus()
    End Sub

#End Region

#Region "Aksi"

    Private Sub SetSibuk(sibuk As Boolean)
        UseWaitCursor = sibuk
        _btnYa.Enabled = Not sibuk
        _btnBatal.Enabled = Not sibuk
        If sibuk Then Refresh()
    End Sub

    Private Sub BtnYa_Click(sender As Object, e As EventArgs) Handles _btnYa.Click
        _lblGalat.Text = String.Empty

        Dim hasil As HasilAksi
        SetSibuk(True)
        Try
            hasil = UserAdminDAO.SetAktif(_data.IdUser, Not _nonaktifkan, _idPemanggil)
        Finally
            SetSibuk(False)
        End Try

        If hasil = HasilAksi.Sukses Then
            If _nonaktifkan Then
                _pesanToast = "Akun @" & _data.Username & " dinonaktifkan."
                _jenisToast = JenisToast.Netral
            Else
                _pesanToast = "Akun @" & _data.Username & " telah diaktifkan kembali."
                _jenisToast = JenisToast.Sukses
            End If
            DialogResult = DialogResult.OK
        Else
            _lblGalat.Text = UserAdminDAO.PesanHasil(hasil)
            _btnBatal.Focus()
        End If
    End Sub

#End Region

    Protected Overrides Sub Dispose(disposing As Boolean)
        MyBase.Dispose(disposing)
        If disposing Then
            For Each f As Font In New Font() {_fJudul, _fIsi, _fKecil, _fTombol}
                If f IsNot Nothing Then f.Dispose()
            Next
        End If
    End Sub

End Class