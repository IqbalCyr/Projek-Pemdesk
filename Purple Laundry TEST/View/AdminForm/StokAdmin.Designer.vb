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
<<<<<<< Updated upstream
        pnlUtama.Margin = New Padding(4, 4, 4, 4)
        pnlUtama.Name = "pnlUtama"
        pnlUtama.Padding = New Padding(28, 19, 28, 23)
        pnlUtama.Size = New Size(1404, 661)
=======
        pnlUtama.Name = "pnlUtama"
        pnlUtama.Padding = New Padding(24, 18, 24, 20)
        pnlUtama.Size = New Size(1605, 881)
>>>>>>> Stashed changes
        pnlUtama.TabIndex = 0
        ' 
        ' tlpUtama
        ' 
        tlpUtama.ColumnCount = 2
<<<<<<< Updated upstream
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 67.0F))
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.0F))
        tlpUtama.Controls.Add(pnlTabelCard, 0, 0)
        tlpUtama.Controls.Add(pnlDetailCard, 1, 0)
        tlpUtama.Dock = DockStyle.Fill
        tlpUtama.Location = New Point(28, 283)
        tlpUtama.Margin = New Padding(4, 4, 4, 4)
        tlpUtama.Name = "tlpUtama"
        tlpUtama.RowCount = 1
        tlpUtama.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpUtama.Size = New Size(1643, 648)
=======
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 67.0F))
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.0F))
        tlpUtama.Controls.Add(pnlTabelCard, 0, 0)
        tlpUtama.Controls.Add(pnlDetailCard, 1, 0)
        tlpUtama.Dock = DockStyle.Fill
        tlpUtama.Location = New Point(24, 296)
        tlpUtama.Name = "tlpUtama"
        tlpUtama.RowCount = 1
        tlpUtama.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpUtama.Size = New Size(1557, 565)
>>>>>>> Stashed changes
        tlpUtama.TabIndex = 3
        ' 
        ' pnlTabelCard
        ' 
        pnlTabelCard.BackColor = Color.White
        pnlTabelCard.Controls.Add(dgvStok)
        pnlTabelCard.Controls.Add(pnlToolbarTabel)
        pnlTabelCard.Dock = DockStyle.Fill
        pnlTabelCard.Location = New Point(0, 0)
<<<<<<< Updated upstream
        pnlTabelCard.Margin = New Padding(0, 0, 11, 0)
        pnlTabelCard.Name = "pnlTabelCard"
        pnlTabelCard.Padding = New Padding(1, 2, 1, 2)
        pnlTabelCard.Size = New Size(892, 355)
=======
        pnlTabelCard.Margin = New Padding(0, 0, 10, 0)
        pnlTabelCard.Name = "pnlTabelCard"
        pnlTabelCard.Padding = New Padding(12)
        pnlTabelCard.Size = New Size(1033, 565)
>>>>>>> Stashed changes
        pnlTabelCard.TabIndex = 0
        ' 
        ' dgvStok
        ' 
<<<<<<< Updated upstream
        dgvStok.BackgroundColor = Color.White
        dgvStok.BorderStyle = BorderStyle.None
        dgvStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStok.Columns.AddRange(New DataGridViewColumn() {colBahan, colLevelStok, colSaldo, colMinStok, colStatus, colAksi})
        dgvStok.Dock = DockStyle.Fill
        dgvStok.Location = New Point(1, 73)
        dgvStok.Margin = New Padding(4, 4, 4, 4)
        dgvStok.Name = "dgvStok"
        dgvStok.RowHeadersWidth = 51
        dgvStok.Size = New Size(890, 280)
        dgvStok.TabIndex = 1
=======
        dgvStok.ColumnHeadersHeight = 29
        dgvStok.Columns.AddRange(New DataGridViewColumn() {colBahan, colLevelStok, colSaldo, colMinStok, colStatus, colAksi})
        dgvStok.Dock = DockStyle.Fill
        dgvStok.Location = New Point(12, 58)
        dgvStok.Name = "dgvStok"
        dgvStok.RowHeadersWidth = 51
        dgvStok.Size = New Size(1009, 495)
        dgvStok.TabIndex = 0
>>>>>>> Stashed changes
        ' 
        ' colBahan
        ' 
        colBahan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
<<<<<<< Updated upstream
        colBahan.FillWeight = 26.0F
        colBahan.HeaderText = "BAHAN"
        colBahan.MinimumWidth = 6
