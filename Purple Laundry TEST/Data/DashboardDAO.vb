Imports System.Globalization
Imports MySql.Data.MySqlClient

Public Module DashboardDAO

    Private ReadOnly _cultureID As New CultureInfo("id-ID")

    Private Function GetKoneksi() As MySqlConnection
        Return New MySqlConnection("server=localhost;user id=root;password=;database=laundry;")
    End Function

    Public Function AmbilDataPeriode(periode As String) As DashboardPeriodeModel
        Dim hasil As New DashboardPeriodeModel()
        Dim hariIni As DateTime = DateTime.Today
        Dim rentangBucket As New List(Of Tuple(Of DateTime, DateTime, String))()

        Dim tglMulaiGlobal As DateTime
        Dim tglAkhirGlobal As DateTime = hariIni

        Select Case periode
            Case "7HARI"
                tglMulaiGlobal = hariIni.AddDays(-6)
                hasil.SubJudulGrafik = $"{tglMulaiGlobal.ToString("dd MMM", _cultureID)} – {hariIni.ToString("dd MMM yyyy", _cultureID)} · dalam ribu rupiah"

                For i As Integer = 6 To 0 Step -1
                    Dim tgl As DateTime = hariIni.AddDays(-i)
                    Dim labelHari As String = _cultureID.TextInfo.ToTitleCase(tgl.ToString("ddd", _cultureID))
                    rentangBucket.Add(Tuple.Create(tgl, tgl, labelHari))
                Next

            Case "30HARI"
                tglMulaiGlobal = hariIni.AddDays(-29)
                hasil.SubJudulGrafik = $"{tglMulaiGlobal.ToString("dd MMM", _cultureID)} – {hariIni.ToString("dd MMM yyyy", _cultureID)} · dalam ribu rupiah"

                Dim cursorTgl As DateTime = tglMulaiGlobal
                For mingguKe As Integer = 1 To 4
                    Dim akhirBucket As DateTime = If(mingguKe = 4, hariIni, cursorTgl.AddDays(6))
                    Dim labelRentang As String = $"{cursorTgl.ToString("dd/MM")}–{akhirBucket.ToString("dd/MM")}"
                    rentangBucket.Add(Tuple.Create(cursorTgl, akhirBucket, labelRentang))
                    cursorTgl = akhirBucket.AddDays(1)
                Next

            Case "BULAN"
                Dim jumlahHariBulanIni As Integer = DateTime.DaysInMonth(hariIni.Year, hariIni.Month)
                tglMulaiGlobal = New DateTime(hariIni.Year, hariIni.Month, 1)
                tglAkhirGlobal = New DateTime(hariIni.Year, hariIni.Month, jumlahHariBulanIni)

                Dim namaBulanTahun As String = _cultureID.TextInfo.ToTitleCase(hariIni.ToString("MMMM yyyy", _cultureID))
                Dim singkatBulan As String = _cultureID.TextInfo.ToTitleCase(hariIni.ToString("MMM", _cultureID))
                hasil.SubJudulGrafik = $"Bulan {namaBulanTahun} · dalam ribu rupiah"

                Dim batasHari As Integer() = {1, 7, 13, 19, 25, jumlahHariBulanIni + 1}
                For i As Integer = 0 To 4
                    Dim tglAwal As New DateTime(hariIni.Year, hariIni.Month, batasHari(i))
                    Dim tglAkhir As New DateTime(hariIni.Year, hariIni.Month, batasHari(i + 1) - 1)
                    Dim labelInterval As String = $"{tglAwal.Day}–{tglAkhir.Day} {singkatBulan}"
                    rentangBucket.Add(Tuple.Create(tglAwal, tglAkhir, labelInterval))
                Next
        End Select

        Dim jumlahSlot As Integer = rentangBucket.Count
        Dim labels(jumlahSlot - 1) As String
        Dim pemasukan(jumlahSlot - 1) As Integer
        Dim pengeluaran(jumlahSlot - 1) As Integer

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            ' 1. Isi bucket grafik Pemasukan (transaksi) & Pengeluaran (expense)
            For i As Integer = 0 To jumlahSlot - 1
                Dim bAwal As DateTime = rentangBucket(i).Item1
                Dim bAkhir As DateTime = rentangBucket(i).Item2
                labels(i) = rentangBucket(i).Item3

                Dim sqlMasuk As String = "
                    SELECT COALESCE(SUM(total_harga), 0)
                    FROM transaksi
                    WHERE status <> 'batal'
                      AND DATE(tanggal_trx) BETWEEN @awal AND @akhir"
                Using cmdMasuk As New MySqlCommand(sqlMasuk, conn)
                    cmdMasuk.Parameters.AddWithValue("@awal", bAwal.ToString("yyyy-MM-dd"))
                    cmdMasuk.Parameters.AddWithValue("@akhir", bAkhir.ToString("yyyy-MM-dd"))
                    pemasukan(i) = CInt(Math.Round(Convert.ToDecimal(cmdMasuk.ExecuteScalar()) / 1000D))
                End Using

                Dim sqlKeluar As String = "
                    SELECT COALESCE(SUM(total), 0)
                    FROM expense
                    WHERE expense_date BETWEEN @awal AND @akhir"
                Using cmdKeluar As New MySqlCommand(sqlKeluar, conn)
                    cmdKeluar.Parameters.AddWithValue("@awal", bAwal.ToString("yyyy-MM-dd"))
                    cmdKeluar.Parameters.AddWithValue("@akhir", bAkhir.ToString("yyyy-MM-dd"))
                    pengeluaran(i) = CInt(Math.Round(Convert.ToDecimal(cmdKeluar.ExecuteScalar()) / 1000D))
                End Using
            Next

            ' 2. Hitung Status Pesanan & Pelanggan Unik
            Dim sqlStatus As String = "
                SELECT
                    COALESCE(SUM(CASE WHEN status IN ('proses', 'selesai') THEN 1 ELSE 0 END), 0) AS jml_proses,
                    COALESCE(SUM(CASE WHEN status = 'diambil' THEN 1 ELSE 0 END), 0) AS jml_diambil,
                    COUNT(DISTINCT CASE WHEN status <> 'batal' THEN id_cust END) AS jml_pelanggan
                FROM transaksi
                WHERE DATE(tanggal_trx) BETWEEN @awal AND @akhir"

            Using cmdStatus As New MySqlCommand(sqlStatus, conn)
                cmdStatus.Parameters.AddWithValue("@awal", tglMulaiGlobal.ToString("yyyy-MM-dd"))
                cmdStatus.Parameters.AddWithValue("@akhir", tglAkhirGlobal.ToString("yyyy-MM-dd"))
                Using rd As MySqlDataReader = cmdStatus.ExecuteReader()
                    If rd.Read() Then
                        hasil.JumlahDalamProses = Convert.ToInt32(rd("jml_proses"))
                        hasil.JumlahDiambil = Convert.ToInt32(rd("jml_diambil"))
                        hasil.TotalPelangganUnik = Convert.ToInt32(rd("jml_pelanggan"))
                    End If
                End Using
            End Using
        End Using

        hasil.LabelSumbuX = labels
        hasil.DataPemasukanRibu = pemasukan
        hasil.DataPengeluaranRibu = pengeluaran
        hasil.KeteranganPelanggan = $"Pelanggan pada periode ini: {hasil.TotalPelangganUnik} orang"

        Return hasil
    End Function

    Public Function AmbilPesananTerdekat() As List(Of PesananTerdekatModel)
        Dim daftar As New List(Of PesananTerdekatModel)()

        Dim sql As String = "
            SELECT
                t.no_nota,
                c.nama AS nama_pelanggan,
                CONCAT(
                    l.nama_layanan,
                    IF(t.is_express = 1, ' (Express)', ''),
                    ', ',
                    TRIM(TRAILING '.' FROM TRIM(TRAILING '0' FROM CAST(t.qty AS CHAR))),
                    ' ',
                    l.unit
                ) AS ringkasan_layanan,
                COALESCE(t.tanggal_estimasi_selesai, t.tanggal_trx) AS estimasi_selesai,
                t.total_harga,
                t.status
            FROM transaksi t
            JOIN customers c ON t.id_cust = c.id_cust
            JOIN layanan l ON t.id_layanan = l.id_layanan
            WHERE t.status IN ('proses', 'selesai')
            ORDER BY COALESCE(t.tanggal_estimasi_selesai, t.tanggal_trx) ASC
            LIMIT 5"

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        Dim rawStatus As String = rd("status").ToString()
                        Dim labelStatus As String = If(rawStatus = "selesai", "Siap diambil", "Dalam proses")

                        daftar.Add(New PesananTerdekatModel With {
                            .KodeTransaksi = rd("no_nota").ToString(),
                            .NamaPelanggan = rd("nama_pelanggan").ToString(),
                            .RingkasanLayanan = rd("ringkasan_layanan").ToString(),
                            .EstimasiSelesai = Convert.ToDateTime(rd("estimasi_selesai")),
                            .TotalHarga = Convert.ToDecimal(rd("total_harga")),
                            .Status = labelStatus
                        })
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

    Public Function AmbilStokMenipis() As List(Of StokMenipisModel)
        Dim daftar As New List(Of StokMenipisModel)()

        Dim sql As String = "
            SELECT
                nama_barang,
                qty,
                min_stok,
                GREATEST(qty, min_stok * 2, 1) AS kapasitas_visual,
                satuan
            FROM stok
            WHERE is_active = 1
              AND qty <= min_stok
            ORDER BY (qty / GREATEST(min_stok, 1)) ASC
            LIMIT 3"

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        daftar.Add(New StokMenipisModel With {
                            .NamaBahan = rd("nama_barang").ToString(),
                            .StokSekarang = Convert.ToDouble(rd("qty")),
                            .StokMaksimal = Convert.ToDouble(rd("kapasitas_visual")),
                            .Satuan = rd("satuan").ToString()
                        })
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

    Public Function AmbilSemuaTransaksi() As List(Of transaksimodel.transaksimdl)
        Dim daftar As New List(Of transaksimodel.transaksimdl)()

        ' status_pembayaran diambil dari tabel pembayaran (bukan kolom tabel transaksi)
        Dim sql As String = "
            SELECT
                t.id_transaksi,
                t.no_nota,
                t.tanggal_trx,
                COALESCE(t.tanggal_estimasi_selesai, t.tanggal_trx) AS estimasi_selesai,
                c.nama AS nama_pelanggan,
                l.nama_layanan,
                t.qty,
                l.unit,
                t.is_express,
                t.total_harga,
                COALESCE(vp.total_bayar, 0) AS total_bayar,
                COALESCE(vp.sisa_bayar, t.total_harga) AS sisa_bayar,
                t.status,
                COALESCE(pb_latest.status_pembayaran, 'belum_lunas') AS status_pembayaran,
                COALESCE(u.nama_lengkap, '-') AS nama_kasir,
                COALESCE(t.catatan, '') AS catatan
            FROM transaksi t
            JOIN customers c ON t.id_cust = c.id_cust
            JOIN layanan l ON t.id_layanan = l.id_layanan
            LEFT JOIN users u ON t.id_user = u.id_user
            LEFT JOIN v_transaksi_pembayaran vp ON t.id_transaksi = vp.id_transaksi
            LEFT JOIN (
                SELECT p1.id_transaksi, p1.status_pembayaran
                FROM pembayaran p1
                INNER JOIN (
                    SELECT id_transaksi, MAX(id_pembayaran) AS max_id
                    FROM pembayaran
                    GROUP BY id_transaksi
                ) p2 ON p1.id_transaksi = p2.id_transaksi AND p1.id_pembayaran = p2.max_id
            ) pb_latest ON t.id_transaksi = pb_latest.id_transaksi
            ORDER BY t.tanggal_trx DESC, t.id_transaksi DESC"

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        daftar.Add(New transaksimodel.transaksimdl With {
                            .Id_transaksi = Convert.ToInt32(rd("id_transaksi")),
                            .No_Nota = rd("no_nota").ToString(),
                            .Tanggal_trx = Convert.ToDateTime(rd("tanggal_trx")),
                            .Tanggal_estimasi_selesai = Convert.ToDateTime(rd("estimasi_selesai")),
                            .Cust = rd("nama_pelanggan").ToString(),
                            .Layanan = rd("nama_layanan").ToString(),
                            .Qty = Convert.ToDecimal(rd("qty")),
                            .Unit_layanan = rd("unit").ToString(),
                            .Is_expres = Convert.ToInt32(rd("is_express")) = 1,
                            .Total_Harga = Convert.ToDecimal(rd("total_harga")),
                            .Total_bayar = Convert.ToDecimal(rd("total_bayar")),
                            .Sisa_bayar = Convert.ToDecimal(rd("sisa_bayar")),
                            .Status = rd("status").ToString(),
                            .Status_pembayaran = rd("status_pembayaran").ToString(),
                            .User = rd("nama_kasir").ToString(),
                            .Catatan = rd("catatan").ToString()
                        })
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

End Module