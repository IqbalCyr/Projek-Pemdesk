Imports MySql.Data.MySqlClient

' =====================================================================
'  UsersDAO.vb  (versi perbaikan)
'  Perubahan dibanding versi lama:
'   B1/B2 : verifikasi sandi lewat PasswordHelper.Verify (bcrypt + fallback
'           legacy, PEKA huruf besar/kecil)
'   B4    : akun nonaktif (is_active = 0) ditolak saat login
'   B5    : koneksi dibuka di dalam Try dan ditutup otomatis (Using)
'   B7    : fungsi bertipe kembali eksplisit "As Kasir"
'   F1b   : sandi TEKS BIASA lama (mis. "123456") otomatis di-upgrade ke bcrypt
'           setelah login sukses. Nilai berawalan "$2" (termasuk hash palsu
'           admin) SENGAJA tidak di-upgrade; ganti lewat menu Reset Sandi.
'  Pesan yang ditampilkan ke pengguna untuk kasus lama TIDAK diubah.
' =====================================================================
Module UsersDAO

    Function cekloginkasir(nama As String, password As String) As Kasir
        Dim kasirAktif As Kasir = Nothing
        Dim idUpgrade As Integer = 0   ' > 0 bila sandi legacy perlu di-upgrade setelah koneksi ditutup

        Try
            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then
                    MessageBox.Show("gagal mengambil data : koneksi database tidak tersedia")
                    Return Nothing
                End If

                conn.Open()

                Dim querry As String =
                    "SELECT id_pengguna, username, nama_lengkap, no_hp, password, alamat, role, is_active " &
                    "FROM pengguna WHERE username = @nama;"

                Using cmd As New MySqlCommand(querry, conn)
                    cmd.Parameters.AddWithValue("@nama", nama)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim aktif As Boolean = Convert.ToBoolean(reader("is_active"))
                            Dim passdb As String = reader("password").ToString()

                            If Not aktif Then
                                MsgBox("Akun Anda dinonaktifkan. Hubungi admin.")
                            ElseIf Not PasswordHelper.Verify(password, passdb) Then
                                MsgBox("Kata sandi salah!!!")
                            Else
                                ' Tandai untuk upgrade hash (dikerjakan setelah reader & koneksi ditutup).
                                If PasswordHelper.ButuhRehash(passdb) AndAlso
                                   Not passdb.StartsWith("$2", StringComparison.Ordinal) Then
                                     idUpgrade = Convert.ToInt32(reader("id_pengguna"))
                                End If

                                ' Hash/sandi sengaja TIDAK disimpan di objek sesi.
                                kasirAktif = New Kasir(
                                    Convert.ToInt32(reader("id_pengguna")),
                                    reader("username").ToString(),
                                    String.Empty,
                                    reader("role").ToString(),
                                    reader("nama_lengkap").ToString(),
                                    reader("no_hp").ToString(),
                                    reader("alamat").ToString()
                                )
                            End If
                        Else
                            MsgBox("Nama Akun tersebut tidak terdaftar!!!")
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("gagal mengambil data :" & ex.Message)
            kasirAktif = Nothing
        End Try

        ' Upgrade hash legacy -> bcrypt. Gagal tidak boleh menggagalkan login.
        If kasirAktif IsNot Nothing AndAlso idUpgrade > 0 Then
            Try
                UserAdminDAO.UpgradeHash(idUpgrade, PasswordHelper.Hash(password))
            Catch
                ' diabaikan: login tetap sukses, upgrade dicoba lagi di login berikutnya
            End Try
        End If

        Return kasirAktif
    End Function

End Module