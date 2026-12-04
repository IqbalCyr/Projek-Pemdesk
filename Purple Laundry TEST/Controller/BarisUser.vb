Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

' =====================================================================
'  BarisUser.vb   (tahap F2.4)
'  Satu baris pada tabel Kelola User.
'
'  Ketergantungan : UserModelAdmin.vb (UserRow), KontrolUser.vb (LencanaPill,
'                   AvatarInisialWarna, TombolAksi, GayaAksi), WarnaUser.vb,
'                   KontrolModern.vb (Warna, GambarHelper.Skala)
'
'  Tata letak kolom DIHITUNG LEWAT KODE (bukan TableLayoutPanel) supaya
'  header di KelolaUser dan setiap baris selalu sejajar persis:
'      BarisUser.HitungKolom(lebar, kontrol) -> 6 Rectangle (X & Width saja)
'      0 Pengguna | 1 Kontak | 2 Role | 3 Aktivitas | 4 Status | 5 Aksi
'  Lebar minimum baris: BarisUser.LebarMinimum(kontrol). Bila area lebih
'  sempit, wadah induk harus AutoScroll horizontal (AutoScrollMinSize).
'
'  Hover: seluruh baris berganti BackColor (anak berlatar transparan ikut).
'  Baris nonaktif: latar abu sangat muda + teks diredupkan (tanpa opacity).
' =====================================================================

<DesignerCategory("Code")>
Friend Class BarisUser
    Inherits UserControl

