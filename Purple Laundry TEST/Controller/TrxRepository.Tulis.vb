' ============================================================================
'  TrxRepository.Tulis.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 5)
'  Isi : seluruh akses TULIS: simpan nota, pembayaran, status, batal, WA,
'        tambah pelanggan.
'  Butuh : TrxModels.vb, TrxHelper.vb, TrxRepository.vb.
'  Catatan desain (lihat HANDOFF.md):
'    - Tiap operasi = satu DB transaction; gagal di mana pun -> rollback (K5).
'    - Baris nota / stok dikunci (FOR UPDATE) sebelum dihitung ulang.
'    - Tanpa MsgBox; pesan kesalahan dilempar sebagai ApplicationException.
'    - Harga diambil dari tabel layanan saat simpan, bukan dari form.
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports MySql.Data.MySqlClient

Public Module TrxRepositoryTulis

    Private Const KodeDuplikat As Integer = 1062
    Private Const KodeDeadlock As Integer = 1213
    Private Const MaksUlang As Integer = 3
    Private Const PanjangHpMaks As Integer = 20
    Private Const PanjangTeksMaks As Integer = 255
    Private Const AlamatBawaan As String = "Surabaya"

    ' Data nota yang dikunci selama satu operasi tulis.
    Private Class NotaTerkunci
        Public Property IdTransaksi As Integer
        Public Property IdCust As Integer
        Public Property IdLayanan As Integer
        Public Property Qty As Decimal
        Public Property TotalHarga As Decimal
        Public Property Status As String = ""
    End Class

    ' ------------------------------------------------------------------ Simpan nota

    ''' <summary>
    ''' Menyimpan nota baru beserta pembayaran, pemakaian stok, dan antrean WA.
    ''' Mengembalikan no_nota. Bila gagal melempar exception dan tidak ada data tersimpan.
    ''' </summary>
    Public Function SimpanTransaksi(input As TransaksiBaruInput) As String
        PeriksaInput(input)

        For percobaan As Integer = 0 To MaksUlang
            Try
                Dim noNota As String = ""
                DalamTransaksi(Sub(conn, trans)
                                   noNota = TulisNotaBaru(conn, trans, input)
                               End Sub)
                Return noNota
            Catch ex As MySqlException When (ex.Number = KodeDuplikat OrElse ex.Number = KodeDeadlock) AndAlso percobaan < MaksUlang
                ' Nomor nota dipakai terminal lain / deadlock: ulangi dari awal (K7).
            Catch ex As MySqlException
                Throw Gagal("menyimpan nota", ex)
            End Try
        Next

        Throw New ApplicationException("Gagal menyimpan nota. Silakan coba lagi.")
    End Function

    Private Sub PeriksaInput(input As TransaksiBaruInput)
        If input Is Nothing Then Throw New ArgumentNullException(NameOf(input))
        If input.IdCust <= 0 Then Throw New ApplicationException("Silakan pilih pelanggan terlebih dahulu!")
        If Math.Round(input.Qty, 2, MidpointRounding.AwayFromZero) <= 0D Then
            Throw New ApplicationException("Kuantitas order harus lebih dari 0!")
        End If
        If input.IdLayanan <= 0 Then Throw New ApplicationException("Layanan belum dipilih.")
        PeriksaKasir(input.IdUser)
        PeriksaMetode(input.Metode)
        If input.Diskon < 0D Then Throw New ApplicationException("Diskon tidak boleh negatif.")
        If input.NominalDiterima < 0D Then Throw New ApplicationException("Nominal uang diterima tidak boleh negatif.")
    End Sub

    Private Function TulisNotaBaru(conn As MySqlConnection, trans As MySqlTransaction,
                                   input As TransaksiBaruInput) As String
        Dim lay As LayananItem = AmbilLayanan(conn, trans, input.IdLayanan)
        Dim hp As String = AmbilHpPelangganAktif(conn, trans, input.IdCust)

        Dim qty As Decimal = Math.Round(input.Qty, 2, MidpointRounding.AwayFromZero)
        If lay.IsPcs AndAlso qty <> Math.Truncate(qty) Then
            Throw New ApplicationException("Kuantitas layanan pcs harus bilangan bulat.")
        End If

        Dim express As Boolean = input.IsExpress AndAlso lay.BisaExpress()
        Dim harga As Decimal = lay.HargaEfektif(express)
        Dim diskon As Decimal = Math.Round(input.Diskon, 0, MidpointRounding.AwayFromZero)
        If diskon > TrxHelper.HitungBiayaLayanan(qty, harga) Then
            Throw New ApplicationException("Diskon tidak boleh melebihi biaya layanan.")
        End If

        Dim total As Decimal = TrxHelper.HitungTotal(qty, harga, diskon)
        Dim nominal As Decimal = Math.Round(input.NominalDiterima, 0, MidpointRounding.AwayFromZero)
        If input.Metode <> TrxKonstanta.MetodeTunai AndAlso nominal > total Then
            Throw New ApplicationException("Pembayaran non-tunai tidak boleh melebihi total tagihan.")
        End If

        Dim sekarang As DateTime = WaktuSekarang()
        Dim estimasi As DateTime = TrxHelper.HitungEstimasi(sekarang, lay.HariEfektif(express))
        Dim noNota As String = TrxRepository.BuatNoNota(conn, trans, sekarang)
        Dim idTransaksi As Integer

        Dim sql As String =
            "INSERT INTO transaksi (no_nota, id_pelanggan, id_layanan, id_pengguna, qty, harga_satuan, is_express, " &
            "diskon, total_harga, tanggal_trx, tanggal_estimasi_selesai, status, catatan) " &
            "VALUES (@noNota, @idCust, @idLayanan, @idUser, @qty, @harga, @express, " &
            "@diskon, @total, @tanggal, @estimasi, @status, @catatan)"

        Using cmd As MySqlCommand = Perintah(conn, trans, sql,
                P("@noNota", noNota), P("@idCust", input.IdCust), P("@idLayanan", input.IdLayanan),
                P("@idUser", input.IdUser), P("@qty", qty), P("@harga", harga),
                P("@express", If(express, 1, 0)), P("@diskon", diskon), P("@total", total),
                P("@tanggal", sekarang), P("@estimasi", estimasi),
                P("@status", TrxKonstanta.StatusProses), P("@catatan", TeksAtauNull(input.Catatan)))
            cmd.ExecuteNonQuery()
            idTransaksi = Convert.ToInt32(cmd.LastInsertedId)
        End Using

        If nominal > 0D Then
            TulisPembayaran(conn, trans, idTransaksi, sekarang, nominal, input.Metode,
                            TrxHelper.TentukanStatusBayar(total, nominal), input.IdUser)
        End If

        KurangiStok(conn, trans, idTransaksi, noNota, input.IdLayanan, qty, input.IdUser, sekarang)

        Dim ringkas As String = "Nota " & noNota & If(express, " Express ", " ") &
                                TrxHelper.FormatRupiah(total) & " diterima."
        TambahBarisWa(conn, trans, idTransaksi, input.IdUser, hp, TrxKonstanta.JenisNotaMasuk, ringkas)

        Return noNota
    End Function

    ' ------------------------------------------------------------------ Pembayaran

    ''' <summary>Mencatat pelunasan / cicilan. jumlahInput = uang yang diterima (K12).</summary>
    Public Sub CatatPembayaran(noNota As String, jumlahInput As Decimal, metode As String, idUser As Integer)
        Dim jumlah As Decimal = Math.Round(jumlahInput, 0, MidpointRounding.AwayFromZero)
        If jumlah <= 0D Then Throw New ApplicationException("Masukkan nominal pembayaran yang valid!")
        PeriksaMetode(metode)
        PeriksaKasir(idUser)

        Jalankan("mencatat pembayaran",
            Sub(conn, trans)
                Dim nota As NotaTerkunci = KunciNota(conn, trans, noNota)
                If nota.Status = TrxKonstanta.StatusBatal Then
                    Throw New ApplicationException("Nota batal tidak dapat menerima pembayaran.")
                End If

                Dim terbayar As Decimal = JumlahTerbayar(conn, trans, nota.IdTransaksi)
                Dim sisa As Decimal = nota.TotalHarga - terbayar
                If sisa <= 0D Then Throw New ApplicationException("Nota " & noNota & " sudah lunas.")
                If metode <> TrxKonstanta.MetodeTunai AndAlso jumlah > sisa Then
                    Throw New ApplicationException("Pembayaran non-tunai tidak boleh melebihi sisa tagihan.")
                End If

                Dim sekarang As DateTime = WaktuSekarang()
                TulisPembayaran(conn, trans, nota.IdTransaksi, sekarang, jumlah, metode,
                                TrxHelper.TentukanStatusBayar(nota.TotalHarga, terbayar + jumlah), idUser)

                TambahBarisWa(conn, trans, nota.IdTransaksi, idUser, AmbilHp(conn, trans, nota.IdCust),
                              TrxKonstanta.JenisLainnya, "Pelunasan " & TrxHelper.FormatRupiah(jumlah))
            End Sub)
    End Sub

    ' ------------------------------------------------------------------ Status

    ''' <summary>proses -> selesai (+ antrean WA) atau selesai -> diambil (K15).</summary>
    Public Sub UbahStatus(noNota As String, statusBaru As String, idUser As Integer)
        If statusBaru <> TrxKonstanta.StatusSelesai AndAlso statusBaru <> TrxKonstanta.StatusDiambil Then
            Throw New ArgumentException("Status tujuan tidak dikenal: " & statusBaru, NameOf(statusBaru))
        End If
        PeriksaKasir(idUser)

        Jalankan("mengubah status nota",
            Sub(conn, trans)
                Dim nota As NotaTerkunci = KunciNota(conn, trans, noNota)
                Dim asal As String = If(statusBaru = TrxKonstanta.StatusSelesai,
                                        TrxKonstanta.StatusProses, TrxKonstanta.StatusSelesai)
                If nota.Status <> asal Then
                    Throw New ApplicationException(
                        "Nota " & noNota & " berstatus " & nota.Status & ", tidak bisa diubah ke " & statusBaru & ".")
                End If

                Dim kolomWaktu As String = If(statusBaru = TrxKonstanta.StatusSelesai,
                                              "tanggal_selesai", "tanggal_diambil")
                ' kolomWaktu hanya berasal dari dua teks tetap di atas, bukan masukan pengguna.
                Dim sql As String = "UPDATE transaksi SET status = @status, " & kolomWaktu &
                                    " = @waktu WHERE id_transaksi = @id"
                Using cmd As MySqlCommand = Perintah(conn, trans, sql,
                        P("@status", statusBaru), P("@waktu", WaktuSekarang()), P("@id", nota.IdTransaksi))
                    cmd.ExecuteNonQuery()
                End Using

                If statusBaru = TrxKonstanta.StatusSelesai Then
                    Dim sisa As Decimal = nota.TotalHarga - JumlahTerbayar(conn, trans, nota.IdTransaksi)
                    Dim jenis As String = TrxKonstanta.JenisSelesaiDiambil
                    Dim ringkas As String = "Cucian " & noNota & " selesai."
                    If sisa > 0D Then
                        jenis = TrxKonstanta.JenisPengingatBayar
                        ringkas &= " Sisa pelunasan " & TrxHelper.FormatRupiah(sisa) & " saat ambil."
                    End If
                    TambahBarisWa(conn, trans, nota.IdTransaksi, idUser,
                                  AmbilHp(conn, trans, nota.IdCust), jenis, ringkas)
                End If
            End Sub)
    End Sub

    ''' <summary>Membatalkan nota berstatus proses dan mengembalikan stok sesuai resep (K14).</summary>
    Public Sub BatalkanTransaksi(noNota As String, idUser As Integer)
        PeriksaKasir(idUser)

        Jalankan("membatalkan nota",
            Sub(conn, trans)
                Dim nota As NotaTerkunci = KunciNota(conn, trans, noNota)
                If nota.Status <> TrxKonstanta.StatusProses Then
                    Throw New ApplicationException("Hanya nota berstatus proses yang dapat dibatalkan.")
                End If

                Using cmd As MySqlCommand = Perintah(conn, trans,
                        "UPDATE transaksi SET status = @status WHERE id_transaksi = @id",
                        P("@status", TrxKonstanta.StatusBatal), P("@id", nota.IdTransaksi))
                    cmd.ExecuteNonQuery()
                End Using

                Dim sekarang As DateTime = WaktuSekarang()
                For Each bahan As BahanResep In AmbilKebutuhan(conn, trans, nota.IdLayanan, nota.Qty)
                    UbahSaldoStok(conn, trans, bahan.IdStok, bahan.QtyPerUnit)
                    TulisLogStok(conn, trans, bahan.IdStok, "batal", bahan.QtyPerUnit,
                                 nota.IdTransaksi, idUser, sekarang, "Batal nota " & noNota)
                Next
            End Sub)
    End Sub

    ' ------------------------------------------------------------------ WhatsApp

    ''' <summary>Menandai semua pesan pending nota ini sebagai terkirim (K9, K16).</summary>
    Public Sub TandaiWaTerkirim(noNota As String, idUser As Integer)
        PeriksaKasir(idUser)

        Jalankan("menandai WA terkirim",
            Sub(conn, trans)
                Dim nota As NotaTerkunci = KunciNota(conn, trans, noNota)
                If nota.Status = TrxKonstanta.StatusBatal Then
                    Throw New ApplicationException("Nota batal tidak dikirimi WhatsApp.")
                End If

                Dim nomor As String = NomorWaValid(AmbilHp(conn, trans, nota.IdCust))
                If nomor.Length = 0 Then
                    Throw New ApplicationException("Pelanggan tidak memiliki nomor WhatsApp yang valid.")
                End If

                Dim sql As String =
                    "UPDATE transaksi_wa SET status_wa_lama = @terkirim, tanggal_kirim = @waktu, " &
                    "no_tujuan = @nomor, id_pengguna = @idUser " &
                    "WHERE id_transaksi = @id AND status_wa_lama = @belum AND tanggal_kirim IS NULL"
                Using cmd As MySqlCommand = Perintah(conn, trans, sql,
                        P("@terkirim", TrxKonstanta.WaTerkirim), P("@waktu", WaktuSekarang()),
                        P("@nomor", nomor), P("@idUser", idUser), P("@id", nota.IdTransaksi),
                        P("@belum", TrxKonstanta.WaBelum))
                    cmd.ExecuteNonQuery()
                End Using
            End Sub)
    End Sub

    ' ------------------------------------------------------------------ Pelanggan

    ''' <summary>Menambah pelanggan aktif dan mengembalikan id_cust. Alamat kosong = "Surabaya".</summary>
    Public Function TambahPelanggan(nama As String, hp As String, alamat As String) As Integer
        Dim namaBersih As String = If(nama, "").Trim()
        Dim hpBersih As String = If(hp, "").Trim()
        Dim alamatBersih As String = If(alamat, "").Trim()

        If namaBersih.Length = 0 OrElse hpBersih.Length = 0 Then
            Throw New ApplicationException("Nama pelanggan dan nomor HP wajib diisi!")
        End If
        If namaBersih.Length > 100 Then Throw New ApplicationException("Nama pelanggan maksimal 100 karakter.")
        If hpBersih.Length > PanjangHpMaks Then Throw New ApplicationException("Nomor HP maksimal 20 karakter.")
        If alamatBersih.Length = 0 Then alamatBersih = AlamatBawaan

        Dim idBaru As Integer = 0
        Try
            DalamTransaksi(
                Sub(conn, trans)
                    Using cmd As MySqlCommand = Perintah(conn, trans,
                            "INSERT INTO pelanggan (nama, hp, alamat, is_active) VALUES (@nama, @hp, @alamat, 1)",
                            P("@nama", namaBersih), P("@hp", hpBersih), P("@alamat", alamatBersih))
                        cmd.ExecuteNonQuery()
                        idBaru = Convert.ToInt32(cmd.LastInsertedId)
                    End Using
                End Sub)
        Catch ex As MySqlException When ex.Number = KodeDuplikat
            Throw New ApplicationException("Nomor HP sudah terdaftar pada pelanggan lain!", ex)
        Catch ex As MySqlException
            Throw Gagal("menambah pelanggan", ex)
        End Try

        Return idBaru
    End Function

    ' ------------------------------------------------------------------ Stok

    Private Sub KurangiStok(conn As MySqlConnection, trans As MySqlTransaction, idTransaksi As Integer,
                            noNota As String, idLayanan As Integer, qty As Decimal,
                            idUser As Integer, waktu As DateTime)
        For Each bahan As BahanResep In AmbilKebutuhan(conn, trans, idLayanan, qty)
            Dim saldo As Decimal
            Using cmd As MySqlCommand = Perintah(conn, trans,
                    "SELECT qty FROM stok WHERE id_stok = @id FOR UPDATE", P("@id", bahan.IdStok))
                saldo = Convert.ToDecimal(cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
            End Using

            ' Saldo tidak dibuat negatif (A5); log mencatat pengurangan yang benar-benar terjadi.
            Dim pengurangan As Decimal = Math.Min(bahan.QtyPerUnit, Math.Max(saldo, 0D))
            Dim jumlahPakai As Decimal
            If String.Equals(bahan.NamaBarang.Trim(), "Plastik Kemasan", StringComparison.OrdinalIgnoreCase) Then
                jumlahPakai = 1D
            Else
                jumlahPakai = Math.Round(bahan.QtyPerUnit * qty, 2, MidpointRounding.AwayFromZero)
            End If
            UbahSaldoStok(conn, trans, bahan.IdStok, -Math.Min(jumlahPakai, saldo))
            TulisLogStok(conn, trans, bahan.IdStok, "keluar", -Math.Min(jumlahPakai, saldo),
                         idTransaksi, idUser, waktu, "Pemakaian nota " & noNota)
        Next
    End Sub

    ' Hasil: daftar bahan; di sini QtyPerUnit diisi KEBUTUHAN TOTAL untuk qty nota.
    ' Urut id_stok agar dua terminal mengunci baris stok dengan urutan sama.
    Private Function AmbilKebutuhan(conn As MySqlConnection, trans As MySqlTransaction,
                                    idLayanan As Integer, qty As Decimal) As List(Of BahanResep)
        Dim hasil As New List(Of BahanResep)()
        Using cmd As MySqlCommand = Perintah(conn, trans,
                "SELECT 
    ls.id_stok AS id_stok,
    ls.qty_per_unit AS qty_per_unit,
    s.nama_barang AS nama_barang
FROM layanan_stok AS ls
INNER JOIN stok AS s 
    ON ls.id_stok = s.id_stok
WHERE ls.id_layanan = @id
ORDER BY ls.id_stok;",
                P("@id", idLayanan))
            Using r As MySqlDataReader = cmd.ExecuteReader()
                While r.Read()
                    Dim butuh As Decimal = TrxHelper.KebutuhanBahan(Convert.ToDecimal(r("qty_per_unit")), qty)
                    If butuh > 0D Then
                        hasil.Add(New BahanResep With {.IdStok = Convert.ToInt32(r("id_stok")), .QtyPerUnit = butuh, .NamaBarang = Convert.ToString(r("nama_barang"))})
                    End If
                End While
            End Using
        End Using
        Return hasil
    End Function

    Private Sub UbahSaldoStok(conn As MySqlConnection, trans As MySqlTransaction,
                              idStok As Integer, perubahan As Decimal)
        Using cmd As MySqlCommand = Perintah(conn, trans,
                "UPDATE stok SET qty = qty + @perubahan WHERE id_stok = @id",
                P("@perubahan", perubahan), P("@id", idStok))
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub TulisLogStok(conn As MySqlConnection, trans As MySqlTransaction, idStok As Integer,
                             tipe As String, qty As Decimal, idTransaksi As Integer,
                             idUser As Integer, waktu As DateTime, keterangan As String)
        Dim sql As String =
            "INSERT INTO stok_log (id_stok, tipe, qty, id_transaksi, id_pengguna, tanggal, keterangan) " &
            "VALUES (@idStok, @tipe, @qty, @idTransaksi, @idUser, @tanggal, @keterangan)"
        Using cmd As MySqlCommand = Perintah(conn, trans, sql,
                P("@idStok", idStok), P("@tipe", tipe), P("@qty", qty), P("@idTransaksi", idTransaksi),
                P("@idUser", idUser), P("@tanggal", waktu), P("@keterangan", keterangan))
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' ------------------------------------------------------------------ Pembantu data

    Private Function AmbilLayanan(conn As MySqlConnection, trans As MySqlTransaction,
                                  idLayanan As Integer) As LayananItem
        Dim sql As String =
            "SELECT unit, harga, is_express + 0 AS is_express, harga_express, " &
            "estimasi_hari + 0 AS estimasi_hari, estimasi_express_hari + 0 AS estimasi_express_hari " &
            "FROM layanan WHERE id_layanan = @id AND is_active = 1"
        Using cmd As MySqlCommand = Perintah(conn, trans, sql, P("@id", idLayanan))
            Using r As MySqlDataReader = cmd.ExecuteReader()
                If Not r.Read() Then Throw New ApplicationException("Layanan tidak ditemukan atau sudah nonaktif.")

                Dim lay As New LayananItem With {
                    .IdLayanan = idLayanan,
                    .Unit = Convert.ToString(r("unit")),
                    .Harga = Convert.ToDecimal(r("harga")),
                    .IsExpress = Convert.ToInt32(r("is_express")) <> 0,
                    .EstimasiHari = Convert.ToInt32(r("estimasi_hari"))}
                If Not r.IsDBNull(r.GetOrdinal("harga_express")) Then
                    lay.HargaExpress = Convert.ToDecimal(r("harga_express"))
                End If
                If Not r.IsDBNull(r.GetOrdinal("estimasi_express_hari")) Then
                    lay.EstimasiExpressHari = Convert.ToInt32(r("estimasi_express_hari"))
                End If
                Return lay
            End Using
        End Using
    End Function

    Private Function AmbilHpPelangganAktif(conn As MySqlConnection, trans As MySqlTransaction,
                                           idCust As Integer) As String
        Using cmd As MySqlCommand = Perintah(conn, trans,
                "SELECT hp FROM pelanggan WHERE id_pelanggan = @id AND is_active = 1", P("@id", idCust))
            Dim nilai As Object = cmd.ExecuteScalar()
            If nilai Is Nothing Then Throw New ApplicationException("Pelanggan tidak ditemukan atau sudah nonaktif.")
            Return Convert.ToString(nilai)
        End Using
    End Function

    ' Untuk nota yang sudah ada: pelanggan nonaktif tetap boleh dibaca nomornya.
    Private Function AmbilHp(conn As MySqlConnection, trans As MySqlTransaction, idCust As Integer) As String
        Using cmd As MySqlCommand = Perintah(conn, trans,
                "SELECT hp FROM pelanggan WHERE id_pelanggan = @id", P("@id", idCust))
            Return Convert.ToString(cmd.ExecuteScalar())
        End Using
    End Function

    Private Function KunciNota(conn As MySqlConnection, trans As MySqlTransaction, noNota As String) As NotaTerkunci
        Dim sql As String =
            "SELECT id_transaksi, id_pelanggan AS id_cust, id_layanan, qty, total_harga, status " &
            "FROM transaksi WHERE no_nota = @noNota FOR UPDATE"
        Using cmd As MySqlCommand = Perintah(conn, trans, sql, P("@noNota", noNota))
            Using r As MySqlDataReader = cmd.ExecuteReader()
                If Not r.Read() Then Throw New ApplicationException("Nota " & noNota & " tidak ditemukan.")
                Return New NotaTerkunci With {
                    .IdTransaksi = Convert.ToInt32(r("id_transaksi")),
                    .IdCust = Convert.ToInt32(r("id_cust")),
                    .IdLayanan = Convert.ToInt32(r("id_layanan")),
                    .Qty = Convert.ToDecimal(r("qty")),
                    .TotalHarga = Convert.ToDecimal(r("total_harga")),
                    .Status = Convert.ToString(r("status"))}
            End Using
        End Using
    End Function

    Private Function JumlahTerbayar(conn As MySqlConnection, trans As MySqlTransaction,
                                    idTransaksi As Integer) As Decimal
        Using cmd As MySqlCommand = Perintah(conn, trans,
                "SELECT COALESCE(SUM(jumlah), 0) FROM pembayaran WHERE id_transaksi = @id", P("@id", idTransaksi))
            Return Convert.ToDecimal(cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
        End Using
    End Function

    Private Sub TulisPembayaran(conn As MySqlConnection, trans As MySqlTransaction, idTransaksi As Integer,
                                waktu As DateTime, jumlah As Decimal, metode As String,
                                statusBayar As String, idUser As Integer)
        Dim sql As String =
            "INSERT INTO pembayaran (id_transaksi, tanggal_bayar, jumlah, metode, status_pembayaran, id_pengguna) " &
            "VALUES (@idTransaksi, @tanggal, @jumlah, @metode, @status, @idUser)"
        Using cmd As MySqlCommand = Perintah(conn, trans, sql,
                P("@idTransaksi", idTransaksi), P("@tanggal", waktu), P("@jumlah", jumlah),
                P("@metode", metode), P("@status", statusBayar), P("@idUser", idUser))
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Satu baris per peristiwa (K16): HP valid -> pending, selain itu tanpa_wa.
    Private Sub TambahBarisWa(conn As MySqlConnection, trans As MySqlTransaction, idTransaksi As Integer,
                              idUser As Integer, hp As String, jenis As String, ringkas As String)
        Dim nomor As String = NomorWaValid(hp)
        Dim adaNomor As Boolean = nomor.Length > 0
        Dim sql As String =
            "INSERT INTO transaksi_wa (id_transaksi, id_pengguna, no_tujuan, jenis_pesan, status_wa_lama, pesan_ringkas) " &
            "VALUES (@idTransaksi, @idUser, @nomor, @jenis, @status, @ringkas)"
        Using cmd As MySqlCommand = Perintah(conn, trans, sql,
                P("@idTransaksi", idTransaksi), P("@idUser", idUser),
                P("@nomor", TeksAtauNull(nomor)), P("@jenis", jenis),
                P("@status", If(adaNomor, TrxKonstanta.WaBelum, TrxKonstanta.WaTanpa)),
                P("@ringkas", TeksAtauNull(ringkas)))
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' ------------------------------------------------------------------ Pembantu umum

    Private Sub Jalankan(apa As String, aksi As Action(Of MySqlConnection, MySqlTransaction))
        Try
            DalamTransaksi(aksi)
        Catch ex As MySqlException
            Throw Gagal(apa, ex)
        End Try
    End Sub

    Private Sub DalamTransaksi(aksi As Action(Of MySqlConnection, MySqlTransaction))
        Using conn As MySqlConnection = TrxRepository.BukaKoneksi()
            Using trans As MySqlTransaction = conn.BeginTransaction()
                Try
                    aksi(conn, trans)
                    trans.Commit()
                Catch
                    Try
                        trans.Rollback()
                    Catch
                        ' Koneksi sudah putus: server membatalkan transaksi sendiri.
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Function Gagal(apa As String, ex As Exception) As ApplicationException
        Return New ApplicationException("Gagal " & apa & ": " & ex.Message, ex)
    End Function

    Private Function Perintah(conn As MySqlConnection, trans As MySqlTransaction, sql As String,
                              ParamArray isi As MySqlParameter()) As MySqlCommand
        Dim cmd As New MySqlCommand(sql, conn, trans)
        cmd.Parameters.AddRange(isi)
        Return cmd
    End Function

    ' Nilai bertipe Object agar angka 0 tidak terbaca sebagai MySqlDbType.
    Private Function P(nama As String, nilai As Object) As MySqlParameter
        Return New MySqlParameter(nama, nilai)
    End Function

    ' Teks kosong -> NULL; dipotong sesuai lebar kolom varchar(255).
    Private Function TeksAtauNull(teks As String) As Object
        If String.IsNullOrWhiteSpace(teks) Then Return DBNull.Value
        Dim bersih As String = teks.Trim()
        If bersih.Length > PanjangTeksMaks Then bersih = bersih.Substring(0, PanjangTeksMaks)
        Return bersih
    End Function

    Private Function NomorWaValid(hp As String) As String
        Dim nomor As String = TrxHelper.FormatHpWa(hp)
        If nomor.Length > PanjangHpMaks Then Return ""
        Return nomor
    End Function

    ' Waktu komputer kasir (A10) tanpa pecahan detik, sesuai kolom datetime.
    Private Function WaktuSekarang() As DateTime
        Dim n As DateTime = DateTime.Now
        Return New DateTime(n.Year, n.Month, n.Day, n.Hour, n.Minute, n.Second)
    End Function

    Private Sub PeriksaKasir(idUser As Integer)
        If idUser <= 0 Then Throw New ApplicationException("Sesi kasir tidak ditemukan. Silakan login ulang.")
    End Sub

    Private Sub PeriksaMetode(metode As String)
        If metode <> TrxKonstanta.MetodeTunai AndAlso metode <> TrxKonstanta.MetodeQris AndAlso
           metode <> TrxKonstanta.MetodeTransfer Then
            Throw New ApplicationException("Metode pembayaran tidak dikenal.")
        End If
    End Sub

End Module

''' <summary>
''' Uji tulis. Panggil dari Immediate Window:
'''   ?TrxRepositoryTulisUji.UjiAman()                 -> hanya kasus yang harus DITOLAK
'''   ?TrxRepositoryTulisUji.UjiSiklus(2, "SUDAH BACKUP") -> MENULIS data; backup dulu!
''' Angka 2 = id_user kasir yang aktif di tabel users.
''' </summary>
Friend Module TrxRepositoryTulisUji

    Public Function UjiAman() As String
        Dim sb As New System.Text.StringBuilder()
        HarusDitolak(sb, "Qty 0", Sub() TrxRepositoryTulis.SimpanTransaksi(
            New TransaksiBaruInput With {.IdCust = 1, .IdLayanan = 2, .IdUser = 2, .Qty = 0D}))
        HarusDitolak(sb, "Diskon kebesaran", Sub() TrxRepositoryTulis.SimpanTransaksi(
            New TransaksiBaruInput With {.IdCust = 1, .IdLayanan = 2, .IdUser = 2, .Qty = 1D, .Diskon = 999999D}))
        HarusDitolak(sb, "Bayar nota tidak ada", Sub() TrxRepositoryTulis.CatatPembayaran("INV-TIDAK-ADA", 1000D, "tunai", 2))
        HarusDitolak(sb, "Batal nota tidak ada", Sub() TrxRepositoryTulis.BatalkanTransaksi("INV-TIDAK-ADA", 2))
        HarusDitolak(sb, "Pelanggan tanpa nama", Sub() TrxRepositoryTulis.TambahPelanggan("", "0812", ""))
        Return sb.ToString()
    End Function

    Public Function UjiSiklus(idUser As Integer, konfirmasi As String) As String
        If konfirmasi <> "SUDAH BACKUP" Then Return "Dibatalkan: backup database dulu, lalu isi ""SUDAH BACKUP""."

        Dim sb As New System.Text.StringBuilder()
        Try
            Dim idCust As Integer = TrxRepository.GetCustomers("")(0).IdCust
            Dim masukan As New TransaksiBaruInput With {
                .IdCust = idCust, .IdLayanan = 2, .IdUser = idUser, .Qty = 3D,
                .NominalDiterima = 10000D, .Catatan = "UJI SISTEM"}

            Dim awal As String = SaldoResep(2)
            Dim nota As String = TrxRepositoryTulis.SimpanTransaksi(masukan)
            sb.AppendLine("Simpan  : " & Ringkas(nota))
            sb.AppendLine("  stok sebelum " & awal & " | sesudah " & SaldoResep(2))
            TrxRepositoryTulis.TandaiWaTerkirim(nota, idUser)
            sb.AppendLine("WA      : " & Ringkas(nota))
            TrxRepositoryTulis.UbahStatus(nota, TrxKonstanta.StatusSelesai, idUser)
            sb.AppendLine("Selesai : " & Ringkas(nota))
            TrxRepositoryTulis.CatatPembayaran(nota, 20000D, TrxKonstanta.MetodeTunai, idUser)
            sb.AppendLine("Bayar   : " & Ringkas(nota))
            TrxRepositoryTulis.UbahStatus(nota, TrxKonstanta.StatusDiambil, idUser)
            sb.AppendLine("Ambil   : " & Ringkas(nota))

            masukan.NominalDiterima = 0D
            Dim sebelumBatal As String = SaldoResep(2)
            Dim nota2 As String = TrxRepositoryTulis.SimpanTransaksi(masukan)
            TrxRepositoryTulis.BatalkanTransaksi(nota2, idUser)
            sb.AppendLine("Batal   : " & Ringkas(nota2))
            sb.AppendLine("  stok sebelum " & sebelumBatal & " | sesudah batal " & SaldoResep(2))
            sb.AppendLine("SELESAI TANPA ERROR")
        Catch ex As Exception
            sb.AppendLine("ERROR: " & ex.Message)
        End Try
        Return sb.ToString()
    End Function

    Private Sub HarusDitolak(sb As System.Text.StringBuilder, nama As String, aksi As Action)
        Try
            aksi()
            sb.AppendLine("GAGAL  " & nama & " (tidak ditolak)")
        Catch ex As ApplicationException
            sb.AppendLine("OK     " & nama & " -> " & ex.Message)
        End Try
    End Sub

    Private Function Ringkas(noNota As String) As String
        Dim t As TransaksiItem = TrxRepository.GetTransaksi(noNota)
        Return t.NoNota & " | " & t.Status & " | total " & TrxHelper.FormatRupiah(t.TotalHarga) &
               " | " & t.StatusPembayaran & " sisa " & TrxHelper.FormatRupiah(t.SisaBayar) &
               " kembali " & TrxHelper.FormatRupiah(t.Kembalian) & " | WA " & t.StatusWa
    End Function

    Private Function SaldoResep(idLayanan As Integer) As String
        Dim bagian As New List(Of String)()
        For Each b As BahanResep In TrxRepository.GetResep(idLayanan)
            bagian.Add(b.NamaBarang & "=" & b.StokSaatIni.ToString("0.###", CultureInfo.InvariantCulture))
        Next
        Return String.Join(", ", bagian)
    End Function

End Module