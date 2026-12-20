<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class TambahPelangganDialog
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
        Me.pnlKartu = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblSubjudul = New System.Windows.Forms.Label()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.wrapNama = New System.Windows.Forms.Panel()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.lblTelepon = New System.Windows.Forms.Label()
        Me.wrapTelepon = New System.Windows.Forms.Panel()
        Me.txtTelepon = New System.Windows.Forms.TextBox()
        Me.lblAlamat = New System.Windows.Forms.Label()
        Me.wrapAlamat = New System.Windows.Forms.Panel()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.wrapCatatan = New System.Windows.Forms.Panel()
        Me.txtCatatan = New System.Windows.Forms.TextBox()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()

        Me.pnlKartu.SuspendLayout()
        Me.wrapNama.SuspendLayout()
        Me.wrapTelepon.SuspendLayout()
        Me.wrapAlamat.SuspendLayout()
        Me.wrapCatatan.SuspendLayout()
        Me.SuspendLayout()

        ' pnlKartu
        Me.pnlKartu.BackColor = System.Drawing.Color.White
        Me.pnlKartu.Controls.Add(Me.btnSimpan)
        Me.pnlKartu.Controls.Add(Me.btnBatal)
        Me.pnlKartu.Controls.Add(Me.wrapCatatan)
        Me.pnlKartu.Controls.Add(Me.lblCatatan)
        Me.pnlKartu.Controls.Add(Me.wrapAlamat)
        Me.pnlKartu.Controls.Add(Me.lblAlamat)
        Me.pnlKartu.Controls.Add(Me.wrapTelepon)
        Me.pnlKartu.Controls.Add(Me.lblTelepon)
        Me.pnlKartu.Controls.Add(Me.wrapNama)
        Me.pnlKartu.Controls.Add(Me.lblNama)
        Me.pnlKartu.Controls.Add(Me.lblSubjudul)
        Me.pnlKartu.Controls.Add(Me.lblJudul)
        Me.pnlKartu.Name = "pnlKartu"
        Me.pnlKartu.Size = New System.Drawing.Size(470, 535)

        ' lblJudul
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.0F, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(30, 35, 48)
        Me.lblJudul.Location = New System.Drawing.Point(32, 28)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Text = "Tambah pelanggan"

        ' lblSubjudul
        Me.lblSubjudul.AutoSize = True
        Me.lblSubjudul.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.lblSubjudul.ForeColor = System.Drawing.Color.FromArgb(120, 126, 142)
        Me.lblSubjudul.Location = New System.Drawing.Point(32, 58)
        Me.lblSubjudul.Name = "lblSubjudul"
        Me.lblSubjudul.Text = "Isi data pelanggan baru. Status otomatis ""Baru""."

        ' lblNama
        Me.lblNama.AutoSize = True
        Me.lblNama.Font = New System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold)
        Me.lblNama.ForeColor = System.Drawing.Color.FromArgb(55, 60, 75)
        Me.lblNama.Location = New System.Drawing.Point(32, 92)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Text = "Nama lengkap"

        ' wrapNama & txtNama
        Me.wrapNama.BackColor = System.Drawing.Color.White
        Me.wrapNama.Controls.Add(Me.txtNama)
        Me.wrapNama.Location = New System.Drawing.Point(32, 114)
        Me.wrapNama.Name = "wrapNama"
        Me.wrapNama.Size = New System.Drawing.Size(406, 42)

        Me.txtNama.BackColor = System.Drawing.Color.White
        Me.txtNama.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNama.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.txtNama.ForeColor = System.Drawing.Color.FromArgb(30, 35, 48)
        Me.txtNama.Location = New System.Drawing.Point(14, 11)
        Me.txtNama.Name = "txtNama"
        TextBoxPlaceholder.SetCueBanner(Me.txtNama, "Contoh: Siti Rahma")
        Me.txtNama.Size = New System.Drawing.Size(378, 20)

        ' lblTelepon
        Me.lblTelepon.AutoSize = True
        Me.lblTelepon.Font = New System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold)
        Me.lblTelepon.ForeColor = System.Drawing.Color.FromArgb(55, 60, 75)
        Me.lblTelepon.Location = New System.Drawing.Point(32, 168)
        Me.lblTelepon.Name = "lblTelepon"
        Me.lblTelepon.Text = "Nomor telepon / WhatsApp"

        ' wrapTelepon & txtTelepon
        Me.wrapTelepon.BackColor = System.Drawing.Color.White
        Me.wrapTelepon.Controls.Add(Me.txtTelepon)
        Me.wrapTelepon.Location = New System.Drawing.Point(32, 190)
        Me.wrapTelepon.Name = "wrapTelepon"
        Me.wrapTelepon.Size = New System.Drawing.Size(406, 42)

        Me.txtTelepon.BackColor = System.Drawing.Color.White
        Me.txtTelepon.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTelepon.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.txtTelepon.ForeColor = System.Drawing.Color.FromArgb(30, 35, 48)
        Me.txtTelepon.Location = New System.Drawing.Point(14, 11)
        Me.txtTelepon.Name = "txtTelepon"
        TextBoxPlaceholder.SetCueBanner(Me.txtTelepon, "Contoh: 0812-3456-7890")
        Me.txtTelepon.Size = New System.Drawing.Size(378, 20)

        ' lblAlamat
        Me.lblAlamat.AutoSize = True
        Me.lblAlamat.Font = New System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold)
        Me.lblAlamat.ForeColor = System.Drawing.Color.FromArgb(55, 60, 75)
        Me.lblAlamat.Location = New System.Drawing.Point(32, 244)
        Me.lblAlamat.Name = "lblAlamat"
        Me.lblAlamat.Text = "Alamat"

        ' wrapAlamat & txtAlamat
        Me.wrapAlamat.BackColor = System.Drawing.Color.White
        Me.wrapAlamat.Controls.Add(Me.txtAlamat)
        Me.wrapAlamat.Location = New System.Drawing.Point(32, 266)
        Me.wrapAlamat.Name = "wrapAlamat"
        Me.wrapAlamat.Size = New System.Drawing.Size(406, 86)

        Me.txtAlamat.BackColor = System.Drawing.Color.White
        Me.txtAlamat.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtAlamat.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.txtAlamat.ForeColor = System.Drawing.Color.FromArgb(30, 35, 48)
        Me.txtAlamat.Location = New System.Drawing.Point(14, 11)
        Me.txtAlamat.Multiline = True
        Me.txtAlamat.Name = "txtAlamat"
        TextBoxPlaceholder.SetCueBanner(Me.txtAlamat, "Jalan, nomor, kecamatan")
        Me.txtAlamat.Size = New System.Drawing.Size(378, 64)

        ' lblCatatan
        Me.lblCatatan.AutoSize = True
        Me.lblCatatan.Font = New System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold)
        Me.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(55, 60, 75)
        Me.lblCatatan.Location = New System.Drawing.Point(32, 364)
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.Text = "Catatan (opsional)"

        ' wrapCatatan & txtCatatan
        Me.wrapCatatan.BackColor = System.Drawing.Color.White
        Me.wrapCatatan.Controls.Add(Me.txtCatatan)
        Me.wrapCatatan.Location = New System.Drawing.Point(32, 386)
        Me.wrapCatatan.Name = "wrapCatatan"
        Me.wrapCatatan.Size = New System.Drawing.Size(406, 42)

        Me.txtCatatan.BackColor = System.Drawing.Color.White
        Me.txtCatatan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtCatatan.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.txtCatatan.ForeColor = System.Drawing.Color.FromArgb(30, 35, 48)
        Me.txtCatatan.Location = New System.Drawing.Point(14, 11)
        Me.txtCatatan.Name = "txtCatatan"
        TextBoxPlaceholder.SetCueBanner(Me.txtCatatan, "Contoh: suka pewangi lavender")
        Me.txtCatatan.Size = New System.Drawing.Size(378, 20)

        ' btnBatal
        Me.btnBatal.BackColor = System.Drawing.Color.White
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Bold)
        Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(30, 35, 48)
        Me.btnBatal.Location = New System.Drawing.Point(196, 456)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(78, 40)
        Me.btnBatal.Text = "Batal"

        ' btnSimpan
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(108, 60, 233)
        Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Bold)
        Me.btnSimpan.ForeColor = System.Drawing.Color.White
        Me.btnSimpan.Location = New System.Drawing.Point(282, 456)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(156, 40)
        Me.btnSimpan.Text = "Simpan pelanggan"

        ' TambahPelangganDialog
        Me.AcceptButton = Me.btnSimpan
        Me.BackColor = System.Drawing.Color.Black
        Me.CancelButton = Me.btnBatal
        Me.ClientSize = New System.Drawing.Size(1024, 680)
        Me.Controls.Add(Me.pnlKartu)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "TambahPelangganDialog"
        Me.Opacity = 0.88R
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual

        Me.pnlKartu.ResumeLayout(False)
        Me.pnlKartu.PerformLayout()
        Me.wrapNama.ResumeLayout(False)
        Me.wrapNama.PerformLayout()
        Me.wrapTelepon.ResumeLayout(False)
        Me.wrapTelepon.PerformLayout()
        Me.wrapAlamat.ResumeLayout(False)
        Me.wrapAlamat.PerformLayout()
        Me.wrapCatatan.ResumeLayout(False)
        Me.wrapCatatan.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlKartu As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents wrapNama As System.Windows.Forms.Panel
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents lblTelepon As System.Windows.Forms.Label
    Friend WithEvents wrapTelepon As System.Windows.Forms.Panel
    Friend WithEvents txtTelepon As System.Windows.Forms.TextBox
    Friend WithEvents lblAlamat As System.Windows.Forms.Label
    Friend WithEvents wrapAlamat As System.Windows.Forms.Panel
    Friend WithEvents txtAlamat As System.Windows.Forms.TextBox
    Friend WithEvents lblCatatan As System.Windows.Forms.Label
    Friend WithEvents wrapCatatan As System.Windows.Forms.Panel
    Friend WithEvents txtCatatan As System.Windows.Forms.TextBox
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
End Class