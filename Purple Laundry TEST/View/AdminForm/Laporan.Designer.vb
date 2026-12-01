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
        Me.pnlTabel99 = New System.Windows.Forms.Panel()
        Me.dgvLaporan99 = New System.Windows.Forms.DataGridView()
        Me.pnlHeader99 = New System.Windows.Forms.Panel()
        Me.pnlFilter99 = New System.Windows.Forms.Panel()
        Me.dtpAkhir99 = New System.Windows.Forms.DateTimePicker()
        Me.dtpAwal99 = New System.Windows.Forms.DateTimePicker()
        Me.lblAkhir99 = New System.Windows.Forms.Label()
        Me.lblAwal99 = New System.Windows.Forms.Label()
        Me.cmbStatus99 = New System.Windows.Forms.ComboBox()
        Me.btnEkspor99 = New System.Windows.Forms.Button()
        Me.lblJudul99 = New System.Windows.Forms.Label()
        Me.pnlTabel99.SuspendLayout()
        CType(Me.dgvLaporan99, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader99.SuspendLayout()
        Me.pnlFilter99.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTabel99
        '
        Me.pnlTabel99.Controls.Add(Me.dgvLaporan99)
        Me.pnlTabel99.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTabel99.Location = New System.Drawing.Point(20, 190)
        Me.pnlTabel99.Name = "pnlTabel99"
        Me.pnlTabel99.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
        Me.pnlTabel99.Size = New System.Drawing.Size(1320, 607)
        Me.pnlTabel99.TabIndex = 1
        '
        'dgvLaporan99
        '
        Me.dgvLaporan99.AllowUserToAddRows = False
        Me.dgvLaporan99.AllowUserToDeleteRows = False
        Me.dgvLaporan99.AllowUserToResizeRows = False
        Me.dgvLaporan99.BackgroundColor = System.Drawing.Color.White
        Me.dgvLaporan99.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvLaporan99.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLaporan99.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Dim headerStyle As New System.Windows.Forms.DataGridViewCellStyle()
        headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        headerStyle.BackColor = System.Drawing.Color.White
        headerStyle.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(160, Byte), Integer))
        headerStyle.SelectionBackColor = System.Drawing.Color.White
        headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dgvLaporan99.ColumnHeadersDefaultCellStyle = headerStyle
        Me.dgvLaporan99.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvLaporan99.ColumnHeadersHeight = 36
        Dim cellStyle As New System.Windows.Forms.DataGridViewCellStyle()
        cellStyle.BackColor = System.Drawing.Color.White
        cellStyle.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        cellStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(65, Byte), Integer))
        cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(243, Byte), Integer))
        cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvLaporan99.DefaultCellStyle = cellStyle
        Me.dgvLaporan99.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvLaporan99.EnableHeadersVisualStyles = False
        Me.dgvLaporan99.GridColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.dgvLaporan99.Location = New System.Drawing.Point(20, 0)
        Me.dgvLaporan99.Name = "dgvLaporan99"
        Me.dgvLaporan99.ReadOnly = True
        Me.dgvLaporan99.RowHeadersVisible = False
        Me.dgvLaporan99.RowTemplate.Height = 48
        Me.dgvLaporan99.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporan99.Size = New System.Drawing.Size(1320, 607)
        Me.dgvLaporan99.TabIndex = 0
        '
        'pnlHeader99
        '
        Me.pnlHeader99.Controls.Add(Me.pnlFilter99)
        Me.pnlHeader99.Controls.Add(Me.btnEkspor99)
        Me.pnlHeader99.Controls.Add(Me.lblJudul99)
        Me.pnlHeader99.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader99.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader99.Name = "pnlHeader99"
        Me.pnlHeader99.Size = New System.Drawing.Size(1320, 190)
        Me.pnlHeader99.TabIndex = 0
        '
        'pnlFilter99
        '
        Me.pnlFilter99.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFilter99.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.pnlFilter99.Controls.Add(Me.dtpAkhir99)
        Me.pnlFilter99.Controls.Add(Me.dtpAwal99)
        Me.pnlFilter99.Controls.Add(Me.lblAkhir99)
        Me.pnlFilter99.Controls.Add(Me.lblAwal99)
        Me.pnlFilter99.Controls.Add(Me.cmbStatus99)
        Me.pnlFilter99.Location = New System.Drawing.Point(0, 112)
        Me.pnlFilter99.Name = "pnlFilter99"
        Me.pnlFilter99.Size = New System.Drawing.Size(1320, 70)
        Me.pnlFilter99.TabIndex = 2
        '
        'cmbStatus99
        '
        Me.cmbStatus99.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus99.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbStatus99.FormattingEnabled = True
        Me.cmbStatus99.Location = New System.Drawing.Point(20, 30)
        Me.cmbStatus99.Name = "cmbStatus99"
        Me.cmbStatus99.Size = New System.Drawing.Size(170, 25)
        Me.cmbStatus99.TabIndex = 0
        '
        'lblAwal99
        '
        Me.lblAwal99.AutoSize = True
        Me.lblAwal99.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAwal99.Location = New System.Drawing.Point(220, 6)
        Me.lblAwal99.Name = "lblAwal99"
        Me.lblAwal99.Size = New System.Drawing.Size(41, 19)
        Me.lblAwal99.TabIndex = 1
        Me.lblAwal99.Text = "Awal"
        '
        'dtpAwal99
        '
        Me.dtpAwal99.CustomFormat = "dddd, dd MMMM yyyy"
        Me.dtpAwal99.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpAwal99.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpAwal99.Location = New System.Drawing.Point(220, 30)
        Me.dtpAwal99.Name = "dtpAwal99"
        Me.dtpAwal99.Size = New System.Drawing.Size(250, 25)
        Me.dtpAwal99.TabIndex = 2
        '
        'lblAkhir99
        '
        Me.lblAkhir99.AutoSize = True
        Me.lblAkhir99.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAkhir99.Location = New System.Drawing.Point(500, 6)
        Me.lblAkhir99.Name = "lblAkhir99"
        Me.lblAkhir99.Size = New System.Drawing.Size(44, 19)
        Me.lblAkhir99.TabIndex = 3
        Me.lblAkhir99.Text = "Akhir"
        '
        'dtpAkhir99
        '
        Me.dtpAkhir99.CustomFormat = "dddd, dd MMMM yyyy"
        Me.dtpAkhir99.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpAkhir99.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpAkhir99.Location = New System.Drawing.Point(500, 30)
        Me.dtpAkhir99.Name = "dtpAkhir99"
        Me.dtpAkhir99.Size = New System.Drawing.Size(250, 25)
        Me.dtpAkhir99.TabIndex = 4
        '
        'btnEkspor99
        '
        Me.btnEkspor99.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnEkspor99.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEkspor99.FlatAppearance.BorderSize = 0
        Me.btnEkspor99.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEkspor99.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnEkspor99.ForeColor = System.Drawing.Color.White
        Me.btnEkspor99.Location = New System.Drawing.Point(0, 52)
        Me.btnEkspor99.Name = "btnEkspor99"
        Me.btnEkspor99.Size = New System.Drawing.Size(170, 46)
        Me.btnEkspor99.TabIndex = 1
        Me.btnEkspor99.Text = "Ekspor Data"
        Me.btnEkspor99.UseVisualStyleBackColor = False
        '
        'lblJudul99
        '
        Me.lblJudul99.AutoSize = True
        Me.lblJudul99.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul99.Location = New System.Drawing.Point(0, 12)
        Me.lblJudul99.Name = "lblJudul99"
        Me.lblJudul99.Size = New System.Drawing.Size(92, 30)
        Me.lblJudul99.TabIndex = 0
        Me.lblJudul99.Text = "Laporan"
        '
        'Laporan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1360, 817)
        Me.Padding = New System.Windows.Forms.Padding(20, 0, 20, 20)
        Me.Controls.Add(Me.pnlTabel99)
        Me.Controls.Add(Me.pnlHeader99)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Laporan"
        Me.Text = "Laporan"
        Me.pnlTabel99.ResumeLayout(False)
        CType(Me.dgvLaporan99, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader99.ResumeLayout(False)
        Me.pnlHeader99.PerformLayout()
        Me.pnlFilter99.ResumeLayout(False)
        Me.pnlFilter99.PerformLayout()
        Me.ResumeLayout(False)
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
