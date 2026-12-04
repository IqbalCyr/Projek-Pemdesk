<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DialogEditPelanggan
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
        avatarEdit99 = New AvatarInisial()
        lblJudulEdit99 = New Label()
        lblSubEdit99 = New Label()
        btnCloseEdit99 = New TombolModern()
        lblNamaEdit99 = New Label()
        txtNamaEdit99 = New KolomTeksModern()
        lblInfoNamaEdit99 = New Label()
        lblHpEdit99 = New Label()
        lblWaPreviewEdit99 = New Label()
        txtHpEdit99 = New KolomTeksModern()
        lblInfoHpEdit99 = New Label()
        lblAlamatEdit99 = New Label()
        txtAlamatEdit99 = New KolomTeksModern()
        lblWajibEdit99 = New Label()
        btnBatalEdit99 = New TombolModern()
        btnSimpanEdit99 = New TombolModern()
        SuspendLayout()
        ' 
        ' avatarEdit99
        ' 
        avatarEdit99.BackColor = Color.White
        avatarEdit99.Font = New Font("Segoe UI Semibold", 15.0F)
        avatarEdit99.Inisial = "?"
        avatarEdit99.Location = New Point(32, 24)
        avatarEdit99.Name = "avatarEdit99"
        avatarEdit99.Size = New Size(48, 48)
        avatarEdit99.TabIndex = 0
        avatarEdit99.TabStop = False
        ' 
        ' lblJudulEdit99
        ' 
        lblJudulEdit99.AutoSize = True
        lblJudulEdit99.BackColor = Color.White
        lblJudulEdit99.Font = New Font("Segoe UI Semibold", 15.0F)
        lblJudulEdit99.ForeColor = Color.FromArgb(30, 34, 48)
        lblJudulEdit99.Location = New Point(96, 24)
        lblJudulEdit99.Name = "lblJudulEdit99"
        lblJudulEdit99.Size = New Size(180, 28)
        lblJudulEdit99.TabIndex = 1
        lblJudulEdit99.Text = "Edit data pelanggan"
        ' 
        ' lblSubEdit99
        ' 
        lblSubEdit99.AutoSize = True
        lblSubEdit99.BackColor = Color.White
        lblSubEdit99.Font = New Font("Segoe UI", 10.5F)
        lblSubEdit99.ForeColor = Color.FromArgb(96, 103, 120)
        lblSubEdit99.Location = New Point(96, 52)
        lblSubEdit99.Name = "lblSubEdit99"
        lblSubEdit99.Size = New Size(170, 19)
        lblSubEdit99.TabIndex = 2
        lblSubEdit99.Text = "Perbarui profil #CUST-008"
        ' 
        ' lblNamaEdit99
        ' 
        lblNamaEdit99.AutoSize = True
        lblNamaEdit99.BackColor = Color.White
        lblNamaEdit99.Font = New Font("Segoe UI Semibold", 10.5F)
        lblNamaEdit99.ForeColor = Color.FromArgb(30, 34, 48)
        lblNamaEdit99.Location = New Point(32, 96)
        lblNamaEdit99.Name = "lblNamaEdit99"
        lblNamaEdit99.Size = New Size(104, 19)
        lblNamaEdit99.TabIndex = 3
        lblNamaEdit99.Text = "Nama lengkap *"
        lblNamaEdit99.UseMnemonic = False
        ' 
        ' txtNamaEdit99
        ' 
        txtNamaEdit99.BackColor = Color.White
        txtNamaEdit99.Font = New Font("Segoe UI", 10.5F)
        txtNamaEdit99.Location = New Point(32, 120)
        txtNamaEdit99.NamaAksesibel = "Nama lengkap"
        txtNamaEdit99.Name = "txtNamaEdit99"
        txtNamaEdit99.Size = New Size(416, 40)
        txtNamaEdit99.TabIndex = 4
        ' 
        ' lblInfoNamaEdit99
        ' 
        lblInfoNamaEdit99.BackColor = Color.White
        lblInfoNamaEdit99.Font = New Font("Segoe UI", 9.0F)
        lblInfoNamaEdit99.ForeColor = Color.FromArgb(96, 103, 120)
        lblInfoNamaEdit99.Location = New Point(32, 164)
        lblInfoNamaEdit99.Name = "lblInfoNamaEdit99"
        lblInfoNamaEdit99.Size = New Size(416, 16)
        lblInfoNamaEdit99.TabIndex = 5
        lblInfoNamaEdit99.UseMnemonic = False
        ' 
        ' lblHpEdit99
        ' 
        lblHpEdit99.AutoSize = True
        lblHpEdit99.BackColor = Color.White
        lblHpEdit99.Font = New Font("Segoe UI Semibold", 10.5F)
        lblHpEdit99.ForeColor = Color.FromArgb(30, 34, 48)
        lblHpEdit99.Location = New Point(32, 192)
        lblHpEdit99.Name = "lblHpEdit99"
        lblHpEdit99.Size = New Size(188, 19)
        lblHpEdit99.TabIndex = 6
        lblHpEdit99.Text = "Nomor telepon / WhatsApp *"
        lblHpEdit99.UseMnemonic = False
        ' 
        ' lblWaPreviewEdit99
        ' 
        lblWaPreviewEdit99.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblWaPreviewEdit99.BackColor = Color.White
        lblWaPreviewEdit99.Font = New Font("Segoe UI Semibold", 9.0F)
        lblWaPreviewEdit99.ForeColor = Color.FromArgb(21, 128, 61)
        lblWaPreviewEdit99.Location = New Point(272, 192)
        lblWaPreviewEdit99.Name = "lblWaPreviewEdit99"
        lblWaPreviewEdit99.Size = New Size(176, 20)
        lblWaPreviewEdit99.TabIndex = 7
        lblWaPreviewEdit99.Text = "WA: -"
        lblWaPreviewEdit99.TextAlign = ContentAlignment.MiddleRight
        lblWaPreviewEdit99.UseMnemonic = False
        ' 
        ' txtHpEdit99
        ' 
        txtHpEdit99.BackColor = Color.White
        txtHpEdit99.Font = New Font("Segoe UI", 10.5F)
        txtHpEdit99.Location = New Point(32, 216)
        txtHpEdit99.NamaAksesibel = "Nomor telepon atau WhatsApp"
        txtHpEdit99.Name = "txtHpEdit99"
        txtHpEdit99.Petunjuk = "08123456789"
        txtHpEdit99.Size = New Size(416, 40)
        txtHpEdit99.TabIndex = 8
        ' 
        ' lblInfoHpEdit99
        ' 
        lblInfoHpEdit99.BackColor = Color.White
        lblInfoHpEdit99.Font = New Font("Segoe UI", 9.0F)
        lblInfoHpEdit99.ForeColor = Color.FromArgb(96, 103, 120)
        lblInfoHpEdit99.Location = New Point(32, 260)
        lblInfoHpEdit99.Name = "lblInfoHpEdit99"
        lblInfoHpEdit99.Size = New Size(416, 16)
        lblInfoHpEdit99.TabIndex = 9
        lblInfoHpEdit99.Text = "Awalan 0 otomatis menjadi 62 untuk WhatsApp."
        lblInfoHpEdit99.UseMnemonic = False
        ' 
        ' lblAlamatEdit99
        ' 
        lblAlamatEdit99.AutoSize = True
        lblAlamatEdit99.BackColor = Color.White
        lblAlamatEdit99.Font = New Font("Segoe UI Semibold", 10.5F)
        lblAlamatEdit99.ForeColor = Color.FromArgb(30, 34, 48)
        lblAlamatEdit99.Location = New Point(32, 288)
        lblAlamatEdit99.Name = "lblAlamatEdit99"
        lblAlamatEdit99.Size = New Size(172, 19)
        lblAlamatEdit99.TabIndex = 10
        lblAlamatEdit99.Text = "Alamat lengkap (opsional)"
        lblAlamatEdit99.UseMnemonic = False
        ' 
        ' txtAlamatEdit99
        ' 
        txtAlamatEdit99.BackColor = Color.White
        txtAlamatEdit99.Font = New Font("Segoe UI", 10.5F)
        txtAlamatEdit99.Location = New Point(32, 312)
        txtAlamatEdit99.Multiline = True
        txtAlamatEdit99.NamaAksesibel = "Alamat lengkap"
        txtAlamatEdit99.Name = "txtAlamatEdit99"
        txtAlamatEdit99.Size = New Size(416, 80)
        txtAlamatEdit99.TabIndex = 11
        ' 
        ' lblWajibEdit99
        ' 
        lblWajibEdit99.AutoSize = True
        lblWajibEdit99.BackColor = Color.FromArgb(248, 249, 251)
        lblWajibEdit99.Font = New Font("Segoe UI", 9.0F)
        lblWajibEdit99.ForeColor = Color.FromArgb(96, 103, 120)
        lblWajibEdit99.Location = New Point(32, 440)
        lblWajibEdit99.Name = "lblWajibEdit99"
        lblWajibEdit99.Size = New Size(80, 15)
        lblWajibEdit99.TabIndex = 12
        lblWajibEdit99.Text = "* Wajib diisi"
        lblWajibEdit99.UseMnemonic = False
        ' 
        ' btnBatalEdit99
        ' 
        btnBatalEdit99.BackColor = Color.FromArgb(248, 249, 251)
        btnBatalEdit99.DialogResult = DialogResult.Cancel
        btnBatalEdit99.Font = New Font("Segoe UI Semibold", 10.5F)
        btnBatalEdit99.Gaya = GayaTombol.Sekunder
        btnBatalEdit99.Location = New Point(184, 428)
        btnBatalEdit99.Name = "btnBatalEdit99"
        btnBatalEdit99.Size = New Size(96, 40)
        btnBatalEdit99.TabIndex = 13
        btnBatalEdit99.Text = "Batal"
        btnBatalEdit99.UseVisualStyleBackColor = False
        ' 
        ' btnSimpanEdit99
        ' 
        btnSimpanEdit99.BackColor = Color.FromArgb(248, 249, 251)
        btnSimpanEdit99.Font = New Font("Segoe UI Semibold", 10.5F)
        btnSimpanEdit99.Gaya = GayaTombol.Utama
        btnSimpanEdit99.Location = New Point(288, 428)
        btnSimpanEdit99.Name = "btnSimpanEdit99"
        btnSimpanEdit99.Size = New Size(160, 40)
        btnSimpanEdit99.TabIndex = 14
        btnSimpanEdit99.Text = "Simpan perubahan"
        btnSimpanEdit99.UseVisualStyleBackColor = False
        ' 
        ' btnCloseEdit99
        ' 
        btnCloseEdit99.AccessibleName = "Tutup dialog"
        btnCloseEdit99.BackColor = Color.White
        btnCloseEdit99.DialogResult = DialogResult.Cancel
        btnCloseEdit99.Gaya = GayaTombol.Ikon
        btnCloseEdit99.Location = New Point(416, 24)
        btnCloseEdit99.Name = "btnCloseEdit99"
        btnCloseEdit99.Size = New Size(32, 32)
        btnCloseEdit99.TabIndex = 15
        btnCloseEdit99.UseVisualStyleBackColor = False
        ' 
        ' DialogEditPelanggan
        ' 
        AcceptButton = btnSimpanEdit99
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        CancelButton = btnBatalEdit99
        ClientSize = New Size(480, 480)
        Controls.Add(btnCloseEdit99)
        Controls.Add(btnSimpanEdit99)
        Controls.Add(btnBatalEdit99)
        Controls.Add(lblWajibEdit99)
        Controls.Add(txtAlamatEdit99)
        Controls.Add(lblAlamatEdit99)
        Controls.Add(lblInfoHpEdit99)
        Controls.Add(txtHpEdit99)
        Controls.Add(lblWaPreviewEdit99)
        Controls.Add(lblHpEdit99)
        Controls.Add(lblInfoNamaEdit99)
        Controls.Add(txtNamaEdit99)
        Controls.Add(lblNamaEdit99)
        Controls.Add(lblSubEdit99)
        Controls.Add(lblJudulEdit99)
        Controls.Add(avatarEdit99)
        FormBorderStyle = FormBorderStyle.None
        Name = "DialogEditPelanggan"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Edit data pelanggan"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents avatarEdit99 As AvatarInisial
    Friend WithEvents lblJudulEdit99 As Label
    Friend WithEvents lblSubEdit99 As Label
    Friend WithEvents btnCloseEdit99 As TombolModern
    Friend WithEvents lblNamaEdit99 As Label
    Friend WithEvents txtNamaEdit99 As KolomTeksModern
    Friend WithEvents lblInfoNamaEdit99 As Label
    Friend WithEvents lblHpEdit99 As Label
    Friend WithEvents lblWaPreviewEdit99 As Label
    Friend WithEvents txtHpEdit99 As KolomTeksModern
    Friend WithEvents lblInfoHpEdit99 As Label
    Friend WithEvents lblAlamatEdit99 As Label
    Friend WithEvents txtAlamatEdit99 As KolomTeksModern
    Friend WithEvents lblWajibEdit99 As Label
    Friend WithEvents btnBatalEdit99 As TombolModern
    Friend WithEvents btnSimpanEdit99 As TombolModern
End Class