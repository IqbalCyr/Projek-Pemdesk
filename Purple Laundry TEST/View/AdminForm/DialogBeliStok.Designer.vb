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
        pnlHeader = New Panel()
        lblBreadcrumbAktif = New Label()
        lblBreadcrumbSep = New Label()
        lnkBreadcrumbStok = New LinkLabel()
        lblSubjudul = New Label()
        lblJudul = New Label()
        pnlKiriCard = New Panel()
        lblCatatanRumus = New Label()
        btnTambahBahan = New Button()
        pnlBarisBahan = New Panel()
        lblColSubtotal = New Label()
        lblColHarga = New Label()
        lblColJumlah = New Label()
        lblColBahan = New Label()
        lblSectionBahan = New Label()
        lblHintSupplier = New Label()
        txtSupplier = New TextBox()
        lblLabelSupplier = New Label()
        dtpTanggal = New DateTimePicker()
        lblLabelTanggal = New Label()
        pnlKananCard = New Panel()
        lblDicatatOleh = New Label()
        btnBatal = New Button()
        btnSimpan = New Button()
        pnlRingkasanKonten = New Panel()
        lblRingkasanJudul = New Label()
        pnlHeader.SuspendLayout()
        pnlKiriCard.SuspendLayout()
        pnlKananCard.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlHeader.Controls.Add(lblBreadcrumbAktif)
        pnlHeader.Controls.Add(lblBreadcrumbSep)
        pnlHeader.Controls.Add(lnkBreadcrumbStok)
        pnlHeader.Controls.Add(lblSubjudul)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1120, 102)
        pnlHeader.TabIndex = 0
        ' 
        ' lblBreadcrumbAktif
        ' 
        lblBreadcrumbAktif.AutoSize = True
        lblBreadcrumbAktif.Font = New Font("Segoe UI", 8.5F)
        lblBreadcrumbAktif.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblBreadcrumbAktif.Location = New Point(72, 16)
        lblBreadcrumbAktif.Name = "lblBreadcrumbAktif"
        lblBreadcrumbAktif.Size = New Size(94, 15)
        lblBreadcrumbAktif.TabIndex = 2
        lblBreadcrumbAktif.Text = "Catat pembelian"
        ' 
        ' lblBreadcrumbSep
        ' 
        lblBreadcrumbSep.AutoSize = True
        lblBreadcrumbSep.Font = New Font("Segoe UI", 8.5F)
        lblBreadcrumbSep.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblBreadcrumbSep.Location = New Point(57, 16)
        lblBreadcrumbSep.Name = "lblBreadcrumbSep"
        lblBreadcrumbSep.Size = New Size(12, 15)
        lblBreadcrumbSep.TabIndex = 1
        lblBreadcrumbSep.Text = "/"
        ' 
        ' lnkBreadcrumbStok
        ' 
        lnkBreadcrumbStok.AutoSize = True
        lnkBreadcrumbStok.Font = New Font("Segoe UI", 8.5F)
        lnkBreadcrumbStok.Location = New Point(28, 16)
        lnkBreadcrumbStok.Name = "lnkBreadcrumbStok"
        lnkBreadcrumbStok.Size = New Size(30, 15)
        lnkBreadcrumbStok.TabIndex = 0
        lnkBreadcrumbStok.TabStop = True
        lnkBreadcrumbStok.Text = "Stok"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 9F)
        lblSubjudul.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudul.Location = New Point(28, 70)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(295, 15)
        lblSubjudul.TabIndex = 4
        lblSubjudul.Text = "Stok bertambah otomatis setelah pembelian disimpan."
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudul.Location = New Point(28, 35)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(183, 30)
        lblJudul.TabIndex = 3
        lblJudul.Text = "Catat Pembelian"
        ' 
        ' pnlKiriCard
        ' 
        pnlKiriCard.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlKiriCard.BackColor = Color.White
        pnlKiriCard.Controls.Add(lblCatatanRumus)
        pnlKiriCard.Controls.Add(btnTambahBahan)
        pnlKiriCard.Controls.Add(pnlBarisBahan)
        pnlKiriCard.Controls.Add(lblColSubtotal)
        pnlKiriCard.Controls.Add(lblColHarga)
        pnlKiriCard.Controls.Add(lblColJumlah)
        pnlKiriCard.Controls.Add(lblColBahan)
        pnlKiriCard.Controls.Add(lblSectionBahan)
        pnlKiriCard.Controls.Add(lblHintSupplier)
        pnlKiriCard.Controls.Add(txtSupplier)
        pnlKiriCard.Controls.Add(lblLabelSupplier)
        pnlKiriCard.Controls.Add(dtpTanggal)
        pnlKiriCard.Controls.Add(lblLabelTanggal)
        pnlKiriCard.Location = New Point(28, 108)
        pnlKiriCard.Name = "pnlKiriCard"
        pnlKiriCard.Size = New Size(736, 480)
        pnlKiriCard.TabIndex = 1
        ' 
        ' lblCatatanRumus
        ' 
        lblCatatanRumus.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblCatatanRumus.AutoSize = True
        lblCatatanRumus.Font = New Font("Segoe UI", 8F)
        lblCatatanRumus.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblCatatanRumus.Location = New Point(158, 422)
        lblCatatanRumus.Name = "lblCatatanRumus"
        lblCatatanRumus.Size = New Size(273, 13)
        lblCatatanRumus.TabIndex = 12
        lblCatatanRumus.Text = "Subtotal dihitung otomatis: jumlah × harga satuan."
        ' 
        ' btnTambahBahan
        ' 
        btnTambahBahan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnTambahBahan.BackColor = Color.White
        btnTambahBahan.Cursor = Cursors.Hand
        btnTambahBahan.FlatAppearance.BorderSize = 0
        btnTambahBahan.FlatStyle = FlatStyle.Flat
        btnTambahBahan.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnTambahBahan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        btnTambahBahan.Location = New Point(22, 412)
        btnTambahBahan.Name = "btnTambahBahan"
        btnTambahBahan.Size = New Size(124, 34)
        btnTambahBahan.TabIndex = 11
        btnTambahBahan.Text = "+ Tambah bahan"
        btnTambahBahan.UseVisualStyleBackColor = False
        ' 
        ' pnlBarisBahan
        ' 
        pnlBarisBahan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlBarisBahan.AutoScroll = True
        pnlBarisBahan.BackColor = Color.White
        pnlBarisBahan.Location = New Point(22, 148)
        pnlBarisBahan.Name = "pnlBarisBahan"
        pnlBarisBahan.Size = New Size(692, 250)
        pnlBarisBahan.TabIndex = 10
        ' 
        ' lblColSubtotal
        ' 
        lblColSubtotal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblColSubtotal.Font = New Font("Segoe UI", 8F)
        lblColSubtotal.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblColSubtotal.Location = New Point(564, 128)
        lblColSubtotal.Name = "lblColSubtotal"
        lblColSubtotal.Size = New Size(112, 13)
        lblColSubtotal.TabIndex = 9
        lblColSubtotal.Text = "Subtotal"
        lblColSubtotal.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblColHarga
        ' 
        lblColHarga.AutoSize = True
        lblColHarga.Font = New Font("Segoe UI", 8F)
        lblColHarga.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblColHarga.Location = New Point(344, 128)
        lblColHarga.Name = "lblColHarga"
        lblColHarga.Size = New Size(76, 13)
        lblColHarga.TabIndex = 8
        lblColHarga.Text = "Harga satuan"
        ' 
        ' lblColJumlah
        ' 
        lblColJumlah.AutoSize = True
        lblColJumlah.Font = New Font("Segoe UI", 8F)
        lblColJumlah.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblColJumlah.Location = New Point(172, 128)
        lblColJumlah.Name = "lblColJumlah"
        lblColJumlah.Size = New Size(43, 13)
        lblColJumlah.TabIndex = 7
        lblColJumlah.Text = "Jumlah"
        ' 
        ' lblColBahan
        ' 
        lblColBahan.AutoSize = True
        lblColBahan.Font = New Font("Segoe UI", 8F)
        lblColBahan.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblColBahan.Location = New Point(22, 128)
        lblColBahan.Name = "lblColBahan"
        lblColBahan.Size = New Size(40, 13)
        lblColBahan.TabIndex = 6
        lblColBahan.Text = "Bahan"
        ' 
        ' lblSectionBahan
        ' 
        lblSectionBahan.AutoSize = True
        lblSectionBahan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblSectionBahan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblSectionBahan.Location = New Point(22, 102)
        lblSectionBahan.Name = "lblSectionBahan"
        lblSectionBahan.Size = New Size(119, 17)
        lblSectionBahan.TabIndex = 5
        lblSectionBahan.Text = "Bahan yang dibeli"
        ' 
        ' lblHintSupplier
        ' 
        lblHintSupplier.AutoSize = True
        lblHintSupplier.Font = New Font("Segoe UI", 7.75F)
        lblHintSupplier.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblHintSupplier.Location = New Point(212, 70)
        lblHintSupplier.Name = "lblHintSupplier"
        lblHintSupplier.Size = New Size(181, 13)
        lblHintSupplier.TabIndex = 4
        lblHintSupplier.Text = "Contoh: nama toko atau supplier."
        ' 
        ' txtSupplier
        ' 
        txtSupplier.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtSupplier.Font = New Font("Segoe UI", 9F)
        txtSupplier.Location = New Point(212, 42)
        txtSupplier.Name = "txtSupplier"
        txtSupplier.Size = New Size(500, 23)
        txtSupplier.TabIndex = 3
        ' 
        ' lblLabelSupplier
        ' 
        lblLabelSupplier.AutoSize = True
        lblLabelSupplier.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblLabelSupplier.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblLabelSupplier.Location = New Point(212, 22)
        lblLabelSupplier.Name = "lblLabelSupplier"
        lblLabelSupplier.Size = New Size(146, 15)
        lblLabelSupplier.TabIndex = 2
        lblLabelSupplier.Text = "Supplier / toko (opsional)"
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.Font = New Font("Segoe UI", 9F)
        dtpTanggal.Format = DateTimePickerFormat.Short
        dtpTanggal.Location = New Point(22, 42)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(172, 23)
        dtpTanggal.TabIndex = 1
        ' 
        ' lblLabelTanggal
        ' 
        lblLabelTanggal.AutoSize = True
        lblLabelTanggal.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblLabelTanggal.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblLabelTanggal.Location = New Point(22, 22)
        lblLabelTanggal.Name = "lblLabelTanggal"
        lblLabelTanggal.Size = New Size(72, 15)
        lblLabelTanggal.TabIndex = 0
        lblLabelTanggal.Text = "Tanggal beli"
        ' 
        ' pnlKananCard
        ' 
        pnlKananCard.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        pnlKananCard.BackColor = Color.White
        pnlKananCard.Controls.Add(lblDicatatOleh)
        pnlKananCard.Controls.Add(btnBatal)
        pnlKananCard.Controls.Add(btnSimpan)
        pnlKananCard.Controls.Add(pnlRingkasanKonten)
        pnlKananCard.Controls.Add(lblRingkasanJudul)
        pnlKananCard.Location = New Point(782, 108)
        pnlKananCard.Name = "pnlKananCard"
        pnlKananCard.Size = New Size(310, 420)
        pnlKananCard.TabIndex = 2
        ' 
        ' lblDicatatOleh
        ' 
        lblDicatatOleh.Font = New Font("Segoe UI", 7.5F)
        lblDicatatOleh.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblDicatatOleh.Location = New Point(22, 358)
        lblDicatatOleh.Name = "lblDicatatOleh"
        lblDicatatOleh.Size = New Size(266, 18)
        lblDicatatOleh.TabIndex = 4
        lblDicatatOleh.Text = "Dicatat oleh Admin"
        lblDicatatOleh.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnBatal
        ' 
        btnBatal.BackColor = Color.White
        btnBatal.Cursor = Cursors.Hand
        btnBatal.FlatAppearance.BorderSize = 0
        btnBatal.FlatStyle = FlatStyle.Flat
        btnBatal.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnBatal.Location = New Point(22, 320)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(266, 32)
        btnBatal.TabIndex = 3
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = False
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.FromArgb(CByte(142), CByte(68), CByte(173))
        btnSimpan.Cursor = Cursors.Hand
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(22, 274)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(266, 38)
        btnSimpan.TabIndex = 2
        btnSimpan.Text = "Simpan pembelian"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' pnlRingkasanKonten
        ' 
        pnlRingkasanKonten.BackColor = Color.White
        pnlRingkasanKonten.Location = New Point(22, 42)
        pnlRingkasanKonten.Name = "pnlRingkasanKonten"
        pnlRingkasanKonten.Size = New Size(266, 220)
        pnlRingkasanKonten.TabIndex = 1
        ' 
        ' lblRingkasanJudul
        ' 
        lblRingkasanJudul.AutoSize = True
        lblRingkasanJudul.Font = New Font("Segoe UI", 7.25F, FontStyle.Bold)
        lblRingkasanJudul.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblRingkasanJudul.Location = New Point(22, 20)
        lblRingkasanJudul.Name = "lblRingkasanJudul"
        lblRingkasanJudul.Size = New Size(64, 12)
        lblRingkasanJudul.TabIndex = 0
        lblRingkasanJudul.Text = "RINGKASAN"
        ' 
        ' DialogBeliStok
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        ClientSize = New Size(1120, 620)
        Controls.Add(pnlKananCard)
        Controls.Add(pnlKiriCard)
        Controls.Add(pnlHeader)
        MinimumSize = New Size(880, 560)
        Name = "DialogBeliStok"
        StartPosition = FormStartPosition.CenterParent
        Text = "Catat Pembelian"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlKiriCard.ResumeLayout(False)
        pnlKiriCard.PerformLayout()
        pnlKananCard.ResumeLayout(False)
        pnlKananCard.PerformLayout()
        ResumeLayout(False)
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