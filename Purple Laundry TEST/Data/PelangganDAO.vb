Imports System.Configuration
Imports MySql.Data.MySqlClient

Public Class PelangganDAO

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
                (SELECT COUNT(*) FROM pelanggan) AS total_pelanggan,
                (SELECT COUNT(*) FROM pelanggan WHERE created_at >= DATE_SUB(NOW(), INTERVAL 7 DAY)) AS pelanggan_baru_7_hari,
                (SELECT COUNT(DISTINCT id_pelanggan) FROM transaksi WHERE status <> 'batal' AND tanggal_trx >= DATE_SUB(NOW(), INTERVAL 30 DAY)) AS pelanggan_aktif_30_hari,
                (
                    SELECT COALESCE(
                        COUNT(*) / NULLIF((SELECT COUNT(*) FROM pelanggan WHERE is_active = 1), 0),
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
                c.id_pelanggan,
                c.nama,
                c.hp,
                COALESCE(NULLIF(TRIM(c.alamat), ''), '-') AS alamat,
                c.is_active,
                c.created_at,
                COUNT(t.id_transaksi) AS total_pesanan,
                MAX(t.tanggal_trx) AS terakhir_order
            FROM pelanggan c
            LEFT JOIN transaksi t
                ON t.id_pelanggan = c.id_pelanggan
               AND t.status <> 'batal'
            GROUP BY
                c.id_pelanggan,
                c.nama,
                c.hp,
                c.alamat,
                c.is_active,
                c.created_at
            ORDER BY
                COALESCE(MAX(t.tanggal_trx), c.created_at) DESC,
                c.id_pelanggan DESC;"

        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    Dim idxId As Integer = reader.GetOrdinal("id_pelanggan")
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

    Public Shared Function TambahPelanggan(nama As String, hp As String, alamat As String, Optional catatan As String = Nothing) As Boolean
        Dim sql As String = "
            INSERT INTO pelanggan (nama, hp, alamat, is_active, created_at)
            VALUES (@nama, @hp, @alamat, 1, NOW());"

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

    Public Shared Function UbahStatusAktif(idPelanggan As Integer, aktif As Boolean) As Boolean
        Dim sql As String = "UPDATE pelanggan SET is_active = @aktif WHERE id_pelanggan = @id;"

        Using conn As New MySqlConnection(ConnectionString)
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@aktif", If(aktif, 1, 0))
                cmd.Parameters.AddWithValue("@id", idPelanggan)
                conn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Public Shared Function UpdatePelanggan(idPelanggan As Integer, nama As String, hp As String, alamat As String, Optional catatan As String = Nothing) As Boolean
        Dim sql As String = "
            UPDATE pelanggan
            SET nama = @nama,
                hp = @hp,
                alamat = @alamat
            WHERE id_pelanggan = @id;"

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
                COALESCE(v.total_bayar, 0) AS total_bayar,
                COALESCE(v.sisa_bayar, t.total_harga) AS sisa_bayar,
                CASE
                    WHEN COALESCE(v.sisa_bayar, t.total_harga) <= 0 AND COALESCE(t.total_harga, 0) > 0 THEN 'lunas'
                    WHEN COALESCE(v.total_bayar, 0) > 0 THEN 'cicilan'
                    ELSE 'belum_lunas'
                END AS status_bayar,
                COALESCE(t.status, 'proses') AS status_order
            FROM transaksi t
            LEFT JOIN layanan l
                ON t.id_layanan = l.id_layanan
            LEFT JOIN v_transaksi_pembayaran v
                ON v.id_transaksi = t.id_transaksi
            WHERE t.id_pelanggan = @id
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
