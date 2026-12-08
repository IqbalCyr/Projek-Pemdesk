<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKoreksiStok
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
        pnlCard = New Panel()
        btnSimpanKoreksi = New Button()
        btnBatal = New Button()
        lblLabelAlasan = New Label()
        pnlInputAlasanWrap = New Panel()
        lblPlaceholderAlasan = New Label()
        txtAlasan = New TextBox()
        lblLabelSaldoFisik = New Label()
        pnlInputFisikWrap = New Panel()
        txtSaldoFisik = New TextBox()
        lblSatuanFisik = New Label()
        pnlRingkasan = New Panel()
        lblSelisihVal = New Label()
        lblSelisihJdl = New Label()
        lblSaldoTercatatVal = New Label()
        lblSaldoTercatatJdl = New Label()
        lblLabelPilihBahan = New Label()
        cmbBahan = New ComboBox()
        btnTutup = New Button()
        lblSubjudulModal = New Label()
        lblJudulModal = New Label()
        pnlCard.SuspendLayout()
        pnlInputAlasanWrap.SuspendLayout()
        pnlInputFisikWrap.SuspendLayout()
        pnlRingkasan.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlCard
        ' 
        pnlCard.BackColor = Color.White
        pnlCard.Controls.Add(btnSimpanKoreksi)
        pnlCard.Controls.Add(btnBatal)
        pnlCard.Controls.Add(lblLabelAlasan)
        pnlCard.Controls.Add(pnlInputAlasanWrap)
        pnlCard.Controls.Add(lblLabelSaldoFisik)
        pnlCard.Controls.Add(pnlInputFisikWrap)
        pnlCard.Controls.Add(pnlRingkasan)
        pnlCard.Controls.Add(lblLabelPilihBahan)
        pnlCard.Controls.Add(cmbBahan)
        pnlCard.Controls.Add(btnTutup)
        pnlCard.Controls.Add(lblSubjudulModal)
        pnlCard.Controls.Add(lblJudulModal)
        pnlCard.Location = New Point(24, 18)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(500, 412)
        pnlCard.TabIndex = 0
        ' 
        ' btnSimpanKoreksi
        ' 
        btnSimpanKoreksi.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnSimpanKoreksi.BackColor = Color.FromArgb(CByte(142), CByte(68), CByte(173))
        btnSimpanKoreksi.Cursor = Cursors.Hand
        btnSimpanKoreksi.FlatAppearance.BorderSize = 0
        btnSimpanKoreksi.FlatStyle = FlatStyle.Flat
        btnSimpanKoreksi.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnSimpanKoreksi.ForeColor = Color.White
        btnSimpanKoreksi.Location = New Point(350, 356)
        btnSimpanKoreksi.Name = "btnSimpanKoreksi"
        btnSimpanKoreksi.Size = New Size(130, 34)
        btnSimpanKoreksi.TabIndex = 11
        btnSimpanKoreksi.Text = "Simpan Koreksi"
        btnSimpanKoreksi.UseVisualStyleBackColor = False
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnBatal.BackColor = Color.White
        btnBatal.Cursor = Cursors.Hand
        btnBatal.FlatAppearance.BorderSize = 0
        btnBatal.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        btnBatal.FlatStyle = FlatStyle.Flat
        btnBatal.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnBatal.Location = New Point(260, 356)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(84, 34)
        btnBatal.TabIndex = 10
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = False
        ' 
        ' lblLabelAlasan
        ' 
        lblLabelAlasan.AutoSize = True
        lblLabelAlasan.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        lblLabelAlasan.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblLabelAlasan.Location = New Point(20, 243)
        lblLabelAlasan.Name = "lblLabelAlasan"
        lblLabelAlasan.Size = New Size(162, 13)
        lblLabelAlasan.TabIndex = 8
        lblLabelAlasan.Text = "Alasan / Keterangan Koreksi *"
        ' 
        ' pnlInputAlasanWrap
        ' 
        pnlInputAlasanWrap.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlInputAlasanWrap.BackColor = Color.White
        pnlInputAlasanWrap.Controls.Add(lblPlaceholderAlasan)
        pnlInputAlasanWrap.Controls.Add(txtAlasan)
        pnlInputAlasanWrap.Location = New Point(20, 259)
        pnlInputAlasanWrap.Name = "pnlInputAlasanWrap"
        pnlInputAlasanWrap.Padding = New Padding(12, 8, 12, 8)
        pnlInputAlasanWrap.Size = New Size(460, 56)
        pnlInputAlasanWrap.TabIndex = 9
        ' 
        ' lblPlaceholderAlasan
        ' 
        lblPlaceholderAlasan.AutoSize = True
        lblPlaceholderAlasan.BackColor = Color.Transparent
        lblPlaceholderAlasan.Cursor = Cursors.IBeam
        lblPlaceholderAlasan.Font = New Font("Segoe UI", 8.5F)
        lblPlaceholderAlasan.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblPlaceholderAlasan.Location = New Point(12, 8)
        lblPlaceholderAlasan.Name = "lblPlaceholderAlasan"
        lblPlaceholderAlasan.Size = New Size(275, 15)
        lblPlaceholderAlasan.TabIndex = 1
        lblPlaceholderAlasan.Text = "Contoh: Stock opname mingguan, botol tumpah..."
        ' 
        ' txtAlasan
        ' 
        txtAlasan.BorderStyle = BorderStyle.None
        txtAlasan.Dock = DockStyle.Fill
        txtAlasan.Font = New Font("Segoe UI", 9F)
        txtAlasan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtAlasan.Location = New Point(12, 8)
        txtAlasan.Multiline = True
        txtAlasan.Name = "txtAlasan"
        txtAlasan.Size = New Size(436, 40)
        txtAlasan.TabIndex = 0
        ' 
        ' lblLabelSaldoFisik
        ' 
        lblLabelSaldoFisik.AutoSize = True
        lblLabelSaldoFisik.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        lblLabelSaldoFisik.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblLabelSaldoFisik.Location = New Point(20, 184)
        lblLabelSaldoFisik.Name = "lblLabelSaldoFisik"
        lblLabelSaldoFisik.Size = New Size(134, 13)
        lblLabelSaldoFisik.TabIndex = 6
        lblLabelSaldoFisik.Text = "Saldo Fisik Sebenarnya *"
        ' 
        ' pnlInputFisikWrap
        ' 
        pnlInputFisikWrap.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlInputFisikWrap.BackColor = Color.White
        pnlInputFisikWrap.Controls.Add(txtSaldoFisik)
        pnlInputFisikWrap.Controls.Add(lblSatuanFisik)
        pnlInputFisikWrap.Location = New Point(20, 200)
        pnlInputFisikWrap.Name = "pnlInputFisikWrap"
        pnlInputFisikWrap.Padding = New Padding(12, 8, 10, 8)
        pnlInputFisikWrap.Size = New Size(460, 34)
        pnlInputFisikWrap.TabIndex = 7
        ' 
        ' txtSaldoFisik
        ' 
        txtSaldoFisik.BorderStyle = BorderStyle.None
        txtSaldoFisik.Dock = DockStyle.Fill
        txtSaldoFisik.Font = New Font("Segoe UI", 9.25F)
        txtSaldoFisik.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtSaldoFisik.Location = New Point(12, 8)
        txtSaldoFisik.Name = "txtSaldoFisik"
        txtSaldoFisik.Size = New Size(382, 17)
        txtSaldoFisik.TabIndex = 0
        txtSaldoFisik.Text = "1,5"
        ' 
        ' lblSatuanFisik
        ' 
        lblSatuanFisik.Dock = DockStyle.Right
        lblSatuanFisik.Font = New Font("Segoe UI", 8.5F)
        lblSatuanFisik.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSatuanFisik.Location = New Point(394, 8)
        lblSatuanFisik.Name = "lblSatuanFisik"
        lblSatuanFisik.Size = New Size(56, 18)
        lblSatuanFisik.TabIndex = 1
        lblSatuanFisik.Text = "liter"
        lblSatuanFisik.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlRingkasan
        ' 
        pnlRingkasan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlRingkasan.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlRingkasan.Controls.Add(lblSelisihVal)
        pnlRingkasan.Controls.Add(lblSelisihJdl)
        pnlRingkasan.Controls.Add(lblSaldoTercatatVal)
        pnlRingkasan.Controls.Add(lblSaldoTercatatJdl)
        pnlRingkasan.Location = New Point(20, 115)
        pnlRingkasan.Name = "pnlRingkasan"
        pnlRingkasan.Size = New Size(460, 60)
        pnlRingkasan.TabIndex = 5
        ' 
        ' lblSelisihVal
        ' 
        lblSelisihVal.AutoSize = True
        lblSelisihVal.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblSelisihVal.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblSelisihVal.Location = New Point(236, 27)
        lblSelisihVal.Name = "lblSelisihVal"
        lblSelisihVal.Size = New Size(104, 19)
        lblSelisihVal.TabIndex = 3
        lblSelisihVal.Text = "0 liter (Sesuai)"
        ' 
        ' lblSelisihJdl
        ' 
        lblSelisihJdl.AutoSize = True
        lblSelisihJdl.Font = New Font("Segoe UI", 7.75F)
        lblSelisihJdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSelisihJdl.Location = New Point(236, 10)
        lblSelisihJdl.Name = "lblSelisihJdl"
        lblSelisihJdl.Size = New Size(107, 13)
        lblSelisihJdl.TabIndex = 2
        lblSelisihJdl.Text = "Selisih Penyesuaian"
        ' 
        ' lblSaldoTercatatVal
        ' 
        lblSaldoTercatatVal.AutoSize = True
        lblSaldoTercatatVal.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblSaldoTercatatVal.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblSaldoTercatatVal.Location = New Point(14, 27)
        lblSaldoTercatatVal.Name = "lblSaldoTercatatVal"
        lblSaldoTercatatVal.Size = New Size(60, 19)
        lblSaldoTercatatVal.TabIndex = 1
        lblSaldoTercatatVal.Text = "1,5 liter"
        ' 
        ' lblSaldoTercatatJdl
        ' 
        lblSaldoTercatatJdl.AutoSize = True
        lblSaldoTercatatJdl.Font = New Font("Segoe UI", 7.75F)
        lblSaldoTercatatJdl.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSaldoTercatatJdl.Location = New Point(14, 10)
        lblSaldoTercatatJdl.Name = "lblSaldoTercatatJdl"
        lblSaldoTercatatJdl.Size = New Size(78, 13)
        lblSaldoTercatatJdl.TabIndex = 0
        lblSaldoTercatatJdl.Text = "Saldo Tercatat"
        ' 
        ' lblLabelPilihBahan
        ' 
        lblLabelPilihBahan.AutoSize = True
        lblLabelPilihBahan.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        lblLabelPilihBahan.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblLabelPilihBahan.Location = New Point(20, 68)
        lblLabelPilihBahan.Name = "lblLabelPilihBahan"
        lblLabelPilihBahan.Size = New Size(66, 13)
        lblLabelPilihBahan.TabIndex = 3
        lblLabelPilihBahan.Text = "Pilih Bahan"
        ' 
        ' cmbBahan
        ' 
        cmbBahan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cmbBahan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbBahan.Font = New Font("Segoe UI", 9F)
        cmbBahan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        cmbBahan.FormattingEnabled = True
        cmbBahan.Location = New Point(20, 84)
        cmbBahan.Name = "cmbBahan"
        cmbBahan.Size = New Size(460, 23)
        cmbBahan.TabIndex = 4
        ' 
        ' btnTutup
        ' 
        btnTutup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTutup.BackColor = Color.Transparent
        btnTutup.Cursor = Cursors.Hand
        btnTutup.FlatAppearance.BorderSize = 0
        btnTutup.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        btnTutup.FlatStyle = FlatStyle.Flat
        btnTutup.Font = New Font("Segoe UI", 11F)
        btnTutup.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        btnTutup.Location = New Point(458, 14)
        btnTutup.Name = "btnTutup"
        btnTutup.Size = New Size(26, 26)
        btnTutup.TabIndex = 2
        btnTutup.Text = "×"
        btnTutup.UseVisualStyleBackColor = False
        ' 
        ' lblSubjudulModal
        ' 
        lblSubjudulModal.AutoSize = True
        lblSubjudulModal.Font = New Font("Segoe UI", 8.25F)
        lblSubjudulModal.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubjudulModal.Location = New Point(20, 40)
        lblSubjudulModal.Name = "lblSubjudulModal"
        lblSubjudulModal.Size = New Size(335, 13)
        lblSubjudulModal.TabIndex = 1
        lblSubjudulModal.Text = "Sesuaikan stok sistem dengan hasil hitung fisik (stock opname)."
        ' 
        ' lblJudulModal
        ' 
        lblJudulModal.AutoSize = True
        lblJudulModal.Font = New Font("Segoe UI", 13.5F, FontStyle.Bold)
        lblJudulModal.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulModal.Location = New Point(20, 14)
        lblJudulModal.Name = "lblJudulModal"
        lblJudulModal.Size = New Size(170, 25)
        lblJudulModal.TabIndex = 0
        lblJudulModal.Text = "Koreksi Saldo Stok"
        ' 
        ' FormKoreksiStok
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        ClientSize = New Size(548, 448)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.None
        Name = "FormKoreksiStok"
        StartPosition = FormStartPosition.CenterParent
        Text = "Koreksi Saldo Stok"
        pnlCard.ResumeLayout(False)
        pnlCard.PerformLayout()
        pnlInputAlasanWrap.ResumeLayout(False)
        pnlInputAlasanWrap.PerformLayout()
        pnlInputFisikWrap.ResumeLayout(False)
        pnlInputFisikWrap.PerformLayout()
        pnlRingkasan.ResumeLayout(False)
        pnlRingkasan.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlCard As Panel
    Friend WithEvents lblJudulModal As Label
    Friend WithEvents lblSubjudulModal As Label
    Friend WithEvents btnTutup As Button
    Friend WithEvents cmbBahan As ComboBox
    Friend WithEvents lblLabelPilihBahan As Label
    Friend WithEvents pnlRingkasan As Panel
    Friend WithEvents lblSaldoTercatatJdl As Label
    Friend WithEvents lblSaldoTercatatVal As Label
    Friend WithEvents lblSelisihJdl As Label
    Friend WithEvents lblSelisihVal As Label
    Friend WithEvents pnlInputFisikWrap As Panel
    Friend WithEvents txtSaldoFisik As TextBox
    Friend WithEvents lblSatuanFisik As Label
    Friend WithEvents lblLabelSaldoFisik As Label
    Friend WithEvents pnlInputAlasanWrap As Panel
    Friend WithEvents txtAlasan As TextBox
    Friend WithEvents lblPlaceholderAlasan As Label
    Friend WithEvents lblLabelAlasan As Label
    Friend WithEvents btnBatal As Button
    Friend WithEvents btnSimpanKoreksi As Button

End Class