' ============================================================================
'  TrxRepository.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 4: BACA)
'  Isi : seluruh query baca. Akses tulis ada di unit berikutnya.
'  Butuh : TrxModels.vb, TrxHelper.vb, Module Koneksi (getconn).
'  Catatan desain (lihat HANDOFF.md):
'    - Tiap operasi memakai koneksi baru dalam Using (jebakan 2).
'    - Tanpa MsgBox; kegagalan dilempar sebagai exception ber-pesan jelas (B6).
'    - Semua masukan pengguna lewat parameter (jebakan 5).
'    - Angka bayar dari view v_transaksi_pembayaran (K12).
'    - Status WA diturunkan dari transaksi_wa (K16), JOIN lewat integer (B10).
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports MySql.Data.MySqlClient

Public Module TrxRepository

    ' nilai parameter filterOrder / filterBayar pada GetDaftar
    Public Const FilterSemua As String = "ALL"
    Public Const FilterBelumWa As String = "BELUM_WA"

    Private Const SqlSumberNota As String =
        " FROM transaksi t " &
        "LEFT JOIN pelanggan c ON c.id_pelanggan = t.id_pelanggan " &
        "LEFT JOIN layanan l ON l.id_layanan = t.id_layanan " &
        "LEFT JOIN pengguna u ON u.id_pengguna = t.id_pengguna " &
        "LEFT JOIN v_transaksi_pembayaran v ON v.id_transaksi = t.id_transaksi " &
        "LEFT JOIN (" &
        "SELECT id_transaksi, " &
        "SUM(CASE WHEN status_wa_lama = 'belum' AND tanggal_kirim IS NULL THEN 1 ELSE 0 END) AS jml_pending, " &
        "MAX(CASE WHEN status_wa_lama = 'terkirim' THEN tanggal_kirim END) AS kirim_akhir, " &
        "MAX(id_wa) AS id_wa_akhir " &
        "FROM transaksi_wa GROUP BY id_transaksi" &
        ") w ON w.id_transaksi = t.id_transaksi " &
        "LEFT JOIN transaksi_wa wa ON wa.id_wa = w.id_wa_akhir "

    Private Const SqlKolomNota As String =
        "SELECT t.id_transaksi, t.no_nota, t.id_pelanggan AS id_cust, t.id_layanan, t.id_pengguna AS id_user, t.qty, t.harga_satuan, " &
        "t.is_express, t.diskon, t.total_harga, t.tanggal_trx, t.tanggal_estimasi_selesai, " &
        "t.tanggal_selesai, t.tanggal_diambil, t.status, t.catatan, " &
        "c.nama AS nama_cust, c.hp AS hp_cust, l.nama_layanan, l.unit AS unit_layanan, " &
        "u.nama_lengkap AS nama_kasir, " &
        "v.total_bayar, v.sisa_bayar, v.kembalian, " &
        "w.jml_pending, w.kirim_akhir, wa.status_wa_lama AS status_wa_akhir"

    Private Const SqlKolomBayar As String =
        "SELECT p.id_transaksi, p.tanggal_bayar, p.jumlah, p.metode, u.nama_lengkap AS nama_kasir " &
        "FROM pembayaran p " &
        "LEFT JOIN pengguna u ON u.id_pengguna = p.id_pengguna "

    ' ------------------------------------------------------------------ Master data

    ''' <summary>Pelanggan aktif; nama atau HP mengandung kata kunci (kosong = semua).</summary>
    Public Function GetCustomers(keyword As String) As List(Of CustomerItem)
        Dim sql As String =
            "SELECT id_pelanggan AS id_cust, nama, hp, alamat, is_active FROM pelanggan " &
            "WHERE is_active = 1 " &
            "AND (@kata = '' OR LOCATE(@kata, nama) > 0 OR LOCATE(@kata, hp) > 0) " &
            "ORDER BY nama, id_pelanggan"
        Dim hasil As New List(Of CustomerItem)()

        Try
            Using conn As MySqlConnection = BukaKoneksi()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kata", Bersihkan(keyword))
                    Using r As MySqlDataReader = cmd.ExecuteReader()
                        While r.Read()
                            hasil.Add(New CustomerItem With {
                                .IdCust = AmbilInt(r, "id_cust"),
                                .Nama = AmbilTeks(r, "nama"),
                                .Hp = AmbilTeks(r, "hp"),
                                .Alamat = AmbilTeks(r, "alamat"),
                                .IsActive = AmbilInt(r, "is_active") <> 0})
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            Throw GagalMuat("data pelanggan", ex)
        End Try

        Return hasil
    End Function

    ''' <summary>Layanan aktif, urut id_layanan.</summary>
    Public Function GetLayananAktif() As List(Of LayananItem)
        ' "+ 0" memastikan tinyint dibaca sebagai angka, bukan Boolean.
        Dim sql As String =
            "SELECT id_layanan, nama_layanan, unit, harga, is_express + 0 AS is_express, harga_express, " &
            "estimasi_hari + 0 AS estimasi_hari, estimasi_express_hari + 0 AS estimasi_express_hari " &
            "FROM layanan WHERE is_active = 1 ORDER BY id_layanan"
        Dim hasil As New List(Of LayananItem)()

        Try
            Using conn As MySqlConnection = BukaKoneksi()
                Using cmd As New MySqlCommand(sql, conn)
                    Using r As MySqlDataReader = cmd.ExecuteReader()
                        While r.Read()
                            Dim lay As New LayananItem With {
                                .IdLayanan = AmbilInt(r, "id_layanan"),
                                .NamaLayanan = AmbilTeks(r, "nama_layanan"),
                                .Unit = AmbilTeks(r, "unit"),
                                .Harga = AmbilDesimal(r, "harga"),
                                .IsExpress = AmbilInt(r, "is_express") <> 0,
                                .EstimasiHari = AmbilInt(r, "estimasi_hari")}
                            ' Diisi terpisah agar NULL tetap Nothing (bukan 0).
                            If Not AdalahNull(r, "harga_express") Then
                                lay.HargaExpress = AmbilDesimal(r, "harga_express")
                            End If
                            If Not AdalahNull(r, "estimasi_express_hari") Then
                                lay.EstimasiExpressHari = AmbilInt(r, "estimasi_express_hari")
                            End If
                            hasil.Add(lay)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            Throw GagalMuat("data layanan", ex)
        End Try

        Return hasil
    End Function

    ''' <summary>Resep bahan satu layanan beserta saldo stok saat ini (A13).</summary>
    Public Function GetResep(idLayanan As Integer) As List(Of BahanResep)
        Dim sql As String =
            "SELECT ls.id_stok, s.nama_barang, s.satuan, ls.qty_per_unit, s.qty AS stok_saat_ini " &
            "FROM layanan_stok ls " &
            "INNER JOIN stok s ON s.id_stok = ls.id_stok " &
            "WHERE ls.id_layanan = @idLayanan " &
            "ORDER BY ls.id_layanan_stok"
        Dim hasil As New List(Of BahanResep)()

        Try
            Using conn As MySqlConnection = BukaKoneksi()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@idLayanan", idLayanan)
                    Using r As MySqlDataReader = cmd.ExecuteReader()
                        While r.Read()
                            hasil.Add(New BahanResep With {
                                .IdStok = AmbilInt(r, "id_stok"),
                                .NamaBarang = AmbilTeks(r, "nama_barang"),
                                .Satuan = AmbilTeks(r, "satuan"),
                                .QtyPerUnit = AmbilDesimal(r, "qty_per_unit"),
                                .StokSaatIni = AmbilDesimal(r, "stok_saat_ini")})
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            Throw GagalMuat("resep bahan", ex)
        End Try

        Return hasil
    End Function

    ' ------------------------------------------------------------------ Nomor nota

    ''' <summary>Perkiraan nomor nota berikutnya; nomor final ditentukan saat simpan (K7).</summary>
    Public Function GenerateNoNotaPreview() As String
        Try
            Using conn As MySqlConnection = BukaKoneksi()
                Return BuatNoNota(conn, Nothing, DateTime.Now)
            End Using
        Catch ex As MySqlException
            Throw GagalMuat("nomor nota", ex)
        End Try
    End Function

    ''' <summary>
    ''' INV-yyyyMMdd-NNN berdasarkan nomor urut terbesar pada tanggal itu (K7).
    ''' Dipakai juga saat simpan, di dalam transaksi DB (trans boleh Nothing).
    ''' </summary>
    Friend Function BuatNoNota(conn As MySqlConnection, trans As MySqlTransaction, tanggal As DateTime) As String
        Dim awalan As String = "INV-" & tanggal.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & "-"
        Dim sql As String =
            "SELECT COALESCE(MAX(CAST(SUBSTRING(no_nota, @mulai) AS UNSIGNED)), 0) " &
            "FROM transaksi WHERE no_nota LIKE @pola"

        Using cmd As New MySqlCommand(sql, conn, trans)
            cmd.Parameters.AddWithValue("@mulai", awalan.Length + 1)
            cmd.Parameters.AddWithValue("@pola", awalan & "%")
            Dim terakhir As Long = Convert.ToInt64(cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
            Return awalan & (terakhir + 1L).ToString("000", CultureInfo.InvariantCulture)
        End Using
    End Function

    ' ------------------------------------------------------------------ Nota

    ''' <summary>Satu nota lengkap beserta riwayat bayar; Nothing bila tidak ditemukan.</summary>
    Public Function GetTransaksi(noNota As String) As TransaksiItem
        Dim sqlNota As String = SqlKolomNota & SqlSumberNota & "WHERE t.no_nota = @noNota"
        Dim sqlBayar As String = SqlKolomBayar &
            "WHERE p.id_transaksi = @idTransaksi " &
            "ORDER BY p.tanggal_bayar, p.id_pembayaran"
        Dim trx As TransaksiItem = Nothing

        Try
            Using conn As MySqlConnection = BukaKoneksi()
                Using cmd As New MySqlCommand(sqlNota, conn)
                    cmd.Parameters.AddWithValue("@noNota", Bersihkan(noNota))
                    Using r As MySqlDataReader = cmd.ExecuteReader()
                        If r.Read() Then trx = BacaNota(r)
                    End Using
                End Using

                If trx Is Nothing Then Return Nothing

                Using cmd As New MySqlCommand(sqlBayar, conn)
                    cmd.Parameters.AddWithValue("@idTransaksi", trx.IdTransaksi)
                    Using r As MySqlDataReader = cmd.ExecuteReader()
                        While r.Read()
                            trx.Pembayaran.Add(BacaPembayaran(r))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            Throw GagalMuat("nota " & noNota, ex)
        End Try

        Return trx
    End Function

    ''' <summary>
    ''' Daftar nota terbaru dulu, lengkap dengan riwayat bayar.
    ''' filterOrder: FilterSemua | FilterBelumWa | proses | selesai | diambil | batal.
    ''' filterBayar: FilterSemua | lunas | cicilan | belum_lunas.
    ''' keyword    : no. nota, nama, HP, atau nama layanan.
    ''' </summary>
    Public Function GetDaftar(filterOrder As String, filterBayar As String, keyword As String) As List(Of TransaksiItem)
        Dim order As String = If(String.IsNullOrEmpty(filterOrder), FilterSemua, filterOrder)
        Dim bayar As String = If(String.IsNullOrEmpty(filterBayar), FilterSemua, filterBayar)

        Dim syarat As String =
            "WHERE (@kata = '' OR LOCATE(@kata, t.no_nota) > 0 OR LOCATE(@kata, c.nama) > 0 " &
            "OR LOCATE(@kata, c.hp) > 0 OR LOCATE(@kata, l.nama_layanan) > 0) "

        Select Case order
            Case FilterSemua
                ' tanpa syarat tambahan
            Case FilterBelumWa
                syarat &= "AND t.status <> 'batal' AND w.jml_pending > 0 "
            Case TrxKonstanta.StatusProses, TrxKonstanta.StatusSelesai, TrxKonstanta.StatusDiambil, TrxKonstanta.StatusBatal
                syarat &= "AND t.status = @status "
            Case Else
                Throw New ArgumentException("Filter status order tidak dikenal: " & order, NameOf(filterOrder))
        End Select

        If bayar <> FilterSemua AndAlso bayar <> TrxKonstanta.BayarLunas AndAlso
           bayar <> TrxKonstanta.BayarCicilan AndAlso bayar <> TrxKonstanta.BayarBelum Then
            Throw New ArgumentException("Filter status bayar tidak dikenal: " & bayar, NameOf(filterBayar))
        End If

        Dim sqlNota As String = SqlKolomNota & SqlSumberNota & syarat &
            "ORDER BY t.tanggal_trx DESC, t.id_transaksi DESC"
        Dim sqlBayar As String = SqlKolomBayar &
            "WHERE p.id_transaksi IN (SELECT t.id_transaksi" & SqlSumberNota & syarat & ") " &
            "ORDER BY p.tanggal_bayar, p.id_pembayaran"

        Dim hasil As New List(Of TransaksiItem)()
        Dim perId As New Dictionary(Of Integer, TransaksiItem)()

        Try
            Using conn As MySqlConnection = BukaKoneksi()
                Using cmd As New MySqlCommand(sqlNota, conn)
                    IsiParameterDaftar(cmd, keyword, order)
                    Using r As MySqlDataReader = cmd.ExecuteReader()
                        While r.Read()
                            Dim trx As TransaksiItem = BacaNota(r)
                            ' Status bayar disaring di sini agar rumusnya hanya ada di TrxHelper.
                            If bayar = FilterSemua OrElse trx.StatusPembayaran = bayar Then
                                hasil.Add(trx)
                                perId(trx.IdTransaksi) = trx
                            End If
                        End While
                    End Using
                End Using

                If hasil.Count = 0 Then Return hasil

                Using cmd As New MySqlCommand(sqlBayar, conn)
                    IsiParameterDaftar(cmd, keyword, order)
                    Using r As MySqlDataReader = cmd.ExecuteReader()
                        While r.Read()
                            Dim pemilik As TransaksiItem = Nothing
                            If perId.TryGetValue(AmbilInt(r, "id_transaksi"), pemilik) Then
                                pemilik.Pembayaran.Add(BacaPembayaran(r))
                            End If
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            Throw GagalMuat("daftar nota", ex)
        End Try

        Return hasil
    End Function

    ''' <summary>Jumlah nota non-batal yang masih punya pesan WA pending (K16), untuk badge.</summary>
    Public Function CountBelumWa() As Integer
        Dim sql As String =
            "SELECT COUNT(DISTINCT t.id_transaksi) FROM transaksi t " &
            "INNER JOIN transaksi_wa w ON w.id_transaksi = t.id_transaksi " &
            "WHERE t.status <> 'batal' AND w.status_wa_lama = 'belum' AND w.tanggal_kirim IS NULL"

        Try
            Using conn As MySqlConnection = BukaKoneksi()
                Using cmd As New MySqlCommand(sql, conn)
                    Return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
                End Using
            End Using
        Catch ex As MySqlException
            Throw GagalMuat("jumlah antrean WA", ex)
        End Try
    End Function

    ' ------------------------------------------------------------------ Pembantu

    ''' <summary>Koneksi baru yang sudah terbuka. Pemanggil wajib membungkusnya dengan Using.</summary>
    Friend Function BukaKoneksi() As MySqlConnection
        Dim conn As MySqlConnection = getconn()
        If conn Is Nothing Then
            Throw New ApplicationException("Koneksi database tidak dapat dibuat. Periksa konfigurasi koneksi.")
        End If

        Try
            conn.Open()
        Catch ex As Exception
            conn.Dispose()
            Throw New ApplicationException(
                "Tidak dapat terhubung ke database laundry. Pastikan MySQL/MariaDB berjalan. (" & ex.Message & ")", ex)
        End Try

        Return conn
    End Function

    Private Function GagalMuat(apa As String, ex As Exception) As ApplicationException
        Return New ApplicationException("Gagal memuat " & apa & ": " & ex.Message, ex)
    End Function

    Private Sub IsiParameterDaftar(cmd As MySqlCommand, keyword As String, order As String)
        cmd.Parameters.AddWithValue("@kata", Bersihkan(keyword))
        cmd.Parameters.AddWithValue("@status", order)
    End Sub

    Private Function BacaNota(r As MySqlDataReader) As TransaksiItem
        Dim trx As New TransaksiItem With {
            .IdTransaksi = AmbilInt(r, "id_transaksi"),
            .NoNota = AmbilTeks(r, "no_nota"),
            .IdCust = AmbilInt(r, "id_cust"),
            .IdLayanan = AmbilInt(r, "id_layanan"),
            .IdUser = AmbilInt(r, "id_user"),
            .Qty = AmbilDesimal(r, "qty"),
            .HargaSatuan = AmbilDesimal(r, "harga_satuan"),
            .IsExpress = AmbilInt(r, "is_express") <> 0,
            .Diskon = AmbilDesimal(r, "diskon"),
            .TotalHarga = AmbilDesimal(r, "total_harga"),
            .TanggalTrx = Convert.ToDateTime(r("tanggal_trx")),
            .TanggalEstimasi = AmbilTanggal(r, "tanggal_estimasi_selesai"),
            .TanggalSelesai = AmbilTanggal(r, "tanggal_selesai"),
            .TanggalDiambil = AmbilTanggal(r, "tanggal_diambil"),
            .Status = AmbilTeks(r, "status"),
            .Catatan = AmbilTeks(r, "catatan"),
            .NamaCust = AmbilTeks(r, "nama_cust"),
            .HpCust = AmbilTeks(r, "hp_cust"),
            .NamaLayanan = AmbilTeks(r, "nama_layanan"),
            .UnitLayanan = AmbilTeks(r, "unit_layanan"),
            .NamaKasir = AmbilTeks(r, "nama_kasir"),
            .TotalBayar = AmbilDesimal(r, "total_bayar"),
            .Kembalian = AmbilDesimal(r, "kembalian"),
            .WaSentAt = AmbilTanggal(r, "kirim_akhir")}

        ' Nota tanpa baris di view dianggap belum dibayar sama sekali.
        If AdalahNull(r, "sisa_bayar") Then
            trx.SisaBayar = trx.TotalHarga
        Else
            trx.SisaBayar = AmbilDesimal(r, "sisa_bayar")
        End If
        trx.StatusPembayaran = TrxHelper.TentukanStatusBayar(trx.TotalHarga, trx.TotalBayar)

        ' K16: ada pending -> belum; selain itu ikuti baris WA terbaru.
        If AmbilInt(r, "jml_pending") > 0 Then
            trx.StatusWa = TrxKonstanta.WaBelum
        ElseIf AmbilTeks(r, "status_wa_akhir") = TrxKonstanta.WaTerkirim Then
            trx.StatusWa = TrxKonstanta.WaTerkirim
        Else
            trx.StatusWa = TrxKonstanta.WaTanpa
        End If

        Return trx
    End Function

    Private Function BacaPembayaran(r As MySqlDataReader) As PembayaranItem
        Return New PembayaranItem With {
            .TanggalBayar = Convert.ToDateTime(r("tanggal_bayar")),
            .Jumlah = AmbilDesimal(r, "jumlah"),
            .Metode = AmbilTeks(r, "metode"),
            .Kasir = AmbilTeks(r, "nama_kasir")}
    End Function

    Private Function Bersihkan(teks As String) As String
        If teks Is Nothing Then Return ""
        Return teks.Trim()
    End Function

    Private Function AdalahNull(r As MySqlDataReader, kolom As String) As Boolean
        Return r.IsDBNull(r.GetOrdinal(kolom))
    End Function

    Private Function AmbilTeks(r As MySqlDataReader, kolom As String) As String
        If AdalahNull(r, kolom) Then Return ""
        Return Convert.ToString(r(kolom))
    End Function

    Private Function AmbilInt(r As MySqlDataReader, kolom As String) As Integer
        If AdalahNull(r, kolom) Then Return 0
        Return Convert.ToInt32(r(kolom))
    End Function

    Private Function AmbilDesimal(r As MySqlDataReader, kolom As String) As Decimal
        If AdalahNull(r, kolom) Then Return 0D
        Return Convert.ToDecimal(r(kolom))
    End Function

    Private Function AmbilTanggal(r As MySqlDataReader, kolom As String) As DateTime?
        If AdalahNull(r, kolom) Then Return Nothing
        Return Convert.ToDateTime(r(kolom))
    End Function

End Module

''' <summary>
''' Uji baca terhadap database asli (tidak mengubah data). Panggil dari Immediate Window:
'''   ?TrxRepositoryUji.Jalankan()
''' </summary>
Friend Module TrxRepositoryUji
    Public Function Jalankan() As String
        Dim sb As New System.Text.StringBuilder()

        Try
            sb.AppendLine("Pelanggan aktif   : " & TrxRepository.GetCustomers("").Count)

            For Each lay As LayananItem In TrxRepository.GetLayananAktif()
                sb.AppendLine("Layanan " & lay.IdLayanan & "         : " & lay.NamaLayanan &
                              " | " & TrxHelper.FormatRupiah(lay.HargaEfektif(False)) &
                              " | express " & TrxHelper.FormatRupiah(lay.HargaEfektif(True)) &
                              " / " & lay.HariEfektif(True) & " hari" &
                              " | bahan " & TrxRepository.GetResep(lay.IdLayanan).Count)
            Next

            sb.AppendLine("Nota berikutnya   : " & TrxRepository.GenerateNoNotaPreview())

            Dim semua As List(Of TransaksiItem) = TrxRepository.GetDaftar(TrxRepository.FilterSemua, TrxRepository.FilterSemua, "")
            sb.AppendLine("Semua nota        : " & semua.Count)
            For Each status As String In New String() {"proses", "selesai", "diambil", "batal"}
                sb.AppendLine("  " & status & " : " &
                              TrxRepository.GetDaftar(status, TrxRepository.FilterSemua, "").Count)
            Next
            For Each bayar As String In New String() {"lunas", "cicilan", "belum_lunas"}
                sb.AppendLine("  " & bayar & " : " &
                              TrxRepository.GetDaftar(TrxRepository.FilterSemua, bayar, "").Count)
            Next
            sb.AppendLine("Antrean Belum WA  : " & TrxRepository.CountBelumWa() & " (daftar: " &
                          TrxRepository.GetDaftar(TrxRepository.FilterBelumWa, TrxRepository.FilterSemua, "").Count & ")")

            If semua.Count > 0 Then
                Dim t As TransaksiItem = TrxRepository.GetTransaksi(semua(0).NoNota)
                sb.AppendLine("Nota terbaru      : " & t.NoNota & " | " & t.NamaCust & " | " &
                              TrxHelper.FormatRupiah(t.TotalHarga) & " | " & t.StatusPembayaran &
                              " | WA " & t.StatusWa & " | bayar " & t.Pembayaran.Count & "x")
                sb.AppendLine()
                Dim pesan As String = TrxHelper.BuatPesanWa(t, Nothing, Nothing, TrxHelper.TipePesanUntuk(t.Status))
                sb.AppendLine(pesan.Replace(vbLf, Environment.NewLine))
            End If

            sb.AppendLine("SELESAI TANPA ERROR")
        Catch ex As Exception
            sb.AppendLine("ERROR: " & ex.Message)
        End Try

        Return sb.ToString()
    End Function
End Module