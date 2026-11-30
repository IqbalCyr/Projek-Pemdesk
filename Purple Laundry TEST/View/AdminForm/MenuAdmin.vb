Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging

Public Class MenuAdmin

    Private _btnAktif As Button = Nothing
    Private _ikonAsli As New Dictionary(Of Button, Image)()
    Private ReadOnly _warnaToscaGelap As Color = Color.FromArgb(13, 115, 119)
    Private ReadOnly _warnaSubMenu As Color = Color.FromArgb(10, 92, 96)

    Private Sub MenuAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUserName99.Text = KasirAktif.Namalengkap & " "
        lblUserRole99.Text = KasirAktif.Role.ToUpper()
        lblCurrentDate99.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", New Globalization.CultureInfo("id-ID"))

        pnlSubPengaturan99.Visible = False

        InisialisasiGayaTombolSidebar()
        SetMenuAktif(btnNavDashboard99)
        TampilkanForm(DashboardAdmin)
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

    ' --- Kumpulkan Semua Tombol Navigasi (Main, Sub-menu, dan Keluar) ---
    Private Function AmbilSemuaTombolSidebar() As IEnumerable(Of Button)
        Dim daftar As New List(Of Button)()

        For Each ctrl As Control In pnlNavContainer99.Controls
            If TypeOf ctrl Is Button Then
                daftar.Add(DirectCast(ctrl, Button))
            End If
        Next

        For Each ctrl As Control In pnlSubPengaturan99.Controls
            If TypeOf ctrl Is Button Then
                daftar.Add(DirectCast(ctrl, Button))
            End If
        Next

        If btnNavKeluar99 IsNot Nothing Then
            daftar.Add(btnNavKeluar99)
        End If

        Return daftar
    End Function

    ' --- Pengaturan Gaya Kapsul Putih Bulat pada Tombol Aktif ---
    Private Sub InisialisasiGayaTombolSidebar()
        For Each btn As Button In AmbilSemuaTombolSidebar()
            If btn.Image IsNot Nothing AndAlso Not _ikonAsli.ContainsKey(btn) Then
                _ikonAsli(btn) = btn.Image
            End If

            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent

            RemoveHandler btn.Paint, AddressOf SidebarButton_Paint
            AddHandler btn.Paint, AddressOf SidebarButton_Paint
        Next
    End Sub

    Private Sub SetMenuAktif(btnTarget As Button)
        _btnAktif = btnTarget

        For Each btn As Button In AmbilSemuaTombolSidebar()
            Dim isSelected As Boolean = (btn Is _btnAktif)

            If isSelected Then
                btn.ForeColor = _warnaToscaGelap
            ElseIf btn.Parent Is pnlSubPengaturan99 Then
                btn.ForeColor = Color.FromArgb(235, 248, 248)
            Else
                btn.ForeColor = Color.White
            End If

            If _ikonAsli.ContainsKey(btn) Then
                btn.Image = If(isSelected, UbahWarnaIkon(_ikonAsli(btn), _warnaToscaGelap), _ikonAsli(btn))
            End If

            btn.Invalidate()
        Next
    End Sub

    Private Sub SidebarButton_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        ' Gunakan warna latar parent (pnlSubPengaturan99 atau pnlSidebar99/pnlNavContainer99)
        Dim bgColor As Color = If(btn.Parent Is pnlSubPengaturan99, _warnaSubMenu, _warnaToscaGelap)
        g.Clear(bgColor)

        If btn Is _btnAktif Then
            Dim marginX As Integer = 4
            Dim marginY As Integer = 4
            Dim rect As New Rectangle(marginX, marginY, btn.Width - (marginX * 2), btn.Height - (marginY * 2))
            Dim radius As Integer = 16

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

    Private Sub btnNavLayanan99_Click(sender As Object, e As EventArgs) Handles btnNavLayanan99.Click
        SetMenuAktif(btnNavLayanan99)
        TampilkanForm(LayananAdmin)
    End Sub

    Private Sub btnNavStok99_Click(sender As Object, e As EventArgs) Handles btnNavStok99.Click
        SetMenuAktif(btnNavStok99)
        TampilkanForm(StokAdmin)
    End Sub

    Private Sub btnNavPelanggan99_Click(sender As Object, e As EventArgs) Handles btnNavPelanggan99.Click
        SetMenuAktif(btnNavPelanggan99)
        TampilkanForm(PelangganAdmin)
    End Sub

    Private Sub btnNavPengeluaran99_Click(sender As Object, e As EventArgs) Handles btnNavPengeluaran99.Click
        SetMenuAktif(btnNavPengeluaran99)
        TampilkanForm(Pengeluaran)
    End Sub

    Private Sub btnNavLaporan99_Click(sender As Object, e As EventArgs) Handles btnNavLaporan99.Click
        SetMenuAktif(btnNavLaporan99)
        TampilkanForm(Laporan)
    End Sub

    Private Sub btnNavPengaturan99_Click(sender As Object, e As EventArgs) Handles btnNavPengaturan99.Click
        Dim willOpen As Boolean = Not pnlSubPengaturan99.Visible
        pnlSubPengaturan99.Visible = willOpen
        btnNavPengaturan99.Text = If(willOpen, "  Pengaturan  ▴", "  Pengaturan  ▾")
        btnNavPengaturan99.Invalidate()
    End Sub

    Private Sub btnSubKelolaUser99_Click(sender As Object, e As EventArgs) Handles btnSubKelolaUser99.Click
        SetMenuAktif(btnSubKelolaUser99)
        ' TampilkanForm(KelolaUser)
    End Sub

    Private Sub btnSubPengaturanToko99_Click(sender As Object, e As EventArgs) Handles btnSubPengaturanToko99.Click
        SetMenuAktif(btnSubPengaturanToko99)
        ' TampilkanForm(PengaturanToko)
    End Sub

    Private Sub btnSubLogAktivitas99_Click(sender As Object, e As EventArgs) Handles btnSubLogAktivitas99.Click
        SetMenuAktif(btnSubLogAktivitas99)
        ' TampilkanForm(LogAktivitas)
    End Sub

    Private Sub btnNavKeluar99_Click(sender As Object, e As EventArgs) Handles btnNavKeluar99.Click
        If MessageBox.Show("Yakin ingin keluar dari akun?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            formlogin.Show()
            Me.Close()
        End If
    End Sub

End Class