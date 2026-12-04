<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PelangganDetailForm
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
        tlpRootDet99 = New TableLayoutPanel()
        pnlTopBarDet99 = New Panel()
        lblBreadcrumbDet99 = New Label()
        btnKembaliDet99 = New Button()
        pnlProfilCardDet99 = New Panel()
        btnWaDet99 = New Button()
        btnEditDet99 = New Button()
        btnToggleAktifDet99 = New Button()
        lblMetaDet99 = New Label()
        lblKontakDet99 = New Label()
        lblBadgeStatusDet99 = New Label()
        lblNamaDet99 = New Label()
        picAvatarDet99 = New PictureBox()
        tlpKpiDet99 = New TableLayoutPanel()
        pnlKpiTrxDet99 = New Panel()
        lblKetTrxDet99 = New Label()
        lblValTrxDet99 = New Label()
        lblTitTrxDet99 = New Label()
        pnlKpiBelanjaDet99 = New Panel()
        lblKetBelanjaDet99 = New Label()
        lblValBelanjaDet99 = New Label()
        lblTitBelanjaDet99 = New Label()
        pnlKpiTagihanDet99 = New Panel()
        lblKetTagihanDet99 = New Label()
        lblValTagihanDet99 = New Label()
        lblTitTagihanDet99 = New Label()
        pnlRiwayatCardDet99 = New Panel()
        pnlEmptyRiwayatDet99 = New Panel()
        picEmptyIconDet99 = New PictureBox()
        lblEmptyJudulDet99 = New Label()
        lblEmptySubDet99 = New Label()
        dgvRiwayatDet99 = New DataGridView()
        colTrxIdDet99 = New DataGridViewTextBoxColumn()
        colTrxTglDet99 = New DataGridViewTextBoxColumn()
        colTrxLayananDet99 = New DataGridViewTextBoxColumn()
        colTrxJumlahDet99 = New DataGridViewTextBoxColumn()
        colTrxTotalDet99 = New DataGridViewTextBoxColumn()
        colTrxBayarDet99 = New DataGridViewTextBoxColumn()
        colTrxStatusDet99 = New DataGridViewTextBoxColumn()
        flpFilterRiwayatDet99 = New FlowLayoutPanel()
        lblSubRiwayatDet99 = New Label()
        lblTitRiwayatDet99 = New Label()
        tlpRootDet99.SuspendLayout()
        pnlTopBarDet99.SuspendLayout()
        pnlProfilCardDet99.SuspendLayout()
        CType(picAvatarDet99, ComponentModel.ISupportInitialize).BeginInit()
        tlpKpiDet99.SuspendLayout()
        pnlKpiTrxDet99.SuspendLayout()
        pnlKpiBelanjaDet99.SuspendLayout()
        pnlKpiTagihanDet99.SuspendLayout()
        pnlRiwayatCardDet99.SuspendLayout()
        pnlEmptyRiwayatDet99.SuspendLayout()
        CType(picEmptyIconDet99, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvRiwayatDet99, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tlpRootDet99
        ' 
        tlpRootDet99.BackColor = Color.FromArgb(CByte(244), CByte(245), CByte(248))
        tlpRootDet99.ColumnCount = 1
        tlpRootDet99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRootDet99.Controls.Add(pnlTopBarDet99, 0, 0)
        tlpRootDet99.Controls.Add(pnlProfilCardDet99, 0, 1)
        tlpRootDet99.Controls.Add(tlpKpiDet99, 0, 2)
        tlpRootDet99.Controls.Add(pnlRiwayatCardDet99, 0, 3)
        tlpRootDet99.Dock = DockStyle.Fill
        tlpRootDet99.Location = New Point(0, 0)
        tlpRootDet99.Name = "tlpRootDet99"
        tlpRootDet99.Padding = New Padding(24, 18, 24, 24)
        tlpRootDet99.RowCount = 4
        tlpRootDet99.RowStyles.Add(New RowStyle(SizeType.Absolute, 52F))
        tlpRootDet99.RowStyles.Add(New RowStyle(SizeType.Absolute, 118F))
        tlpRootDet99.RowStyles.Add(New RowStyle(SizeType.Absolute, 134F))
        tlpRootDet99.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRootDet99.Size = New Size(1280, 760)
        tlpRootDet99.TabIndex = 0
        ' 
        ' pnlTopBarDet99
        ' 
        pnlTopBarDet99.Controls.Add(lblBreadcrumbDet99)
        pnlTopBarDet99.Controls.Add(btnKembaliDet99)
        pnlTopBarDet99.Dock = DockStyle.Fill
        pnlTopBarDet99.Location = New Point(24, 18)
        pnlTopBarDet99.Margin = New Padding(0, 0, 0, 12)
        pnlTopBarDet99.Name = "pnlTopBarDet99"
        pnlTopBarDet99.Size = New Size(1232, 40)
        pnlTopBarDet99.TabIndex = 0
        ' 
        ' lblBreadcrumbDet99
        ' 
        lblBreadcrumbDet99.AutoSize = True
        lblBreadcrumbDet99.Font = New Font("Segoe UI", 8.75F)
        lblBreadcrumbDet99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblBreadcrumbDet99.Location = New Point(202, 11)
        lblBreadcrumbDet99.Name = "lblBreadcrumbDet99"
        lblBreadcrumbDet99.Size = New Size(263, 20)
        lblBreadcrumbDet99.TabIndex = 1
        lblBreadcrumbDet99.Text = "Pelanggan  /  Detail & Riwayat Transaksi"
        ' 
        ' btnKembaliDet99
        ' 
        btnKembaliDet99.BackColor = Color.White
        btnKembaliDet99.Cursor = Cursors.Hand
        btnKembaliDet99.FlatAppearance.BorderColor = Color.FromArgb(CByte(222), CByte(225), CByte(234))
        btnKembaliDet99.FlatStyle = FlatStyle.Flat
        btnKembaliDet99.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnKembaliDet99.ForeColor = Color.FromArgb(CByte(45), CByte(50), CByte(65))
        btnKembaliDet99.Location = New Point(0, 2)
        btnKembaliDet99.Name = "btnKembaliDet99"
        btnKembaliDet99.Size = New Size(188, 36)
        btnKembaliDet99.TabIndex = 0
        btnKembaliDet99.Text = "←  Kembali ke Daftar Pelanggan"
        btnKembaliDet99.UseVisualStyleBackColor = False
        ' 
        ' pnlProfilCardDet99
        ' 
        pnlProfilCardDet99.BackColor = Color.Transparent
        pnlProfilCardDet99.Controls.Add(btnWaDet99)
        pnlProfilCardDet99.Controls.Add(btnEditDet99)
        pnlProfilCardDet99.Controls.Add(btnToggleAktifDet99)
        pnlProfilCardDet99.Controls.Add(lblMetaDet99)
        pnlProfilCardDet99.Controls.Add(lblKontakDet99)
        pnlProfilCardDet99.Controls.Add(lblBadgeStatusDet99)
        pnlProfilCardDet99.Controls.Add(lblNamaDet99)
        pnlProfilCardDet99.Controls.Add(picAvatarDet99)
        pnlProfilCardDet99.Dock = DockStyle.Fill
        pnlProfilCardDet99.Location = New Point(24, 70)
        pnlProfilCardDet99.Margin = New Padding(0, 0, 0, 14)
        pnlProfilCardDet99.Name = "pnlProfilCardDet99"
        pnlProfilCardDet99.Padding = New Padding(20, 16, 20, 16)
        pnlProfilCardDet99.Size = New Size(1232, 104)
        pnlProfilCardDet99.TabIndex = 1
        ' 
        ' btnWaDet99
        ' 
        btnWaDet99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnWaDet99.BackColor = Color.FromArgb(CByte(34), CByte(197), CByte(94))
        btnWaDet99.Cursor = Cursors.Hand
        btnWaDet99.FlatAppearance.BorderSize = 0
        btnWaDet99.FlatStyle = FlatStyle.Flat
        btnWaDet99.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnWaDet99.ForeColor = Color.White
        btnWaDet99.Location = New Point(1088, 32)
        btnWaDet99.Name = "btnWaDet99"
        btnWaDet99.Size = New Size(124, 38)
        btnWaDet99.TabIndex = 7
        btnWaDet99.Text = "Chat WhatsApp"
        btnWaDet99.UseVisualStyleBackColor = False
        ' 
        ' btnEditDet99
        ' 
        btnEditDet99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEditDet99.BackColor = Color.FromArgb(CByte(245), CByte(243), CByte(255))
        btnEditDet99.Cursor = Cursors.Hand
        btnEditDet99.FlatAppearance.BorderColor = Color.FromArgb(CByte(221), CByte(214), CByte(254))
        btnEditDet99.FlatStyle = FlatStyle.Flat
        btnEditDet99.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnEditDet99.ForeColor = Color.FromArgb(CByte(108), CByte(60), CByte(233))
        btnEditDet99.Location = New Point(956, 32)
        btnEditDet99.Name = "btnEditDet99"
        btnEditDet99.Size = New Size(124, 38)
        btnEditDet99.TabIndex = 6
        btnEditDet99.Text = "Edit Pelanggan"
        btnEditDet99.UseVisualStyleBackColor = False
        ' 
        ' btnToggleAktifDet99
        ' 
        btnToggleAktifDet99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnToggleAktifDet99.BackColor = Color.White
        btnToggleAktifDet99.Cursor = Cursors.Hand
        btnToggleAktifDet99.FlatAppearance.BorderColor = Color.FromArgb(CByte(254), CByte(202), CByte(202))
        btnToggleAktifDet99.FlatStyle = FlatStyle.Flat
        btnToggleAktifDet99.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnToggleAktifDet99.ForeColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        btnToggleAktifDet99.Location = New Point(792, 32)
        btnToggleAktifDet99.Name = "btnToggleAktifDet99"
        btnToggleAktifDet99.Size = New Size(156, 38)
        btnToggleAktifDet99.TabIndex = 5
        btnToggleAktifDet99.Text = "Nonaktifkan Akun"
        btnToggleAktifDet99.UseVisualStyleBackColor = False
        ' 
        ' lblMetaDet99
        ' 
        lblMetaDet99.AutoSize = True
        lblMetaDet99.BackColor = Color.White
        lblMetaDet99.Font = New Font("Segoe UI", 8F)
        lblMetaDet99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblMetaDet99.Location = New Point(82, 74)
        lblMetaDet99.Name = "lblMetaDet99"
        lblMetaDet99.Size = New Size(349, 19)
        lblMetaDet99.TabIndex = 4
        lblMetaDet99.Text = "Kode Pelanggan: #CUST-008  •  Terdaftar: 26 Nov 2026"
        ' 
        ' lblKontakDet99
        ' 
        lblKontakDet99.AutoSize = True
        lblKontakDet99.BackColor = Color.White
        lblKontakDet99.Font = New Font("Segoe UI", 8.75F)
        lblKontakDet99.ForeColor = Color.FromArgb(CByte(70), CByte(75), CByte(90))
        lblKontakDet99.Location = New Point(82, 52)
        lblKontakDet99.Name = "lblKontakDet99"
        lblKontakDet99.Size = New Size(433, 20)
        lblKontakDet99.TabIndex = 3
        lblKontakDet99.Text = "Telepon: 086465123750  •  Alamat: Rungkut Asri Timur 14, No.83"
        ' 
        ' lblBadgeStatusDet99
        ' 
        lblBadgeStatusDet99.BackColor = Color.FromArgb(CByte(237), CByte(233), CByte(254))
        lblBadgeStatusDet99.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold)
        lblBadgeStatusDet99.ForeColor = Color.FromArgb(CByte(108), CByte(60), CByte(233))
        lblBadgeStatusDet99.Location = New Point(224, 23)
        lblBadgeStatusDet99.Name = "lblBadgeStatusDet99"
        lblBadgeStatusDet99.Size = New Size(46, 22)
        lblBadgeStatusDet99.TabIndex = 2
        lblBadgeStatusDet99.Text = "Baru"
        lblBadgeStatusDet99.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblNamaDet99
        ' 
        lblNamaDet99.AutoSize = True
        lblNamaDet99.BackColor = Color.White
        lblNamaDet99.Font = New Font("Segoe UI", 13.5F, FontStyle.Bold)
        lblNamaDet99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblNamaDet99.Location = New Point(82, 18)
        lblNamaDet99.Name = "lblNamaDet99"
        lblNamaDet99.Size = New Size(163, 31)
        lblNamaDet99.TabIndex = 1
        lblNamaDet99.Text = "Rido Maulana"
        ' 
        ' picAvatarDet99
        ' 
        picAvatarDet99.BackColor = Color.White
        picAvatarDet99.Location = New Point(20, 26)
        picAvatarDet99.Name = "picAvatarDet99"
        picAvatarDet99.Size = New Size(48, 48)
        picAvatarDet99.TabIndex = 0
        picAvatarDet99.TabStop = False
        ' 
        ' tlpKpiDet99
        ' 
        tlpKpiDet99.ColumnCount = 3
        tlpKpiDet99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpKpiDet99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpKpiDet99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        tlpKpiDet99.Controls.Add(pnlKpiTrxDet99, 0, 0)
        tlpKpiDet99.Controls.Add(pnlKpiBelanjaDet99, 1, 0)
        tlpKpiDet99.Controls.Add(pnlKpiTagihanDet99, 2, 0)
        tlpKpiDet99.Dock = DockStyle.Fill
        tlpKpiDet99.Location = New Point(24, 188)
        tlpKpiDet99.Margin = New Padding(0, 0, 0, 14)
        tlpKpiDet99.Name = "tlpKpiDet99"
        tlpKpiDet99.RowCount = 1
        tlpKpiDet99.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKpiDet99.Size = New Size(1232, 120)
        tlpKpiDet99.TabIndex = 2
        ' 
        ' pnlKpiTrxDet99
        ' 
        pnlKpiTrxDet99.BackColor = Color.Transparent
        pnlKpiTrxDet99.Controls.Add(lblKetTrxDet99)
        pnlKpiTrxDet99.Controls.Add(lblValTrxDet99)
        pnlKpiTrxDet99.Controls.Add(lblTitTrxDet99)
        pnlKpiTrxDet99.Dock = DockStyle.Fill
        pnlKpiTrxDet99.Location = New Point(0, 0)
        pnlKpiTrxDet99.Margin = New Padding(0, 0, 9, 0)
        pnlKpiTrxDet99.Name = "pnlKpiTrxDet99"
        pnlKpiTrxDet99.Padding = New Padding(18, 14, 18, 12)
        pnlKpiTrxDet99.Size = New Size(401, 120)
        pnlKpiTrxDet99.TabIndex = 0
        ' 
        ' lblKetTrxDet99
        ' 
        lblKetTrxDet99.AutoSize = True
        lblKetTrxDet99.BackColor = Color.White
        lblKetTrxDet99.Font = New Font("Segoe UI", 7.75F)
        lblKetTrxDet99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblKetTrxDet99.Location = New Point(18, 84)
        lblKetTrxDet99.Name = "lblKetTrxDet99"
        lblKetTrxDet99.Size = New Size(147, 17)
        lblKetTrxDet99.TabIndex = 2
        lblKetTrxDet99.Text = "Belum ada order masuk"
        ' 
        ' lblValTrxDet99
        ' 
        lblValTrxDet99.AutoSize = True
        lblValTrxDet99.BackColor = Color.White
        lblValTrxDet99.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblValTrxDet99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValTrxDet99.Location = New Point(18, 38)
        lblValTrxDet99.Name = "lblValTrxDet99"
        lblValTrxDet99.Size = New Size(98, 36)
        lblValTrxDet99.TabIndex = 1
        lblValTrxDet99.Text = "0 Nota"
        ' 
        ' lblTitTrxDet99
        ' 
        lblTitTrxDet99.AutoSize = True
        lblTitTrxDet99.BackColor = Color.White
        lblTitTrxDet99.Font = New Font("Segoe UI", 8.25F)
        lblTitTrxDet99.ForeColor = Color.FromArgb(CByte(100), CByte(105), CByte(120))
        lblTitTrxDet99.Location = New Point(18, 14)
        lblTitTrxDet99.Name = "lblTitTrxDet99"
        lblTitTrxDet99.Size = New Size(109, 19)
        lblTitTrxDet99.TabIndex = 0
        lblTitTrxDet99.Text = "● Total Transaksi"
        ' 
        ' pnlKpiBelanjaDet99
        ' 
        pnlKpiBelanjaDet99.BackColor = Color.Transparent
        pnlKpiBelanjaDet99.Controls.Add(lblKetBelanjaDet99)
        pnlKpiBelanjaDet99.Controls.Add(lblValBelanjaDet99)
        pnlKpiBelanjaDet99.Controls.Add(lblTitBelanjaDet99)
        pnlKpiBelanjaDet99.Dock = DockStyle.Fill
        pnlKpiBelanjaDet99.Location = New Point(417, 0)
        pnlKpiBelanjaDet99.Margin = New Padding(7, 0, 7, 0)
        pnlKpiBelanjaDet99.Name = "pnlKpiBelanjaDet99"
        pnlKpiBelanjaDet99.Padding = New Padding(18, 14, 18, 12)
        pnlKpiBelanjaDet99.Size = New Size(396, 120)
        pnlKpiBelanjaDet99.TabIndex = 1
        ' 
        ' lblKetBelanjaDet99
        ' 
        lblKetBelanjaDet99.AutoSize = True
        lblKetBelanjaDet99.BackColor = Color.White
        lblKetBelanjaDet99.Font = New Font("Segoe UI", 7.75F)
        lblKetBelanjaDet99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblKetBelanjaDet99.Location = New Point(18, 84)
        lblKetBelanjaDet99.Name = "lblKetBelanjaDet99"
        lblKetBelanjaDet99.Size = New Size(152, 17)
        lblKetBelanjaDet99.TabIndex = 2
        lblKetBelanjaDet99.Text = "Akumulasi transaksi valid"
        ' 
        ' lblValBelanjaDet99
        ' 
        lblValBelanjaDet99.AutoSize = True
        lblValBelanjaDet99.BackColor = Color.White
        lblValBelanjaDet99.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblValBelanjaDet99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValBelanjaDet99.Location = New Point(18, 38)
        lblValBelanjaDet99.Name = "lblValBelanjaDet99"
        lblValBelanjaDet99.Size = New Size(70, 36)
        lblValBelanjaDet99.TabIndex = 1
        lblValBelanjaDet99.Text = "Rp 0"
        ' 
        ' lblTitBelanjaDet99
        ' 
        lblTitBelanjaDet99.AutoSize = True
        lblTitBelanjaDet99.BackColor = Color.White
        lblTitBelanjaDet99.Font = New Font("Segoe UI", 8.25F)
        lblTitBelanjaDet99.ForeColor = Color.FromArgb(CByte(100), CByte(105), CByte(120))
        lblTitBelanjaDet99.Location = New Point(18, 14)
        lblTitBelanjaDet99.Name = "lblTitBelanjaDet99"
        lblTitBelanjaDet99.Size = New Size(171, 19)
        lblTitBelanjaDet99.TabIndex = 0
        lblTitBelanjaDet99.Text = "● Total Belanja (Non-Batal)"
        ' 
        ' pnlKpiTagihanDet99
        ' 
        pnlKpiTagihanDet99.BackColor = Color.Transparent
        pnlKpiTagihanDet99.Controls.Add(lblKetTagihanDet99)
        pnlKpiTagihanDet99.Controls.Add(lblValTagihanDet99)
        pnlKpiTagihanDet99.Controls.Add(lblTitTagihanDet99)
        pnlKpiTagihanDet99.Dock = DockStyle.Fill
        pnlKpiTagihanDet99.Location = New Point(829, 0)
        pnlKpiTagihanDet99.Margin = New Padding(9, 0, 0, 0)
        pnlKpiTagihanDet99.Name = "pnlKpiTagihanDet99"
        pnlKpiTagihanDet99.Padding = New Padding(18, 14, 18, 12)
        pnlKpiTagihanDet99.Size = New Size(403, 120)
        pnlKpiTagihanDet99.TabIndex = 2
        ' 
        ' lblKetTagihanDet99
        ' 
        lblKetTagihanDet99.AutoSize = True
        lblKetTagihanDet99.BackColor = Color.White
        lblKetTagihanDet99.Font = New Font("Segoe UI", 7.75F)
        lblKetTagihanDet99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblKetTagihanDet99.Location = New Point(18, 84)
        lblKetTagihanDet99.Name = "lblKetTagihanDet99"
        lblKetTagihanDet99.Size = New Size(138, 17)
        lblKetTagihanDet99.TabIndex = 2
        lblKetTagihanDet99.Text = "Tidak ada sisa tagihan"
        ' 
        ' lblValTagihanDet99
        ' 
        lblValTagihanDet99.AutoSize = True
        lblValTagihanDet99.BackColor = Color.White
        lblValTagihanDet99.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblValTagihanDet99.ForeColor = Color.FromArgb(CByte(16), CByte(185), CByte(129))
        lblValTagihanDet99.Location = New Point(18, 38)
        lblValTagihanDet99.Name = "lblValTagihanDet99"
        lblValTagihanDet99.Size = New Size(70, 36)
        lblValTagihanDet99.TabIndex = 1
        lblValTagihanDet99.Text = "Rp 0"
        ' 
        ' lblTitTagihanDet99
        ' 
        lblTitTagihanDet99.AutoSize = True
        lblTitTagihanDet99.BackColor = Color.White
        lblTitTagihanDet99.Font = New Font("Segoe UI", 8.25F)
        lblTitTagihanDet99.ForeColor = Color.FromArgb(CByte(100), CByte(105), CByte(120))
        lblTitTagihanDet99.Location = New Point(18, 14)
        lblTitTagihanDet99.Name = "lblTitTagihanDet99"
        lblTitTagihanDet99.Size = New Size(149, 19)
        lblTitTagihanDet99.TabIndex = 0
        lblTitTagihanDet99.Text = "● Tagihan Belum Lunas"
        ' 
        ' pnlRiwayatCardDet99
        ' 
        pnlRiwayatCardDet99.BackColor = Color.Transparent
        pnlRiwayatCardDet99.Controls.Add(pnlEmptyRiwayatDet99)
        pnlRiwayatCardDet99.Controls.Add(dgvRiwayatDet99)
        pnlRiwayatCardDet99.Controls.Add(flpFilterRiwayatDet99)
        pnlRiwayatCardDet99.Controls.Add(lblSubRiwayatDet99)
        pnlRiwayatCardDet99.Controls.Add(lblTitRiwayatDet99)
        pnlRiwayatCardDet99.Dock = DockStyle.Fill
        pnlRiwayatCardDet99.Location = New Point(24, 322)
        pnlRiwayatCardDet99.Margin = New Padding(0)
        pnlRiwayatCardDet99.Name = "pnlRiwayatCardDet99"
        pnlRiwayatCardDet99.Padding = New Padding(20, 16, 20, 18)
        pnlRiwayatCardDet99.Size = New Size(1232, 414)
        pnlRiwayatCardDet99.TabIndex = 3
        ' 
        ' pnlEmptyRiwayatDet99
        ' 
        pnlEmptyRiwayatDet99.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlEmptyRiwayatDet99.BackColor = Color.White
        pnlEmptyRiwayatDet99.Controls.Add(picEmptyIconDet99)
        pnlEmptyRiwayatDet99.Controls.Add(lblEmptyJudulDet99)
        pnlEmptyRiwayatDet99.Controls.Add(lblEmptySubDet99)
        pnlEmptyRiwayatDet99.Location = New Point(20, 74)
        pnlEmptyRiwayatDet99.Name = "pnlEmptyRiwayatDet99"
        pnlEmptyRiwayatDet99.Size = New Size(1192, 318)
        pnlEmptyRiwayatDet99.TabIndex = 4
        ' 
        ' picEmptyIconDet99
        ' 
        picEmptyIconDet99.BackColor = Color.White
        picEmptyIconDet99.Location = New Point(574, 62)
        picEmptyIconDet99.Name = "picEmptyIconDet99"
        picEmptyIconDet99.Size = New Size(44, 44)
        picEmptyIconDet99.TabIndex = 0
        picEmptyIconDet99.TabStop = False
        ' 
        ' lblEmptyJudulDet99
        ' 
        lblEmptyJudulDet99.AutoSize = True
        lblEmptyJudulDet99.BackColor = Color.White
        lblEmptyJudulDet99.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblEmptyJudulDet99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblEmptyJudulDet99.Location = New Point(452, 118)
        lblEmptyJudulDet99.Name = "lblEmptyJudulDet99"
        lblEmptyJudulDet99.Size = New Size(383, 21)
        lblEmptyJudulDet99.TabIndex = 1
        lblEmptyJudulDet99.Text = "Belum ada riwayat transaksi untuk pelanggan ini"
        ' 
        ' lblEmptySubDet99
        ' 
        lblEmptySubDet99.BackColor = Color.White
        lblEmptySubDet99.Font = New Font("Segoe UI", 8.25F)
        lblEmptySubDet99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblEmptySubDet99.Location = New Point(376, 144)
        lblEmptySubDet99.Name = "lblEmptySubDet99"
        lblEmptySubDet99.Size = New Size(440, 38)
        lblEmptySubDet99.TabIndex = 2
        lblEmptySubDet99.Text = "Pelanggan belum memiliki catatan transaksi laundry."
        lblEmptySubDet99.TextAlign = ContentAlignment.TopCenter
        ' 
        ' dgvRiwayatDet99
        ' 
        dgvRiwayatDet99.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvRiwayatDet99.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRiwayatDet99.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvRiwayatDet99.Columns.AddRange(New DataGridViewColumn() {colTrxIdDet99, colTrxTglDet99, colTrxLayananDet99, colTrxJumlahDet99, colTrxTotalDet99, colTrxBayarDet99, colTrxStatusDet99})
        dgvRiwayatDet99.Location = New Point(20, 74)
        dgvRiwayatDet99.Name = "dgvRiwayatDet99"
        dgvRiwayatDet99.RowHeadersWidth = 51
        dgvRiwayatDet99.Size = New Size(1192, 318)
        dgvRiwayatDet99.TabIndex = 3
        dgvRiwayatDet99.Visible = False
        ' 
        ' colTrxIdDet99
        ' 
        colTrxIdDet99.FillWeight = 95F
        colTrxIdDet99.HeaderText = "ID"
        colTrxIdDet99.MinimumWidth = 6
        colTrxIdDet99.Name = "colTrxIdDet99"
        ' 
        ' colTrxTglDet99
        ' 
        colTrxTglDet99.FillWeight = 95F
        colTrxTglDet99.HeaderText = "Tanggal"
        colTrxTglDet99.MinimumWidth = 6
        colTrxTglDet99.Name = "colTrxTglDet99"
        ' 
        ' colTrxLayananDet99
        ' 
        colTrxLayananDet99.FillWeight = 135F
        colTrxLayananDet99.HeaderText = "Layanan"
        colTrxLayananDet99.MinimumWidth = 6
        colTrxLayananDet99.Name = "colTrxLayananDet99"
        ' 
        ' colTrxJumlahDet99
        ' 
        colTrxJumlahDet99.FillWeight = 90F
        colTrxJumlahDet99.HeaderText = "Jumlah"
        colTrxJumlahDet99.MinimumWidth = 6
        colTrxJumlahDet99.Name = "colTrxJumlahDet99"
        ' 
        ' colTrxTotalDet99
        ' 
        colTrxTotalDet99.HeaderText = "Total"
        colTrxTotalDet99.MinimumWidth = 6
        colTrxTotalDet99.Name = "colTrxTotalDet99"
        ' 
        ' colTrxBayarDet99
        ' 
        colTrxBayarDet99.HeaderText = "Pembayaran"
        colTrxBayarDet99.MinimumWidth = 6
        colTrxBayarDet99.Name = "colTrxBayarDet99"
        ' 
        ' colTrxStatusDet99
        ' 
        colTrxStatusDet99.HeaderText = "Status"
        colTrxStatusDet99.MinimumWidth = 6
        colTrxStatusDet99.Name = "colTrxStatusDet99"
        ' 
        ' flpFilterRiwayatDet99
        ' 
        flpFilterRiwayatDet99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        flpFilterRiwayatDet99.BackColor = Color.White
        flpFilterRiwayatDet99.Location = New Point(712, 16)
        flpFilterRiwayatDet99.Name = "flpFilterRiwayatDet99"
        flpFilterRiwayatDet99.Size = New Size(500, 34)
        flpFilterRiwayatDet99.TabIndex = 2
        ' 
        ' lblSubRiwayatDet99
        ' 
        lblSubRiwayatDet99.AutoSize = True
        lblSubRiwayatDet99.BackColor = Color.White
        lblSubRiwayatDet99.Font = New Font("Segoe UI", 8F)
        lblSubRiwayatDet99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblSubRiwayatDet99.Location = New Point(20, 42)
        lblSubRiwayatDet99.Name = "lblSubRiwayatDet99"
        lblSubRiwayatDet99.Size = New Size(249, 19)
        lblSubRiwayatDet99.TabIndex = 1
        lblSubRiwayatDet99.Text = "Menampilkan 0 dari 0 riwayat transaksi"
        ' 
        ' lblTitRiwayatDet99
        ' 
        lblTitRiwayatDet99.AutoSize = True
        lblTitRiwayatDet99.BackColor = Color.White
        lblTitRiwayatDet99.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblTitRiwayatDet99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblTitRiwayatDet99.Location = New Point(20, 16)
        lblTitRiwayatDet99.Name = "lblTitRiwayatDet99"
        lblTitRiwayatDet99.Size = New Size(258, 25)
        lblTitRiwayatDet99.TabIndex = 0
        lblTitRiwayatDet99.Text = "Riwayat Transaksi Pelanggan"
        ' 
        ' PelangganDetailForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(244), CByte(245), CByte(248))
        ClientSize = New Size(1280, 760)
        Controls.Add(tlpRootDet99)
        FormBorderStyle = FormBorderStyle.None
        Name = "PelangganDetailForm"
        Text = "Detail & Riwayat Transaksi Pelanggan"
        tlpRootDet99.ResumeLayout(False)
        pnlTopBarDet99.ResumeLayout(False)
        pnlTopBarDet99.PerformLayout()
        pnlProfilCardDet99.ResumeLayout(False)
        pnlProfilCardDet99.PerformLayout()
        CType(picAvatarDet99, ComponentModel.ISupportInitialize).EndInit()
        tlpKpiDet99.ResumeLayout(False)
        pnlKpiTrxDet99.ResumeLayout(False)
        pnlKpiTrxDet99.PerformLayout()
        pnlKpiBelanjaDet99.ResumeLayout(False)
        pnlKpiBelanjaDet99.PerformLayout()
        pnlKpiTagihanDet99.ResumeLayout(False)
        pnlKpiTagihanDet99.PerformLayout()
        pnlRiwayatCardDet99.ResumeLayout(False)
        pnlRiwayatCardDet99.PerformLayout()
        pnlEmptyRiwayatDet99.ResumeLayout(False)
        pnlEmptyRiwayatDet99.PerformLayout()
        CType(picEmptyIconDet99, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvRiwayatDet99, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRootDet99 As TableLayoutPanel
    Friend WithEvents pnlTopBarDet99 As Panel
    Friend WithEvents btnKembaliDet99 As Button
    Friend WithEvents lblBreadcrumbDet99 As Label
    Friend WithEvents pnlProfilCardDet99 As Panel
    Friend WithEvents picAvatarDet99 As PictureBox
    Friend WithEvents lblNamaDet99 As Label
    Friend WithEvents lblBadgeStatusDet99 As Label
    Friend WithEvents lblKontakDet99 As Label
    Friend WithEvents lblMetaDet99 As Label
    Friend WithEvents btnToggleAktifDet99 As Button
    Friend WithEvents btnEditDet99 As Button
    Friend WithEvents btnWaDet99 As Button
    Friend WithEvents tlpKpiDet99 As TableLayoutPanel
    Friend WithEvents pnlKpiTrxDet99 As Panel
    Friend WithEvents lblTitTrxDet99 As Label
    Friend WithEvents lblValTrxDet99 As Label
    Friend WithEvents lblKetTrxDet99 As Label
    Friend WithEvents pnlKpiBelanjaDet99 As Panel
    Friend WithEvents lblTitBelanjaDet99 As Label
    Friend WithEvents lblValBelanjaDet99 As Label
    Friend WithEvents lblKetBelanjaDet99 As Label
    Friend WithEvents pnlKpiTagihanDet99 As Panel
    Friend WithEvents lblTitTagihanDet99 As Label
    Friend WithEvents lblValTagihanDet99 As Label
    Friend WithEvents lblKetTagihanDet99 As Label
    Friend WithEvents pnlRiwayatCardDet99 As Panel
    Friend WithEvents lblTitRiwayatDet99 As Label
    Friend WithEvents lblSubRiwayatDet99 As Label
    Friend WithEvents flpFilterRiwayatDet99 As FlowLayoutPanel
    Friend WithEvents dgvRiwayatDet99 As DataGridView
    Friend WithEvents colTrxIdDet99 As DataGridViewTextBoxColumn
    Friend WithEvents colTrxTglDet99 As DataGridViewTextBoxColumn
    Friend WithEvents colTrxLayananDet99 As DataGridViewTextBoxColumn
    Friend WithEvents colTrxJumlahDet99 As DataGridViewTextBoxColumn
    Friend WithEvents colTrxTotalDet99 As DataGridViewTextBoxColumn
    Friend WithEvents colTrxBayarDet99 As DataGridViewTextBoxColumn
    Friend WithEvents colTrxStatusDet99 As DataGridViewTextBoxColumn
    Friend WithEvents pnlEmptyRiwayatDet99 As Panel
    Friend WithEvents picEmptyIconDet99 As PictureBox
    Friend WithEvents lblEmptyJudulDet99 As Label
    Friend WithEvents lblEmptySubDet99 As Label
End Class