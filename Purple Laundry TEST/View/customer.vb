Public Class customer
    Private _daftarCustomerAsli As New List(Of Customermdl)()





    ' 1. Hubungkan kolom manual di Designer dengan properti CustomerModel
    Private Sub SetupDataGridView()
        DataGridView1.AutoGenerateColumns = False

        ' Sesuaikan urutan index kolom (0, 1, 2, dst.) dengan desain tabelmu
        DataGridView1.Columns(0).DataPropertyName = "Nama"
        DataGridView1.Columns(1).DataPropertyName = "No_hp"
        DataGridView1.Columns(2).DataPropertyName = "Alamat"
    End Sub

    ' 2. Muat data dari DAO ke DataGridView
    Public Sub LoadDataCustomer()
        Try
            _daftarCustomerAsli = CustomerDAO.getAllCustomer()
            DataGridView1.DataSource = Nothing
            DataGridView1.DataSource = _daftarCustomerAsli
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pelanggan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 3. Filter pencarian berdasarkan Nama atau No HP
    Private Sub CariCustomer()
        Dim keyword As String = txtCari.Text.Trim().ToLower()

        If String.IsNullOrEmpty(keyword) Then
            DataGridView1.DataSource = Nothing
            DataGridView1.DataSource = _daftarCustomerAsli
        Else
            Dim hasil = _daftarCustomerAsli.Where(Function(c) _
                (c.Nama IsNot Nothing AndAlso c.Nama.ToLower().Contains(keyword)) OrElse
                (c.No_hp IsNot Nothing AndAlso c.No_hp.ToLower().Contains(keyword))
            ).ToList()

            DataGridView1.DataSource = Nothing
            DataGridView1.DataSource = hasil
        End If
    End Sub




    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        CariCustomer()
    End Sub
    Private Sub customer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupDataGridView()
        LoadDataCustomer()

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub Label14_Click(sender As Object, e As EventArgs) Handles Label14.Click

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged

    End Sub

    Private Sub Label15_Click(sender As Object, e As EventArgs) Handles Label15.Click

    End Sub

    Private Sub Btn_Cari_Click(sender As Object, e As EventArgs) Handles Btn_Cari.Click

    End Sub

    Private Sub btnTambah_Paint(sender As Object, e As PaintEventArgs) Handles btnTambah.Paint
        Dim path As New Drawing2D.GraphicsPath
        Dim radius = 25
        path.AddArc(0, 0, radius, radius, 180, 90)
        path.AddArc(btnTambah.Width - radius, 0, radius, radius, 270, 90)
        path.AddArc(btnTambah.Width - radius, btnTambah.Height - radius, radius, radius, 0, 90)
        path.AddArc(0, btnTambah.Height - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
        btnTambah.Region = New Region(path)
    End Sub

End Class