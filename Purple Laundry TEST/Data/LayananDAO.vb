Imports MySql.Data.MySqlClient

Public NotInheritable Class LayananDAO


    Private Sub New()
    End Sub
    Public Shared Function GetKoneksi() As MySqlConnection
        Return New MySqlConnection("server=localhost;user id=root;password=;database=laundry;")
    End Function
    Public Shared Function AmbilRingkasan() As LayananModel.LayananRingkasanModel
        Dim hasil As New LayananModel.LayananRingkasanModel()

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String =
                "SELECT " &
                "  COALESCE(SUM(CASE WHEN is_active = 1 THEN 1 ELSE 0 END), 0) AS layanan_aktif, " &
                "  COALESCE(SUM(CASE WHEN is_active = 0 THEN 1 ELSE 0 END), 0) AS layanan_nonaktif, " &
                "  COALESCE(SUM(CASE WHEN is_express = 1 THEN 1 ELSE 0 END), 0) AS layanan_express " &
                "FROM layanan"

            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    If rd.Read() Then
                        hasil.LayananAktif = Convert.ToInt32(rd("layanan_aktif"))
                        hasil.LayananNonaktif = Convert.ToInt32(rd("layanan_nonaktif"))
                        hasil.LayananExpress = Convert.ToInt32(rd("layanan_express"))
                    End If
                End Using
            End Using
        End Using

        Return hasil
    End Function

    Public Shared Function AmbilSemuaLayanan() As List(Of LayananModel.LayananItemModel)
        Dim daftar As New List(Of LayananModel.LayananItemModel)()

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String =
                "SELECT id_layanan, nama_layanan, unit, harga, is_express, harga_express, " &
                "       estimasi_hari, estimasi_express_hari, is_active " &
                "FROM layanan " &
                "ORDER BY id_layanan ASC"

            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        Dim item As New LayananModel.LayananItemModel With {
                            .IdLayanan = Convert.ToInt32(rd("id_layanan")),
                            .NamaLayanan = Convert.ToString(rd("nama_layanan")),
                            .Unit = Convert.ToString(rd("unit")),
                            .Harga = Convert.ToDecimal(rd("harga")),
                            .IsExpress = Convert.ToInt32(rd("is_express")) = 1,
                            .HargaExpress = If(IsDBNull(rd("harga_express")), CType(Nothing, Decimal?), Convert.ToDecimal(rd("harga_express"))),
                            .EstimasiHari = Convert.ToInt32(rd("estimasi_hari")),
                            .EstimasiExpressHari = If(IsDBNull(rd("estimasi_express_hari")), CType(Nothing, Integer?), Convert.ToInt32(rd("estimasi_express_hari"))),
                            .IsActive = Convert.ToInt32(rd("is_active")) = 1
                        }
                        daftar.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

    Public Shared Function TambahLayanan(item As LayananModel.LayananItemModel) As Boolean
        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String =
                "INSERT INTO layanan (nama_layanan, unit, harga, is_express, harga_express, estimasi_hari, estimasi_express_hari, is_active) " &
                "VALUES (@nama_layanan, @unit, @harga, @is_express, @harga_express, @estimasi_hari, @estimasi_express_hari, @is_active)"

            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@nama_layanan", item.NamaLayanan.Trim())
                cmd.Parameters.AddWithValue("@unit", item.Unit.Trim())
                cmd.Parameters.AddWithValue("@harga", item.Harga)
                cmd.Parameters.AddWithValue("@is_express", If(item.IsExpress, 1, 0))
                cmd.Parameters.AddWithValue("@harga_express", If(item.IsExpress AndAlso item.HargaExpress.HasValue, CObj(item.HargaExpress.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@estimasi_hari", item.EstimasiHari)
                cmd.Parameters.AddWithValue("@estimasi_express_hari", If(item.IsExpress AndAlso item.EstimasiExpressHari.HasValue, CObj(item.EstimasiExpressHari.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@is_active", If(item.IsActive, 1, 0))
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Public Shared Function UbahLayanan(item As LayananModel.LayananItemModel) As Boolean
        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String =
                "UPDATE layanan SET " &
                "  nama_layanan = @nama_layanan, " &
                "  unit = @unit, " &
                "  harga = @harga, " &
                "  is_express = @is_express, " &
                "  harga_express = @harga_express, " &
                "  estimasi_hari = @estimasi_hari, " &
                "  estimasi_express_hari = @estimasi_express_hari, " &
                "  is_active = @is_active " &
                "WHERE id_layanan = @id_layanan"

            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id_layanan", item.IdLayanan)
                cmd.Parameters.AddWithValue("@nama_layanan", item.NamaLayanan.Trim())
                cmd.Parameters.AddWithValue("@unit", item.Unit.Trim())
                cmd.Parameters.AddWithValue("@harga", item.Harga)
                cmd.Parameters.AddWithValue("@is_express", If(item.IsExpress, 1, 0))
                cmd.Parameters.AddWithValue("@harga_express", If(item.IsExpress AndAlso item.HargaExpress.HasValue, CObj(item.HargaExpress.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@estimasi_hari", item.EstimasiHari)
                cmd.Parameters.AddWithValue("@estimasi_express_hari", If(item.IsExpress AndAlso item.EstimasiExpressHari.HasValue, CObj(item.EstimasiExpressHari.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@is_active", If(item.IsActive, 1, 0))
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Public Shared Function UbahStatusAktif(idLayanan As Integer, aktifBaru As Boolean) As Boolean
        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String = "UPDATE layanan SET is_active = @is_active WHERE id_layanan = @id_layanan"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id_layanan", idLayanan)
                cmd.Parameters.AddWithValue("@is_active", If(aktifBaru, 1, 0))
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function
    Public Shared Function PerbaruiLayanan(item As LayananModel.LayananItemModel) As Boolean
        If item Is Nothing OrElse item.IdLayanan <= 0 Then
            Throw New ArgumentException("ID layanan tidak valid untuk diperbarui.", NameOf(item))
        End If

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String =
                "UPDATE layanan SET " &
                "  nama_layanan = @nama_layanan, " &
                "  unit = @unit, " &
                "  harga = @harga, " &
                "  is_express = @is_express, " &
                "  harga_express = @harga_express, " &
                "  estimasi_hari = @estimasi_hari, " &
                "  estimasi_express_hari = @estimasi_express_hari, " &
                "  is_active = @is_active " &
                "WHERE id_layanan = @id_layanan"

            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.Add("@id_layanan", MySqlDbType.Int32).Value = item.IdLayanan
                cmd.Parameters.Add("@nama_layanan", MySqlDbType.VarChar).Value = item.NamaLayanan.Trim()
                cmd.Parameters.Add("@unit", MySqlDbType.VarChar).Value = item.Unit.Trim()
                cmd.Parameters.Add("@harga", MySqlDbType.Decimal).Value = item.Harga
                cmd.Parameters.Add("@is_express", MySqlDbType.Int32).Value = If(item.IsExpress, 1, 0)
                cmd.Parameters.Add("@harga_express", MySqlDbType.Decimal).Value =
                    If(item.IsExpress AndAlso item.HargaExpress.HasValue, CObj(item.HargaExpress.Value), DBNull.Value)
                cmd.Parameters.Add("@estimasi_hari", MySqlDbType.Int32).Value = item.EstimasiHari
                cmd.Parameters.Add("@estimasi_express_hari", MySqlDbType.Int32).Value =
                    If(item.IsExpress AndAlso item.EstimasiExpressHari.HasValue, CObj(item.EstimasiExpressHari.Value), DBNull.Value)
                cmd.Parameters.Add("@is_active", MySqlDbType.Int32).Value = If(item.IsActive, 1, 0)

                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function
    Public Shared Function AmbilDaftarStokAktif() As List(Of LayananModel.LayananBahanItemModel)
        Dim hasil As New List(Of LayananModel.LayananBahanItemModel)()

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String =
                "SELECT id_stok, nama_barang, satuan " &
                "FROM stok " &
                "WHERE is_active = 1 " &
                "ORDER BY nama_barang ASC"

            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        hasil.Add(New LayananModel.LayananBahanItemModel With {
                            .IdStok = Convert.ToInt32(rd("id_stok")),
                            .NamaBarang = Convert.ToString(rd("nama_barang")),
                            .Satuan = Convert.ToString(rd("satuan")),
                            .QtyPerUnit = 0D
                        })
                    End While
                End Using
            End Using
        End Using

        Return hasil
    End Function

    Public Shared Function AmbilBahanByLayanan(idLayanan As Integer) As List(Of LayananModel.LayananBahanItemModel)
        Dim hasil As New List(Of LayananModel.LayananBahanItemModel)()

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String =
                "SELECT ls.id_stok, s.nama_barang, s.satuan, ls.qty_per_unit " &
                "FROM layanan_stok ls " &
                "INNER JOIN stok s ON s.id_stok = ls.id_stok " &
                "WHERE ls.id_layanan = @id_layanan " &
                "ORDER BY ls.id_layanan_stok ASC"

            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.Add("@id_layanan", MySqlDbType.Int32).Value = idLayanan
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        hasil.Add(New LayananModel.LayananBahanItemModel With {
                            .IdStok = Convert.ToInt32(rd("id_stok")),
                            .NamaBarang = Convert.ToString(rd("nama_barang")),
                            .Satuan = Convert.ToString(rd("satuan")),
                            .QtyPerUnit = Convert.ToDecimal(rd("qty_per_unit"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return hasil
    End Function

    Public Shared Sub SimpanBahanLayanan(idLayanan As Integer, daftarBahan As List(Of LayananModel.LayananBahanItemModel))
        If idLayanan <= 0 Then Return

        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()
            Using tx As MySqlTransaction = conn.BeginTransaction()
                Try
                    Using cmdDel As New MySqlCommand("DELETE FROM layanan_stok WHERE id_layanan = @id_layanan", conn, tx)
                        cmdDel.Parameters.Add("@id_layanan", MySqlDbType.Int32).Value = idLayanan
                        cmdDel.ExecuteNonQuery()
                    End Using

                    If daftarBahan IsNot Nothing AndAlso daftarBahan.Count > 0 Then
                        Dim sqlIns As String =
                            "INSERT INTO layanan_stok (id_layanan, id_stok, qty_per_unit) " &
                            "VALUES (@id_layanan, @id_stok, @qty_per_unit)"

                        For Each b In daftarBahan
                            Using cmdIns As New MySqlCommand(sqlIns, conn, tx)
                                cmdIns.Parameters.Add("@id_layanan", MySqlDbType.Int32).Value = idLayanan
                                cmdIns.Parameters.Add("@id_stok", MySqlDbType.Int32).Value = b.IdStok
                                cmdIns.Parameters.Add("@qty_per_unit", MySqlDbType.Decimal).Value = b.QtyPerUnit
                                cmdIns.ExecuteNonQuery()
                            End Using
                        Next
                    End If

                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub
    Public Shared Function AmbilIdLayananByNama(namaLayanan As String) As Integer
        Using conn As MySqlConnection = GetKoneksi()
            conn.Open()

            Dim sql As String = "SELECT id_layanan FROM layanan WHERE nama_layanan = @nama_layanan LIMIT 1"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.Add("@nama_layanan", MySqlDbType.VarChar).Value = namaLayanan.Trim()
                Dim hasil = cmd.ExecuteScalar()
                If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then
                    Return Convert.ToInt32(hasil)
                End If
            End Using
        End Using

        Return 0
    End Function
End Class