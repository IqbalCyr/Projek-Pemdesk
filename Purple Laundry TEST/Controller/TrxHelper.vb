' ============================================================================
'  TrxHelper.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 3)
'  Isi : fungsi murni (format, hitung, pesan WA). TANPA akses DB dan TANPA UI.
'  Butuh : TrxModels.vb (TrxKonstanta, TransaksiItem, CustomerItem, LayananItem).
'  Catatan desain (lihat HANDOFF.md):
'    - Uang & qty = Decimal; pembulatan AwayFromZero (K4).
'    - Rumus total HANYA di HitungTotal (P3).
'    - Tanggal pada pesan memakai InvariantCulture agar jam tetap "05:35".
'    - Baris pesan WA dipisah vbLf (lihat jebakan 9).
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text

Public Module TrxHelper

    ' --- Identitas outlet untuk struk (A3: ganti di sini bila berbeda) ---
    Public Const OutletNama As String = "PURPLE LAUNDRY"
    Public Const OutletAlamat As String = "Jl. Rungkut Madya No. 12, Surabaya"
    Public Const OutletWa As String = "0812-3456-7890"

    ' --- Tipe template pesan WA (parameter "tipe" pada BuatPesanWa) ---
    Public Const PesanNotaBaru As String = "NOTA_BARU"
    Public Const PesanSiapDiambil As String = "SIAP_DIAMBIL"

    Private Const FormatTanggalJam As String = "yyyy-MM-dd HH:mm"

    Private ReadOnly BudayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    Private ReadOnly NamaBulanPendek As String() = {
        "Jan", "Feb", "Mar", "Apr", "Mei", "Jun",
        "Jul", "Agu", "Sep", "Okt", "Nov", "Des"}

    ' ------------------------------------------------------------------ Format

    ''' <summary>"Rp 24.000"; nilai negatif menjadi "-Rp 5.000". Dibulatkan ke rupiah.</summary>
    Public Function FormatRupiah(nilai As Decimal) As String
        Dim bulat As Decimal = Math.Round(nilai, 0, MidpointRounding.AwayFromZero)
        Dim teks As String = "Rp " & Math.Abs(bulat).ToString("N0", BudayaId)
        If bulat < 0D Then Return "-" & teks
        Return teks
    End Function

    ''' <summary>Qty tanpa nol berlebih, koma desimal Indonesia: 3 -> "3", 2.50 -> "2,5".</summary>
    Public Function FormatQty(qty As Decimal) As String
        Return qty.ToString("0.##", BudayaId)
    End Function

    ''' <summary>
    ''' Nomor untuk wa.me: hanya digit; kosong -> ""; awalan 62 tetap;
    ''' awalan 0 -> 62 + sisa; selain itu 62 + digit. Hasil "" = tanpa WA.
    ''' </summary>
    Public Function FormatHpWa(hp As String) As String
        If String.IsNullOrEmpty(hp) Then Return ""

        Dim sb As New StringBuilder()
        For Each c As Char In hp
            If c >= "0"c AndAlso c <= "9"c Then sb.Append(c)
        Next

        Dim angka As String = sb.ToString()
        If angka.Length = 0 Then Return ""
        If angka.StartsWith("62", StringComparison.Ordinal) Then Return angka
        If angka.StartsWith("0", StringComparison.Ordinal) Then Return "62" & angka.Substring(1)
        Return "62" & angka
    End Function

    ''' <summary>Contoh: "07 Des 05:35".</summary>
    Public Function FormatEstimasiPendek(d As DateTime) As String
        Return d.Day.ToString("00", CultureInfo.InvariantCulture) & " " &
               NamaBulanPendek(d.Month - 1) & " " &
               d.ToString("HH:mm", CultureInfo.InvariantCulture)
    End Function

    ' ------------------------------------------------------------------ Hitung

    ''' <summary>Biaya layanan sebelum diskon: qty x harga satuan, dibulatkan ke rupiah.</summary>
    Public Function HitungBiayaLayanan(qty As Decimal, hargaSatuan As Decimal) As Decimal
        Return Math.Round(qty * hargaSatuan, 0, MidpointRounding.AwayFromZero)
    End Function

    ''' <summary>
    ''' Satu-satunya rumus total tagihan (P3): biaya layanan - diskon, tidak pernah negatif.
    ''' Diskon negatif dianggap 0. Validasi "diskon melebihi biaya layanan" tetap tugas form.
    ''' </summary>
    Public Function HitungTotal(qty As Decimal, hargaSatuan As Decimal, diskon As Decimal) As Decimal
        Dim potongan As Decimal = Math.Max(0D, Math.Round(diskon, 0, MidpointRounding.AwayFromZero))
        Return Math.Max(0D, HitungBiayaLayanan(qty, hargaSatuan) - potongan)
    End Function

    ''' <summary>
    ''' Status pembayaran dari total tagihan dan uang yang sudah diterima (K12).
    ''' Total 0 (diskon penuh) = "lunas" karena tidak ada yang ditagih (A23).
    ''' </summary>
    Public Function TentukanStatusBayar(total As Decimal, terbayar As Decimal) As String
        If total <= 0D Then Return TrxKonstanta.BayarLunas
        If terbayar <= 0D Then Return TrxKonstanta.BayarBelum
        If terbayar < total Then Return TrxKonstanta.BayarCicilan
        Return TrxKonstanta.BayarLunas
    End Function

    ''' <summary>Estimasi selesai = mulai + hari (jam sama); 0 = hari ini.</summary>
    Public Function HitungEstimasi(mulai As DateTime, hari As Integer) As DateTime
        Return mulai.AddDays(hari)
    End Function

    ''' <summary>Kebutuhan bahan = qty_per_unit x qty, 3 desimal.</summary>
    Public Function KebutuhanBahan(qtyPerUnit As Decimal, qty As Decimal) As Decimal
        Return Math.Round(qtyPerUnit * qty, 3, MidpointRounding.AwayFromZero)
    End Function

    ' ------------------------------------------------------------------ Pesan WA

    ''' <summary>Template ditentukan status nota (K16): selesai -> SIAP_DIAMBIL, selain itu NOTA_BARU.</summary>
    Public Function TipePesanUntuk(statusNota As String) As String
        If statusNota = TrxKonstanta.StatusSelesai Then Return PesanSiapDiambil
        Return PesanNotaBaru
    End Function

    ''' <summary>
    ''' Teks pesan WA (HANDOFF 6.5). trx.TotalBayar, trx.SisaBayar dan trx.Pembayaran harus
    ''' sudah terisi dari DB. cust / lay boleh Nothing: dipakai field turunan JOIN pada trx.
    ''' </summary>
    Public Function BuatPesanWa(trx As TransaksiItem, cust As CustomerItem,
                                lay As LayananItem, tipe As String) As String
        If trx Is Nothing Then Throw New ArgumentNullException(NameOf(trx))
        If tipe <> PesanNotaBaru AndAlso tipe <> PesanSiapDiambil Then
            Throw New ArgumentException("Tipe pesan WA tidak dikenal: " & tipe, NameOf(tipe))
        End If

        Dim namaPlg As String = If(cust Is Nothing, trx.NamaCust, cust.Nama)
        Dim namaLay As String = If(lay Is Nothing, trx.NamaLayanan, lay.NamaLayanan)
        Dim satuan As String = If(lay Is Nothing, trx.UnitLayanan, lay.Unit)

        Dim rincian As String = namaLay & " (" & FormatQty(trx.Qty) & " " & satuan & ")"
        If trx.IsExpress Then rincian &= " [EXPRESS]"

        Dim baris As New List(Of String)()

        If tipe = PesanSiapDiambil Then
            baris.Add("*PURPLE LAUNDRY - CUCIAN SELESAI*")
            baris.Add("Halo Kak *" & namaPlg & "*, cucian Anda sudah selesai diproses dan *SIAP DIAMBIL* di outlet.")
            baris.Add("")
            baris.Add("No. Nota : *" & trx.NoNota & "*")
            baris.Add("Layanan  : " & rincian)
            baris.Add("Total    : " & FormatRupiah(trx.TotalHarga))
            If trx.SisaBayar > 0D Then
                baris.Add("Sisa Bayar: *" & FormatRupiah(trx.SisaBayar) & "* (Pelunasan saat ambil)")
            Else
                baris.Add("Status   : *LUNAS*")
            End If
            baris.Add("")
            baris.Add("Mohon tunjukkan nomor nota ini saat pengambilan. Terima kasih!")
        Else
            Dim estimasi As String = "-"
            If trx.TanggalEstimasi.HasValue Then estimasi = FormatTanggalWa(trx.TanggalEstimasi.Value)

            Dim dibayar As String = FormatRupiah(trx.TotalBayar)
            Dim metode As String = MetodeTerakhir(trx)
            If metode.Length > 0 Then dibayar &= " (" & metode.ToUpperInvariant() & ")"

            baris.Add("*PURPLE LAUNDRY - NOTA TRANSAKSI*")
            baris.Add("Terima kasih Kak *" & namaPlg & "* telah mempercayakan cucian Anda.")
            baris.Add("")
            baris.Add("No. Nota : *" & trx.NoNota & "*")
            baris.Add("Masuk    : " & FormatTanggalWa(trx.TanggalTrx))
            baris.Add("Estimasi : " & estimasi)
            baris.Add("Layanan  : " & rincian)
            baris.Add("Total    : " & FormatRupiah(trx.TotalHarga))
            baris.Add("Dibayar  : " & dibayar)
            If trx.SisaBayar > 0D Then
                baris.Add("Sisa Tagihan: *" & FormatRupiah(trx.SisaBayar) & "*")
            Else
                baris.Add("Status   : *LUNAS*")
            End If
            If Not String.IsNullOrWhiteSpace(trx.Catatan) Then
                baris.Add("Catatan  : _" & SatuBaris(trx.Catatan) & "_")
            End If
            baris.Add("")
            baris.Add("Simpan pesan/nota ini sebagai bukti pengambilan.")
        End If

        Return String.Join(vbLf, baris)
    End Function

    ''' <summary>Metode pembayaran terbaru (menurut TanggalBayar); "" bila belum ada pembayaran.</summary>
    Public Function MetodeTerakhir(trx As TransaksiItem) As String
        If trx Is Nothing OrElse trx.Pembayaran Is Nothing Then Return ""

        Dim terbaru As PembayaranItem = Nothing
        For Each p As PembayaranItem In trx.Pembayaran
            If terbaru Is Nothing OrElse p.TanggalBayar >= terbaru.TanggalBayar Then terbaru = p
        Next

        If terbaru Is Nothing OrElse terbaru.Metode Is Nothing Then Return ""
        Return terbaru.Metode
    End Function

    Private Function FormatTanggalWa(d As DateTime) As String
        Return d.ToString(FormatTanggalJam, CultureInfo.InvariantCulture)
    End Function

    ' Catatan multi-baris akan merusak tanda miring WhatsApp, jadi dijadikan satu baris.
    Private Function SatuBaris(teks As String) As String
        Return teks.Replace(vbCrLf, " ").Replace(vbCr, " ").Replace(vbLf, " ").Trim()
    End Function

    ' ------------------------------------------------------------------ Uji kecil

    ''' <summary>
    ''' Uji tanpa UI/DB. Panggil dari Immediate Window:
    '''   ?TrxHelper.JalankanUjiHelper()
    ''' </summary>
    Public Function JalankanUjiHelper() As String
        Dim sb As New StringBuilder()
        Dim gagal As Integer = 0

        Cek(sb, gagal, "FormatRupiah 24000", FormatRupiah(24000D) = "Rp 24.000")
        Cek(sb, gagal, "FormatRupiah 0 dan negatif", FormatRupiah(0D) = "Rp 0" AndAlso FormatRupiah(-5000D) = "-Rp 5.000")
        Cek(sb, gagal, "FormatQty 3 / 2.50", FormatQty(3D) = "3" AndAlso FormatQty(2.5D) = "2,5")

        Cek(sb, gagal, "HP awalan 0", FormatHpWa("0812-3456 7890") = "6281234567890")
        Cek(sb, gagal, "HP awalan +62", FormatHpWa("+62 812 3456") = "628123456")
        Cek(sb, gagal, "HP awalan 8", FormatHpWa("8123456") = "628123456")
        Cek(sb, gagal, "HP kosong/Nothing/tanpa digit", FormatHpWa("") = "" AndAlso FormatHpWa(Nothing) = "" AndAlso FormatHpWa(" - ") = "")

        Cek(sb, gagal, "Biaya layanan 3 x 8000", HitungBiayaLayanan(3D, 8000D) = 24000D)
        Cek(sb, gagal, "Biaya layanan dibulatkan ke atas pada ,5", HitungBiayaLayanan(0.5D, 8001D) = 4001D)
        Cek(sb, gagal, "Total dengan diskon", HitungTotal(3D, 8000D, 4000D) = 20000D)
        Cek(sb, gagal, "Total tidak negatif; diskon negatif diabaikan", HitungTotal(1D, 5000D, 9000D) = 0D AndAlso HitungTotal(1D, 5000D, -100D) = 5000D)

        Cek(sb, gagal, "Status belum", TentukanStatusBayar(24000D, 0D) = TrxKonstanta.BayarBelum)
        Cek(sb, gagal, "Status cicilan", TentukanStatusBayar(24000D, 12000D) = TrxKonstanta.BayarCicilan)
        Cek(sb, gagal, "Status lunas pas/lebih", TentukanStatusBayar(24000D, 24000D) = TrxKonstanta.BayarLunas AndAlso TentukanStatusBayar(24000D, 50000D) = TrxKonstanta.BayarLunas)
        Cek(sb, gagal, "Status total 0 = lunas", TentukanStatusBayar(0D, 0D) = TrxKonstanta.BayarLunas)

        Dim mulai As New DateTime(2026, 12, 5, 5, 35, 0)
        Cek(sb, gagal, "Estimasi +2 hari", HitungEstimasi(mulai, 2) = New DateTime(2026, 12, 7, 5, 35, 0))
        Cek(sb, gagal, "Estimasi 0 hari", HitungEstimasi(mulai, 0) = mulai)
        Cek(sb, gagal, "FormatEstimasiPendek", FormatEstimasiPendek(HitungEstimasi(mulai, 2)) = "07 Des 05:35")
        Cek(sb, gagal, "KebutuhanBahan 3 desimal", KebutuhanBahan(0.0125D, 1D) = 0.013D AndAlso KebutuhanBahan(0.0333D, 3D) = 0.1D)

        Dim t As New TransaksiItem With {
            .NoNota = "INV-20261205-001", .NamaCust = "Budi", .NamaLayanan = "Cuci + Setrika",
            .UnitLayanan = "kg", .Qty = 3D, .TotalHarga = 24000D, .TotalBayar = 10000D,
            .SisaBayar = 14000D, .TanggalTrx = mulai, .TanggalEstimasi = HitungEstimasi(mulai, 2)}
        t.Pembayaran.Add(New PembayaranItem With {.TanggalBayar = mulai, .Jumlah = 10000D, .Metode = TrxKonstanta.MetodeQris})

        Dim harapBaru As String = String.Join(vbLf, New String() {
            "*PURPLE LAUNDRY - NOTA TRANSAKSI*",
            "Terima kasih Kak *Budi* telah mempercayakan cucian Anda.",
            "",
            "No. Nota : *INV-20261205-001*",
            "Masuk    : 2026-12-05 05:35",
            "Estimasi : 2026-12-07 05:35",
            "Layanan  : Cuci + Setrika (3 kg)",
            "Total    : Rp 24.000",
            "Dibayar  : Rp 10.000 (QRIS)",
            "Sisa Tagihan: *Rp 14.000*",
            "",
            "Simpan pesan/nota ini sebagai bukti pengambilan."})
        Cek(sb, gagal, "Pesan NOTA_BARU (cicilan)", BuatPesanWa(t, Nothing, Nothing, PesanNotaBaru) = harapBaru)

        t.IsExpress = True : t.TotalBayar = 24000D : t.SisaBayar = 0D : t.Status = TrxKonstanta.StatusSelesai
        Dim harapSiap As String = String.Join(vbLf, New String() {
            "*PURPLE LAUNDRY - CUCIAN SELESAI*",
            "Halo Kak *Budi*, cucian Anda sudah selesai diproses dan *SIAP DIAMBIL* di outlet.",
            "",
            "No. Nota : *INV-20261205-001*",
            "Layanan  : Cuci + Setrika (3 kg) [EXPRESS]",
            "Total    : Rp 24.000",
            "Status   : *LUNAS*",
            "",
            "Mohon tunjukkan nomor nota ini saat pengambilan. Terima kasih!"})
        Cek(sb, gagal, "Pesan SIAP_DIAMBIL (lunas, express)", BuatPesanWa(t, Nothing, Nothing, TipePesanUntuk(t.Status)) = harapSiap)

        t.Catatan = "Lipat rapi" & vbCrLf & "pisahkan putih" : t.TanggalEstimasi = Nothing : t.Pembayaran.Clear() : t.TotalBayar = 0D : t.SisaBayar = 24000D
        Dim pesan As String = BuatPesanWa(t, Nothing, Nothing, PesanNotaBaru)
        Cek(sb, gagal, "Tanpa estimasi/pembayaran, catatan satu baris",
            pesan.Contains("Estimasi : -" & vbLf) AndAlso pesan.Contains("Dibayar  : Rp 0" & vbLf) AndAlso
            pesan.Contains("Catatan  : _Lipat rapi pisahkan putih_" & vbLf))

        sb.AppendLine(If(gagal = 0, "SEMUA UJI LULUS", gagal & " UJI GAGAL"))
        Return sb.ToString()
    End Function

    Private Sub Cek(sb As StringBuilder, ByRef gagal As Integer, nama As String, kondisi As Boolean)
        If kondisi Then
            sb.AppendLine("OK     " & nama)
        Else
            gagal += 1
            sb.AppendLine("GAGAL  " & nama)
        End If
    End Sub

End Module