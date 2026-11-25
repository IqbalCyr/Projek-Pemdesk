Public Class StokMenipisModel
    Public Property NamaBahan As String
    Public Property StokSekarang As Double
    Public Property StokMaksimal As Double
    Public Property Satuan As String

    Public ReadOnly Property PersentaseSisa As Integer
        Get
            If StokMaksimal <= 0 Then Return 0
            Return Math.Min(100, Math.Max(0, CInt((StokSekarang / StokMaksimal) * 100)))
        End Get
    End Property
End Class