<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PelangganAdmin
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
        tlpRootPlg99 = New TableLayoutPanel()
        pnlHeaderPlg99 = New Panel()
        btnTambahPelanggan99 = New Button()
        lblSubJudulPlg99 = New Label()
        lblJudulPlg99 = New Label()
        tlpKpiTop99 = New TableLayoutPanel()
        pnlKpiTotal99 = New Panel()
        lblKetTotal99 = New Label()
        lblValTotalPelanggan99 = New Label()
        lblTitTotal99 = New Label()
        pnlKpiBaru99 = New Panel()
        lblKetBaru99 = New Label()
        lblValPelangganBaru99 = New Label()
        lblTitBaru99 = New Label()
        pnlKpiAktif99 = New Panel()
        lblKetAktif99 = New Label()
        lblValPelangganAktif99 = New Label()
        lblTitAktif99 = New Label()
        pnlKpiRataOrder99 = New Panel()
        lblKetRataOrder99 = New Label()
        lblValRataOrder99 = New Label()
        lblTitRataOrder99 = New Label()
        pnlTabelCard99 = New Panel()
        dgvPelanggan99 = New DataGridView()
        colPelanggan99 = New DataGridViewTextBoxColumn()
        colTelepon99 = New DataGridViewTextBoxColumn()
        colAlamat99 = New DataGridViewTextBoxColumn()
        colTotalPesanan99 = New DataGridViewTextBoxColumn()
        colTerakhirOrder99 = New DataGridViewTextBoxColumn()
        colStatus99 = New DataGridViewTextBoxColumn()
        colAksi99 = New DataGridViewTextBoxColumn()
        pnlPagination99 = New Panel()
        btnNextPage99 = New Button()
        btnPage399 = New Button()
        btnPage299 = New Button()
        btnPage199 = New Button()
        btnPrevPage99 = New Button()
        lblInfoPagination99 = New Label()
        pnlToolbarPlg99 = New Panel()
        btnEksporPelanggan99 = New Button()
        btnFilterStatus99 = New Button()
        pnlCariWrap99 = New Panel()
        txtCariPelanggan99 = New TextBox()
        tlpRootPlg99.SuspendLayout()
        pnlHeaderPlg99.SuspendLayout()
        tlpKpiTop99.SuspendLayout()
        pnlKpiTotal99.SuspendLayout()
        pnlKpiBaru99.SuspendLayout()
        pnlKpiAktif99.SuspendLayout()
        pnlKpiRataOrder99.SuspendLayout()
        pnlTabelCard99.SuspendLayout()
        CType(dgvPelanggan99, ComponentModel.ISupportInitialize).BeginInit()
        pnlPagination99.SuspendLayout()
        pnlToolbarPlg99.SuspendLayout()
        pnlCariWrap99.SuspendLayout()
        SuspendLayout()
        ' 
        ' tlpRootPlg99
        ' 
        tlpRootPlg99.BackColor = Color.FromArgb(CByte(244), CByte(245), CByte(248))
        tlpRootPlg99.ColumnCount = 1
        tlpRootPlg99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRootPlg99.Controls.Add(pnlHeaderPlg99, 0, 0)
        tlpRootPlg99.Controls.Add(tlpKpiTop99, 0, 1)
        tlpRootPlg99.Controls.Add(pnlTabelCard99, 0, 2)
        tlpRootPlg99.Dock = DockStyle.Fill
        tlpRootPlg99.Location = New Point(0, 0)
        tlpRootPlg99.Margin = New Padding(3, 2, 3, 2)
        tlpRootPlg99.Name = "tlpRootPlg99"
        tlpRootPlg99.Padding = New Padding(21, 12, 21, 12)
        tlpRootPlg99.RowCount = 3
        tlpRootPlg99.RowStyles.Add(New RowStyle(SizeType.Absolute, 50F))
        tlpRootPlg99.RowStyles.Add(New RowStyle(SizeType.Absolute, 88F))
        tlpRootPlg99.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRootPlg99.Size = New Size(1160, 540)
        tlpRootPlg99.TabIndex = 0
        ' 
        ' pnlHeaderPlg99
        ' 
        pnlHeaderPlg99.Controls.Add(btnTambahPelanggan99)
        pnlHeaderPlg99.Controls.Add(lblSubJudulPlg99)
        pnlHeaderPlg99.Controls.Add(lblJudulPlg99)
        pnlHeaderPlg99.Dock = DockStyle.Fill
        pnlHeaderPlg99.Location = New Point(21, 12)
        pnlHeaderPlg99.Margin = New Padding(0)
        pnlHeaderPlg99.Name = "pnlHeaderPlg99"
        pnlHeaderPlg99.Size = New Size(1118, 50)
        pnlHeaderPlg99.TabIndex = 0
        ' 
        ' btnTambahPelanggan99
        ' 
        btnTambahPelanggan99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambahPelanggan99.BackColor = Color.FromArgb(CByte(108), CByte(60), CByte(233))
        btnTambahPelanggan99.FlatAppearance.BorderSize = 0
        btnTambahPelanggan99.FlatStyle = FlatStyle.Flat
        btnTambahPelanggan99.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTambahPelanggan99.ForeColor = Color.White
        btnTambahPelanggan99.Location = New Point(970, 6)
        btnTambahPelanggan99.Margin = New Padding(3, 2, 3, 2)
        btnTambahPelanggan99.Name = "btnTambahPelanggan99"
        btnTambahPelanggan99.Size = New Size(149, 30)
        btnTambahPelanggan99.TabIndex = 2
        btnTambahPelanggan99.Text = "+ Tambah pelanggan"
        btnTambahPelanggan99.UseVisualStyleBackColor = False
        ' 
        ' lblSubJudulPlg99
        ' 
        lblSubJudulPlg99.AutoSize = True
        lblSubJudulPlg99.Font = New Font("Segoe UI", 9F)
        lblSubJudulPlg99.ForeColor = Color.FromArgb(CByte(120), CByte(125), CByte(140))
        lblSubJudulPlg99.Location = New Point(2, 27)
        lblSubJudulPlg99.Name = "lblSubJudulPlg99"
        lblSubJudulPlg99.Size = New Size(207, 15)
        lblSubJudulPlg99.TabIndex = 1
        lblSubJudulPlg99.Text = "Kelola data pelanggan Purple Laundry"
        ' 
        ' lblJudulPlg99
        ' 
        lblJudulPlg99.AutoSize = True
        lblJudulPlg99.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblJudulPlg99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblJudulPlg99.Location = New Point(0, 0)
        lblJudulPlg99.Name = "lblJudulPlg99"
        lblJudulPlg99.Size = New Size(122, 30)
        lblJudulPlg99.TabIndex = 0
        lblJudulPlg99.Text = "Pelanggan"
        ' 
        ' tlpKpiTop99
        ' 
        tlpKpiTop99.ColumnCount = 4
        tlpKpiTop99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKpiTop99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKpiTop99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKpiTop99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKpiTop99.Controls.Add(pnlKpiTotal99, 0, 0)
        tlpKpiTop99.Controls.Add(pnlKpiBaru99, 1, 0)
        tlpKpiTop99.Controls.Add(pnlKpiAktif99, 2, 0)
        tlpKpiTop99.Controls.Add(pnlKpiRataOrder99, 3, 0)
        tlpKpiTop99.Dock = DockStyle.Fill
        tlpKpiTop99.Location = New Point(21, 62)
        tlpKpiTop99.Margin = New Padding(0, 0, 0, 9)
        tlpKpiTop99.Name = "tlpKpiTop99"
        tlpKpiTop99.RowCount = 1
        tlpKpiTop99.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKpiTop99.Size = New Size(1118, 79)
        tlpKpiTop99.TabIndex = 1
        ' 
        ' pnlKpiTotal99
        ' 
        pnlKpiTotal99.BackColor = Color.Transparent
        pnlKpiTotal99.Controls.Add(lblKetTotal99)
        pnlKpiTotal99.Controls.Add(lblValTotalPelanggan99)
        pnlKpiTotal99.Controls.Add(lblTitTotal99)
        pnlKpiTotal99.Dock = DockStyle.Fill
        pnlKpiTotal99.Location = New Point(0, 0)
        pnlKpiTotal99.Margin = New Padding(0, 0, 7, 0)
        pnlKpiTotal99.Name = "pnlKpiTotal99"
        pnlKpiTotal99.Padding = New Padding(14, 9, 14, 8)
        pnlKpiTotal99.Size = New Size(272, 79)
        pnlKpiTotal99.TabIndex = 0
        ' 
        ' lblKetTotal99
        ' 
        lblKetTotal99.AutoSize = True
        lblKetTotal99.Font = New Font("Segoe UI", 8F)
        lblKetTotal99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetTotal99.Location = New Point(14, 57)
        lblKetTotal99.Name = "lblKetTotal99"
        lblKetTotal99.Size = New Size(52, 13)
        lblKetTotal99.TabIndex = 2
        lblKetTotal99.Text = "Terdaftar"
        ' 
        ' lblValTotalPelanggan99
        ' 
        lblValTotalPelanggan99.AutoSize = True
        lblValTotalPelanggan99.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblValTotalPelanggan99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValTotalPelanggan99.Location = New Point(14, 27)
        lblValTotalPelanggan99.Name = "lblValTotalPelanggan99"
        lblValTotalPelanggan99.Size = New Size(37, 30)
        lblValTotalPelanggan99.TabIndex = 1
        lblValTotalPelanggan99.Text = "24"
        ' 
        ' lblTitTotal99
        ' 
        lblTitTotal99.AutoSize = True
        lblTitTotal99.Font = New Font("Segoe UI", 8.5F)
        lblTitTotal99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitTotal99.Location = New Point(14, 9)
        lblTitTotal99.Name = "lblTitTotal99"
        lblTitTotal99.Padding = New Padding(12, 0, 2, 0)
        lblTitTotal99.Size = New Size(106, 15)
        lblTitTotal99.TabIndex = 0
        lblTitTotal99.Text = "Total pelanggan"
        ' 
        ' pnlKpiBaru99
        ' 
        pnlKpiBaru99.BackColor = Color.Transparent
        pnlKpiBaru99.Controls.Add(lblKetBaru99)
        pnlKpiBaru99.Controls.Add(lblValPelangganBaru99)
        pnlKpiBaru99.Controls.Add(lblTitBaru99)
        pnlKpiBaru99.Dock = DockStyle.Fill
        pnlKpiBaru99.Location = New Point(283, 0)
        pnlKpiBaru99.Margin = New Padding(4, 0, 4, 0)
        pnlKpiBaru99.Name = "pnlKpiBaru99"
        pnlKpiBaru99.Padding = New Padding(14, 9, 14, 8)
        pnlKpiBaru99.Size = New Size(271, 79)
        pnlKpiBaru99.TabIndex = 1
        ' 
        ' lblKetBaru99
        ' 
        lblKetBaru99.AutoSize = True
        lblKetBaru99.Font = New Font("Segoe UI", 8F)
        lblKetBaru99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetBaru99.Location = New Point(14, 57)
        lblKetBaru99.Name = "lblKetBaru99"
        lblKetBaru99.Size = New Size(79, 13)
        lblKetBaru99.TabIndex = 2
        lblKetBaru99.Text = "7 hari terakhir"
        ' 
        ' lblValPelangganBaru99
        ' 
        lblValPelangganBaru99.AutoSize = True
        lblValPelangganBaru99.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblValPelangganBaru99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValPelangganBaru99.Location = New Point(14, 27)
        lblValPelangganBaru99.Name = "lblValPelangganBaru99"
        lblValPelangganBaru99.Size = New Size(25, 30)
        lblValPelangganBaru99.TabIndex = 1
        lblValPelangganBaru99.Text = "5"
        ' 
        ' lblTitBaru99
        ' 
        lblTitBaru99.AutoSize = True
        lblTitBaru99.Font = New Font("Segoe UI", 8.5F)
        lblTitBaru99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitBaru99.Location = New Point(14, 9)
        lblTitBaru99.Name = "lblTitBaru99"
        lblTitBaru99.Padding = New Padding(12, 0, 2, 0)
        lblTitBaru99.Size = New Size(104, 15)
        lblTitBaru99.TabIndex = 0
        lblTitBaru99.Text = "Pelanggan baru"
        ' 
        ' pnlKpiAktif99
        ' 
        pnlKpiAktif99.BackColor = Color.Transparent
        pnlKpiAktif99.Controls.Add(lblKetAktif99)
        pnlKpiAktif99.Controls.Add(lblValPelangganAktif99)
        pnlKpiAktif99.Controls.Add(lblTitAktif99)
        pnlKpiAktif99.Dock = DockStyle.Fill
        pnlKpiAktif99.Location = New Point(562, 0)
        pnlKpiAktif99.Margin = New Padding(4, 0, 4, 0)
        pnlKpiAktif99.Name = "pnlKpiAktif99"
        pnlKpiAktif99.Padding = New Padding(14, 9, 14, 8)
        pnlKpiAktif99.Size = New Size(271, 79)
        pnlKpiAktif99.TabIndex = 2
        ' 
        ' lblKetAktif99
        ' 
        lblKetAktif99.AutoSize = True
        lblKetAktif99.Font = New Font("Segoe UI", 8F)
        lblKetAktif99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetAktif99.Location = New Point(14, 57)
        lblKetAktif99.Name = "lblKetAktif99"
        lblKetAktif99.Size = New Size(109, 13)
        lblKetAktif99.TabIndex = 2
        lblKetAktif99.Text = "Order dalam 30 hari"
        ' 
        ' lblValPelangganAktif99
        ' 
        lblValPelangganAktif99.AutoSize = True
        lblValPelangganAktif99.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblValPelangganAktif99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValPelangganAktif99.Location = New Point(14, 27)
        lblValPelangganAktif99.Name = "lblValPelangganAktif99"
        lblValPelangganAktif99.Size = New Size(37, 30)
        lblValPelangganAktif99.TabIndex = 1
        lblValPelangganAktif99.Text = "19"
        ' 
        ' lblTitAktif99
        ' 
        lblTitAktif99.AutoSize = True
        lblTitAktif99.Font = New Font("Segoe UI", 8.5F)
        lblTitAktif99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitAktif99.Location = New Point(14, 9)
        lblTitAktif99.Name = "lblTitAktif99"
        lblTitAktif99.Padding = New Padding(12, 0, 2, 0)
        lblTitAktif99.Size = New Size(103, 15)
        lblTitAktif99.TabIndex = 0
        lblTitAktif99.Text = "Pelanggan aktif"
        ' 
        ' pnlKpiRataOrder99
        ' 
        pnlKpiRataOrder99.BackColor = Color.Transparent
        pnlKpiRataOrder99.Controls.Add(lblKetRataOrder99)
        pnlKpiRataOrder99.Controls.Add(lblValRataOrder99)
        pnlKpiRataOrder99.Controls.Add(lblTitRataOrder99)
        pnlKpiRataOrder99.Dock = DockStyle.Fill
        pnlKpiRataOrder99.Location = New Point(844, 0)
        pnlKpiRataOrder99.Margin = New Padding(7, 0, 0, 0)
        pnlKpiRataOrder99.Name = "pnlKpiRataOrder99"
        pnlKpiRataOrder99.Padding = New Padding(14, 9, 14, 8)
        pnlKpiRataOrder99.Size = New Size(274, 79)
        pnlKpiRataOrder99.TabIndex = 3
        ' 
        ' lblKetRataOrder99
        ' 
        lblKetRataOrder99.AutoSize = True
        lblKetRataOrder99.Font = New Font("Segoe UI", 8F)
        lblKetRataOrder99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetRataOrder99.Location = New Point(14, 57)
        lblKetRataOrder99.Name = "lblKetRataOrder99"
        lblKetRataOrder99.Size = New Size(117, 13)
        lblKetRataOrder99.TabIndex = 2
        lblKetRataOrder99.Text = "Per pelanggan, 7 hari"
        ' 
        ' lblValRataOrder99
        ' 
        lblValRataOrder99.AutoSize = True
        lblValRataOrder99.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblValRataOrder99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValRataOrder99.Location = New Point(14, 27)
        lblValRataOrder99.Name = "lblValRataOrder99"
        lblValRataOrder99.Size = New Size(55, 30)
        lblValRataOrder99.TabIndex = 1
        lblValRataOrder99.Text = "1,6x"
        ' 
        ' lblTitRataOrder99
        ' 
        lblTitRataOrder99.AutoSize = True
        lblTitRataOrder99.Font = New Font("Segoe UI", 8.5F)
        lblTitRataOrder99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitRataOrder99.Location = New Point(14, 9)
        lblTitRataOrder99.Name = "lblTitRataOrder99"
        lblTitRataOrder99.Padding = New Padding(12, 0, 2, 0)
        lblTitRataOrder99.Size = New Size(100, 15)
        lblTitRataOrder99.TabIndex = 0
        lblTitRataOrder99.Text = "Rata-rata order"
        ' 
        ' pnlTabelCard99
        ' 
        pnlTabelCard99.BackColor = Color.Transparent
        pnlTabelCard99.Controls.Add(dgvPelanggan99)
        pnlTabelCard99.Controls.Add(pnlPagination99)
        pnlTabelCard99.Controls.Add(pnlToolbarPlg99)
        pnlTabelCard99.Dock = DockStyle.Fill
        pnlTabelCard99.Location = New Point(21, 150)
        pnlTabelCard99.Margin = New Padding(0)
        pnlTabelCard99.Name = "pnlTabelCard99"
        pnlTabelCard99.Padding = New Padding(16, 10, 16, 9)
        pnlTabelCard99.Size = New Size(1118, 378)
        pnlTabelCard99.TabIndex = 2
        ' 
        ' dgvPelanggan99
        ' 
        dgvPelanggan99.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPelanggan99.ColumnHeadersHeight = 29
        dgvPelanggan99.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvPelanggan99.Columns.AddRange(New DataGridViewColumn() {colPelanggan99, colTelepon99, colAlamat99, colTotalPesanan99, colTerakhirOrder99, colStatus99, colAksi99})
        dgvPelanggan99.Dock = DockStyle.Fill
        dgvPelanggan99.Location = New Point(16, 46)
        dgvPelanggan99.Margin = New Padding(3, 2, 3, 2)
        dgvPelanggan99.Name = "dgvPelanggan99"
        dgvPelanggan99.RowHeadersWidth = 51
        dgvPelanggan99.ScrollBars = ScrollBars.None
        dgvPelanggan99.Size = New Size(1086, 293)
        dgvPelanggan99.TabIndex = 1
        ' 
        ' colPelanggan99
        ' 
        colPelanggan99.FillWeight = 115F
        colPelanggan99.HeaderText = "Pelanggan"
        colPelanggan99.MinimumWidth = 6
        colPelanggan99.Name = "colPelanggan99"
        ' 
        ' colTelepon99
        ' 
        colTelepon99.FillWeight = 95F
        colTelepon99.HeaderText = "Telepon"
        colTelepon99.MinimumWidth = 6
        colTelepon99.Name = "colTelepon99"
        ' 
        ' colAlamat99
        ' 
        colAlamat99.FillWeight = 145F
        colAlamat99.HeaderText = "Alamat"
        colAlamat99.MinimumWidth = 6
        colAlamat99.Name = "colAlamat99"
        ' 
        ' colTotalPesanan99
        ' 
        colTotalPesanan99.FillWeight = 70F
        colTotalPesanan99.HeaderText = "Total pesanan"
        colTotalPesanan99.MinimumWidth = 6
        colTotalPesanan99.Name = "colTotalPesanan99"
        ' 
        ' colTerakhirOrder99
        ' 
        colTerakhirOrder99.FillWeight = 85F
        colTerakhirOrder99.HeaderText = "Terakhir order"
        colTerakhirOrder99.MinimumWidth = 6
        colTerakhirOrder99.Name = "colTerakhirOrder99"
        ' 
        ' colStatus99
        ' 
        colStatus99.FillWeight = 75F
        colStatus99.HeaderText = "Status"
        colStatus99.MinimumWidth = 6
        colStatus99.Name = "colStatus99"
        ' 
        ' colAksi99
        ' 
        colAksi99.FillWeight = 65F
        colAksi99.HeaderText = "Aksi"
        colAksi99.MinimumWidth = 6
        colAksi99.Name = "colAksi99"
        ' 
        ' pnlPagination99
        ' 
        pnlPagination99.Controls.Add(btnNextPage99)
        pnlPagination99.Controls.Add(btnPage399)
        pnlPagination99.Controls.Add(btnPage299)
        pnlPagination99.Controls.Add(btnPage199)
        pnlPagination99.Controls.Add(btnPrevPage99)
        pnlPagination99.Controls.Add(lblInfoPagination99)
        pnlPagination99.Dock = DockStyle.Bottom
        pnlPagination99.Location = New Point(16, 339)
        pnlPagination99.Margin = New Padding(3, 2, 3, 2)
        pnlPagination99.Name = "pnlPagination99"
        pnlPagination99.Size = New Size(1086, 30)
        pnlPagination99.TabIndex = 2
        ' 
        ' btnNextPage99
        ' 
        btnNextPage99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnNextPage99.BackColor = Color.White
        btnNextPage99.FlatAppearance.BorderColor = Color.FromArgb(CByte(222), CByte(225), CByte(234))
        btnNextPage99.FlatStyle = FlatStyle.Flat
        btnNextPage99.Location = New Point(1054, 3)
        btnNextPage99.Margin = New Padding(3, 2, 3, 2)
        btnNextPage99.Name = "btnNextPage99"
        btnNextPage99.Size = New Size(28, 24)
        btnNextPage99.TabIndex = 5
        btnNextPage99.Text = ">"
        btnNextPage99.UseVisualStyleBackColor = False
        ' 
        ' btnPage399
        ' 
        btnPage399.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPage399.BackColor = Color.White
        btnPage399.FlatAppearance.BorderColor = Color.FromArgb(CByte(222), CByte(225), CByte(234))
        btnPage399.FlatStyle = FlatStyle.Flat
        btnPage399.Location = New Point(1021, 3)
        btnPage399.Margin = New Padding(3, 2, 3, 2)
        btnPage399.Name = "btnPage399"
        btnPage399.Size = New Size(28, 24)
        btnPage399.TabIndex = 4
        btnPage399.Text = "3"
        btnPage399.UseVisualStyleBackColor = False
        ' 
        ' btnPage299
        ' 
        btnPage299.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPage299.BackColor = Color.White
        btnPage299.FlatAppearance.BorderColor = Color.FromArgb(CByte(222), CByte(225), CByte(234))
        btnPage299.FlatStyle = FlatStyle.Flat
        btnPage299.Location = New Point(988, 3)
        btnPage299.Margin = New Padding(3, 2, 3, 2)
        btnPage299.Name = "btnPage299"
        btnPage299.Size = New Size(28, 24)
        btnPage299.TabIndex = 3
        btnPage299.Text = "2"
        btnPage299.UseVisualStyleBackColor = False
        ' 
        ' btnPage199
        ' 
        btnPage199.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPage199.BackColor = Color.FromArgb(CByte(108), CByte(60), CByte(233))
        btnPage199.FlatAppearance.BorderSize = 0
        btnPage199.FlatStyle = FlatStyle.Flat
        btnPage199.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnPage199.ForeColor = Color.White
        btnPage199.Location = New Point(955, 3)
        btnPage199.Margin = New Padding(3, 2, 3, 2)
        btnPage199.Name = "btnPage199"
        btnPage199.Size = New Size(28, 24)
        btnPage199.TabIndex = 2
        btnPage199.Text = "1"
        btnPage199.UseVisualStyleBackColor = False
        ' 
        ' btnPrevPage99
        ' 
        btnPrevPage99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPrevPage99.BackColor = Color.White
        btnPrevPage99.FlatAppearance.BorderColor = Color.FromArgb(CByte(222), CByte(225), CByte(234))
        btnPrevPage99.FlatStyle = FlatStyle.Flat
        btnPrevPage99.Location = New Point(921, 3)
        btnPrevPage99.Margin = New Padding(3, 2, 3, 2)
        btnPrevPage99.Name = "btnPrevPage99"
        btnPrevPage99.Size = New Size(28, 24)
        btnPrevPage99.TabIndex = 1
        btnPrevPage99.Text = "<"
        btnPrevPage99.UseVisualStyleBackColor = False
        ' 
        ' lblInfoPagination99
        ' 
        lblInfoPagination99.AutoSize = True
        lblInfoPagination99.Font = New Font("Segoe UI", 8.5F)
        lblInfoPagination99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblInfoPagination99.Location = New Point(2, 8)
        lblInfoPagination99.Name = "lblInfoPagination99"
        lblInfoPagination99.Size = New Size(186, 15)
        lblInfoPagination99.TabIndex = 0
        lblInfoPagination99.Text = "Menampilkan 6 dari 24 pelanggan"
        ' 
        ' pnlToolbarPlg99
        ' 
        pnlToolbarPlg99.Controls.Add(btnEksporPelanggan99)
        pnlToolbarPlg99.Controls.Add(btnFilterStatus99)
        pnlToolbarPlg99.Controls.Add(pnlCariWrap99)
        pnlToolbarPlg99.Dock = DockStyle.Top
        pnlToolbarPlg99.Location = New Point(16, 10)
        pnlToolbarPlg99.Margin = New Padding(3, 2, 3, 2)
        pnlToolbarPlg99.Name = "pnlToolbarPlg99"
        pnlToolbarPlg99.Size = New Size(1086, 36)
        pnlToolbarPlg99.TabIndex = 0
        ' 
        ' btnEksporPelanggan99
        ' 
        btnEksporPelanggan99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEksporPelanggan99.BackColor = Color.White
        btnEksporPelanggan99.FlatAppearance.BorderColor = Color.FromArgb(CByte(222), CByte(225), CByte(234))
        btnEksporPelanggan99.FlatStyle = FlatStyle.Flat
        btnEksporPelanggan99.Font = New Font("Segoe UI", 8.5F)
        btnEksporPelanggan99.ForeColor = Color.FromArgb(CByte(70), CByte(75), CByte(90))
        btnEksporPelanggan99.Location = New Point(1007, 2)
        btnEksporPelanggan99.Margin = New Padding(3, 2, 3, 2)
        btnEksporPelanggan99.Name = "btnEksporPelanggan99"
        btnEksporPelanggan99.Size = New Size(77, 27)
        btnEksporPelanggan99.TabIndex = 2
        btnEksporPelanggan99.Text = "Ekspor"
        btnEksporPelanggan99.UseVisualStyleBackColor = False
        ' 
        ' btnFilterStatus99
        ' 
        btnFilterStatus99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnFilterStatus99.BackColor = Color.White
        btnFilterStatus99.FlatAppearance.BorderColor = Color.FromArgb(CByte(222), CByte(225), CByte(234))
        btnFilterStatus99.FlatStyle = FlatStyle.Flat
        btnFilterStatus99.Font = New Font("Segoe UI", 8.5F)
        btnFilterStatus99.ForeColor = Color.FromArgb(CByte(70), CByte(75), CByte(90))
        btnFilterStatus99.Location = New Point(899, 2)
        btnFilterStatus99.Margin = New Padding(3, 2, 3, 2)
        btnFilterStatus99.Name = "btnFilterStatus99"
        btnFilterStatus99.Size = New Size(102, 27)
        btnFilterStatus99.TabIndex = 1
        btnFilterStatus99.Text = "Semua status"
        btnFilterStatus99.UseVisualStyleBackColor = False
        ' 
        ' pnlCariWrap99
        ' 
        pnlCariWrap99.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlCariWrap99.BackColor = Color.White
        pnlCariWrap99.Controls.Add(txtCariPelanggan99)
        pnlCariWrap99.Location = New Point(0, 2)
        pnlCariWrap99.Margin = New Padding(3, 2, 3, 2)
        pnlCariWrap99.Name = "pnlCariWrap99"
        pnlCariWrap99.Padding = New Padding(10, 5, 10, 5)
        pnlCariWrap99.Size = New Size(890, 27)
        pnlCariWrap99.TabIndex = 0
        ' 
        ' txtCariPelanggan99
        ' 
        txtCariPelanggan99.BorderStyle = BorderStyle.None
        txtCariPelanggan99.Dock = DockStyle.Fill
        txtCariPelanggan99.Font = New Font("Segoe UI", 9F)
        txtCariPelanggan99.ForeColor = Color.FromArgb(CByte(45), CByte(50), CByte(65))
        txtCariPelanggan99.Location = New Point(10, 5)
        txtCariPelanggan99.Margin = New Padding(3, 2, 3, 2)
        txtCariPelanggan99.Name = "txtCariPelanggan99"
        txtCariPelanggan99.PlaceholderText = "Cari nama atau nomor telepon"
        txtCariPelanggan99.Size = New Size(870, 16)
        txtCariPelanggan99.TabIndex = 0
        ' 
        ' PelangganAdmin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(244), CByte(245), CByte(248))
        ClientSize = New Size(1160, 540)
        Controls.Add(tlpRootPlg99)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 2, 3, 2)
        Name = "PelangganAdmin"
        Text = "PelangganAdmin"
        tlpRootPlg99.ResumeLayout(False)
        pnlHeaderPlg99.ResumeLayout(False)
        pnlHeaderPlg99.PerformLayout()
        tlpKpiTop99.ResumeLayout(False)
        pnlKpiTotal99.ResumeLayout(False)
        pnlKpiTotal99.PerformLayout()
        pnlKpiBaru99.ResumeLayout(False)
        pnlKpiBaru99.PerformLayout()
        pnlKpiAktif99.ResumeLayout(False)
        pnlKpiAktif99.PerformLayout()
        pnlKpiRataOrder99.ResumeLayout(False)
        pnlKpiRataOrder99.PerformLayout()
        pnlTabelCard99.ResumeLayout(False)
        CType(dgvPelanggan99, ComponentModel.ISupportInitialize).EndInit()
        pnlPagination99.ResumeLayout(False)
        pnlPagination99.PerformLayout()
        pnlToolbarPlg99.ResumeLayout(False)
        pnlCariWrap99.ResumeLayout(False)
        pnlCariWrap99.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRootPlg99 As TableLayoutPanel
    Friend WithEvents pnlHeaderPlg99 As Panel
    Friend WithEvents lblJudulPlg99 As Label
    Friend WithEvents lblSubJudulPlg99 As Label
    Friend WithEvents btnTambahPelanggan99 As Button
    Friend WithEvents tlpKpiTop99 As TableLayoutPanel
    Friend WithEvents pnlKpiTotal99 As Panel
    Friend WithEvents lblTitTotal99 As Label
    Friend WithEvents lblValTotalPelanggan99 As Label
    Friend WithEvents lblKetTotal99 As Label
    Friend WithEvents pnlKpiBaru99 As Panel
    Friend WithEvents lblTitBaru99 As Label
    Friend WithEvents lblValPelangganBaru99 As Label
    Friend WithEvents lblKetBaru99 As Label
    Friend WithEvents pnlKpiAktif99 As Panel
    Friend WithEvents lblTitAktif99 As Label
    Friend WithEvents lblValPelangganAktif99 As Label
    Friend WithEvents lblKetAktif99 As Label
    Friend WithEvents pnlKpiRataOrder99 As Panel
    Friend WithEvents lblTitRataOrder99 As Label
    Friend WithEvents lblValRataOrder99 As Label
    Friend WithEvents lblKetRataOrder99 As Label
    Friend WithEvents pnlTabelCard99 As Panel
    Friend WithEvents pnlToolbarPlg99 As Panel
    Friend WithEvents pnlCariWrap99 As Panel
    Friend WithEvents txtCariPelanggan99 As TextBox
    Friend WithEvents btnFilterStatus99 As Button
    Friend WithEvents btnEksporPelanggan99 As Button
    Friend WithEvents dgvPelanggan99 As DataGridView
    Friend WithEvents colPelanggan99 As DataGridViewTextBoxColumn
    Friend WithEvents colTelepon99 As DataGridViewTextBoxColumn
    Friend WithEvents colAlamat99 As DataGridViewTextBoxColumn
    Friend WithEvents colTotalPesanan99 As DataGridViewTextBoxColumn
    Friend WithEvents colTerakhirOrder99 As DataGridViewTextBoxColumn
    Friend WithEvents colStatus99 As DataGridViewTextBoxColumn
    Friend WithEvents colAksi99 As DataGridViewTextBoxColumn
    Friend WithEvents pnlPagination99 As Panel
    Friend WithEvents lblInfoPagination99 As Label
    Friend WithEvents btnPrevPage99 As Button
    Friend WithEvents btnPage199 As Button
    Friend WithEvents btnPage299 As Button
    Friend WithEvents btnPage399 As Button
    Friend WithEvents btnNextPage99 As Button
End Class