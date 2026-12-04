<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EksporLaporanDialog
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
        Me.lblJudul99 = New System.Windows.Forms.Label()
        Me.lblInfo99 = New System.Windows.Forms.Label()
        Me.lblNama99 = New System.Windows.Forms.Label()
        Me.lblHint99 = New System.Windows.Forms.Label()
        Me.pnlNama99 = New System.Windows.Forms.Panel()
        Me.tbNama99 = New System.Windows.Forms.TextBox()
        Me.lblFormat99 = New System.Windows.Forms.Label()
        Me.chkCsv99 = New System.Windows.Forms.CheckBox()
        Me.chkPdf99 = New System.Windows.Forms.CheckBox()
        Me.lblFolder99 = New System.Windows.Forms.Label()
        Me.pnlFolder99 = New System.Windows.Forms.Panel()
        Me.tbFolder99 = New System.Windows.Forms.TextBox()
        Me.btnPilihFolder99 = New System.Windows.Forms.Button()
        Me.btnBatal99 = New System.Windows.Forms.Button()
        Me.btnEkspor99 = New System.Windows.Forms.Button()
        Me.pnlNama99.SuspendLayout()
        Me.pnlFolder99.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblJudul99
        '
        Me.lblJudul99.AutoSize = True
        Me.lblJudul99.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.lblJudul99.Location = New System.Drawing.Point(34, 28)
        Me.lblJudul99.Name = "lblJudul99"
        Me.lblJudul99.Size = New System.Drawing.Size(137, 25)
        Me.lblJudul99.TabIndex = 0
        Me.lblJudul99.Text = "Ekspor laporan"
        '
        'lblInfo99
        '
        Me.lblInfo99.AutoSize = True
        Me.lblInfo99.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblInfo99.ForeColor = System.Drawing.Color.FromArgb(140, 145, 160)
        Me.lblInfo99.Location = New System.Drawing.Point(36, 62)
        Me.lblInfo99.Name = "lblInfo99"
        Me.lblInfo99.Size = New System.Drawing.Size(340, 15)
        Me.lblInfo99.TabIndex = 1
        Me.lblInfo99.Text = "Beri nama file sendiri, atau kosongkan untuk nama otomatis."
        '
        'lblNama99
        '
        Me.lblNama99.AutoSize = True
        Me.lblNama99.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblNama99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.lblNama99.Location = New System.Drawing.Point(36, 98)
        Me.lblNama99.Name = "lblNama99"
        Me.lblNama99.Size = New System.Drawing.Size(80, 15)
        Me.lblNama99.TabIndex = 2
        Me.lblNama99.Text = "Nama laporan (opsional)"
        '
        'pnlNama99
        '
        Me.pnlNama99.BackColor = System.Drawing.Color.White
        Me.pnlNama99.Controls.Add(Me.tbNama99)
        Me.pnlNama99.Location = New System.Drawing.Point(36, 120)
        Me.pnlNama99.Name = "pnlNama99"
        Me.pnlNama99.Size = New System.Drawing.Size(398, 42)
        Me.pnlNama99.TabIndex = 3
        '
        'tbNama99
        '
        Me.tbNama99.BackColor = System.Drawing.Color.White
        Me.tbNama99.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.tbNama99.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.tbNama99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.tbNama99.Location = New System.Drawing.Point(14, 12)
        Me.tbNama99.MaxLength = 100
        Me.tbNama99.Name = "tbNama99"
        Me.tbNama99.Size = New System.Drawing.Size(370, 17)
        Me.tbNama99.TabIndex = 0
        '
        'lblHint99
        '
        Me.lblHint99.AutoSize = True
        Me.lblHint99.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblHint99.ForeColor = System.Drawing.Color.FromArgb(140, 145, 160)
        Me.lblHint99.Location = New System.Drawing.Point(36, 166)
        Me.lblHint99.Name = "lblHint99"
        Me.lblHint99.Size = New System.Drawing.Size(120, 15)
        Me.lblHint99.TabIndex = 12
        Me.lblHint99.Text = "Nama otomatis: -"
        '
        'lblFormat99
        '        '
        Me.lblFormat99.AutoSize = True
        Me.lblFormat99.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblFormat99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.lblFormat99.Location = New System.Drawing.Point(36, 192)
        Me.lblFormat99.Name = "lblFormat99"
        Me.lblFormat99.Size = New System.Drawing.Size(61, 15)
        Me.lblFormat99.TabIndex = 4
        Me.lblFormat99.Text = "Format file"
        '
        'chkCsv99
        '
        Me.chkCsv99.AutoSize = True
        Me.chkCsv99.Checked = True
        Me.chkCsv99.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkCsv99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.chkCsv99.Location = New System.Drawing.Point(36, 216)
        Me.chkCsv99.Name = "chkCsv99"
        Me.chkCsv99.Size = New System.Drawing.Size(185, 22)
        Me.chkCsv99.TabIndex = 5
        Me.chkCsv99.Text = "CSV  (bisa dibuka di Excel)"
        Me.chkCsv99.UseVisualStyleBackColor = True
        '
        'chkPdf99
        '
        Me.chkPdf99.AutoSize = True
        Me.chkPdf99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.chkPdf99.Location = New System.Drawing.Point(266, 216)
        Me.chkPdf99.Name = "chkPdf99"
        Me.chkPdf99.Size = New System.Drawing.Size(52, 22)
        Me.chkPdf99.TabIndex = 6
        Me.chkPdf99.Text = "PDF"
        Me.chkPdf99.UseVisualStyleBackColor = True
        '
        'lblFolder99
        '
        Me.lblFolder99.AutoSize = True
        Me.lblFolder99.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblFolder99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.lblFolder99.Location = New System.Drawing.Point(36, 260)
        Me.lblFolder99.Name = "lblFolder99"
        Me.lblFolder99.Size = New System.Drawing.Size(93, 15)
        Me.lblFolder99.TabIndex = 7
        Me.lblFolder99.Text = "Simpan ke folder"
        '
        'pnlFolder99
        '
        Me.pnlFolder99.BackColor = System.Drawing.Color.White
        Me.pnlFolder99.Controls.Add(Me.tbFolder99)
        Me.pnlFolder99.Location = New System.Drawing.Point(36, 282)
        Me.pnlFolder99.Name = "pnlFolder99"
        Me.pnlFolder99.Size = New System.Drawing.Size(300, 42)
        Me.pnlFolder99.TabIndex = 8
        '
        'tbFolder99
        '
        Me.tbFolder99.BackColor = System.Drawing.Color.White
        Me.tbFolder99.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.tbFolder99.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.tbFolder99.ForeColor = System.Drawing.Color.FromArgb(45, 50, 65)
        Me.tbFolder99.Location = New System.Drawing.Point(14, 12)
        Me.tbFolder99.Name = "tbFolder99"
        Me.tbFolder99.ReadOnly = True
        Me.tbFolder99.Size = New System.Drawing.Size(272, 17)
        Me.tbFolder99.TabIndex = 0
        Me.tbFolder99.TabStop = False
        '
        'btnPilihFolder99
        '
        Me.btnPilihFolder99.BackColor = System.Drawing.Color.White
        Me.btnPilihFolder99.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPilihFolder99.FlatAppearance.BorderSize = 0
        Me.btnPilihFolder99.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPilihFolder99.ForeColor = System.Drawing.Color.FromArgb(70, 75, 90)
        Me.btnPilihFolder99.Location = New System.Drawing.Point(344, 282)
        Me.btnPilihFolder99.Name = "btnPilihFolder99"
        Me.btnPilihFolder99.Size = New System.Drawing.Size(90, 42)
        Me.btnPilihFolder99.TabIndex = 9
        Me.btnPilihFolder99.Text = "Pilih..."
        Me.btnPilihFolder99.UseVisualStyleBackColor = False
        '
        'btnBatal99
        '
        Me.btnBatal99.BackColor = System.Drawing.Color.White
        Me.btnBatal99.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal99.FlatAppearance.BorderSize = 0
        Me.btnBatal99.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal99.ForeColor = System.Drawing.Color.FromArgb(70, 75, 90)
        Me.btnBatal99.Location = New System.Drawing.Point(186, 362)
        Me.btnBatal99.Name = "btnBatal99"
        Me.btnBatal99.Size = New System.Drawing.Size(90, 40)
        Me.btnBatal99.TabIndex = 10
        Me.btnBatal99.Text = "Batal"
        Me.btnBatal99.UseVisualStyleBackColor = False
        '
        'btnEkspor99
        '
        Me.btnEkspor99.BackColor = System.Drawing.Color.FromArgb(108, 60, 233)
        Me.btnEkspor99.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEkspor99.FlatAppearance.BorderSize = 0
        Me.btnEkspor99.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEkspor99.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnEkspor99.ForeColor = System.Drawing.Color.White
        Me.btnEkspor99.Location = New System.Drawing.Point(284, 362)
        Me.btnEkspor99.Name = "btnEkspor99"
        Me.btnEkspor99.Size = New System.Drawing.Size(150, 40)
        Me.btnEkspor99.TabIndex = 11
        Me.btnEkspor99.Text = "Ekspor laporan"
        Me.btnEkspor99.UseVisualStyleBackColor = False
        '
        'EksporLaporanDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(470, 436)
        Me.Controls.Add(Me.btnEkspor99)
        Me.Controls.Add(Me.btnBatal99)
        Me.Controls.Add(Me.btnPilihFolder99)
        Me.Controls.Add(Me.pnlFolder99)
        Me.Controls.Add(Me.lblFolder99)
        Me.Controls.Add(Me.chkPdf99)
        Me.Controls.Add(Me.chkCsv99)
        Me.Controls.Add(Me.lblFormat99)
        Me.Controls.Add(Me.pnlNama99)
        Me.Controls.Add(Me.lblHint99)
        Me.Controls.Add(Me.lblNama99)
        Me.Controls.Add(Me.lblInfo99)
        Me.Controls.Add(Me.lblJudul99)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "EksporLaporanDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Ekspor Data"
        Me.pnlNama99.ResumeLayout(False)
        Me.pnlNama99.PerformLayout()
        Me.pnlFolder99.ResumeLayout(False)
        Me.pnlFolder99.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblJudul99 As System.Windows.Forms.Label
    Friend WithEvents lblInfo99 As System.Windows.Forms.Label
    Friend WithEvents lblNama99 As System.Windows.Forms.Label
    Friend WithEvents lblHint99 As System.Windows.Forms.Label
    Friend WithEvents pnlNama99 As System.Windows.Forms.Panel
    Friend WithEvents tbNama99 As System.Windows.Forms.TextBox
    Friend WithEvents lblFormat99 As System.Windows.Forms.Label
    Friend WithEvents chkCsv99 As System.Windows.Forms.CheckBox
    Friend WithEvents chkPdf99 As System.Windows.Forms.CheckBox
    Friend WithEvents lblFolder99 As System.Windows.Forms.Label
    Friend WithEvents pnlFolder99 As System.Windows.Forms.Panel
    Friend WithEvents tbFolder99 As System.Windows.Forms.TextBox
    Friend WithEvents btnPilihFolder99 As System.Windows.Forms.Button
    Friend WithEvents btnBatal99 As System.Windows.Forms.Button
    Friend WithEvents btnEkspor99 As System.Windows.Forms.Button
End Class