=======
        colBahan.FillWeight = 28.0F
        colBahan.HeaderText = "BAHAN"
        colBahan.MinimumWidth = 100
>>>>>>> Stashed changes
        colBahan.Name = "colBahan"
        colBahan.ReadOnly = True
        colBahan.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colLevelStok
        ' 
        colLevelStok.HeaderText = "LEVEL STOK (GARIS = BATAS MIN.)"
<<<<<<< Updated upstream
        colLevelStok.MinimumWidth = 6
=======
        colLevelStok.MinimumWidth = 120
>>>>>>> Stashed changes
        colLevelStok.Name = "colLevelStok"
        colLevelStok.ReadOnly = True
        colLevelStok.SortMode = DataGridViewColumnSortMode.NotSortable
        colLevelStok.Width = 190
        ' 
        ' colSaldo
        ' 
        colSaldo.HeaderText = "SALDO"
<<<<<<< Updated upstream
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
=======
        colSaldo.MinimumWidth = 70
        colSaldo.Name = "colSaldo"
        colSaldo.ReadOnly = True
        colSaldo.Width = 125
        ' 
        ' colMinStok
        ' 
        colMinStok.HeaderText = "MIN. STOK"
        colMinStok.MinimumWidth = 70
        colMinStok.Name = "colMinStok"
        colMinStok.ReadOnly = True
        colMinStok.Width = 125
>>>>>>> Stashed changes
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "STATUS"
<<<<<<< Updated upstream
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable
=======
        colStatus.MinimumWidth = 70
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
>>>>>>> Stashed changes
        colStatus.Width = 105
        ' 
        ' colAksi
        ' 
<<<<<<< Updated upstream
        colAksi.FlatStyle = FlatStyle.Flat
        colAksi.HeaderText = "AKSI"
        colAksi.MinimumWidth = 6
        colAksi.Name = "colAksi"
        colAksi.ReadOnly = True
        colAksi.Text = "Tambah stok"
        colAksi.UseColumnTextForButtonValue = True
        colAksi.Width = 112
=======
        colAksi.HeaderText = "AKSI"
        colAksi.MinimumWidth = 70
        colAksi.Name = "colAksi"
        colAksi.Width = 125
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
        pnlToolbarTabel.Location = New Point(1, 2)
        pnlToolbarTabel.Margin = New Padding(4, 4, 4, 4)
        pnlToolbarTabel.Name = "pnlToolbarTabel"
        pnlToolbarTabel.Padding = New Padding(18, 16, 18, 14)
        pnlToolbarTabel.Size = New Size(890, 71)
        pnlToolbarTabel.TabIndex = 0
=======
        pnlToolbarTabel.Location = New Point(12, 12)
        pnlToolbarTabel.Name = "pnlToolbarTabel"
        pnlToolbarTabel.Padding = New Padding(0, 0, 0, 10)
        pnlToolbarTabel.Size = New Size(1009, 46)
        pnlToolbarTabel.TabIndex = 1
>>>>>>> Stashed changes
        ' 
        ' lblUrutanInfo
        ' 
        lblUrutanInfo.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblUrutanInfo.AutoSize = True
<<<<<<< Updated upstream
        lblUrutanInfo.Font = New Font("Segoe UI", 7.75F)
        lblUrutanInfo.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblUrutanInfo.Location = New Point(873, 37)
        lblUrutanInfo.Margin = New Padding(4, 0, 4, 0)
        lblUrutanInfo.Name = "lblUrutanInfo"
        lblUrutanInfo.Size = New Size(168, 13)
        lblUrutanInfo.TabIndex = 4
=======
        lblUrutanInfo.Font = New Font("Segoe UI", 8.0F)
        lblUrutanInfo.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblUrutanInfo.Location = New Point(809, 10)
        lblUrutanInfo.Name = "lblUrutanInfo"
        lblUrutanInfo.Size = New Size(196, 19)
        lblUrutanInfo.TabIndex = 0
>>>>>>> Stashed changes
        lblUrutanInfo.Text = "Diurutkan: paling menipis dulu"
        ' 
        ' btnFilterAman
        ' 
        btnFilterAman.BackColor = Color.White
        btnFilterAman.Cursor = Cursors.Hand
        btnFilterAman.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnFilterAman.FlatStyle = FlatStyle.Flat
