Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.IO
Imports System.Text

Public NotInheritable Class LaporanEkspor

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")

    Private Shared Function FormatRp(nilai As Decimal?) As String
        If Not nilai.HasValue Then Return ""
        If nilai.Value < 0 Then Return "-Rp " & Math.Abs(nilai.Value).ToString("N0", CultureID)
        Return "Rp " & nilai.Value.ToString("N0", CultureID)
    End Function

    ' =========================================================================
    ' CSV
    ' =========================================================================
    Public Shared Sub EksporCsv(path As String,
                                baris As List(Of LaporanModel.LaporanBaris),
                                ringkasan As LaporanModel.LaporanRingkasan)
        Dim sb As New StringBuilder()
        sb.AppendLine("Transaksi;Tanggal;Status;Item;Jumlah;SubTotal;Total")
        For Each b As LaporanModel.LaporanBaris In baris
            sb.AppendLine(String.Join(";", {
                Csv(b.Transaksi),
                b.Tanggal.ToString("yyyy-MM-dd"),
                Csv(b.Jenis),
                Csv(b.Item),
                Csv(b.Jumlah),
                If(b.SubTotal.HasValue, b.SubTotal.Value.ToString("0.##", CultureID), ""),
                If(b.Total.HasValue, b.Total.Value.ToString("0.##", CultureID), "")
            }))
        Next
        sb.AppendLine()
        sb.AppendLine(";;;;;Total Pemasukan;" & ringkasan.TotalPemasukan.ToString("0.##", CultureID))
        sb.AppendLine(";;;;;Total Pengeluaran;" & ringkasan.TotalPengeluaran.ToString("0.##", CultureID))
        sb.AppendLine(";;;;;Laba Bersih;" & ringkasan.LabaBersih.ToString("0.##", CultureID))
        File.WriteAllText(path, sb.ToString(), New UTF8Encoding(True))
    End Sub

    Private Shared Function Csv(teks As String) As String
        If teks Is Nothing Then Return ""
        Return """" & teks.Replace("""", """""") & """"
    End Function

    ' =========================================================================
    ' PDF  (lewat printer bawaan Windows "Microsoft Print to PDF", tanpa library tambahan)
    ' =========================================================================
    Public Shared Sub EksporPdf(path As String,
                                baris As List(Of LaporanModel.LaporanBaris),
                                ringkasan As LaporanModel.LaporanRingkasan,
                                awal As Date, akhir As Date, jenis As String)

        Const NAMA_PRINTER As String = "Microsoft Print to PDF"
        Dim ada As Boolean = PrinterSettings.InstalledPrinters.Cast(Of String)().
            Any(Function(p) String.Equals(p, NAMA_PRINTER, StringComparison.OrdinalIgnoreCase))
        If Not ada Then
            Throw New InvalidOperationException(
                "Printer ""Microsoft Print to PDF"" tidak ditemukan di komputer ini. " &
                "Aktifkan lewat Windows Features, atau gunakan format CSV.")
        End If

        If File.Exists(path) Then File.Delete(path)

        Dim fJudul As New Font("Segoe UI", 16.0F, FontStyle.Bold)
        Dim fInfo As New Font("Segoe UI", 9.0F)
        Dim fHeader As New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Dim fIsi As New Font("Segoe UI", 9.0F)
        Dim fTebal As New Font("Segoe UI", 10.0F, FontStyle.Bold)

        Dim warnaTeks As Color = Color.FromArgb(45, 50, 65)
        Dim warnaRedup As Color = Color.FromArgb(110, 115, 130)
        Dim warnaMasuk As Color = Color.FromArgb(5, 150, 105)
        Dim warnaKeluar As Color = Color.FromArgb(217, 119, 6)
        Dim penGaris As New Pen(Color.FromArgb(222, 225, 234), 1)

        Dim bobot() As Single = {14, 12, 12, 24, 10, 14, 14}
        Dim judulKolom() As String = {"Transaksi", "Tanggal", "Status", "Item", "Jumlah", "SubTotal", "Total"}
        Dim rata() As StringAlignment = {StringAlignment.Near, StringAlignment.Near, StringAlignment.Near,
                                         StringAlignment.Near, StringAlignment.Far, StringAlignment.Far,
                                         StringAlignment.Far}
        Const TINGGI_BARIS As Single = 24.0F

        Dim idx As Integer = 0
        Dim halaman As Integer = 0
        Dim hanyaRingkasan As Boolean = False

        Try
            Using doc As New PrintDocument()
                doc.PrinterSettings.PrinterName = NAMA_PRINTER
                doc.PrinterSettings.PrintToFile = True
                doc.PrinterSettings.PrintFileName = path
                doc.DefaultPageSettings.Landscape = True
                doc.DefaultPageSettings.Margins = New Margins(40, 40, 40, 40)
                doc.DocumentName = "Laporan Purple Laundry"
                doc.PrintController = New StandardPrintController()

                AddHandler doc.PrintPage,
                    Sub(sender As Object, e As PrintPageEventArgs)
                        Dim g As Graphics = e.Graphics
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
                        Dim kiri As Single = e.MarginBounds.Left
                        Dim lebar As Single = e.MarginBounds.Width
                        Dim y As Single = e.MarginBounds.Top
                        halaman += 1

                        ' kolom
                        Dim xs(7) As Single
                        xs(0) = kiri
                        For i As Integer = 0 To 6
                            xs(i + 1) = xs(i) + lebar * bobot(i) / 100.0F
                        Next

                        Using sf As New StringFormat() With {.LineAlignment = StringAlignment.Center,
                                                              .Trimming = StringTrimming.EllipsisCharacter,
                                                              .FormatFlags = StringFormatFlags.NoWrap}
                            ' Judul (hanya halaman 1)
                            If halaman = 1 Then
                                g.DrawString("Laporan Purple Laundry", fJudul, New SolidBrush(warnaTeks), kiri, y)
                                y += 32
                                Dim periode As String =
                                    $"Periode: {awal.ToString("dd MMM yyyy", CultureID)} - {akhir.ToString("dd MMM yyyy", CultureID)}" &
                                    $"   |   Jenis: {jenis}   |   Dicetak: {DateTime.Now.ToString("dd MMM yyyy HH:mm", CultureID)}"
                                g.DrawString(periode, fInfo, New SolidBrush(warnaRedup), kiri, y)
                                y += 28
                            End If

                            ' Header tabel
                            If Not hanyaRingkasan Then
                                For i As Integer = 0 To 6
                                    sf.Alignment = rata(i)
                                    g.DrawString(judulKolom(i), fHeader, New SolidBrush(warnaRedup),
                                                 New RectangleF(xs(i) + 4, y, xs(i + 1) - xs(i) - 8, TINGGI_BARIS), sf)
                                Next
                                y += TINGGI_BARIS
                                g.DrawLine(penGaris, kiri, y, kiri + lebar, y)
                            End If

                            ' Baris data
                            While Not hanyaRingkasan AndAlso idx < baris.Count AndAlso
                                  y + TINGGI_BARIS <= e.MarginBounds.Bottom - 20
                                Dim b As LaporanModel.LaporanBaris = baris(idx)
                                Dim nilai() As String = {b.Transaksi, b.Tanggal.ToString("dd MMM yyyy", CultureID),
                                                         b.Jenis, b.Item, b.Jumlah, FormatRp(b.SubTotal), FormatRp(b.Total)}
                                For i As Integer = 0 To 6
                                    sf.Alignment = rata(i)
                                    Dim warna As Color = warnaTeks
                                    If i = 2 Then warna = If(b.Jenis = "Pemasukan", warnaMasuk, warnaKeluar)
                                    g.DrawString(nilai(i), fIsi, New SolidBrush(warna),
                                                 New RectangleF(xs(i) + 4, y, xs(i + 1) - xs(i) - 8, TINGGI_BARIS), sf)
                                Next
                                y += TINGGI_BARIS
                                g.DrawLine(penGaris, kiri, y, kiri + lebar, y)
                                idx += 1
                            End While

                            ' Nomor halaman
                            sf.Alignment = StringAlignment.Far
                            g.DrawString("Halaman " & halaman, fInfo, New SolidBrush(warnaRedup),
                                         New RectangleF(kiri, e.MarginBounds.Bottom, lebar, 20), sf)
                        End Using

                        If idx < baris.Count Then
                            e.HasMorePages = True
                            Return
                        End If

                        ' Ringkasan di akhir dokumen
                        If y + 80 > e.MarginBounds.Bottom Then
                            hanyaRingkasan = True
                            e.HasMorePages = True
                            Return
                        End If

                        y += 16
                        Dim kanan As Single = kiri + lebar
                        Using sfK As New StringFormat() With {.Alignment = StringAlignment.Far}
                            g.DrawString("Total Pemasukan: " & FormatRp(ringkasan.TotalPemasukan), fTebal,
                                         New SolidBrush(warnaMasuk), New RectangleF(kiri, y, lebar, 22), sfK)
                            y += 22
                            g.DrawString("Total Pengeluaran: " & FormatRp(ringkasan.TotalPengeluaran), fTebal,
                                         New SolidBrush(warnaKeluar), New RectangleF(kiri, y, lebar, 22), sfK)
                            y += 22
                            Dim warnaLaba As Color = If(ringkasan.LabaBersih < 0, Color.FromArgb(220, 38, 38), warnaMasuk)
                            g.DrawString("Laba Bersih: " & FormatRp(ringkasan.LabaBersih), fTebal,
                                         New SolidBrush(warnaLaba), New RectangleF(kiri, y, lebar, 22), sfK)
                        End Using
                        e.HasMorePages = False
                    End Sub

                doc.Print()
            End Using
        Finally
            fJudul.Dispose() : fInfo.Dispose() : fHeader.Dispose() : fIsi.Dispose() : fTebal.Dispose()
            penGaris.Dispose()
        End Try
    End Sub

End Class
