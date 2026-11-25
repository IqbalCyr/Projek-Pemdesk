Public Class DashboardPeriodeModel
    Public Property SubJudulGrafik As String
    Public Property KeteranganPelanggan As String
    Public Property LabelSumbuX As String() = Array.Empty(Of String)()
    Public Property DataPemasukanRibu As Integer() = Array.Empty(Of Integer)()
    Public Property DataPengeluaranRibu As Integer() = Array.Empty(Of Integer)()
    Public Property JumlahDalamProses As Integer
    Public Property JumlahDiambil As Integer
    Public Property TotalPelangganUnik As Integer

    ' Properti turunan (otomatis terhitung dari data)
    Public ReadOnly Property TotalPemasukan As Long
        Get
            Return CLng(DataPemasukanRibu.Sum()) * 1000L
        End Get
    End Property

    Public ReadOnly Property TotalPengeluaran As Long
        Get
            Return CLng(DataPengeluaranRibu.Sum()) * 1000L
        End Get
    End Property

    Public ReadOnly Property LabaBersih As Long
        Get
            Return TotalPemasukan - TotalPengeluaran
        End Get
    End Property

    Public ReadOnly Property TotalPesanan As Integer
        Get
            Return JumlahDalamProses + JumlahDiambil
        End Get
    End Property
End Class