#Region "Geometri bersama (dipakai header di KelolaUser)"

    ''' <summary>Tinggi satu baris (64 px basis 96 DPI).</summary>
    Friend Shared Function TinggiBaris(ukur As Control) As Integer
        Return Skala(ukur, 64)
    End Function

    ''' <summary>Lebar terkecil agar semua kolom muat tanpa saling menimpa.</summary>
    Friend Shared Function LebarMinimum(ukur As Control) As Integer
        Return Skala(ukur, 20) * 2 + Skala(ukur, 80) + Skala(ukur, 96) + Skala(ukur, 300) + Skala(ukur, 560)
    End Function

    ''' <summary>
    ''' Posisi horizontal 6 kolom. Hanya X dan Width yang bermakna (Y=0, Height=0).
    ''' Padding kiri/kanan 20 px; Role 80 px, Status 96 px, Aksi 300 px (tetap);
    ''' sisanya dibagi Pengguna 28 : Kontak 20 : Aktivitas 18.
    ''' </summary>
    Friend Shared Function HitungKolom(lebar As Integer, ukur As Control) As Rectangle()
        Dim total As Integer = Math.Max(lebar, LebarMinimum(ukur))
        Dim padKiri As Integer = Skala(ukur, 20)
        Dim padKanan As Integer = Skala(ukur, 20)
        Dim wRole As Integer = Skala(ukur, 80)
        Dim wStatus As Integer = Skala(ukur, 96)
        Dim wAksi As Integer = Skala(ukur, 300)

        Dim sisa As Integer = total - padKiri - padKanan - wRole - wStatus - wAksi
        Dim wPengguna As Integer = sisa * 28 \ 66
        Dim wKontak As Integer = sisa * 20 \ 66
        Dim wAktivitas As Integer = sisa - wPengguna - wKontak

        Dim hasil(5) As Rectangle
        Dim x As Integer = padKiri
        hasil(0) = New Rectangle(x, 0, wPengguna, 0) : x += wPengguna
        hasil(1) = New Rectangle(x, 0, wKontak, 0) : x += wKontak
        hasil(2) = New Rectangle(x, 0, wRole, 0) : x += wRole
        hasil(3) = New Rectangle(x, 0, wAktivitas, 0) : x += wAktivitas
        hasil(4) = New Rectangle(x, 0, wStatus, 0) : x += wStatus
        hasil(5) = New Rectangle(x, 0, wAksi, 0)
        Return hasil
    End Function

#End Region

#Region "Event"
    Public Event UbahDiklik(u As UserRow)
    Public Event ResetSandiDiklik(u As UserRow)
    Public Event ToggleDiklik(u As UserRow)
#End Region

    Private Shared ReadOnly FamiliMono As FontFamily = CariFamiliMono()

    Private Const FlagUkur As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine

    ' Kontrol anak
    Private ReadOnly _avatar As New AvatarInisialWarna()
    Private ReadOnly _lblNama As Label = BuatLabel()
    Private ReadOnly _pillAnda As New LencanaPill()
    Private ReadOnly _lblUser As Label = BuatLabel()
    Private ReadOnly _lblHp As Label = BuatLabel()
    Private ReadOnly _lblAlamat As Label = BuatLabel()
    Private ReadOnly _pillRole As New LencanaPill()
    Private ReadOnly _lblAktivitas As Label = BuatLabel()
    Private ReadOnly _pillStatus As New LencanaPill()
    Private WithEvents _btnUbah As New TombolAksi()
    Private WithEvents _btnReset As New TombolAksi()
    Private WithEvents _btnToggle As New TombolAksi()
    Private ReadOnly _tip As New ToolTip()

    ' Font (dibuat ulang saat font induk berubah)
    Private _fNama As Font
    Private _fMono As Font
    Private _fIsi As Font
    Private _fKecil As Font

    Private _data As UserRow
    Private _nonaktif As Boolean
    Private _hover As Boolean
    Private _siap As Boolean

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        TabStop = False
        AccessibleRole = AccessibleRole.Row
        Size = New Size(Skala(Me, 1000), TinggiBaris(Me))

        _lblAktivitas.TextAlign = ContentAlignment.MiddleLeft

        _btnUbah.Text = "Ubah"
        _btnUbah.Gaya = GayaAksi.Ubah
        _btnReset.Text = "Reset Sandi"
        _btnReset.Gaya = GayaAksi.Netral
        _btnToggle.Text = "Nonaktifkan"
        _btnToggle.Gaya = GayaAksi.Nonaktifkan

        Controls.AddRange(New Control() {
            _avatar, _lblNama, _pillAnda, _lblUser, _lblHp, _lblAlamat,
            _pillRole, _lblAktivitas, _pillStatus, _btnUbah, _btnReset, _btnToggle
        })
        _pillAnda.Visible = False

        TerapkanFont()
        PasangHover(Me)

        _siap = True
        TataLetak()
    End Sub

#Region "API"

    ''' <summary>Data user yang sedang ditampilkan (Nothing sebelum Tampilkan dipanggil).</summary>
    Friend ReadOnly Property Data As UserRow
        Get
            Return _data
        End Get
    End Property

    ''' <summary>Isi baris dari satu user. adalahAkunSendiri = akun yang sedang login.</summary>
    Friend Sub Tampilkan(u As UserRow, adalahAkunSendiri As Boolean)
        _data = u
        _nonaktif = Not u.IsActive

        ' Pengguna
        _avatar.AturSebagaiRole(u.IsAdmin, u.Inisial)
        _avatar.AccessibleName = "Avatar " & u.NamaLengkap
        _lblNama.Text = u.NamaLengkap
        _lblUser.Text = "@" & u.Username & " • Dibuat " & u.TanggalDibuatTeks
        _pillAnda.Visible = adalahAkunSendiri
        If adalahAkunSendiri Then _pillAnda.AturSebagaiAkunAnda()

        ' Kontak
        _lblHp.Text = If(String.IsNullOrWhiteSpace(u.NoHp), "-", u.NoHp)
        _lblAlamat.Text = If(String.IsNullOrWhiteSpace(u.Alamat), "-", u.Alamat)

        ' Role, aktivitas, status
        _pillRole.AturSebagaiRole(u.IsAdmin)
        _lblAktivitas.Text = u.RingkasanAktivitas
        _pillStatus.AturSebagaiStatus(u.IsActive)

        ' Warna teks: nonaktif diredupkan (tanpa opacity)
        Dim utama As Color = If(_nonaktif, Warna.TeksSekunder, Warna.TeksUtama)
        _lblNama.ForeColor = utama
        _lblHp.ForeColor = utama
        _lblUser.ForeColor = Warna.TeksSekunder
        _lblAlamat.ForeColor = Warna.TeksSekunder
        _lblAktivitas.ForeColor = If(_nonaktif, Warna.TeksSekunder, WarnaUser.TeksIsi)

        ' Tombol aksi
        _btnUbah.KonteksAksesibel = u.NamaLengkap
        _btnReset.KonteksAksesibel = u.NamaLengkap
        _btnToggle.KonteksAksesibel = u.NamaLengkap
        If u.IsActive Then
            _btnToggle.Text = "Nonaktifkan"
            _btnToggle.Gaya = GayaAksi.Nonaktifkan
        Else
            _btnToggle.Text = "Aktifkan"
            _btnToggle.Gaya = GayaAksi.Aktifkan
        End If
        _btnToggle.AlasanMati = "Anda tidak dapat menonaktifkan akun yang sedang Anda gunakan login"
        _btnToggle.Mati = adalahAkunSendiri

        ' Tooltip untuk teks yang mungkin terpotong
        _tip.SetToolTip(_lblNama, u.NamaLengkap)
        _tip.SetToolTip(_lblAlamat, _lblAlamat.Text)
        _tip.SetToolTip(_lblAktivitas, u.RingkasanAktivitas)

        ' Aksesibilitas baris
        AccessibleName = u.NamaLengkap & ", " & u.LabelRole & ", " &
                         If(u.IsActive, "aktif", "tidak aktif") & If(adalahAkunSendiri, ", akun Anda", "")

        BackColor = WarnaDasar()
        TataLetak()
        Invalidate(True)
    End Sub

#End Region

#Region "Hover"

    Private Function WarnaDasar() As Color
        If _hover Then Return WarnaUser.HoverBaris
        If _nonaktif Then Return WarnaUser.LatarBarisNonaktif
        Return Color.White
    End Function

    Private Sub AturHover(nilai As Boolean)
        If _hover = nilai Then Return
        _hover = nilai
        BackColor = WarnaDasar()
        Invalidate(True)
    End Sub

    ''' <summary>Keluar dari kontrol mana pun: tetap "hover" bila kursor masih di dalam baris.</summary>
    Private Sub CekKeluar()
        Dim posisi As Point = PointToClient(Cursor.Position)
        If Not ClientRectangle.Contains(posisi) Then AturHover(False)
    End Sub

    Private Sub PasangHover(induk As Control)
        For Each c As Control In induk.Controls
            AddHandler c.MouseEnter, AddressOf Anak_MouseEnter
            AddHandler c.MouseLeave, AddressOf Anak_MouseLeave
            PasangHover(c)
        Next
    End Sub

    Private Sub Anak_MouseEnter(sender As Object, e As EventArgs)
        AturHover(True)
    End Sub

    Private Sub Anak_MouseLeave(sender As Object, e As EventArgs)
        CekKeluar()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        AturHover(True)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        CekKeluar()
    End Sub

