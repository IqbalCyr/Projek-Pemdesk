Imports System.Configuration
Imports MySql.Data.MySqlClient

Public Class PelangganDAO

    ' Sesuaikan connection string dengan konfigurasi project Anda (App.config atau helper koneksi)
    Private Shared ReadOnly ConnectionString As String =
        If(ConfigurationManager.ConnectionStrings("LaundryConn") IsNot Nothing,
           ConfigurationManager.ConnectionStrings("LaundryConn").ConnectionString,
           "Server=127.0.0.1;Port=3306;Database=laundry;Uid=root;Pwd=;")

    Private Sub New()
    End Sub

    Public Shared Function AmbilRingkasan() As PelangganRingkasanModel
        Dim hasil As New PelangganRingkasanModel()

        Dim sql As String = "
            SELECT
                (SELECT COUNT(*) FROM customers) AS total_pelanggan,
                (SELECT COUNT(*) FROM customers WHERE created_at >= DATE_SUB(NOW(), INTERVAL 7 DAY)) AS pelanggan_baru_7_hari,
                (SELECT COUNT(DISTINCT id_cust) FROM transaksi WHERE status <> 'batal' AND tanggal_trx >= DATE_SUB(NOW(), INTERVAL 30 DAY)) AS pelanggan_aktif_30_hari,
                (
                    SELECT COALESCE(
                        COUNT(*) / NULLIF((SELECT COUNT(*) FROM customers WHERE is_active = 1), 0),
                        0
                    )
                    FROM transaksi
                    WHERE status <> 'batal'
                      AND tanggal_trx >= DATE_SUB(NOW(), INTERVAL 7 DAY)
                ) AS rata_rata_order_7_hari;"

        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        hasil.TotalPelanggan = If(reader.IsDBNull(0), 0, Convert.ToInt32(reader(0)))
                        hasil.PelangganBaru7Hari = If(reader.IsDBNull(1), 0, Convert.ToInt32(reader(1)))
                        hasil.PelangganAktif30Hari = If(reader.IsDBNull(2), 0, Convert.ToInt32(reader(2)))
                        hasil.RataRataOrder7Hari = If(reader.IsDBNull(3), 0.0, Convert.ToDouble(reader(3)))
                    End If
                End Using
            End Using
        End Using

        Return hasil
    End Function

    Public Shared Function AmbilSemuaPelanggan() As List(Of PelangganItemModel)
        Dim daftar As New List(Of PelangganItemModel)()

        Dim sql As String = "
            SELECT
                c.id_cust,
                c.nama,
                c.hp,
                COALESCE(c.alamat, '-') AS alamat,
                c.is_active,
                c.created_at,
                COUNT(t.id_transaksi) AS total_pesanan,
                MAX(t.tanggal_trx) AS terakhir_order
            FROM customers c
            LEFT JOIN transaksi t
                ON t.id_cust = c.id_cust
               AND t.status <> 'batal'
            GROUP BY
                c.id_cust,
                c.nama,
                c.hp,
                c.alamat,
                c.is_active,
                c.created_at
            ORDER BY
                COALESCE(MAX(t.tanggal_trx), c.created_at) DESC,
                c.id_cust DESC;"

        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    Dim idxId As Integer = reader.GetOrdinal("id_cust")
                    Dim idxNama As Integer = reader.GetOrdinal("nama")
                    Dim idxHp As Integer = reader.GetOrdinal("hp")
                    Dim idxAlamat As Integer = reader.GetOrdinal("alamat")
                    Dim idxActive As Integer = reader.GetOrdinal("is_active")
                    Dim idxCreated As Integer = reader.GetOrdinal("created_at")
                    Dim idxTotalOrder As Integer = reader.GetOrdinal("total_pesanan")
                    Dim idxLastOrder As Integer = reader.GetOrdinal("terakhir_order")

                    While reader.Read()
                        Dim totalOrder As Integer = If(reader.IsDBNull(idxTotalOrder), 0, Convert.ToInt32(reader(idxTotalOrder)))
                        Dim terakhirOrder As DateTime? = If(reader.IsDBNull(idxLastOrder), CType(Nothing, DateTime?), Convert.ToDateTime(reader(idxLastOrder)))
                        Dim createdAt As DateTime = If(reader.IsDBNull(idxCreated), DateTime.Now, Convert.ToDateTime(reader(idxCreated)))
                        Dim isActive As Boolean = Not reader.IsDBNull(idxActive) AndAlso Convert.ToInt32(reader(idxActive)) = 1

                        Dim item As New PelangganItemModel With {
                            .IdPelanggan = Convert.ToInt32(reader(idxId)),
                            .Nama = reader.GetString(idxNama),
                            .Telepon = reader.GetString(idxHp),
                            .Alamat = reader.GetString(idxAlamat),
                            .TotalPesanan = totalOrder,
                            .TerakhirOrder = terakhirOrder,
                            .IsActive = isActive,
                            .Status = TentukanStatusPelanggan(isActive, createdAt, terakhirOrder, totalOrder)
                        }

                        daftar.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

    Public Shared Function TambahPelanggan(nama As String, hp As String, alamat As String) As Boolean
        Dim sql As String = "
            INSERT INTO customers (nama, hp, alamat, is_active)
            VALUES (@nama, @hp, @alamat, 1);"

        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@nama", nama.Trim())
                cmd.Parameters.AddWithValue("@hp", hp.Trim())
                cmd.Parameters.AddWithValue("@alamat", If(String.IsNullOrWhiteSpace(alamat), CType(DBNull.Value, Object), alamat.Trim()))

                conn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Private Shared Function TentukanStatusPelanggan(
        isActive As Boolean,
        createdAt As DateTime,
        terakhirOrder As DateTime?,
        totalOrder As Integer
    ) As String
        If Not isActive Then
            Return "Tidak aktif"
        End If

        Dim referensiAktivitas As DateTime = If(terakhirOrder.HasValue, terakhirOrder.Value, createdAt)
        Dim hariSejakAktivitas As Double = (DateTime.Now - referensiAktivitas).TotalDays
        Dim hariSejakDaftar As Double = (DateTime.Now - createdAt).TotalDays

        If hariSejakDaftar <= 7 AndAlso totalOrder <= 2 Then
            Return "Baru"
        End If

        If hariSejakAktivitas <= 30 Then
            Return "Aktif"
        End If

        Return "Tidak aktif"
    End Function
    Public Shared Function TambahPelanggan(nama As String, telepon As String, alamat As String, catatan As String) As Boolean
        Using conn As New MySqlConnection(ConnectionString)
            conn.Open()
            Try


                Dim query As String =
                "INSERT INTO customers (nama, hp, alamat, is_active, created_at) " &
                "VALUES (@nama, @telepon, @alamat, 1, NOW())"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", nama.Trim())
                    cmd.Parameters.AddWithValue("@telepon", telepon.Trim())
                    cmd.Parameters.AddWithValue("@alamat", alamat.Trim())
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            Catch ex As Exception
                Dim detailPesan As String = ex.Message
                If ex.InnerException IsNot Nothing Then
                    detailPesan &= Environment.NewLine & ex.InnerException.Message
                End If
                MessageBox.Show($"Gagal menyimpan pelanggan: {detailPesan}", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
        Return Nothing
    End Function
    Public Shared Function UbahStatusAktif(idPelanggan As Integer, aktif As Boolean) As Boolean
        Dim sql As String = "UPDATE customers SET is_active = @aktif WHERE id_cust = @id;"
        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@aktif", If(aktif, 1, 0))
                cmd.Parameters.AddWithValue("@id", idPelanggan)
                conn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Public Shared Function UpdatePelanggan(idPelanggan As Integer, nama As String, hp As String, alamat As String, catatan As String) As Boolean
        Dim sql As String = "
            UPDATE customers
            SET nama = @nama,
                hp = @hp,
                alamat = @alamat
            WHERE id_cust = @id;"
        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@nama", nama.Trim())
                cmd.Parameters.AddWithValue("@hp", hp.Trim())
                cmd.Parameters.AddWithValue("@alamat", If(String.IsNullOrWhiteSpace(alamat), CType(DBNull.Value, Object), alamat.Trim()))
                cmd.Parameters.AddWithValue("@id", idPelanggan)
                conn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Public Shared Function AmbilRiwayatTransaksiPelanggan(idPelanggan As Integer) As DataTable
        Dim dt As New DataTable()
        Dim sql As String = "
            SELECT
                t.id_transaksi,
                t.no_nota,
                t.tanggal_trx,
                COALESCE(l.nama_layanan, '-') AS layanan,
                CONCAT(TRIM(TRAILING '0' FROM TRIM(TRAILING '.' FROM CAST(t.qty AS CHAR))), ' ', COALESCE(l.unit, '')) AS jumlah_ket,
                COALESCE(t.total_harga, 0) AS total_harga,
                COALESCE(t.status_pembayaran, 'belum_lunas') AS status_bayar,
                COALESCE(t.status, 'proses') AS status_order
            FROM transaksi t
            LEFT JOIN layanan l ON t.id_layanan = l.id_layanan
            WHERE t.id_cust = @id
            ORDER BY t.tanggal_trx DESC, t.id_transaksi DESC;"

        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idPelanggan)
                conn.Open()
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

End Class