<<<<<<< Updated upstream
        btnFilterAman.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        btnFilterAman.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterAman.Location = New Point(549, 25)
        btnFilterAman.Margin = New Padding(4, 5, 4, 5)
        btnFilterAman.Name = "btnFilterAman"
        btnFilterAman.Size = New Size(88, 34)
        btnFilterAman.TabIndex = 3
=======
        btnFilterAman.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnFilterAman.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterAman.Location = New Point(474, 0)
        btnFilterAman.Name = "btnFilterAman"
        btnFilterAman.Size = New Size(96, 36)
        btnFilterAman.TabIndex = 1
>>>>>>> Stashed changes
        btnFilterAman.Text = "Aman 0"
        btnFilterAman.UseVisualStyleBackColor = False
        ' 
        ' btnFilterMenipis
        ' 
        btnFilterMenipis.BackColor = Color.White
        btnFilterMenipis.Cursor = Cursors.Hand
        btnFilterMenipis.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnFilterMenipis.FlatStyle = FlatStyle.Flat
<<<<<<< Updated upstream
        btnFilterMenipis.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        btnFilterMenipis.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterMenipis.Location = New Point(427, 25)
        btnFilterMenipis.Margin = New Padding(4, 5, 4, 5)
        btnFilterMenipis.Name = "btnFilterMenipis"
        btnFilterMenipis.Size = New Size(101, 34)
=======
        btnFilterMenipis.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnFilterMenipis.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnFilterMenipis.Location = New Point(356, 0)
        btnFilterMenipis.Name = "btnFilterMenipis"
        btnFilterMenipis.Size = New Size(110, 36)
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
        btnFilterSemua.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        btnFilterSemua.ForeColor = Color.White
        btnFilterSemua.Location = New Point(277, 19)
        btnFilterSemua.Margin = New Padding(4, 4, 4, 4)
        btnFilterSemua.Name = "btnFilterSemua"
        btnFilterSemua.Size = New Size(88, 34)
        btnFilterSemua.TabIndex = 1
=======
        btnFilterSemua.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnFilterSemua.ForeColor = Color.White
        btnFilterSemua.Location = New Point(252, 0)
        btnFilterSemua.Name = "btnFilterSemua"
        btnFilterSemua.Size = New Size(96, 36)
        btnFilterSemua.TabIndex = 3
>>>>>>> Stashed changes
        btnFilterSemua.Text = "Semua 0"
        btnFilterSemua.UseVisualStyleBackColor = False
        ' 
        ' pnlCariWrap
        ' 
<<<<<<< Updated upstream
        pnlCariWrap.BackColor = Color.White
        pnlCariWrap.Controls.Add(txtCariBahan)
        pnlCariWrap.Location = New Point(18, 16)
        pnlCariWrap.Margin = New Padding(4, 4, 4, 4)
        pnlCariWrap.Name = "pnlCariWrap"
        pnlCariWrap.Padding = New Padding(35, 8, 11, 8)
        pnlCariWrap.Size = New Size(251, 39)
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
        txtCariBahan.Size = New Size(205, 16)
=======
        pnlCariWrap.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlCariWrap.Controls.Add(txtCariBahan)
        pnlCariWrap.Dock = DockStyle.Left
        pnlCariWrap.Location = New Point(0, 0)
        pnlCariWrap.Name = "pnlCariWrap"
        pnlCariWrap.Padding = New Padding(10, 7, 10, 7)
        pnlCariWrap.Size = New Size(240, 36)
        pnlCariWrap.TabIndex = 4
        ' 
        ' txtCariBahan
        ' 
        txtCariBahan.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtCariBahan.BorderStyle = BorderStyle.None
        txtCariBahan.Dock = DockStyle.Fill
        txtCariBahan.Font = New Font("Segoe UI", 9.0F)
        txtCariBahan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtCariBahan.Location = New Point(10, 7)
        txtCariBahan.Name = "txtCariBahan"
        txtCariBahan.Size = New Size(220, 20)
>>>>>>> Stashed changes
        txtCariBahan.TabIndex = 0
        ' 
        ' pnlDetailCard
        ' 
        pnlDetailCard.BackColor = Color.White
        pnlDetailCard.Controls.Add(pnlDetailKonten)
        pnlDetailCard.Dock = DockStyle.Fill
