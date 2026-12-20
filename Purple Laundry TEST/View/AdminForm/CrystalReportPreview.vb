Imports System.Globalization
Imports MySql.Data.MySqlClient

Public Class CrystalReportPreview
    Inherits Form

    Private Const ConnStr As String = "server=localhost;user=root;password=;database=laundry;port=3306"

    Private ReadOnly _awal As Date
    Private ReadOnly _akhir As Date
    Private ReadOnly _viewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Private _report As CRlaporanadmin

    Public Sub New(awal As Date, akhir As Date)
        If awal.Date > akhir.Date Then Throw New ArgumentException("Tanggal awal tidak boleh melewati tanggal akhir.", NameOf(awal))

        _awal = awal.Date
        _akhir = akhir.Date
        _viewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer() With {
            .Dock = DockStyle.Fill
        }

        Text = $"Laporan Crystal Reports { _awal:dd/MM/yyyy} - {_akhir:dd/MM/yyyy}"
        StartPosition = FormStartPosition.CenterParent
        WindowState = FormWindowState.Maximized
        Controls.Add(_viewer)
        AddHandler Load, AddressOf CrystalReportPreview_Load
    End Sub

    Private Sub CrystalReportPreview_Load(sender As Object, e As EventArgs)
        Try
            UseWaitCursor = True

            Dim data As New DSlaporan()
            Dim totalPemasukan As Decimal = 0D
            Dim totalPengeluaran As Decimal = 0D

            Using connection As New MySqlConnection(ConnStr)
                connection.Open()

                Dim sql As String =
                    "SELECT t.no_nota AS Transaksi, t.tanggal_trx AS Tanggal, t.status AS Status, " &
                    "l.nama_layanan AS Item, t.qty AS Jumlah, " &
                    "(t.qty * t.harga_satuan) AS Subtotal, t.total_harga AS Total " &
                    "FROM transaksi t JOIN layanan l ON l.id_layanan = t.id_layanan " &
                    "WHERE t.tanggal_trx >= @awal AND t.tanggal_trx < @akhir " &
                    "ORDER BY t.tanggal_trx"

                Using adapter As New MySqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.AddWithValue("@awal", _awal)
                    adapter.SelectCommand.Parameters.AddWithValue("@akhir", _akhir.AddDays(1))
                    adapter.Fill(data.Transaksi)
                End Using

                Using command As New MySqlCommand(
                    "SELECT IFNULL(SUM(total), 0) FROM pengeluaran " &
                    "WHERE tanggal_pengeluaran >= @awal AND tanggal_pengeluaran < @akhir", connection)
                    command.Parameters.AddWithValue("@awal", _awal)
                    command.Parameters.AddWithValue("@akhir", _akhir.AddDays(1))
                    totalPengeluaran = Convert.ToDecimal(command.ExecuteScalar(), CultureInfo.InvariantCulture)
                End Using
            End Using

            For Each row As DSlaporan.TransaksiRow In data.Transaksi
                If Not row.IsStatusNull() AndAlso row.Status <> "batal" AndAlso Not row.IsTotalNull() Then
                    totalPemasukan += row.Total
                End If
            Next

            _report = New CRlaporanadmin()
            _report.SetDataSource(CType(data, DataSet))
            _report.SetParameterValue("pPemasukan", totalPemasukan)
            _report.SetParameterValue("pPengeluaran", totalPengeluaran)
            _report.SetParameterValue("pLaba", totalPemasukan - totalPengeluaran)
            _viewer.ReportSource = _report
        Catch ex As Exception
            MessageBox.Show(Me, "Gagal menampilkan laporan Crystal Reports: " & ex.Message,
                            "Laporan Crystal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            UseWaitCursor = False
        End Try
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If _report IsNot Nothing Then
            _report.Close()
            _report.Dispose()
            _report = Nothing
        End If

        MyBase.OnFormClosed(e)
    End Sub
End Class
