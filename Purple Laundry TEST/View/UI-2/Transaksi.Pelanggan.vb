' ============================================================================
'  Transaksi.Pelanggan.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 9, revisi)
'  Isi : penyambung dialog "tambah pelanggan" yang SUDAH ADA (TambahPelangganDialog,
'        dari menu Pelanggan) ke tab Input. Tidak membuat dialog baru.
'  Butuh : Transaksi.Input.vb (titik sambung BukaDialogPelangganBaru, SetelahPelangganBaru),
'          TambahPelangganDialog.vb + .Designer.vb (HasilPelangganBaru.Nama / .Telepon),
'          TrxRepository.vb (GetCustomers), TrxHelper.vb (FormatHpWa).
'  Catatan desain (lihat HANDOFF.md):
'    - Dialog lama TIDAK mengembalikan id_cust (DAO-nya mengembalikan Boolean), jadi id
'      dicari ulang lewat GetCustomers (nama + nomor HP yang dinormalkan FormatHpWa).
'    - Dialog lama memakai Owner.Bounds (overlay layar penuh). Form Transaksi tertanam di
'      panel (TopLevel=False), sehingga pemiliknya harus form induk teratas (MenuUtama).
'    - Hanya teks ASCII di berkas ini.
' ============================================================================
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Forms

Partial Class Transaksi

    ''' <summary>Implementasi titik sambung Unit 8: buka dialog lama, lalu pilih pelanggan barunya.</summary>
    Private Sub BukaDialogPelangganBaru()
        ' TopLevelControl = form induk teratas (MenuUtama) karena Transaksi tertanam di panel.
        Dim induk As Form = TryCast(TopLevelControl, Form)

        Dim nama As String = ""
        Dim telepon As String = ""

        Using dlg As New TambahPelangganDialog()
            Dim hasil As DialogResult = If(induk IsNot Nothing, dlg.ShowDialog(induk), dlg.ShowDialog())
            If hasil <> DialogResult.OK OrElse dlg.HasilPelangganBaru Is Nothing Then Return
            nama = If(dlg.HasilPelangganBaru.Nama, "").Trim()
            telepon = If(dlg.HasilPelangganBaru.Telepon, "").Trim()
        End Using

        Dim idBaru As Integer = 0
        Try
            idBaru = CariIdPelangganBaru(nama, telepon)
        Catch ex As Exception
            TampilkanToast(ex.Message, True)
        End Try

        If idBaru > 0 Then
            SetelahPelangganBaru(idBaru, nama)
        Else
            ' Tidak ditemukan di daftar aktif: isi filter dengan nama (hasil pertama dipilih otomatis, A37).
            txtFilterPelanggan.Text = nama
            TampilkanToast("Pelanggan """ & nama & """ tersimpan. Pilih dari daftar bila belum terpilih.")
        End If
    End Sub

    ' Mencari id_cust pelanggan yang baru disimpan dialog lama: nama sama (abaikan huruf besar/kecil),
    ' utamakan nomor HP yang sama setelah dinormalkan; bila beberapa, ambil id terbesar (terbaru).
    Private Function CariIdPelangganBaru(nama As String, telepon As String) As Integer
        If nama.Length = 0 Then Return 0

        Dim kunciHp As String = TrxHelper.FormatHpWa(telepon)
        Dim sama As List(Of CustomerItem) = TrxRepository.GetCustomers(nama) _
            .Where(Function(c) String.Equals(c.Nama.Trim(), nama, StringComparison.OrdinalIgnoreCase)) _
            .OrderByDescending(Function(c) c.IdCust) _
            .ToList()

        For Each c As CustomerItem In sama
            If kunciHp.Length > 0 AndAlso TrxHelper.FormatHpWa(c.Hp) = kunciHp Then Return c.IdCust
        Next
        If sama.Count > 0 Then Return sama(0).IdCust
        Return 0
    End Function

End Class
