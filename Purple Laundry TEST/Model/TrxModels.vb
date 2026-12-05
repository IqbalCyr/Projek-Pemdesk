' ============================================================================
'  TrxModels.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 2)
'  Isi : kelas data (POCO) + konstanta string. TANPA akses DB dan TANPA UI.
'  Catatan desain (lihat HANDOFF.md):
'    - Uang & qty = Decimal (K4).
'    - StatusWa / WaSentAt = turunan dari tabel transaksi_wa (K16), bukan kolom transaksi.
'    - StatusPembayaran / TotalBayar / SisaBayar / Kembalian = turunan view (K12).
'    - Nama tipe baru tidak boleh bentrok dengan Kasir, Sesi, Koneksi, KasirModel,
'      TransaksiDAO, transaksimdl (A15).
' ============================================================================
Imports System.Collections.Generic

''' <summary>Konstanta string agar tidak ada "string ajaib" di kode lain.</summary>
Public Module TrxKonstanta
    ' transaksi.status
    Public Const StatusProses As String = "proses"
    Public Const StatusSelesai As String = "selesai"
    Public Const StatusDiambil As String = "diambil"
    Public Const StatusBatal As String = "batal"

    ' pembayaran.status_pembayaran
    Public Const BayarLunas As String = "lunas"
    Public Const BayarCicilan As String = "cicilan"
    Public Const BayarBelum As String = "belum_lunas"

    ' transaksi_wa.status_wa_lama (dan nilai turunan TransaksiItem.StatusWa)
    Public Const WaBelum As String = "belum"
    Public Const WaTerkirim As String = "terkirim"
    Public Const WaTanpa As String = "tanpa_wa"

    ' pembayaran.metode
    Public Const MetodeTunai As String = "tunai"
    Public Const MetodeQris As String = "qris"
    Public Const MetodeTransfer As String = "transfer"

    ' transaksi_wa.jenis_pesan
    Public Const JenisNotaMasuk As String = "nota_masuk"
    Public Const JenisSelesaiDiambil As String = "selesai_diambil"
    Public Const JenisPengingatBayar As String = "pengingat_bayar"
    Public Const JenisLainnya As String = "lainnya"
End Module

''' <summary>Baris tabel customers.</summary>
Public Class CustomerItem
    Public Property IdCust As Integer
    Public Property Nama As String = ""
    Public Property Hp As String = ""
    Public Property Alamat As String = ""
    Public Property IsActive As Boolean = True

    Public Overrides Function ToString() As String
        Return Nama & " (" & Hp & ")"
    End Function
End Class

''' <summary>Baris tabel layanan.</summary>
Public Class LayananItem
    Public Property IdLayanan As Integer
    Public Property NamaLayanan As String = ""
    ''' <summary>'kg' atau 'pcs' (kolom layanan.unit).</summary>
    Public Property Unit As String = ""
    Public Property Harga As Decimal
    ''' <summary>True bila layanan boleh express (layanan.is_express).</summary>
    Public Property IsExpress As Boolean
    ''' <summary>Nothing = sama dengan harga reguler.</summary>
    Public Property HargaExpress As Decimal?
    Public Property EstimasiHari As Integer
    ''' <summary>Nothing = belum diisi (pakai estimasi reguler); 0 = selesai hari ini.</summary>
    Public Property EstimasiExpressHari As Integer?

    ''' <summary>True bila satuan = pcs (qty bilangan bulat, minimal 1).</summary>
    Public ReadOnly Property IsPcs As Boolean
        Get
            If String.IsNullOrEmpty(Unit) Then Return False
            Return Unit.Trim().ToLowerInvariant() = "pcs"
        End Get
    End Property

    ''' <summary>Layanan ini mendukung mode express (P4).</summary>
    Public Function BisaExpress() As Boolean
        Return IsExpress
    End Function

    ''' <summary>
    ''' Harga satuan yang dipakai. Express hanya berlaku bila layanan mendukung express
    ''' DAN HargaExpress terisi; selain itu harga reguler (F5, P4).
    ''' </summary>
    Public Function HargaEfektif(express As Boolean) As Decimal
        If express AndAlso IsExpress AndAlso HargaExpress.HasValue Then
            Return HargaExpress.Value
        End If
        Return Harga
    End Function

    ''' <summary>
    ''' Lama pengerjaan (hari). Express hanya berlaku bila layanan mendukung express
    ''' DAN EstimasiExpressHari terisi; selain itu EstimasiHari (F5). 0 = hari ini.
    ''' </summary>
    Public Function HariEfektif(express As Boolean) As Integer
        If express AndAlso IsExpress AndAlso EstimasiExpressHari.HasValue Then
            Return EstimasiExpressHari.Value
        End If
        Return EstimasiHari
    End Function

    Public Overrides Function ToString() As String
        Return NamaLayanan
    End Function
End Class

''' <summary>Satu bahan pada resep layanan (layanan_stok JOIN stok).</summary>
Public Class BahanResep
    Public Property IdStok As Integer
    Public Property NamaBarang As String = ""
    Public Property Satuan As String = ""
    Public Property QtyPerUnit As Decimal
    ''' <summary>Saldo stok.qty saat data dimuat.</summary>
    Public Property StokSaatIni As Decimal
End Class

''' <summary>Satu baris riwayat pembayaran (tabel pembayaran).</summary>
Public Class PembayaranItem
    Public Property TanggalBayar As DateTime
    ''' <summary>Uang yang DITERIMA (K12); boleh lebih besar dari total untuk tunai.</summary>
    Public Property Jumlah As Decimal
    Public Property Metode As String = ""
    ''' <summary>Nama lengkap kasir penerima (JOIN users via pembayaran.id_user).</summary>
    Public Property Kasir As String = ""
