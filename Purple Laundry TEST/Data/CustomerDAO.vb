Imports MySql.Data.MySqlClient

Module CustomerDAO
    ' 1. READ: Ambil semua data pelanggan
    Public Function getAllCustomer() As List(Of Customermdl)
        Dim daftarCustomer As New List(Of Customermdl)()
        Dim query As String = "SELECT id_pelanggan, nama, hp, alamat FROM pelanggan ORDER BY id_pelanggan DESC"

        Using conn As MySqlConnection = getconn()
            conn.Open()
            Using cmd As New MySqlCommand(query, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim cust As New Customermdl With {
                            .Id = Convert.ToInt32(reader("id_pelanggan")),
                            .Nama = If(IsDBNull(reader("nama")), "-", reader("nama").ToString()),
                            .No_hp = If(IsDBNull(reader("hp")), "-", reader("hp").ToString()),
                            .Alamat = If(IsDBNull(reader("alamat")), "-", reader("alamat").ToString())
                        }
                        daftarCustomer.Add(cust)
                    End While
                End Using
            End Using
        End Using

        Return daftarCustomer
    End Function
End Module
