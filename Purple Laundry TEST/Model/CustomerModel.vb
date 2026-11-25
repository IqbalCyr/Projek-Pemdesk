Module CustomerModel
    Public Class Customermdl
        Private _id As Integer
        Private _nama As String
        Private _no_hp As String
        Private _alamat As String
        Private _is_active As Boolean

        Public Property Id As Integer
            Get
                Return _id
            End Get
            Set(value As Integer)
                _id = value
            End Set
        End Property
        Public Property Nama As String
            Get
                Return _nama
            End Get
            Set(value As String)
                _nama = value
            End Set
        End Property
        Public Property No_hp As String
            Get
                Return _no_hp
            End Get
            Set(value As String)
                _no_hp = value
            End Set
        End Property
        Public Property Alamat As String
            Get
                Return _alamat
            End Get
            Set(value As String)
                _alamat = value
            End Set
        End Property
        Public Property Is_active As Boolean
            Get
                Return _is_active
            End Get
            Set(value As Boolean)
                _is_active = value
            End Set
        End Property

        Public Sub New()

        End Sub
        Public Sub New(id As Integer, nama As String, no_telepon As String, alamat As String, is_active As Boolean)
            _id = id
            _nama = nama
            _no_hp = no_telepon
            _alamat = alamat
            _is_active = is_active
        End Sub
    End Class

End Module
