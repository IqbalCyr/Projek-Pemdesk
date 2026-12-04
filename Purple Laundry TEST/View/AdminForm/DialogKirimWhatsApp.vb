Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Runtime.InteropServices

Public Class DialogKirimWhatsApp

    Private Const RADIUS_FORM As Integer = 18
    Private Const RADIUS_TOMBOL As Integer = 12
    Private Const RADIUS_PILL As Integer = 18
    Private Const RADIUS_INPUT As Integer = 12
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

    Private Shared ReadOnly WarnaHijau As Color = Color.FromArgb(22, 163, 74)
    Private Shared ReadOnly WarnaBorder As Color = Color.FromArgb(229, 231, 235)
    Private Shared ReadOnly WarnaInput As Color = Color.FromArgb(249, 250, 251)

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    Private ReadOnly _namaPelanggan As String
    Private ReadOnly _nomorWa As String
    Private ReadOnly _nominalTagihan As Decimal

    Public Sub New(pelanggan As PelangganModel.PelangganItemModel,
                   Optional nominalTagihan As Decimal = 0D)
        InitializeComponent()
        Me.DoubleBuffered = True

        _namaPelanggan = If(pelanggan IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(pelanggan.Nama),
                            pelanggan.Nama.Trim(),
                            "Pelanggan")
        _nomorWa = NormalisasiNomorWa(If(pelanggan IsNot Nothing, pelanggan.Telepon, String.Empty))
        _nominalTagihan = Math.Max(0D, nominalTagihan)

        If String.IsNullOrEmpty(_nomorWa) Then
            lblSubWa99.Text = $"{_namaPelanggan} • Nomor belum valid"
            lblSubWa99.ForeColor = Color.FromArgb(220, 38, 38)
        Else
            lblSubWa99.Text = $"{_namaPelanggan} • +{_nomorWa}"
            lblSubWa99.ForeColor = Color.FromArgb(107, 114, 128)
        End If

        UiHelper.TerapkanTombolBulat(btnKirimWa99, RADIUS_TOMBOL)
        UiHelper.TerapkanTombolBulat(btnBatalWa99, RADIUS_TOMBOL)
        UiHelper.TerapkanTombolBulat(btnCloseWa99, 18)
        UiHelper.TerapkanTombolBulat(btnTplAmbil99, RADIUS_PILL)
        UiHelper.TerapkanTombolBulat(btnTplTagihan99, RADIUS_PILL)
        UiHelper.TerapkanTombolBulat(btnTplPromo99, RADIUS_PILL)

        ' Agar form bisa digeser dengan menarik area header
        For Each ctl As Control In {pnlIconWa99, lblJudulWa99, lblSubWa99}
            AddHandler ctl.MouseDown, AddressOf GeserForm_MouseDown
        Next

        TerapkanTemplate("ambil")
        TerapkanRoundedForm()
    End Sub

    Private Shared Function NormalisasiNomorWa(rawHp As String) As String
        If String.IsNullOrWhiteSpace(rawHp) Then Return String.Empty
        Dim digits As New String(rawHp.Where(Function(c) Char.IsDigit(c)).ToArray())
        If String.IsNullOrEmpty(digits) Then Return String.Empty

        If digits.StartsWith("0") Then
            Return "62" & digits.Substring(1)
        End If
        If digits.StartsWith("8") Then
            Return "62" & digits
        End If
        Return digits
    End Function

#Region "Template"

    Private Sub TerapkanTemplate(jenis As String)
        Select Case jenis
            Case "ambil"
                txtPesanWa99.Text =
                    $"Halo {_namaPelanggan}  {Environment.NewLine} Cucianmu sudah selesai diproses dan siap diambil ya. ✨,  {Environment.NewLine} Catatan: Jangan lupa tunjukkan nota/sebutkan nama saat pengambilan ya.{Environment.NewLine}Terima kasih sudah mempercayakan cucianmu kepada kami! "
            Case "tagihan"
                txtPesanWa99.Text =
                    $"Halo {_namaPelanggan} {Environment.NewLine}{Environment.NewLine}" &
                    $"Kami ingin menginformasikan bahwa masih ada sisa pembayaran laundry sebesar {FormatNominal(_nominalTagihan)} yang belum terselesaikan. {Environment.NewLine}{Environment.NewLine}" &
                    $"Pembayaran bisa dilakukan langsung saat pengambilan atau melalui transfer/QRIS.{Environment.NewLine}Terima kasih "
            Case "promo"
                txtPesanWa99.Text =
                    $"Halo {_namaPelanggan}, nikmati layanan antar-jemput dan promo spesial dari laundry kami. Hubungi kami kapan saja bila membutuhkan layanan."
        End Select

        TandaiTemplateAktif(jenis)
    End Sub

    Private Shared Function FormatNominal(nominal As Decimal) As String
        Return $"Rp {nominal.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))}"
    End Function

    Private Sub TandaiTemplateAktif(jenisAktif As String)
        Dim daftarTombol As Tuple(Of String, Button)() = {
            Tuple.Create("ambil", btnTplAmbil99),
            Tuple.Create("tagihan", btnTplTagihan99),
            Tuple.Create("promo", btnTplPromo99)
        }

        For Each item In daftarTombol
            Dim aktif As Boolean = String.Equals(item.Item1, jenisAktif, StringComparison.OrdinalIgnoreCase)
            Dim btn As Button = item.Item2
            btn.BackColor = If(aktif, Color.FromArgb(220, 252, 231), Color.FromArgb(243, 244, 246))
            btn.ForeColor = If(aktif, Color.FromArgb(21, 128, 61), Color.FromArgb(55, 65, 81))
            btn.FlatAppearance.MouseOverBackColor = If(aktif, Color.FromArgb(187, 247, 208), Color.FromArgb(229, 231, 235))
        Next
    End Sub

    Private Sub btnTplAmbil99_Click(sender As Object, e As EventArgs) Handles btnTplAmbil99.Click
        TerapkanTemplate("ambil")
    End Sub

    Private Sub btnTplTagihan99_Click(sender As Object, e As EventArgs) Handles btnTplTagihan99.Click
        TerapkanTemplate("tagihan")
    End Sub

    Private Sub btnTplPromo99_Click(sender As Object, e As EventArgs) Handles btnTplPromo99.Click
        TerapkanTemplate("promo")
    End Sub

