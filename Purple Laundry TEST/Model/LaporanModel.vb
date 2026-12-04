Public NotInheritable Class LaporanModel

    ''' <summary>Satu baris di tabel Laporan (pemasukan ATAU pengeluaran).</summary>
    Public Class LaporanBaris
        Public Property Transaksi As String          ' no nota / kode pembelian
        Public Property Tanggal As DateTime
        Public Property Jenis As String              ' "Pemasukan" | "Pengeluaran"
        Public Property Item As String
        Public Property Jumlah As String             ' mis. "5 kg", "20 liter"
        Public Property SubTotal As Decimal?
        Public Property Total As Decimal?            ' hanya terisi di baris pertama tiap nota
        Public Property Urut As Integer              ' urutan detail dalam satu nota
    End Class

    Public Class LaporanRingkasan
        Public Property TotalPemasukan As Decimal
        Public Property TotalPengeluaran As Decimal
        Public ReadOnly Property LabaBersih As Decimal
            Get
                Return TotalPemasukan - TotalPengeluaran
            End Get
        End Property
    End Class

End Class