<<<<<<< Updated upstream
        pnlDetailCard.Location = New Point(914, 0)
        pnlDetailCard.Margin = New Padding(11, 0, 0, 0)
        pnlDetailCard.Name = "pnlDetailCard"
        pnlDetailCard.Padding = New Padding(24, 21, 24, 21)
        pnlDetailCard.Size = New Size(434, 355)
=======
        pnlDetailCard.Location = New Point(1053, 0)
        pnlDetailCard.Margin = New Padding(10, 0, 0, 0)
        pnlDetailCard.Name = "pnlDetailCard"
        pnlDetailCard.Padding = New Padding(20)
        pnlDetailCard.Size = New Size(504, 565)
>>>>>>> Stashed changes
        pnlDetailCard.TabIndex = 1
        ' 
        ' pnlDetailKonten
        ' 
        pnlDetailKonten.BackColor = Color.White
        pnlDetailKonten.Dock = DockStyle.Fill
<<<<<<< Updated upstream
        pnlDetailKonten.Location = New Point(24, 21)
        pnlDetailKonten.Margin = New Padding(4, 4, 4, 4)
        pnlDetailKonten.Name = "pnlDetailKonten"
        pnlDetailKonten.Size = New Size(386, 313)
=======
        pnlDetailKonten.Location = New Point(20, 20)
        pnlDetailKonten.Name = "pnlDetailKonten"
        pnlDetailKonten.Size = New Size(464, 525)
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
        tlpKpi.Location = New Point(28, 165)
        tlpKpi.Margin = New Padding(4, 4, 4, 4)
        tlpKpi.Name = "tlpKpi"
        tlpKpi.RowCount = 1
        tlpKpi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKpi.Size = New Size(1643, 157)
=======
        tlpKpi.Location = New Point(24, 160)
        tlpKpi.Name = "tlpKpi"
        tlpKpi.Padding = New Padding(0, 6, 0, 14)
        tlpKpi.RowCount = 1
        tlpKpi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKpi.Size = New Size(1557, 136)
>>>>>>> Stashed changes
        tlpKpi.TabIndex = 2
        ' 
        ' pnlKpi1
        ' 
        pnlKpi1.BackColor = Color.White
        pnlKpi1.Controls.Add(lblKpi1Val)
        pnlKpi1.Controls.Add(lblKpi1Jdl)
        pnlKpi1.Dock = DockStyle.Fill
<<<<<<< Updated upstream
        pnlKpi1.Location = New Point(0, 4)
        pnlKpi1.Margin = New Padding(0, 4, 10, 14)
        pnlKpi1.Name = "pnlKpi1"
        pnlKpi1.Padding = New Padding(21, 16, 21, 16)
        pnlKpi1.Size = New Size(439, 100)
        pnlKpi1.TabIndex = 0
        ' 
        ' lblKpi1Val
        ' 
        lblKpi1Val.AutoSize = True
        lblKpi1Val.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblKpi1Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi1Val.Location = New Point(24, 55)
        lblKpi1Val.Margin = New Padding(4, 0, 4, 0)
        lblKpi1Val.Name = "lblKpi1Val"
        lblKpi1Val.Size = New Size(28, 32)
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
        lblKpi1Jdl.Size = New Size(66, 13)
        lblKpi1Jdl.TabIndex = 0
        lblKpi1Jdl.Text = "Bahan aktif"
        ' 
=======
        pnlKpi1.Location = New Point(0, 6)
        pnlKpi1.Margin = New Padding(0, 0, 8, 0)
        pnlKpi1.Name = "pnlKpi1"
        pnlKpi1.Padding = New Padding(20, 14, 20, 14)
        pnlKpi1.Size = New Size(511, 116)
        pnlKpi1.TabIndex = 0
        ' 
        ' lblKpi1Val
        ' 
        lblKpi1Val.AutoSize = True
        lblKpi1Val.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblKpi1Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi1Val.Location = New Point(20, 40)
        lblKpi1Val.Name = "lblKpi1Val"
        lblKpi1Val.Size = New Size(33, 38)
        lblKpi1Val.TabIndex = 0
        lblKpi1Val.Text = "0"
        ' 
        ' lblKpi1Jdl
        ' 
        lblKpi1Jdl.AutoSize = True
        lblKpi1Jdl.Font = New Font("Segoe UI", 8.5F)
        lblKpi1Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi1Jdl.Location = New Point(20, 14)
        lblKpi1Jdl.Name = "lblKpi1Jdl"
        lblKpi1Jdl.Size = New Size(83, 20)
        lblKpi1Jdl.TabIndex = 1
        lblKpi1Jdl.Text = "Bahan aktif"
        ' 
