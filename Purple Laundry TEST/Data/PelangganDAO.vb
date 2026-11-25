Public Class PelangganRingkasanModel
    Public Property TotalPelanggan As Integer
    Public Property PelangganBaru7Hari As Integer
    Public Property PelangganAktif30Hari As Integer
    Public Property RataRataOrder7Hari As Double
End Class

Public Class PelangganItemModel
    Public Property IdPelanggan As Integer
    Public Property Nama As String
    Public Property Telepon As String
    Public Property Alamat As String
    Public Property TotalPesanan As Integer
    Public Property TerakhirOrder As DateTime?
    Public Property Status As String
End Class

'Public NotInheritable Class PelangganDAO
'    Public Shared Function AmbilRingkasan() As PelangganRingkasanModel
'        ' Ganti dengan query SQL / MySqlCommand ke tabel pelanggan & transaksi
'        Return New PelangganRingkasanModel With {
'            .TotalPelanggan = 24,
'            .PelangganBaru7Hari = 5,
'            .PelangganAktif30Hari = 19,
'            .RataRataOrder7Hari = 1.6
'        }
'    End Function

'    Public Shared Function AmbilSemuaPelanggan() As List(Of PelangganItemModel)
'        ' Ganti dengan query SELECT dari database MySQL
'        Return New List(Of PelangganItemModel) From {
'            New PelangganItemModel With {.IdPelanggan = 1, .Nama = "Siti Rahma", .Telepon = "0812-3456-7801", .Alamat = "Jl. Mawar No. 12, Gubeng", .TotalPesanan = 18, .TerakhirOrder = DateTime.Today, .Status = "Aktif"},
'            New PelangganItemModel With {.IdPelanggan = 2, .Nama = "Budi Santoso", .Telepon = "0813-2200-4512", .Alamat = "Jl. Melati No. 7, Tegalsari", .TotalPesanan = 11, .TerakhirOrder = DateTime.Today, .Status = "Aktif"},
'            New PelangganItemModel With {.IdPelanggan = 3, .Nama = "Dewi Lestari", .Telepon = "0857-9012-3345", .Alamat = "Jl. Kenanga No. 3, Wonokromo", .TotalPesanan = 6, .TerakhirOrder = New DateTime(2026, 11, 22), .Status = "Aktif"},
'            New PelangganItemModel With {.IdPelanggan = 4, .Nama = "Andi Pratama", .Telepon = "0821-7788-1209", .Alamat = "Jl. Anggrek No. 21, Rungkut", .TotalPesanan = 2, .TerakhirOrder = New DateTime(2026, 11, 24), .Status = "Baru"},
'            New PelangganItemModel With {.IdPelanggan = 5, .Nama = "Rina Wulandari", .Telepon = "0878-4501-9923", .Alamat = "Jl. Dahlia No. 5, Sukolilo", .TotalPesanan = 9, .TerakhirOrder = New DateTime(2026, 11, 15), .Status = "Aktif"},
'            New PelangganItemModel With {.IdPelanggan = 6, .Nama = "Hendra Wijaya", .Telepon = "0819-3344-5566", .Alamat = "Jl. Cempaka No. 18, Gayungan", .TotalPesanan = 4, .TerakhirOrder = New DateTime(2026, 10, 2), .Status = "Tidak aktif"}
'        }
'    End Function
End Class