End Class

''' <summary>Satu nota lengkap (transaksi + turunan pelanggan, layanan, pembayaran, WA).</summary>
Public Class TransaksiItem
    ' --- kolom tabel transaksi ---
    Public Property IdTransaksi As Integer
    Public Property NoNota As String = ""
    Public Property IdCust As Integer
    Public Property IdLayanan As Integer
    Public Property IdUser As Integer
    Public Property Qty As Decimal
    Public Property HargaSatuan As Decimal
    Public Property IsExpress As Boolean
    Public Property Diskon As Decimal
    Public Property TotalHarga As Decimal
    Public Property TanggalTrx As DateTime
    Public Property TanggalEstimasi As DateTime?
    Public Property TanggalSelesai As DateTime?
    Public Property TanggalDiambil As DateTime?
    ''' <summary>'proses' | 'selesai' | 'diambil' | 'batal' (lihat TrxKonstanta).</summary>
    Public Property Status As String = TrxKonstanta.StatusProses
    Public Property Catatan As String = ""

    ' --- turunan pembayaran (K12) ---
    ''' <summary>'belum_lunas' | 'cicilan' | 'lunas' (dihitung dari TotalBayar view).</summary>
    Public Property StatusPembayaran As String = TrxKonstanta.BayarBelum
    Public Property TotalBayar As Decimal
    Public Property SisaBayar As Decimal
    Public Property Kembalian As Decimal
    Public Property Pembayaran As New List(Of PembayaranItem)()

    ' --- turunan WA (K16) ---
    ''' <summary>'belum' (ada baris pending) | 'terkirim' | 'tanpa_wa' (default).</summary>
    Public Property StatusWa As String = TrxKonstanta.WaTanpa
    ''' <summary>tanggal_kirim baris terkirim terbaru; Nothing bila belum pernah terkirim.</summary>
    Public Property WaSentAt As DateTime?

    ' --- turunan JOIN ---
    Public Property NamaKasir As String = ""
    Public Property NamaCust As String = ""
    Public Property HpCust As String = ""
    Public Property NamaLayanan As String = ""
    Public Property UnitLayanan As String = ""

    ''' <summary>Alias TotalBayar (uang yang sudah diterima).</summary>
    Public ReadOnly Property TotalTerbayar As Decimal
        Get
            Return TotalBayar
        End Get
    End Property

    ''' <summary>Alias SisaBayar (sisa tagihan).</summary>
    Public ReadOnly Property Sisa As Decimal
        Get
            Return SisaBayar
        End Get
    End Property

    ''' <summary>True bila masih ada sisa tagihan.</summary>
    Public ReadOnly Property BelumLunas As Boolean
        Get
            Return SisaBayar > 0D
        End Get
    End Property

    ''' <summary>Masuk antrean "Belum Kirim WA": ada pesan pending dan nota tidak batal (K16).</summary>
    Public ReadOnly Property PerluAntreanWa As Boolean
        Get
            Return StatusWa = TrxKonstanta.WaBelum AndAlso Status <> TrxKonstanta.StatusBatal
        End Get
    End Property
End Class

''' <summary>Masukan untuk menyimpan nota baru (dikirim form ke repository).</summary>
Public Class TransaksiBaruInput
    Public Property IdCust As Integer
    Public Property IdLayanan As Integer
    ''' <summary>KasirAktif.Id_Kasir.</summary>
    Public Property IdUser As Integer
    Public Property Qty As Decimal
    Public Property IsExpress As Boolean
    Public Property Diskon As Decimal
    Public Property Catatan As String = ""
    ''' <summary>Uang diterima (0 = Bayar Nanti, tidak ada baris pembayaran).</summary>
    Public Property NominalDiterima As Decimal
    ''' <summary>'tunai' | 'qris' | 'transfer'.</summary>
    Public Property Metode As String = TrxKonstanta.MetodeTunai
End Class

''' <summary>
''' Uji kecil tanpa UI/DB. Panggil dari Immediate Window / tombol sementara:
'''   ?TrxModelsUji.Jalankan()
''' Hapus modul ini bila tidak diperlukan lagi.
''' </summary>
Friend Module TrxModelsUji
    Public Function Jalankan() As String
        Dim sb As New System.Text.StringBuilder()
        Dim gagal As Integer = 0

        ' Cuci Kering: express didukung, harga express 9.000, estimasi express NULL
        Dim kering As New LayananItem With {
            .IdLayanan = 3, .NamaLayanan = "Cuci Kering", .Unit = "kg",
            .Harga = 6000D, .IsExpress = True, .HargaExpress = 9000D,
            .EstimasiHari = 1, .EstimasiExpressHari = Nothing}
        Cek(sb, gagal, "Cuci Kering HariEfektif(True) = 1", kering.HariEfektif(True) = 1)
        Cek(sb, gagal, "Cuci Kering HargaEfektif(True) = 9000", kering.HargaEfektif(True) = 9000D)
        Cek(sb, gagal, "Cuci Kering HargaEfektif(False) = 6000", kering.HargaEfektif(False) = 6000D)

        ' Cuci + Setrika: express 12.000 dan 1 hari
        Dim setrika As New LayananItem With {
            .IdLayanan = 2, .NamaLayanan = "Cuci + Setrika", .Unit = "kg",
            .Harga = 8000D, .IsExpress = True, .HargaExpress = 12000D,
            .EstimasiHari = 2, .EstimasiExpressHari = 1}
        Cek(sb, gagal, "Setrika reguler 8000 / 2 hari", setrika.HargaEfektif(False) = 8000D AndAlso setrika.HariEfektif(False) = 2)
        Cek(sb, gagal, "Setrika express 12000 / 1 hari", setrika.HargaEfektif(True) = 12000D AndAlso setrika.HariEfektif(True) = 1)

        ' P4: layanan tanpa dukungan express tidak boleh memakai harga/hari express
        Dim biasa As New LayananItem With {
            .Harga = 5000D, .IsExpress = False, .HargaExpress = 8000D,
            .EstimasiHari = 3, .EstimasiExpressHari = 0}
        Cek(sb, gagal, "Non-express tetap harga/hari reguler", biasa.HargaEfektif(True) = 5000D AndAlso biasa.HariEfektif(True) = 3 AndAlso Not biasa.BisaExpress())

        ' HargaExpress NULL -> harga reguler; estimasi express 0 = hari ini
        Dim samaHarga As New LayananItem With {
            .Harga = 7000D, .IsExpress = True, .HargaExpress = Nothing,
            .EstimasiHari = 2, .EstimasiExpressHari = 0}
        Cek(sb, gagal, "HargaExpress NULL -> reguler; hari express 0", samaHarga.HargaEfektif(True) = 7000D AndAlso samaHarga.HariEfektif(True) = 0)

        ' IsPcs
        Dim bedcover As New LayananItem With {.Unit = "pcs"}
        Dim unitKosong As New LayananItem With {.Unit = Nothing}
        Cek(sb, gagal, "IsPcs pcs/PCS/kg/Nothing", bedcover.IsPcs AndAlso (New LayananItem With {.Unit = " PCS "}).IsPcs AndAlso Not kering.IsPcs AndAlso Not unitKosong.IsPcs)

        ' CustomerItem.ToString
        Dim c As New CustomerItem With {.Nama = "Budi", .Hp = "0812"}
        Cek(sb, gagal, "CustomerItem.ToString", c.ToString() = "Budi (0812)")

        ' TransaksiItem: antrean WA & belum lunas
        Dim t As New TransaksiItem With {.Status = TrxKonstanta.StatusProses, .StatusWa = TrxKonstanta.WaBelum, .TotalBayar = 10000D, .SisaBayar = 14000D}
        Cek(sb, gagal, "Belum WA + proses -> antrean", t.PerluAntreanWa)
        t.Status = TrxKonstanta.StatusBatal
        Cek(sb, gagal, "Belum WA + batal -> bukan antrean", Not t.PerluAntreanWa)
        t.Status = TrxKonstanta.StatusSelesai : t.StatusWa = TrxKonstanta.WaTerkirim
        Cek(sb, gagal, "Terkirim -> bukan antrean", Not t.PerluAntreanWa)
        Cek(sb, gagal, "BelumLunas, Sisa, TotalTerbayar", t.BelumLunas AndAlso t.Sisa = 14000D AndAlso t.TotalTerbayar = 10000D)
        t.SisaBayar = 0D
        Cek(sb, gagal, "Sisa 0 -> tidak BelumLunas", Not t.BelumLunas)
        Cek(sb, gagal, "Default: Pembayaran kosong & StatusWa tanpa_wa", New TransaksiItem().Pembayaran.Count = 0 AndAlso New TransaksiItem().StatusWa = TrxKonstanta.WaTanpa)

        sb.AppendLine(If(gagal = 0, "SEMUA UJI LULUS", gagal & " UJI GAGAL"))
        Return sb.ToString()
    End Function

    Private Sub Cek(sb As System.Text.StringBuilder, ByRef gagal As Integer, nama As String, kondisi As Boolean)
        If kondisi Then
            sb.AppendLine("OK     " & nama)
        Else
            gagal += 1
            sb.AppendLine("GAGAL  " & nama)
        End If
    End Sub
End Module