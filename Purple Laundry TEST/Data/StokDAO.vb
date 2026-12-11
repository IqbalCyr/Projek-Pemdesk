Imports MySql.Data.MySqlClient

Public NotInheritable Class StokDAO

    Private Sub New()
    End Sub

    Public Shared Function AmbilSemuaBarangStok() As List(Of StokModel.BarangStokItem)
        Dim daftar As New List(Of StokModel.BarangStokItem)()

        Const sql As String =
            "SELECT s.id_stok, s.nama_barang, s.satuan, s.qty, s.min_stok, s.is_active, " &
            "       COALESCE(( " &
            "           SELECT ed.harga_satuan " &
            "           FROM detail_pengeluaran ed " &
            "           WHERE ed.id_stok = s.id_stok " &
            "           ORDER BY ed.id_detail_pengeluaran DESC " &
            "           LIMIT 1 " &
            "       ), 0) AS harga_beli_terakhir " &
            "FROM stok s " &
            "WHERE s.is_active = 1 " &
            "ORDER BY (s.qty < s.min_stok) DESC, s.nama_barang ASC;"

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        daftar.Add(New StokModel.BarangStokItem() With {
                            .IdStok = Convert.ToInt32(rdr("id_stok")),
                            .NamaBarang = Convert.ToString(rdr("nama_barang")),
                            .Satuan = Convert.ToString(rdr("satuan")),
                            .Qty = Convert.ToDecimal(rdr("qty")),
                            .MinStok = Convert.ToDecimal(rdr("min_stok")),
                            .IsActive = Convert.ToBoolean(rdr("is_active")),
                            .HargaBeliTerakhir = Convert.ToDecimal(rdr("harga_beli_terakhir"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

    Public Shared Function AmbilRingkasanExpenseBulan(tahun As Integer, bulan As Integer) As (Total As Decimal, JumlahTransaksi As Integer)
        Const sql As String =
            "SELECT COALESCE(SUM(total), 0) AS total_bulan, COUNT(*) AS jml_trx " &
            "FROM pengeluaran " &
            "WHERE YEAR(tanggal_pengeluaran) = @tahun AND MONTH(tanggal_pengeluaran) = @bulan;"

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@tahun", tahun)
                cmd.Parameters.AddWithValue("@bulan", bulan)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        Return (Convert.ToDecimal(rdr("total_bulan")), Convert.ToInt32(rdr("jml_trx")))
                    End If
                End Using
            End Using
        End Using

        Return (0D, 0)
    End Function

    Public Shared Function AmbilPemakaianPerLayanan() As List(Of StokModel.PemakaianLayananItem)
        Dim daftar As New List(Of StokModel.PemakaianLayananItem)()

        Const sql As String =
            "SELECT ls.id_stok, l.nama_layanan, l.unit, ls.qty_per_unit " &
            "FROM layanan_stok ls " &
            "INNER JOIN layanan l ON ls.id_layanan = l.id_layanan " &
            "WHERE l.is_active = 1 " &
            "ORDER BY l.nama_layanan ASC;"

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        daftar.Add(New StokModel.PemakaianLayananItem() With {
                            .IdStok = Convert.ToInt32(rdr("id_stok")),
                            .NamaLayanan = Convert.ToString(rdr("nama_layanan")),
                            .UnitLayanan = Convert.ToString(rdr("unit")),
                            .QtyPerUnit = Convert.ToDecimal(rdr("qty_per_unit"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

    Public Shared Function AmbilStokLog(Optional idStok As Integer? = Nothing, Optional batasBaris As Integer = 200) As List(Of StokModel.StokLogItem)
        Dim daftar As New List(Of StokModel.StokLogItem)()

        Dim sql As String =
            "SELECT l.id_log, l.id_stok, s.nama_barang, s.satuan, l.tipe, l.qty, " &
            "       l.id_transaksi, l.id_detail_pengeluaran, l.tanggal, COALESCE(l.keterangan, '') AS keterangan, " &
            "       COALESCE(u.nama_lengkap, 'Sistem') AS nama_user " &
            "FROM stok_log l " &
            "INNER JOIN stok s ON l.id_stok = s.id_stok " &
            "LEFT JOIN pengguna u ON l.id_pengguna = u.id_pengguna " &
            If(idStok.HasValue, "WHERE l.id_stok = @id_stok ", "") &
            "ORDER BY l.tanggal DESC, l.id_log DESC " &
            "LIMIT @limit;"

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                If idStok.HasValue Then cmd.Parameters.AddWithValue("@id_stok", idStok.Value)
                cmd.Parameters.AddWithValue("@limit", batasBaris)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        daftar.Add(New StokModel.StokLogItem() With {
                            .IdLog = Convert.ToInt32(rdr("id_log")),
                            .IdStok = Convert.ToInt32(rdr("id_stok")),
                            .NamaBarang = Convert.ToString(rdr("nama_barang")),
                            .Satuan = Convert.ToString(rdr("satuan")),
                            .Tipe = Convert.ToString(rdr("tipe")),
                            .Qty = Convert.ToDecimal(rdr("qty")),
                            .IdTransaksi = If(IsDBNull(rdr("id_transaksi")), CType(Nothing, Integer?), Convert.ToInt32(rdr("id_transaksi"))),
                             .IdExpenseDetail = If(IsDBNull(rdr("id_detail_pengeluaran")), CType(Nothing, Integer?), Convert.ToInt32(rdr("id_detail_pengeluaran"))),
                            .Tanggal = Convert.ToDateTime(rdr("tanggal")),
                            .Keterangan = Convert.ToString(rdr("keterangan")),
                            .NamaUser = Convert.ToString(rdr("nama_user"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return daftar
    End Function

    Public Shared Function SimpanMasterBahan(
        idStokEdit As Integer?,
        namaBarang As String,
        satuan As String,
        minStok As Decimal,
        saldoAwal As Decimal,
        idUser As Integer
    ) As Integer

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using trx As MySqlTransaction = conn.BeginTransaction()
                Try
                    If idStokEdit.HasValue Then
                        Const sqlUpdate As String =
                            "UPDATE stok " &
                            "SET nama_barang = @nama, satuan = @satuan, min_stok = @min_stok " &
                            "WHERE id_stok = @id_stok;"

                        Using cmdUpd As New MySqlCommand(sqlUpdate, conn, trx)
                            cmdUpd.Parameters.AddWithValue("@id_stok", idStokEdit.Value)
                            cmdUpd.Parameters.AddWithValue("@nama", namaBarang.Trim())
                            cmdUpd.Parameters.AddWithValue("@satuan", satuan.Trim())
                            cmdUpd.Parameters.AddWithValue("@min_stok", minStok)
                            cmdUpd.ExecuteNonQuery()
                        End Using

                        trx.Commit()
                        Return idStokEdit.Value
                    Else
                        Const sqlInsert As String =
                            "INSERT INTO stok (nama_barang, satuan, qty, min_stok, is_active) " &
                            "VALUES (@nama, @satuan, @qty_awal, @min_stok, 1); " &
                            "SELECT LAST_INSERT_ID();"

                        Dim idBaru As Integer
                        Using cmdIns As New MySqlCommand(sqlInsert, conn, trx)
                            cmdIns.Parameters.AddWithValue("@nama", namaBarang.Trim())
                            cmdIns.Parameters.AddWithValue("@satuan", satuan.Trim())
                            cmdIns.Parameters.AddWithValue("@qty_awal", saldoAwal)
                            cmdIns.Parameters.AddWithValue("@min_stok", minStok)
                            idBaru = Convert.ToInt32(cmdIns.ExecuteScalar())
                        End Using

                        If saldoAwal > 0D Then
                            Const sqlLogAwal As String =
                                 "INSERT INTO stok_log (id_stok, tipe, qty, id_transaksi, id_detail_pengeluaran, id_pengguna, tanggal, keterangan) " &
                                 "VALUES (@id_stok, 'masuk', @qty, NULL, NULL, @id_user, NOW(), 'Saldo awal master bahan');"
                            Using cmdLog As New MySqlCommand(sqlLogAwal, conn, trx)
                                cmdLog.Parameters.AddWithValue("@id_stok", idBaru)
                                cmdLog.Parameters.AddWithValue("@qty", saldoAwal)
                                cmdLog.Parameters.AddWithValue("@id_user", idUser)
                                cmdLog.ExecuteNonQuery()
                            End Using
                        End If

                        trx.Commit()
                        Return idBaru
                    End If
                Catch
                    trx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    Public Shared Function SimpanPembelianMultiItem(
        tanggalBeli As Date,
        catatanSupplier As String,
        idUser As Integer,
        items As List(Of StokModel.ItemPembelianInput)
    ) As Boolean

        Dim validItems = items.Where(Function(i) i.Qty > 0D).ToList()
        If validItems.Count = 0 Then Return False

        Dim grandTotal As Decimal = validItems.Sum(Function(i) i.Subtotal)
        Dim waktuLog As DateTime = If(tanggalBeli.Date = Date.Today,
                                      DateTime.Now,
                                      tanggalBeli.Date.Add(DateTime.Now.TimeOfDay))

        Const sqlInsertExpense As String =
            "INSERT INTO pengeluaran (tanggal_pengeluaran, total, catatan, id_pengguna) " &
            "VALUES (@expense_date, @total, @catatan, @id_user); " &
            "SELECT LAST_INSERT_ID();"

        Const sqlInsertDetail As String =
            "INSERT INTO detail_pengeluaran (id_pengeluaran, id_stok, qty, harga_satuan, subtotal) " &
            "VALUES (@id_expense, @id_stok, @qty, @harga_satuan, @subtotal); " &
            "SELECT LAST_INSERT_ID();"

        Const sqlUpdateStok As String =
            "UPDATE stok SET qty = qty + @qty WHERE id_stok = @id_stok;"

        Const sqlInsertLog As String =
            "INSERT INTO stok_log (id_stok, tipe, qty, id_transaksi, id_detail_pengeluaran, id_pengguna, tanggal, keterangan) " &
            "VALUES (@id_stok, 'masuk', @qty, NULL, @id_expense_detail, @id_user, @tanggal, @keterangan);"

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using trx As MySqlTransaction = conn.BeginTransaction()
                Try
                    Dim idExpense As Integer
                    Using cmdExp As New MySqlCommand(sqlInsertExpense, conn, trx)
                        cmdExp.Parameters.AddWithValue("@expense_date", tanggalBeli.Date)
                        cmdExp.Parameters.AddWithValue("@total", grandTotal)
                        cmdExp.Parameters.AddWithValue("@catatan", If(String.IsNullOrWhiteSpace(catatanSupplier), DBNull.Value, CObj(catatanSupplier.Trim())))
                        cmdExp.Parameters.AddWithValue("@id_user", idUser)
                        idExpense = Convert.ToInt32(cmdExp.ExecuteScalar())
                    End Using

                    For Each it In validItems
                        Dim idDetail As Integer
                        Using cmdDet As New MySqlCommand(sqlInsertDetail, conn, trx)
                            cmdDet.Parameters.AddWithValue("@id_expense", idExpense)
                            cmdDet.Parameters.AddWithValue("@id_stok", it.IdStok)
                            cmdDet.Parameters.AddWithValue("@qty", it.Qty)
                            cmdDet.Parameters.AddWithValue("@harga_satuan", it.HargaSatuan)
                            cmdDet.Parameters.AddWithValue("@subtotal", it.Subtotal)
                            idDetail = Convert.ToInt32(cmdDet.ExecuteScalar())
                        End Using

                        Using cmdStok As New MySqlCommand(sqlUpdateStok, conn, trx)
                            cmdStok.Parameters.AddWithValue("@id_stok", it.IdStok)
                            cmdStok.Parameters.AddWithValue("@qty", it.Qty)
                            cmdStok.ExecuteNonQuery()
                        End Using

                        Dim ketLog As String = If(String.IsNullOrWhiteSpace(catatanSupplier),
                                                 $"Pembelian {it.NamaBarang}",
                                                 $"Pembelian ({catatanSupplier.Trim()})")

                        Using cmdLog As New MySqlCommand(sqlInsertLog, conn, trx)
                            cmdLog.Parameters.AddWithValue("@id_stok", it.IdStok)
                            cmdLog.Parameters.AddWithValue("@qty", it.Qty)
                            cmdLog.Parameters.AddWithValue("@id_expense_detail", idDetail)
                            cmdLog.Parameters.AddWithValue("@id_user", idUser)
                            cmdLog.Parameters.AddWithValue("@tanggal", waktuLog)
                            cmdLog.Parameters.AddWithValue("@keterangan", ketLog)
                            cmdLog.ExecuteNonQuery()
                        End Using
                    Next

                    trx.Commit()
                    Return True
                Catch
                    trx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    Public Shared Function KoreksiSaldoStok(
        idStok As Integer,
        qtyFisikBaru As Decimal,
        keterangan As String,
        idUser As Integer
    ) As Decimal

        If idStok <= 0 Then Throw New ArgumentException("ID stok tidak valid.")
        If qtyFisikBaru < 0D Then Throw New ArgumentException("Saldo fisik tidak boleh kurang dari 0.")
        If String.IsNullOrWhiteSpace(keterangan) Then Throw New ArgumentException("Keterangan koreksi wajib diisi.")

        Dim qtyFisikBulat As Decimal = Math.Round(qtyFisikBaru, 3, MidpointRounding.AwayFromZero)

        Const sqlAmbilQty As String =
            "SELECT qty FROM stok WHERE id_stok = @id_stok AND is_active = 1 FOR UPDATE;"

        Const sqlUpdateStok As String =
            "UPDATE stok SET qty = @qty_baru WHERE id_stok = @id_stok;"

        Const sqlInsertLog As String =
            "INSERT INTO stok_log (id_stok, tipe, qty, id_transaksi, id_detail_pengeluaran, id_pengguna, tanggal, keterangan) " &
            "VALUES (@id_stok, 'koreksi', @selisih, NULL, NULL, @id_user, NOW(), @keterangan);"

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using trx As MySqlTransaction = conn.BeginTransaction()
                Try
                    Dim qtyLama As Decimal
                    Using cmdGet As New MySqlCommand(sqlAmbilQty, conn, trx)
                        cmdGet.Parameters.AddWithValue("@id_stok", idStok)
                        Dim res = cmdGet.ExecuteScalar()
                        If res Is Nothing OrElse IsDBNull(res) Then
                            Throw New InvalidOperationException("Bahan tidak ditemukan atau tidak aktif.")
                        End If
                        qtyLama = Convert.ToDecimal(res)
                    End Using

                    Dim selisih As Decimal = Math.Round(qtyFisikBulat - qtyLama, 3, MidpointRounding.AwayFromZero)
                    If selisih = 0D Then
                        trx.Rollback()
                        Return 0D
                    End If

                    Using cmdUpd As New MySqlCommand(sqlUpdateStok, conn, trx)
                        cmdUpd.Parameters.AddWithValue("@id_stok", idStok)
                        cmdUpd.Parameters.AddWithValue("@qty_baru", qtyFisikBulat)
                        cmdUpd.ExecuteNonQuery()
                    End Using

                    Using cmdLog As New MySqlCommand(sqlInsertLog, conn, trx)
                        cmdLog.Parameters.AddWithValue("@id_stok", idStok)
                        cmdLog.Parameters.AddWithValue("@selisih", selisih)
                        cmdLog.Parameters.AddWithValue("@id_user", idUser)
                        cmdLog.Parameters.AddWithValue("@keterangan", keterangan.Trim())
                        cmdLog.ExecuteNonQuery()
                    End Using

                    trx.Commit()
                    Return selisih
                Catch
                    trx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    Public Shared Function CatatPembelianStok(
        idStok As Integer,
        qtyBeli As Decimal,
        hargaSatuan As Decimal,
        tanggalTransaksi As DateTime,
        keterangan As String,
        idUser As Integer
    ) As Boolean

        If idStok <= 0 OrElse qtyBeli <= 0D OrElse hargaSatuan < 0D Then
            Throw New ArgumentException("Data pembelian stok tidak valid.")
        End If

        Dim subtotal As Decimal = Math.Round(qtyBeli * hargaSatuan, 2, MidpointRounding.AwayFromZero)
        Dim ketFinal As String = If(String.IsNullOrWhiteSpace(keterangan), "Pembelian stok bahan", keterangan.Trim())

        Const sqlExpense As String =
            "INSERT INTO pengeluaran (tanggal_pengeluaran, total, catatan, id_pengguna) " &
            "VALUES (@expense_date, @total, @catatan, @id_user); " &
            "SELECT LAST_INSERT_ID();"

        Const sqlDetail As String =
            "INSERT INTO detail_pengeluaran (id_pengeluaran, id_stok, qty, harga_satuan, subtotal) " &
            "VALUES (@id_expense, @id_stok, @qty, @harga_satuan, @subtotal); " &
            "SELECT LAST_INSERT_ID();"

        Const sqlStok As String =
            "UPDATE stok SET qty = qty + @qty WHERE id_stok = @id_stok AND is_active = 1;"

        Const sqlLog As String =
            "INSERT INTO stok_log (id_stok, tipe, qty, id_transaksi, id_detail_pengeluaran, id_pengguna, tanggal, keterangan) " &
            "VALUES (@id_stok, 'masuk', @qty, NULL, @id_expense_detail, @id_user, @tanggal, @keterangan);"

        Using conn As MySqlConnection = getconn()
            If conn.State <> ConnectionState.Open Then conn.Open()
            Using trx As MySqlTransaction = conn.BeginTransaction()
                Try
                    Dim idExpense As Integer
                    Using cmdExp As New MySqlCommand(sqlExpense, conn, trx)
                        cmdExp.Parameters.AddWithValue("@expense_date", tanggalTransaksi.Date)
                        cmdExp.Parameters.AddWithValue("@total", subtotal)
                        cmdExp.Parameters.AddWithValue("@catatan", ketFinal)
                        cmdExp.Parameters.AddWithValue("@id_user", idUser)
                        idExpense = Convert.ToInt32(cmdExp.ExecuteScalar())
                    End Using

                    Dim idDetail As Integer
                    Using cmdDet As New MySqlCommand(sqlDetail, conn, trx)
                        cmdDet.Parameters.AddWithValue("@id_expense", idExpense)
                        cmdDet.Parameters.AddWithValue("@id_stok", idStok)
                        cmdDet.Parameters.AddWithValue("@qty", qtyBeli)
                        cmdDet.Parameters.AddWithValue("@harga_satuan", hargaSatuan)
                        cmdDet.Parameters.AddWithValue("@subtotal", subtotal)
                        idDetail = Convert.ToInt32(cmdDet.ExecuteScalar())
                    End Using

                    Using cmdStok As New MySqlCommand(sqlStok, conn, trx)
                        cmdStok.Parameters.AddWithValue("@qty", qtyBeli)
                        cmdStok.Parameters.AddWithValue("@id_stok", idStok)
                        If cmdStok.ExecuteNonQuery() = 0 Then
                            Throw New InvalidOperationException("Bahan stok tidak ditemukan atau tidak aktif.")
                        End If
                    End Using

                    Using cmdLog As New MySqlCommand(sqlLog, conn, trx)
                        cmdLog.Parameters.AddWithValue("@id_stok", idStok)
                        cmdLog.Parameters.AddWithValue("@qty", qtyBeli)
                        cmdLog.Parameters.AddWithValue("@id_expense_detail", idDetail)
                        cmdLog.Parameters.AddWithValue("@id_user", idUser)
                        cmdLog.Parameters.AddWithValue("@tanggal", tanggalTransaksi)
                        cmdLog.Parameters.AddWithValue("@keterangan", ketFinal)
                        cmdLog.ExecuteNonQuery()
                    End Using

                    trx.Commit()
                    Return True
                Catch
                    trx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

End Class