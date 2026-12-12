Imports System.Globalization
Imports Microsoft.SqlServer
Imports MySql.Data.MySqlClient

Public Class Form1
    Private CrystalReportViewer1 As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Private Const ConnStr As String =
        "Server = localhost;Port=3306;Database=laundry;Uid=root;Pwd=;"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CrystalReportViewer1 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        CrystalReportViewer1.Dock = DockStyle.Fill
        Me.Controls.Add(CrystalReportViewer1)
        Try
            Dim awal As Date = New Date(2026, 10, 1)
            Dim akhir As Date = Date.Today
            Dim status As String = "Semua"

            ' Argumen: awal akhir [status]
            Dim args = Environment.GetCommandLineArgs()
            If args.Length >= 3 Then
                awal = Date.ParseExact(args(1), "yyyy-MM-dd", CultureInfo.InvariantCulture)
                akhir = Date.ParseExact(args(2), "yyyy-MM-dd", CultureInfo.InvariantCulture)
            End If
            If args.Length >= 4 Then status = args(3)

            Dim ds As New DSlaporan()
            Dim pemasukan As Decimal = 0D
            Dim pengeluaran As Decimal = 0D

            Using conn As New MySqlConnection(ConnStr)
                conn.Open()

                ' 1) Data transaksi
                Dim sql As String =
                    "SELECT t.no_nota AS Transaksi, t.tanggal_trx AS Tanggal, t.status AS Status, " &
                    "l.nama_layanan AS Item, t.qty AS Jumlah, " &
                    "(t.qty * t.harga_satuan) AS Subtotal, t.total_harga AS Total " &
                    "FROM transaksi t JOIN layanan l ON l.id_layanan = t.id_layanan " &
                    "WHERE t.tanggal_trx >= @awal AND t.tanggal_trx < @akhir "
                If status <> "Semua" Then sql &= "AND t.status = @status "
                sql &= "ORDER BY t.tanggal_trx"

                Using da As New MySqlDataAdapter(sql, conn)
                    da.SelectCommand.Parameters.AddWithValue("@awal", awal.Date)
                    da.SelectCommand.Parameters.AddWithValue("@akhir", akhir.Date.AddDays(1))
                    If status <> "Semua" Then
                        da.SelectCommand.Parameters.AddWithValue("@status", status)
                    End If
                    da.Fill(ds.Transaksi)
                End Using

                ' 2) Pengeluaran (pembelian stok) pada periode yang sama
                Using cmd As New MySqlCommand(
                    "SELECT IFNULL(SUM(total),0) FROM pengeluaran " &
                    "WHERE tanggal_pengeluaran BETWEEN @awal AND @akhir", conn)
                    cmd.Parameters.AddWithValue("@awal", awal.Date)
                    cmd.Parameters.AddWithValue("@akhir", akhir.Date)
                    pengeluaran = Convert.ToDecimal(cmd.ExecuteScalar())
                End Using
            End Using

            ' 3) Pemasukan = total transaksi yang tidak dibatalkan
            For Each r As DSlaporan.TransaksiRow In ds.Transaksi
                If Not r.IsStatusNull() AndAlso r.Status <> "batal" AndAlso Not r.IsTotalNull() Then
                    pemasukan += r.Total
                End If
            Next

            Dim rpt As New CRlaporanadmin()
            rpt.SetDataSource(CType(ds, DataSet))
            rpt.SetParameterValue("pPemasukan", pemasukan)
            rpt.SetParameterValue("pPengeluaran", pengeluaran)
            rpt.SetParameterValue("pLaba", pemasukan - pengeluaran)

            CrystalReportViewer1.ReportSource = rpt
            Me.Text = "Laporan " & awal.ToString("dd/MM/yyyy") & " - " & akhir.ToString("dd/MM/yyyy")
        Catch ex As Exception
            MessageBox.Show(ex.ToString(), "Gagal menampilkan laporan")
        End Try
    End Sub

End Class