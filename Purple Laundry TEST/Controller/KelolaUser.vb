Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

' =====================================================================
'  KelolaUser.vb   (tahap F3.2)
'  Bagian LOGIKA halaman Kelola User. Pasangan KelolaUser.UI.vb (F3.1).
'  "Inherits Form" ada di KelolaUser.UI.vb; di sini JANGAN ditulis lagi.
'  Tanpa Designer. Jangan override Dispose di sini: pakai SaatDispose().
'
'  Isi: konstruktor, muat data, KPI, filter (combo, KPI cepat, pencarian
'  dengan debounce), Render, hak akses admin, handler baris, STUB dialog.
'
'  F4/F5 cukup mengganti isi BukaDialogTambah/Ubah/Reset/Toggle di berkas
'  ini (dan memakai SelesaiAksi untuk muat ulang + toast). Tidak ada
'  referensi ke DialogUser/DialogResetSandi/DialogKonfirmasiUser di sini
'  supaya proyek tetap ter-build sebelum berkas dialog ada.
' =====================================================================
Partial Public Class KelolaUser

    Private _semuaUser As New List(Of UserRow)()   ' daftar penuh dari DB (KPI dihitung dari sini)
    Private _filterRole As String = "all"          ' all | admin | kasir
    Private _filterStatus As String = "all"        ' all | 1 | 0
    Private ReadOnly _waktuCari As New System.Windows.Forms.Timer()
    Private _diam As Boolean                       ' True = perubahan dari kode, jangan picu debounce
    Private _tickMuat As Integer                   ' TickCount muat terakhir (cegah muat ganda)
    Private _pernahMuat As Boolean

    Private Const Interval_CariMs As Integer = 200

    Public Sub New()
        MyBase.New()
        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = WarnaUser.LatarHalaman
        Text = "Kelola User"
        BangunUI()
        PasangEvent()
    End Sub

    Private Sub PasangEvent()
        _waktuCari.Interval = Interval_CariMs
        AddHandler _waktuCari.Tick, AddressOf WaktuCari_Tick
        For i As Integer = 0 To _kpi.Length - 1
            AddHandler _kpi(i).Klik, AddressOf Kpi_Klik
        Next
    End Sub

    Private Sub SaatDispose()
        _waktuCari.Stop()
        _waktuCari.Dispose()
    End Sub

