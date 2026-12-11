Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient

' =====================================================================
'  UserAdminDAO.vb
'  Akses data untuk menu Kelola User (tabel `users`).
'
'  Prinsip:
'   - Semua query berparameter, koneksi lewat Using, error tidak pernah
'     dilempar ke UI: hasil dikembalikan sebagai HasilAksi, detail teknis
'     ada di UserAdminDAO.TerakhirError.
'   - Semua fungsi pengelolaan hanya boleh dipanggil oleh admin yang
'     sedang login (KasirAktif.Role = "admin") -> defense in depth.
'   - Pemeriksaan "admin aktif terakhir" dilakukan DI DALAM transaksi
'     dengan SELECT ... FOR UPDATE agar aman dari balapan.
'   - Kata sandi tidak pernah dibaca/dikembalikan; hanya ditulis (hash).
' =====================================================================

Friend Enum HasilAksi
    Sukses
    DataTidakValid          ' detail: TerakhirError
    UsernameDuplikat
    DitolakSelfLockout      ' menonaktifkan / menurunkan role akun sendiri
    DitolakAdminTerakhir    ' akan menyisakan 0 admin aktif
    DitolakBukanAdmin       ' pemanggil bukan admin
    TidakDitemukan
    GagalDB                 ' detail: TerakhirError
End Enum

Friend Module UserAdminDAO

    ''' <summary>Panjang minimum kata sandi (dipakai juga oleh dialog agar konsisten).</summary>
    Friend Const MinPanjangSandi As Integer = 6

    ''' <summary>Detail pesan error terakhir (DB / validasi). Kosong bila tidak ada.</summary>
    Friend TerakhirError As String = String.Empty

    Private ReadOnly PolaUsername As New Regex("^[A-Za-z0-9_.-]{3,50}$", RegexOptions.Compiled)
    Private ReadOnly PolaNoHp As New Regex("^[0-9+\-\s]*$", RegexOptions.Compiled)

#Region "Pesan untuk UI"

    ''' <summary>Teks siap tampil untuk hasil aksi (toast / label error).</summary>
    Friend Function PesanHasil(h As HasilAksi) As String
        Select Case h
            Case HasilAksi.Sukses
                Return String.Empty
            Case HasilAksi.UsernameDuplikat
                Return "Username sudah digunakan oleh user lain."
            Case HasilAksi.DitolakSelfLockout
                Return "Anda tidak dapat menonaktifkan atau menurunkan role akun yang sedang Anda gunakan."
            Case HasilAksi.DitolakAdminTerakhir
                Return "Minimal harus ada satu admin aktif."
            Case HasilAksi.DitolakBukanAdmin
                Return "Hanya admin yang dapat mengelola user."
            Case HasilAksi.TidakDitemukan
                Return "User tidak ditemukan (data mungkin sudah berubah). Muat ulang daftar."
            Case HasilAksi.DataTidakValid
                Return TerakhirError
            Case Else
                Return "Gagal menyimpan ke database: " & TerakhirError
        End Select
    End Function

#End Region

#Region "Baca"

    ''' <summary>
    ''' Semua user + agregasi aktivitas, urut: aktif dulu, admin dulu, nama A-Z.
    ''' Mengembalikan Nothing bila gagal (lihat TerakhirError).
    ''' </summary>
    Friend Function AmbilSemuaUser() As List(Of UserRow)
        TerakhirError = String.Empty
        If Not PemanggilAdmin() Then
            TerakhirError = PesanHasil(HasilAksi.DitolakBukanAdmin)
            Return Nothing
        End If

        Dim hasil As New List(Of UserRow)()
        Try
            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then
                    TerakhirError = "Koneksi database tidak tersedia."
                    Return Nothing
                End If
                conn.Open()

                Dim sql As String =
                    "SELECT u.id_pengguna AS id_user, u.username, u.nama_lengkap, u.no_hp, u.alamat, u.role, u.is_active, u.created_at, " &
                    "  (SELECT COUNT(*) FROM transaksi  t WHERE t.id_pengguna = u.id_pengguna) AS jml_nota, " &
                    "  (SELECT COUNT(*) FROM pembayaran p WHERE p.id_pengguna = u.id_pengguna) AS jml_bayar, " &
                    "  (SELECT COUNT(*) FROM pengeluaran e WHERE e.id_pengguna = u.id_pengguna) AS jml_expense " &
                    "FROM pengguna u " &
                    "ORDER BY u.is_active DESC, u.role ASC, u.nama_lengkap ASC;"

                Using cmd As New MySqlCommand(sql, conn)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        While rd.Read()
                            Dim u As New UserRow()
                            u.IdUser = Convert.ToInt32(rd("id_user"))
                            u.Username = rd("username").ToString()
                            u.NamaLengkap = rd("nama_lengkap").ToString()
                            u.NoHp = TeksAtauKosong(rd("no_hp"))
                            u.Alamat = TeksAtauKosong(rd("alamat"))
                            u.Role = rd("role").ToString().ToLowerInvariant()
                            u.IsActive = Convert.ToBoolean(rd("is_active"))
                            u.CreatedAt = Convert.ToDateTime(rd("created_at"))
                            u.JmlNota = Convert.ToInt32(rd("jml_nota"))
                            u.JmlBayar = Convert.ToInt32(rd("jml_bayar"))
                            u.JmlExpense = Convert.ToInt32(rd("jml_expense"))
                            hasil.Add(u)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            TerakhirError = ex.Message
            Return Nothing
        End Try

        Return hasil
    End Function

    ''' <summary>Jumlah admin aktif (tidak menghitung kecualiId). -1 bila gagal.</summary>
    Friend Function JumlahAdminAktif(Optional kecualiId As Integer = 0) As Integer
        TerakhirError = String.Empty
        Try
            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then
                    TerakhirError = "Koneksi database tidak tersedia."
                    Return -1
                End If
                conn.Open()
                Return HitungAdminAktif(conn, Nothing, kecualiId, False)
            End Using
        Catch ex As Exception
            TerakhirError = ex.Message
            Return -1
        End Try
    End Function

