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
        btnFilterAman = New Button()
        btnFilterMenipis = New Button()
        btnFilterSemua = New Button()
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
        btnCatatPembelian = New Button()
        btnKoreksiStok = New Button()
        btnRiwayatStok = New Button()
        btnMasterBahan = New Button()
        lblSubjudul = New Label()
        lblJudul = New Label()
        lblBreadcrumb = New Label()
        pnlUtama.SuspendLayout()
        tlpUtama.SuspendLayout()
        pnlTabelCard.SuspendLayout()
        CType(dgvStok, ComponentModel.ISupportInitialize).BeginInit()
        pnlToolbarTabel.SuspendLayout()
        pnlCariWrap.SuspendLayout()
        pnlDetailCard.SuspendLayout()
        tlpKpi.SuspendLayout()
        pnlKpi1.SuspendLayout()
        pnlKpi2.SuspendLayout()
        pnlKpi3.SuspendLayout()
        pnlBannerMenipis.SuspendLayout()
        pnlHeader.SuspendLayout()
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
        pnlUtama.Margin = New Padding(4, 5, 4, 5)
        pnlUtama.Name = "pnlUtama"
        pnlUtama.Padding = New Padding(32, 25, 32, 31)
        pnlUtama.Size = New Size(1707, 1055)
        pnlUtama.TabIndex = 0
        ' 
        ' tlpUtama
        ' 
        tlpUtama.ColumnCount = 2
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 67F))
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33F))
        tlpUtama.Controls.Add(pnlTabelCard, 0, 0)
        tlpUtama.Controls.Add(pnlDetailCard, 1, 0)
        tlpUtama.Dock = DockStyle.Fill
        tlpUtama.Location = New Point(32, 376)
        tlpUtama.Margin = New Padding(4, 5, 4, 5)
        tlpUtama.Name = "tlpUtama"
        tlpUtama.RowCount = 1
        tlpUtama.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpUtama.Size = New Size(1643, 648)
        tlpUtama.TabIndex = 3
        ' 
        ' pnlTabelCard
        ' 
        pnlTabelCard.BackColor = Color.White
        pnlTabelCard.Controls.Add(dgvStok)
        pnlTabelCard.Controls.Add(pnlToolbarTabel)
        pnlTabelCard.Dock = DockStyle.Fill
        pnlTabelCard.Location = New Point(0, 0)
        pnlTabelCard.Margin = New Padding(0, 0, 13, 0)
        pnlTabelCard.Name = "pnlTabelCard"
        pnlTabelCard.Padding = New Padding(1, 2, 1, 2)
        pnlTabelCard.Size = New Size(1087, 648)
        pnlTabelCard.TabIndex = 0
        ' 
        ' dgvStok
        ' 
        dgvStok.BackgroundColor = Color.White
        dgvStok.BorderStyle = BorderStyle.None
        dgvStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStok.Columns.AddRange(New DataGridViewColumn() {colBahan, colLevelStok, colSaldo, colMinStok, colStatus, colAksi})
        dgvStok.Dock = DockStyle.Fill
        dgvStok.Location = New Point(1, 97)
        dgvStok.Margin = New Padding(4, 5, 4, 5)
        dgvStok.Name = "dgvStok"
        dgvStok.RowHeadersWidth = 51
        dgvStok.Size = New Size(1085, 549)
        dgvStok.TabIndex = 1
        ' 
        ' colBahan
        ' 
        colBahan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colBahan.FillWeight = 26F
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
        colLevelStok.Width = 190
        ' 
        ' colSaldo
        ' 
        colSaldo.HeaderText = "SALDO"
        colSaldo.MinimumWidth = 6
        colSaldo.Name = "colSaldo"
        colSaldo.ReadOnly = True
        colSaldo.SortMode = DataGridViewColumnSortMode.NotSortable
        colSaldo.Width = 95
        ' 
        ' colMinStok
        ' 
        colMinStok.HeaderText = "MIN."
        colMinStok.MinimumWidth = 6
        colMinStok.Name = "colMinStok"
        colMinStok.ReadOnly = True
        colMinStok.SortMode = DataGridViewColumnSortMode.NotSortable
        colMinStok.Width = 85
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "STATUS"
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        colStatus.Width = 105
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
        colAksi.Width = 112
        ' 
        ' pnlToolbarTabel
        ' 
        pnlToolbarTabel.BackColor = Color.White
        pnlToolbarTabel.Controls.Add(lblUrutanInfo)
        pnlToolbarTabel.Controls.Add(btnFilterAman)
        pnlToolbarTabel.Controls.Add(btnFilterMenipis)
        pnlToolbarTabel.Controls.Add(btnFilterSemua)
        pnlToolbarTabel.Controls.Add(pnlCariWrap)
        pnlToolbarTabel.Dock = DockStyle.Top
        pnlToolbarTabel.Location = New Point(1, 2)
        pnlToolbarTabel.Margin = New Padding(4, 5, 4, 5)
        pnlToolbarTabel.Name = "pnlToolbarTabel"
        pnlToolbarTabel.Padding = New Padding(21, 22, 21, 18)
        pnlToolbarTabel.Size = New Size(1085, 95)
        pnlToolbarTabel.TabIndex = 0
        ' 
        ' lblUrutanInfo
        ' 
        lblUrutanInfo.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblUrutanInfo.AutoSize = True
        lblUrutanInfo.Font = New Font("Segoe UI", 7.75F)
        lblUrutanInfo.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblUrutanInfo.Location = New Point(873, 37)
        lblUrutanInfo.Margin = New Padding(4, 0, 4, 0)
        lblUrutanInfo.Name = "lblUrutanInfo"
        lblUrutanInfo.Size = New Size(184, 17)
        lblUrutanInfo.TabIndex = 4
        lblUrutanInfo.Text = "Diurutkan: paling menipis dulu"
        ' 
        ' btnFilterAman
        ' 
        btnFilterAman.BackColor = Color.White
        btnFilterAman.Cursor = Cursors.Hand
        btnFilterAman.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnFilterAman.FlatStyle = FlatStyle.Flat
        btnFilterAman.Font = New Font("Segoe UI", 8F, FontStyle.Bold)
        btnFilterAman.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterAman.Location = New Point(549, 25)
        btnFilterAman.Margin = New Padding(4, 5, 4, 5)
        btnFilterAman.Name = "btnFilterAman"
        btnFilterAman.Size = New Size(101, 46)
        btnFilterAman.TabIndex = 3
        btnFilterAman.Text = "Aman 0"
        btnFilterAman.UseVisualStyleBackColor = False
        ' 
        ' btnFilterMenipis
        ' 
        btnFilterMenipis.BackColor = Color.White
        btnFilterMenipis.Cursor = Cursors.Hand
        btnFilterMenipis.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnFilterMenipis.FlatStyle = FlatStyle.Flat
        btnFilterMenipis.Font = New Font("Segoe UI", 8F, FontStyle.Bold)
        btnFilterMenipis.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterMenipis.Location = New Point(427, 25)
        btnFilterMenipis.Margin = New Padding(4, 5, 4, 5)
        btnFilterMenipis.Name = "btnFilterMenipis"
        btnFilterMenipis.Size = New Size(115, 46)
        btnFilterMenipis.TabIndex = 2
        btnFilterMenipis.Text = "Menipis 0"
        btnFilterMenipis.UseVisualStyleBackColor = False
        ' 
        ' btnFilterSemua
        ' 
        btnFilterSemua.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        btnFilterSemua.Cursor = Cursors.Hand
        btnFilterSemua.FlatAppearance.BorderSize = 0
        btnFilterSemua.FlatStyle = FlatStyle.Flat
        btnFilterSemua.Font = New Font("Segoe UI", 8F, FontStyle.Bold)
        btnFilterSemua.ForeColor = Color.White
        btnFilterSemua.Location = New Point(317, 25)
        btnFilterSemua.Margin = New Padding(4, 5, 4, 5)
        btnFilterSemua.Name = "btnFilterSemua"
        btnFilterSemua.Size = New Size(101, 46)
        btnFilterSemua.TabIndex = 1
        btnFilterSemua.Text = "Semua 0"
        btnFilterSemua.UseVisualStyleBackColor = False
        ' 
        ' pnlCariWrap
        ' 
        pnlCariWrap.BackColor = Color.White
        pnlCariWrap.Controls.Add(txtCariBahan)
        pnlCariWrap.Location = New Point(21, 22)
        pnlCariWrap.Margin = New Padding(4, 5, 4, 5)
        pnlCariWrap.Name = "pnlCariWrap"
        pnlCariWrap.Padding = New Padding(40, 11, 13, 11)
        pnlCariWrap.Size = New Size(287, 52)
        pnlCariWrap.TabIndex = 0
        ' 
        ' txtCariBahan
        ' 
        txtCariBahan.BorderStyle = BorderStyle.None
        txtCariBahan.Dock = DockStyle.Fill
        txtCariBahan.Font = New Font("Segoe UI", 8.75F)
        txtCariBahan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtCariBahan.Location = New Point(40, 11)
        txtCariBahan.Margin = New Padding(4, 5, 4, 5)
        txtCariBahan.Name = "txtCariBahan"
        txtCariBahan.Size = New Size(234, 20)
        txtCariBahan.TabIndex = 0
        ' 
        ' pnlDetailCard
        ' 
        pnlDetailCard.BackColor = Color.White
        pnlDetailCard.Controls.Add(pnlDetailKonten)
        pnlDetailCard.Dock = DockStyle.Fill
        pnlDetailCard.Location = New Point(1113, 0)
        pnlDetailCard.Margin = New Padding(13, 0, 0, 0)
        pnlDetailCard.Name = "pnlDetailCard"
        pnlDetailCard.Padding = New Padding(27, 28, 27, 28)
        pnlDetailCard.Size = New Size(530, 648)
        pnlDetailCard.TabIndex = 1
        ' 
        ' pnlDetailKonten
        ' 
        pnlDetailKonten.BackColor = Color.White
        pnlDetailKonten.Dock = DockStyle.Fill
        pnlDetailKonten.Location = New Point(27, 28)
        pnlDetailKonten.Margin = New Padding(4, 5, 4, 5)
        pnlDetailKonten.Name = "pnlDetailKonten"
        pnlDetailKonten.Size = New Size(476, 592)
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
        tlpKpi.Location = New Point(32, 219)
        tlpKpi.Margin = New Padding(4, 5, 4, 5)
        tlpKpi.Name = "tlpKpi"
        tlpKpi.RowCount = 1
        tlpKpi.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKpi.Size = New Size(1643, 157)
        tlpKpi.TabIndex = 2
        ' 
        ' pnlKpi1
        ' 
        pnlKpi1.BackColor = Color.White
        pnlKpi1.Controls.Add(lblKpi1Val)
        pnlKpi1.Controls.Add(lblKpi1Jdl)
        pnlKpi1.Dock = DockStyle.Fill
        pnlKpi1.Location = New Point(0, 6)
        pnlKpi1.Margin = New Padding(0, 6, 11, 18)
        pnlKpi1.Name = "pnlKpi1"
        pnlKpi1.Padding = New Padding(24, 22, 24, 22)
        pnlKpi1.Size = New Size(536, 133)
        pnlKpi1.TabIndex = 0
        ' 
        ' lblKpi1Val
        ' 
        lblKpi1Val.AutoSize = True
        lblKpi1Val.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblKpi1Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi1Val.Location = New Point(24, 55)
        lblKpi1Val.Margin = New Padding(4, 0, 4, 0)
        lblKpi1Val.Name = "lblKpi1Val"
        lblKpi1Val.Size = New Size(35, 41)
        lblKpi1Val.TabIndex = 1
        lblKpi1Val.Text = "0"
        ' 
        ' lblKpi1Jdl
        ' 
        lblKpi1Jdl.AutoSize = True
        lblKpi1Jdl.Font = New Font("Segoe UI", 8.25F)
        lblKpi1Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi1Jdl.Location = New Point(24, 22)
        lblKpi1Jdl.Margin = New Padding(4, 0, 4, 0)
        lblKpi1Jdl.Name = "lblKpi1Jdl"
        lblKpi1Jdl.Size = New Size(77, 19)
        lblKpi1Jdl.TabIndex = 0
        lblKpi1Jdl.Text = "Bahan aktif"
        ' 
        ' pnlKpi2
        ' 
        pnlKpi2.BackColor = Color.White
        pnlKpi2.Controls.Add(lblKpi2Val)
        pnlKpi2.Controls.Add(lblKpi2Jdl)
        pnlKpi2.Dock = DockStyle.Fill
        pnlKpi2.Location = New Point(552, 6)
        pnlKpi2.Margin = New Padding(5, 6, 5, 18)
        pnlKpi2.Name = "pnlKpi2"
        pnlKpi2.Padding = New Padding(24, 22, 24, 22)
        pnlKpi2.Size = New Size(537, 133)
        pnlKpi2.TabIndex = 1
        ' 
        ' lblKpi2Val
        ' 
        lblKpi2Val.AutoSize = True
        lblKpi2Val.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblKpi2Val.ForeColor = Color.FromArgb(CByte(180), CByte(83), CByte(9))
        lblKpi2Val.Location = New Point(24, 55)
        lblKpi2Val.Margin = New Padding(4, 0, 4, 0)
        lblKpi2Val.Name = "lblKpi2Val"
        lblKpi2Val.Size = New Size(35, 41)
        lblKpi2Val.TabIndex = 1
        lblKpi2Val.Text = "0"
        ' 
        ' lblKpi2Jdl
        ' 
        lblKpi2Jdl.AutoSize = True
        lblKpi2Jdl.Font = New Font("Segoe UI", 8.25F)
        lblKpi2Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi2Jdl.Location = New Point(24, 22)
        lblKpi2Jdl.Margin = New Padding(4, 0, 4, 0)
        lblKpi2Jdl.Name = "lblKpi2Jdl"
        lblKpi2Jdl.Size = New Size(87, 19)
        lblKpi2Jdl.TabIndex = 0
        lblKpi2Jdl.Text = "Perlu restock"
        ' 
        ' pnlKpi3
        ' 
        pnlKpi3.BackColor = Color.White
        pnlKpi3.Controls.Add(lblKpi3Sub)
        pnlKpi3.Controls.Add(lblKpi3Val)
        pnlKpi3.Controls.Add(lblKpi3Jdl)
        pnlKpi3.Dock = DockStyle.Fill
        pnlKpi3.Location = New Point(1105, 6)
        pnlKpi3.Margin = New Padding(11, 6, 0, 18)
        pnlKpi3.Name = "pnlKpi3"
        pnlKpi3.Padding = New Padding(24, 22, 24, 22)
        pnlKpi3.Size = New Size(538, 133)
        pnlKpi3.TabIndex = 2
        ' 
        ' lblKpi3Sub
        ' 
        lblKpi3Sub.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblKpi3Sub.AutoSize = True
        lblKpi3Sub.Font = New Font("Segoe UI", 7.75F)
        lblKpi3Sub.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblKpi3Sub.Location = New Point(431, 23)
        lblKpi3Sub.Margin = New Padding(4, 0, 4, 0)
        lblKpi3Sub.Name = "lblKpi3Sub"
        lblKpi3Sub.Size = New Size(70, 17)
        lblKpi3Sub.TabIndex = 2
        lblKpi3Sub.Text = "0 transaksi"
        ' 
        ' lblKpi3Val
        ' 
        lblKpi3Val.AutoSize = True
        lblKpi3Val.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblKpi3Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi3Val.Location = New Point(24, 55)
        lblKpi3Val.Margin = New Padding(4, 0, 4, 0)
        lblKpi3Val.Name = "lblKpi3Val"
        lblKpi3Val.Size = New Size(82, 41)
        lblKpi3Val.TabIndex = 1
        lblKpi3Val.Text = "Rp 0"
        ' 
        ' lblKpi3Jdl
        ' 
        lblKpi3Jdl.AutoSize = True
        lblKpi3Jdl.Font = New Font("Segoe UI", 8.25F)
        lblKpi3Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi3Jdl.Location = New Point(24, 22)
        lblKpi3Jdl.Margin = New Padding(4, 0, 4, 0)
        lblKpi3Jdl.Name = "lblKpi3Jdl"
        lblKpi3Jdl.Size = New Size(173, 19)
        lblKpi3Jdl.TabIndex = 0
        lblKpi3Jdl.Text = "Total pembelian November"
        ' 
        ' pnlBannerMenipis
        ' 
        pnlBannerMenipis.BackColor = Color.FromArgb(CByte(255), CByte(251), CByte(235))
        pnlBannerMenipis.Controls.Add(btnBannerAksi)
        pnlBannerMenipis.Controls.Add(lblBannerTeks)
        pnlBannerMenipis.Dock = DockStyle.Top
        pnlBannerMenipis.Location = New Point(32, 145)
        pnlBannerMenipis.Margin = New Padding(0, 0, 0, 18)
        pnlBannerMenipis.Name = "pnlBannerMenipis"
        pnlBannerMenipis.Padding = New Padding(21, 15, 21, 15)
        pnlBannerMenipis.Size = New Size(1643, 74)
        pnlBannerMenipis.TabIndex = 1
        ' 
        ' btnBannerAksi
        ' 
        btnBannerAksi.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBannerAksi.BackColor = Color.White
        btnBannerAksi.Cursor = Cursors.Hand
        btnBannerAksi.FlatAppearance.BorderColor = Color.FromArgb(CByte(252), CByte(211), CByte(77))
        btnBannerAksi.FlatStyle = FlatStyle.Flat
        btnBannerAksi.Font = New Font("Segoe UI", 8F, FontStyle.Bold)
        btnBannerAksi.ForeColor = Color.FromArgb(CByte(120), CByte(53), CByte(15))
        btnBannerAksi.Location = New Point(1389, 14)
        btnBannerAksi.Margin = New Padding(4, 5, 4, 5)
        btnBannerAksi.Name = "btnBannerAksi"
        btnBannerAksi.Size = New Size(229, 43)
        btnBannerAksi.TabIndex = 1
        btnBannerAksi.Text = "Tampilkan yang menipis"
        btnBannerAksi.UseVisualStyleBackColor = False
        ' 
        ' lblBannerTeks
        ' 
        lblBannerTeks.AutoSize = True
        lblBannerTeks.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblBannerTeks.ForeColor = Color.FromArgb(CByte(120), CByte(53), CByte(15))
        lblBannerTeks.Location = New Point(24, 23)
        lblBannerTeks.Margin = New Padding(4, 0, 4, 0)
        lblBannerTeks.Name = "lblBannerTeks"
        lblBannerTeks.Size = New Size(341, 20)
        lblBannerTeks.TabIndex = 0
        lblBannerTeks.Text = "Bahan di bawah batas minimum sedang dicek..."
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Transparent
        pnlHeader.Controls.Add(btnCatatPembelian)
        pnlHeader.Controls.Add(btnKoreksiStok)
        pnlHeader.Controls.Add(btnRiwayatStok)
        pnlHeader.Controls.Add(btnMasterBahan)
        pnlHeader.Controls.Add(lblSubjudul)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Controls.Add(lblBreadcrumb)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(32, 25)
        pnlHeader.Margin = New Padding(4, 5, 4, 5)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1643, 120)
        pnlHeader.TabIndex = 0
        ' 
        ' btnCatatPembelian
        ' 
        btnCatatPembelian.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCatatPembelian.BackColor = Color.FromArgb(CByte(14), CByte(107), CByte(134))
        btnCatatPembelian.Cursor = Cursors.Hand
        btnCatatPembelian.FlatAppearance.BorderSize = 0
        btnCatatPembelian.FlatStyle = FlatStyle.Flat
        btnCatatPembelian.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnCatatPembelian.ForeColor = Color.White
        btnCatatPembelian.Location = New Point(1504, 40)
        btnCatatPembelian.Margin = New Padding(4, 5, 4, 5)
        btnCatatPembelian.Name = "btnCatatPembelian"
        btnCatatPembelian.Size = New Size(139, 55)
        btnCatatPembelian.TabIndex = 6
        btnCatatPembelian.Text = "+ Beli stok"
        btnCatatPembelian.UseVisualStyleBackColor = False
        ' 
        ' btnKoreksiStok
        ' 
        btnKoreksiStok.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKoreksiStok.BackColor = Color.White
        btnKoreksiStok.Cursor = Cursors.Hand
        btnKoreksiStok.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnKoreksiStok.FlatStyle = FlatStyle.Flat
        btnKoreksiStok.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnKoreksiStok.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnKoreksiStok.Location = New Point(1344, 40)
        btnKoreksiStok.Margin = New Padding(4, 5, 4, 5)
        btnKoreksiStok.Name = "btnKoreksiStok"
        btnKoreksiStok.Size = New Size(149, 55)
        btnKoreksiStok.TabIndex = 5
        btnKoreksiStok.Text = "Koreksi stok"
        btnKoreksiStok.UseVisualStyleBackColor = False
        ' 
        ' btnRiwayatStok
        ' 
        btnRiwayatStok.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRiwayatStok.BackColor = Color.White
        btnRiwayatStok.Cursor = Cursors.Hand
        btnRiwayatStok.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnRiwayatStok.FlatStyle = FlatStyle.Flat
        btnRiwayatStok.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnRiwayatStok.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnRiwayatStok.Location = New Point(1179, 40)
        btnRiwayatStok.Margin = New Padding(4, 5, 4, 5)
        btnRiwayatStok.Name = "btnRiwayatStok"
        btnRiwayatStok.Size = New Size(155, 55)
        btnRiwayatStok.TabIndex = 4
        btnRiwayatStok.Text = "Riwayat stok"
        btnRiwayatStok.UseVisualStyleBackColor = False
        ' 
        ' btnMasterBahan
        ' 
        btnMasterBahan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnMasterBahan.BackColor = Color.White
        btnMasterBahan.Cursor = Cursors.Hand
        btnMasterBahan.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnMasterBahan.FlatStyle = FlatStyle.Flat
        btnMasterBahan.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnMasterBahan.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnMasterBahan.Location = New Point(1003, 40)
        btnMasterBahan.Margin = New Padding(4, 5, 4, 5)
        btnMasterBahan.Name = "btnMasterBahan"
        btnMasterBahan.Size = New Size(165, 55)
        btnMasterBahan.TabIndex = 3
        btnMasterBahan.Text = "+ Master bahan"
        btnMasterBahan.UseVisualStyleBackColor = False
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 9F)
        lblSubjudul.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudul.Location = New Point(1, 80)
        lblSubjudul.Margin = New Padding(4, 0, 4, 0)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(413, 20)
        lblSubjudul.TabIndex = 2
        lblSubjudul.Text = "Pantau saldo bahan, catat pembelian, dan koreksi selisih stok."
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudul.Location = New Point(0, 31)
        lblJudul.Margin = New Padding(4, 0, 4, 0)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(166, 38)
        lblJudul.TabIndex = 1
        lblJudul.Text = "Stok Bahan"
        ' 
        ' lblBreadcrumb
        ' 
        lblBreadcrumb.AutoSize = True
        lblBreadcrumb.Font = New Font("Segoe UI", 8.25F)
        lblBreadcrumb.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblBreadcrumb.Location = New Point(0, 0)
        lblBreadcrumb.Margin = New Padding(4, 0, 4, 0)
        lblBreadcrumb.Name = "lblBreadcrumb"
        lblBreadcrumb.Size = New Size(107, 19)
        lblBreadcrumb.TabIndex = 0
        lblBreadcrumb.Text = "Beranda  /  Stok"
        ' 
        ' StokAdmin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1707, 1055)
        Controls.Add(pnlUtama)
        Margin = New Padding(4, 5, 4, 5)
        Name = "StokAdmin"
        Text = "Stok Bahan — Laundry Admin"
        pnlUtama.ResumeLayout(False)
        tlpUtama.ResumeLayout(False)
        pnlTabelCard.ResumeLayout(False)
        CType(dgvStok, ComponentModel.ISupportInitialize).EndInit()
        pnlToolbarTabel.ResumeLayout(False)
        pnlToolbarTabel.PerformLayout()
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
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlUtama As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblBreadcrumb As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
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