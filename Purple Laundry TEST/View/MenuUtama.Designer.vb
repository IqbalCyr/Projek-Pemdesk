<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MenuUtama
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlSidebar99 = New Panel()
        pnlNavContainer99 = New FlowLayoutPanel()
        btnNavDashboard99 = New Button()
        lblCatMaster99 = New Label()
        btnNavTransaksi = New Button()
        btnNavStok99 = New Button()
        btnNavPelanggan99 = New Button()
        lblCatKeuangan99 = New Label()
        btnNavLaporan99 = New Button()
        btnNavKeluar99 = New Button()
        pnlBrand99 = New Panel()
        lblUserRole99 = New Label()
        lblAppTitle99 = New Label()
        picAppLogo99 = New PictureBox()
        btnSubPengaturanToko99 = New Button()
        btnSubLogAktivitas99 = New Button()
        pnlTopBar99 = New Panel()
        lblCurrentDate99 = New Label()
        lblUserName99 = New Label()
        picUserProfile99 = New PictureBox()
        pnlMainContent99 = New Panel()
        pnlSidebar99.SuspendLayout()
        pnlNavContainer99.SuspendLayout()
        pnlBrand99.SuspendLayout()
        CType(picAppLogo99, ComponentModel.ISupportInitialize).BeginInit()
        pnlTopBar99.SuspendLayout()
        CType(picUserProfile99, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlSidebar99
        ' 
        pnlSidebar99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        pnlSidebar99.Controls.Add(pnlNavContainer99)
        pnlSidebar99.Controls.Add(btnNavKeluar99)
        pnlSidebar99.Controls.Add(pnlBrand99)
        pnlSidebar99.Dock = DockStyle.Left
        pnlSidebar99.Location = New Point(0, 0)
        pnlSidebar99.Name = "pnlSidebar99"
        pnlSidebar99.Padding = New Padding(11, 0, 11, 12)
        pnlSidebar99.Size = New Size(274, 881)
        pnlSidebar99.TabIndex = 0
        ' 
        ' pnlNavContainer99
        ' 
        pnlNavContainer99.AutoScroll = True
        pnlNavContainer99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        pnlNavContainer99.Controls.Add(btnNavDashboard99)
        pnlNavContainer99.Controls.Add(lblCatMaster99)
        pnlNavContainer99.Controls.Add(btnNavTransaksi)
        pnlNavContainer99.Controls.Add(btnNavStok99)
        pnlNavContainer99.Controls.Add(btnNavPelanggan99)
        pnlNavContainer99.Controls.Add(lblCatKeuangan99)
        pnlNavContainer99.Controls.Add(btnNavLaporan99)
        pnlNavContainer99.Dock = DockStyle.Fill
        pnlNavContainer99.FlowDirection = FlowDirection.TopDown
        pnlNavContainer99.Location = New Point(11, 181)
        pnlNavContainer99.Name = "pnlNavContainer99"
        pnlNavContainer99.Size = New Size(252, 616)
        pnlNavContainer99.TabIndex = 2
        pnlNavContainer99.WrapContents = False
        ' 
        ' btnNavDashboard99
        ' 
        btnNavDashboard99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        btnNavDashboard99.FlatAppearance.BorderSize = 0
        btnNavDashboard99.FlatStyle = FlatStyle.Flat
        btnNavDashboard99.Font = New Font("Calibri", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNavDashboard99.ForeColor = Color.White
        btnNavDashboard99.Location = New Point(0, 3)
        btnNavDashboard99.Margin = New Padding(0, 3, 0, 3)
        btnNavDashboard99.Name = "btnNavDashboard99"
        btnNavDashboard99.Padding = New Padding(14, 0, 8, 0)
        btnNavDashboard99.Size = New Size(226, 48)
        btnNavDashboard99.TabIndex = 1
        btnNavDashboard99.Text = "  Dashboard"
        btnNavDashboard99.TextAlign = ContentAlignment.MiddleLeft
        btnNavDashboard99.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNavDashboard99.UseVisualStyleBackColor = False
        ' 
        ' lblCatMaster99
        ' 
        lblCatMaster99.Font = New Font("Calibri", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCatMaster99.ForeColor = Color.FromArgb(CByte(175), CByte(225), CByte(227))
        lblCatMaster99.Location = New Point(14, 67)
        lblCatMaster99.Margin = New Padding(14, 13, 0, 4)
        lblCatMaster99.Name = "lblCatMaster99"
        lblCatMaster99.Size = New Size(213, 19)
        lblCatMaster99.TabIndex = 101
        lblCatMaster99.Text = "OPERASIONAL"
        lblCatMaster99.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnNavTransaksi
        ' 
        btnNavTransaksi.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        btnNavTransaksi.FlatAppearance.BorderSize = 0
        btnNavTransaksi.FlatStyle = FlatStyle.Flat
        btnNavTransaksi.Font = New Font("Calibri", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNavTransaksi.ForeColor = Color.White
        btnNavTransaksi.ImageAlign = ContentAlignment.MiddleLeft
        btnNavTransaksi.Location = New Point(0, 93)
        btnNavTransaksi.Margin = New Padding(0, 3, 0, 3)
        btnNavTransaksi.Name = "btnNavTransaksi"
        btnNavTransaksi.Padding = New Padding(14, 0, 8, 0)
        btnNavTransaksi.Size = New Size(226, 45)
        btnNavTransaksi.TabIndex = 2
        btnNavTransaksi.Text = "Transaksi"
        btnNavTransaksi.TextAlign = ContentAlignment.MiddleLeft
        btnNavTransaksi.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNavTransaksi.UseVisualStyleBackColor = False
        ' 
        ' btnNavStok99
        ' 
        btnNavStok99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        btnNavStok99.FlatAppearance.BorderSize = 0
        btnNavStok99.FlatStyle = FlatStyle.Flat
        btnNavStok99.Font = New Font("Calibri", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNavStok99.ForeColor = Color.White
        btnNavStok99.Location = New Point(0, 144)
        btnNavStok99.Margin = New Padding(0, 3, 0, 3)
        btnNavStok99.Name = "btnNavStok99"
        btnNavStok99.Padding = New Padding(14, 0, 8, 0)
        btnNavStok99.Size = New Size(226, 45)
        btnNavStok99.TabIndex = 3
        btnNavStok99.Text = "  Stok  Bahan"
        btnNavStok99.TextAlign = ContentAlignment.MiddleLeft
        btnNavStok99.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNavStok99.UseVisualStyleBackColor = False
        ' 
        ' btnNavPelanggan99
        ' 
        btnNavPelanggan99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        btnNavPelanggan99.FlatAppearance.BorderSize = 0
        btnNavPelanggan99.FlatStyle = FlatStyle.Flat
        btnNavPelanggan99.Font = New Font("Calibri", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNavPelanggan99.ForeColor = Color.White
        btnNavPelanggan99.Location = New Point(0, 195)
        btnNavPelanggan99.Margin = New Padding(0, 3, 0, 3)
        btnNavPelanggan99.Name = "btnNavPelanggan99"
        btnNavPelanggan99.Padding = New Padding(14, 0, 8, 0)
        btnNavPelanggan99.Size = New Size(226, 45)
        btnNavPelanggan99.TabIndex = 4
        btnNavPelanggan99.Text = "  Pelanggan"
        btnNavPelanggan99.TextAlign = ContentAlignment.MiddleLeft
        btnNavPelanggan99.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNavPelanggan99.UseVisualStyleBackColor = False
        ' 
        ' lblCatKeuangan99
        ' 
        lblCatKeuangan99.Font = New Font("Calibri", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCatKeuangan99.ForeColor = Color.FromArgb(CByte(175), CByte(225), CByte(227))
        lblCatKeuangan99.Location = New Point(14, 256)
        lblCatKeuangan99.Margin = New Padding(14, 13, 0, 4)
        lblCatKeuangan99.Name = "lblCatKeuangan99"
        lblCatKeuangan99.Size = New Size(213, 19)
        lblCatKeuangan99.TabIndex = 102
        lblCatKeuangan99.Text = "REKAP"
        lblCatKeuangan99.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnNavLaporan99
        ' 
        btnNavLaporan99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        btnNavLaporan99.FlatAppearance.BorderSize = 0
        btnNavLaporan99.FlatStyle = FlatStyle.Flat
        btnNavLaporan99.Font = New Font("Calibri", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNavLaporan99.ForeColor = Color.White
        btnNavLaporan99.Location = New Point(0, 282)
        btnNavLaporan99.Margin = New Padding(0, 3, 0, 3)
        btnNavLaporan99.Name = "btnNavLaporan99"
        btnNavLaporan99.Padding = New Padding(14, 0, 8, 0)
        btnNavLaporan99.Size = New Size(226, 45)
        btnNavLaporan99.TabIndex = 6
        btnNavLaporan99.Text = "  Laporan"
        btnNavLaporan99.TextAlign = ContentAlignment.MiddleLeft
        btnNavLaporan99.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNavLaporan99.UseVisualStyleBackColor = False
        ' 
        ' btnNavKeluar99
        ' 
        btnNavKeluar99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        btnNavKeluar99.Dock = DockStyle.Bottom
        btnNavKeluar99.FlatAppearance.BorderSize = 0
        btnNavKeluar99.FlatStyle = FlatStyle.Flat
        btnNavKeluar99.Font = New Font("Calibri", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNavKeluar99.ForeColor = Color.White
        btnNavKeluar99.Location = New Point(11, 797)
        btnNavKeluar99.Name = "btnNavKeluar99"
        btnNavKeluar99.Padding = New Padding(14, 0, 0, 0)
        btnNavKeluar99.Size = New Size(252, 72)
        btnNavKeluar99.TabIndex = 9
        btnNavKeluar99.Text = "  Keluar"
        btnNavKeluar99.TextAlign = ContentAlignment.MiddleLeft
        btnNavKeluar99.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNavKeluar99.UseVisualStyleBackColor = False
        ' 
        ' pnlBrand99
        ' 
        pnlBrand99.Controls.Add(lblUserRole99)
        pnlBrand99.Controls.Add(lblAppTitle99)
        pnlBrand99.Controls.Add(picAppLogo99)
        pnlBrand99.Dock = DockStyle.Top
        pnlBrand99.Location = New Point(11, 0)
        pnlBrand99.Name = "pnlBrand99"
        pnlBrand99.Size = New Size(252, 181)
        pnlBrand99.TabIndex = 1
        ' 
        ' lblUserRole99
        ' 
        lblUserRole99.AutoSize = True
        lblUserRole99.Font = New Font("Georgia", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUserRole99.ForeColor = Color.FromArgb(CByte(175), CByte(225), CByte(227))
        lblUserRole99.Location = New Point(94, 85)
        lblUserRole99.Name = "lblUserRole99"
        lblUserRole99.Size = New Size(50, 18)
        lblUserRole99.TabIndex = 2
        lblUserRole99.Text = "ROLE"
        ' 
        ' lblAppTitle99
        ' 
        lblAppTitle99.AutoSize = True
        lblAppTitle99.Font = New Font("Georgia", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAppTitle99.ForeColor = Color.White
        lblAppTitle99.Location = New Point(89, 55)
        lblAppTitle99.Name = "lblAppTitle99"
        lblAppTitle99.Size = New Size(166, 18)
        lblAppTitle99.TabIndex = 1
        lblAppTitle99.Text = "PURPLE LAUNDRY"
        ' 
        ' picAppLogo99
        ' 
        picAppLogo99.Location = New Point(8, 43)
        picAppLogo99.Name = "picAppLogo99"
        picAppLogo99.Size = New Size(78, 76)
        picAppLogo99.SizeMode = PictureBoxSizeMode.StretchImage
        picAppLogo99.TabIndex = 1
        picAppLogo99.TabStop = False
        ' 
        ' btnSubPengaturanToko99
        ' 
        btnSubPengaturanToko99.BackColor = Color.FromArgb(CByte(10), CByte(92), CByte(96))
        btnSubPengaturanToko99.FlatAppearance.BorderSize = 0
        btnSubPengaturanToko99.FlatStyle = FlatStyle.Flat
        btnSubPengaturanToko99.Font = New Font("Calibri", 10.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSubPengaturanToko99.ForeColor = Color.FromArgb(CByte(235), CByte(248), CByte(248))
        btnSubPengaturanToko99.Location = New Point(0, 27)
        btnSubPengaturanToko99.Margin = New Padding(3, 2, 3, 2)
        btnSubPengaturanToko99.Name = "btnSubPengaturanToko99"
        btnSubPengaturanToko99.Padding = New Padding(28, 0, 7, 0)
        btnSubPengaturanToko99.Size = New Size(198, 27)
        btnSubPengaturanToko99.TabIndex = 1
        btnSubPengaturanToko99.Text = "•  Pengaturan Toko"
        btnSubPengaturanToko99.TextAlign = ContentAlignment.MiddleLeft
        btnSubPengaturanToko99.UseVisualStyleBackColor = False
        ' 
        ' btnSubLogAktivitas99
        ' 
        btnSubLogAktivitas99.BackColor = Color.FromArgb(CByte(10), CByte(92), CByte(96))
        btnSubLogAktivitas99.FlatAppearance.BorderSize = 0
        btnSubLogAktivitas99.FlatStyle = FlatStyle.Flat
        btnSubLogAktivitas99.Font = New Font("Calibri", 10.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSubLogAktivitas99.ForeColor = Color.FromArgb(CByte(235), CByte(248), CByte(248))
        btnSubLogAktivitas99.Location = New Point(0, 54)
        btnSubLogAktivitas99.Margin = New Padding(3, 2, 3, 2)
        btnSubLogAktivitas99.Name = "btnSubLogAktivitas99"
        btnSubLogAktivitas99.Padding = New Padding(28, 0, 7, 0)
        btnSubLogAktivitas99.Size = New Size(198, 27)
        btnSubLogAktivitas99.TabIndex = 2
        btnSubLogAktivitas99.Text = "•  Log Aktivitas"
        btnSubLogAktivitas99.TextAlign = ContentAlignment.MiddleLeft
        btnSubLogAktivitas99.UseVisualStyleBackColor = False
        ' 
        ' pnlTopBar99
        ' 
        pnlTopBar99.BackColor = Color.FromArgb(CByte(13), CByte(115), CByte(119))
        pnlTopBar99.Controls.Add(lblCurrentDate99)
        pnlTopBar99.Controls.Add(lblUserName99)
        pnlTopBar99.Controls.Add(picUserProfile99)
        pnlTopBar99.Dock = DockStyle.Top
        pnlTopBar99.Location = New Point(274, 0)
        pnlTopBar99.Name = "pnlTopBar99"
        pnlTopBar99.Padding = New Padding(0, 0, 14, 0)
        pnlTopBar99.Size = New Size(1331, 56)
        pnlTopBar99.TabIndex = 2
        ' 
        ' lblCurrentDate99
        ' 
        lblCurrentDate99.AutoSize = True
        lblCurrentDate99.Dock = DockStyle.Bottom
        lblCurrentDate99.Font = New Font("Calibri", 15.0F)
        lblCurrentDate99.ForeColor = Color.White
        lblCurrentDate99.Location = New Point(0, 18)
        lblCurrentDate99.Name = "lblCurrentDate99"
        lblCurrentDate99.Padding = New Padding(11, 0, 0, 7)
        lblCurrentDate99.Size = New Size(165, 38)
        lblCurrentDate99.TabIndex = 4
        lblCurrentDate99.Text = "DD/MM/YYYY"
        ' 
        ' lblUserName99
        ' 
        lblUserName99.AutoSize = True
        lblUserName99.Dock = DockStyle.Right
        lblUserName99.Font = New Font("Calibri", 20.0F, FontStyle.Bold)
        lblUserName99.ForeColor = Color.White
        lblUserName99.Location = New Point(1175, 0)
        lblUserName99.Name = "lblUserName99"
        lblUserName99.Padding = New Padding(0, 3, 0, 0)
        lblUserName99.Size = New Size(110, 44)
        lblUserName99.TabIndex = 0
        lblUserName99.Text = "AKUN "
        lblUserName99.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' picUserProfile99
        ' 
        picUserProfile99.Dock = DockStyle.Right
        picUserProfile99.Location = New Point(1285, 0)
        picUserProfile99.Name = "picUserProfile99"
        picUserProfile99.Padding = New Padding(0, 3, 0, 0)
        picUserProfile99.Size = New Size(32, 56)
        picUserProfile99.SizeMode = PictureBoxSizeMode.AutoSize
        picUserProfile99.TabIndex = 3
        picUserProfile99.TabStop = False
        ' 
        ' pnlMainContent99
        ' 
        pnlMainContent99.AutoScroll = True
        pnlMainContent99.Dock = DockStyle.Fill
        pnlMainContent99.Location = New Point(274, 56)
        pnlMainContent99.Name = "pnlMainContent99"
        pnlMainContent99.Size = New Size(1331, 825)
        pnlMainContent99.TabIndex = 3
        ' 
        ' MenuUtama
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1605, 881)
        Controls.Add(pnlMainContent99)
        Controls.Add(pnlTopBar99)
        Controls.Add(pnlSidebar99)
        Name = "MenuUtama"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Menu Admin - Purple Laundry"
        WindowState = FormWindowState.Maximized
        pnlSidebar99.ResumeLayout(False)
        pnlNavContainer99.ResumeLayout(False)
        pnlBrand99.ResumeLayout(False)
        pnlBrand99.PerformLayout()
        CType(picAppLogo99, ComponentModel.ISupportInitialize).EndInit()
        pnlTopBar99.ResumeLayout(False)
        pnlTopBar99.PerformLayout()
        CType(picUserProfile99, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar99 As Panel
    Friend WithEvents pnlNavContainer99 As FlowLayoutPanel
    Friend WithEvents picAppLogo99 As PictureBox
    Friend WithEvents lblAppTitle99 As Label
    Friend WithEvents lblUserRole99 As Label
    Friend WithEvents pnlBrand99 As Panel
    Friend WithEvents btnNavDashboard99 As Button
    Friend WithEvents btnNavStok99 As Button
    Friend WithEvents btnNavPelanggan99 As Button
    Friend WithEvents lblCatKeuangan99 As Label
    Friend WithEvents btnNavLaporan99 As Button
    Friend WithEvents btnSubPengaturanToko99 As Button
    Friend WithEvents btnSubLogAktivitas99 As Button
    Friend WithEvents btnNavKeluar99 As Button
    Friend WithEvents pnlTopBar99 As Panel
    Friend WithEvents lblUserName99 As Label
    Friend WithEvents picUserProfile99 As PictureBox
    Friend WithEvents lblCurrentDate99 As Label
    Friend WithEvents pnlMainContent99 As Panel
    Friend WithEvents lblCatMaster99 As Label
    Friend WithEvents btnNavTransaksi As Button
End Class