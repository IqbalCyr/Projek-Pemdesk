Imports System.Drawing.Printing
Imports System.Globalization
Imports System.IO
Imports MySql.Data.MySqlClient

Public Class LaporanPenjualanPreview
    Inherits Form

    Private Const ConnStr As String = "server=localhost;user=root;password=;database=laundry;port=3306"

    Private NotInheritable Class BarisTransaksi
        Public Property Nota As String
        Public Property Tanggal As Date
        Public Property Menu As String
        Public Property Qty As Decimal
        Public Property Subtotal As Decimal
        Public Property Total As Decimal
    End Class

    Private ReadOnly _awal As Date
    Private ReadOnly _akhir As Date
    Private ReadOnly _dokumen As PrintDocument
    Private ReadOnly _pratinjau As PrintPreviewControl
    Private ReadOnly _baris As New List(Of BarisTransaksi)()
    Private _jumlahTransaksi As Integer
    Private _totalPendapatan As Decimal
    Private _indeksBaris As Integer
    Private _nomorHalaman As Integer

    Public Sub New(awal As Date, akhir As Date)
        If awal.Date > akhir.Date Then Throw New ArgumentException("Tanggal awal tidak boleh melewati tanggal akhir.", NameOf(awal))

        _awal = awal.Date
        _akhir = akhir.Date
        _dokumen = New PrintDocument() With {
            .DocumentName = "Laporan Penjualan Purple Laundry",
            .OriginAtMargins = False
        }
        _dokumen.DefaultPageSettings.Landscape = False
        _dokumen.DefaultPageSettings.Margins = New Margins(55, 75, 45, 50)
        AddHandler _dokumen.BeginPrint, AddressOf Dokumen_BeginPrint
        AddHandler _dokumen.PrintPage, AddressOf Dokumen_PrintPage

        Dim toolbar As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 48,
            .BackColor = Color.FromArgb(245, 246, 248),
            .Padding = New Padding(10, 7, 10, 7)
        }
        Dim tombolCetak As New Button() With {
            .Text = "Cetak",
            .Width = 100,
            .Dock = DockStyle.Left
        }
        Dim tombolPdf As New Button() With {
            .Text = "Ekspor PDF",
            .Width = 120,
            .Dock = DockStyle.Left
        }
        Dim tombolTutup As New Button() With {
            .Text = "Tutup",
            .Width = 100,
            .Dock = DockStyle.Right
        }
        AddHandler tombolCetak.Click, AddressOf TombolCetak_Click
        AddHandler tombolPdf.Click, AddressOf TombolPdf_Click
        AddHandler tombolTutup.Click, Sub(sender, e) Close()
        toolbar.Controls.Add(tombolCetak)
        toolbar.Controls.Add(tombolPdf)
        toolbar.Controls.Add(tombolTutup)

        _pratinjau = New PrintPreviewControl() With {
            .Dock = DockStyle.Fill,
            .Document = _dokumen,
            .UseAntiAlias = True,
            .AutoZoom = True,
            .Rows = 1,
            .Columns = 1
        }

        Text = $"Laporan Penjualan {_awal:dd/MM/yyyy} - {_akhir:dd/MM/yyyy}"
        ClientSize = New Size(1150, 850)
        StartPosition = FormStartPosition.CenterParent
        WindowState = FormWindowState.Maximized
        Controls.Add(_pratinjau)
        Controls.Add(toolbar)
        AddHandler Load, AddressOf LaporanPenjualanPreview_Load
    End Sub

    Private Sub LaporanPenjualanPreview_Load(sender As Object, e As EventArgs)
        Try
            UseWaitCursor = True
            MuatData()
            _pratinjau.InvalidatePreview()
        Catch ex As Exception
            MessageBox.Show(Me, "Gagal memuat laporan penjualan: " & ex.Message,
                            "Laporan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            UseWaitCursor = False
        End Try
    End Sub

    Private Sub MuatData()
        _baris.Clear()
        _jumlahTransaksi = 0
        _totalPendapatan = 0D

        Const sql As String =
            "SELECT t.no_nota, t.tanggal_trx, l.nama_layanan, t.qty, " &
            "(t.qty * t.harga_satuan) AS subtotal, t.total_harga " &
            "FROM transaksi t " &
            "JOIN layanan l ON l.id_layanan = t.id_layanan " &
            "WHERE t.tanggal_trx >= @awal AND t.tanggal_trx < @akhir " &
            "AND t.status <> 'batal' " &
            "ORDER BY DATE(t.tanggal_trx), t.no_nota, t.id_transaksi"

        Using connection As New MySqlConnection(ConnStr)
            connection.Open()
            Using command As New MySqlCommand(sql, connection)
                command.Parameters.AddWithValue("@awal", _awal)
                command.Parameters.AddWithValue("@akhir", _akhir.AddDays(1))
                Using reader As MySqlDataReader = command.ExecuteReader()
                    Dim nota As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    While reader.Read()
                        Dim tanggal As Date = Convert.ToDateTime(reader("tanggal_trx"), CultureInfo.InvariantCulture).Date
                        Dim total As Decimal = Convert.ToDecimal(reader("total_harga"), CultureInfo.InvariantCulture)
                        _baris.Add(New BarisTransaksi With {
                            .Nota = Convert.ToString(reader("no_nota"), CultureInfo.InvariantCulture),
                            .Tanggal = tanggal,
                            .Menu = Convert.ToString(reader("nama_layanan"), CultureInfo.InvariantCulture),
                            .Qty = Convert.ToDecimal(reader("qty"), CultureInfo.InvariantCulture),
                            .Subtotal = Convert.ToDecimal(reader("subtotal"), CultureInfo.InvariantCulture),
                            .Total = total
                        })
                        _totalPendapatan += total
                        nota.Add(Convert.ToString(reader("no_nota"), CultureInfo.InvariantCulture))
                    End While
                    _jumlahTransaksi = nota.Count
                End Using
            End Using
        End Using
    End Sub

    Private Sub Dokumen_BeginPrint(sender As Object, e As PrintEventArgs)
        _indeksBaris = 0
        _nomorHalaman = 0
    End Sub

    Private Sub Dokumen_PrintPage(sender As Object, e As PrintPageEventArgs)
        _nomorHalaman += 1
        Dim g As Graphics = e.Graphics
        Dim bounds As Rectangle = Rectangle.Round(g.VisibleClipBounds)
        bounds.Inflate(-18, -12)
        Dim y As Single = bounds.Top
        Dim fontJudul As New Font("Arial", 16.0F, FontStyle.Bold)
        Dim fontSubjudul As New Font("Arial", 12.0F, FontStyle.Bold)
        Dim fontNormal As New Font("Arial", 9.5F, FontStyle.Regular)
        Dim fontTebal As New Font("Arial", 9.5F, FontStyle.Bold)
        Dim fontKecil As New Font("Arial", 8.0F, FontStyle.Regular)
        Dim kuas As Brush = Brushes.Black
        Dim kiri As Single = bounds.Left
        Dim kanan As Single = bounds.Right
        Dim lebar As Single = bounds.Width
        Dim tinggiBaris As Single = Math.Max(18.0F, g.MeasureString("Ag", fontNormal).Height + 2.0F)

        Try
            GambarTengah(g, "PURPLE LAUNDRY", fontJudul, kuas, kiri, y, lebar)
            y += 24
            GambarTengah(g, "LAPORAN PENJUALAN", fontSubjudul, kuas, kiri, y, lebar)
            y += 20
            GambarTengah(g, $"Periode {_awal:dd/MM/yyyy} s.d. {_akhir:dd/MM/yyyy}", fontNormal, kuas, kiri, y, lebar)
            y += 24
            Using penaKop As New Pen(Color.Black, 1.8F)
                g.DrawLine(penaKop, kiri, y, kanan, y)
            End Using
            y += 10

            Dim kolomNota As Single = kiri
            Dim kolomMenu As Single = kiri + lebar * 0.25F
            Dim kolomQty As Single = kiri + lebar * 0.76F
            Dim kolomSubtotal As Single = kanan
            GambarTeks(g, "No. Transaksi", fontTebal, kuas, kolomNota, y)
            GambarTeks(g, "Menu", fontTebal, kuas, kolomMenu, y)
            GambarRataKanan(g, "Qty", fontTebal, kuas, kolomQty + 42, y)
            GambarRataKanan(g, "Subtotal", fontTebal, kuas, kolomSubtotal, y)
            y += tinggiBaris
            g.DrawLine(Pens.Black, kiri, y, kanan, y)
            y += 7

            Dim batasRincian As Single = bounds.Bottom - 205
            While _indeksBaris < _baris.Count
                Dim tanggal As Date = _baris(_indeksBaris).Tanggal
                Dim lanjutTanggal As Boolean = _indeksBaris > 0 AndAlso _baris(_indeksBaris - 1).Tanggal = tanggal
                Dim jumlahTanggal As Integer = 0
                Dim totalTanggal As Decimal = 0D
                Dim akhirKelompok As Integer = _indeksBaris
                While akhirKelompok < _baris.Count AndAlso _baris(akhirKelompok).Tanggal = tanggal
                    jumlahTanggal += 1
                    totalTanggal += _baris(akhirKelompok).Total
                    akhirKelompok += 1
                End While
                If lanjutTanggal Then
                    totalTanggal += _baris.Take(_indeksBaris).Where(Function(item) item.Tanggal = tanggal).Sum(Function(item) item.Total)
                End If

                Dim tinggiKelompok As Single = tinggiBaris * (jumlahTanggal + 2)
                If y + Math.Min(tinggiKelompok, tinggiBaris * 3) > batasRincian Then Exit While

                Dim labelTanggal As String = "Tanggal: " & tanggal.ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("id-ID"))
                If lanjutTanggal Then labelTanggal &= " (lanjutan)"
                GambarTeks(g, labelTanggal, fontTebal, kuas, kiri, y)
                y += tinggiBaris

                While _indeksBaris < akhirKelompok
                    Dim baris As BarisTransaksi = _baris(_indeksBaris)
                    If y + tinggiBaris > batasRincian Then Exit While
                    GambarTeks(g, baris.Nota, fontNormal, kuas, kolomNota, y)
                    GambarTeks(g, baris.Menu, fontNormal, kuas, kolomMenu, y)
                    GambarRataKanan(g, baris.Qty.ToString("0.##", CultureInfo.GetCultureInfo("id-ID")), fontNormal, kuas, kolomQty + 42, y)
                    GambarRataKanan(g, FormatRupiah(baris.Subtotal), fontNormal, kuas, kolomSubtotal, y)
                    y += tinggiBaris
                    _indeksBaris += 1
                End While

                If _indeksBaris = akhirKelompok AndAlso y + tinggiBaris <= batasRincian Then
                    Using penaPutus As New Pen(Color.DimGray, 0.8F)
                        penaPutus.DashStyle = Drawing2D.DashStyle.Dash
                        g.DrawLine(penaPutus, kiri, y, kanan, y)
                    End Using
                    y += 3
                    GambarRataKanan(g, "Total " & tanggal.ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("id-ID")) &
                                    "     " & FormatRupiah(totalTanggal), fontTebal, kuas, kolomSubtotal, y)
                    y += tinggiBaris + 5
                Else
                    Exit While
                End If
            End While

            If _indeksBaris < _baris.Count Then
                GambarFooter(g, bounds, _nomorHalaman, fontKecil, kuas)
                e.HasMorePages = True
                Return
            End If

            y = Math.Max(y + 8, bounds.Bottom - 195)
            Using penaRingkasan As New Pen(Color.Black, 1.8F)
                g.DrawLine(penaRingkasan, kiri, y, kanan, y)
            End Using
            y += 9
            GambarTeks(g, "Jumlah transaksi", fontTebal, kuas, kiri, y)
            GambarRataKanan(g, _jumlahTransaksi.ToString(CultureInfo.GetCultureInfo("id-ID")), fontTebal, kuas, kanan, y)
            y += tinggiBaris
            GambarTeks(g, "TOTAL PENDAPATAN", fontSubjudul, kuas, kiri, y)
            GambarRataKanan(g, "Rp " & FormatRupiah(_totalPendapatan), fontSubjudul, kuas, kanan, y)
            y += tinggiBaris + 8

            GambarRataKanan(g, "Mengetahui, Pemilik", fontNormal, kuas, kanan, y)
            y += 34
            Dim lebarTtd As Single = Math.Min(190.0F, lebar * 0.3F)
            g.DrawLine(Pens.Black, kanan - lebarTtd, y, kanan, y)
            y += 3
            GambarRataKanan(g, "Elly", fontNormal, kuas, kanan, y)

            GambarFooter(g, bounds, _nomorHalaman, fontKecil, kuas)
            e.HasMorePages = False
        Finally
            fontJudul.Dispose()
            fontSubjudul.Dispose()
            fontNormal.Dispose()
            fontTebal.Dispose()
            fontKecil.Dispose()
        End Try
    End Sub

    Private Shared Sub GambarFooter(g As Graphics, bounds As Rectangle, halaman As Integer, font As Font, kuas As Brush)
        Dim y As Single = bounds.Bottom - 16
        g.DrawLine(Pens.Silver, bounds.Left, y, bounds.Right, y)
        GambarTeks(g, "Dicetak: " & Date.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.GetCultureInfo("id-ID")),
                   font, Brushes.DimGray, bounds.Left, y + 3)
        GambarRataKanan(g, "Halaman " & halaman.ToString(CultureInfo.InvariantCulture),
                        font, Brushes.DimGray, bounds.Right, y + 3)
    End Sub

    Private Shared Sub GambarTengah(g As Graphics, teks As String, font As Font, kuas As Brush,
                                    kiri As Single, y As Single, lebar As Single)
        Dim ukuran As SizeF = g.MeasureString(teks, font)
        g.DrawString(teks, font, kuas, kiri + (lebar - ukuran.Width) / 2, y)
    End Sub

    Private Shared Sub GambarTeks(g As Graphics, teks As String, font As Font, kuas As Brush,
                                  x As Single, y As Single)
        g.DrawString(teks, font, kuas, x, y)
    End Sub

    Private Shared Sub GambarRataKanan(g As Graphics, teks As String, font As Font, kuas As Brush,
                                       kanan As Single, y As Single)
        Dim ukuran As SizeF = g.MeasureString(teks, font)
        g.DrawString(teks, font, kuas, kanan - ukuran.Width, y)
    End Sub

    Private Shared Function FormatRupiah(nilai As Decimal) As String
        Return nilai.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))
    End Function

    Private Sub TombolCetak_Click(sender As Object, e As EventArgs)
        Using dialog As New PrintDialog() With {.Document = _dokumen, .UseEXDialog = True}
            If dialog.ShowDialog(Me) = DialogResult.OK Then _dokumen.Print()
        End Using
    End Sub

    Private Sub TombolPdf_Click(sender As Object, e As EventArgs)
        Const namaPrinterPdf As String = "Microsoft Print to PDF"
        Dim printerPdf As String = PrinterSettings.InstalledPrinters.Cast(Of String)().
            FirstOrDefault(Function(nama) String.Equals(nama, namaPrinterPdf, StringComparison.OrdinalIgnoreCase))
        If printerPdf Is Nothing Then
            MessageBox.Show(Me, "Printer Microsoft Print to PDF tidak tersedia. Aktifkan fitur tersebut di Windows, lalu coba lagi.",
                            "Ekspor PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Using dialog As New SaveFileDialog() With {
            .AddExtension = True,
            .DefaultExt = "pdf",
            .FileName = $"Laporan_Penjualan_{_awal:yyyyMMdd}_{_akhir:yyyyMMdd}.pdf",
            .Filter = "PDF (*.pdf)|*.pdf",
            .Title = "Simpan laporan sebagai PDF",
            .OverwritePrompt = True
        }
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return

            Try
                UseWaitCursor = True
                Using dokumenPdf As New PrintDocument()
                    dokumenPdf.PrinterSettings.PrinterName = printerPdf
                    dokumenPdf.PrinterSettings.PrintToFile = True
                    dokumenPdf.PrinterSettings.PrintFileName = dialog.FileName
                    dokumenPdf.DefaultPageSettings.Landscape = False
                    dokumenPdf.DefaultPageSettings.PaperSize = _dokumen.DefaultPageSettings.PaperSize
                    dokumenPdf.DefaultPageSettings.Margins = _dokumen.DefaultPageSettings.Margins
                    dokumenPdf.OriginAtMargins = _dokumen.OriginAtMargins
                    dokumenPdf.DocumentName = _dokumen.DocumentName
                    dokumenPdf.PrintController = New StandardPrintController()
                    AddHandler dokumenPdf.BeginPrint, AddressOf Dokumen_BeginPrint
                    AddHandler dokumenPdf.PrintPage, AddressOf Dokumen_PrintPage
                    dokumenPdf.Print()
                End Using

                If Not File.Exists(dialog.FileName) OrElse New FileInfo(dialog.FileName).Length = 0 Then
                    Throw New IOException("Printer PDF tidak menghasilkan file. Pastikan Microsoft Print to PDF aktif.")
                End If

                MessageBox.Show(Me, "PDF berhasil disimpan:" & Environment.NewLine & dialog.FileName,
                                "Ekspor PDF", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show(Me, "Gagal mengekspor PDF: " & ex.Message,
                                "Ekspor PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                UseWaitCursor = False
            End Try
        End Using
    End Sub
End Class
