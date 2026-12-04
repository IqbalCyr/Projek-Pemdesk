Public Class MenuUtama
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub FlowLayoutPanel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Panel6.Controls.Clear()
        Panel6.AutoScroll = True
        With Dashboard
            .TopLevel = False
            .AutoScroll = True
            Panel6.Controls.Add(Dashboard)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btnCustomer.Click
        Panel6.Controls.Clear()
        With customer
            .TopLevel = False
            Panel6.Controls.Add(customer)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnTransaksi_Click(sender As Object, e As EventArgs) Handles btnTransaksi.Click
        With Transaksi
            .TopLevel = False
            Panel6.Controls.Add(Transaksi)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnPengeluaran_Click(sender As Object, e As EventArgs) Handles btnLaporan.Click
        Panel6.Controls.Clear()
        With Laporan
            .TopLevel = False
            Panel6.Controls.Add(Laporan)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs) Handles btnPengeluaran.Click
        Panel6.Controls.Clear()
        With Pengeluaran
            .TopLevel = False
            Panel6.Controls.Add(Pengeluaran)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub Btn_Stok_Click(sender As Object, e As EventArgs) Handles Btn_Stok.Click
        Panel6.Controls.Clear()
        With Stok
            .TopLevel = False
            Panel6.Controls.Add(Stok)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Hide()
        KasirAktif = Nothing
        formlogin.Show()
    End Sub

    Private Sub Panel5_Paint(sender As Object, e As PaintEventArgs) Handles Panel5.Paint

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    Private Sub Menu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label3.Text = KasirAktif.Namalengkap
        Label2.Text = KasirAktif.Role
        Label4.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", New System.Globalization.CultureInfo("id-ID"))
        AutoScroll = True


        Panel6.Controls.Clear()
        With Dashboard
            .TopLevel = False
            Panel6.Controls.Add(Dashboard)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Panel6_Paint(sender As Object, e As PaintEventArgs) Handles Panel6.Paint

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs)

    End Sub

End Class