<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DialogKonfirmasiStatus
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
        pnlIconKonf99 = New Panel()
        lblJudulKonf99 = New Label()
        lblDeskripsiKonf99 = New Label()
        btnBatalKonf99 = New Button()
        btnYaKonf99 = New Button()
        SuspendLayout()
        ' 
        ' pnlIconKonf99
        ' 
        pnlIconKonf99.BackColor = Color.White
        pnlIconKonf99.Location = New Point(24, 26)
        pnlIconKonf99.Name = "pnlIconKonf99"
        pnlIconKonf99.Size = New Size(44, 44)
        pnlIconKonf99.TabIndex = 0
        ' 
        ' lblJudulKonf99
        ' 
        lblJudulKonf99.BackColor = Color.White
        lblJudulKonf99.Font = New Font("Segoe UI", 11.5F, FontStyle.Bold)
        lblJudulKonf99.ForeColor = Color.FromArgb(30, 34, 48)
        lblJudulKonf99.Location = New Point(80, 22)
        lblJudulKonf99.Name = "lblJudulKonf99"
        lblJudulKonf99.Size = New Size(344, 28)
        lblJudulKonf99.TabIndex = 1
        lblJudulKonf99.Text = "Nonaktifkan Akun Pelanggan?"
        ' 
        ' lblDeskripsiKonf99
        ' 
        lblDeskripsiKonf99.BackColor = Color.White
        lblDeskripsiKonf99.Font = New Font("Segoe UI", 9.0F)
        lblDeskripsiKonf99.ForeColor = Color.FromArgb(100, 105, 120)
        lblDeskripsiKonf99.Location = New Point(80, 54)
        lblDeskripsiKonf99.Name = "lblDeskripsiKonf99"
        lblDeskripsiKonf99.Size = New Size(344, 76)
        lblDeskripsiKonf99.TabIndex = 2
        lblDeskripsiKonf99.Text = "Status pelanggan akan diubah menjadi Tidak aktif (is_active = 0). Seluruh riwayat transaksi sebelumnya tetap tersimpan."
        ' 
        ' btnBatalKonf99
        ' 
        btnBatalKonf99.BackColor = Color.White
        btnBatalKonf99.Cursor = Cursors.Hand
        btnBatalKonf99.DialogResult = DialogResult.Cancel
        btnBatalKonf99.FlatAppearance.BorderSize = 0
        btnBatalKonf99.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252)
        btnBatalKonf99.FlatStyle = FlatStyle.Flat
        btnBatalKonf99.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnBatalKonf99.ForeColor = Color.FromArgb(100, 105, 120)
        btnBatalKonf99.Location = New Point(182, 150)
        btnBatalKonf99.Name = "btnBatalKonf99"
        btnBatalKonf99.Size = New Size(86, 38)
        btnBatalKonf99.TabIndex = 3
        btnBatalKonf99.Text = "Batal"
        btnBatalKonf99.UseVisualStyleBackColor = False
        ' 
        ' btnYaKonf99
        ' 
        btnYaKonf99.BackColor = Color.FromArgb(220, 38, 38)
        btnYaKonf99.Cursor = Cursors.Hand
        btnYaKonf99.DialogResult = DialogResult.OK
        btnYaKonf99.FlatAppearance.BorderSize = 0
        btnYaKonf99.FlatStyle = FlatStyle.Flat
        btnYaKonf99.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnYaKonf99.ForeColor = Color.White
        btnYaKonf99.Location = New Point(278, 150)
        btnYaKonf99.Name = "btnYaKonf99"
        btnYaKonf99.Size = New Size(146, 38)
        btnYaKonf99.TabIndex = 4
        btnYaKonf99.Text = "Ya, Nonaktifkan"
        btnYaKonf99.UseVisualStyleBackColor = False
        ' 
        ' DialogKonfirmasiStatus
        ' 
        AcceptButton = btnYaKonf99
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatalKonf99
        ClientSize = New Size(450, 214)
        Controls.Add(btnYaKonf99)
        Controls.Add(btnBatalKonf99)
        Controls.Add(lblDeskripsiKonf99)
        Controls.Add(lblJudulKonf99)
        Controls.Add(pnlIconKonf99)
        FormBorderStyle = FormBorderStyle.None
        Name = "DialogKonfirmasiStatus"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Konfirmasi Status Pelanggan"
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlIconKonf99 As Panel
    Friend WithEvents lblJudulKonf99 As Label
    Friend WithEvents lblDeskripsiKonf99 As Label
    Friend WithEvents btnBatalKonf99 As Button
    Friend WithEvents btnYaKonf99 As Button
End Class