>>>>>>> Stashed changes
        ' pnlKpi2
        ' 
        pnlKpi2.BackColor = Color.White
        pnlKpi2.Controls.Add(lblKpi2Val)
        pnlKpi2.Controls.Add(lblKpi2Jdl)
        pnlKpi2.Dock = DockStyle.Fill
<<<<<<< Updated upstream
        pnlKpi2.Location = New Point(453, 4)
        pnlKpi2.Margin = New Padding(4, 4, 4, 14)
        pnlKpi2.Name = "pnlKpi2"
        pnlKpi2.Padding = New Padding(21, 16, 21, 16)
        pnlKpi2.Size = New Size(441, 100)
        pnlKpi2.TabIndex = 1
        ' 
        ' lblKpi2Val
        ' 
        lblKpi2Val.AutoSize = True
        lblKpi2Val.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblKpi2Val.ForeColor = Color.FromArgb(CByte(180), CByte(83), CByte(9))
        lblKpi2Val.Location = New Point(24, 55)
        lblKpi2Val.Margin = New Padding(4, 0, 4, 0)
        lblKpi2Val.Name = "lblKpi2Val"
        lblKpi2Val.Size = New Size(28, 32)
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
        lblKpi2Jdl.Size = New Size(73, 13)
        lblKpi2Jdl.TabIndex = 0
        lblKpi2Jdl.Text = "Perlu restock"
        ' 
=======
        pnlKpi2.Location = New Point(525, 6)
        pnlKpi2.Margin = New Padding(6, 0, 6, 0)
        pnlKpi2.Name = "pnlKpi2"
        pnlKpi2.Padding = New Padding(20, 14, 20, 14)
        pnlKpi2.Size = New Size(507, 116)
        pnlKpi2.TabIndex = 1
        ' 
        ' lblKpi2Val
        ' 
        lblKpi2Val.AutoSize = True
        lblKpi2Val.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblKpi2Val.ForeColor = Color.FromArgb(CByte(180), CByte(83), CByte(9))
        lblKpi2Val.Location = New Point(20, 40)
        lblKpi2Val.Name = "lblKpi2Val"
        lblKpi2Val.Size = New Size(33, 38)
        lblKpi2Val.TabIndex = 0
        lblKpi2Val.Text = "0"
        ' 
        ' lblKpi2Jdl
        ' 
        lblKpi2Jdl.AutoSize = True
        lblKpi2Jdl.Font = New Font("Segoe UI", 8.5F)
        lblKpi2Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi2Jdl.Location = New Point(20, 14)
        lblKpi2Jdl.Name = "lblKpi2Jdl"
        lblKpi2Jdl.Size = New Size(92, 20)
        lblKpi2Jdl.TabIndex = 1
        lblKpi2Jdl.Text = "Perlu restock"
        ' 
>>>>>>> Stashed changes
        ' pnlKpi3
        ' 
        pnlKpi3.BackColor = Color.White
        pnlKpi3.Controls.Add(lblKpi3Sub)
        pnlKpi3.Controls.Add(lblKpi3Val)
        pnlKpi3.Controls.Add(lblKpi3Jdl)
        pnlKpi3.Dock = DockStyle.Fill
<<<<<<< Updated upstream
        pnlKpi3.Location = New Point(908, 4)
        pnlKpi3.Margin = New Padding(10, 4, 0, 14)
        pnlKpi3.Name = "pnlKpi3"
        pnlKpi3.Padding = New Padding(21, 16, 21, 16)
        pnlKpi3.Size = New Size(440, 100)
=======
        pnlKpi3.Location = New Point(1046, 6)
        pnlKpi3.Margin = New Padding(8, 0, 0, 0)
        pnlKpi3.Name = "pnlKpi3"
        pnlKpi3.Padding = New Padding(20, 14, 20, 14)
        pnlKpi3.Size = New Size(511, 116)
>>>>>>> Stashed changes
        pnlKpi3.TabIndex = 2
        ' 
        ' lblKpi3Sub
        ' 
        lblKpi3Sub.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblKpi3Sub.AutoSize = True
