Imports System.Text
Imports System.Text.RegularExpressions

' =====================================================================
'  PasswordHelper.vb
'  Hash & verifikasi kata sandi untuk tabel `users`.
'
'  Prasyarat : NuGet "BCrypt.Net-Next" (Install-Package BCrypt.Net-Next)
'
'  Strategi  :
'   - Sandi BARU selalu disimpan sebagai hash bcrypt (60 karakter).
'   - Verifikasi mendukung data LAMA:
'       * hash bcrypt valid  -> BCrypt.Verify
'       * selain itu (teks biasa seperti "123456", atau hash palsu admin
'         yang panjangnya 59 karakter) -> perbandingan teks, PEKA huruf
'         besar/kecil, waktu-konstan.
'   - ButuhRehash() memberi tahu pemanggil (login) bahwa sandi tersimpan
'     masih format lama dan sebaiknya di-upgrade setelah login sukses.
' =====================================================================
Friend Module PasswordHelper

    ' Work factor 11 = ~250 ms per hash di PC kasir biasa; cukup aman, tidak terasa lambat.
    Private Const WorkFactor As Integer = 11

    ' Format bcrypt valid: $2a$/$2b$/$2x$/$2y$ + cost 2 digit + 53 karakter (22 salt + 31 hash).
    ' Hash palsu admin ($2y$10$ + 52 karakter) SENGAJA tidak lolos pola ini.
    Private ReadOnly PolaBcrypt As New Regex("^\$2[abxy]\$\d{2}\$[./A-Za-z0-9]{53}$", RegexOptions.Compiled)

    ''' <summary>Buat hash bcrypt dari sandi teks biasa.</summary>
    ''' <exception cref="ArgumentException">Sandi kosong.</exception>
    Friend Function Hash(plain As String) As String
        If String.IsNullOrEmpty(plain) Then
            Throw New ArgumentException("Kata sandi tidak boleh kosong.", NameOf(plain))
        End If
        Return Global.BCrypt.Net.BCrypt.HashPassword(plain, WorkFactor)
    End Function

    ''' <summary>
    ''' Cocokkan sandi yang diketik dengan nilai di kolom users.password.
    ''' Tidak pernah melempar exception; data rusak dianggap tidak cocok.
    ''' </summary>
    Friend Function Verify(plain As String, tersimpan As String) As Boolean
        If String.IsNullOrEmpty(plain) OrElse String.IsNullOrEmpty(tersimpan) Then Return False

        If LaBcryptValid(tersimpan) Then
            Try
                Return Global.BCrypt.Net.BCrypt.Verify(plain, tersimpan)
            Catch
                Return False
            End Try
        End If

        ' Jalur legacy: teks biasa, peka huruf besar/kecil (memperbaiki bug OrdinalIgnoreCase).
        Return SamaPersis(plain, tersimpan)
    End Function

    ''' <summary>True bila nilai tersimpan BUKAN bcrypt valid (perlu di-upgrade setelah login sukses).</summary>
    Friend Function ButuhRehash(tersimpan As String) As Boolean
        Return Not LaBcryptValid(tersimpan)
    End Function

    ' ---------------------------------------------------------------
    '  Privat
    ' ---------------------------------------------------------------
    Private Function LaBcryptValid(nilai As String) As Boolean
        If String.IsNullOrEmpty(nilai) Then Return False
        Return PolaBcrypt.IsMatch(nilai)
    End Function

    ''' <summary>Perbandingan Ordinal, waktu-konstan (tidak bocor lewat lama proses).</summary>
    Private Function SamaPersis(a As String, b As String) As Boolean
        Dim ba As Byte() = Encoding.UTF8.GetBytes(a)
        Dim bb As Byte() = Encoding.UTF8.GetBytes(b)

        Dim selisih As Integer = ba.Length Xor bb.Length
        Dim n As Integer = Math.Min(ba.Length, bb.Length)
        For i As Integer = 0 To n - 1
            selisih = selisih Or (CInt(ba(i)) Xor CInt(bb(i)))
        Next
        Return selisih = 0
    End Function

End Module