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
        Me.pnlUtama = New System.Windows.Forms.Panel()
        Me.tlpUtama = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlTabelCard = New System.Windows.Forms.Panel()
        Me.dgvStok = New System.Windows.Forms.DataGridView()
        Me.colBahan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colLevelStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSaldo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMinStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAksi = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.pnlToolbarTabel = New System.Windows.Forms.Panel()
        Me.lblUrutanInfo = New System.Windows.Forms.Label()
        Me.btnFilterAman = New System.Windows.Forms.Button()
        Me.btnFilterMenipis = New System.Windows.Forms.Button()
        Me.btnFilterSemua = New System.Windows.Forms.Button()
        Me.pnlCariWrap = New System.Windows.Forms.Panel()
        Me.txtCariBahan = New System.Windows.Forms.TextBox()
        Me.pnlDetailCard = New System.Windows.Forms.Panel()
        Me.pnlDetailKonten = New System.Windows.Forms.Panel()
        Me.tlpKpi = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlKpi3 = New System.Windows.Forms.Panel()
        Me.lblKpi3Sub = New System.Windows.Forms.Label()
        Me.lblKpi3Val = New System.Windows.Forms.Label()
        Me.lblKpi3Jdl = New System.Windows.Forms.Label()
        Me.pnlKpi2 = New System.Windows.Forms.Panel()
        Me.lblKpi2Val = New System.Windows.Forms.Label()
        Me.lblKpi2Jdl = New System.Windows.Forms.Label()
        Me.pnlKpi1 = New System.Windows.Forms.Panel()
        Me.lblKpi1Val = New System.Windows.Forms.Label()
        Me.lblKpi1Jdl = New System.Windows.Forms.Label()
        Me.pnlBannerMenipis = New System.Windows.Forms.Panel()
        Me.btnBannerAksi = New System.Windows.Forms.Button()
        Me.lblBannerTeks = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.btnCatatPembelian = New System.Windows.Forms.Button()
        Me.btnKoreksiStok = New System.Windows.Forms.Button()
        Me.btnRiwayatStok = New System.Windows.Forms.Button()
        Me.btnMasterBahan = New System.Windows.Forms.Button()
        Me.lblSubjudul = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblBreadcrumb = New System.Windows.Forms.Label()
        Me.pnlUtama.SuspendLayout()
        Me.tlpUtama.SuspendLayout()
        Me.pnlTabelCard.SuspendLayout()
        CType(Me.dgvStok, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlToolbarTabel.SuspendLayout()
        Me.pnlCariWrap.SuspendLayout()
        Me.pnlDetailCard.SuspendLayout()
        Me.tlpKpi.SuspendLayout()
        Me.pnlKpi3.SuspendLayout()
        Me.pnlKpi2.SuspendLayout()
        Me.pnlKpi1.SuspendLayout()
        Me.pnlBannerMenipis.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlUtama
        '
        Me.pnlUtama.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pnlUtama.Controls.Add(Me.tlpUtama)
        Me.pnlUtama.Controls.Add(Me.tlpKpi)
        Me.pnlUtama.Controls.Add(Me.pnlBannerMenipis)
        Me.pnlUtama.Controls.Add(Me.pnlHeader)
        Me.pnlUtama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlUtama.Location = New System.Drawing.Point(0, 0)
        Me.pnlUtama.Name = "pnlUtama"
        Me.pnlUtama.Padding = New System.Windows.Forms.Padding(24, 16, 24, 20)
        Me.pnlUtama.Size = New System.Drawing.Size(1280, 820)
        Me.pnlUtama.TabIndex = 0
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.Transparent
        Me.pnlHeader.Controls.Add(Me.btnCatatPembelian)
        Me.pnlHeader.Controls.Add(Me.btnKoreksiStok)
        Me.pnlHeader.Controls.Add(Me.btnRiwayatStok)
        Me.pnlHeader.Controls.Add(Me.btnMasterBahan)
        Me.pnlHeader.Controls.Add(Me.lblSubjudul)
        Me.pnlHeader.Controls.Add(Me.lblJudul)
        Me.pnlHeader.Controls.Add(Me.lblBreadcrumb)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(24, 16)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1232, 78)
        Me.pnlHeader.TabIndex = 0
        '
        'lblBreadcrumb
        '
        Me.lblBreadcrumb.AutoSize = True
        Me.lblBreadcrumb.Font = New System.Drawing.Font("Segoe UI", 8.25F)
        Me.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblBreadcrumb.Location = New System.Drawing.Point(0, 0)
        Me.lblBreadcrumb.Name = "lblBreadcrumb"
        Me.lblBreadcrumb.Size = New System.Drawing.Size(87, 15)
        Me.lblBreadcrumb.TabIndex = 0
        Me.lblBreadcrumb.Text = "Beranda  /  Stok"
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(0, 20)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(134, 30)
        Me.lblJudul.TabIndex = 1
        Me.lblJudul.Text = "Stok Bahan"
        '
        'lblSubjudul
        '
        Me.lblSubjudul.AutoSize = True
        Me.lblSubjudul.Font = New System.Drawing.Font("Segoe UI", 9.0F)
        Me.lblSubjudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblSubjudul.Location = New System.Drawing.Point(1, 52)
        Me.lblSubjudul.Name = "lblSubjudul"
        Me.lblSubjudul.Size = New System.Drawing.Size(344, 16)
        Me.lblSubjudul.TabIndex = 2
        Me.lblSubjudul.Text = "Pantau saldo bahan, catat pembelian, dan koreksi selisih stok."
        '
        'btnMasterBahan
        '
        Me.btnMasterBahan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMasterBahan.BackColor = System.Drawing.Color.White
        Me.btnMasterBahan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMasterBahan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnMasterBahan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMasterBahan.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold)
        Me.btnMasterBahan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.btnMasterBahan.Location = New System.Drawing.Point(752, 26)
        Me.btnMasterBahan.Name = "btnMasterBahan"
        Me.btnMasterBahan.Size = New System.Drawing.Size(124, 36)
        Me.btnMasterBahan.TabIndex = 3
        Me.btnMasterBahan.Text = "+ Master bahan"
        Me.btnMasterBahan.UseVisualStyleBackColor = False
        '
        'btnRiwayatStok
        '
        Me.btnRiwayatStok.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRiwayatStok.BackColor = System.Drawing.Color.White
        Me.btnRiwayatStok.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRiwayatStok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnRiwayatStok.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRiwayatStok.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold)
        Me.btnRiwayatStok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.btnRiwayatStok.Location = New System.Drawing.Point(884, 26)
        Me.btnRiwayatStok.Name = "btnRiwayatStok"
        Me.btnRiwayatStok.Size = New System.Drawing.Size(116, 36)
        Me.btnRiwayatStok.TabIndex = 4
        Me.btnRiwayatStok.Text = "Riwayat stok"
        Me.btnRiwayatStok.UseVisualStyleBackColor = False
        '
        'btnKoreksiStok
        '
        Me.btnKoreksiStok.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnKoreksiStok.BackColor = System.Drawing.Color.White
        Me.btnKoreksiStok.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKoreksiStok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnKoreksiStok.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKoreksiStok.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold)
        Me.btnKoreksiStok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.btnKoreksiStok.Location = New System.Drawing.Point(1008, 26)
        Me.btnKoreksiStok.Name = "btnKoreksiStok"
        Me.btnKoreksiStok.Size = New System.Drawing.Size(112, 36)
        Me.btnKoreksiStok.TabIndex = 5
        Me.btnKoreksiStok.Text = "Koreksi stok"
        Me.btnKoreksiStok.UseVisualStyleBackColor = False
        '
        'btnCatatPembelian
        '
        Me.btnCatatPembelian.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCatatPembelian.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(134, Byte), Integer))
        Me.btnCatatPembelian.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCatatPembelian.FlatAppearance.BorderSize = 0
        Me.btnCatatPembelian.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCatatPembelian.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold)
        Me.btnCatatPembelian.ForeColor = System.Drawing.Color.White
        Me.btnCatatPembelian.Location = New System.Drawing.Point(1128, 26)
        Me.btnCatatPembelian.Name = "btnCatatPembelian"
        Me.btnCatatPembelian.Size = New System.Drawing.Size(104, 36)
        Me.btnCatatPembelian.TabIndex = 6
        Me.btnCatatPembelian.Text = "+ Beli stok"
        Me.btnCatatPembelian.UseVisualStyleBackColor = False
        '
        'pnlBannerMenipis
        '
        Me.pnlBannerMenipis.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.pnlBannerMenipis.Controls.Add(Me.btnBannerAksi)
        Me.pnlBannerMenipis.Controls.Add(Me.lblBannerTeks)
        Me.pnlBannerMenipis.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBannerMenipis.Location = New System.Drawing.Point(24, 94)
        Me.pnlBannerMenipis.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.pnlBannerMenipis.Name = "pnlBannerMenipis"
        Me.pnlBannerMenipis.Padding = New System.Windows.Forms.Padding(16, 10, 16, 10)
        Me.pnlBannerMenipis.Size = New System.Drawing.Size(1232, 48)
        Me.pnlBannerMenipis.TabIndex = 1
        '
        'lblBannerTeks
        '
        Me.lblBannerTeks.AutoSize = True
        Me.lblBannerTeks.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold)
        Me.lblBannerTeks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(53, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblBannerTeks.Location = New System.Drawing.Point(18, 15)
        Me.lblBannerTeks.Name = "lblBannerTeks"
        Me.lblBannerTeks.Size = New System.Drawing.Size(265, 15)
        Me.lblBannerTeks.TabIndex = 0
        Me.lblBannerTeks.Text = "Bahan di bawah batas minimum sedang dicek..."
        '
        'btnBannerAksi
        '
        Me.btnBannerAksi.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBannerAksi.BackColor = System.Drawing.Color.White
        Me.btnBannerAksi.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBannerAksi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.btnBannerAksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBannerAksi.Font = New System.Drawing.Font("Segoe UI", 8.0F, System.Drawing.FontStyle.Bold)
        Me.btnBannerAksi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(53, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.btnBannerAksi.Location = New System.Drawing.Point(1042, 9)
        Me.btnBannerAksi.Name = "btnBannerAksi"
        Me.btnBannerAksi.Size = New System.Drawing.Size(172, 28)
        Me.btnBannerAksi.TabIndex = 1
        Me.btnBannerAksi.Text = "Tampilkan yang menipis"
        Me.btnBannerAksi.UseVisualStyleBackColor = False
        '
        'tlpKpi
        '
        Me.tlpKpi.ColumnCount = 3
        Me.tlpKpi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpKpi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpKpi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpKpi.Controls.Add(Me.pnlKpi1, 0, 0)
        Me.tlpKpi.Controls.Add(Me.pnlKpi2, 1, 0)
        Me.tlpKpi.Controls.Add(Me.pnlKpi3, 2, 0)
        Me.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpKpi.Location = New System.Drawing.Point(24, 148)
        Me.tlpKpi.Name = "tlpKpi"
        Me.tlpKpi.RowCount = 1
        Me.tlpKpi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpKpi.Size = New System.Drawing.Size(1232, 102)
        Me.tlpKpi.TabIndex = 2
        '
        'pnlKpi1
        '
        Me.pnlKpi1.BackColor = System.Drawing.Color.White
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Val)
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Jdl)
        Me.pnlKpi1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpi1.Location = New System.Drawing.Point(0, 4)
        Me.pnlKpi1.Margin = New System.Windows.Forms.Padding(0, 4, 8, 12)
        Me.pnlKpi1.Name = "pnlKpi1"
        Me.pnlKpi1.Padding = New System.Windows.Forms.Padding(18, 14, 18, 14)
        Me.pnlKpi1.Size = New System.Drawing.Size(400, 86)
        Me.pnlKpi1.TabIndex = 0
        '
        'lblKpi1Jdl
        '
        Me.lblKpi1Jdl.AutoSize = True
        Me.lblKpi1Jdl.Font = New System.Drawing.Font("Segoe UI", 8.25F)
        Me.lblKpi1Jdl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblKpi1Jdl.Location = New System.Drawing.Point(18, 14)
        Me.lblKpi1Jdl.Name = "lblKpi1Jdl"
        Me.lblKpi1Jdl.Size = New System.Drawing.Size(61, 15)
        Me.lblKpi1Jdl.TabIndex = 0
        Me.lblKpi1Jdl.Text = "Bahan aktif"
        '
        'lblKpi1Val
        '
        Me.lblKpi1Val.AutoSize = True
        Me.lblKpi1Val.Font = New System.Drawing.Font("Segoe UI", 18.0F, System.Drawing.FontStyle.Bold)
        Me.lblKpi1Val.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblKpi1Val.Location = New System.Drawing.Point(18, 36)
        Me.lblKpi1Val.Name = "lblKpi1Val"
        Me.lblKpi1Val.Size = New System.Drawing.Size(27, 32)
        Me.lblKpi1Val.TabIndex = 1
        Me.lblKpi1Val.Text = "0"
        '
        'pnlKpi2
        '
        Me.pnlKpi2.BackColor = System.Drawing.Color.White
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Val)
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Jdl)
        Me.pnlKpi2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpi2.Location = New System.Drawing.Point(412, 4)
        Me.pnlKpi2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 12)
        Me.pnlKpi2.Name = "pnlKpi2"
        Me.pnlKpi2.Padding = New System.Windows.Forms.Padding(18, 14, 18, 14)
        Me.pnlKpi2.Size = New System.Drawing.Size(408, 86)
        Me.pnlKpi2.TabIndex = 1
        '
        'lblKpi2Jdl
        '
        Me.lblKpi2Jdl.AutoSize = True
        Me.lblKpi2Jdl.Font = New System.Drawing.Font("Segoe UI", 8.25F)
        Me.lblKpi2Jdl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblKpi2Jdl.Location = New System.Drawing.Point(18, 14)
        Me.lblKpi2Jdl.Name = "lblKpi2Jdl"
        Me.lblKpi2Jdl.Size = New System.Drawing.Size(72, 15)
        Me.lblKpi2Jdl.TabIndex = 0
        Me.lblKpi2Jdl.Text = "Perlu restock"
        '
        'lblKpi2Val
        '
        Me.lblKpi2Val.AutoSize = True
        Me.lblKpi2Val.Font = New System.Drawing.Font("Segoe UI", 18.0F, System.Drawing.FontStyle.Bold)
        Me.lblKpi2Val.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(9, Byte), Integer))
        Me.lblKpi2Val.Location = New System.Drawing.Point(18, 36)
        Me.lblKpi2Val.Name = "lblKpi2Val"
        Me.lblKpi2Val.Size = New System.Drawing.Size(27, 32)
        Me.lblKpi2Val.TabIndex = 1
        Me.lblKpi2Val.Text = "0"
        '
        'pnlKpi3
        '
        Me.pnlKpi3.BackColor = System.Drawing.Color.White
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Sub)
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Val)
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Jdl)
        Me.pnlKpi3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKpi3.Location = New System.Drawing.Point(828, 4)
        Me.pnlKpi3.Margin = New System.Windows.Forms.Padding(8, 4, 0, 12)
        Me.pnlKpi3.Name = "pnlKpi3"
        Me.pnlKpi3.Padding = New System.Windows.Forms.Padding(18, 14, 18, 14)
        Me.pnlKpi3.Size = New System.Drawing.Size(404, 86)
        Me.pnlKpi3.TabIndex = 2
        '
        'lblKpi3Jdl
        '
        Me.lblKpi3Jdl.AutoSize = True
        Me.lblKpi3Jdl.Font = New System.Drawing.Font("Segoe UI", 8.25F)
        Me.lblKpi3Jdl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblKpi3Jdl.Location = New System.Drawing.Point(18, 14)
        Me.lblKpi3Jdl.Name = "lblKpi3Jdl"
        Me.lblKpi3Jdl.Size = New System.Drawing.Size(148, 15)
        Me.lblKpi3Jdl.TabIndex = 0
        Me.lblKpi3Jdl.Text = "Total pembelian November"
        '
        'lblKpi3Sub
        '
        Me.lblKpi3Sub.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblKpi3Sub.AutoSize = True
        Me.lblKpi3Sub.Font = New System.Drawing.Font("Segoe UI", 7.75F)
        Me.lblKpi3Sub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.lblKpi3Sub.Location = New System.Drawing.Point(324, 15)
        Me.lblKpi3Sub.Name = "lblKpi3Sub"
        Me.lblKpi3Sub.Size = New System.Drawing.Size(62, 14)
        Me.lblKpi3Sub.TabIndex = 2
        Me.lblKpi3Sub.Text = "0 transaksi"
        '
        'lblKpi3Val
        '
        Me.lblKpi3Val.AutoSize = True
        Me.lblKpi3Val.Font = New System.Drawing.Font("Segoe UI", 18.0F, System.Drawing.FontStyle.Bold)
        Me.lblKpi3Val.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblKpi3Val.Location = New System.Drawing.Point(18, 36)
        Me.lblKpi3Val.Name = "lblKpi3Val"
        Me.lblKpi3Val.Size = New System.Drawing.Size(67, 32)
        Me.lblKpi3Val.TabIndex = 1
        Me.lblKpi3Val.Text = "Rp 0"
        '
        'tlpUtama
        '
        Me.tlpUtama.ColumnCount = 2
        Me.tlpUtama.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.0!))
        Me.tlpUtama.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.0!))
        Me.tlpUtama.Controls.Add(Me.pnlTabelCard, 0, 0)
        Me.tlpUtama.Controls.Add(Me.pnlDetailCard, 1, 0)
        Me.tlpUtama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpUtama.Location = New System.Drawing.Point(24, 250)
        Me.tlpUtama.Name = "tlpUtama"
        Me.tlpUtama.RowCount = 1
        Me.tlpUtama.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpUtama.Size = New System.Drawing.Size(1232, 550)
        Me.tlpUtama.TabIndex = 3
        '
        'pnlTabelCard
        '
        Me.pnlTabelCard.BackColor = System.Drawing.Color.White
        Me.pnlTabelCard.Controls.Add(Me.dgvStok)
        Me.pnlTabelCard.Controls.Add(Me.pnlToolbarTabel)
        Me.pnlTabelCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTabelCard.Location = New System.Drawing.Point(0, 0)
        Me.pnlTabelCard.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.pnlTabelCard.Name = "pnlTabelCard"
        Me.pnlTabelCard.Padding = New System.Windows.Forms.Padding(1)
        Me.pnlTabelCard.Size = New System.Drawing.Size(815, 550)
        Me.pnlTabelCard.TabIndex = 0
        '
        'pnlToolbarTabel
        '
        Me.pnlToolbarTabel.BackColor = System.Drawing.Color.White
        Me.pnlToolbarTabel.Controls.Add(Me.lblUrutanInfo)
        Me.pnlToolbarTabel.Controls.Add(Me.btnFilterAman)
        Me.pnlToolbarTabel.Controls.Add(Me.btnFilterMenipis)
        Me.pnlToolbarTabel.Controls.Add(Me.btnFilterSemua)
        Me.pnlToolbarTabel.Controls.Add(Me.pnlCariWrap)
        Me.pnlToolbarTabel.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlToolbarTabel.Location = New System.Drawing.Point(1, 1)
        Me.pnlToolbarTabel.Name = "pnlToolbarTabel"
        Me.pnlToolbarTabel.Padding = New System.Windows.Forms.Padding(16, 14, 16, 12)
        Me.pnlToolbarTabel.Size = New System.Drawing.Size(813, 62)
        Me.pnlToolbarTabel.TabIndex = 0
        '
        'pnlCariWrap
        '
        Me.pnlCariWrap.BackColor = System.Drawing.Color.White
        Me.pnlCariWrap.Controls.Add(Me.txtCariBahan)
        Me.pnlCariWrap.Location = New System.Drawing.Point(16, 14)
        Me.pnlCariWrap.Name = "pnlCariWrap"
        Me.pnlCariWrap.Padding = New System.Windows.Forms.Padding(30, 7, 10, 7)
        Me.pnlCariWrap.Size = New System.Drawing.Size(215, 34)
        Me.pnlCariWrap.TabIndex = 0
        '
        'txtCariBahan
        '
        Me.txtCariBahan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtCariBahan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCariBahan.Font = New System.Drawing.Font("Segoe UI", 8.75F)
        Me.txtCariBahan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.txtCariBahan.Location = New System.Drawing.Point(30, 7)
        Me.txtCariBahan.Name = "txtCariBahan"
        Me.txtCariBahan.Size = New System.Drawing.Size(175, 16)
        Me.txtCariBahan.TabIndex = 0
        '
        'btnFilterSemua
        '
        Me.btnFilterSemua.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnFilterSemua.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterSemua.FlatAppearance.BorderSize = 0
        Me.btnFilterSemua.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterSemua.Font = New System.Drawing.Font("Segoe UI", 8.0F, System.Drawing.FontStyle.Bold)
        Me.btnFilterSemua.ForeColor = System.Drawing.Color.White
        Me.btnFilterSemua.Location = New System.Drawing.Point(238, 16)
        Me.btnFilterSemua.Name = "btnFilterSemua"
        Me.btnFilterSemua.Size = New System.Drawing.Size(76, 30)
        Me.btnFilterSemua.TabIndex = 1
        Me.btnFilterSemua.Text = "Semua 0"
        Me.btnFilterSemua.UseVisualStyleBackColor = False
        '
        'btnFilterMenipis
        '
        Me.btnFilterMenipis.BackColor = System.Drawing.Color.White
        Me.btnFilterMenipis.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterMenipis.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnFilterMenipis.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterMenipis.Font = New System.Drawing.Font("Segoe UI", 8.0F, System.Drawing.FontStyle.Bold)
        Me.btnFilterMenipis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.btnFilterMenipis.Location = New System.Drawing.Point(320, 16)
        Me.btnFilterMenipis.Name = "btnFilterMenipis"
        Me.btnFilterMenipis.Size = New System.Drawing.Size(86, 30)
        Me.btnFilterMenipis.TabIndex = 2
        Me.btnFilterMenipis.Text = "Menipis 0"
        Me.btnFilterMenipis.UseVisualStyleBackColor = False
        '
        'btnFilterAman
        '
        Me.btnFilterAman.BackColor = System.Drawing.Color.White
        Me.btnFilterAman.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterAman.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnFilterAman.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterAman.Font = New System.Drawing.Font("Segoe UI", 8.0F, System.Drawing.FontStyle.Bold)
        Me.btnFilterAman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.btnFilterAman.Location = New System.Drawing.Point(412, 16)
        Me.btnFilterAman.Name = "btnFilterAman"
        Me.btnFilterAman.Size = New System.Drawing.Size(76, 30)
        Me.btnFilterAman.TabIndex = 3
        Me.btnFilterAman.Text = "Aman 0"
        Me.btnFilterAman.UseVisualStyleBackColor = False
        '
        'lblUrutanInfo
        '
        Me.lblUrutanInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUrutanInfo.AutoSize = True
        Me.lblUrutanInfo.Font = New System.Drawing.Font("Segoe UI", 7.75F)
        Me.lblUrutanInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.lblUrutanInfo.Location = New System.Drawing.Point(654, 24)
        Me.lblUrutanInfo.Name = "lblUrutanInfo"
        Me.lblUrutanInfo.Size = New System.Drawing.Size(143, 14)
        Me.lblUrutanInfo.TabIndex = 4
        Me.lblUrutanInfo.Text = "Diurutkan: paling menipis dulu"
        '
        'dgvStok
        '
        Me.dgvStok.BackgroundColor = System.Drawing.Color.White
        Me.dgvStok.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvStok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvStok.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
            Me.colBahan,
            Me.colLevelStok,
            Me.colSaldo,
            Me.colMinStok,
            Me.colStatus,
            Me.colAksi
        })
        Me.dgvStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvStok.Location = New System.Drawing.Point(1, 63)
        Me.dgvStok.Name = "dgvStok"
        Me.dgvStok.Size = New System.Drawing.Size(813, 486)
        Me.dgvStok.TabIndex = 1
        '
        'colBahan
        '
        Me.colBahan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colBahan.FillWeight = 26.0!
        Me.colBahan.HeaderText = "BAHAN"
        Me.colBahan.Name = "colBahan"
        Me.colBahan.ReadOnly = True
        Me.colBahan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colLevelStok
        '
        Me.colLevelStok.HeaderText = "LEVEL STOK (GARIS = BATAS MIN.)"
        Me.colLevelStok.Name = "colLevelStok"
        Me.colLevelStok.ReadOnly = True
        Me.colLevelStok.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colLevelStok.Width = 190
        '
        'colSaldo
        '
        Me.colSaldo.HeaderText = "SALDO"
        Me.colSaldo.Name = "colSaldo"
        Me.colSaldo.ReadOnly = True
        Me.colSaldo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colSaldo.Width = 95
        '
        'colMinStok
        '
        Me.colMinStok.HeaderText = "MIN."
        Me.colMinStok.Name = "colMinStok"
        Me.colMinStok.ReadOnly = True
        Me.colMinStok.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colMinStok.Width = 85
        '
        'colStatus
        '
        Me.colStatus.HeaderText = "STATUS"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        Me.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colStatus.Width = 105
        '
        'colAksi
        '
        Me.colAksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.colAksi.HeaderText = "AKSI"
        Me.colAksi.Name = "colAksi"
        Me.colAksi.ReadOnly = True
        Me.colAksi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.colAksi.Text = "Tambah stok"
        Me.colAksi.UseColumnTextForButtonValue = True
        Me.colAksi.Width = 112
        '
        'pnlDetailCard
        '
        Me.pnlDetailCard.BackColor = System.Drawing.Color.White
        Me.pnlDetailCard.Controls.Add(Me.pnlDetailKonten)
        Me.pnlDetailCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDetailCard.Location = New System.Drawing.Point(825, 0)
        Me.pnlDetailCard.Margin = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.pnlDetailCard.Name = "pnlDetailCard"
        Me.pnlDetailCard.Padding = New System.Windows.Forms.Padding(20, 18, 20, 18)
        Me.pnlDetailCard.Size = New System.Drawing.Size(407, 550)
        Me.pnlDetailCard.TabIndex = 1
        '
        'pnlDetailKonten
        '
        Me.pnlDetailKonten.BackColor = System.Drawing.Color.White
        Me.pnlDetailKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDetailKonten.Location = New System.Drawing.Point(20, 18)
        Me.pnlDetailKonten.Name = "pnlDetailKonten"
        Me.pnlDetailKonten.Size = New System.Drawing.Size(367, 514)
        Me.pnlDetailKonten.TabIndex = 0
        '
        'StokAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1280, 820)
        Me.Controls.Add(Me.pnlUtama)
        Me.Name = "StokAdmin"
        Me.Text = "Stok Bahan — Laundry Admin"
        Me.pnlUtama.ResumeLayout(False)
        Me.tlpUtama.ResumeLayout(False)
        Me.pnlTabelCard.ResumeLayout(False)
        CType(Me.dgvStok, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlToolbarTabel.ResumeLayout(False)
        Me.pnlToolbarTabel.PerformLayout()
        Me.pnlCariWrap.ResumeLayout(False)
        Me.pnlCariWrap.PerformLayout()
        Me.pnlDetailCard.ResumeLayout(False)
        Me.tlpKpi.ResumeLayout(False)
        Me.pnlKpi3.ResumeLayout(False)
        Me.pnlKpi3.PerformLayout()
        Me.pnlKpi2.ResumeLayout(False)
        Me.pnlKpi2.PerformLayout()
        Me.pnlKpi1.ResumeLayout(False)
        Me.pnlKpi1.PerformLayout()
        Me.pnlBannerMenipis.ResumeLayout(False)
        Me.pnlBannerMenipis.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)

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