Public Class LayananModel
    Public Class LayananRingkasanModel
        Public Property LayananAktif As Integer
        Public Property LayananNonaktif As Integer
        Public Property LayananExpress As Integer
    End Class

    Public Class LayananItemModel
        Public Property IdLayanan As Integer
        Public Property NamaLayanan As String
        Public Property Unit As String
        Public Property Harga As Decimal
        Public Property IsExpress As Boolean
        Public Property HargaExpress As Decimal?
        Public Property EstimasiHari As Integer
        Public Property EstimasiExpressHari As Integer?
        Public Property IsActive As Boolean

        Public ReadOnly Property Kategori As String
            Get
                Select Case If(Unit, "").Trim().ToLowerInvariant()
                    Case "kg"
                        Return "Kiloan"
                    Case "pcs"
                        Return "Satuan"
                    Case "m2", "m²"
                        Return "Luas"
                    Case Else
                        Return "Lainnya"
                End Select
            End Get
        End Property

        Public ReadOnly Property StatusTeks As String
            Get
                Return If(IsActive, "Aktif", "Nonaktif")
            End Get
        End Property
    End Class

    Public Class LayananBahanItemModel
        Public Property IdStok As Integer
        Public Property NamaBarang As String
        Public Property Satuan As String
        Public Property QtyPerUnit As Decimal
    End Class
End Class