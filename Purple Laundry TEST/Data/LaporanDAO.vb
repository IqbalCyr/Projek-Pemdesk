Imports System.Globalization
Imports MySql.Data.MySqlClient

Public NotInheritable Class LaporanDAO

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")

    ' >>> SAMAKAN dengan cara PelangganDAO / StokDAO membuka koneksi di project kalian <<<
    Private Shared Function BuatKoneksi() As MySqlConnection
        Return New MySqlConnection("Server=127.0.0.1;Database=laundry;Uid=root;Pwd=;")
    End Function

    ' jenis: "Semua" | "Pemasukan" | "Pengeluaran"
    Public Shared Function AmbilLaporan(awal As Date, akhir As Date, jenis As String) _
        As List(Of LaporanModel.LaporanBaris)

        Dim hasil As New List(Of LaporanModel.LaporanBaris)()
        Dim dari As Date = awal.Date
        Dim sampai As Date = akhir.Date.AddDays(1)      ' batas atas eksklusif

        Using conn As MySqlConnection = BuatKoneksi()
            conn.Open()
            If jenis <> "Pengeluaran" Then hasil.AddRange(AmbilPemasukan(conn, dari, sampai))
            If jenis <> "Pemasukan" Then hasil.AddRange(AmbilPengeluaran(conn, dari, sampai))
        End Using

        Return hasil.OrderByDescending(Function(b) b.Tanggal) _
                    .ThenBy(Function(b) b.Transaksi) _
                    .ThenBy(Function(b) b.Urut) _
                    .ToList()
    End Function

    ' -------------------------------------------------------------------------
    ' PEMASUKAN: transaksi yang sudah selesai (status 'selesai' atau 'diambil').
    ' Tanggal pemasukan = tanggal_selesai; bila kosong -> tanggal_diambil -> tanggal_trx.
    ' -------------------------------------------------------------------------
    Private Shared Function AmbilPemasukan(conn As MySqlConnection, dari As Date, sampai As Date) _
        As List(Of LaporanModel.LaporanBaris)

        Const sql As String =
            "SELECT t.no_nota, " &
            "       COALESCE(t.tanggal_selesai, t.tanggal_diambil, t.tanggal_trx) AS tgl, " &
            "       l.nama_layanan, t.is_express, l.unit, t.qty, t.total_harga " &
            "FROM transaksi t " &
            "JOIN layanan l ON l.id_layanan = t.id_layanan " &
            "WHERE t.status IN ('selesai','diambil') " &
            "  AND COALESCE(t.tanggal_selesai, t.tanggal_diambil, t.tanggal_trx) >= @dari " &
            "  AND COALESCE(t.tanggal_selesai, t.tanggal_diambil, t.tanggal_trx) <  @sampai " &
            "ORDER BY tgl DESC, t.no_nota"

        Dim daftar As New List(Of LaporanModel.LaporanBaris)()
        Using cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@dari", dari)
            cmd.Parameters.AddWithValue("@sampai", sampai)
            Using rd As MySqlDataReader = cmd.ExecuteReader()
                While rd.Read()
                    Dim qty As Decimal = rd.GetDecimal("qty")
                    Dim nama As String = rd.GetString("nama_layanan")
                    If rd.GetBoolean("is_express") Then nama &= " (Express)"

                    daftar.Add(New LaporanModel.LaporanBaris With {
                        .Transaksi = rd.GetString("no_nota"),
                        .Tanggal = rd.GetDateTime("tgl"),
                        .Jenis = "Pemasukan",
                        .Item = nama,
                        .Jumlah = qty.ToString("0.##", CultureID) & " " & rd.GetString("unit"),
                        .Total = rd.GetDecimal("total_harga"),
                        .Urut = 0
                    })
                End While
            End Using
        End Using
        Return daftar
    End Function

    ' -------------------------------------------------------------------------
    ' PENGELUARAN: pembelian stok (tabel expense + expense_detail).
    ' LEFT JOIN supaya nota lama yang tidak punya rincian tetap ikut terhitung
    ' (angkanya sama dengan "Total pembelian" di halaman Stok Bahan).
    ' -------------------------------------------------------------------------
    Private Shared Function AmbilPengeluaran(conn As MySqlConnection, dari As Date, sampai As Date) _
        As List(Of LaporanModel.LaporanBaris)

        Const sql As String =
            "SELECT e.id_pengeluaran, e.tanggal_pengeluaran, e.catatan, e.total, " &
            "       s.nama_barang, s.satuan, d.qty, d.subtotal " &
            "FROM pengeluaran e " &
            "LEFT JOIN detail_pengeluaran d ON d.id_pengeluaran = e.id_pengeluaran " &
            "LEFT JOIN stok s ON s.id_stok = d.id_stok " &
            "WHERE e.tanggal_pengeluaran >= @dari AND e.tanggal_pengeluaran < @sampai " &
            "ORDER BY e.tanggal_pengeluaran DESC, e.id_pengeluaran, d.id_detail_pengeluaran"

        Dim daftar As New List(Of LaporanModel.LaporanBaris)()
        Dim idTerakhir As Integer = -1
        Dim urut As Integer = 0

        Using cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@dari", dari)
            cmd.Parameters.AddWithValue("@sampai", sampai)
            Using rd As MySqlDataReader = cmd.ExecuteReader()
                While rd.Read()
                    Dim idExp As Integer = Convert.ToInt32(rd("id_pengeluaran"))
                    Dim barisPertama As Boolean = (idExp <> idTerakhir)
                    If barisPertama Then
                        idTerakhir = idExp
                        urut = 0
                    Else
                        urut += 1
                    End If

                    Dim adaDetail As Boolean = Not IsDBNull(rd("nama_barang"))
                    Dim item As String
                    Dim jumlah As String = ""

                    If adaDetail Then
                        item = Convert.ToString(rd("nama_barang"))
                        jumlah = Convert.ToDecimal(rd("qty")).ToString("0.###", CultureID) & " " &
                                 Convert.ToString(rd("satuan"))
                    Else
                        Dim catatan As String = If(IsDBNull(rd("catatan")), "", Convert.ToString(rd("catatan")))
                        item = If(catatan = "", "Pembelian stok", "Pembelian stok (" & catatan & ")")
                    End If

                    daftar.Add(New LaporanModel.LaporanBaris With {
                        .Transaksi = "BELI-" & idExp.ToString("0000"),
                        .Tanggal = Convert.ToDateTime(rd("tanggal_pengeluaran")),
                        .Jenis = "Pengeluaran",
                        .Item = item,
                        .Jumlah = jumlah,
                        .Total = If(barisPertama, Convert.ToDecimal(rd("total")), CType(Nothing, Decimal?)),
                        .Urut = urut
                    })
                End While
            End Using
        End Using
        Return daftar
    End Function

    Public Shared Function HitungRingkasan(baris As IEnumerable(Of LaporanModel.LaporanBaris)) _
        As LaporanModel.LaporanRingkasan

        Return New LaporanModel.LaporanRingkasan With {
            .TotalPemasukan = baris.Where(Function(b) b.Jenis = "Pemasukan").Sum(Function(b) b.Total.GetValueOrDefault()),
            .TotalPengeluaran = baris.Where(Function(b) b.Jenis = "Pengeluaran").Sum(Function(b) b.Total.GetValueOrDefault())
        }
    End Function

End Class
