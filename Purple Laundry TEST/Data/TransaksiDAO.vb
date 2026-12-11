Imports MySql.Data.MySqlClient

Module TransaksiDAO

    Public Function getAlltransaksi() As List(Of transaksimdl)

        Dim daftarTransaksi As New List(Of transaksimdl)()

        Dim query As String = "SELECT t.id_transaksi, t.no_nota, c.nama AS nama_cust, " &
                              "l.nama_layanan, u.nama_lengkap AS nama_user, t.qty, t.harga_satuan, " &
                              "t.is_express, t.diskon, t.total_harga, t.tanggal_trx, " &
                              "COALESCE(t.tanggal_estimasi_selesai, t.tanggal_trx) AS tanggal_estimasi_selesai, " &
                              "t.status, COALESCE(pb_latest.status_pembayaran, 'belum_lunas') AS status_pembayaran " &
                              "FROM transaksi t " &
                              "LEFT JOIN pelanggan c ON t.id_pelanggan = c.id_pelanggan " &
                              "LEFT JOIN layanan l ON t.id_layanan = l.id_layanan " &
                              "LEFT JOIN pengguna u ON t.id_pengguna = u.id_pengguna " &
                              "LEFT JOIN (" &
                              "    SELECT p1.id_transaksi, p1.status_pembayaran " &
                              "    FROM pembayaran p1 " &
                              "    INNER JOIN (" &
                              "        SELECT id_transaksi, MAX(id_pembayaran) AS max_id " &
                              "        FROM pembayaran " &
                              "        GROUP BY id_transaksi" &
                              "    ) p2 ON p1.id_transaksi = p2.id_transaksi AND p1.id_pembayaran = p2.max_id" &
                              ") pb_latest ON t.id_transaksi = pb_latest.id_transaksi " &
                              "ORDER BY t.id_transaksi DESC"

        Using conn As MySqlConnection = getconn()
            conn.Open()
            Using cmd As New MySqlCommand(query, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim trx As New transaksimdl With {
                            .Id_transaksi = Convert.ToInt32(reader("id_transaksi")),
                            .No_Nota = reader("no_nota").ToString(),
                            .Cust = If(IsDBNull(reader("nama_cust")), "-", reader("nama_cust").ToString()),
                            .Layanan = If(IsDBNull(reader("nama_layanan")), "-", reader("nama_layanan").ToString()),
                            .User = If(IsDBNull(reader("nama_user")), "-", reader("nama_user").ToString()),
                            .Qty = Convert.ToDecimal(reader("qty")),
                            .Harga_satuan = Convert.ToDecimal(reader("harga_satuan")),
                            .Is_expres = Convert.ToBoolean(reader("is_express")),
                            .Diskon = Convert.ToDecimal(reader("diskon")),
                            .Total_Harga = Convert.ToDecimal(reader("total_harga")),
                            .Tanggal_trx = Convert.ToDateTime(reader("tanggal_trx")),
                            .Tanggal_estimasi_selesai = Convert.ToDateTime(reader("tanggal_estimasi_selesai")),
                            .Status = reader("status").ToString(),
                            .Status_pembayaran = reader("status_pembayaran").ToString()
                        }
                        daftarTransaksi.Add(trx)
                    End While
                End Using
            End Using
        End Using

        Return daftarTransaksi
    End Function

End Module