Public NotInheritable Class StokModel

    ' =========================================================================
    ' BASE CLASSES (INHERITANCE HIERARCHY)
    ' =========================================================================

    ''' <summary>
    ''' Base class paling dasar: identitas barang dari tabel `stok`.
    ''' </summary>
    Public MustInherit Class StokBase
        Public Property IdStok As Integer
        Public Property NamaBarang As String
        Public Property Satuan As String
    End Class

    ''' <summary>
    ''' Base class lanjutan untuk entitas yang membawa nilai kuantitas (saldo/mutasi).
    ''' </summary>
    Public MustInherit Class StokMutasiBase
        Inherits StokBase

        Public Property Qty As Decimal
    End Class

    ' =========================================================================
    ' DERIVED / CHILD CLASSES
    ' =========================================================================

    ''' <summary>
    ''' Representasi master barang dari tabel `stok` + harga beli terakhir dari `expense_detail`.
    ''' </summary>
    Public Class BarangStokItem
        Inherits StokMutasiBase

        Public Property MinStok As Decimal
        Public Property HargaBeliTerakhir As Decimal
        Public Property IsActive As Boolean

        Public ReadOnly Property IsMenipis As Boolean
            Get
                Return Qty < MinStok
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Representasi item input pembelian ke tabel `expense_detail`.
    ''' </summary>
    Public Class ItemPembelianInput
        Inherits StokMutasiBase

        Public Property HargaSatuan As Decimal

        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Math.Round(Qty * HargaSatuan, 2)
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Representasi riwayat mutasi dari tabel `stok_log` (JOIN `transaksi`, `expense`, `users`).
    ''' </summary>
    Public Class StokLogItem
        Inherits StokMutasiBase

        Public Property IdLog As Integer
        Public Property Tipe As String                  ' 'masuk', 'keluar', 'koreksi', 'batal'
        Public Property IdTransaksi As Integer?
        Public Property NoNota As String                ' Hasil JOIN tabel `transaksi`
        Public Property IdExpenseDetail As Integer?
        Public Property NamaSupplier As String          ' Hasil JOIN kolom `catatan` tabel `expense`
        Public Property NamaUser As String              ' Hasil JOIN kolom `nama_lengkap` tabel `users`
        Public Property Tanggal As DateTime
        Public Property Keterangan As String

        Public ReadOnly Property ReferensiTeks As String
            Get
                If Not String.IsNullOrWhiteSpace(NoNota) Then
                    Return NoNota
                ElseIf Not String.IsNullOrWhiteSpace(NamaSupplier) Then
                    Return NamaSupplier
                ElseIf IdExpenseDetail.HasValue Then
                    Return $"Pembelian #{IdExpenseDetail.Value}"
                End If
                Return "-"
            End Get
        End Property

        Public ReadOnly Property QtyFormatted As String
            Get
                ' Mendukung presisi decimal(12,3) di database tanpa trailing zero berlebih
                If Qty > 0D Then
                    Return $"+{Qty:0.###} {Satuan}"
                End If
                Return $"{Qty:0.###} {Satuan}"
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Representasi resep pemakaian bahan dari tabel `layanan_stok` (JOIN `layanan` & `stok`).
    ''' Mewarisi StokBase secara langsung karena memakai QtyPerUnit (bukan Qty saldo).
    ''' </summary>
    Public Class PemakaianLayananItem
        Inherits StokBase

        Public Property IdLayananStok As Integer        ' Sesuai PK tabel `layanan_stok`
        Public Property IdLayanan As Integer            ' Sesuai FK tabel `layanan_stok`
        Public Property NamaLayanan As String           ' Hasil JOIN tabel `layanan`
        Public Property UnitLayanan As String           ' Hasil JOIN kolom `unit` tabel `layanan`
        Public Property QtyPerUnit As Decimal           ' Presisi decimal(10,4)
    End Class

End Class