<<<<<<< Updated upstream
        lblKpi3Sub.Font = New Font("Segoe UI", 7.75F)
        lblKpi3Sub.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblKpi3Sub.Location = New Point(431, 23)
        lblKpi3Sub.Margin = New Padding(4, 0, 4, 0)
        lblKpi3Sub.Name = "lblKpi3Sub"
        lblKpi3Sub.Size = New Size(62, 13)
        lblKpi3Sub.TabIndex = 2
=======
        lblKpi3Sub.Font = New Font("Segoe UI", 8.0F)
        lblKpi3Sub.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblKpi3Sub.Location = New Point(711, 16)
        lblKpi3Sub.Name = "lblKpi3Sub"
        lblKpi3Sub.Size = New Size(75, 19)
        lblKpi3Sub.TabIndex = 0
>>>>>>> Stashed changes
        lblKpi3Sub.Text = "0 transaksi"
        ' 
        ' lblKpi3Val
        ' 
        lblKpi3Val.AutoSize = True
<<<<<<< Updated upstream
        lblKpi3Val.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblKpi3Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi3Val.Location = New Point(24, 55)
        lblKpi3Val.Margin = New Padding(4, 0, 4, 0)
        lblKpi3Val.Name = "lblKpi3Val"
        lblKpi3Val.Size = New Size(66, 32)
=======
        lblKpi3Val.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblKpi3Val.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKpi3Val.Location = New Point(20, 40)
        lblKpi3Val.Name = "lblKpi3Val"
        lblKpi3Val.Size = New Size(76, 38)
>>>>>>> Stashed changes
        lblKpi3Val.TabIndex = 1
        lblKpi3Val.Text = "Rp 0"
        ' 
        ' lblKpi3Jdl
        ' 
        lblKpi3Jdl.AutoSize = True
<<<<<<< Updated upstream
        lblKpi3Jdl.Font = New Font("Segoe UI", 8.25F)
        lblKpi3Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi3Jdl.Location = New Point(24, 22)
        lblKpi3Jdl.Margin = New Padding(4, 0, 4, 0)
        lblKpi3Jdl.Name = "lblKpi3Jdl"
        lblKpi3Jdl.Size = New Size(143, 13)
        lblKpi3Jdl.TabIndex = 0
        lblKpi3Jdl.Text = "Total pembelian November"
=======
        lblKpi3Jdl.Font = New Font("Segoe UI", 8.5F)
        lblKpi3Jdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblKpi3Jdl.Location = New Point(20, 14)
        lblKpi3Jdl.Name = "lblKpi3Jdl"
        lblKpi3Jdl.Size = New Size(117, 20)
        lblKpi3Jdl.TabIndex = 2
        lblKpi3Jdl.Text = "Total pembelian"
>>>>>>> Stashed changes
        ' 
        ' pnlBannerMenipis
        ' 
        pnlBannerMenipis.BackColor = Color.FromArgb(CByte(255), CByte(251), CByte(235))
        pnlBannerMenipis.Controls.Add(btnBannerAksi)
        pnlBannerMenipis.Controls.Add(lblBannerTeks)
        pnlBannerMenipis.Dock = DockStyle.Top
<<<<<<< Updated upstream
        pnlBannerMenipis.Location = New Point(28, 109)
        pnlBannerMenipis.Margin = New Padding(0, 0, 0, 14)
        pnlBannerMenipis.Name = "pnlBannerMenipis"
        pnlBannerMenipis.Padding = New Padding(18, 11, 18, 11)
        pnlBannerMenipis.Size = New Size(1348, 56)
        pnlBannerMenipis.TabIndex = 1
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
        btnBannerAksi.Location = New Point(1389, 14)
        btnBannerAksi.Margin = New Padding(4, 5, 4, 5)
        btnBannerAksi.Name = "btnBannerAksi"
        btnBannerAksi.Size = New Size(200, 32)
        btnBannerAksi.TabIndex = 1
=======
        pnlBannerMenipis.Location = New Point(24, 106)
        pnlBannerMenipis.Name = "pnlBannerMenipis"
        pnlBannerMenipis.Padding = New Padding(16, 10, 16, 10)
        pnlBannerMenipis.Size = New Size(1557, 54)
        pnlBannerMenipis.TabIndex = 1
        pnlBannerMenipis.Visible = False
        ' 
        ' btnBannerAksi
        ' 
        btnBannerAksi.BackColor = Color.White
        btnBannerAksi.Cursor = Cursors.Hand
        btnBannerAksi.Dock = DockStyle.Right
        btnBannerAksi.FlatAppearance.BorderColor = Color.FromArgb(CByte(252), CByte(211), CByte(77))
        btnBannerAksi.FlatStyle = FlatStyle.Flat
        btnBannerAksi.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        btnBannerAksi.ForeColor = Color.FromArgb(CByte(120), CByte(53), CByte(15))
        btnBannerAksi.Location = New Point(1346, 10)
        btnBannerAksi.Name = "btnBannerAksi"
        btnBannerAksi.Size = New Size(195, 34)
        btnBannerAksi.TabIndex = 0