#End Region

#Region "Tombol"

    Private Sub BtnUbah_Click(sender As Object, e As EventArgs) Handles _btnUbah.Click
        If _data IsNot Nothing Then RaiseEvent UbahDiklik(_data)
    End Sub

    Private Sub BtnReset_Click(sender As Object, e As EventArgs) Handles _btnReset.Click
        If _data IsNot Nothing Then RaiseEvent ResetSandiDiklik(_data)
    End Sub

    Private Sub BtnToggle_Click(sender As Object, e As EventArgs) Handles _btnToggle.Click
        ' TombolAksi sudah mengabaikan klik saat Mati (akun sendiri).
        If _data IsNot Nothing Then RaiseEvent ToggleDiklik(_data)
    End Sub

#End Region

#Region "Font & tata letak"

    Private Shared Function CariFamiliMono() As FontFamily
        Try
            Return New FontFamily("Consolas")
        Catch ex As ArgumentException
            Return FontFamily.GenericMonospace
        End Try
    End Function

    Private Shared Function BuatLabel() As Label
        Dim l As New Label()
        l.AutoSize = False
        l.AutoEllipsis = True
        l.UseMnemonic = False                 ' nama berisi "&" tidak boleh jadi akselerator
        l.BackColor = Color.Transparent
        l.TextAlign = ContentAlignment.MiddleLeft
        Return l
    End Function

    Private Sub TerapkanFont()
        Dim keluarga As FontFamily = Font.FontFamily
        Dim fNama As New Font(keluarga, 10.0F, FontStyle.Bold, GraphicsUnit.Point)
        Dim fMono As New Font(FamiliMono, 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        Dim fIsi As New Font(keluarga, 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        Dim fKecil As New Font(keluarga, 9.0F, FontStyle.Regular, GraphicsUnit.Point)

        _lblNama.Font = fNama
        _lblUser.Font = fMono
        _lblHp.Font = fIsi
        _lblAlamat.Font = fKecil
        _lblAktivitas.Font = fKecil

        Dim lama As Font() = {_fNama, _fMono, _fIsi, _fKecil}
        _fNama = fNama : _fMono = fMono : _fIsi = fIsi : _fKecil = fKecil
        For Each f As Font In lama
            If f IsNot Nothing Then f.Dispose()
        Next
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        If _siap Then
            TerapkanFont()
            TataLetak()
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If _siap Then TataLetak()
    End Sub

    Private Sub TataLetak()
        If Not _siap Then Return

        Dim kol As Rectangle() = HitungKolom(Width, Me)
        Dim h As Integer = Height
        Dim sela As Integer = Skala(Me, 8)       ' jarak antar-kolom teks

        ' --- Kolom 0: avatar + nama (+ "Akun Anda") + @username ---
        Dim k0 As Rectangle = kol(0)
        _avatar.Location = New Point(k0.X, (h - _avatar.Height) \ 2)

        Dim xTeks As Integer = k0.X + _avatar.Width + Skala(Me, 12)
        Dim wTeks As Integer = Math.Max(10, k0.Right - sela - xTeks)
        Dim hNama As Integer = _fNama.Height
        Dim hUser As Integer = _fMono.Height
        Dim atasPengguna As Integer = (h - (hNama + Skala(Me, 2) + hUser)) \ 2

        Dim tersedia As Integer = wTeks
        If _pillAnda.Visible Then tersedia -= _pillAnda.Width + sela
        Dim terukur As Integer =
            TextRenderer.MeasureText(_lblNama.Text, _fNama, New Size(Integer.MaxValue, Integer.MaxValue), FlagUkur).Width + Skala(Me, 2)
        Dim wNama As Integer = Math.Min(terukur, Math.Max(10, tersedia))
        _lblNama.SetBounds(xTeks, atasPengguna, wNama, hNama)
        If _pillAnda.Visible Then
            _pillAnda.Location = New Point(xTeks + wNama + sela, atasPengguna + (hNama - _pillAnda.Height) \ 2)
        End If
        _lblUser.SetBounds(xTeks, atasPengguna + hNama + Skala(Me, 2), wTeks, hUser)

        ' --- Kolom 1: no HP + alamat ---
        Dim k1 As Rectangle = kol(1)
        Dim hHp As Integer = _fIsi.Height
        Dim hAlamat As Integer = _fKecil.Height
        Dim atasKontak As Integer = (h - (hHp + Skala(Me, 2) + hAlamat)) \ 2
        Dim wKontak As Integer = Math.Max(10, k1.Width - sela)
        _lblHp.SetBounds(k1.X, atasKontak, wKontak, hHp)
        _lblAlamat.SetBounds(k1.X, atasKontak + hHp + Skala(Me, 2), wKontak, hAlamat)

        ' --- Kolom 2: role ---
        _pillRole.Location = New Point(kol(2).X, (h - _pillRole.Height) \ 2)

        ' --- Kolom 3: aktivitas (maks. 2 baris) ---
        Dim hAkt As Integer = _fKecil.Height * 2
        _lblAktivitas.SetBounds(kol(3).X, (h - hAkt) \ 2, Math.Max(10, kol(3).Width - sela), hAkt)

        ' --- Kolom 4: status ---
        _pillStatus.Location = New Point(kol(4).X, (h - _pillStatus.Height) \ 2)

        ' --- Kolom 5: tombol aksi rata kanan ---
        Dim gap As Integer = Skala(Me, 6)
        Dim totalTombol As Integer = _btnUbah.Width + _btnReset.Width + _btnToggle.Width + gap * 2
        Dim x As Integer = Math.Max(kol(5).X, kol(5).Right - totalTombol)
        _btnUbah.Location = New Point(x, (h - _btnUbah.Height) \ 2)
        x += _btnUbah.Width + gap
        _btnReset.Location = New Point(x, (h - _btnReset.Height) \ 2)
        x += _btnReset.Width + gap
        _btnToggle.Location = New Point(x, (h - _btnToggle.Height) \ 2)
    End Sub

#End Region

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        ' Pemisah tipis di tepi bawah baris
        Using pena As New Pen(WarnaUser.PemisahBaris, 1.0F)
            e.Graphics.DrawLine(pena, 0, Height - 1, Width, Height - 1)
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _tip.Dispose()
            For Each f As Font In New Font() {_fNama, _fMono, _fIsi, _fKecil}
                If f IsNot Nothing Then f.Dispose()
            Next
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class