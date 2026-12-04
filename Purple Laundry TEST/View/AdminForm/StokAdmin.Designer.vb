<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class StokAdmin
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

    <System.Diagnostics.DebuggerNonUserCode()>
    Private Sub InitializeComponent()
        pnlUtama = New Panel()
        tlpUtama = New TableLayoutPanel()
        pnlTabelCard = New Panel()
        dgvStok = New DataGridView()
        colBahan = New DataGridViewTextBoxColumn()
        colLevelStok = New DataGridViewTextBoxColumn()
        colSaldo = New DataGridViewTextBoxColumn()
        colMinStok = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colAksi = New DataGridViewButtonColumn()
        pnlToolbarTabel = New Panel()
        lblUrutanInfo = New Label()
        flpFilter = New FlowLayoutPanel()
        btnFilterSemua = New Button()
        btnFilterMenipis = New Button()
        btnFilterAman = New Button()
        pnlCariWrap = New Panel()
        txtCariBahan = New TextBox()
        pnlDetailCard = New Panel()
        pnlDetailKonten = New Panel()
        tlpKpi = New TableLayoutPanel()
        pnlKpi1 = New Panel()
        lblKpi1Val = New Label()
        lblKpi1Jdl = New Label()
        pnlKpi2 = New Panel()
        lblKpi2Val = New Label()
        lblKpi2Jdl = New Label()
        pnlKpi3 = New Panel()
        lblKpi3Sub = New Label()
        lblKpi3Val = New Label()
        lblKpi3Jdl = New Label()
        pnlBannerMenipis = New Panel()
        btnBannerAksi = New Button()
        lblBannerTeks = New Label()
        pnlHeader = New Panel()
        flpAksiHeader = New FlowLayoutPanel()
        btnMasterBahan = New Button()
        btnRiwayatStok = New Button()
        btnKoreksiStok = New Button()
        btnCatatPembelian = New Button()
        lblSubjudul = New Label()
        lblJudul = New Label()
        lblBreadcrumb = New Label()
        pnlUtama.SuspendLayout()
        tlpUtama.SuspendLayout()
        pnlTabelCard.SuspendLayout()
        CType(dgvStok, ComponentModel.ISupportInitialize).BeginInit()
        pnlToolbarTabel.SuspendLayout()
        flpFilter.SuspendLayout()
        pnlCariWrap.SuspendLayout()
        pnlDetailCard.SuspendLayout()
        tlpKpi.SuspendLayout()
        pnlKpi1.SuspendLayout()
        pnlKpi2.SuspendLayout()
        pnlKpi3.SuspendLayout()
        pnlBannerMenipis.SuspendLayout()
        pnlHeader.SuspendLayout()
        flpAksiHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlUtama
        ' 
        pnlUtama.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlUtama.Controls.Add(tlpUtama)
        pnlUtama.Controls.Add(tlpKpi)
        pnlUtama.Controls.Add(pnlBannerMenipis)
        pnlUtama.Controls.Add(pnlHeader)
        pnlUtama.Dock = DockStyle.Fill
        pnlUtama.Location = New Point(0, 0)
        pnlUtama.Margin = New Padding(3, 4, 3, 4)
        pnlUtama.Name = "pnlUtama"
        pnlUtama.Padding = New Padding(32, 27, 32, 32)
        pnlUtama.Size = New Size(1561, 1024)
        pnlUtama.TabIndex = 0
        ' 
        ' tlpUtama
        ' 
        tlpUtama.ColumnCount = 2
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 67.0F))
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.0F))
        tlpUtama.Controls.Add(pnlTabelCard, 0, 0)
        tlpUtama.Controls.Add(pnlDetailCard, 1, 0)
        tlpUtama.Dock = DockStyle.Fill
        tlpUtama.Location = New Point(32, 409)
        tlpUtama.Margin = New Padding(3, 4, 3, 4)
        tlpUtama.Name = "tlpUtama"
        tlpUtama.RowCount = 1
        tlpUtama.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpUtama.Size = New Size(1497, 583)
        tlpUtama.TabIndex = 3
        ' 
        ' pnlTabelCard
        ' 
        pnlTabelCard.BackColor = Color.White
        pnlTabelCard.Controls.Add(dgvStok)
        pnlTabelCard.Controls.Add(pnlToolbarTabel)
        pnlTabelCard.Dock = DockStyle.Fill
        pnlTabelCard.Location = New Point(0, 0)
        pnlTabelCard.Margin = New Padding(0, 0, 11, 0)
        pnlTabelCard.Name = "pnlTabelCard"
        pnlTabelCard.Padding = New Padding(1)
        pnlTabelCard.Size = New Size(991, 583)
        pnlTabelCard.TabIndex = 0
        ' 
        ' dgvStok
        ' 
        dgvStok.AllowUserToAddRows = False
        dgvStok.AllowUserToDeleteRows = False
        dgvStok.BackgroundColor = Color.White
        dgvStok.BorderStyle = BorderStyle.None
        dgvStok.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvStok.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvStok.ColumnHeadersHeight = 40
        dgvStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvStok.Columns.AddRange(New DataGridViewColumn() {colBahan, colLevelStok, colSaldo, colMinStok, colStatus, colAksi})
        dgvStok.Dock = DockStyle.Fill
        dgvStok.EnableHeadersVisualStyles = False
        dgvStok.GridColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        dgvStok.Location = New Point(1, 92)
        dgvStok.Margin = New Padding(3, 4, 3, 4)
        dgvStok.Name = "dgvStok"
        dgvStok.ReadOnly = True
        dgvStok.RowHeadersVisible = False
        dgvStok.RowHeadersWidth = 51
        dgvStok.RowTemplate.Height = 48
        dgvStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStok.Size = New Size(989, 490)
        dgvStok.TabIndex = 0
        ' 
        ' colBahan
        ' 
        colBahan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colBahan.FillWeight = 28.0F
        colBahan.HeaderText = "BAHAN"
        colBahan.MinimumWidth = 6
        colBahan.Name = "colBahan"
        colBahan.ReadOnly = True
        colBahan.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colLevelStok
        ' 
        colLevelStok.HeaderText = "LEVEL STOK (GARIS = BATAS MIN.)"
        colLevelStok.MinimumWidth = 6
        colLevelStok.Name = "colLevelStok"
        colLevelStok.ReadOnly = True
        colLevelStok.SortMode = DataGridViewColumnSortMode.NotSortable
        colLevelStok.Width = 185
        ' 
        ' colSaldo
        ' 
        colSaldo.HeaderText = "SALDO"
        colSaldo.MinimumWidth = 6
        colSaldo.Name = "colSaldo"
        colSaldo.ReadOnly = True
        colSaldo.SortMode = DataGridViewColumnSortMode.NotSortable
        colSaldo.Width = 90
        ' 
        ' colMinStok
        ' 
        colMinStok.HeaderText = "MIN."
        colMinStok.MinimumWidth = 6
        colMinStok.Name = "colMinStok"
        colMinStok.ReadOnly = True
        colMinStok.SortMode = DataGridViewColumnSortMode.NotSortable
        colMinStok.Width = 80
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "STATUS"
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        colStatus.Width = 95
        ' 
        ' colAksi
        ' 
        colAksi.FlatStyle = FlatStyle.Flat
        colAksi.HeaderText = "AKSI"
        colAksi.MinimumWidth = 6
        colAksi.Name = "colAksi"
        colAksi.ReadOnly = True
        colAksi.Text = "Tambah stok"
        colAksi.UseColumnTextForButtonValue = True
        colAksi.Width = 108
        ' 
        ' pnlToolbarTabel
        ' 
        pnlToolbarTabel.BackColor = Color.White
        pnlToolbarTabel.Controls.Add(lblUrutanInfo)
        pnlToolbarTabel.Controls.Add(flpFilter)
        pnlToolbarTabel.Controls.Add(pnlCariWrap)
        pnlToolbarTabel.Dock = DockStyle.Top
        pnlToolbarTabel.Location = New Point(1, 1)
        pnlToolbarTabel.Margin = New Padding(3, 4, 3, 4)
        pnlToolbarTabel.Name = "pnlToolbarTabel"
        pnlToolbarTabel.Padding = New Padding(18, 19, 18, 16)
        pnlToolbarTabel.Size = New Size(989, 91)
        pnlToolbarTabel.TabIndex = 1
        ' 
        ' lblUrutanInfo
        ' 
        lblUrutanInfo.Anchor = AnchorStyles.Right
        lblUrutanInfo.AutoSize = True
        lblUrutanInfo.Font = New Font("Segoe UI", 8.0F)
        lblUrutanInfo.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblUrutanInfo.Location = New Point(744, 35)
        lblUrutanInfo.Name = "lblUrutanInfo"
        lblUrutanInfo.Size = New Size(196, 19)
        lblUrutanInfo.TabIndex = 0
        lblUrutanInfo.Text = "Diurutkan: paling menipis dulu"
        ' 
        ' flpFilter
        ' 
        flpFilter.AutoSize = True
        flpFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpFilter.Controls.Add(btnFilterSemua)
        flpFilter.Controls.Add(btnFilterMenipis)
        flpFilter.Controls.Add(btnFilterAman)
        flpFilter.Location = New Point(293, 20)
        flpFilter.Margin = New Padding(3, 4, 3, 4)
        flpFilter.Name = "flpFilter"
        flpFilter.Size = New Size(323, 48)
        flpFilter.TabIndex = 1
        flpFilter.WrapContents = False
        ' 
        ' btnFilterSemua
        ' 
        btnFilterSemua.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        btnFilterSemua.Cursor = Cursors.Hand
        btnFilterSemua.FlatAppearance.BorderSize = 0
        btnFilterSemua.FlatStyle = FlatStyle.Flat
        btnFilterSemua.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnFilterSemua.ForeColor = Color.White
        btnFilterSemua.Location = New Point(0, 0)
        btnFilterSemua.Margin = New Padding(0, 0, 7, 0)
        btnFilterSemua.Name = "btnFilterSemua"
        btnFilterSemua.Size = New Size(101, 48)
        btnFilterSemua.TabIndex = 0
        btnFilterSemua.Text = "Semua 0"
        btnFilterSemua.UseVisualStyleBackColor = False
        ' 
        ' btnFilterMenipis
        ' 
        btnFilterMenipis.BackColor = Color.White
        btnFilterMenipis.Cursor = Cursors.Hand
        btnFilterMenipis.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnFilterMenipis.FlatStyle = FlatStyle.Flat
        btnFilterMenipis.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnFilterMenipis.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterMenipis.Location = New Point(108, 0)
        btnFilterMenipis.Margin = New Padding(0, 0, 7, 0)
        btnFilterMenipis.Name = "btnFilterMenipis"
        btnFilterMenipis.Size = New Size(110, 48)
        btnFilterMenipis.TabIndex = 1
        btnFilterMenipis.Text = "Menipis 0"
        btnFilterMenipis.UseVisualStyleBackColor = False
        ' 
        ' btnFilterAman
        ' 
        btnFilterAman.BackColor = Color.White
        btnFilterAman.Cursor = Cursors.Hand
        btnFilterAman.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnFilterAman.FlatStyle = FlatStyle.Flat
        btnFilterAman.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnFilterAman.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterAman.Location = New Point(225, 0)
        btnFilterAman.Margin = New Padding(0)
        btnFilterAman.Name = "btnFilterAman"
        btnFilterAman.Size = New Size(98, 48)
        btnFilterAman.TabIndex = 2
        btnFilterAman.Text = "Aman 0"
        btnFilterAman.UseVisualStyleBackColor = False
        ' 
        ' pnlCariWrap
        ' 
        pnlCariWrap.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlCariWrap.Controls.Add(txtCariBahan)
        pnlCariWrap.Location = New Point(18, 20)
        pnlCariWrap.Margin = New Padding(3, 4, 3, 4)
        pnlCariWrap.Name = "pnlCariWrap"
        pnlCariWrap.Padding = New Padding(14, 11, 14, 11)
        pnlCariWrap.Size = New Size(263, 51)
        pnlCariWrap.TabIndex = 2
        ' 
        ' txtCariBahan
        ' 
        txtCariBahan.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtCariBahan.BorderStyle = BorderStyle.None
        txtCariBahan.Dock = DockStyle.Fill
        txtCariBahan.Font = New Font("Segoe UI", 9.0F)
        txtCariBahan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtCariBahan.Location = New Point(14, 11)
        txtCariBahan.Margin = New Padding(3, 4, 3, 4)
        txtCariBahan.Name = "txtCariBahan"
        txtCariBahan.Size = New Size(235, 20)
        txtCariBahan.TabIndex = 0
        ' 
        ' pnlDetailCard
        ' 
        pnlDetailCard.BackColor = Color.White
        pnlDetailCard.Controls.Add(pnlDetailKonten)
        pnlDetailCard.Dock = DockStyle.Fill
        pnlDetailCard.Location = New Point(1013, 0)
        pnlDetailCard.Margin = New Padding(11, 0, 0, 0)
        pnlDetailCard.Name = "pnlDetailCard"
        pnlDetailCard.Padding = New Padding(23, 27, 23, 27)
        pnlDetailCard.Size = New Size(484, 583)
        pnlDetailCard.TabIndex = 1
        ' 
        ' pnlDetailKonten
        ' 
        pnlDetailKonten.AutoScroll = True
        pnlDetailKonten.BackColor = Color.White
        pnlDetailKonten.Dock = DockStyle.Fill
        pnlDetailKonten.Location = New Point(23, 27)
        pnlDetailKonten.Margin = New Padding(3, 4, 3, 4)
        pnlDetailKonten.Name = "pnlDetailKonten"
        pnlDetailKonten.Size = New Size(438, 529)
        pnlDetailKonten.TabIndex = 0
        ' 
        ' tlpKpi
        ' 
        tlpKpi.ColumnCount = 3
        tlpKpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpKpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpKpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpKpi.Controls.Add(pnlKpi1, 0, 0)
        tlpKpi.Controls.Add(pnlKpi2, 1, 0)
        tlpKpi.Controls.Add(pnlKpi3, 2, 0)
        tlpKpi.Dock = DockStyle.Top
        tlpKpi.Location = New Point(32, 238)
        tlpKpi.Margin = New Padding(3, 4, 3, 4)
        tlpKpi.Name = "tlpKpi"
        tlpKpi.Padding = New Padding(0, 8, 0, 19)
        tlpKpi.RowCount = 1
        tlpKpi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKpi.Size = New Size(1497, 171)
        tlpKpi.TabIndex = 2
        ' 
        ' pnlKpi1
        ' 
        pnlKpi1.BackColor = Color.White
        pnlKpi1.Controls.Add(lblKpi1Val)
        pnlKpi1.Controls.Add(lblKpi1Jdl)
        pnlKpi1.Dock = DockStyle.Fill
        pnlKpi1.Location = New Point(0, 8)
        pnlKpi1.Margin = New Padding(0, 0, 11, 0)
        pnlKpi1.Name = "pnlKpi1"
        pnlKpi1.Padding = New Padding(23, 21, 23, 21)
        pnlKpi1.Size = New Size(488, 144)
        pnlKpi1.TabIndex = 0
        ' 
        ' lblKpi1Val
        ' 
        lblKpi1Val.AutoSize = True
        lblKpi1Val.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblKpi1Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi1Val.Location = New Point(23, 61)
        lblKpi1Val.Name = "lblKpi1Val"
        lblKpi1Val.Size = New Size(35, 41)
        lblKpi1Val.TabIndex = 0
        lblKpi1Val.Text = "0"
        ' 
        ' lblKpi1Jdl
        ' 
        lblKpi1Jdl.AutoSize = True
        lblKpi1Jdl.Font = New Font("Segoe UI", 8.5F)
        lblKpi1Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi1Jdl.Location = New Point(23, 21)
        lblKpi1Jdl.Name = "lblKpi1Jdl"
        lblKpi1Jdl.Size = New Size(83, 20)
        lblKpi1Jdl.TabIndex = 1
        lblKpi1Jdl.Text = "Bahan aktif"
        ' 
        ' pnlKpi2
        ' 
        pnlKpi2.BackColor = Color.White
        pnlKpi2.Controls.Add(lblKpi2Val)
        pnlKpi2.Controls.Add(lblKpi2Jdl)
        pnlKpi2.Dock = DockStyle.Fill
        pnlKpi2.Location = New Point(505, 8)
        pnlKpi2.Margin = New Padding(6, 0, 6, 0)
        pnlKpi2.Name = "pnlKpi2"
        pnlKpi2.Padding = New Padding(23, 21, 23, 21)
        pnlKpi2.Size = New Size(487, 144)
        pnlKpi2.TabIndex = 1
        ' 
        ' lblKpi2Val
        ' 
        lblKpi2Val.AutoSize = True
        lblKpi2Val.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblKpi2Val.ForeColor = Color.FromArgb(CByte(180), CByte(83), CByte(9))
        lblKpi2Val.Location = New Point(23, 61)
        lblKpi2Val.Name = "lblKpi2Val"
        lblKpi2Val.Size = New Size(35, 41)
        lblKpi2Val.TabIndex = 0
        lblKpi2Val.Text = "0"
        ' 
        ' lblKpi2Jdl
        ' 
        lblKpi2Jdl.AutoSize = True
        lblKpi2Jdl.Font = New Font("Segoe UI", 8.5F)
        lblKpi2Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi2Jdl.Location = New Point(23, 21)
        lblKpi2Jdl.Name = "lblKpi2Jdl"
        lblKpi2Jdl.Size = New Size(92, 20)
        lblKpi2Jdl.TabIndex = 1
        lblKpi2Jdl.Text = "Perlu restock"
        ' 
        ' pnlKpi3
        ' 
        pnlKpi3.BackColor = Color.White
        pnlKpi3.Controls.Add(lblKpi3Sub)
        pnlKpi3.Controls.Add(lblKpi3Val)
        pnlKpi3.Controls.Add(lblKpi3Jdl)
        pnlKpi3.Dock = DockStyle.Fill
        pnlKpi3.Location = New Point(1009, 8)
        pnlKpi3.Margin = New Padding(11, 0, 0, 0)
        pnlKpi3.Name = "pnlKpi3"
        pnlKpi3.Padding = New Padding(23, 21, 23, 21)
        pnlKpi3.Size = New Size(488, 144)
        pnlKpi3.TabIndex = 2
        ' 
        ' lblKpi3Sub
        ' 
        lblKpi3Sub.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblKpi3Sub.AutoSize = True
        lblKpi3Sub.Font = New Font("Segoe UI", 8.0F)
        lblKpi3Sub.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblKpi3Sub.Location = New Point(637, 24)
        lblKpi3Sub.Name = "lblKpi3Sub"
        lblKpi3Sub.Size = New Size(75, 19)
        lblKpi3Sub.TabIndex = 0
        lblKpi3Sub.Text = "0 transaksi"
        ' 
        ' lblKpi3Val
        ' 
        lblKpi3Val.AutoSize = True
        lblKpi3Val.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblKpi3Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi3Val.Location = New Point(23, 61)
        lblKpi3Val.Name = "lblKpi3Val"
        lblKpi3Val.Size = New Size(82, 41)
        lblKpi3Val.TabIndex = 1
        lblKpi3Val.Text = "Rp 0"
        ' 
        ' lblKpi3Jdl
        ' 
        lblKpi3Jdl.AutoSize = True
        lblKpi3Jdl.Font = New Font("Segoe UI", 8.5F)
        lblKpi3Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi3Jdl.Location = New Point(23, 21)
        lblKpi3Jdl.Name = "lblKpi3Jdl"
        lblKpi3Jdl.Size = New Size(178, 20)
        lblKpi3Jdl.TabIndex = 2
        lblKpi3Jdl.Text = "Total pembelian bulan ini"
        ' 
        ' pnlBannerMenipis
        ' 
        pnlBannerMenipis.BackColor = Color.FromArgb(CByte(255), CByte(251), CByte(235))
        pnlBannerMenipis.Controls.Add(btnBannerAksi)
        pnlBannerMenipis.Controls.Add(lblBannerTeks)
        pnlBannerMenipis.Dock = DockStyle.Top
        pnlBannerMenipis.Location = New Point(32, 166)
        pnlBannerMenipis.Margin = New Padding(3, 4, 3, 4)
        pnlBannerMenipis.Name = "pnlBannerMenipis"
        pnlBannerMenipis.Padding = New Padding(21, 13, 21, 13)
        pnlBannerMenipis.Size = New Size(1497, 72)
        pnlBannerMenipis.TabIndex = 1
        pnlBannerMenipis.Visible = False
        ' 
        ' btnBannerAksi
        ' 
        btnBannerAksi.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBannerAksi.BackColor = Color.White
        btnBannerAksi.Cursor = Cursors.Hand
        btnBannerAksi.FlatAppearance.BorderColor = Color.FromArgb(CByte(252), CByte(211), CByte(77))
        btnBannerAksi.FlatStyle = FlatStyle.Flat
        btnBannerAksi.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        btnBannerAksi.ForeColor = Color.FromArgb(CByte(120), CByte(53), CByte(15))
        btnBannerAksi.Location = New Point(1259, 13)
        btnBannerAksi.Margin = New Padding(3, 4, 3, 4)
        btnBannerAksi.Name = "btnBannerAksi"
        btnBannerAksi.Size = New Size(217, 45)
        btnBannerAksi.TabIndex = 0
        btnBannerAksi.Text = "Tampilkan yang menipis"
        btnBannerAksi.UseVisualStyleBackColor = False
        ' 
        ' lblBannerTeks
        ' 
        lblBannerTeks.AutoSize = True
        lblBannerTeks.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblBannerTeks.ForeColor = Color.FromArgb(CByte(120), CByte(53), CByte(15))
        lblBannerTeks.Location = New Point(21, 23)
        lblBannerTeks.Name = "lblBannerTeks"
        lblBannerTeks.Size = New Size(341, 20)
        lblBannerTeks.TabIndex = 1
        lblBannerTeks.Text = "Bahan di bawah batas minimum sedang dicek..."
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Transparent
        pnlHeader.Controls.Add(flpAksiHeader)
        pnlHeader.Controls.Add(lblSubjudul)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Controls.Add(lblBreadcrumb)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(32, 27)
        pnlHeader.Margin = New Padding(3, 4, 3, 4)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(0, 0, 0, 16)
        pnlHeader.Size = New Size(1497, 139)
        pnlHeader.TabIndex = 0
        ' 
        ' flpAksiHeader
        ' 
        flpAksiHeader.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        flpAksiHeader.AutoSize = True
        flpAksiHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpAksiHeader.BackColor = Color.Transparent
        flpAksiHeader.Controls.Add(btnMasterBahan)
        flpAksiHeader.Controls.Add(btnRiwayatStok)
        flpAksiHeader.Controls.Add(btnKoreksiStok)
        flpAksiHeader.Controls.Add(btnCatatPembelian)
        flpAksiHeader.Location = New Point(903, 32)
        flpAksiHeader.Margin = New Padding(3, 4, 3, 4)
        flpAksiHeader.Name = "flpAksiHeader"
        flpAksiHeader.Size = New Size(594, 56)
        flpAksiHeader.TabIndex = 0
        flpAksiHeader.WrapContents = False
        ' 
        ' btnMasterBahan
        ' 
        btnMasterBahan.BackColor = Color.White
        btnMasterBahan.Cursor = Cursors.Hand
        btnMasterBahan.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnMasterBahan.FlatStyle = FlatStyle.Flat
        btnMasterBahan.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnMasterBahan.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnMasterBahan.Location = New Point(0, 0)
        btnMasterBahan.Margin = New Padding(0, 0, 9, 0)
        btnMasterBahan.Name = "btnMasterBahan"
        btnMasterBahan.Size = New Size(151, 56)
        btnMasterBahan.TabIndex = 0
        btnMasterBahan.Text = "+ Master bahan"
        btnMasterBahan.UseVisualStyleBackColor = False
        ' 
        ' btnRiwayatStok
        ' 
        btnRiwayatStok.BackColor = Color.White
        btnRiwayatStok.Cursor = Cursors.Hand
        btnRiwayatStok.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnRiwayatStok.FlatStyle = FlatStyle.Flat
        btnRiwayatStok.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnRiwayatStok.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnRiwayatStok.Location = New Point(160, 0)
        btnRiwayatStok.Margin = New Padding(0, 0, 9, 0)
        btnRiwayatStok.Name = "btnRiwayatStok"
        btnRiwayatStok.Size = New Size(139, 56)
        btnRiwayatStok.TabIndex = 1
        btnRiwayatStok.Text = "Riwayat stok"
        btnRiwayatStok.UseVisualStyleBackColor = False
        ' 
        ' btnKoreksiStok
        ' 
        btnKoreksiStok.BackColor = Color.White
        btnKoreksiStok.Cursor = Cursors.Hand
        btnKoreksiStok.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnKoreksiStok.FlatStyle = FlatStyle.Flat
        btnKoreksiStok.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnKoreksiStok.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnKoreksiStok.Location = New Point(308, 0)
        btnKoreksiStok.Margin = New Padding(0, 0, 9, 0)
        btnKoreksiStok.Name = "btnKoreksiStok"
        btnKoreksiStok.Size = New Size(135, 56)
        btnKoreksiStok.TabIndex = 2
        btnKoreksiStok.Text = "Koreksi stok"
        btnKoreksiStok.UseVisualStyleBackColor = False
        ' 
        ' btnCatatPembelian
        ' 
        btnCatatPembelian.BackColor = Color.FromArgb(CByte(14), CByte(107), CByte(134))
        btnCatatPembelian.Cursor = Cursors.Hand
        btnCatatPembelian.FlatAppearance.BorderSize = 0
        btnCatatPembelian.FlatStyle = FlatStyle.Flat
        btnCatatPembelian.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnCatatPembelian.ForeColor = Color.White
        btnCatatPembelian.Location = New Point(452, 0)
        btnCatatPembelian.Margin = New Padding(0)
        btnCatatPembelian.Name = "btnCatatPembelian"
        btnCatatPembelian.Size = New Size(142, 56)
        btnCatatPembelian.TabIndex = 3
        btnCatatPembelian.Text = "+ Beli stok"
        btnCatatPembelian.UseVisualStyleBackColor = False
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 9.0F)
        lblSubjudul.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudul.Location = New Point(0, 83)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(413, 20)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Pantau saldo bahan, catat pembelian, dan koreksi selisih stok."
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudul.Location = New Point(0, 32)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(160, 37)
        lblJudul.TabIndex = 2
        lblJudul.Text = "Stok Bahan"
        ' 
        ' lblBreadcrumb
        ' 
        lblBreadcrumb.AutoSize = True
        lblBreadcrumb.Font = New Font("Segoe UI", 8.5F)
        lblBreadcrumb.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblBreadcrumb.Location = New Point(0, 0)
        lblBreadcrumb.Name = "lblBreadcrumb"
        lblBreadcrumb.Size = New Size(115, 20)
        lblBreadcrumb.TabIndex = 3
        lblBreadcrumb.Text = "Beranda  /  Stok"
        ' 
        ' StokAdmin
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1561, 1024)
        Controls.Add(pnlUtama)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(1255, 851)
        Name = "StokAdmin"
        Text = "Stok Bahan — Laundry Admin"
        pnlUtama.ResumeLayout(False)
        tlpUtama.ResumeLayout(False)
        pnlTabelCard.ResumeLayout(False)
        CType(dgvStok, ComponentModel.ISupportInitialize).EndInit()
        pnlToolbarTabel.ResumeLayout(False)
        pnlToolbarTabel.PerformLayout()
        flpFilter.ResumeLayout(False)
        pnlCariWrap.ResumeLayout(False)
        pnlCariWrap.PerformLayout()
        pnlDetailCard.ResumeLayout(False)
        tlpKpi.ResumeLayout(False)
        pnlKpi1.ResumeLayout(False)
        pnlKpi1.PerformLayout()
        pnlKpi2.ResumeLayout(False)
        pnlKpi2.PerformLayout()
        pnlKpi3.ResumeLayout(False)
        pnlKpi3.PerformLayout()
        pnlBannerMenipis.ResumeLayout(False)
        pnlBannerMenipis.PerformLayout()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        flpAksiHeader.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlUtama As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblBreadcrumb As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents flpAksiHeader As FlowLayoutPanel
    Friend WithEvents btnMasterBahan As Button
    Friend WithEvents btnRiwayatStok As Button
    Friend WithEvents btnKoreksiStok As Button
    Friend WithEvents btnCatatPembelian As Button
    Friend WithEvents pnlBannerMenipis As Panel
    Friend WithEvents lblBannerTeks As Label
    Friend WithEvents btnBannerAksi As Button
    Friend WithEvents tlpKpi As TableLayoutPanel
    Friend WithEvents pnlKpi1 As Panel
    Friend WithEvents lblKpi1Jdl As Label
    Friend WithEvents lblKpi1Val As Label
    Friend WithEvents pnlKpi2 As Panel
    Friend WithEvents lblKpi2Jdl As Label
    Friend WithEvents lblKpi2Val As Label
    Friend WithEvents pnlKpi3 As Panel
    Friend WithEvents lblKpi3Jdl As Label
    Friend WithEvents lblKpi3Val As Label
    Friend WithEvents lblKpi3Sub As Label
    Friend WithEvents tlpUtama As TableLayoutPanel
    Friend WithEvents pnlTabelCard As Panel
    Friend WithEvents pnlToolbarTabel As Panel
    Friend WithEvents pnlCariWrap As Panel
    Friend WithEvents txtCariBahan As TextBox
    Friend WithEvents flpFilter As FlowLayoutPanel
    Friend WithEvents btnFilterSemua As Button
    Friend WithEvents btnFilterMenipis As Button
    Friend WithEvents btnFilterAman As Button
    Friend WithEvents lblUrutanInfo As Label
    Friend WithEvents dgvStok As DataGridView
    Friend WithEvents colBahan As DataGridViewTextBoxColumn
    Friend WithEvents colLevelStok As DataGridViewTextBoxColumn
    Friend WithEvents colSaldo As DataGridViewTextBoxColumn
    Friend WithEvents colMinStok As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colAksi As DataGridViewButtonColumn
    Friend WithEvents pnlDetailCard As Panel
    Friend WithEvents pnlDetailKonten As Panel

End Class