>>>>>>> Stashed changes
        btnBannerAksi.Text = "Tampilkan yang menipis"
        btnBannerAksi.UseVisualStyleBackColor = False
        ' 
        ' lblBannerTeks
        ' 
        lblBannerTeks.AutoSize = True
<<<<<<< Updated upstream
        lblBannerTeks.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblBannerTeks.ForeColor = Color.FromArgb(CByte(120), CByte(53), CByte(15))
        lblBannerTeks.Location = New Point(24, 23)
        lblBannerTeks.Margin = New Padding(4, 0, 4, 0)
        lblBannerTeks.Name = "lblBannerTeks"
        lblBannerTeks.Size = New Size(265, 15)
        lblBannerTeks.TabIndex = 0
=======
        lblBannerTeks.Dock = DockStyle.Left
        lblBannerTeks.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblBannerTeks.ForeColor = Color.FromArgb(CByte(120), CByte(53), CByte(15))
        lblBannerTeks.Location = New Point(16, 10)
        lblBannerTeks.Name = "lblBannerTeks"
        lblBannerTeks.Size = New Size(341, 20)
        lblBannerTeks.TabIndex = 1
>>>>>>> Stashed changes
        lblBannerTeks.Text = "Bahan di bawah batas minimum sedang dicek..."
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Transparent
<<<<<<< Updated upstream
        pnlHeader.Controls.Add(btnCatatPembelian)
        pnlHeader.Controls.Add(btnKoreksiStok)
        pnlHeader.Controls.Add(btnRiwayatStok)
        pnlHeader.Controls.Add(btnMasterBahan)
=======
        pnlHeader.Controls.Add(flpHeaderAksi)
>>>>>>> Stashed changes
        pnlHeader.Controls.Add(lblSubjudul)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Controls.Add(lblBreadcrumb)
        pnlHeader.Dock = DockStyle.Top
<<<<<<< Updated upstream
        pnlHeader.Location = New Point(28, 19)
        pnlHeader.Margin = New Padding(4, 4, 4, 4)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1348, 90)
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
        btnCatatPembelian.Location = New Point(1226, 30)
        btnCatatPembelian.Margin = New Padding(4, 4, 4, 4)
        btnCatatPembelian.Name = "btnCatatPembelian"
        btnCatatPembelian.Size = New Size(122, 41)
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
        btnKoreksiStok.Size = New Size(130, 41)
        btnKoreksiStok.TabIndex = 5
        btnKoreksiStok.Text = "Koreksi stok"
        btnKoreksiStok.UseVisualStyleBackColor = False
        ' 
        ' btnRiwayatStok
        ' 
        btnRiwayatStok.Anchor = AnchorStyles.Top Or AnchorStyles.Right
=======
        pnlHeader.Location = New Point(24, 18)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(0, 0, 0, 10)
        pnlHeader.Size = New Size(1557, 88)
        pnlHeader.TabIndex = 0
        ' 
        ' flpHeaderAksi
        ' 
        flpHeaderAksi.BackColor = Color.Transparent
        flpHeaderAksi.Controls.Add(btnMasterBahan)
        flpHeaderAksi.Controls.Add(btnRiwayatStok)
        flpHeaderAksi.Controls.Add(btnKoreksiStok)
        flpHeaderAksi.Controls.Add(btnCatatPembelian)
        flpHeaderAksi.Dock = DockStyle.Right
        flpHeaderAksi.Location = New Point(982, 0)
        flpHeaderAksi.Name = "flpHeaderAksi"
        flpHeaderAksi.Padding = New Padding(0, 18, 0, 0)
        flpHeaderAksi.Size = New Size(575, 78)
        flpHeaderAksi.TabIndex = 0
        flpHeaderAksi.WrapContents = False
        ' 
        ' btnMasterBahan
        ' 
        btnMasterBahan.BackColor = Color.White
        btnMasterBahan.Cursor = Cursors.Hand
        btnMasterBahan.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnMasterBahan.FlatStyle = FlatStyle.Flat
        btnMasterBahan.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnMasterBahan.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnMasterBahan.Location = New Point(4, 18)
        btnMasterBahan.Margin = New Padding(4, 0, 4, 0)
        btnMasterBahan.Name = "btnMasterBahan"
        btnMasterBahan.Size = New Size(140, 38)
        btnMasterBahan.TabIndex = 0
        btnMasterBahan.Text = "+ Master bahan"
        btnMasterBahan.UseVisualStyleBackColor = False
        ' 
        ' btnRiwayatStok
        ' 
