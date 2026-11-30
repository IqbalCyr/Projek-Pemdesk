Imports System.Drawing.Drawing2D
Imports System.Globalization

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormInputLayanan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        pnlKonten = New Panel()
        pnlFooter = New Panel()
        btnSimpan = New Button()
        btnBatal = New Button()
        chkAktif = New CheckBox()
        lnkTambahBahan = New LinkLabel()
        flpBahanStok = New FlowLayoutPanel()
        lblSubBahan = New Label()
        lblJudulBahan = New Label()
        pnlExpressDetail = New Panel()
        lblSatuanDurasiExp = New Label()
        txtDurasiExpress = New TextBox()
        lblJdlDurasiExp = New Label()
        txtTambahanExpress = New TextBox()
        lblJdlHargaExp = New Label()
        chkExpress = New CheckBox()
        lblSatuanEstimasi = New Label()
        txtEstimasiHari = New TextBox()
        lblJdlEstimasi = New Label()
        txtHargaReguler = New TextBox()
        lblJdlHarga = New Label()
        cmbSatuan = New ComboBox()
        lblJdlSatuan = New Label()
        cmbKategori = New ComboBox()
        lblJdlKategori = New Label()
        txtNamaLayanan = New TextBox()
        lblJdlNama = New Label()
        lblSubjudulForm = New Label()
        lblJudulForm = New Label()
        pnlKonten.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlExpressDetail.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlKonten
        ' 
        pnlKonten.AutoScroll = True
        pnlKonten.BackColor = Color.White
        pnlKonten.Controls.Add(pnlFooter)
        pnlKonten.Controls.Add(chkAktif)
        pnlKonten.Controls.Add(lnkTambahBahan)
        pnlKonten.Controls.Add(flpBahanStok)
        pnlKonten.Controls.Add(lblSubBahan)
        pnlKonten.Controls.Add(lblJudulBahan)
        pnlKonten.Controls.Add(pnlExpressDetail)
        pnlKonten.Controls.Add(chkExpress)
        pnlKonten.Controls.Add(lblSatuanEstimasi)
        pnlKonten.Controls.Add(txtEstimasiHari)
        pnlKonten.Controls.Add(lblJdlEstimasi)
        pnlKonten.Controls.Add(txtHargaReguler)
        pnlKonten.Controls.Add(lblJdlHarga)
        pnlKonten.Controls.Add(cmbSatuan)
        pnlKonten.Controls.Add(lblJdlSatuan)
        pnlKonten.Controls.Add(cmbKategori)
        pnlKonten.Controls.Add(lblJdlKategori)
        pnlKonten.Controls.Add(txtNamaLayanan)
        pnlKonten.Controls.Add(lblJdlNama)
        pnlKonten.Controls.Add(lblSubjudulForm)
        pnlKonten.Controls.Add(lblJudulForm)
        pnlKonten.Dock = DockStyle.Fill
        pnlKonten.Location = New Point(0, 0)
        pnlKonten.Name = "pnlKonten"
        pnlKonten.Padding = New Padding(28, 24, 28, 20)
        pnlKonten.Size = New Size(560, 760)
        pnlKonten.TabIndex = 0
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI", 14.5F, FontStyle.Bold)
        lblJudulForm.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulForm.Location = New Point(28, 22)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(134, 27)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Ubah layanan"
        ' 
        ' lblSubjudulForm
        ' 
        lblSubjudulForm.AutoSize = True
        lblSubjudulForm.Font = New Font("Segoe UI", 8.75F)
        lblSubjudulForm.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudulForm.Location = New Point(30, 52)
        lblSubjudulForm.Name = "lblSubjudulForm"
        lblSubjudulForm.Size = New Size(359, 15)
        lblSubjudulForm.TabIndex = 1
        lblSubjudulForm.Text = "Perubahan harga, durasi, status, dan bahan dicatat di Log Aktivitas."
        ' 
        ' lblJdlNama
        ' 
        lblJdlNama.AutoSize = True
        lblJdlNama.Font = New Font("Segoe UI", 8.75F)
        lblJdlNama.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJdlNama.Location = New Point(28, 84)
        lblJdlNama.Name = "lblJdlNama"
        lblJdlNama.Size = New Size(98, 15)
        lblJdlNama.TabIndex = 2
        lblJdlNama.Text = "Nama layanan *"
        ' 
        ' txtNamaLayanan
        ' 
        txtNamaLayanan.BorderStyle = BorderStyle.FixedSingle
        txtNamaLayanan.Font = New Font("Segoe UI", 9.5F)
        txtNamaLayanan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtNamaLayanan.Location = New Point(28, 105)
        txtNamaLayanan.Name = "txtNamaLayanan"
        txtNamaLayanan.Size = New Size(504, 24)
        txtNamaLayanan.TabIndex = 3
        ' 
        ' lblJdlKategori
        ' 
        lblJdlKategori.AutoSize = True
        lblJdlKategori.Font = New Font("Segoe UI", 8.75F)
        lblJdlKategori.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJdlKategori.Location = New Point(28, 144)
        lblJdlKategori.Name = "lblJdlKategori"
        lblJdlKategori.Size = New Size(52, 15)
        lblJdlKategori.TabIndex = 4
        lblJdlKategori.Text = "Kategori"
        ' 
        ' cmbKategori
        ' 
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKategori.FlatStyle = FlatStyle.Flat
        cmbKategori.Font = New Font("Segoe UI", 9.5F)
        cmbKategori.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        cmbKategori.FormattingEnabled = True
        cmbKategori.Location = New Point(28, 165)
        cmbKategori.Name = "cmbKategori"
        cmbKategori.Size = New Size(242, 25)
        cmbKategori.TabIndex = 5
        ' 
        ' lblJdlSatuan
        ' 
        lblJdlSatuan.AutoSize = True
        lblJdlSatuan.Font = New Font("Segoe UI", 8.75F)
        lblJdlSatuan.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJdlSatuan.Location = New Point(290, 144)
        lblJdlSatuan.Name = "lblJdlSatuan"
        lblJdlSatuan.Size = New Size(42, 15)
        lblJdlSatuan.TabIndex = 6
        lblJdlSatuan.Text = "Satuan"
        ' 
        ' cmbSatuan
        ' 
        cmbSatuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSatuan.FlatStyle = FlatStyle.Flat
        cmbSatuan.Font = New Font("Segoe UI", 9.5F)
        cmbSatuan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        cmbSatuan.FormattingEnabled = True
        cmbSatuan.Location = New Point(290, 165)
        cmbSatuan.Name = "cmbSatuan"
        cmbSatuan.Size = New Size(242, 25)
        cmbSatuan.TabIndex = 7
        ' 
        ' lblJdlHarga
        ' 
        lblJdlHarga.AutoSize = True
        lblJdlHarga.Font = New Font("Segoe UI", 8.75F)
        lblJdlHarga.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJdlHarga.Location = New Point(28, 206)
        lblJdlHarga.Name = "lblJdlHarga"
        lblJdlHarga.Size = New Size(113, 15)
        lblJdlHarga.TabIndex = 8
        lblJdlHarga.Text = "Harga per satuan *"
        ' 
        ' txtHargaReguler
        ' 
        txtHargaReguler.BorderStyle = BorderStyle.FixedSingle
        txtHargaReguler.Font = New Font("Segoe UI", 9.5F)
        txtHargaReguler.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtHargaReguler.Location = New Point(28, 227)
        txtHargaReguler.Name = "txtHargaReguler"
        txtHargaReguler.Size = New Size(242, 24)
        txtHargaReguler.TabIndex = 9
        ' 
        ' lblJdlEstimasi
        ' 
        lblJdlEstimasi.AutoSize = True
        lblJdlEstimasi.Font = New Font("Segoe UI", 8.75F)
        lblJdlEstimasi.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJdlEstimasi.Location = New Point(290, 206)
        lblJdlEstimasi.Name = "lblJdlEstimasi"
        lblJdlEstimasi.Size = New Size(89, 15)
        lblJdlEstimasi.TabIndex = 10
        lblJdlEstimasi.Text = "Estimasi durasi"
        ' 
        ' txtEstimasiHari
        ' 
        txtEstimasiHari.BorderStyle = BorderStyle.FixedSingle
        txtEstimasiHari.Font = New Font("Segoe UI", 9.5F)
        txtEstimasiHari.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtEstimasiHari.Location = New Point(290, 227)
        txtEstimasiHari.Name = "txtEstimasiHari"
        txtEstimasiHari.Size = New Size(110, 24)
        txtEstimasiHari.TabIndex = 11
        ' 
        ' lblSatuanEstimasi
        ' 
        lblSatuanEstimasi.AutoSize = True
        lblSatuanEstimasi.Font = New Font("Segoe UI", 9.25F)
        lblSatuanEstimasi.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblSatuanEstimasi.Location = New Point(408, 230)
        lblSatuanEstimasi.Name = "lblSatuanEstimasi"
        lblSatuanEstimasi.Size = New Size(26, 16)
        lblSatuanEstimasi.TabIndex = 12
        lblSatuanEstimasi.Text = "hari"
        ' 
        ' chkExpress
        ' 
        chkExpress.AutoSize = True
        chkExpress.Cursor = Cursors.Hand
        chkExpress.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        chkExpress.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        chkExpress.Location = New Point(28, 270)
        chkExpress.Name = "chkExpress"
        chkExpress.Size = New Size(165, 20)
        chkExpress.TabIndex = 13
        chkExpress.Text = "Tersedia layanan express"
        chkExpress.UseVisualStyleBackColor = True
        ' 
        ' pnlExpressDetail
        ' 
        pnlExpressDetail.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlExpressDetail.Controls.Add(lblSatuanDurasiExp)
        pnlExpressDetail.Controls.Add(txtDurasiExpress)
        pnlExpressDetail.Controls.Add(lblJdlDurasiExp)
        pnlExpressDetail.Controls.Add(txtTambahanExpress)
        pnlExpressDetail.Controls.Add(lblJdlHargaExp)
        pnlExpressDetail.Location = New Point(28, 300)
        pnlExpressDetail.Name = "pnlExpressDetail"
        pnlExpressDetail.Size = New Size(504, 86)
        pnlExpressDetail.TabIndex = 14
        ' 
        ' lblJdlHargaExp
        ' 
        lblJdlHargaExp.AutoSize = True
        lblJdlHargaExp.BackColor = Color.Transparent
        lblJdlHargaExp.Font = New Font("Segoe UI", 8.5F)
        lblJdlHargaExp.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblJdlHargaExp.Location = New Point(16, 14)
        lblJdlHargaExp.Name = "lblJdlHargaExp"
        lblJdlHargaExp.Size = New Size(141, 15)
        lblJdlHargaExp.TabIndex = 0
        lblJdlHargaExp.Text = "Tambahan harga express *"
        ' 
        ' txtTambahanExpress
        ' 
        txtTambahanExpress.BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtTambahanExpress.BorderStyle = BorderStyle.FixedSingle
        txtTambahanExpress.Font = New Font("Segoe UI", 9.5F)
        txtTambahanExpress.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        txtTambahanExpress.Location = New Point(16, 35)
        txtTambahanExpress.Name = "txtTambahanExpress"
        txtTambahanExpress.Size = New Size(224, 24)
        txtTambahanExpress.TabIndex = 1
        ' 
        ' lblJdlDurasiExp
        ' 
        lblJdlDurasiExp.AutoSize = True
        lblJdlDurasiExp.BackColor = Color.Transparent
        lblJdlDurasiExp.Font = New Font("Segoe UI", 8.5F)
        lblJdlDurasiExp.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblJdlDurasiExp.Location = New Point(256, 14)
        lblJdlDurasiExp.Name = "lblJdlDurasiExp"
        lblJdlDurasiExp.Size = New Size(173, 15)
        lblJdlDurasiExp.TabIndex = 2
        lblJdlDurasiExp.Text = "Durasi express (hari, 0 = hari ini)"
        ' 
        ' txtDurasiExpress
        ' 
        txtDurasiExpress.BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtDurasiExpress.BorderStyle = BorderStyle.FixedSingle
        txtDurasiExpress.Font = New Font("Segoe UI", 9.5F)
        txtDurasiExpress.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        txtDurasiExpress.Location = New Point(256, 35)
        txtDurasiExpress.Name = "txtDurasiExpress"
        txtDurasiExpress.Size = New Size(110, 24)
        txtDurasiExpress.TabIndex = 3
        ' 
        ' lblSatuanDurasiExp
        ' 
        lblSatuanDurasiExp.AutoSize = True
        lblSatuanDurasiExp.BackColor = Color.Transparent
        lblSatuanDurasiExp.Font = New Font("Segoe UI", 9.25F)
        lblSatuanDurasiExp.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblSatuanDurasiExp.Location = New Point(374, 38)
        lblSatuanDurasiExp.Name = "lblSatuanDurasiExp"
        lblSatuanDurasiExp.Size = New Size(26, 16)
        lblSatuanDurasiExp.TabIndex = 4
        lblSatuanDurasiExp.Text = "hari"
        ' 
        ' lblJudulBahan
        ' 
        lblJudulBahan.AutoSize = True
        lblJudulBahan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblJudulBahan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulBahan.Location = New Point(28, 406)
        lblJudulBahan.Name = "lblJudulBahan"
        lblJudulBahan.Size = New Size(165, 19)
        lblJudulBahan.TabIndex = 15
        lblJudulBahan.Text = "Bahan stok yang dipakai"
        ' 
        ' lblSubBahan
        ' 
        lblSubBahan.AutoSize = True
        lblSubBahan.Font = New Font("Segoe UI", 8.5F)
        lblSubBahan.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubBahan.Location = New Point(28, 428)
        lblSubBahan.Name = "lblSubBahan"
        lblSubBahan.Size = New Size(219, 15)
        lblSubBahan.TabIndex = 16
        lblSubBahan.Text = "Pemakaian bahan per 1 satuan layanan."
        ' 
        ' flpBahanStok
        ' 
        flpBahanStok.AutoScroll = True
        flpBahanStok.FlowDirection = FlowDirection.TopDown
        flpBahanStok.Location = New Point(28, 453)
        flpBahanStok.Name = "flpBahanStok"
        flpBahanStok.Size = New Size(504, 136)
        flpBahanStok.TabIndex = 17
        flpBahanStok.WrapContents = False
        ' 
        ' lnkTambahBahan
        ' 
        lnkTambahBahan.AutoSize = True
        lnkTambahBahan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lnkTambahBahan.LinkBehavior = LinkBehavior.HoverUnderline
        lnkTambahBahan.LinkColor = Color.FromArgb(CByte(79), CByte(70), CByte(229))
        lnkTambahBahan.Location = New Point(28, 595)
        lnkTambahBahan.Name = "lnkTambahBahan"
        lnkTambahBahan.Size = New Size(94, 15)
        lnkTambahBahan.TabIndex = 18
        lnkTambahBahan.TabStop = True
        lnkTambahBahan.Text = "+ Tambah bahan"
        ' 
        ' chkAktif
        ' 
        chkAktif.AutoSize = True
        chkAktif.Cursor = Cursors.Hand
        chkAktif.Font = New Font("Segoe UI", 9.25F)
        chkAktif.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        chkAktif.Location = New Point(28, 625)
        chkAktif.Name = "chkAktif"
        chkAktif.Size = New Size(97, 20)
        chkAktif.TabIndex = 19
        chkAktif.Text = "Layanan aktif"
        chkAktif.UseVisualStyleBackColor = True
        ' 
        ' pnlFooter
        ' 
        pnlFooter.BackColor = Color.White
        pnlFooter.Controls.Add(btnBatal)
        pnlFooter.Controls.Add(btnSimpan)
        pnlFooter.Location = New Point(28, 664)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(504, 54)
        pnlFooter.TabIndex = 20
        ' 
        ' btnBatal
        ' 
        btnBatal.BackColor = Color.White
        btnBatal.Cursor = Cursors.Hand
        btnBatal.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnBatal.FlatStyle = FlatStyle.Flat
        btnBatal.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        btnBatal.Location = New Point(280, 8)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(102, 38)
        btnBatal.TabIndex = 0
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = False
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.FromArgb(CByte(79), CByte(70), CByte(229))
        btnSimpan.Cursor = Cursors.Hand
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(392, 8)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(112, 38)
        btnSimpan.TabIndex = 1
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' FormInputLayanan
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(560, 760)
        Controls.Add(pnlKonten)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormInputLayanan"
        StartPosition = FormStartPosition.CenterParent
        Text = "Layanan"
        pnlKonten.ResumeLayout(False)
        pnlKonten.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlExpressDetail.ResumeLayout(False)
        pnlExpressDetail.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlKonten As Panel
    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblSubjudulForm As Label
    Friend WithEvents lblJdlNama As Label
    Friend WithEvents txtNamaLayanan As TextBox
    Friend WithEvents lblJdlKategori As Label
    Friend WithEvents cmbKategori As ComboBox
    Friend WithEvents lblJdlSatuan As Label
    Friend WithEvents cmbSatuan As ComboBox
    Friend WithEvents lblJdlHarga As Label
    Friend WithEvents txtHargaReguler As TextBox
    Friend WithEvents lblJdlEstimasi As Label
    Friend WithEvents txtEstimasiHari As TextBox
    Friend WithEvents lblSatuanEstimasi As Label
    Friend WithEvents chkExpress As CheckBox
    Friend WithEvents pnlExpressDetail As Panel
    Friend WithEvents lblJdlHargaExp As Label
    Friend WithEvents txtTambahanExpress As TextBox
    Friend WithEvents lblJdlDurasiExp As Label
    Friend WithEvents txtDurasiExpress As TextBox
    Friend WithEvents lblSatuanDurasiExp As Label
    Friend WithEvents lblJudulBahan As Label
    Friend WithEvents lblSubBahan As Label
    Friend WithEvents flpBahanStok As FlowLayoutPanel
    Friend WithEvents lnkTambahBahan As LinkLabel
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents btnBatal As Button
    Friend WithEvents btnSimpan As Button

End Class