#End Region

#Region "Input pesan"

    Private Sub txtPesanWa99_TextChanged(sender As Object, e As EventArgs) Handles txtPesanWa99.TextChanged
        lblCounterWa99.Text = $"{txtPesanWa99.TextLength} / {txtPesanWa99.MaxLength}"
    End Sub

    Private Sub txtPesanWa99_Enter(sender As Object, e As EventArgs) Handles txtPesanWa99.Enter
        pnlPesanWa99.Invalidate()
    End Sub

    Private Sub txtPesanWa99_Leave(sender As Object, e As EventArgs) Handles txtPesanWa99.Leave
        pnlPesanWa99.Invalidate()
    End Sub

    Private Sub pnlPesanWa99_Click(sender As Object, e As EventArgs) Handles pnlPesanWa99.Click
        txtPesanWa99.Focus()
    End Sub

    ' Kotak input rounded dengan border hijau saat fokus
    Private Sub pnlPesanWa99_Paint(sender As Object, e As PaintEventArgs) Handles pnlPesanWa99.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlPesanWa99.Width - 1, pnlPesanWa99.Height - 1)
        Dim fokus As Boolean = txtPesanWa99.Focused
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_INPUT),
              brush As New SolidBrush(WarnaInput),
              pen As New Pen(If(fokus, WarnaHijau, WarnaBorder), If(fokus, 1.75F, 1.25F))
            e.Graphics.FillPath(brush, path)
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

#End Region

#Region "Ikon header & efek hover"

    ' Ikon lingkaran hijau dengan gelembung chat putih
    Private Sub pnlIconWa99_Paint(sender As Object, e As PaintEventArgs) Handles pnlIconWa99.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Using b As New SolidBrush(WarnaHijau)
            g.FillEllipse(b, 0, 0, 44, 44)
        End Using

        Using b As New SolidBrush(Color.White)
            g.FillEllipse(b, 11, 10, 22, 19)
            g.FillPolygon(b, {New Point(14, 25), New Point(11, 34), New Point(21, 28)})
        End Using

        Using b As New SolidBrush(WarnaHijau)
            g.FillEllipse(b, 15.5F, 18.0F, 3.4F, 3.4F)
            g.FillEllipse(b, 20.3F, 18.0F, 3.4F, 3.4F)
            g.FillEllipse(b, 25.1F, 18.0F, 3.4F, 3.4F)
        End Using
    End Sub

    Private Sub btnCloseWa99_MouseEnter(sender As Object, e As EventArgs) Handles btnCloseWa99.MouseEnter
        btnCloseWa99.ForeColor = Color.FromArgb(220, 38, 38)
    End Sub

    Private Sub btnCloseWa99_MouseLeave(sender As Object, e As EventArgs) Handles btnCloseWa99.MouseLeave
        btnCloseWa99.ForeColor = Color.FromArgb(156, 163, 175)
    End Sub

#End Region

#Region "Kirim"

    Private Sub btnKirimWa99_Click(sender As Object, e As EventArgs) Handles btnKirimWa99.Click
        If String.IsNullOrEmpty(_nomorWa) Then
            MessageBox.Show("Nomor telepon / WhatsApp pelanggan tidak valid.", "Informasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim isiPesan As String = txtPesanWa99.Text.Trim()
        If String.IsNullOrEmpty(isiPesan) Then
            MessageBox.Show("Silakan isi pesan WhatsApp terlebih dahulu.", "Validasi Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtPesanWa99.Focus()
            Return
        End If

        Try
            Dim encodedText As String = Uri.EscapeDataString(isiPesan)
            Dim url As String = $"https://wa.me/{_nomorWa}?text={encodedText}"
            Process.Start(New ProcessStartInfo With {
                .FileName = url,
                .UseShellExecute = True
            })
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show($"Gagal membuka WhatsApp: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "Form rounded, border & drag"

    Private Sub TerapkanRoundedForm()
        If Me.Width <= 0 OrElse Me.Height <= 0 Then Return
        Dim rectRegion As New Rectangle(0, 0, Me.Width, Me.Height)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rectRegion, RADIUS_FORM)
            If Me.Region IsNot Nothing Then
                Me.Region.Dispose()
            End If
            Me.Region = New Region(path)
        End Using
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        TerapkanRoundedForm()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rectBorder As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rectBorder, RADIUS_FORM),
              penBorder As New Pen(Color.FromArgb(209, 213, 219), 1.25F)
            e.Graphics.DrawPath(penBorder, path)
        End Using
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        MulaiGeser(e)
    End Sub

    Private Sub GeserForm_MouseDown(sender As Object, e As MouseEventArgs)
        MulaiGeser(e)
    End Sub

    Private Sub MulaiGeser(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            ReleaseCapture()
            SendMessage(Me.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
        End If
    End Sub

#End Region

End Class