>>>>>>> Stashed changes
        btnRiwayatStok.BackColor = Color.White
        btnRiwayatStok.Cursor = Cursors.Hand
        btnRiwayatStok.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnRiwayatStok.FlatStyle = FlatStyle.Flat
        btnRiwayatStok.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnRiwayatStok.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
<<<<<<< Updated upstream
        btnRiwayatStok.Location = New Point(1179, 40)
        btnRiwayatStok.Margin = New Padding(4, 5, 4, 5)
        btnRiwayatStok.Name = "btnRiwayatStok"
        btnRiwayatStok.Size = New Size(136, 41)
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
        btnMasterBahan.Size = New Size(144, 41)
        btnMasterBahan.TabIndex = 3
        btnMasterBahan.Text = "+ Master bahan"
        btnMasterBahan.UseVisualStyleBackColor = False
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 9.0F)
        lblSubjudul.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudul.Location = New Point(1, 80)
        lblSubjudul.Margin = New Padding(4, 0, 4, 0)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(331, 15)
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
        lblJudul.Size = New Size(128, 30)
        lblJudul.TabIndex = 1
        lblJudul.Text = "Stok Bahan"
        ' 
        ' lblBreadcrumb
        ' 
=======
        btnRiwayatStok.Location = New Point(152, 18)
        btnRiwayatStok.Margin = New Padding(4, 0, 4, 0)
        btnRiwayatStok.Name = "btnRiwayatStok"
        btnRiwayatStok.Size = New Size(132, 38)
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
        btnKoreksiStok.Location = New Point(292, 18)
        btnKoreksiStok.Margin = New Padding(4, 0, 4, 0)
        btnKoreksiStok.Name = "btnKoreksiStok"
        btnKoreksiStok.Size = New Size(130, 38)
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
        btnCatatPembelian.Location = New Point(432, 18)
        btnCatatPembelian.Margin = New Padding(6, 0, 0, 0)
        btnCatatPembelian.Name = "btnCatatPembelian"
        btnCatatPembelian.Size = New Size(132, 38)
        btnCatatPembelian.TabIndex = 3
        btnCatatPembelian.Text = "+ Beli stok"
        btnCatatPembelian.UseVisualStyleBackColor = False
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 9.0F)
        lblSubjudul.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudul.Location = New Point(0, 56)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(413, 20)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Pantau saldo bahan, catat pembelian, dan koreksi selisih stok."
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudul.Location = New Point(0, 22)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(166, 38)
        lblJudul.TabIndex = 2
        lblJudul.Text = "Stok Bahan"
        ' 
        ' lblBreadcrumb
        ' 
>>>>>>> Stashed changes
        lblBreadcrumb.AutoSize = True
        lblBreadcrumb.Font = New Font("Segoe UI", 8.25F)
        lblBreadcrumb.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblBreadcrumb.Location = New Point(0, 0)
<<<<<<< Updated upstream
        lblBreadcrumb.Margin = New Padding(4, 0, 4, 0)
        lblBreadcrumb.Name = "lblBreadcrumb"
        lblBreadcrumb.Size = New Size(89, 13)
        lblBreadcrumb.TabIndex = 0
=======
        lblBreadcrumb.Name = "lblBreadcrumb"
        lblBreadcrumb.Size = New Size(107, 19)
        lblBreadcrumb.TabIndex = 3
>>>>>>> Stashed changes
        lblBreadcrumb.Text = "Beranda  /  Stok"
        ' 
        ' StokAdmin
        ' 
<<<<<<< Updated upstream
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
=======
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
>>>>>>> Stashed changes
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1605, 881)
        Controls.Add(pnlUtama)
        Margin = New Padding(4, 4, 4, 4)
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