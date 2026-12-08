<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Laporan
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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlTabel99 = New Panel()
        dgvLaporan99 = New DataGridView()
        pnlHeader99 = New Panel()
        pnlFilter99 = New Panel()
        dtpAkhir99 = New DateTimePicker()
        dtpAwal99 = New DateTimePicker()
        lblAkhir99 = New Label()
        lblAwal99 = New Label()
        cmbStatus99 = New ComboBox()
        btnEkspor99 = New Button()
        lblJudul99 = New Label()
        pnlTabel99.SuspendLayout()
        CType(dgvLaporan99, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeader99.SuspendLayout()
        pnlFilter99.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlTabel99
        ' 
        pnlTabel99.Controls.Add(dgvLaporan99)
        pnlTabel99.Dock = DockStyle.Fill
        pnlTabel99.Location = New Point(20, 190)
        pnlTabel99.Name = "pnlTabel99"
        pnlTabel99.Padding = New Padding(12, 8, 12, 12)
        pnlTabel99.Size = New Size(1320, 607)
        pnlTabel99.TabIndex = 1
        ' 
        ' dgvLaporan99
        ' 
        dgvLaporan99.AllowUserToAddRows = False
        dgvLaporan99.AllowUserToDeleteRows = False
        dgvLaporan99.AllowUserToResizeRows = False
        dgvLaporan99.BackgroundColor = Color.White
        dgvLaporan99.BorderStyle = BorderStyle.None
        dgvLaporan99.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvLaporan99.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.White
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 8.5F)
        DataGridViewCellStyle1.ForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        DataGridViewCellStyle1.SelectionBackColor = Color.White
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(CByte(140), CByte(145), CByte(160))
        dgvLaporan99.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvLaporan99.ColumnHeadersHeight = 36
        dgvLaporan99.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(45), CByte(50), CByte(65))
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(224), CByte(242), CByte(243))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(45), CByte(50), CByte(65))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvLaporan99.DefaultCellStyle = DataGridViewCellStyle2
        dgvLaporan99.Dock = DockStyle.Fill
        dgvLaporan99.EnableHeadersVisualStyles = False
        dgvLaporan99.GridColor = Color.FromArgb(CByte(235), CByte(238), CByte(242))
        dgvLaporan99.Location = New Point(12, 8)
        dgvLaporan99.Name = "dgvLaporan99"
        dgvLaporan99.ReadOnly = True
        dgvLaporan99.RowHeadersVisible = False
        dgvLaporan99.RowTemplate.Height = 48
        dgvLaporan99.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporan99.Size = New Size(1296, 587)
        dgvLaporan99.TabIndex = 0
        ' 
        ' pnlHeader99
        ' 
        pnlHeader99.Controls.Add(pnlFilter99)
        pnlHeader99.Controls.Add(btnEkspor99)
        pnlHeader99.Controls.Add(lblJudul99)
        pnlHeader99.Dock = DockStyle.Top
        pnlHeader99.Location = New Point(20, 0)
        pnlHeader99.Name = "pnlHeader99"
        pnlHeader99.Size = New Size(1320, 190)
        pnlHeader99.TabIndex = 0
        ' 
        ' pnlFilter99
        ' 
        pnlFilter99.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlFilter99.BackColor = Color.FromArgb(CByte(240), CByte(240), CByte(240))
        pnlFilter99.Controls.Add(dtpAkhir99)
        pnlFilter99.Controls.Add(dtpAwal99)
        pnlFilter99.Controls.Add(lblAkhir99)
        pnlFilter99.Controls.Add(lblAwal99)
        pnlFilter99.Controls.Add(cmbStatus99)
        pnlFilter99.Location = New Point(0, 112)
        pnlFilter99.Name = "pnlFilter99"
        pnlFilter99.Size = New Size(1320, 70)
        pnlFilter99.TabIndex = 2
        ' 
        ' dtpAkhir99
        ' 
        dtpAkhir99.CustomFormat = "dddd, dd MMMM yyyy"
        dtpAkhir99.Font = New Font("Segoe UI", 10F)
        dtpAkhir99.Format = DateTimePickerFormat.Custom
        dtpAkhir99.Location = New Point(500, 30)
        dtpAkhir99.Name = "dtpAkhir99"
        dtpAkhir99.Size = New Size(250, 25)
        dtpAkhir99.TabIndex = 4
        ' 
        ' dtpAwal99
        ' 
        dtpAwal99.CustomFormat = "dddd, dd MMMM yyyy"
        dtpAwal99.Font = New Font("Segoe UI", 10F)
        dtpAwal99.Format = DateTimePickerFormat.Custom
        dtpAwal99.Location = New Point(220, 30)
        dtpAwal99.Name = "dtpAwal99"
        dtpAwal99.Size = New Size(250, 25)
        dtpAwal99.TabIndex = 2
        ' 
        ' lblAkhir99
        ' 
        lblAkhir99.AutoSize = True
        lblAkhir99.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblAkhir99.Location = New Point(500, 6)
        lblAkhir99.Name = "lblAkhir99"
        lblAkhir99.Size = New Size(45, 19)
        lblAkhir99.TabIndex = 3
        lblAkhir99.Text = "Akhir"
        ' 
        ' lblAwal99
        ' 
        lblAwal99.AutoSize = True
        lblAwal99.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblAwal99.Location = New Point(220, 6)
        lblAwal99.Name = "lblAwal99"
        lblAwal99.Size = New Size(42, 19)
        lblAwal99.TabIndex = 1
        lblAwal99.Text = "Awal"
        ' 
        ' cmbStatus99
        ' 
        cmbStatus99.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus99.Font = New Font("Segoe UI", 10F)
        cmbStatus99.FormattingEnabled = True
        cmbStatus99.Location = New Point(20, 30)
        cmbStatus99.Name = "cmbStatus99"
        cmbStatus99.Size = New Size(170, 25)
        cmbStatus99.TabIndex = 0
        ' 
        ' btnEkspor99
        ' 
        btnEkspor99.BackColor = Color.FromArgb(CByte(142), CByte(68), CByte(173))
        btnEkspor99.Cursor = Cursors.Hand
        btnEkspor99.FlatAppearance.BorderSize = 0
        btnEkspor99.FlatStyle = FlatStyle.Flat
        btnEkspor99.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnEkspor99.ForeColor = Color.White
        btnEkspor99.Location = New Point(0, 52)
        btnEkspor99.Name = "btnEkspor99"
        btnEkspor99.Size = New Size(170, 46)
        btnEkspor99.TabIndex = 1
        btnEkspor99.Text = "Ekspor Data"
        btnEkspor99.UseVisualStyleBackColor = False
        ' 
        ' lblJudul99
        ' 
        lblJudul99.AutoSize = True
        lblJudul99.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblJudul99.Location = New Point(0, 12)
        lblJudul99.Name = "lblJudul99"
        lblJudul99.Size = New Size(97, 30)
        lblJudul99.TabIndex = 0
        lblJudul99.Text = "Laporan"
        ' 
        ' Laporan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(240), CByte(240))
        ClientSize = New Size(1360, 817)
        Controls.Add(pnlTabel99)
        Controls.Add(pnlHeader99)
        FormBorderStyle = FormBorderStyle.None
        Name = "Laporan"
        Padding = New Padding(20, 0, 20, 20)
        Text = "Laporan"
        pnlTabel99.ResumeLayout(False)
        CType(dgvLaporan99, ComponentModel.ISupportInitialize).EndInit()
        pnlHeader99.ResumeLayout(False)
        pnlHeader99.PerformLayout()
        pnlFilter99.ResumeLayout(False)
        pnlFilter99.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader99 As System.Windows.Forms.Panel
    Friend WithEvents pnlFilter99 As System.Windows.Forms.Panel
    Friend WithEvents pnlTabel99 As System.Windows.Forms.Panel
    Friend WithEvents lblJudul99 As System.Windows.Forms.Label
    Friend WithEvents btnEkspor99 As System.Windows.Forms.Button
    Friend WithEvents cmbStatus99 As System.Windows.Forms.ComboBox
    Friend WithEvents lblAwal99 As System.Windows.Forms.Label
    Friend WithEvents lblAkhir99 As System.Windows.Forms.Label
    Friend WithEvents dtpAwal99 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpAkhir99 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dgvLaporan99 As System.Windows.Forms.DataGridView
End Class
