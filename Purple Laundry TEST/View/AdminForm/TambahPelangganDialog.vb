Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class TambahPelangganDialog
    Private Shared ReadOnly WarnaBorder As Color = Color.FromArgb(218, 222, 232)
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property HasilPelangganBaru As PelangganModel.PelangganItemModel

    Public Sub New()
        InitializeComponent()
        InisialisasiGaya()
    End Sub

    Private Sub InisialisasiGaya()
        UiHelper.TerapkanTombolBulat(btnBatal, 10, WarnaBorder)
        UiHelper.TerapkanTombolBulat(btnSimpan, 10)

        PasangBorderBulat(wrapNama)
        PasangBorderBulat(wrapTelepon)
        PasangBorderBulat(wrapAlamat)
        PasangBorderBulat(wrapCatatan)
    End Sub

    Private Shared Sub PasangBorderBulat(pnl As Panel)
        AddHandler pnl.Paint,
            Sub(s, e)
                Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
                Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, 10)
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                    e.Graphics.FillPath(Brushes.White, path)
                    Using pen As New Pen(WarnaBorder, 1)
                        e.Graphics.DrawPath(pen, path)
                    End Using
                End Using
            End Sub
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        If Me.Owner IsNot Nothing Then
            Me.Bounds = Me.Owner.Bounds
        Else
            Me.Bounds = Screen.FromControl(Me).WorkingArea
        End If
        PosisikanKartuKeTengah()
        txtNama.Focus()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        PosisikanKartuKeTengah()
    End Sub

    Private Sub PosisikanKartuKeTengah()
        If pnlKartu Is Nothing Then Return
        pnlKartu.Left = Math.Max(16, (Me.ClientSize.Width - pnlKartu.Width) \ 2)
        pnlKartu.Top = Math.Max(16, (Me.ClientSize.Height - pnlKartu.Height) \ 2)
    End Sub

    Private Sub pnlKartu_Paint(sender As Object, e As PaintEventArgs) Handles pnlKartu.Paint
        UiHelper.GambarKartuPutih(e.Graphics, pnlKartu.ClientRectangle, 18)
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim nama As String = txtNama.Text.Trim()
        Dim telepon As String = txtTelepon.Text.Trim()
        Dim alamat As String = txtAlamat.Text.Trim()
        Dim catatan As String = txtCatatan.Text.Trim()

        If String.IsNullOrWhiteSpace(nama) Then
            MessageBox.Show("Nama lengkap wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNama.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(telepon) Then
            MessageBox.Show("Nomor telepon / WhatsApp wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTelepon.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(alamat) Then
            MessageBox.Show("Alamat pelanggan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAlamat.Focus()
            Return
        End If

        Try
            If PelangganDAO.TambahPelanggan(nama, telepon, alamat, catatan) Then
                HasilPelangganBaru = New PelangganModel.PelangganItemModel With {
                    .Nama = nama,
                    .Telepon = telepon,
                    .Alamat = alamat,
                    .Catatan = catatan,
                    .TotalPesanan = 0,
                    .TerakhirOrder = Nothing,
                    .Status = "Baru",
                    .IsActive = True
                }
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                MessageBox.Show("Data pelanggan gagal disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Gagal menyimpan pelanggan: {ex.Message}", "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class