Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Class DialogKonfirmasiStatus

    Private Const RADIUS_TOMBOL As Integer = 10
    Private Const RADIUS_FORM As Integer = 16

    Private ReadOnly _sedangAktif As Boolean
    Private ReadOnly _warnaAksen As Color
    Private ReadOnly _warnaBgIcon As Color

    Public Sub New(pelanggan As PelangganModel.PelangganItemModel)
        InitializeComponent()
        Me.DoubleBuffered = True

        _sedangAktif = (pelanggan IsNot Nothing AndAlso pelanggan.IsActive)
        Dim namaPelanggan As String = If(pelanggan IsNot Nothing, pelanggan.Nama, "Pelanggan")

        _warnaAksen = If(_sedangAktif, Color.FromArgb(220, 38, 38), Color.FromArgb(16, 185, 129))
        _warnaBgIcon = If(_sedangAktif, Color.FromArgb(254, 226, 226), Color.FromArgb(209, 250, 229))

        lblJudulKonf99.Text = If(_sedangAktif,
            $"Nonaktifkan Akun {namaPelanggan}?",
            $"Aktifkan Akun {namaPelanggan}?")

        lblDeskripsiKonf99.Text = If(_sedangAktif,
            "Status pelanggan akan diubah menjadi Tidak aktif (is_active = 0). Seluruh riwayat transaksi sebelumnya tetap tersimpan.",
            "Status pelanggan akan diaktifkan kembali (is_active = 1) agar dapat dilayani kembali. Seluruh riwayat transaksi tetap tersimpan.")

        btnYaKonf99.Text = If(_sedangAktif, "Ya, Nonaktifkan", "Ya, Aktifkan")
        btnYaKonf99.BackColor = _warnaAksen
        UiHelper.TerapkanTombolBulat(btnYaKonf99, RADIUS_TOMBOL)

        TerapkanRoundedForm()
    End Sub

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

    Private Sub pnlIconKonf99_Paint(sender As Object, e As PaintEventArgs) Handles pnlIconKonf99.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Using brBg As New SolidBrush(_warnaBgIcon)
            g.FillEllipse(brBg, 0, 0, pnlIconKonf99.Width - 1, pnlIconKonf99.Height - 1)
        End Using

        Dim simbol As String = If(_sedangAktif, "⚠", "✓")
        TextRenderer.DrawText(
            g,
            simbol,
            New Font("Segoe UI", 12.5F, FontStyle.Bold),
            pnlIconKonf99.ClientRectangle,
            _warnaAksen,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rectBorder As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rectBorder, RADIUS_FORM),
              penBorder As New Pen(Color.FromArgb(222, 225, 234), 1.25F)
            e.Graphics.DrawPath(penBorder, path)
        End Using
    End Sub

End Class