#Region "Hak akses & identitas akun login"

    Private Shared Function PenggunaAdalahAdmin() As Boolean
        Return KasirAktif IsNot Nothing AndAlso
               String.Equals(KasirAktif.Role, "admin", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Id user yang sedang login (0 bila tidak ada). Satu-satunya tempat yang membaca properti id Kasir.</summary>
    Private Shared Function IdAkunLogin() As Integer
        If KasirAktif Is Nothing Then Return 0
        Return Convert.ToInt32(KasirAktif.Id_Kasir)
    End Function

#End Region

#Region "Siklus tampil & muat data"

    Protected Overrides Sub OnVisibleChanged(e As EventArgs)
        MyBase.OnVisibleChanged(e)
        If Visible Then MuatBilaPerlu()          ' bug B9: form default-instance tidak punya Load ulang
    End Sub

    Protected Overrides Sub OnParentChanged(e As EventArgs)
        MyBase.OnParentChanged(e)
        If Parent IsNot Nothing AndAlso Visible Then MuatBilaPerlu()
    End Sub

    ''' <summary>Muat data tiap form ditampilkan; dua pemicu (Visible & Parent) digabung oleh jeda 300 ms.</summary>
    Private Sub MuatBilaPerlu()
        If _pernahMuat AndAlso Environment.TickCount - _tickMuat < 300 Then Return

        If Not PenggunaAdalahAdmin() Then
            _halaman.Enabled = False
            _toast.Tampil("Menu Kelola User hanya dapat digunakan oleh admin.", JenisToast.[Error])
            Return
        End If

        _halaman.Enabled = True
        MuatData()
    End Sub

    ''' <summary>AmbilSemuaUser -> HitungKpi -> sorotan -> Render. Kegagalan DB: pesan ramah, data lama dipertahankan.</summary>
    Private Sub MuatData()
        _pernahMuat = True
        _tickMuat = Environment.TickCount

        Dim daftar As List(Of UserRow) = UserAdminDAO.AmbilSemuaUser()
        If daftar Is Nothing Then
            MessageBox.Show("Data user tidak dapat dimuat." & vbCrLf & UserAdminDAO.TerakhirError,
                            "Kelola User", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            _semuaUser = daftar
        End If

        HitungKpi()
        SinkronSorotanKpi()
        Render()
    End Sub

    ''' <summary>
    ''' Dipakai F4/F5 setelah aksi berhasil: muat ulang data + toast. Ditunda lewat BeginInvoke agar baris
    ''' yang sedang menjalankan event-nya tidak di-Dispose di tengah event itu sendiri.
    ''' </summary>
    Private Sub SelesaiAksi(pesan As String, jenis As JenisToast)
        Dim kerja As MethodInvoker =
            Sub()
                MuatData()
                If Not String.IsNullOrEmpty(pesan) Then _toast.Tampil(pesan, jenis)
            End Sub
        If IsHandleCreated Then
            BeginInvoke(kerja)
        Else
            kerja()
        End If
    End Sub

#End Region

#Region "KPI & filter"

    Private Sub HitungKpi()
        Dim total As Integer = _semuaUser.Count
        Dim admin As Integer = 0
        Dim aktif As Integer = 0
        For Each u As UserRow In _semuaUser
            If u.IsAdmin Then admin += 1
            If u.IsActive Then aktif += 1
        Next
        _kpi(0).Nilai = total
        _kpi(1).Nilai = admin
        _kpi(2).Nilai = total - admin
        _kpi(3).Nilai = aktif
    End Sub

    ''' <summary>Aturan 7.6: sorot KPI yang cocok dengan kombinasi role/status saat ini, atau tidak ada.</summary>
    Private Sub SinkronSorotanKpi()
        Dim cocok As Integer = -1
        If _filterRole = "all" AndAlso _filterStatus = "all" Then
            cocok = 0
        ElseIf _filterRole = "admin" AndAlso _filterStatus = "all" Then
            cocok = 1
        ElseIf _filterRole = "kasir" AndAlso _filterStatus = "all" Then
            cocok = 2
        ElseIf _filterRole = "all" AndAlso _filterStatus = "1" Then
            cocok = 3
        End If
        For i As Integer = 0 To _kpi.Length - 1
            _kpi(i).Terpilih = (i = cocok)
        Next
    End Sub

    ''' <summary>jenis: "total" | "admin" | "kasir" | "aktif". Pencarian teks dipertahankan.</summary>
    Private Sub SetFilterCepat(jenis As String)
        Select Case jenis
            Case "admin"
                _filterRole = "admin" : _filterStatus = "all"
            Case "kasir"
                _filterRole = "kasir" : _filterStatus = "all"
            Case "aktif"
                _filterRole = "all" : _filterStatus = "1"
            Case Else
                _filterRole = "all" : _filterStatus = "all"
        End Select
        ' Combo diubah lewat kode TIDAK memicu PilihanBerubah -> Render dipanggil sendiri.
        _cmbRole.PilihBerdasarkanNilai(_filterRole)
        _cmbStatus.PilihBerdasarkanNilai(_filterStatus)
        SinkronSorotanKpi()
        Render()
    End Sub

    Private Sub ResetFilter()
        _filterRole = "all"
        _filterStatus = "all"
        _cmbRole.PilihBerdasarkanNilai("all")
        _cmbStatus.PilihBerdasarkanNilai("all")
        _waktuCari.Stop()
        _diam = True
        _txtCari.Text = String.Empty
        _diam = False
        SinkronSorotanKpi()
        Render()
        _txtCari.FokusDanPilih()
    End Sub

    Private Sub Kpi_Klik(sender As Object, e As EventArgs)
        Dim jenis As String() = {"total", "admin", "kasir", "aktif"}
        Dim i As Integer = Array.IndexOf(_kpi, sender)
        If i >= 0 AndAlso i < jenis.Length Then SetFilterCepat(jenis(i))
    End Sub

    Private Sub CmbRole_PilihanBerubah(sender As Object, e As EventArgs) Handles _cmbRole.PilihanBerubah
        _filterRole = _cmbRole.NilaiTerpilih
        SinkronSorotanKpi()
        Render()
    End Sub

    Private Sub CmbStatus_PilihanBerubah(sender As Object, e As EventArgs) Handles _cmbStatus.PilihanBerubah
        _filterStatus = _cmbStatus.NilaiTerpilih
        SinkronSorotanKpi()
        Render()
    End Sub

    Private Sub TxtCari_TextChanged(sender As Object, e As EventArgs) Handles _txtCari.TextChanged
        If _diam Then Return
        _waktuCari.Stop()
        _waktuCari.Start()                        ' debounce: Render setelah berhenti mengetik
    End Sub

    Private Sub WaktuCari_Tick(sender As Object, e As EventArgs)
        _waktuCari.Stop()
        Render()
    End Sub

    Private Sub BtnResetFilter_Click(sender As Object, e As EventArgs) Handles _btnResetFilter.Click
        ResetFilter()
    End Sub

#End Region

#Region "Render"

    Private Shared Function Mengandung(sumber As String, kata As String) As Boolean
        Return If(sumber, String.Empty).IndexOf(kata, StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Private Shared Function CocokPencarian(u As UserRow, kata As String) As Boolean
        Return Mengandung(u.NamaLengkap, kata) OrElse Mengandung(u.Username, kata) OrElse
               Mengandung(u.NoHp, kata) OrElse Mengandung(u.Alamat, kata)
    End Function

    Private Function SaringUser() As List(Of UserRow)
        Dim kata As String = _txtCari.Text.Trim()
        Dim hasil As New List(Of UserRow)()
        For Each u As UserRow In _semuaUser
            If _filterRole <> "all" AndAlso Not String.Equals(u.Role, _filterRole, StringComparison.OrdinalIgnoreCase) Then Continue For
            If _filterStatus = "1" AndAlso Not u.IsActive Then Continue For
            If _filterStatus = "0" AndAlso u.IsActive Then Continue For
            If kata.Length > 0 AndAlso Not CocokPencarian(u, kata) Then Continue For
            hasil.Add(u)
        Next
        Return hasil
    End Function

    Private Sub BersihkanBaris()
        For i As Integer = _pnlBaris.Controls.Count - 1 To 0 Step -1
            Dim c As Control = _pnlBaris.Controls(i)
            _pnlBaris.Controls.RemoveAt(i)
            c.Dispose()                           ' hindari kebocoran handle (handoff 8.7)
        Next
    End Sub

    ''' <summary>Filter di memori -> bangun ulang baris -> footer -> empty state (+ susun ulang halaman).</summary>
    Private Sub Render()
        Dim tampil As List(Of UserRow) = SaringUser()
        Dim idSaya As Integer = IdAkunLogin()

        SuspendLayout()
        _pnlBaris.SuspendLayout()
        Try
            BersihkanBaris()

            ' Dock=Top menumpuk dari yang ditambahkan TERAKHIR di atas -> tambahkan dari bawah ke atas.
            For i As Integer = tampil.Count - 1 To 0 Step -1
                Dim u As UserRow = tampil(i)
                Dim b As New BarisUser()
                b.Dock = DockStyle.Top
                b.Height = BarisUser.TinggiBaris(Me)
                b.TabIndex = i                    ' urutan Tab = urutan visual (atas ke bawah)
                b.Tampilkan(u, u.IdUser = idSaya)
                AddHandler b.UbahDiklik, AddressOf Baris_UbahDiklik
                AddHandler b.ResetSandiDiklik, AddressOf Baris_ResetSandiDiklik
                AddHandler b.ToggleDiklik, AddressOf Baris_ToggleDiklik
                _pnlBaris.Controls.Add(b)
            Next
        Finally
            _pnlBaris.ResumeLayout(False)
            ResumeLayout(False)
        End Try

        _lblFooterKiri.Text = "Menampilkan " & tampil.Count.ToString() & " dari " & _semuaUser.Count.ToString() & " user"
        TampilkanKosong(tampil.Count = 0)         ' sekaligus TataLetakHalaman()
    End Sub

#End Region

#Region "Aksi baris & tombol (STUB sampai F4/F5)"

    Private Sub Baris_UbahDiklik(u As UserRow)
        BukaDialogUbah(u)
    End Sub

    Private Sub Baris_ResetSandiDiklik(u As UserRow)
        BukaDialogReset(u)
    End Sub

    Private Sub Baris_ToggleDiklik(u As UserRow)
        BukaDialogToggle(u)
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles _btnTambah.Click
        BukaDialogTambah()
    End Sub

    ' ---- Ganti isi 4 prosedur ini di F4 (Tambah/Ubah) dan F5 (Reset/Toggle). ----
    ' Pola yang disarankan setelah dialog sukses:  SelesaiAksi("pesan toast", JenisToast.Sukses)

    Private Sub BukaDialogTambah()
        Using dlg As New DialogUser(False, Nothing, IdAkunLogin())
            If dlg.ShowDialog(IndukDialog()) = DialogResult.OK Then
                SelesaiAksi(dlg.PesanToast, JenisToast.Sukses)
            End If
        End Using
    End Sub

    Private Sub BukaDialogUbah(u As UserRow)
        Using dlg As New DialogUser(True, u, IdAkunLogin())
            If dlg.ShowDialog(IndukDialog()) = DialogResult.OK Then
                SelesaiAksi(dlg.PesanToast, JenisToast.Sukses)
            End If
        End Using
    End Sub
    Private Function IndukDialog() As IWin32Window
        Dim atas As Form = TryCast(Me.TopLevelControl, Form)
        If atas IsNot Nothing Then Return atas
        Return Me
    End Function

    Private Sub BukaDialogReset(u As UserRow)
        Using dlg As New DialogResetSandi(u)
            If dlg.ShowDialog(IndukDialog()) = DialogResult.OK Then
                SelesaiAksi(dlg.PesanToast, JenisToast.Sukses)
            End If
        End Using
    End Sub

    Private Sub BukaDialogToggle(u As UserRow)
        ' u.IsActive = True -> aksinya NONAKTIFKAN; False -> AKTIFKAN kembali
        Using dlg As New DialogKonfirmasiUser(u, u.IsActive, IdAkunLogin())
            If dlg.ShowDialog(IndukDialog()) = DialogResult.OK Then
                SelesaiAksi(dlg.PesanToast, dlg.JenisToastHasil)
            End If
        End Using
    End Sub

#End Region

End Class