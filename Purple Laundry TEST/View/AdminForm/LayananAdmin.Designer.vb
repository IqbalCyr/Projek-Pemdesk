<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LayananAdmin
    Inherits System.Windows.Forms.Form

    'UserControl overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerNonUserCode()>
    Private Sub InitializeComponent()
        pnlUtamaLyn = New Panel()
        pnlTabelCardLyn = New Panel()
        lblInfoTampilLyn = New Label()
        dgvLayananLyn = New DataGridView()
        colLynNama = New DataGridViewTextBoxColumn()
        colLynKategori = New DataGridViewTextBoxColumn()
        colLynSatuan = New DataGridViewTextBoxColumn()
        colLynHarga = New DataGridViewTextBoxColumn()
        colLynEstimasi = New DataGridViewTextBoxColumn()
        colLynExpress = New DataGridViewTextBoxColumn()
        colLynStatus = New DataGridViewTextBoxColumn()
        colLynAksi = New DataGridViewButtonColumn()
        colLynToggle = New DataGridViewButtonColumn()
        pnlToolbarLyn = New Panel()
        btnFilterStatusLyn = New Button()
        btnFilterKategoriLyn = New Button()
        pnlCariWrapLyn = New Panel()
        txtCariLayananLyn = New TextBox()
        tlpKpiLyn = New TableLayoutPanel()
        pnlKpiTotalLyn = New Panel()
        lblSatuanLynTotal = New Label()
        lblValLynTotal = New Label()
        lblJdlLynTotal = New Label()
        pnlKpiAktifLyn = New Panel()
        lblKetLynAktif = New Label()
        lblValLynAktif = New Label()
        lblTitLynAktif = New Label()
        pnlKpiNonaktifLyn = New Panel()
        lblKetLynNonaktif = New Label()
        lblValLynNonaktif = New Label()
        lblTitLynNonaktif = New Label()
        pnlKpiExpressLyn = New Panel()
        lblKetLynExpress = New Label()
        lblValLynExpress = New Label()
        lblTitLynExpress = New Label()
        pnlHeaderLyn = New Panel()
        btnTambahLayananLyn = New Button()
        lblSubjudulLyn = New Label()
        lblJudulLyn = New Label()
        pnlUtamaLyn.SuspendLayout()
        pnlTabelCardLyn.SuspendLayout()
        CType(dgvLayananLyn, ComponentModel.ISupportInitialize).BeginInit()
        pnlToolbarLyn.SuspendLayout()
        pnlCariWrapLyn.SuspendLayout()
        tlpKpiLyn.SuspendLayout()
        pnlKpiTotalLyn.SuspendLayout()
        pnlKpiAktifLyn.SuspendLayout()
        pnlKpiNonaktifLyn.SuspendLayout()
        pnlKpiExpressLyn.SuspendLayout()
        pnlHeaderLyn.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlUtamaLyn
        ' 
        pnlUtamaLyn.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlUtamaLyn.Controls.Add(pnlTabelCardLyn)
        pnlUtamaLyn.Controls.Add(tlpKpiLyn)
        pnlUtamaLyn.Controls.Add(pnlHeaderLyn)
        pnlUtamaLyn.Dock = DockStyle.Fill
        pnlUtamaLyn.Location = New Point(0, 0)
        pnlUtamaLyn.Margin = New Padding(4, 5, 4, 5)
        pnlUtamaLyn.Name = "pnlUtamaLyn"
        pnlUtamaLyn.Padding = New Padding(32, 31, 32, 31)
        pnlUtamaLyn.Size = New Size(1469, 1035)
        pnlUtamaLyn.TabIndex = 0
        ' 
        ' pnlTabelCardLyn
        ' 
        pnlTabelCardLyn.BackColor = Color.White
        pnlTabelCardLyn.Controls.Add(lblInfoTampilLyn)
        pnlTabelCardLyn.Controls.Add(dgvLayananLyn)
        pnlTabelCardLyn.Controls.Add(pnlToolbarLyn)
        pnlTabelCardLyn.Dock = DockStyle.Fill
        pnlTabelCardLyn.Location = New Point(32, 330)
        pnlTabelCardLyn.Margin = New Padding(4, 5, 4, 5)
        pnlTabelCardLyn.Name = "pnlTabelCardLyn"
        pnlTabelCardLyn.Padding = New Padding(1, 2, 1, 2)
        pnlTabelCardLyn.Size = New Size(1405, 674)
        pnlTabelCardLyn.TabIndex = 2
        ' 
        ' lblInfoTampilLyn
        ' 
        lblInfoTampilLyn.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        lblInfoTampilLyn.Dock = DockStyle.Bottom
        lblInfoTampilLyn.Font = New Font("Segoe UI", 8.25F)
        lblInfoTampilLyn.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblInfoTampilLyn.Location = New Point(1, 620)
        lblInfoTampilLyn.Margin = New Padding(4, 0, 4, 0)
        lblInfoTampilLyn.Name = "lblInfoTampilLyn"
        lblInfoTampilLyn.Padding = New Padding(24, 0, 24, 0)
        lblInfoTampilLyn.Size = New Size(1403, 52)
        lblInfoTampilLyn.TabIndex = 2
        lblInfoTampilLyn.Text = "Menampilkan 0 dari 0 layanan"
        lblInfoTampilLyn.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' dgvLayananLyn
        ' 
        dgvLayananLyn.BackgroundColor = Color.White
        dgvLayananLyn.BorderStyle = BorderStyle.None
        dgvLayananLyn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLayananLyn.Columns.AddRange(New DataGridViewColumn() {colLynNama, colLynKategori, colLynSatuan, colLynHarga, colLynEstimasi, colLynExpress, colLynStatus, colLynAksi, colLynToggle})
        dgvLayananLyn.Dock = DockStyle.Fill
        dgvLayananLyn.Location = New Point(1, 113)
        dgvLayananLyn.Margin = New Padding(4, 5, 4, 5)
        dgvLayananLyn.Name = "dgvLayananLyn"
        dgvLayananLyn.RowHeadersWidth = 51
        dgvLayananLyn.Size = New Size(1403, 559)
        dgvLayananLyn.TabIndex = 1
        ' 
        ' colLynNama
        ' 
        colLynNama.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colLynNama.FillWeight = 22.0F
        colLynNama.HeaderText = "NAMA LAYANAN"
        colLynNama.MinimumWidth = 6
        colLynNama.Name = "colLynNama"
        colLynNama.ReadOnly = True
        colLynNama.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colLynKategori
        ' 
        colLynKategori.HeaderText = "KATEGORI"
        colLynKategori.MinimumWidth = 6
        colLynKategori.Name = "colLynKategori"
        colLynKategori.ReadOnly = True
        colLynKategori.SortMode = DataGridViewColumnSortMode.NotSortable
        colLynKategori.Width = 105
        ' 
        ' colLynSatuan
        ' 
        colLynSatuan.HeaderText = "SATUAN"
        colLynSatuan.MinimumWidth = 6
        colLynSatuan.Name = "colLynSatuan"
        colLynSatuan.ReadOnly = True
        colLynSatuan.SortMode = DataGridViewColumnSortMode.NotSortable
        colLynSatuan.Width = 80
        ' 
        ' colLynHarga
        ' 
        colLynHarga.HeaderText = "HARGA REGULER"
        colLynHarga.MinimumWidth = 6
        colLynHarga.Name = "colLynHarga"
        colLynHarga.ReadOnly = True
        colLynHarga.SortMode = DataGridViewColumnSortMode.NotSortable
        colLynHarga.Width = 125
        ' 
        ' colLynEstimasi
        ' 
        colLynEstimasi.HeaderText = "ESTIMASI"
        colLynEstimasi.MinimumWidth = 6
        colLynEstimasi.Name = "colLynEstimasi"
        colLynEstimasi.ReadOnly = True
        colLynEstimasi.SortMode = DataGridViewColumnSortMode.NotSortable
        colLynEstimasi.Width = 125
        ' 
        ' colLynExpress
        ' 
        colLynExpress.HeaderText = "OPSI EXPRESS"
        colLynExpress.MinimumWidth = 6
        colLynExpress.Name = "colLynExpress"
        colLynExpress.ReadOnly = True
        colLynExpress.SortMode = DataGridViewColumnSortMode.NotSortable
        colLynExpress.Width = 165
        ' 
        ' colLynStatus
        ' 
        colLynStatus.HeaderText = "STATUS"
        colLynStatus.MinimumWidth = 6
        colLynStatus.Name = "colLynStatus"
        colLynStatus.ReadOnly = True
        colLynStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        colLynStatus.Width = 105
        ' 
        ' colLynAksi
        ' 
        colLynAksi.FlatStyle = FlatStyle.Flat
        colLynAksi.HeaderText = "AKSI"
        colLynAksi.MinimumWidth = 6
        colLynAksi.Name = "colLynAksi"
        colLynAksi.ReadOnly = True
        colLynAksi.Text = "Ubah"
        colLynAksi.UseColumnTextForButtonValue = True
        colLynAksi.Width = 82
        ' 
        ' colLynToggle
        ' 
        colLynToggle.FlatStyle = FlatStyle.Flat
        colLynToggle.HeaderText = ""
        colLynToggle.MinimumWidth = 6
        colLynToggle.Name = "colLynToggle"
        colLynToggle.ReadOnly = True
        colLynToggle.Width = 112
        ' 
        ' pnlToolbarLyn
        ' 
        pnlToolbarLyn.BackColor = Color.White
        pnlToolbarLyn.Controls.Add(btnFilterStatusLyn)
        pnlToolbarLyn.Controls.Add(btnFilterKategoriLyn)
        pnlToolbarLyn.Controls.Add(pnlCariWrapLyn)
        pnlToolbarLyn.Dock = DockStyle.Top
        pnlToolbarLyn.Location = New Point(1, 2)
        pnlToolbarLyn.Margin = New Padding(4, 5, 4, 5)
        pnlToolbarLyn.Name = "pnlToolbarLyn"
        pnlToolbarLyn.Padding = New Padding(21, 22, 21, 22)
        pnlToolbarLyn.Size = New Size(1403, 111)
        pnlToolbarLyn.TabIndex = 0
        ' 
        ' btnFilterStatusLyn
        ' 
        btnFilterStatusLyn.BackColor = Color.White
        btnFilterStatusLyn.Cursor = Cursors.Hand
        btnFilterStatusLyn.Dock = DockStyle.Right
        btnFilterStatusLyn.FlatAppearance.BorderSize = 0
        btnFilterStatusLyn.FlatStyle = FlatStyle.Flat
        btnFilterStatusLyn.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnFilterStatusLyn.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnFilterStatusLyn.Location = New Point(969, 22)
        btnFilterStatusLyn.Margin = New Padding(11, 0, 0, 0)
        btnFilterStatusLyn.Name = "btnFilterStatusLyn"
        btnFilterStatusLyn.Size = New Size(200, 67)
        btnFilterStatusLyn.TabIndex = 2
        btnFilterStatusLyn.Text = "Semua Status  ⌄"
        btnFilterStatusLyn.UseVisualStyleBackColor = False
        ' 
        ' btnFilterKategoriLyn
        ' 
        btnFilterKategoriLyn.BackColor = Color.White
        btnFilterKategoriLyn.Cursor = Cursors.Hand
        btnFilterKategoriLyn.Dock = DockStyle.Right
        btnFilterKategoriLyn.FlatAppearance.BorderSize = 0
        btnFilterKategoriLyn.FlatStyle = FlatStyle.Flat
        btnFilterKategoriLyn.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnFilterKategoriLyn.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnFilterKategoriLyn.Location = New Point(1169, 22)
        btnFilterKategoriLyn.Margin = New Padding(4, 5, 4, 5)
        btnFilterKategoriLyn.Name = "btnFilterKategoriLyn"
        btnFilterKategoriLyn.Size = New Size(213, 67)
        btnFilterKategoriLyn.TabIndex = 1
        btnFilterKategoriLyn.Text = "Semua Kategori  ⌄"
        btnFilterKategoriLyn.UseVisualStyleBackColor = False
        ' 
        ' pnlCariWrapLyn
        ' 
        pnlCariWrapLyn.BackColor = Color.White
        pnlCariWrapLyn.Controls.Add(txtCariLayananLyn)
        pnlCariWrapLyn.Dock = DockStyle.Fill
        pnlCariWrapLyn.Location = New Point(21, 22)
        pnlCariWrapLyn.Margin = New Padding(4, 5, 4, 5)
        pnlCariWrapLyn.Name = "pnlCariWrapLyn"
        pnlCariWrapLyn.Padding = New Padding(48, 15, 16, 15)
        pnlCariWrapLyn.Size = New Size(1361, 67)
        pnlCariWrapLyn.TabIndex = 0
        ' 
        ' txtCariLayananLyn
        ' 
        txtCariLayananLyn.BorderStyle = BorderStyle.None
        txtCariLayananLyn.Dock = DockStyle.Fill
        txtCariLayananLyn.Font = New Font("Segoe UI", 9.25F)
        txtCariLayananLyn.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtCariLayananLyn.Location = New Point(48, 15)
        txtCariLayananLyn.Margin = New Padding(4, 5, 4, 5)
        txtCariLayananLyn.Name = "txtCariLayananLyn"
        txtCariLayananLyn.Size = New Size(1297, 21)
        txtCariLayananLyn.TabIndex = 0
        ' 
        ' tlpKpiLyn
        ' 
        tlpKpiLyn.ColumnCount = 4
        tlpKpiLyn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiLyn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiLyn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiLyn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiLyn.Controls.Add(pnlKpiTotalLyn, 0, 0)
        tlpKpiLyn.Controls.Add(pnlKpiAktifLyn, 1, 0)
        tlpKpiLyn.Controls.Add(pnlKpiNonaktifLyn, 2, 0)
        tlpKpiLyn.Controls.Add(pnlKpiExpressLyn, 3, 0)
        tlpKpiLyn.Dock = DockStyle.Top
        tlpKpiLyn.Location = New Point(32, 148)
        tlpKpiLyn.Margin = New Padding(0, 0, 0, 22)
        tlpKpiLyn.Name = "tlpKpiLyn"
        tlpKpiLyn.RowCount = 1
        tlpKpiLyn.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKpiLyn.Size = New Size(1405, 182)
        tlpKpiLyn.TabIndex = 1
        ' 
        ' pnlKpiTotalLyn
        ' 
        pnlKpiTotalLyn.BackColor = Color.White
        pnlKpiTotalLyn.Controls.Add(lblSatuanLynTotal)
        pnlKpiTotalLyn.Controls.Add(lblValLynTotal)
        pnlKpiTotalLyn.Controls.Add(lblJdlLynTotal)
        pnlKpiTotalLyn.Dock = DockStyle.Fill
        pnlKpiTotalLyn.Location = New Point(0, 0)
        pnlKpiTotalLyn.Margin = New Padding(0, 0, 13, 22)
        pnlKpiTotalLyn.Name = "pnlKpiTotalLyn"
        pnlKpiTotalLyn.Size = New Size(338, 160)
        pnlKpiTotalLyn.TabIndex = 0
        ' 
        ' lblSatuanLynTotal
        ' 
        lblSatuanLynTotal.AutoSize = True
        lblSatuanLynTotal.BackColor = Color.White
        lblSatuanLynTotal.Font = New Font("Segoe UI", 8.5F)
        lblSatuanLynTotal.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblSatuanLynTotal.Location = New Point(75, 94)
        lblSatuanLynTotal.Margin = New Padding(4, 0, 4, 0)
        lblSatuanLynTotal.Name = "lblSatuanLynTotal"
        lblSatuanLynTotal.Size = New Size(39, 20)
        lblSatuanLynTotal.TabIndex = 2
        lblSatuanLynTotal.Text = "jenis"
        ' 
        ' lblValLynTotal
        ' 
        lblValLynTotal.AutoSize = True
        lblValLynTotal.BackColor = Color.White
        lblValLynTotal.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValLynTotal.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblValLynTotal.Location = New Point(24, 74)
        lblValLynTotal.Margin = New Padding(4, 0, 4, 0)
        lblValLynTotal.Name = "lblValLynTotal"
        lblValLynTotal.Size = New Size(33, 38)
        lblValLynTotal.TabIndex = 1
        lblValLynTotal.Text = "0"
        ' 
        ' lblJdlLynTotal
        ' 
        lblJdlLynTotal.AutoSize = True
        lblJdlLynTotal.BackColor = Color.White
        lblJdlLynTotal.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblJdlLynTotal.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJdlLynTotal.Location = New Point(24, 25)
        lblJdlLynTotal.Margin = New Padding(4, 0, 4, 0)
        lblJdlLynTotal.Name = "lblJdlLynTotal"
        lblJdlLynTotal.Size = New Size(106, 20)
        lblJdlLynTotal.TabIndex = 0
        lblJdlLynTotal.Text = "Total Layanan"
        ' 
        ' pnlKpiAktifLyn
        ' 
        pnlKpiAktifLyn.BackColor = Color.White
        pnlKpiAktifLyn.Controls.Add(lblKetLynAktif)
        pnlKpiAktifLyn.Controls.Add(lblValLynAktif)
        pnlKpiAktifLyn.Controls.Add(lblTitLynAktif)
        pnlKpiAktifLyn.Dock = DockStyle.Fill
        pnlKpiAktifLyn.Location = New Point(358, 0)
        pnlKpiAktifLyn.Margin = New Padding(7, 0, 7, 22)
        pnlKpiAktifLyn.Name = "pnlKpiAktifLyn"
        pnlKpiAktifLyn.Size = New Size(337, 160)
        pnlKpiAktifLyn.TabIndex = 1
        ' 
        ' lblKetLynAktif
        ' 
        lblKetLynAktif.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        lblKetLynAktif.AutoSize = True
        lblKetLynAktif.BackColor = Color.White
        lblKetLynAktif.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        lblKetLynAktif.ForeColor = Color.FromArgb(CByte(4), CByte(120), CByte(87))
        lblKetLynAktif.Location = New Point(209, 111)
        lblKetLynAktif.Margin = New Padding(4, 0, 4, 0)
        lblKetLynAktif.Name = "lblKetLynAktif"
        lblKetLynAktif.Size = New Size(107, 19)
        lblKetLynAktif.TabIndex = 2
        lblKetLynAktif.Text = "Tampil di kasir"
        ' 
        ' lblValLynAktif
        ' 
        lblValLynAktif.AutoSize = True
        lblValLynAktif.BackColor = Color.White
        lblValLynAktif.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValLynAktif.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblValLynAktif.Location = New Point(24, 74)
        lblValLynAktif.Margin = New Padding(4, 0, 4, 0)
        lblValLynAktif.Name = "lblValLynAktif"
        lblValLynAktif.Size = New Size(33, 38)
        lblValLynAktif.TabIndex = 1
        lblValLynAktif.Text = "0"
        ' 
        ' lblTitLynAktif
        ' 
        lblTitLynAktif.AutoSize = True
        lblTitLynAktif.BackColor = Color.White
        lblTitLynAktif.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblTitLynAktif.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblTitLynAktif.Location = New Point(24, 25)
        lblTitLynAktif.Margin = New Padding(4, 0, 4, 0)
        lblTitLynAktif.Name = "lblTitLynAktif"
        lblTitLynAktif.Size = New Size(106, 20)
        lblTitLynAktif.TabIndex = 0
        lblTitLynAktif.Text = "Layanan Aktif"
        ' 
        ' pnlKpiNonaktifLyn
        ' 
        pnlKpiNonaktifLyn.BackColor = Color.White
        pnlKpiNonaktifLyn.Controls.Add(lblKetLynNonaktif)
        pnlKpiNonaktifLyn.Controls.Add(lblValLynNonaktif)
        pnlKpiNonaktifLyn.Controls.Add(lblTitLynNonaktif)
        pnlKpiNonaktifLyn.Dock = DockStyle.Fill
        pnlKpiNonaktifLyn.Location = New Point(709, 0)
        pnlKpiNonaktifLyn.Margin = New Padding(7, 0, 7, 22)
        pnlKpiNonaktifLyn.Name = "pnlKpiNonaktifLyn"
        pnlKpiNonaktifLyn.Size = New Size(337, 160)
        pnlKpiNonaktifLyn.TabIndex = 2
        ' 
        ' lblKetLynNonaktif
        ' 
        lblKetLynNonaktif.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        lblKetLynNonaktif.AutoSize = True
        lblKetLynNonaktif.BackColor = Color.White
        lblKetLynNonaktif.Font = New Font("Segoe UI", 8.0F)
        lblKetLynNonaktif.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblKetLynNonaktif.Location = New Point(217, 111)
        lblKetLynNonaktif.Margin = New Padding(4, 0, 4, 0)
        lblKetLynNonaktif.Name = "lblKetLynNonaktif"
        lblKetLynNonaktif.Size = New Size(103, 19)
        lblKetLynNonaktif.TabIndex = 2
        lblKetLynNonaktif.Text = "Disembunyikan"
        ' 
        ' lblValLynNonaktif
        ' 
        lblValLynNonaktif.AutoSize = True
        lblValLynNonaktif.BackColor = Color.White
        lblValLynNonaktif.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValLynNonaktif.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblValLynNonaktif.Location = New Point(24, 74)
        lblValLynNonaktif.Margin = New Padding(4, 0, 4, 0)
        lblValLynNonaktif.Name = "lblValLynNonaktif"
        lblValLynNonaktif.Size = New Size(33, 38)
        lblValLynNonaktif.TabIndex = 1
        lblValLynNonaktif.Text = "0"
        ' 
        ' lblTitLynNonaktif
        ' 
        lblTitLynNonaktif.AutoSize = True
        lblTitLynNonaktif.BackColor = Color.White
        lblTitLynNonaktif.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblTitLynNonaktif.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblTitLynNonaktif.Location = New Point(24, 25)
        lblTitLynNonaktif.Margin = New Padding(4, 0, 4, 0)
        lblTitLynNonaktif.Name = "lblTitLynNonaktif"
        lblTitLynNonaktif.Size = New Size(71, 20)
        lblTitLynNonaktif.TabIndex = 0
        lblTitLynNonaktif.Text = "Nonaktif"
        ' 
        ' pnlKpiExpressLyn
        ' 
        pnlKpiExpressLyn.BackColor = Color.White
        pnlKpiExpressLyn.Controls.Add(lblKetLynExpress)
        pnlKpiExpressLyn.Controls.Add(lblValLynExpress)
        pnlKpiExpressLyn.Controls.Add(lblTitLynExpress)
        pnlKpiExpressLyn.Dock = DockStyle.Fill
        pnlKpiExpressLyn.Location = New Point(1066, 0)
        pnlKpiExpressLyn.Margin = New Padding(13, 0, 0, 22)
        pnlKpiExpressLyn.Name = "pnlKpiExpressLyn"
        pnlKpiExpressLyn.Size = New Size(339, 160)
        pnlKpiExpressLyn.TabIndex = 3
        ' 
        ' lblKetLynExpress
        ' 
        lblKetLynExpress.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        lblKetLynExpress.AutoSize = True
        lblKetLynExpress.BackColor = Color.White
        lblKetLynExpress.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        lblKetLynExpress.ForeColor = Color.FromArgb(CByte(146), CByte(64), CByte(14))
        lblKetLynExpress.Location = New Point(224, 111)
        lblKetLynExpress.Margin = New Padding(4, 0, 4, 0)
        lblKetLynExpress.Name = "lblKetLynExpress"
        lblKetLynExpress.Size = New Size(97, 19)
        lblKetLynExpress.TabIndex = 2
        lblKetLynExpress.Text = "Layanan kilat"
        ' 
        ' lblValLynExpress
        ' 
        lblValLynExpress.AutoSize = True
        lblValLynExpress.BackColor = Color.White
        lblValLynExpress.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValLynExpress.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblValLynExpress.Location = New Point(24, 74)
        lblValLynExpress.Margin = New Padding(4, 0, 4, 0)
        lblValLynExpress.Name = "lblValLynExpress"
        lblValLynExpress.Size = New Size(33, 38)
        lblValLynExpress.TabIndex = 1
        lblValLynExpress.Text = "0"
        ' 
        ' lblTitLynExpress
        ' 
        lblTitLynExpress.AutoSize = True
        lblTitLynExpress.BackColor = Color.White
        lblTitLynExpress.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblTitLynExpress.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblTitLynExpress.Location = New Point(24, 25)
        lblTitLynExpress.Margin = New Padding(4, 0, 4, 0)
        lblTitLynExpress.Name = "lblTitLynExpress"
        lblTitLynExpress.Size = New Size(97, 20)
        lblTitLynExpress.TabIndex = 0
        lblTitLynExpress.Text = "Opsi Express"
        ' 
        ' pnlHeaderLyn
        ' 
        pnlHeaderLyn.BackColor = Color.Transparent
        pnlHeaderLyn.Controls.Add(btnTambahLayananLyn)
        pnlHeaderLyn.Controls.Add(lblSubjudulLyn)
        pnlHeaderLyn.Controls.Add(lblJudulLyn)
        pnlHeaderLyn.Dock = DockStyle.Top
        pnlHeaderLyn.Location = New Point(32, 31)
        pnlHeaderLyn.Margin = New Padding(4, 5, 4, 5)
        pnlHeaderLyn.Name = "pnlHeaderLyn"
        pnlHeaderLyn.Size = New Size(1405, 117)
        pnlHeaderLyn.TabIndex = 0
        ' 
        ' btnTambahLayananLyn
        ' 
        btnTambahLayananLyn.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambahLayananLyn.BackColor = Color.FromArgb(CByte(79), CByte(70), CByte(229))
        btnTambahLayananLyn.Cursor = Cursors.Hand
        btnTambahLayananLyn.FlatAppearance.BorderSize = 0
        btnTambahLayananLyn.FlatStyle = FlatStyle.Flat
        btnTambahLayananLyn.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        btnTambahLayananLyn.ForeColor = Color.White
        btnTambahLayananLyn.Location = New Point(1200, 9)
        btnTambahLayananLyn.Margin = New Padding(4, 5, 4, 5)
        btnTambahLayananLyn.Name = "btnTambahLayananLyn"
        btnTambahLayananLyn.Size = New Size(205, 65)
        btnTambahLayananLyn.TabIndex = 2
        btnTambahLayananLyn.Text = "+ Tambah Layanan"
        btnTambahLayananLyn.UseVisualStyleBackColor = False
        ' 
        ' lblSubjudulLyn
        ' 
        lblSubjudulLyn.AutoSize = True
        lblSubjudulLyn.Font = New Font("Segoe UI", 9.25F)
        lblSubjudulLyn.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudulLyn.Location = New Point(0, 55)
        lblSubjudulLyn.Margin = New Padding(4, 0, 4, 0)
        lblSubjudulLyn.Name = "lblSubjudulLyn"
        lblSubjudulLyn.Size = New Size(553, 21)
        lblSubjudulLyn.TabIndex = 1
        lblSubjudulLyn.Text = "Kelola jenis layanan, tarif reguler, opsi express, dan estimasi durasi pengerjaan."
        ' 
        ' lblJudulLyn
        ' 
        lblJudulLyn.AutoSize = True
        lblJudulLyn.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblJudulLyn.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulLyn.Location = New Point(0, 3)
        lblJudulLyn.Margin = New Padding(4, 0, 4, 0)
        lblJudulLyn.Name = "lblJudulLyn"
        lblJudulLyn.Size = New Size(216, 37)
        lblJudulLyn.TabIndex = 0
        lblJudulLyn.Text = "Layanan & Harga"
        ' 
        ' LayananAdmin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1469, 1035)
        Controls.Add(pnlUtamaLyn)
        Margin = New Padding(4, 5, 4, 5)
        Name = "LayananAdmin"
        pnlUtamaLyn.ResumeLayout(False)
        pnlTabelCardLyn.ResumeLayout(False)
        CType(dgvLayananLyn, ComponentModel.ISupportInitialize).EndInit()
        pnlToolbarLyn.ResumeLayout(False)
        pnlCariWrapLyn.ResumeLayout(False)
        pnlCariWrapLyn.PerformLayout()
        tlpKpiLyn.ResumeLayout(False)
        pnlKpiTotalLyn.ResumeLayout(False)
        pnlKpiTotalLyn.PerformLayout()
        pnlKpiAktifLyn.ResumeLayout(False)
        pnlKpiAktifLyn.PerformLayout()
        pnlKpiNonaktifLyn.ResumeLayout(False)
        pnlKpiNonaktifLyn.PerformLayout()
        pnlKpiExpressLyn.ResumeLayout(False)
        pnlKpiExpressLyn.PerformLayout()
        pnlHeaderLyn.ResumeLayout(False)
        pnlHeaderLyn.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlUtamaLyn As Panel
    Friend WithEvents pnlHeaderLyn As Panel
    Friend WithEvents lblJudulLyn As Label
    Friend WithEvents lblSubjudulLyn As Label
    Friend WithEvents btnTambahLayananLyn As Button
    Friend WithEvents tlpKpiLyn As TableLayoutPanel
    Friend WithEvents pnlKpiTotalLyn As Panel
    Friend WithEvents lblJdlLynTotal As Label
    Friend WithEvents lblValLynTotal As Label
    Friend WithEvents lblSatuanLynTotal As Label
    Friend WithEvents pnlKpiAktifLyn As Panel
    Friend WithEvents lblTitLynAktif As Label
    Friend WithEvents lblValLynAktif As Label
    Friend WithEvents lblKetLynAktif As Label
    Friend WithEvents pnlKpiNonaktifLyn As Panel
    Friend WithEvents lblTitLynNonaktif As Label
    Friend WithEvents lblValLynNonaktif As Label
    Friend WithEvents lblKetLynNonaktif As Label
    Friend WithEvents pnlKpiExpressLyn As Panel
    Friend WithEvents lblTitLynExpress As Label
    Friend WithEvents lblValLynExpress As Label
    Friend WithEvents lblKetLynExpress As Label
    Friend WithEvents pnlTabelCardLyn As Panel
    Friend WithEvents pnlToolbarLyn As Panel
    Friend WithEvents pnlCariWrapLyn As Panel
    Friend WithEvents txtCariLayananLyn As TextBox
    Friend WithEvents btnFilterKategoriLyn As Button
    Friend WithEvents btnFilterStatusLyn As Button
    Friend WithEvents dgvLayananLyn As DataGridView
    Friend WithEvents lblInfoTampilLyn As Label
    Friend WithEvents colLynNama As DataGridViewTextBoxColumn
    Friend WithEvents colLynKategori As DataGridViewTextBoxColumn
    Friend WithEvents colLynSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colLynHarga As DataGridViewTextBoxColumn
    Friend WithEvents colLynEstimasi As DataGridViewTextBoxColumn
    Friend WithEvents colLynExpress As DataGridViewTextBoxColumn
    Friend WithEvents colLynStatus As DataGridViewTextBoxColumn
    Friend WithEvents colLynAksi As DataGridViewButtonColumn
    Friend WithEvents colLynToggle As DataGridViewButtonColumn

End Class