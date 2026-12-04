Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' =====================================================================
'  DialogResetSandi.vb   (tahap F5, bagian 1 dari 2)
'  Dialog modal Reset Kata Sandi (handoff 6.6). Tanpa Designer.
'  Memakai KolomSandiModern (didefinisikan di DialogUser.vb).
'
'  Pemakaian (dari KelolaUser.BukaDialogReset):
'    Using dlg As New DialogResetSandi(u)
'      If dlg.ShowDialog(IndukDialog()) = DialogResult.OK Then
'          SelesaiAksi(dlg.PesanToast, JenisToast.Sukses)
'      End If
'    End Using
'
'  Dialog menyimpan sendiri lewat UserAdminDAO.ResetSandi. Kecocokan
'  konfirmasi ditampilkan inline di kolom konfirmasi. Sandi dikosongkan
'  dari kontrol saat dialog ditutup.
' =====================================================================

<DesignerCategory("Code")>
Friend Class DialogResetSandi
    Inherits Form

    Private Const BantuanSandi As String = "Disimpan dalam bentuk hash terenkripsi di database."

    ' ---- Data ----
    Private ReadOnly _data As UserRow
    Private _pesanToast As String = String.Empty

    ' ---- Kontrol ----
    Private ReadOnly _lblJudul As Label
    Private ReadOnly _lblSub As Label
    Private ReadOnly _btnTutup As New TombolModern()
    Private ReadOnly _sepHeader As New Panel()
    Private ReadOnly _sepFooter As New Panel()

    Private ReadOnly _lblBaru As Label
    Private ReadOnly _lblKonfirmasi As Label
    Private WithEvents _lnkSandi As New LinkLabel()
    Private WithEvents _txtBaru As New KolomSandiModern()
    Private WithEvents _txtKonfirmasi As New KolomSandiModern()
    Private ReadOnly _bantuBaru As Label
    Private ReadOnly _bantuKonfirmasi As Label
    Private ReadOnly _lblGalat As Label

    Private WithEvents _btnSimpan As New TombolModern()
    Private ReadOnly _btnBatal As New TombolModern()

    ' ---- Font ----
    Private ReadOnly _fJudul As Font
    Private ReadOnly _fSub As Font
    Private ReadOnly _fLabel As Font
    Private ReadOnly _fKecil As Font
    Private ReadOnly _fTombol As Font

    ''' <summary>Pesan toast sukses untuk KelolaUser (terisi setelah DialogResult.OK).</summary>
    Friend ReadOnly Property PesanToast As String
        Get
            Return _pesanToast
        End Get
    End Property

    ''' <param name="data">User yang sandinya direset (wajib).</param>
    Public Sub New(data As UserRow)
        MyBase.New()
        If data Is Nothing Then Throw New ArgumentNullException(NameOf(data))
        _data = data

        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterParent
        ShowInTaskbar = False

        Dim fam As FontFamily = Font.FontFamily
        _fJudul = New Font(fam, 14.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fSub = New Font(fam, 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        _fLabel = New Font(fam, 9.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fKecil = New Font(fam, 8.5F, FontStyle.Regular, GraphicsUnit.Point)
        _fTombol = New Font(fam, 9.5F, FontStyle.Bold, GraphicsUnit.Point)

        _lblJudul = BuatLabel("Reset Kata Sandi", _fJudul, Warna.TeksUtama)
        _lblSub = BuatLabel("Atur kata sandi baru untuk " & data.NamaLengkap & " (@" & data.Username & ")",
                            _fSub, Warna.TeksSekunder)
        _lblBaru = BuatLabel("Kata Sandi Baru *", _fLabel, Warna.TeksUtama)
        _lblKonfirmasi = BuatLabel("Konfirmasi Kata Sandi Baru *", _fLabel, Warna.TeksUtama)
        _bantuBaru = BuatLabel(BantuanSandi, _fKecil, Warna.TeksSekunder)
        _bantuKonfirmasi = BuatLabel(String.Empty, _fKecil, Warna.Galat)
        _lblGalat = BuatLabel(String.Empty, _fKecil, Warna.Galat)

        BangunKontrol()
        Susun()
    End Sub

    Private Shared Function BuatLabel(teks As String, f As Font, warna As Color) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.AutoEllipsis = True
        l.UseMnemonic = False
        l.Text = teks
        l.Font = f
        l.ForeColor = warna
        l.BackColor = Color.White
        l.TextAlign = ContentAlignment.MiddleLeft
        Return l
    End Function

    Private Function Px(n As Integer) As Integer
        Return Skala(Me, n)
    End Function

#Region "Bangun kontrol & tata letak"

    Private Sub BangunKontrol()
        Text = _lblJudul.Text                       ' nama jendela untuk pembaca layar

        _btnTutup.Gaya = GayaTombol.Ikon
        _btnTutup.Text = "Tutup"
        _btnTutup.AccessibleName = "Tutup dialog"
        _btnTutup.BackColor = Color.White
        _btnTutup.DialogResult = DialogResult.Cancel

        _sepHeader.BackColor = WarnaUser.PemisahBaris
        _sepHeader.TabStop = False
        _sepFooter.BackColor = WarnaUser.PemisahBaris
        _sepFooter.TabStop = False

        _txtBaru.Petunjuk = "Minimal " & UserAdminDAO.MinPanjangSandi & " karakter"
        _txtBaru.NamaAksesibel = "Kata sandi baru (wajib)"
        _txtKonfirmasi.Petunjuk = "Ulangi kata sandi baru"
        _txtKonfirmasi.NamaAksesibel = "Konfirmasi kata sandi baru (wajib)"

        _lnkSandi.Text = "Tampilkan"
        _lnkSandi.AccessibleName = "Tampilkan kata sandi"
        _lnkSandi.Font = _fKecil
        _lnkSandi.AutoSize = False
        _lnkSandi.UseMnemonic = False
        _lnkSandi.TextAlign = ContentAlignment.MiddleRight
        _lnkSandi.LinkColor = Warna.Aksen
        _lnkSandi.ActiveLinkColor = Warna.AksenTekan
        _lnkSandi.VisitedLinkColor = Warna.Aksen
        _lnkSandi.LinkBehavior = LinkBehavior.AlwaysUnderline
        _lnkSandi.BackColor = Color.White

        _btnBatal.Text = "Batal"
        _btnBatal.Gaya = GayaTombol.Sekunder
        _btnBatal.Font = _fTombol
        _btnBatal.BackColor = Color.White
        _btnBatal.DialogResult = DialogResult.Cancel

        _btnSimpan.Text = "Simpan Kata Sandi"
        _btnSimpan.Gaya = GayaTombol.Utama
        _btnSimpan.Font = _fTombol
        _btnSimpan.BackColor = Color.White
        ' DialogResult Simpan dibiarkan None: ditutup hanya setelah DAO sukses.

        ' Urutan Tab: sandi baru -> tampilkan -> konfirmasi -> simpan -> batal -> tutup
        _txtBaru.TabIndex = 0
        _lnkSandi.TabIndex = 1
        _txtKonfirmasi.TabIndex = 2
        _btnSimpan.TabIndex = 3
        _btnBatal.TabIndex = 4
        _btnTutup.TabIndex = 5

        Controls.AddRange(New Control() {
            _lblJudul, _lblSub, _btnTutup, _sepHeader,
            _lblBaru, _lnkSandi, _txtBaru, _bantuBaru,
            _lblKonfirmasi, _txtKonfirmasi, _bantuKonfirmasi,
            _lblGalat, _sepFooter, _btnSimpan, _btnBatal
        })

        AcceptButton = _btnSimpan
        CancelButton = _btnBatal
    End Sub

    Private Sub Susun()
        Dim lebar As Integer = Px(448)
        Dim pad As Integer = Px(24)
        Dim lc As Integer = lebar - pad * 2
        Dim hField As Integer = Px(38)
        Dim wLink As Integer = Px(100)

        ' Header
        Dim y As Integer = Px(20)
        _btnTutup.SetBounds(lebar - Px(14) - Px(32), Px(14), Px(32), Px(32))
        Dim wJudul As Integer = lebar - pad - Px(32) - Px(24)
        _lblJudul.SetBounds(pad, y, wJudul, _fJudul.Height)
        y += _fJudul.Height + Px(2)
        _lblSub.SetBounds(pad, y, wJudul, _fSub.Height)
        y += _fSub.Height + Px(16)
        _sepHeader.SetBounds(0, y, lebar, 1)
        y += 1 + Px(16)

        ' Kata sandi baru (+ tautan Tampilkan/Sembunyikan)
        _lblBaru.SetBounds(pad, y, lc - wLink, _fLabel.Height)
        _lnkSandi.SetBounds(pad + lc - wLink, y, wLink, _fLabel.Height)
        y += _fLabel.Height + Px(4)
        _txtBaru.SetBounds(pad, y, lc, hField)
        y += hField + Px(2)
        _bantuBaru.SetBounds(pad, y, lc, _fKecil.Height + Px(2))
        y += _bantuBaru.Height + Px(10)

        ' Konfirmasi (baris bantuan = tempat error inline; tinggi tetap)
        _lblKonfirmasi.SetBounds(pad, y, lc, _fLabel.Height)
        y += _fLabel.Height + Px(4)
        _txtKonfirmasi.SetBounds(pad, y, lc, hField)
        y += hField + Px(2)
        _bantuKonfirmasi.SetBounds(pad, y, lc, _fKecil.Height + Px(2))
        y += _bantuKonfirmasi.Height + Px(8)

        ' Galat umum (tinggi tetap)
        _lblGalat.SetBounds(pad, y, lc, _fKecil.Height + Px(2))
        y += _lblGalat.Height + Px(8)

        ' Footer
        _sepFooter.SetBounds(0, y, lebar, 1)
        y += 1 + Px(16)
        Dim hBtn As Integer = Px(40)
        Dim wSimpan As Integer = Px(160)
        Dim wBatal As Integer = Px(90)
        Dim xSimpan As Integer = pad + lc - wSimpan
        _btnSimpan.SetBounds(xSimpan, y, wSimpan, hBtn)
        _btnBatal.SetBounds(xSimpan - Px(12) - wBatal, y, wBatal, hBtn)
        y += hBtn + Px(20)

        ClientSize = New Size(lebar, y)
    End Sub

    Protected Overrides Sub OnSizeChanged(e As EventArgs)
        MyBase.OnSizeChanged(e)
        If Width > 0 AndAlso Height > 0 Then
            Using path As GraphicsPath = PathBulat(New RectangleF(0.0F, 0.0F, Width, Height), Px(16))
                Region = New Region(path)
            End Using
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim r As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path As GraphicsPath = PathBulat(r, Px(16)),
              pena As New Pen(Warna.GarisHalus, 1.0F)
            g.DrawPath(pena, path)
        End Using
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        _txtBaru.FokusKan()                         ' fokus awal: Kata Sandi Baru
    End Sub

#End Region

#Region "Interaksi & validasi"

    Private Sub AturBantuBaru(pesan As String)
        If pesan.Length > 0 Then
            _bantuBaru.Text = pesan
            _bantuBaru.ForeColor = Warna.Galat
        Else
            _bantuBaru.Text = BantuanSandi
            _bantuBaru.ForeColor = Warna.TeksSekunder
        End If
    End Sub

    Private Sub SetErrBaru(pesan As String)
        _txtBaru.PesanError = pesan
        _txtBaru.DeskripsiAksesibel = pesan
        AturBantuBaru(pesan)
    End Sub

    Private Sub SetErrKonfirmasi(pesan As String)
        _txtKonfirmasi.PesanError = pesan
        _txtKonfirmasi.DeskripsiAksesibel = pesan
        _bantuKonfirmasi.Text = pesan
    End Sub

    Private Function ValidasiBaru() As Boolean
        Dim pesan As String = String.Empty
        If _txtBaru.Text.Length < UserAdminDAO.MinPanjangSandi Then
            pesan = "Minimal " & UserAdminDAO.MinPanjangSandi & " karakter."
        End If
        SetErrBaru(pesan)
        Return pesan.Length = 0
    End Function

    Private Function ValidasiKonfirmasi() As Boolean
        Dim pesan As String = String.Empty
        If Not String.Equals(_txtKonfirmasi.Text, _txtBaru.Text, StringComparison.Ordinal) Then
            pesan = "Konfirmasi kata sandi tidak cocok."
        End If
        SetErrKonfirmasi(pesan)
        Return pesan.Length = 0
    End Function

    ' Error hilang segera saat mengetik; divalidasi saat kolom ditinggalkan.
    Private Sub TxtBaru_TextChanged(sender As Object, e As EventArgs) Handles _txtBaru.TextChanged
        If _txtBaru.PesanError.Length > 0 Then SetErrBaru(String.Empty)
        If _txtKonfirmasi.PesanError.Length > 0 Then SetErrKonfirmasi(String.Empty)
    End Sub

    Private Sub TxtKonfirmasi_TextChanged(sender As Object, e As EventArgs) Handles _txtKonfirmasi.TextChanged
        If _txtKonfirmasi.PesanError.Length > 0 Then SetErrKonfirmasi(String.Empty)
    End Sub

    Private Sub TxtBaru_Keluar(sender As Object, e As EventArgs) Handles _txtBaru.Keluar
        ValidasiBaru()
    End Sub

    Private Sub TxtKonfirmasi_Keluar(sender As Object, e As EventArgs) Handles _txtKonfirmasi.Keluar
        ' Jangan menegur "tidak cocok" bila kolom konfirmasi belum disentuh sama sekali.
        If _txtKonfirmasi.Text.Length > 0 Then ValidasiKonfirmasi()
    End Sub

    Private Sub LnkSandi_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles _lnkSandi.LinkClicked
        Dim tampil As Boolean = Not _txtBaru.Tampilkan
        _txtBaru.Tampilkan = tampil
        _txtKonfirmasi.Tampilkan = tampil
        _lnkSandi.Text = If(tampil, "Sembunyikan", "Tampilkan")
        _lnkSandi.AccessibleName = If(tampil, "Sembunyikan kata sandi", "Tampilkan kata sandi")
        _lnkSandi.LinkVisited = False
        _txtBaru.FokusKan()
    End Sub

    Private Sub SetSibuk(sibuk As Boolean)
        UseWaitCursor = sibuk
        _btnSimpan.Enabled = Not sibuk
        _btnBatal.Enabled = Not sibuk
        _btnTutup.Enabled = Not sibuk
        If sibuk Then Refresh()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles _btnSimpan.Click
        _lblGalat.Text = String.Empty

        Dim baruOk As Boolean = ValidasiBaru()
        Dim konfOk As Boolean = ValidasiKonfirmasi()
        If Not baruOk Then
            _txtBaru.FokusKan()
            Return
        End If
        If Not konfOk Then
            _txtKonfirmasi.FokusKan()
            Return
        End If

        Dim hasil As HasilAksi
        SetSibuk(True)
        Try
            hasil = UserAdminDAO.ResetSandi(_data.IdUser, _txtBaru.Text)
        Finally
            SetSibuk(False)
        End Try

        If hasil = HasilAksi.Sukses Then
            _pesanToast = "Kata sandi untuk @" & _data.Username & " berhasil diperbarui."
            _txtBaru.Text = String.Empty
            _txtKonfirmasi.Text = String.Empty
            DialogResult = DialogResult.OK
        Else
            _lblGalat.Text = UserAdminDAO.PesanHasil(hasil)
            _btnSimpan.Focus()
        End If
    End Sub

#End Region

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        _txtBaru.Text = String.Empty               ' sandi tidak boleh tertinggal di kontrol (7.2 butir 5)
        _txtKonfirmasi.Text = String.Empty
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        MyBase.Dispose(disposing)
        If disposing Then
            For Each f As Font In New Font() {_fJudul, _fSub, _fLabel, _fKecil, _fTombol}
                If f IsNot Nothing Then f.Dispose()
            Next
        End If
    End Sub

End Class