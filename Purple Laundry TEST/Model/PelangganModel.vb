Public Module PelangganModel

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
        Public Property IsActive As Boolean
        Public Property Catatan As String
    End Class

End Module