#End Region

#Region "Tulis"

    ''' <summary>Tambah user baru (aktif). Sandi di-hash di sini. Mengisi u.IdUser bila sukses.</summary>
    Friend Function TambahUser(u As UserRow, sandiPlain As String) As HasilAksi
        TerakhirError = String.Empty
        If Not PemanggilAdmin() Then Return HasilAksi.DitolakBukanAdmin

        Dim galat As String = ValidasiProfil(u)
        If galat.Length = 0 AndAlso (sandiPlain Is Nothing OrElse sandiPlain.Length < MinPanjangSandi) Then
            galat = "Kata sandi minimal " & MinPanjangSandi & " karakter."
        End If
        If galat.Length > 0 Then
            TerakhirError = galat
            Return HasilAksi.DataTidakValid
        End If

        Try
            Dim hash As String = PasswordHelper.Hash(sandiPlain)

            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then
                    TerakhirError = "Koneksi database tidak tersedia."
                    Return HasilAksi.GagalDB
                End If
                conn.Open()

                Dim sql As String =
                    "INSERT INTO pengguna (username, nama_lengkap, no_hp, password, alamat, role, is_active) " &
                    "VALUES (@username, @nama, @hp, @hash, @alamat, @role, 1);"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", u.Username.Trim())
                    cmd.Parameters.AddWithValue("@nama", u.NamaLengkap.Trim())
                    cmd.Parameters.AddWithValue("@hp", NilaiAtauNull(u.NoHp))
                    cmd.Parameters.AddWithValue("@hash", hash)
                    cmd.Parameters.AddWithValue("@alamat", NilaiAtauNull(u.Alamat))
                    cmd.Parameters.AddWithValue("@role", RoleBersih(u))
                    cmd.ExecuteNonQuery()
                    u.IdUser = Convert.ToInt32(cmd.LastInsertedId)
                End Using
            End Using
            Return HasilAksi.Sukses
        Catch ex As MySqlException When ex.Number = 1062
            Return HasilAksi.UsernameDuplikat
        Catch ex As Exception
            TerakhirError = ex.Message
            Return HasilAksi.GagalDB
        End Try
    End Function

    ''' <summary>
    ''' Ubah profil & role (BUKAN sandi, BUKAN status aktif).
    ''' Menolak: menurunkan role akun sendiri, menurunkan admin aktif terakhir.
    ''' </summary>
    Friend Function UbahUser(u As UserRow, idPemanggil As Integer) As HasilAksi
        TerakhirError = String.Empty
        If Not PemanggilAdmin() Then Return HasilAksi.DitolakBukanAdmin

        Dim galat As String = ValidasiProfil(u)
        If galat.Length > 0 Then
            TerakhirError = galat
            Return HasilAksi.DataTidakValid
        End If

        Try
            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then
                    TerakhirError = "Koneksi database tidak tersedia."
                    Return HasilAksi.GagalDB
                End If
                conn.Open()

                Using tx As MySqlTransaction = conn.BeginTransaction()
                    Dim roleLama As String = Nothing
                    Dim aktifLama As Boolean = False
                    If Not BacaRoleStatus(conn, tx, u.IdUser, roleLama, aktifLama) Then
                        Return HasilAksi.TidakDitemukan
                    End If

                    Dim roleBaru As String = RoleBersih(u)
                    Dim menurunkanAdmin As Boolean = (roleLama = "admin" AndAlso roleBaru <> "admin")

                    If menurunkanAdmin Then
                        If u.IdUser = idPemanggil Then Return HasilAksi.DitolakSelfLockout
                        If aktifLama AndAlso HitungAdminAktif(conn, tx, u.IdUser, True) = 0 Then
                            Return HasilAksi.DitolakAdminTerakhir
                        End If
                    End If

                    Dim sql As String =
                        "UPDATE pengguna SET username=@username, nama_lengkap=@nama, no_hp=@hp, " &
                        "alamat=@alamat, role=@role WHERE id_pengguna=@id;"
                    Using cmd As New MySqlCommand(sql, conn, tx)
                        cmd.Parameters.AddWithValue("@username", u.Username.Trim())
                        cmd.Parameters.AddWithValue("@nama", u.NamaLengkap.Trim())
                        cmd.Parameters.AddWithValue("@hp", NilaiAtauNull(u.NoHp))
                        cmd.Parameters.AddWithValue("@alamat", NilaiAtauNull(u.Alamat))
                        cmd.Parameters.AddWithValue("@role", roleBaru)
                        cmd.Parameters.AddWithValue("@id", u.IdUser)
                        cmd.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                End Using
            End Using
            Return HasilAksi.Sukses
        Catch ex As MySqlException When ex.Number = 1062
            Return HasilAksi.UsernameDuplikat
        Catch ex As Exception
            TerakhirError = ex.Message
            Return HasilAksi.GagalDB
        End Try
    End Function

    ''' <summary>Ganti sandi user (di-hash di sini). Tidak membuka sandi lama.</summary>
    Friend Function ResetSandi(idUser As Integer, sandiPlain As String) As HasilAksi
        TerakhirError = String.Empty
        If Not PemanggilAdmin() Then Return HasilAksi.DitolakBukanAdmin

        If sandiPlain Is Nothing OrElse sandiPlain.Length < MinPanjangSandi Then
            TerakhirError = "Kata sandi minimal " & MinPanjangSandi & " karakter."
            Return HasilAksi.DataTidakValid
        End If

        Try
            Dim hash As String = PasswordHelper.Hash(sandiPlain)

            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then
                    TerakhirError = "Koneksi database tidak tersedia."
                    Return HasilAksi.GagalDB
                End If
                conn.Open()

                Using cmd As New MySqlCommand("UPDATE pengguna SET password=@hash WHERE id_pengguna=@id;", conn)
                    cmd.Parameters.AddWithValue("@hash", hash)
                    cmd.Parameters.AddWithValue("@id", idUser)
                    If cmd.ExecuteNonQuery() = 0 Then Return HasilAksi.TidakDitemukan
                End Using
            End Using
            Return HasilAksi.Sukses
        Catch ex As Exception
            TerakhirError = ex.Message
            Return HasilAksi.GagalDB
        End Try
    End Function

    ''' <summary>
    ''' Aktifkan / nonaktifkan akun. Menolak menonaktifkan akun sendiri dan
    ''' admin aktif terakhir. Mengaktifkan kembali selalu diizinkan.
    ''' </summary>
    Friend Function SetAktif(idUser As Integer, aktif As Boolean, idPemanggil As Integer) As HasilAksi
        TerakhirError = String.Empty
        If Not PemanggilAdmin() Then Return HasilAksi.DitolakBukanAdmin
        If Not aktif AndAlso idUser = idPemanggil Then Return HasilAksi.DitolakSelfLockout

        Try
            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then
                    TerakhirError = "Koneksi database tidak tersedia."
                    Return HasilAksi.GagalDB
                End If
                conn.Open()

                Using tx As MySqlTransaction = conn.BeginTransaction()
                    Dim roleLama As String = Nothing
                    Dim aktifLama As Boolean = False
                    If Not BacaRoleStatus(conn, tx, idUser, roleLama, aktifLama) Then
                        Return HasilAksi.TidakDitemukan
                    End If

                    If Not aktif AndAlso roleLama = "admin" AndAlso aktifLama Then
                        If HitungAdminAktif(conn, tx, idUser, True) = 0 Then
                            Return HasilAksi.DitolakAdminTerakhir
                        End If
                    End If

                    Using cmd As New MySqlCommand("UPDATE pengguna SET is_active=@aktif WHERE id_pengguna=@id;", conn, tx)
                        cmd.Parameters.AddWithValue("@aktif", If(aktif, 1, 0))
                        cmd.Parameters.AddWithValue("@id", idUser)
                        cmd.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                End Using
            End Using
            Return HasilAksi.Sukses
        Catch ex As Exception
            TerakhirError = ex.Message
            Return HasilAksi.GagalDB
        End Try
    End Function

    ''' <summary>
    ''' Simpan hash baru hasil migrasi sandi legacy (dipanggil dari login SETELAH
    ''' verifikasi sukses; karena itu tanpa pemeriksaan peran pemanggil).
    ''' Gagal diam-diam: tidak boleh menggagalkan login.
    ''' </summary>
    Friend Sub UpgradeHash(idUser As Integer, hashBaru As String)
        TerakhirError = String.Empty
        If String.IsNullOrEmpty(hashBaru) Then Return
        Try
            Using conn As MySqlConnection = getconn()
                If conn Is Nothing Then Return
                conn.Open()
                Using cmd As New MySqlCommand("UPDATE pengguna SET password=@hash WHERE id_pengguna=@id;", conn)
                    cmd.Parameters.AddWithValue("@hash", hashBaru)
                    cmd.Parameters.AddWithValue("@id", idUser)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            TerakhirError = ex.Message
        End Try
    End Sub

#End Region

#Region "Privat"

    Private Function PemanggilAdmin() As Boolean
        Return KasirAktif IsNot Nothing AndAlso
               String.Equals(KasirAktif.Role, "admin", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Validasi sisi-server untuk Nama/Username/No HP. "" = valid.</summary>
    Private Function ValidasiProfil(u As UserRow) As String
        If u Is Nothing Then Return "Data user kosong."

        Dim nama As String = If(u.NamaLengkap, String.Empty).Trim()
        If nama.Length = 0 Then Return "Nama lengkap wajib diisi."
        If nama.Length > 100 Then Return "Nama lengkap maksimal 100 karakter."

        Dim uname As String = If(u.Username, String.Empty).Trim()
        If Not PolaUsername.IsMatch(uname) Then
            Return "Username 3-50 karakter: huruf, angka, titik, strip, atau underscore tanpa spasi."
        End If

        Dim hp As String = If(u.NoHp, String.Empty).Trim()
        If hp.Length > 20 OrElse Not PolaNoHp.IsMatch(hp) Then Return "Nomor HP tidak valid."

        Return String.Empty
    End Function

    Private Function RoleBersih(u As UserRow) As String
        Return If(u.IsAdmin, "admin", "kasir")
    End Function

    ''' <summary>Baca role & status satu user dengan kunci baris (FOR UPDATE). False bila tak ada.</summary>
    Private Function BacaRoleStatus(conn As MySqlConnection, tx As MySqlTransaction, idUser As Integer,
                                    ByRef role As String, ByRef aktif As Boolean) As Boolean
        Using cmd As New MySqlCommand("SELECT role, is_active FROM pengguna WHERE id_pengguna=@id FOR UPDATE;", conn, tx)
            cmd.Parameters.AddWithValue("@id", idUser)
            Using rd As MySqlDataReader = cmd.ExecuteReader()
                If Not rd.Read() Then Return False
                role = rd("role").ToString().ToLowerInvariant()
                aktif = Convert.ToBoolean(rd("is_active"))
                Return True
            End Using
        End Using
    End Function

    ''' <summary>Hitung admin aktif selain kecualiId. kunci=True menambah FOR UPDATE (dalam transaksi).</summary>
    Private Function HitungAdminAktif(conn As MySqlConnection, tx As MySqlTransaction,
                                      kecualiId As Integer, kunci As Boolean) As Integer
        Dim sql As String =
            "SELECT COUNT(*) FROM pengguna WHERE role='admin' AND is_active=1 AND id_pengguna <> @kecuali" &
            If(kunci, " FOR UPDATE;", ";")
        Using cmd As New MySqlCommand(sql, conn, tx)
            cmd.Parameters.AddWithValue("@kecuali", kecualiId)
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    Private Function NilaiAtauNull(teks As String) As Object
        If String.IsNullOrWhiteSpace(teks) Then Return DBNull.Value
        Return teks.Trim()
    End Function

    Private Function TeksAtauKosong(nilai As Object) As String
        If nilai Is Nothing OrElse nilai Is DBNull.Value Then Return String.Empty
        Return nilai.ToString()
    End Function

#End Region

End Module