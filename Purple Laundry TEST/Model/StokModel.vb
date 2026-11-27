Public NotInheritable Class StokModel
    Public Class BarangStokItem
        Public Property IdStok As Integer
        Public Property NamaBarang As String
        Public Property Satuan As String
        Public Property Qty As Decimal
        Public Property MinStok As Decimal
        Public Property HargaBeliTerakhir As Decimal
        Public Property IsActive As Boolean

        Public ReadOnly Property IsMenipis As Boolean
            Get
                Return Qty < MinStok
            End Get
        End Property
    End Class

    Public Class ItemPembelianInput
        Public Property IdStok As Integer
        Public Property NamaBarang As String
        Public Property Satuan As String
        Public Property Qty As Decimal
        Public Property HargaSatuan As Decimal

        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Math.Round(Qty * HargaSatuan, 2)
            End Get
        End Property
    End Class

    Public Class StokLogItem
        Public Property IdLog As Integer
        Public Property IdStok As Integer
        Public Property NamaBarang As String
        Public Property Satuan As String
        Public Property Tipe As String
        Public Property Qty As Decimal
        Public Property IdTransaksi As Integer?
        Public Property IdExpenseDetail As Integer?
        Public Property NamaUser As String
        Public Property Tanggal As DateTime
        Public Property Keterangan As String
    End Class

    Public Class PemakaianLayananItem
        Public Property IdStok As Integer
        Public Property NamaLayanan As String
        Public Property UnitLayanan As String
        Public Property QtyPerUnit As Decimal
    End Class
End Class