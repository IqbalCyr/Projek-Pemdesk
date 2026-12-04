Imports System.Globalization

' =====================================================================
'  UserModelAdmin.vb
'  DTO satu baris user untuk menu Kelola User (hasil query users +
'  agregasi aktivitas). Hanya data & logika tampilan ringan; tidak
'  menyentuh database dan TIDAK menyimpan kata sandi/hash.
' =====================================================================
Friend Class UserRow

    Private Shared ReadOnly KulturId As New CultureInfo("id-ID")

#Region "Data kolom tabel users"
    Public Property IdUser As Integer
    Public Property Username As String = String.Empty
    Public Property NamaLengkap As String = String.Empty
    Public Property NoHp As String = String.Empty          ' "" bila NULL di DB
    Public Property Alamat As String = String.Empty        ' "" bila NULL di DB
    Public Property Role As String = "kasir"               ' "admin" | "kasir"
    Public Property IsActive As Boolean = True
    Public Property CreatedAt As Date = Date.Now
#End Region

#Region "Agregasi aktivitas (tabel transaksi / pembayaran / expense)"
    Public Property JmlNota As Integer
    Public Property JmlBayar As Integer
    Public Property JmlExpense As Integer
#End Region

#Region "Properti turunan untuk tampilan"

    Public ReadOnly Property IsAdmin As Boolean
        Get
            Return String.Equals(Role, "admin", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    ''' <summary>"Admin" atau "Kasir" (teks pada badge).</summary>
    Public ReadOnly Property LabelRole As String
        Get
            Return If(IsAdmin, "Admin", "Kasir")
        End Get
    End Property

    ''' <summary>Contoh: "23 Nov 2026".</summary>
    Public ReadOnly Property TanggalDibuatTeks As String
        Get
            Return CreatedAt.ToString("dd MMM yyyy", KulturId)
        End Get
    End Property

    ''' <summary>
    ''' Ringkasan kolom "Aktivitas Sistem" (aturan 7.3): hanya bagian yang
    ''' bernilai > 0, urutan prioritas sesuai role, maksimum 2 bagian.
    ''' Admin : nota - pembelian stok - pembayaran
    ''' Kasir : nota - pembayaran     - pembelian stok
    ''' Kosong semua -> "Belum ada transaksi".
    ''' </summary>
    Public ReadOnly Property RingkasanAktivitas As String
        Get
            Dim nota As String = If(JmlNota > 0, JmlNota.ToString(KulturId) & " nota input", Nothing)
            Dim stok As String = If(JmlExpense > 0, JmlExpense.ToString(KulturId) & " pembelian stok", Nothing)
            Dim bayar As String = If(JmlBayar > 0, JmlBayar.ToString(KulturId) & " pembayaran diterima", Nothing)

            Dim urutan As String() =
                If(IsAdmin, New String() {nota, stok, bayar}, New String() {nota, bayar, stok})

            Dim bagian As New List(Of String)()
            For Each teks As String In urutan
                If teks IsNot Nothing Then bagian.Add(teks)
                If bagian.Count = 2 Then Exit For
            Next

            If bagian.Count = 0 Then Return "Belum ada transaksi"
            Return String.Join(" • ", bagian)
        End Get
    End Property

    ''' <summary>
    ''' Inisial avatar: 1 kata -> 2 huruf pertama; 2+ kata -> huruf awal kata
    ''' pertama + kata terakhir. Selalu huruf besar; kosong -> "?".
    ''' </summary>
    Public ReadOnly Property Inisial As String
        Get
            Dim nama As String = If(NamaLengkap, String.Empty).Trim()
            If nama.Length = 0 Then Return "?"

            Dim kata As String() = nama.Split(New Char() {" "c, ControlChars.Tab},
                                              StringSplitOptions.RemoveEmptyEntries)
            If kata.Length = 1 Then
                Return kata(0).Substring(0, Math.Min(2, kata(0).Length)).ToUpper(KulturId)
            End If
            Return (kata(0).Substring(0, 1) & kata(kata.Length - 1).Substring(0, 1)).ToUpper(KulturId)
        End Get
    End Property

#End Region

    ''' <summary>Salinan dangkal (dipakai dialog Ubah agar data asli tidak berubah sebelum disimpan).</summary>
    Public Function Salin() As UserRow
        Return DirectCast(Me.MemberwiseClone(), UserRow)
    End Function

End Class