Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging

Public Class MenuAdmin

    Private _btnAktif As Button = Nothing
    Private _ikonAsli As New Dictionary(Of Button, Image)()

    Private Sub MenuAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ambil data user dari sesi KasirAktif
        lblUserName99.Text = KasirAktif.Namalengkap & " "
        lblUserRole99.Text = KasirAktif.Role.ToUpper()
        lblCurrentDate99.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", New Globalization.CultureInfo("id-ID"))

        InisialisasiGayaTombolSidebar()

        ' Buka Dashboard sebagai halaman awal
        SetMenuAktif(btnNavDashboard99)
        TampilkanForm(Dashboard)
    End Sub

    ' --- Helper Muat Form Anak ke Panel Utama ---
    Private Sub TampilkanForm(frm As Form)
        pnlMainContent99.Controls.Clear()
        With frm
            .TopLevel = False
            .FormBorderStyle = FormBorderStyle.None
            .Dock = DockStyle.Fill
            pnlMainContent99.Controls.Add(frm)
            .BringToFront()
            .Show()
        End With
    End Sub

    ' --- Pengaturan Gaya Kapsul Putih Bulat pada Tombol Aktif ---
    Private Sub InisialisasiGayaTombolSidebar()
        For Each ctrl As Control In pnlSidebar99.Controls
            If TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                If btn.Image IsNot Nothing Then
                    _ikonAsli(btn) = btn.Image
                End If

                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderSize = 0
                btn.FlatAppearance.MouseOverBackColor = Color.Transparent
                btn.FlatAppearance.MouseDownBackColor = Color.Transparent

                AddHandler btn.Paint, AddressOf SidebarButton_Paint
            End If
        Next
    End Sub

    Private Sub SetMenuAktif(btnTarget As Button)
        _btnAktif = btnTarget
        Dim warnaToscaGelap As Color = Color.FromArgb(13, 115, 119)

        For Each ctrl As Control In pnlSidebar99.Controls
            If TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                Dim isSelected As Boolean = (btn Is _btnAktif)

                btn.ForeColor = If(isSelected, warnaToscaGelap, Color.White)

                If _ikonAsli.ContainsKey(btn) Then
                    btn.Image = If(isSelected, UbahWarnaIkon(_ikonAsli(btn), warnaToscaGelap), _ikonAsli(btn))
                End If

                btn.Invalidate()
            End If
        Next
    End Sub

    Private Sub SidebarButton_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        g.Clear(pnlSidebar99.BackColor)

        If btn Is _btnAktif Then
            Dim marginX As Integer = 4
            Dim marginY As Integer = 6
            Dim rect As New Rectangle(marginX, marginY, btn.Width - (marginX * 2), btn.Height - (marginY * 2))
            Dim radius As Integer = 18

            Using path As GraphicsPath = BuatRoundedRect(rect, radius)
                Using brushPutih As New SolidBrush(Color.White)
                    g.FillPath(brushPutih, path)
                End Using
            End Using
        End If

        Dim posX As Integer = btn.Padding.Left
        If btn.Image IsNot Nothing Then
            Dim imgY As Integer = (btn.Height - btn.Image.Height) \ 2
            g.DrawImage(btn.Image, posX, imgY, btn.Image.Width, btn.Image.Height)
            posX += btn.Image.Width + 6
        End If

        Dim textRect As New Rectangle(posX, 0, btn.Width - posX, btn.Height)
        TextRenderer.DrawText(g, btn.Text.Trim(), btn.Font, textRect, btn.ForeColor,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.Left)
    End Sub

    Private Function BuatRoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
        Dim diameter As Integer = radius * 2
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90)
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90)
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Private Function UbahWarnaIkon(imgAsli As Image, warnaBaru As Color) As Bitmap
        Dim bmp As New Bitmap(imgAsli.Width, imgAsli.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            Dim r As Single = warnaBaru.R / 255.0F
            Dim gr As Single = warnaBaru.G / 255.0F
            Dim b As Single = warnaBaru.B / 255.0F

            Dim matrix As New ColorMatrix(New Single()() {
                New Single() {0, 0, 0, 0, 0},
                New Single() {0, 0, 0, 0, 0},
                New Single() {0, 0, 0, 0, 0},
                New Single() {0, 0, 0, 1, 0},
                New Single() {r, gr, b, 0, 1}
            })

            Using attr As New ImageAttributes()
                attr.SetColorMatrix(matrix)
                g.DrawImage(imgAsli, New Rectangle(0, 0, bmp.Width, bmp.Height),
                            0, 0, imgAsli.Width, imgAsli.Height, GraphicsUnit.Pixel, attr)
            End Using
        End Using
        Return bmp
    End Function

    ' --- Event Navigasi Menu Admin ---
    Private Sub btnNavDashboard99_Click(sender As Object, e As EventArgs) Handles btnNavDashboard99.Click
        SetMenuAktif(btnNavDashboard99)
        TampilkanForm(DashboardAdmin)
    End Sub

    Private Sub btnNavPelanggan99_Click(sender As Object, e As EventArgs) Handles btnNavPelanggan99.Click
        SetMenuAktif(btnNavPelanggan99)
        TampilkanForm(PelangganAdmin)
    End Sub

    Private Sub btnNavTransaksi99_Click(sender As Object, e As EventArgs) Handles btnNavTransaksi99.Click
        SetMenuAktif(btnNavTransaksi99)
        TampilkanForm(Transaksi)
    End Sub

    Private Sub btnNavLaporan99_Click(sender As Object, e As EventArgs) Handles btnNavLaporan99.Click
        SetMenuAktif(btnNavLaporan99)
        TampilkanForm(Laporan)
    End Sub

    Private Sub btnNavPengeluaran99_Click(sender As Object, e As EventArgs) Handles btnNavPengeluaran99.Click
        SetMenuAktif(btnNavPengeluaran99)
        TampilkanForm(Pengeluaran)
    End Sub

    Private Sub btnNavStok99_Click(sender As Object, e As EventArgs) Handles btnNavStok99.Click
        SetMenuAktif(btnNavStok99)
        TampilkanForm(Stok)
    End Sub

    Private Sub btnNavLayanan99_Click(sender As Object, e As EventArgs) Handles btnNavLayanan99.Click
        SetMenuAktif(btnNavLayanan99)
        ' TampilkanForm(Layanan) ' Aktifkan setelah Form Layanan dibuat
    End Sub

    Private Sub btnNavKelolaUser99_Click(sender As Object, e As EventArgs) Handles btnNavKelolaUser99.Click
        SetMenuAktif(btnNavKelolaUser99)
        ' TampilkanForm(KelolaUser) ' Aktifkan setelah Form KelolaUser dibuat
    End Sub

    Private Sub btnNavKeluar99_Click(sender As Object, e As EventArgs) Handles btnNavKeluar99.Click
        If MessageBox.Show("Yakin ingin keluar dari akun?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            formlogin.Show()
            Me.Close()
        End If
    End Sub

End Class