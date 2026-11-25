<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DashboardAdmin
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
        tlpRootDash99 = New TableLayoutPanel()
        pnlHeaderDash99 = New Panel()
        flpFilterDash99 = New FlowLayoutPanel()
        btnFilter7Hari99 = New Button()
        btnFilter30Hari99 = New Button()
        btnFilterBulan99 = New Button()
        lblSubJudulDash99 = New Label()
        lblJudulDash99 = New Label()
        tlpKpiRow99 = New TableLayoutPanel()
        pnlKpiPemasukan99 = New Panel()
        lblKetPemasukan99 = New Label()
        lblValPemasukan99 = New Label()
        lblTitPemasukan99 = New Label()
        pnlKpiPengeluaran99 = New Panel()
        lblKetPengeluaran99 = New Label()
        lblValPengeluaran99 = New Label()
        lblTitPengeluaran99 = New Label()
        pnlKpiLaba99 = New Panel()
        lblKetLaba99 = New Label()
        lblValLaba99 = New Label()
        lblTitLaba99 = New Label()
        pnlKpiPesanan99 = New Panel()
        lblKetPesanan99 = New Label()
        lblValPesanan99 = New Label()
        lblTitPesanan99 = New Label()
        tlpMidRow99 = New TableLayoutPanel()
        pnlChartCard99 = New Panel()
        picChartCanvas99 = New PictureBox()
        lblLegendaChart99 = New Label()
        lblSubChart99 = New Label()
        lblTitChart99 = New Label()
        pnlStatusCard99 = New Panel()
        btnLihatSemuaTrx99 = New Button()
        lblKetPelanggan7H99 = New Label()
        pnlProgressStatus99 = New Panel()
        lblValDiambil99 = New Label()
        lblTitDiambil99 = New Label()
        lblValProses99 = New Label()
        lblTitProses99 = New Label()
        lblTitStatus99 = New Label()
        tlpBotRow99 = New TableLayoutPanel()
        pnlTabelCard99 = New Panel()
        dgvPesananTerdekat99 = New DataGridView()
        colIdTrx99 = New DataGridViewTextBoxColumn()
        colPelanggan99 = New DataGridViewTextBoxColumn()
        colLayanan99 = New DataGridViewTextBoxColumn()
        colEstimasi99 = New DataGridViewTextBoxColumn()
        colTotal99 = New DataGridViewTextBoxColumn()
        colStatus99 = New DataGridViewTextBoxColumn()
        lblLinkLihatSemua99 = New Label()
        lblTitPesananTerdekat99 = New Label()
        pnlStokCard99 = New Panel()
        btnTambahStokDash99 = New Button()
        pbStok399 = New ProgressBar()
        lblValStok399 = New Label()
        lblNamaStok399 = New Label()
        pbStok299 = New ProgressBar()
        lblValStok299 = New Label()
        lblNamaStok299 = New Label()
        pbStok199 = New ProgressBar()
        lblValStok199 = New Label()
        lblNamaStok199 = New Label()
        lblBadgeStokCount99 = New Label()
        lblTitStokMenipis99 = New Label()
        tlpRootDash99.SuspendLayout()
        pnlHeaderDash99.SuspendLayout()
        flpFilterDash99.SuspendLayout()
        tlpKpiRow99.SuspendLayout()
        pnlKpiPemasukan99.SuspendLayout()
        pnlKpiPengeluaran99.SuspendLayout()
        pnlKpiLaba99.SuspendLayout()
        pnlKpiPesanan99.SuspendLayout()
        tlpMidRow99.SuspendLayout()
        pnlChartCard99.SuspendLayout()
        CType(picChartCanvas99, ComponentModel.ISupportInitialize).BeginInit()
        pnlStatusCard99.SuspendLayout()
        tlpBotRow99.SuspendLayout()
        pnlTabelCard99.SuspendLayout()
        CType(dgvPesananTerdekat99, ComponentModel.ISupportInitialize).BeginInit()
        pnlStokCard99.SuspendLayout()
        SuspendLayout()
        ' 
        ' tlpRootDash99
        ' 
        tlpRootDash99.BackColor = Color.FromArgb(CByte(244), CByte(245), CByte(248))
        tlpRootDash99.ColumnCount = 1
        tlpRootDash99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpRootDash99.Controls.Add(pnlHeaderDash99, 0, 0)
        tlpRootDash99.Controls.Add(tlpKpiRow99, 0, 1)
        tlpRootDash99.Controls.Add(tlpMidRow99, 0, 2)
        tlpRootDash99.Controls.Add(tlpBotRow99, 0, 3)
        tlpRootDash99.Dock = DockStyle.Top
        tlpRootDash99.Location = New Point(0, 0)
        tlpRootDash99.Margin = New Padding(3, 4, 3, 4)
        tlpRootDash99.Name = "tlpRootDash99"
        tlpRootDash99.Padding = New Padding(27, 24, 27, 32)
        tlpRootDash99.RowCount = 4
        tlpRootDash99.RowStyles.Add(New RowStyle(SizeType.Absolute, 96.0F))
        tlpRootDash99.RowStyles.Add(New RowStyle(SizeType.Absolute, 173.0F))
        tlpRootDash99.RowStyles.Add(New RowStyle(SizeType.Absolute, 367.0F))
        tlpRootDash99.RowStyles.Add(New RowStyle(SizeType.Absolute, 340.0F))
        tlpRootDash99.Size = New Size(1326, 1032)
        tlpRootDash99.TabIndex = 0
        ' 
        ' pnlHeaderDash99
        ' 
        pnlHeaderDash99.Controls.Add(flpFilterDash99)
        pnlHeaderDash99.Controls.Add(lblSubJudulDash99)
        pnlHeaderDash99.Controls.Add(lblJudulDash99)
        pnlHeaderDash99.Dock = DockStyle.Fill
        pnlHeaderDash99.Location = New Point(27, 24)
        pnlHeaderDash99.Margin = New Padding(0)
        pnlHeaderDash99.Name = "pnlHeaderDash99"
        pnlHeaderDash99.Size = New Size(1272, 96)
        pnlHeaderDash99.TabIndex = 0
        ' 
        ' flpFilterDash99
        ' 
        flpFilterDash99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        flpFilterDash99.Controls.Add(btnFilter7Hari99)
        flpFilterDash99.Controls.Add(btnFilter30Hari99)
        flpFilterDash99.Controls.Add(btnFilterBulan99)
        flpFilterDash99.Location = New Point(787, 16)
        flpFilterDash99.Margin = New Padding(3, 4, 3, 4)
        flpFilterDash99.Name = "flpFilterDash99"
        flpFilterDash99.Size = New Size(485, 53)
        flpFilterDash99.TabIndex = 2
        ' 
        ' btnFilter7Hari99
        ' 
        btnFilter7Hari99.BackColor = Color.FromArgb(CByte(108), CByte(60), CByte(233))
        btnFilter7Hari99.FlatAppearance.BorderSize = 0
        btnFilter7Hari99.FlatStyle = FlatStyle.Flat
        btnFilter7Hari99.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnFilter7Hari99.ForeColor = Color.White
        btnFilter7Hari99.Location = New Point(3, 4)
        btnFilter7Hari99.Margin = New Padding(3, 4, 3, 4)
        btnFilter7Hari99.Name = "btnFilter7Hari99"
        btnFilter7Hari99.Size = New Size(128, 43)
        btnFilter7Hari99.TabIndex = 0
        btnFilter7Hari99.Text = "7 hari terakhir"
        btnFilter7Hari99.UseVisualStyleBackColor = False
        ' 
        ' btnFilter30Hari99
        ' 
        btnFilter30Hari99.BackColor = Color.White
        btnFilter30Hari99.FlatAppearance.BorderColor = Color.FromArgb(CByte(225), CByte(228), CByte(235))
        btnFilter30Hari99.FlatStyle = FlatStyle.Flat
        btnFilter30Hari99.Font = New Font("Segoe UI", 8.5F)
        btnFilter30Hari99.ForeColor = Color.FromArgb(CByte(70), CByte(75), CByte(90))
        btnFilter30Hari99.Location = New Point(137, 4)
        btnFilter30Hari99.Margin = New Padding(3, 4, 3, 4)
        btnFilter30Hari99.Name = "btnFilter30Hari99"
        btnFilter30Hari99.Size = New Size(94, 43)
        btnFilter30Hari99.TabIndex = 1
        btnFilter30Hari99.Text = "30 hari"
        btnFilter30Hari99.UseVisualStyleBackColor = False
        ' 
        ' btnFilterBulan99
        ' 
        btnFilterBulan99.BackColor = Color.White
        btnFilterBulan99.FlatAppearance.BorderColor = Color.FromArgb(CByte(225), CByte(228), CByte(235))
        btnFilterBulan99.FlatStyle = FlatStyle.Flat
        btnFilterBulan99.Font = New Font("Segoe UI", 8.5F)
        btnFilterBulan99.ForeColor = Color.FromArgb(CByte(70), CByte(75), CByte(90))
        btnFilterBulan99.Location = New Point(237, 4)
        btnFilterBulan99.Margin = New Padding(3, 4, 3, 4)
        btnFilterBulan99.Name = "btnFilterBulan99"
        btnFilterBulan99.Size = New Size(101, 43)
        btnFilterBulan99.TabIndex = 2
        btnFilterBulan99.Text = "Bulan ini"
        btnFilterBulan99.UseVisualStyleBackColor = False
        ' 
        ' lblSubJudulDash99
        ' 
        lblSubJudulDash99.AutoSize = True
        lblSubJudulDash99.Font = New Font("Segoe UI", 9.5F)
        lblSubJudulDash99.ForeColor = Color.FromArgb(CByte(120), CByte(125), CByte(140))
        lblSubJudulDash99.Location = New Point(2, 51)
        lblSubJudulDash99.Name = "lblSubJudulDash99"
        lblSubJudulDash99.Size = New Size(206, 21)
        lblSubJudulDash99.TabIndex = 1
        lblSubJudulDash99.Text = "Selamat datang, Elly Giovani"
        ' 
        ' lblJudulDash99
        ' 
        lblJudulDash99.AutoSize = True
        lblJudulDash99.Font = New Font("Segoe UI", 17.0F, FontStyle.Bold)
        lblJudulDash99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblJudulDash99.Location = New Point(0, 5)
        lblJudulDash99.Name = "lblJudulDash99"
        lblJudulDash99.Size = New Size(166, 40)
        lblJudulDash99.TabIndex = 0
        lblJudulDash99.Text = "Dashboard"
        ' 
        ' tlpKpiRow99
        ' 
        tlpKpiRow99.ColumnCount = 4
        tlpKpiRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKpiRow99.Controls.Add(pnlKpiPemasukan99, 0, 0)
        tlpKpiRow99.Controls.Add(pnlKpiPengeluaran99, 1, 0)
        tlpKpiRow99.Controls.Add(pnlKpiLaba99, 2, 0)
        tlpKpiRow99.Controls.Add(pnlKpiPesanan99, 3, 0)
        tlpKpiRow99.Dock = DockStyle.Fill
        tlpKpiRow99.Location = New Point(27, 120)
        tlpKpiRow99.Margin = New Padding(0, 0, 0, 19)
        tlpKpiRow99.Name = "tlpKpiRow99"
        tlpKpiRow99.RowCount = 1
        tlpKpiRow99.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKpiRow99.Size = New Size(1272, 154)
        tlpKpiRow99.TabIndex = 1
        ' 
        ' pnlKpiPemasukan99
        ' 
        pnlKpiPemasukan99.BackColor = Color.Transparent
        pnlKpiPemasukan99.Controls.Add(lblKetPemasukan99)
        pnlKpiPemasukan99.Controls.Add(lblValPemasukan99)
        pnlKpiPemasukan99.Controls.Add(lblTitPemasukan99)
        pnlKpiPemasukan99.Dock = DockStyle.Fill
        pnlKpiPemasukan99.Location = New Point(0, 0)
        pnlKpiPemasukan99.Margin = New Padding(0, 0, 11, 0)
        pnlKpiPemasukan99.Name = "pnlKpiPemasukan99"
        pnlKpiPemasukan99.Padding = New Padding(18, 19, 18, 16)
        pnlKpiPemasukan99.Size = New Size(307, 154)
        pnlKpiPemasukan99.TabIndex = 0
        ' 
        ' lblKetPemasukan99
        ' 
        lblKetPemasukan99.AutoSize = True
        lblKetPemasukan99.Font = New Font("Segoe UI", 8.0F)
        lblKetPemasukan99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetPemasukan99.Location = New Point(18, 104)
        lblKetPemasukan99.Name = "lblKetPemasukan99"
        lblKetPemasukan99.Size = New Size(142, 19)
        lblKetPemasukan99.TabIndex = 0
        lblKetPemasukan99.Text = "Dari transaksi laundry"
        ' 
        ' lblValPemasukan99
        ' 
        lblValPemasukan99.AutoSize = True
        lblValPemasukan99.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValPemasukan99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValPemasukan99.Location = New Point(17, 51)
        lblValPemasukan99.Name = "lblValPemasukan99"
        lblValPemasukan99.Size = New Size(188, 38)
        lblValPemasukan99.TabIndex = 1
        lblValPemasukan99.Text = "Rp 4.850.000"
        ' 
        ' lblTitPemasukan99
        ' 
        lblTitPemasukan99.AutoSize = True
        lblTitPemasukan99.Font = New Font("Segoe UI", 8.5F)
        lblTitPemasukan99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitPemasukan99.Location = New Point(18, 19)
        lblTitPemasukan99.Name = "lblTitPemasukan99"
        lblTitPemasukan99.Size = New Size(95, 20)
        lblTitPemasukan99.TabIndex = 2
        lblTitPemasukan99.Text = "● Pemasukan"
        ' 
        ' pnlKpiPengeluaran99
        ' 
        pnlKpiPengeluaran99.BackColor = Color.Transparent
        pnlKpiPengeluaran99.Controls.Add(lblKetPengeluaran99)
        pnlKpiPengeluaran99.Controls.Add(lblValPengeluaran99)
        pnlKpiPengeluaran99.Controls.Add(lblTitPengeluaran99)
        pnlKpiPengeluaran99.Dock = DockStyle.Fill
        pnlKpiPengeluaran99.Location = New Point(325, 0)
        pnlKpiPengeluaran99.Margin = New Padding(7, 0, 7, 0)
        pnlKpiPengeluaran99.Name = "pnlKpiPengeluaran99"
        pnlKpiPengeluaran99.Padding = New Padding(18, 19, 18, 16)
        pnlKpiPengeluaran99.Size = New Size(304, 154)
        pnlKpiPengeluaran99.TabIndex = 1
        ' 
        ' lblKetPengeluaran99
        ' 
        lblKetPengeluaran99.AutoSize = True
        lblKetPengeluaran99.Font = New Font("Segoe UI", 8.0F)
        lblKetPengeluaran99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetPengeluaran99.Location = New Point(18, 104)
        lblKetPengeluaran99.Name = "lblKetPengeluaran99"
        lblKetPengeluaran99.Size = New Size(131, 19)
        lblKetPengeluaran99.TabIndex = 0
        lblKetPengeluaran99.Text = "Dari pembelian stok"
        ' 
        ' lblValPengeluaran99
        ' 
        lblValPengeluaran99.AutoSize = True
        lblValPengeluaran99.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValPengeluaran99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValPengeluaran99.Location = New Point(17, 51)
        lblValPengeluaran99.Name = "lblValPengeluaran99"
        lblValPengeluaran99.Size = New Size(188, 38)
        lblValPengeluaran99.TabIndex = 1
        lblValPengeluaran99.Text = "Rp 1.620.000"
        ' 
        ' lblTitPengeluaran99
        ' 
        lblTitPengeluaran99.AutoSize = True
        lblTitPengeluaran99.Font = New Font("Segoe UI", 8.5F)
        lblTitPengeluaran99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitPengeluaran99.Location = New Point(18, 19)
        lblTitPengeluaran99.Name = "lblTitPengeluaran99"
        lblTitPengeluaran99.Size = New Size(103, 20)
        lblTitPengeluaran99.TabIndex = 2
        lblTitPengeluaran99.Text = "● Pengeluaran"
        ' 
        ' pnlKpiLaba99
        ' 
        pnlKpiLaba99.BackColor = Color.Transparent
        pnlKpiLaba99.Controls.Add(lblKetLaba99)
        pnlKpiLaba99.Controls.Add(lblValLaba99)
        pnlKpiLaba99.Controls.Add(lblTitLaba99)
        pnlKpiLaba99.Dock = DockStyle.Fill
        pnlKpiLaba99.Location = New Point(643, 0)
        pnlKpiLaba99.Margin = New Padding(7, 0, 7, 0)
        pnlKpiLaba99.Name = "pnlKpiLaba99"
        pnlKpiLaba99.Padding = New Padding(18, 19, 18, 16)
        pnlKpiLaba99.Size = New Size(304, 154)
        pnlKpiLaba99.TabIndex = 2
        ' 
        ' lblKetLaba99
        ' 
        lblKetLaba99.AutoSize = True
        lblKetLaba99.Font = New Font("Segoe UI", 8.0F)
        lblKetLaba99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetLaba99.Location = New Point(18, 104)
        lblKetLaba99.Name = "lblKetLaba99"
        lblKetLaba99.Size = New Size(159, 19)
        lblKetLaba99.TabIndex = 0
        lblKetLaba99.Text = "Pemasukan-Pengeluaran"
        ' 
        ' lblValLaba99
        ' 
        lblValLaba99.AutoSize = True
        lblValLaba99.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValLaba99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValLaba99.Location = New Point(17, 51)
        lblValLaba99.Name = "lblValLaba99"
        lblValLaba99.Size = New Size(188, 38)
        lblValLaba99.TabIndex = 1
        lblValLaba99.Text = "Rp 3.230.000"
        ' 
        ' lblTitLaba99
        ' 
        lblTitLaba99.AutoSize = True
        lblTitLaba99.Font = New Font("Segoe UI", 8.5F)
        lblTitLaba99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitLaba99.Location = New Point(18, 19)
        lblTitLaba99.Name = "lblTitLaba99"
        lblTitLaba99.Size = New Size(98, 20)
        lblTitLaba99.TabIndex = 2
        lblTitLaba99.Text = "● Laba bersih"
        ' 
        ' pnlKpiPesanan99
        ' 
        pnlKpiPesanan99.BackColor = Color.Transparent
        pnlKpiPesanan99.Controls.Add(lblKetPesanan99)
        pnlKpiPesanan99.Controls.Add(lblValPesanan99)
        pnlKpiPesanan99.Controls.Add(lblTitPesanan99)
        pnlKpiPesanan99.Dock = DockStyle.Fill
        pnlKpiPesanan99.Location = New Point(965, 0)
        pnlKpiPesanan99.Margin = New Padding(11, 0, 0, 0)
        pnlKpiPesanan99.Name = "pnlKpiPesanan99"
        pnlKpiPesanan99.Padding = New Padding(18, 19, 18, 16)
        pnlKpiPesanan99.Size = New Size(307, 154)
        pnlKpiPesanan99.TabIndex = 3
        ' 
        ' lblKetPesanan99
        ' 
        lblKetPesanan99.AutoSize = True
        lblKetPesanan99.Font = New Font("Segoe UI", 8.0F)
        lblKetPesanan99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblKetPesanan99.Location = New Point(18, 104)
        lblKetPesanan99.Name = "lblKetPesanan99"
        lblKetPesanan99.Size = New Size(122, 19)
        lblKetPesanan99.TabIndex = 0
        lblKetPesanan99.Text = "Dari 24 pelanggan"
        ' 
        ' lblValPesanan99
        ' 
        lblValPesanan99.AutoSize = True
        lblValPesanan99.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblValPesanan99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValPesanan99.Location = New Point(17, 51)
        lblValPesanan99.Name = "lblValPesanan99"
        lblValPesanan99.Size = New Size(49, 38)
        lblValPesanan99.TabIndex = 1
        lblValPesanan99.Text = "38"
        ' 
        ' lblTitPesanan99
        ' 
        lblTitPesanan99.AutoSize = True
        lblTitPesanan99.Font = New Font("Segoe UI", 8.5F)
        lblTitPesanan99.ForeColor = Color.FromArgb(CByte(110), CByte(115), CByte(130))
        lblTitPesanan99.Location = New Point(18, 19)
        lblTitPesanan99.Name = "lblTitPesanan99"
        lblTitPesanan99.Size = New Size(114, 20)
        lblTitPesanan99.TabIndex = 2
        lblTitPesanan99.Text = "● Total pesanan"
        ' 
        ' tlpMidRow99
        ' 
        tlpMidRow99.ColumnCount = 2
        tlpMidRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.0F))
        tlpMidRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        tlpMidRow99.Controls.Add(pnlChartCard99, 0, 0)
        tlpMidRow99.Controls.Add(pnlStatusCard99, 1, 0)
        tlpMidRow99.Dock = DockStyle.Fill
        tlpMidRow99.Location = New Point(27, 293)
        tlpMidRow99.Margin = New Padding(0, 0, 0, 19)
        tlpMidRow99.Name = "tlpMidRow99"
        tlpMidRow99.RowCount = 1
        tlpMidRow99.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpMidRow99.Size = New Size(1272, 348)
        tlpMidRow99.TabIndex = 2
        ' 
        ' pnlChartCard99
        ' 
        pnlChartCard99.BackColor = Color.Transparent
        pnlChartCard99.Controls.Add(picChartCanvas99)
        pnlChartCard99.Controls.Add(lblLegendaChart99)
        pnlChartCard99.Controls.Add(lblSubChart99)
        pnlChartCard99.Controls.Add(lblTitChart99)
        pnlChartCard99.Dock = DockStyle.Fill
        pnlChartCard99.Location = New Point(0, 0)
        pnlChartCard99.Margin = New Padding(0, 0, 9, 0)
        pnlChartCard99.Name = "pnlChartCard99"
        pnlChartCard99.Padding = New Padding(21, 19, 21, 19)
        pnlChartCard99.Size = New Size(830, 348)
        pnlChartCard99.TabIndex = 0
        ' 
        ' picChartCanvas99
        ' 
        picChartCanvas99.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        picChartCanvas99.BackColor = Color.White
        picChartCanvas99.Location = New Point(21, 75)
        picChartCanvas99.Margin = New Padding(3, 4, 3, 4)
        picChartCanvas99.Name = "picChartCanvas99"
        picChartCanvas99.Size = New Size(788, 253)
        picChartCanvas99.TabIndex = 3
        picChartCanvas99.TabStop = False
        ' 
        ' lblLegendaChart99
        ' 
        lblLegendaChart99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblLegendaChart99.AutoSize = True
        lblLegendaChart99.Font = New Font("Segoe UI", 8.5F)
        lblLegendaChart99.ForeColor = Color.FromArgb(CByte(100), CByte(105), CByte(120))
        lblLegendaChart99.Location = New Point(611, 21)
        lblLegendaChart99.Name = "lblLegendaChart99"
        lblLegendaChart99.Size = New Size(201, 20)
        lblLegendaChart99.TabIndex = 4
        lblLegendaChart99.Text = "● Pemasukan   ● Pengeluaran"
        ' 
        ' lblSubChart99
        ' 
        lblSubChart99.AutoSize = True
        lblSubChart99.Font = New Font("Segoe UI", 8.0F)
        lblSubChart99.ForeColor = Color.FromArgb(CByte(145), CByte(150), CByte(165))
        lblSubChart99.Location = New Point(21, 47)
        lblSubChart99.Name = "lblSubChart99"
        lblSubChart99.Size = New Size(214, 19)
        lblSubChart99.TabIndex = 5
        lblSubChart99.Text = "7 hari terakhir · dalam ribu rupiah"
        ' 
        ' lblTitChart99
        ' 
        lblTitChart99.AutoSize = True
        lblTitChart99.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblTitChart99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblTitChart99.Location = New Point(21, 19)
        lblTitChart99.Name = "lblTitChart99"
        lblTitChart99.Size = New Size(257, 25)
        lblTitChart99.TabIndex = 6
        lblTitChart99.Text = "Pemasukan dan pengeluaran"
        ' 
        ' pnlStatusCard99
        ' 
        pnlStatusCard99.BackColor = Color.Transparent
        pnlStatusCard99.Controls.Add(btnLihatSemuaTrx99)
        pnlStatusCard99.Controls.Add(lblKetPelanggan7H99)
        pnlStatusCard99.Controls.Add(pnlProgressStatus99)
        pnlStatusCard99.Controls.Add(lblValDiambil99)
        pnlStatusCard99.Controls.Add(lblTitDiambil99)
        pnlStatusCard99.Controls.Add(lblValProses99)
        pnlStatusCard99.Controls.Add(lblTitProses99)
        pnlStatusCard99.Controls.Add(lblTitStatus99)
        pnlStatusCard99.Dock = DockStyle.Fill
        pnlStatusCard99.Location = New Point(848, 0)
        pnlStatusCard99.Margin = New Padding(9, 0, 0, 0)
        pnlStatusCard99.Name = "pnlStatusCard99"
        pnlStatusCard99.Padding = New Padding(21, 19, 21, 19)
        pnlStatusCard99.Size = New Size(424, 348)
        pnlStatusCard99.TabIndex = 1
        ' 
        ' btnLihatSemuaTrx99
        ' 
        btnLihatSemuaTrx99.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        btnLihatSemuaTrx99.BackColor = Color.White
        btnLihatSemuaTrx99.FlatAppearance.BorderColor = Color.FromArgb(CByte(220), CByte(224), CByte(232))
        btnLihatSemuaTrx99.FlatStyle = FlatStyle.Flat
        btnLihatSemuaTrx99.Font = New Font("Segoe UI", 9.0F)
        btnLihatSemuaTrx99.ForeColor = Color.FromArgb(CByte(45), CByte(50), CByte(65))
        btnLihatSemuaTrx99.Location = New Point(21, 275)
        btnLihatSemuaTrx99.Margin = New Padding(3, 4, 3, 4)
        btnLihatSemuaTrx99.Name = "btnLihatSemuaTrx99"
        btnLihatSemuaTrx99.Size = New Size(383, 48)
        btnLihatSemuaTrx99.TabIndex = 7
        btnLihatSemuaTrx99.Text = "Lihat semua transaksi"
        btnLihatSemuaTrx99.UseVisualStyleBackColor = False
        ' 
        ' lblKetPelanggan7H99
        ' 
        lblKetPelanggan7H99.AutoSize = True
        lblKetPelanggan7H99.Font = New Font("Segoe UI", 8.5F)
        lblKetPelanggan7H99.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblKetPelanggan7H99.Location = New Point(21, 173)
        lblKetPelanggan7H99.Name = "lblKetPelanggan7H99"
        lblKetPelanggan7H99.Size = New Size(239, 20)
        lblKetPelanggan7H99.TabIndex = 8
        lblKetPelanggan7H99.Text = "Pelanggan 7 hari terakhir: 24 orang"
        ' 
        ' pnlProgressStatus99
        ' 
        pnlProgressStatus99.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlProgressStatus99.BackColor = Color.White
        pnlProgressStatus99.Location = New Point(21, 144)
        pnlProgressStatus99.Margin = New Padding(3, 4, 3, 4)
        pnlProgressStatus99.Name = "pnlProgressStatus99"
        pnlProgressStatus99.Size = New Size(383, 11)
        pnlProgressStatus99.TabIndex = 5
        ' 
        ' lblValDiambil99
        ' 
        lblValDiambil99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblValDiambil99.AutoSize = True
        lblValDiambil99.Font = New Font("Segoe UI", 17.0F, FontStyle.Bold)
        lblValDiambil99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValDiambil99.Location = New Point(360, 87)
        lblValDiambil99.Name = "lblValDiambil99"
        lblValDiambil99.Size = New Size(51, 40)
        lblValDiambil99.TabIndex = 9
        lblValDiambil99.Text = "29"
        ' 
        ' lblTitDiambil99
        ' 
        lblTitDiambil99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblTitDiambil99.AutoSize = True
        lblTitDiambil99.Font = New Font("Segoe UI", 8.5F)
        lblTitDiambil99.ForeColor = Color.FromArgb(CByte(130), CByte(135), CByte(150))
        lblTitDiambil99.Location = New Point(349, 64)
        lblTitDiambil99.Name = "lblTitDiambil99"
        lblTitDiambil99.Size = New Size(62, 20)
        lblTitDiambil99.TabIndex = 10
        lblTitDiambil99.Text = "Diambil"
        ' 
        ' lblValProses99
        ' 
        lblValProses99.AutoSize = True
        lblValProses99.Font = New Font("Segoe UI", 17.0F, FontStyle.Bold)
        lblValProses99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblValProses99.Location = New Point(19, 87)
        lblValProses99.Name = "lblValProses99"
        lblValProses99.Size = New Size(34, 40)
        lblValProses99.TabIndex = 11
        lblValProses99.Text = "9"
        ' 
        ' lblTitProses99
        ' 
        lblTitProses99.AutoSize = True
        lblTitProses99.Font = New Font("Segoe UI", 8.5F)
        lblTitProses99.ForeColor = Color.FromArgb(CByte(130), CByte(135), CByte(150))
        lblTitProses99.Location = New Point(21, 64)
        lblTitProses99.Name = "lblTitProses99"
        lblTitProses99.Size = New Size(100, 20)
        lblTitProses99.TabIndex = 12
        lblTitProses99.Text = "Dalam proses"
        ' 
        ' lblTitStatus99
        ' 
        lblTitStatus99.AutoSize = True
        lblTitStatus99.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblTitStatus99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblTitStatus99.Location = New Point(21, 19)
        lblTitStatus99.Name = "lblTitStatus99"
        lblTitStatus99.Size = New Size(141, 25)
        lblTitStatus99.TabIndex = 13
        lblTitStatus99.Text = "Status pesanan"
        ' 
        ' tlpBotRow99
        ' 
        tlpBotRow99.ColumnCount = 2
        tlpBotRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.0F))
        tlpBotRow99.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        tlpBotRow99.Controls.Add(pnlTabelCard99, 0, 0)
        tlpBotRow99.Controls.Add(pnlStokCard99, 1, 0)
        tlpBotRow99.Dock = DockStyle.Fill
        tlpBotRow99.Location = New Point(27, 660)
        tlpBotRow99.Margin = New Padding(0)
        tlpBotRow99.Name = "tlpBotRow99"
        tlpBotRow99.RowCount = 1
        tlpBotRow99.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpBotRow99.Size = New Size(1272, 340)
        tlpBotRow99.TabIndex = 3
        ' 
        ' pnlTabelCard99
        ' 
        pnlTabelCard99.BackColor = Color.Transparent
        pnlTabelCard99.Controls.Add(dgvPesananTerdekat99)
        pnlTabelCard99.Controls.Add(lblLinkLihatSemua99)
        pnlTabelCard99.Controls.Add(lblTitPesananTerdekat99)
        pnlTabelCard99.Dock = DockStyle.Fill
        pnlTabelCard99.Location = New Point(0, 0)
        pnlTabelCard99.Margin = New Padding(0, 0, 9, 0)
        pnlTabelCard99.Name = "pnlTabelCard99"
        pnlTabelCard99.Padding = New Padding(21, 19, 21, 19)
        pnlTabelCard99.Size = New Size(830, 340)
        pnlTabelCard99.TabIndex = 0
        ' 
        ' dgvPesananTerdekat99
        ' 
        dgvPesananTerdekat99.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvPesananTerdekat99.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPesananTerdekat99.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPesananTerdekat99.Columns.AddRange(New DataGridViewColumn() {colIdTrx99, colPelanggan99, colLayanan99, colEstimasi99, colTotal99, colStatus99})
        dgvPesananTerdekat99.Location = New Point(21, 59)
        dgvPesananTerdekat99.Margin = New Padding(3, 4, 3, 4)
        dgvPesananTerdekat99.Name = "dgvPesananTerdekat99"
        dgvPesananTerdekat99.RowHeadersWidth = 51
        dgvPesananTerdekat99.Size = New Size(789, 260)
        dgvPesananTerdekat99.TabIndex = 2
        ' 
        ' colIdTrx99
        ' 
        colIdTrx99.FillWeight = 75.0F
        colIdTrx99.HeaderText = "ID"
        colIdTrx99.MinimumWidth = 6
        colIdTrx99.Name = "colIdTrx99"
        ' 
        ' colPelanggan99
        ' 
        colPelanggan99.FillWeight = 105.0F
        colPelanggan99.HeaderText = "Pelanggan"
        colPelanggan99.MinimumWidth = 6
        colPelanggan99.Name = "colPelanggan99"
        ' 
        ' colLayanan99
        ' 
        colLayanan99.FillWeight = 135.0F
        colLayanan99.HeaderText = "Layanan"
        colLayanan99.MinimumWidth = 6
        colLayanan99.Name = "colLayanan99"
        ' 
        ' colEstimasi99
        ' 
        colEstimasi99.FillWeight = 95.0F
        colEstimasi99.HeaderText = "Estimasi selesai"
        colEstimasi99.MinimumWidth = 6
        colEstimasi99.Name = "colEstimasi99"
        ' 
        ' colTotal99
        ' 
        colTotal99.FillWeight = 85.0F
        colTotal99.HeaderText = "Total"
        colTotal99.MinimumWidth = 6
        colTotal99.Name = "colTotal99"
        ' 
        ' colStatus99
        ' 
        colStatus99.FillWeight = 95.0F
        colStatus99.HeaderText = "Status"
        colStatus99.MinimumWidth = 6
        colStatus99.Name = "colStatus99"
        ' 
        ' lblLinkLihatSemua99
        ' 
        lblLinkLihatSemua99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblLinkLihatSemua99.AutoSize = True
        lblLinkLihatSemua99.Cursor = Cursors.Hand
        lblLinkLihatSemua99.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblLinkLihatSemua99.ForeColor = Color.FromArgb(CByte(108), CByte(60), CByte(233))
        lblLinkLihatSemua99.Location = New Point(727, 21)
        lblLinkLihatSemua99.Name = "lblLinkLihatSemua99"
        lblLinkLihatSemua99.Size = New Size(94, 20)
        lblLinkLihatSemua99.TabIndex = 3
        lblLinkLihatSemua99.Text = "Lihat semua"
        ' 
        ' lblTitPesananTerdekat99
        ' 
        lblTitPesananTerdekat99.AutoSize = True
        lblTitPesananTerdekat99.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblTitPesananTerdekat99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblTitPesananTerdekat99.Location = New Point(21, 19)
        lblTitPesananTerdekat99.Name = "lblTitPesananTerdekat99"
        lblTitPesananTerdekat99.Size = New Size(159, 25)
        lblTitPesananTerdekat99.TabIndex = 4
        lblTitPesananTerdekat99.Text = "Pesanan terdekat"
        ' 
        ' pnlStokCard99
        ' 
        pnlStokCard99.BackColor = Color.Transparent
        pnlStokCard99.Controls.Add(btnTambahStokDash99)
        pnlStokCard99.Controls.Add(pbStok399)
        pnlStokCard99.Controls.Add(lblValStok399)
        pnlStokCard99.Controls.Add(lblNamaStok399)
        pnlStokCard99.Controls.Add(pbStok299)
        pnlStokCard99.Controls.Add(lblValStok299)
        pnlStokCard99.Controls.Add(lblNamaStok299)
        pnlStokCard99.Controls.Add(pbStok199)
        pnlStokCard99.Controls.Add(lblValStok199)
        pnlStokCard99.Controls.Add(lblNamaStok199)
        pnlStokCard99.Controls.Add(lblBadgeStokCount99)
        pnlStokCard99.Controls.Add(lblTitStokMenipis99)
        pnlStokCard99.Dock = DockStyle.Fill
        pnlStokCard99.Location = New Point(848, 0)
        pnlStokCard99.Margin = New Padding(9, 0, 0, 0)
        pnlStokCard99.Name = "pnlStokCard99"
        pnlStokCard99.Padding = New Padding(21, 19, 21, 19)
        pnlStokCard99.Size = New Size(424, 340)
        pnlStokCard99.TabIndex = 1
        ' 
        ' btnTambahStokDash99
        ' 
        btnTambahStokDash99.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        btnTambahStokDash99.BackColor = Color.FromArgb(CByte(108), CByte(60), CByte(233))
        btnTambahStokDash99.FlatAppearance.BorderSize = 0
        btnTambahStokDash99.FlatStyle = FlatStyle.Flat
        btnTambahStokDash99.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTambahStokDash99.ForeColor = Color.White
        btnTambahStokDash99.Location = New Point(21, 267)
        btnTambahStokDash99.Margin = New Padding(3, 4, 3, 4)
        btnTambahStokDash99.Name = "btnTambahStokDash99"
        btnTambahStokDash99.Size = New Size(383, 51)
        btnTambahStokDash99.TabIndex = 11
        btnTambahStokDash99.Text = "Tambah stok"
        btnTambahStokDash99.UseVisualStyleBackColor = False
        ' 
        ' pbStok399
        ' 
        pbStok399.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pbStok399.Location = New Point(21, 203)
        pbStok399.Margin = New Padding(3, 4, 3, 4)
        pbStok399.Name = "pbStok399"
        pbStok399.Size = New Size(383, 8)
        pbStok399.TabIndex = 12
        pbStok399.Value = 20
        ' 
        ' lblValStok399
        ' 
        lblValStok399.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblValStok399.AutoSize = True
        lblValStok399.Font = New Font("Segoe UI", 8.0F)
        lblValStok399.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblValStok399.Location = New Point(310, 177)
        lblValStok399.Name = "lblValStok399"
        lblValStok399.Size = New Size(104, 19)
        lblValStok399.TabIndex = 13
        lblValStok399.Text = "40 dari 200 pcs"
        ' 
        ' lblNamaStok399
        ' 
        lblNamaStok399.AutoSize = True
        lblNamaStok399.Font = New Font("Segoe UI", 8.5F)
        lblNamaStok399.ForeColor = Color.FromArgb(CByte(55), CByte(60), CByte(75))
        lblNamaStok399.Location = New Point(21, 176)
        lblNamaStok399.Name = "lblNamaStok399"
        lblNamaStok399.Size = New Size(113, 20)
        lblNamaStok399.TabIndex = 14
        lblNamaStok399.Text = "Plastik kemasan"
        ' 
        ' pbStok299
        ' 
        pbStok299.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pbStok299.Location = New Point(21, 147)
        pbStok299.Margin = New Padding(3, 4, 3, 4)
        pbStok299.Name = "pbStok299"
        pbStok299.Size = New Size(383, 8)
        pbStok299.TabIndex = 15
        pbStok299.Value = 30
        ' 
        ' lblValStok299
        ' 
        lblValStok299.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblValStok299.AutoSize = True
        lblValStok299.Font = New Font("Segoe UI", 8.0F)
        lblValStok299.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblValStok299.Location = New Point(330, 121)
        lblValStok299.Name = "lblValStok299"
        lblValStok299.Size = New Size(78, 19)
        lblValStok299.TabIndex = 16
        lblValStok299.Text = "1,5 dari 5 L"
        ' 
        ' lblNamaStok299
        ' 
        lblNamaStok299.AutoSize = True
        lblNamaStok299.Font = New Font("Segoe UI", 8.5F)
        lblNamaStok299.ForeColor = Color.FromArgb(CByte(55), CByte(60), CByte(75))
        lblNamaStok299.Location = New Point(21, 120)
        lblNamaStok299.Name = "lblNamaStok299"
        lblNamaStok299.Size = New Size(64, 20)
        lblNamaStok299.TabIndex = 17
        lblNamaStok299.Text = "Pewangi"
        ' 
        ' pbStok199
        ' 
        pbStok199.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pbStok199.Location = New Point(21, 91)
        pbStok199.Margin = New Padding(3, 4, 3, 4)
        pbStok199.Name = "pbStok199"
        pbStok199.Size = New Size(383, 8)
        pbStok199.TabIndex = 18
        pbStok199.Value = 20
        ' 
        ' lblValStok199
        ' 
        lblValStok199.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblValStok199.AutoSize = True
        lblValStok199.Font = New Font("Segoe UI", 8.0F)
        lblValStok199.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        lblValStok199.Location = New Point(332, 65)
        lblValStok199.Name = "lblValStok199"
        lblValStok199.Size = New Size(75, 19)
        lblValStok199.TabIndex = 19
        lblValStok199.Text = "2 dari 10 L"
        ' 
        ' lblNamaStok199
        ' 
        lblNamaStok199.AutoSize = True
        lblNamaStok199.Font = New Font("Segoe UI", 8.5F)
        lblNamaStok199.ForeColor = Color.FromArgb(CByte(55), CByte(60), CByte(75))
        lblNamaStok199.Location = New Point(21, 64)
        lblNamaStok199.Name = "lblNamaStok199"
        lblNamaStok199.Size = New Size(94, 20)
        lblNamaStok199.TabIndex = 20
        lblNamaStok199.Text = "Deterjen cair"
        ' 
        ' lblBadgeStokCount99
        ' 
        lblBadgeStokCount99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblBadgeStokCount99.BackColor = Color.FromArgb(CByte(254), CByte(243), CByte(199))
        lblBadgeStokCount99.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        lblBadgeStokCount99.ForeColor = Color.FromArgb(CByte(180), CByte(115), CByte(20))
        lblBadgeStokCount99.Location = New Point(339, 20)
        lblBadgeStokCount99.Name = "lblBadgeStokCount99"
        lblBadgeStokCount99.Size = New Size(64, 27)
        lblBadgeStokCount99.TabIndex = 21
        lblBadgeStokCount99.Text = "3 item"
        lblBadgeStokCount99.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTitStokMenipis99
        ' 
        lblTitStokMenipis99.AutoSize = True
        lblTitStokMenipis99.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblTitStokMenipis99.ForeColor = Color.FromArgb(CByte(30), CByte(34), CByte(48))
        lblTitStokMenipis99.Location = New Point(21, 19)
        lblTitStokMenipis99.Name = "lblTitStokMenipis99"
        lblTitStokMenipis99.Size = New Size(121, 25)
        lblTitStokMenipis99.TabIndex = 22
        lblTitStokMenipis99.Text = "Stok menipis"
        ' 
        ' DashboardAdmin
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.FromArgb(CByte(244), CByte(245), CByte(248))
        ClientSize = New Size(1326, 1040)
        Controls.Add(tlpRootDash99)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 4, 3, 4)
        Name = "DashboardAdmin"
        Text = "DashboardAdmin"
        tlpRootDash99.ResumeLayout(False)
        pnlHeaderDash99.ResumeLayout(False)
        pnlHeaderDash99.PerformLayout()
        flpFilterDash99.ResumeLayout(False)
        tlpKpiRow99.ResumeLayout(False)
        pnlKpiPemasukan99.ResumeLayout(False)
        pnlKpiPemasukan99.PerformLayout()
        pnlKpiPengeluaran99.ResumeLayout(False)
        pnlKpiPengeluaran99.PerformLayout()
        pnlKpiLaba99.ResumeLayout(False)
        pnlKpiLaba99.PerformLayout()
        pnlKpiPesanan99.ResumeLayout(False)
        pnlKpiPesanan99.PerformLayout()
        tlpMidRow99.ResumeLayout(False)
        pnlChartCard99.ResumeLayout(False)
        pnlChartCard99.PerformLayout()
        CType(picChartCanvas99, ComponentModel.ISupportInitialize).EndInit()
        pnlStatusCard99.ResumeLayout(False)
        pnlStatusCard99.PerformLayout()
        tlpBotRow99.ResumeLayout(False)
        pnlTabelCard99.ResumeLayout(False)
        pnlTabelCard99.PerformLayout()
        CType(dgvPesananTerdekat99, ComponentModel.ISupportInitialize).EndInit()
        pnlStokCard99.ResumeLayout(False)
        pnlStokCard99.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpRootDash99 As TableLayoutPanel
    Friend WithEvents pnlHeaderDash99 As Panel
    Friend WithEvents lblJudulDash99 As Label
    Friend WithEvents lblSubJudulDash99 As Label
    Friend WithEvents flpFilterDash99 As FlowLayoutPanel
    Friend WithEvents btnFilter7Hari99 As Button
    Friend WithEvents btnFilter30Hari99 As Button
    Friend WithEvents btnFilterBulan99 As Button
    Friend WithEvents tlpKpiRow99 As TableLayoutPanel
    Friend WithEvents pnlKpiPemasukan99 As Panel
    Friend WithEvents lblTitPemasukan99 As Label
    Friend WithEvents lblValPemasukan99 As Label
    Friend WithEvents lblKetPemasukan99 As Label
    Friend WithEvents pnlKpiPengeluaran99 As Panel
    Friend WithEvents lblTitPengeluaran99 As Label
    Friend WithEvents lblValPengeluaran99 As Label
    Friend WithEvents lblKetPengeluaran99 As Label
    Friend WithEvents pnlKpiLaba99 As Panel
    Friend WithEvents lblTitLaba99 As Label
    Friend WithEvents lblValLaba99 As Label
    Friend WithEvents lblKetLaba99 As Label
    Friend WithEvents pnlKpiPesanan99 As Panel
    Friend WithEvents lblTitPesanan99 As Label
    Friend WithEvents lblValPesanan99 As Label
    Friend WithEvents lblKetPesanan99 As Label
    Friend WithEvents tlpMidRow99 As TableLayoutPanel
    Friend WithEvents pnlChartCard99 As Panel
    Friend WithEvents lblTitChart99 As Label
    Friend WithEvents lblSubChart99 As Label
    Friend WithEvents lblLegendaChart99 As Label
    Friend WithEvents picChartCanvas99 As PictureBox
    Friend WithEvents pnlStatusCard99 As Panel
    Friend WithEvents lblTitStatus99 As Label
    Friend WithEvents lblTitProses99 As Label
    Friend WithEvents lblValProses99 As Label
    Friend WithEvents lblTitDiambil99 As Label
    Friend WithEvents lblValDiambil99 As Label
    Friend WithEvents pnlProgressStatus99 As Panel
    Friend WithEvents lblKetPelanggan7H99 As Label
    Friend WithEvents btnLihatSemuaTrx99 As Button
    Friend WithEvents tlpBotRow99 As TableLayoutPanel
    Friend WithEvents pnlTabelCard99 As Panel
    Friend WithEvents lblTitPesananTerdekat99 As Label
    Friend WithEvents lblLinkLihatSemua99 As Label
    Friend WithEvents dgvPesananTerdekat99 As DataGridView
    Friend WithEvents colIdTrx99 As DataGridViewTextBoxColumn
    Friend WithEvents colPelanggan99 As DataGridViewTextBoxColumn
    Friend WithEvents colLayanan99 As DataGridViewTextBoxColumn
    Friend WithEvents colEstimasi99 As DataGridViewTextBoxColumn
    Friend WithEvents colTotal99 As DataGridViewTextBoxColumn
    Friend WithEvents colStatus99 As DataGridViewTextBoxColumn
    Friend WithEvents pnlStokCard99 As Panel
    Friend WithEvents lblTitStokMenipis99 As Label
    Friend WithEvents lblBadgeStokCount99 As Label
    Friend WithEvents lblNamaStok199 As Label
    Friend WithEvents lblValStok199 As Label
    Friend WithEvents pbStok199 As ProgressBar
    Friend WithEvents lblNamaStok299 As Label
    Friend WithEvents lblValStok299 As Label
    Friend WithEvents pbStok299 As ProgressBar
    Friend WithEvents lblNamaStok399 As Label
    Friend WithEvents lblValStok399 As Label
    Friend WithEvents pbStok399 As ProgressBar
    Friend WithEvents btnTambahStokDash99 As Button
End Class