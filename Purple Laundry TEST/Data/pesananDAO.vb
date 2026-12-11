Imports MySql.Data.MySqlClient

Module pesananDAO
    Public Function cekpesanandb()
        Dim dtData = Nothing
        Dim query As String = "SELECT t.id_transaksi AS id_pesanan, pel.nama AS nama_pelanggan, u.nama_lengkap AS nama_kasir, t.qty AS berat, l.nama_layanan AS tipe_cucian, l.nama_layanan AS layanan, t.total_harga, t.tanggal_trx AS tanggal_masuk, t.tanggal_estimasi_selesai AS tanggal_selesai, t.Status FROM transaksi t JOIN pelanggan pel ON t.id_pelanggan = pel.id_pelanggan JOIN pengguna u ON t.id_pengguna = u.id_pengguna JOIN layanan l ON t.id_layanan = l.id_layanan"
        Try
            dtData = New DataTable()
            Using conn As MySqlConnection = getconn()
                Using cmd As New MySqlCommand(query, conn)
                    ' MySqlDataAdapter otomatis membuka dan menutup koneksi saat fungsi Fill dijalankan
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dtData)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat mengambil data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Mengembalikan tabel yang sudah berisi data
        Return dtData
    End Function
End Module
