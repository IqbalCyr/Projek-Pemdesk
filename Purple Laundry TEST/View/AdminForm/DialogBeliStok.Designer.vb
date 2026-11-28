<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DialogBeliStok
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lnkBreadcrumbStok = New System.Windows.Forms.LinkLabel()
        Me.lblBreadcrumbSep = New System.Windows.Forms.Label()
        Me.lblBreadcrumbAktif = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblSubjudul = New System.Windows.Forms.Label()
        Me.pnlKiriCard = New System.Windows.Forms.Panel()
        Me.lblLabelTanggal = New System.Windows.Forms.Label()
        Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
        Me.lblLabelSupplier = New System.Windows.Forms.Label()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.lblHintSupplier = New System.Windows.Forms.Label()
        Me.lblSectionBahan = New System.Windows.Forms.Label()
        Me.lblColBahan = New System.Windows.Forms.Label()
        Me.lblColJumlah = New System.Windows.Forms.Label()
        Me.lblColHarga = New System.Windows.Forms.Label()
        Me.lblColSubtotal = New System.Windows.Forms.Label()
        Me.pnlBarisBahan = New System.Windows.Forms.Panel()
        Me.btnTambahBahan = New System.Windows.Forms.Button()
        Me.lblCatatanRumus = New System.Windows.Forms.Label()
        Me.pnlKananCard = New System.Windows.Forms.Panel()
        Me.lblRingkasanJudul = New System.Windows.Forms.Label()
        Me.pnlRingkasanKonten = New System.Windows.Forms.Panel()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.lblDicatatOleh = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlKiriCard.SuspendLayout()
        Me.pnlKananCard.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblBreadcrumbAktif)
        Me.pnlHeader.Controls.Add(Me.lblBreadcrumbSep)
        Me.pnlHeader.Controls.Add(Me.lnkBreadcrumbStok)
        Me.pnlHeader.Controls.Add(Me.lblSubjudul)
        Me.pnlHeader.Controls.Add(Me.lblJudul)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1120, 102)
        Me.pnlHeader.TabIndex = 0
        '
        'lnkBreadcrumbStok
        '
        Me.lnkBreadcrumbStok.AutoSize = True
        Me.lnkBreadcrumbStok.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lnkBreadcrumbStok.Location = New System.Drawing.Point(28, 16)
        Me.lnkBreadcrumbStok.Name = "lnkBreadcrumbStok"
        Me.lnkBreadcrumbStok.Size = New System.Drawing.Size(27, 13)
        Me.lnkBreadcrumbStok.TabIndex = 0
        Me.lnkBreadcrumbStok.TabStop = True
        Me.lnkBreadcrumbStok.Text = "Stok"
        '
        'lblBreadcrumbSep
        '
        Me.lblBreadcrumbSep.AutoSize = True
        Me.lblBreadcrumbSep.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBreadcrumbSep.ForeColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.lblBreadcrumbSep.Location = New System.Drawing.Point(57, 16)
        Me.lblBreadcrumbSep.Name = "lblBreadcrumbSep"
        Me.lblBreadcrumbSep.Size = New System.Drawing.Size(13, 13)
        Me.lblBreadcrumbSep.TabIndex = 1
        Me.lblBreadcrumbSep.Text = "/"
        '
        'lblBreadcrumbAktif
        '
        Me.lblBreadcrumbAktif.AutoSize = True
        Me.lblBreadcrumbAktif.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBreadcrumbAktif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblBreadcrumbAktif.Location = New System.Drawing.Point(72, 16)
        Me.lblBreadcrumbAktif.Name = "lblBreadcrumbAktif"
        Me.lblBreadcrumbAktif.Size = New System.Drawing.Size(87, 13)
        Me.lblBreadcrumbAktif.TabIndex = 2
        Me.lblBreadcrumbAktif.Text = "Catat pembelian"
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(28, 35)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(183, 31)
        Me.lblJudul.TabIndex = 3
        Me.lblJudul.Text = "Catat Pembelian"
        '
        'lblSubjudul
        '
        Me.lblSubjudul.AutoSize = True
        Me.lblSubjudul.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSubjudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblSubjudul.Location = New System.Drawing.Point(28, 70)
        Me.lblSubjudul.Name = "lblSubjudul"
        Me.lblSubjudul.Size = New System.Drawing.Size(268, 15)
        Me.lblSubjudul.TabIndex = 4
        Me.lblSubjudul.Text = "Stok bertambah otomatis setelah pembelian disimpan."
        '
        'pnlKiriCard
        '
        Me.pnlKiriCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlKiriCard.BackColor = System.Drawing.Color.White
        Me.pnlKiriCard.Controls.Add(Me.lblCatatanRumus)
        Me.pnlKiriCard.Controls.Add(Me.btnTambahBahan)
        Me.pnlKiriCard.Controls.Add(Me.pnlBarisBahan)
        Me.pnlKiriCard.Controls.Add(Me.lblColSubtotal)
        Me.pnlKiriCard.Controls.Add(Me.lblColHarga)
        Me.pnlKiriCard.Controls.Add(Me.lblColJumlah)
        Me.pnlKiriCard.Controls.Add(Me.lblColBahan)
        Me.pnlKiriCard.Controls.Add(Me.lblSectionBahan)
        Me.pnlKiriCard.Controls.Add(Me.lblHintSupplier)
        Me.pnlKiriCard.Controls.Add(Me.txtSupplier)
        Me.pnlKiriCard.Controls.Add(Me.lblLabelSupplier)
        Me.pnlKiriCard.Controls.Add(Me.dtpTanggal)
        Me.pnlKiriCard.Controls.Add(Me.lblLabelTanggal)
        Me.pnlKiriCard.Location = New System.Drawing.Point(28, 108)
        Me.pnlKiriCard.Name = "pnlKiriCard"
        Me.pnlKiriCard.Size = New System.Drawing.Size(736, 480)
        Me.pnlKiriCard.TabIndex = 1
        '
        'lblLabelTanggal
        '
        Me.lblLabelTanggal.AutoSize = True
        Me.lblLabelTanggal.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblLabelTanggal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblLabelTanggal.Location = New System.Drawing.Point(22, 22)
        Me.lblLabelTanggal.Name = "lblLabelTanggal"
        Me.lblLabelTanggal.Size = New System.Drawing.Size(75, 13)
        Me.lblLabelTanggal.TabIndex = 0
        Me.lblLabelTanggal.Text = "Tanggal beli"
        '
        'dtpTanggal
        '
        Me.dtpTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpTanggal.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggal.Location = New System.Drawing.Point(22, 42)
        Me.dtpTanggal.Name = "dtpTanggal"
        Me.dtpTanggal.Size = New System.Drawing.Size(172, 23)
        Me.dtpTanggal.TabIndex = 1
        '
        'lblLabelSupplier
        '
        Me.lblLabelSupplier.AutoSize = True
        Me.lblLabelSupplier.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblLabelSupplier.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblLabelSupplier.Location = New System.Drawing.Point(212, 22)
        Me.lblLabelSupplier.Name = "lblLabelSupplier"
        Me.lblLabelSupplier.Size = New System.Drawing.Size(166, 13)
        Me.lblLabelSupplier.TabIndex = 2
        Me.lblLabelSupplier.Text = "Supplier / toko (opsional)"
        '
        'txtSupplier
        '
        Me.txtSupplier.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSupplier.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSupplier.Location = New System.Drawing.Point(212, 42)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(500, 23)
        Me.txtSupplier.TabIndex = 3
        '
        'lblHintSupplier
        '
        Me.lblHintSupplier.AutoSize = True
        Me.lblHintSupplier.Font = New System.Drawing.Font("Segoe UI", 7.75!)
        Me.lblHintSupplier.ForeColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.lblHintSupplier.Location = New System.Drawing.Point(212, 70)
        Me.lblHintSupplier.Name = "lblHintSupplier"
        Me.lblHintSupplier.Size = New System.Drawing.Size(152, 13)
        Me.lblHintSupplier.TabIndex = 4
        Me.lblHintSupplier.Text = "Contoh: nama toko atau supplier."
        '
        'lblSectionBahan
        '
        Me.lblSectionBahan.AutoSize = True
        Me.lblSectionBahan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSectionBahan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblSectionBahan.Location = New System.Drawing.Point(22, 102)
        Me.lblSectionBahan.Name = "lblSectionBahan"
        Me.lblSectionBahan.Size = New System.Drawing.Size(134, 17)
        Me.lblSectionBahan.TabIndex = 5
        Me.lblSectionBahan.Text = "Bahan yang dibeli"
        '
        'lblColBahan
        '
        Me.lblColBahan.AutoSize = True
        Me.lblColBahan.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblColBahan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblColBahan.Location = New System.Drawing.Point(22, 128)
        Me.lblColBahan.Name = "lblColBahan"
        Me.lblColBahan.Size = New System.Drawing.Size(37, 13)
        Me.lblColBahan.TabIndex = 6
        Me.lblColBahan.Text = "Bahan"
        '
        'lblColJumlah
        '
        Me.lblColJumlah.AutoSize = True
        Me.lblColJumlah.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblColJumlah.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblColJumlah.Location = New System.Drawing.Point(172, 128)
        Me.lblColJumlah.Name = "lblColJumlah"
        Me.lblColJumlah.Size = New System.Drawing.Size(40, 13)
        Me.lblColJumlah.TabIndex = 7
        Me.lblColJumlah.Text = "Jumlah"
        '
        'lblColHarga
        '
        Me.lblColHarga.AutoSize = True
        Me.lblColHarga.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblColHarga.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblColHarga.Location = New System.Drawing.Point(344, 128)
        Me.lblColHarga.Name = "lblColHarga"
        Me.lblColHarga.Size = New System.Drawing.Size(70, 13)
        Me.lblColHarga.TabIndex = 8
        Me.lblColHarga.Text = "Harga satuan"
        '
        'lblColSubtotal
        '
        Me.lblColSubtotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblColSubtotal.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblColSubtotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblColSubtotal.Location = New System.Drawing.Point(564, 128)
        Me.lblColSubtotal.Name = "lblColSubtotal"
        Me.lblColSubtotal.Size = New System.Drawing.Size(112, 13)
        Me.lblColSubtotal.TabIndex = 9
        Me.lblColSubtotal.Text = "Subtotal"
        Me.lblColSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlBarisBahan
        '
        Me.pnlBarisBahan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlBarisBahan.AutoScroll = True
        Me.pnlBarisBahan.BackColor = System.Drawing.Color.White
        Me.pnlBarisBahan.Location = New System.Drawing.Point(22, 148)
        Me.pnlBarisBahan.Name = "pnlBarisBahan"
        Me.pnlBarisBahan.Size = New System.Drawing.Size(692, 250)
        Me.pnlBarisBahan.TabIndex = 10
        '
        'btnTambahBahan
        '
        Me.btnTambahBahan.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnTambahBahan.BackColor = System.Drawing.Color.White
        Me.btnTambahBahan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahBahan.FlatAppearance.BorderSize = 0
        Me.btnTambahBahan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahBahan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnTambahBahan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnTambahBahan.Location = New System.Drawing.Point(22, 412)
        Me.btnTambahBahan.Name = "btnTambahBahan"
        Me.btnTambahBahan.Size = New System.Drawing.Size(124, 34)
        Me.btnTambahBahan.TabIndex = 11
        Me.btnTambahBahan.Text = "+ Tambah bahan"
        Me.btnTambahBahan.UseVisualStyleBackColor = False
        '
        'lblCatatanRumus
        '
        Me.lblCatatanRumus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblCatatanRumus.AutoSize = True
        Me.lblCatatanRumus.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblCatatanRumus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.lblCatatanRumus.Location = New System.Drawing.Point(158, 422)
        Me.lblCatatanRumus.Name = "lblCatatanRumus"
        Me.lblCatatanRumus.Size = New System.Drawing.Size(256, 13)
        Me.lblCatatanRumus.TabIndex = 12
        Me.lblCatatanRumus.Text = "Subtotal dihitung otomatis: jumlah × harga satuan."
        '
        'pnlKananCard
        '
        Me.pnlKananCard.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlKananCard.BackColor = System.Drawing.Color.White
        Me.pnlKananCard.Controls.Add(Me.lblDicatatOleh)
        Me.pnlKananCard.Controls.Add(Me.btnBatal)
        Me.pnlKananCard.Controls.Add(Me.btnSimpan)
        Me.pnlKananCard.Controls.Add(Me.pnlRingkasanKonten)
        Me.pnlKananCard.Controls.Add(Me.lblRingkasanJudul)
        Me.pnlKananCard.Location = New System.Drawing.Point(782, 108)
        Me.pnlKananCard.Name = "pnlKananCard"
        Me.pnlKananCard.Size = New System.Drawing.Size(310, 420)
        Me.pnlKananCard.TabIndex = 2
        '
        'lblRingkasanJudul
        '
        Me.lblRingkasanJudul.AutoSize = True
        Me.lblRingkasanJudul.Font = New System.Drawing.Font("Segoe UI", 7.25!, System.Drawing.FontStyle.Bold)
        Me.lblRingkasanJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblRingkasanJudul.Location = New System.Drawing.Point(22, 20)
        Me.lblRingkasanJudul.Name = "lblRingkasanJudul"
        Me.lblRingkasanJudul.Size = New System.Drawing.Size(74, 13)
        Me.lblRingkasanJudul.TabIndex = 0
        Me.lblRingkasanJudul.Text = "RINGKASAN"
        '
        'pnlRingkasanKonten
        '
        Me.pnlRingkasanKonten.BackColor = System.Drawing.Color.White
        Me.pnlRingkasanKonten.Location = New System.Drawing.Point(22, 42)
        Me.pnlRingkasanKonten.Name = "pnlRingkasanKonten"
        Me.pnlRingkasanKonten.Size = New System.Drawing.Size(266, 220)
        Me.pnlRingkasanKonten.TabIndex = 1
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(134, Byte), Integer))
        Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpan.ForeColor = System.Drawing.Color.White
        Me.btnSimpan.Location = New System.Drawing.Point(22, 274)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(266, 38)
        Me.btnSimpan.TabIndex = 2
        Me.btnSimpan.Text = "Simpan pembelian"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        Me.btnBatal.BackColor = System.Drawing.Color.White
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.btnBatal.Location = New System.Drawing.Point(22, 320)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(266, 32)
        Me.btnBatal.TabIndex = 3
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'lblDicatatOleh
        '
        Me.lblDicatatOleh.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.lblDicatatOleh.ForeColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.lblDicatatOleh.Location = New System.Drawing.Point(22, 358)
        Me.lblDicatatOleh.Name = "lblDicatatOleh"
        Me.lblDicatatOleh.Size = New System.Drawing.Size(266, 18)
        Me.lblDicatatOleh.TabIndex = 4
        Me.lblDicatatOleh.Text = "Dicatat oleh Admin"
        Me.lblDicatatOleh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DialogBeliStok
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1120, 620)
        Me.Controls.Add(Me.pnlKananCard)
        Me.Controls.Add(Me.pnlKiriCard)
        Me.Controls.Add(Me.pnlHeader)
        Me.MinimumSize = New System.Drawing.Size(880, 560)
        Me.Name = "DialogBeliStok"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Catat Pembelian"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlKiriCard.ResumeLayout(False)
        Me.pnlKiriCard.PerformLayout()
        Me.pnlKananCard.ResumeLayout(False)
        Me.pnlKananCard.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lnkBreadcrumbStok As System.Windows.Forms.LinkLabel
    Friend WithEvents lblBreadcrumbSep As System.Windows.Forms.Label
    Friend WithEvents lblBreadcrumbAktif As System.Windows.Forms.Label
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents pnlKiriCard As System.Windows.Forms.Panel
    Friend WithEvents lblLabelTanggal As System.Windows.Forms.Label
    Friend WithEvents dtpTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblLabelSupplier As System.Windows.Forms.Label
    Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
    Friend WithEvents lblHintSupplier As System.Windows.Forms.Label
    Friend WithEvents lblSectionBahan As System.Windows.Forms.Label
    Friend WithEvents lblColBahan As System.Windows.Forms.Label
    Friend WithEvents lblColJumlah As System.Windows.Forms.Label
    Friend WithEvents lblColHarga As System.Windows.Forms.Label
    Friend WithEvents lblColSubtotal As System.Windows.Forms.Label
    Friend WithEvents pnlBarisBahan As System.Windows.Forms.Panel
    Friend WithEvents btnTambahBahan As System.Windows.Forms.Button
    Friend WithEvents lblCatatanRumus As System.Windows.Forms.Label
    Friend WithEvents pnlKananCard As System.Windows.Forms.Panel
    Friend WithEvents lblRingkasanJudul As System.Windows.Forms.Label
    Friend WithEvents pnlRingkasanKonten As System.Windows.Forms.Panel
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents lblDicatatOleh As System.Windows.Forms.Label
End Class