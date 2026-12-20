Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Text.RegularExpressions
Imports System.Windows.Forms

' =====================================================================
'  DialogUser.vb   (tahap F4)
'  Dialog Tambah / Ubah user. Tanpa Designer. Berisi:
'    - KolomSandiModern : kolom sandi bertitik (juga dipakai F5)
'    - DialogUser       : dialog modal Tambah/Ubah
'
'  Pemakaian (dari KelolaUser):
'    Using dlg As New DialogUser(False, Nothing, IdAkunLogin())   ' Tambah
'    Using dlg As New DialogUser(True, u, IdAkunLogin())          ' Ubah
'      If dlg.ShowDialog(induk) = DialogResult.OK Then SelesaiAksi(dlg.PesanToast, JenisToast.Sukses)
'
'  Dialog menyimpan sendiri lewat UserAdminDAO dan menampilkan error
'  inline (duplikat username di kolom username). Sandi dikosongkan saat ditutup.
' =====================================================================

''' <summary>Kolom sandi: pola sama dengan KolomTeksModern, tetapi bertitik dan bisa ditampilkan.</summary>
<DesignerCategory("Code")>
Friend Class KolomSandiModern
    Inherits UserControl

    Private WithEvents _teks As New TextBox()
    Private _pesanError As String = String.Empty
    Private _petunjuk As String = String.Empty

    Public Event Masuk As EventHandler
    Public Event Keluar As EventHandler

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Cursor = Cursors.IBeam
        _teks.BorderStyle = BorderStyle.None
        _teks.BackColor = Color.White
        _teks.ForeColor = Warna.TeksUtama
        _teks.UseSystemPasswordChar = True
        Controls.Add(_teks)
        TataLetak()
    End Sub

    Public Overrides Property Text As String
        Get
            If _teks Is Nothing Then Return MyBase.Text
            Return _teks.Text
        End Get
        Set(value As String)
            If _teks Is Nothing Then
                MyBase.Text = value
            Else
                _teks.Text = value
            End If
        End Set
    End Property

    ''' <summary>True = karakter terlihat; False (bawaan) = bertitik.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Tampilkan As Boolean
        Get
            Return Not _teks.UseSystemPasswordChar
        End Get
        Set(value As Boolean)
            _teks.UseSystemPasswordChar = Not value
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Petunjuk As String
        Get
            Return _petunjuk
        End Get
        Set(value As String)
            _petunjuk = If(value, String.Empty)
            TextBoxPlaceholder.SetCueBanner(_teks, _petunjuk)
        End Set
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property NamaAksesibel As String
        Get
            Return _teks.AccessibleName
        End Get
        Set(value As String)
            _teks.AccessibleName = value
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DeskripsiAksesibel As String
        Get
            Return _teks.AccessibleDescription
        End Get
        Set(value As String)
            _teks.AccessibleDescription = value
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property PesanError As String
        Get
            Return _pesanError
        End Get
        Set(value As String)
            _pesanError = If(value, String.Empty)
            Invalidate()
        End Set
    End Property

    Friend Sub FokusKan()
        _teks.Focus()
    End Sub

    Private Sub Teks_Enter(sender As Object, e As EventArgs) Handles _teks.Enter
        Invalidate()
        RaiseEvent Masuk(Me, EventArgs.Empty)
    End Sub

    Private Sub Teks_Leave(sender As Object, e As EventArgs) Handles _teks.Leave
        Invalidate()
        RaiseEvent Keluar(Me, EventArgs.Empty)
    End Sub

    Private Sub Teks_TextChanged(sender As Object, e As EventArgs) Handles _teks.TextChanged
        OnTextChanged(EventArgs.Empty)
    End Sub

    Private Sub TataLetak()
        If _teks Is Nothing Then Return
        Dim px As Integer = Skala(Me, 12)
        _teks.Width = Math.Max(10, Width - px * 2)
        _teks.Left = px
        _teks.Top = Math.Max(0, (Height - _teks.Height) \ 2)
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        TataLetak()
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        If _teks IsNot Nothing Then
            _teks.Font = Font
            TataLetak()
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        _teks.Focus()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim fokus As Boolean = _teks.Focused
        Dim adaError As Boolean = Not String.IsNullOrEmpty(_pesanError)
        Dim warnaGaris As Color = If(adaError, Warna.Galat, If(fokus, Warna.Aksen, Warna.BorderInput))
        Dim tebal As Single = If(fokus OrElse adaError, Skala(Me, 2), Skala(Me, 1))

        Dim r As New RectangleF(tebal / 2.0F, tebal / 2.0F, Width - tebal, Height - tebal)
        Using path As GraphicsPath = PathBulat(r, Skala(Me, 8)),
              pena As New Pen(warnaGaris, tebal)
            g.DrawPath(pena, path)
        End Using
    End Sub

End Class

''' <summary>Dialog modal Tambah / Ubah user (handoff 6.5, aturan 7.1 & 7.2).</summary>
<DesignerCategory("Code")>
Friend Class DialogUser
    Inherits Form

    Private Const TeksHintKasir As String =
        "Role Kasir: Dapat menginput transaksi cucian & pembayaran, namun tidak dapat mengubah harga layanan atau mengelola user."
    Private Const TeksHintAdmin As String =
        "Role Admin: Memiliki akses penuh termasuk mengatur harga layanan, melihat laporan keuangan, dan mengelola akun user lain."

    Private Shared ReadOnly PolaUsername As New Regex("^[A-Za-z0-9_.-]{3,50}$", RegexOptions.Compiled)
    Private Shared ReadOnly PolaNoHp As New Regex("^[0-9+\-\s]*$", RegexOptions.Compiled)

    ''' <summary>Kotak penjelasan role (kartu berwarna lembut, teks dibungkus).</summary>
    Private Class KotakHintRole
        Inherits Control

        Private Const FlagTeks As TextFormatFlags =
            TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or
            TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding

        Private _latar As Color = Color.White
        Private _tepi As Color = Warna.GarisHalus
        Private _warnaTeks As Color = Warna.TeksUtama

        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            SetStyle(ControlStyles.Selectable, False)
            TabStop = False
            BackColor = Color.White
            AccessibleRole = AccessibleRole.StaticText
        End Sub

        Friend Sub Atur(teks As String, latar As Color, tepi As Color, warnaTeks As Color)
            _latar = latar
            _tepi = tepi
            _warnaTeks = warnaTeks
            Text = teks
            AccessibleName = teks
            Invalidate()
        End Sub

        Friend Function TinggiUntuk(teks As String, lebar As Integer) As Integer
            Dim lebarTeks As Integer = Math.Max(10, lebar - Skala(Me, 14) * 2)
            Dim h As Integer = TextRenderer.MeasureText(teks, Font, New Size(lebarTeks, Integer.MaxValue), FlagTeks).Height
            Return h + Skala(Me, 10) * 2
        End Function

        Protected Overrides Sub OnTextChanged(e As EventArgs)
            MyBase.OnTextChanged(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g As Graphics = e.Graphics
            g.Clear(BackColor)
            g.SmoothingMode = SmoothingMode.AntiAlias

            Dim r As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
            Using path As GraphicsPath = PathBulat(r, Skala(Me, 10)),
                  sikat As New SolidBrush(_latar),
                  pena As New Pen(_tepi, 1.0F)
                g.FillPath(sikat, path)
                g.DrawPath(pena, path)
            End Using

            Dim padX As Integer = Skala(Me, 14)
            Dim padY As Integer = Skala(Me, 10)
            TextRenderer.DrawText(g, Text, Font,
                                  New Rectangle(padX, padY, Math.Max(1, Width - padX * 2), Math.Max(1, Height - padY * 2)),
                                  _warnaTeks, _latar, FlagTeks)
        End Sub
    End Class

    ' ---- Data ----
    Private ReadOnly _modeUbah As Boolean
    Private ReadOnly _idPemanggil As Integer
    Private ReadOnly _awal As UserRow
    Private ReadOnly _akunSendiri As Boolean
    Private _pesanToast As String = String.Empty

    ' ---- Kontrol ----
    Private ReadOnly _lblJudul As Label
    Private ReadOnly _lblSub As Label
    Private ReadOnly _btnTutup As New TombolModern()
    Private ReadOnly _sepHeader As New Panel()
    Private ReadOnly _sepFooter As New Panel()

    Private ReadOnly _lblNama As Label
    Private ReadOnly _lblUsername As Label
    Private ReadOnly _lblHp As Label
    Private ReadOnly _lblRole As Label
    Private ReadOnly _lblSandi As Label
    Private ReadOnly _lblAlamat As Label

    Private WithEvents _txtNama As New KolomTeksModern()
    Private WithEvents _txtUsername As New KolomTeksModern()
    Private WithEvents _txtHp As New KolomTeksModern()
    Private WithEvents _cmbRole As New ComboModern()
    Private WithEvents _txtSandi As New KolomSandiModern()
    Private WithEvents _lnkSandi As New LinkLabel()
    Private ReadOnly _txtAlamat As New KolomTeksModern()

    Private ReadOnly _errNama As Label
    Private ReadOnly _errUsername As Label
    Private ReadOnly _errHp As Label
    Private ReadOnly _noteRole As Label
    Private ReadOnly _infoSandi As Label
    Private ReadOnly _lblGalat As Label
    Private ReadOnly _hint As New KotakHintRole()

    Private WithEvents _btnSimpan As New TombolModern()
    Private ReadOnly _btnBatal As New TombolModern()

    ' ---- Font ----
    Private ReadOnly _fJudul As Font
    Private ReadOnly _fSub As Font
    Private ReadOnly _fLabel As Font
    Private ReadOnly _fKecil As Font
    Private ReadOnly _fHint As Font
    Private ReadOnly _fTombol As Font

    ''' <summary>Pesan toast sukses untuk KelolaUser (terisi setelah DialogResult.OK).</summary>
    Friend ReadOnly Property PesanToast As String
        Get
            Return _pesanToast
        End Get
    End Property

    ''' <param name="modeUbah">False = Tambah, True = Ubah</param>
    ''' <param name="data">User yang diubah (wajib bila modeUbah; diabaikan saat Tambah)</param>
    ''' <param name="idPemanggil">Id akun yang sedang login</param>
    Public Sub New(modeUbah As Boolean, data As UserRow, idPemanggil As Integer)
        MyBase.New()
        If modeUbah AndAlso data Is Nothing Then Throw New ArgumentNullException(NameOf(data))

        _modeUbah = modeUbah
        _idPemanggil = idPemanggil
        _awal = data
        _akunSendiri = modeUbah AndAlso data.IdUser = idPemanggil

        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterParent
        ShowInTaskbar = False
        KeyPreview = False

        Dim fam As FontFamily = Font.FontFamily
        _fJudul = New Font(fam, 14.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fSub = New Font(fam, 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        _fLabel = New Font(fam, 9.0F, FontStyle.Bold, GraphicsUnit.Point)
        _fKecil = New Font(fam, 8.5F, FontStyle.Regular, GraphicsUnit.Point)
        _fHint = New Font(fam, 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        _fTombol = New Font(fam, 9.5F, FontStyle.Bold, GraphicsUnit.Point)

        _lblJudul = BuatLabel(If(modeUbah, "Ubah Data User", "Tambah User Baru"), _fJudul, Warna.TeksUtama)
        _lblSub = BuatLabel(If(modeUbah, "Perbarui profil & hak akses untuk @" & data.Username,
                               "Buat akun login baru untuk staf Purple Laundry"), _fSub, Warna.TeksSekunder)
        _lblNama = BuatLabel("Nama Lengkap *", _fLabel, Warna.TeksUtama)
        _lblUsername = BuatLabel("Username Login *", _fLabel, Warna.TeksUtama)
        _lblHp = BuatLabel("Nomor HP / WhatsApp", _fLabel, Warna.TeksUtama)
        _lblRole = BuatLabel("Role Hak Akses *", _fLabel, Warna.TeksUtama)
        _lblSandi = BuatLabel("Kata Sandi Awal *", _fLabel, Warna.TeksUtama)
        _lblAlamat = BuatLabel("Alamat", _fLabel, Warna.TeksUtama)
        _errNama = BuatLabel("", _fKecil, Warna.Galat)
        _errUsername = BuatLabel("", _fKecil, Warna.Galat)
        _errHp = BuatLabel("", _fKecil, Warna.Galat)
        _noteRole = BuatLabel("", _fKecil, Warna.TeksSekunder)
        _infoSandi = BuatLabel("", _fKecil, Warna.TeksSekunder)
        _lblGalat = BuatLabel("", _fKecil, Warna.Galat)

        BangunKontrol()
        IsiAwal()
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

#Region "Bangun kontrol"

    Private Sub BangunKontrol()
        Text = _lblJudul.Text          ' nama jendela untuk pembaca layar

        _btnTutup.Gaya = GayaTombol.Ikon
        _btnTutup.Text = "Tutup"
        _btnTutup.AccessibleName = "Tutup dialog"
        _btnTutup.BackColor = Color.White
        _btnTutup.DialogResult = DialogResult.Cancel

        _sepHeader.BackColor = WarnaUser.PemisahBaris
        _sepHeader.TabStop = False
        _sepFooter.BackColor = WarnaUser.PemisahBaris
        _sepFooter.TabStop = False

        _txtNama.Petunjuk = "Contoh: Rina Kartika"
        _txtNama.NamaAksesibel = "Nama lengkap (wajib)"
        _txtUsername.Petunjuk = "Contoh: rina_kasir"
        _txtUsername.NamaAksesibel = "Username login (wajib)"
        _txtHp.Petunjuk = "Contoh: 081234567890"
        _txtHp.NamaAksesibel = "Nomor HP atau WhatsApp"

        _cmbRole.NamaAksesibel = "Role hak akses"
        _cmbRole.TambahItem("Kasir (Operasional Transaksi)", "kasir")
        _cmbRole.TambahItem("Admin (Akses Penuh)", "admin")
        _cmbRole.IndeksTerpilih = 0

        _hint.Font = _fHint

        _txtSandi.Petunjuk = "Minimal " & UserAdminDAO.MinPanjangSandi & " karakter"
        _txtSandi.NamaAksesibel = "Kata sandi awal (wajib)"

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

        _txtAlamat.Multiline = True
        _txtAlamat.NamaAksesibel = "Alamat"

        _btnBatal.Text = "Batal"
        _btnBatal.Gaya = GayaTombol.Sekunder
        _btnBatal.Font = _fTombol
        _btnBatal.BackColor = Color.White
        _btnBatal.DialogResult = DialogResult.Cancel

        _btnSimpan.Text = If(_modeUbah, "Simpan Perubahan", "Simpan User")
        _btnSimpan.Gaya = GayaTombol.Utama
        _btnSimpan.Font = _fTombol
        _btnSimpan.BackColor = Color.White
        ' DialogResult tombol Simpan dibiarkan None: dialog hanya ditutup setelah DAO sukses.

        ' Urutan Tab
        _txtNama.TabIndex = 0
        _txtUsername.TabIndex = 1
        _txtHp.TabIndex = 2
        _cmbRole.TabIndex = 3
        _txtSandi.TabIndex = 4
        _lnkSandi.TabIndex = 5
        _txtAlamat.TabIndex = 6
        _btnSimpan.TabIndex = 7
        _btnBatal.TabIndex = 8
        _btnTutup.TabIndex = 9

        Controls.AddRange(New Control() {
            _lblJudul, _lblSub, _btnTutup, _sepHeader,
            _lblNama, _txtNama, _errNama,
            _lblUsername, _txtUsername, _errUsername,
            _lblHp, _txtHp, _errHp,
            _lblRole, _cmbRole, _noteRole,
            _hint,
            _lblSandi, _lnkSandi, _txtSandi, _infoSandi,
            _lblAlamat, _txtAlamat,
            _lblGalat, _sepFooter, _btnSimpan, _btnBatal
        })

        AcceptButton = _btnSimpan
        CancelButton = _btnBatal

        _lblSandi.Visible = Not _modeUbah
        _lnkSandi.Visible = Not _modeUbah
        _txtSandi.Visible = Not _modeUbah
        _infoSandi.Visible = Not _modeUbah
    End Sub

    Private Sub IsiAwal()
        AturBawah(_errNama, String.Empty, String.Empty)
        AturBawah(_errUsername, String.Empty, "Huruf, angka, titik, strip, underscore (3-50 karakter).")
        AturBawah(_errHp, String.Empty, String.Empty)
        AturBawah(_infoSandi, String.Empty, "Disimpan dalam bentuk hash terenkripsi di database.")

        If _modeUbah Then
            _txtNama.Text = _awal.NamaLengkap
            _txtUsername.Text = _awal.Username
            _txtHp.Text = _awal.NoHp
            _txtAlamat.Text = _awal.Alamat
            _cmbRole.PilihBerdasarkanNilai(If(_awal.IsAdmin, "admin", "kasir"))
            If _akunSendiri Then
                ' Anti demosi diri (7.2): role akun sendiri dikunci ke Admin.
                _cmbRole.PilihBerdasarkanNilai("admin")
                _cmbRole.Enabled = False
                _noteRole.Text = "Role akun Anda sendiri tidak dapat diubah."
            End If
        End If
        PerbaruiHint()
    End Sub

#End Region

#Region "Tata letak"

    Private Function BlokKolom(lbl As Label, fld As Control, bawah As Label,
                               x As Integer, y As Integer, w As Integer, hField As Integer) As Integer
        lbl.SetBounds(x, y, w, _fLabel.Height)
        y += _fLabel.Height + Px(4)
        fld.SetBounds(x, y, w, hField)
        y += hField + Px(2)
        bawah.SetBounds(x, y, w, _fKecil.Height + Px(2))
        Return y + bawah.Height
    End Function

    Private Sub Susun()
        Dim lebar As Integer = Px(512)
        Dim pad As Integer = Px(24)
        Dim lc As Integer = lebar - pad * 2
        Dim gap As Integer = Px(16)
        Dim wCol As Integer = (lc - gap) \ 2
        Dim hField As Integer = Px(38)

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

        ' Baris 1: Nama | Username
        Dim yA As Integer = BlokKolom(_lblNama, _txtNama, _errNama, pad, y, wCol, hField)
        Dim yB As Integer = BlokKolom(_lblUsername, _txtUsername, _errUsername, pad + wCol + gap, y, lc - wCol - gap, hField)
        y = Math.Max(yA, yB) + Px(8)

        ' Baris 2: No HP | Role
        yA = BlokKolom(_lblHp, _txtHp, _errHp, pad, y, wCol, hField)
        yB = BlokKolom(_lblRole, _cmbRole, _noteRole, pad + wCol + gap, y, lc - wCol - gap, hField)
        y = Math.Max(yA, yB) + Px(8)

        ' Kotak hint role (tinggi tetap = teks terpanjang -> tanpa lompatan layout)
        Dim hHint As Integer = Math.Max(_hint.TinggiUntuk(TeksHintKasir, lc), _hint.TinggiUntuk(TeksHintAdmin, lc))
        _hint.SetBounds(pad, y, lc, hHint)
        y += hHint + Px(14)

        ' Kata sandi awal (hanya mode Tambah)
        If Not _modeUbah Then
            Dim wLink As Integer = Px(100)
            _lblSandi.SetBounds(pad, y, lc - wLink, _fLabel.Height)
            _lnkSandi.SetBounds(pad + lc - wLink, y, wLink, _fLabel.Height)
            y += _fLabel.Height + Px(4)
            _txtSandi.SetBounds(pad, y, lc, hField)
            y += hField + Px(2)
            _infoSandi.SetBounds(pad, y, lc, _fKecil.Height + Px(2))
            y += _infoSandi.Height + Px(8)
        End If

        ' Alamat (2 baris)
        _lblAlamat.SetBounds(pad, y, lc, _fLabel.Height)
        y += _fLabel.Height + Px(4)
        _txtAlamat.SetBounds(pad, y, lc, Px(64))
        y += Px(64) + Px(10)

        ' Galat umum (tinggi tetap)
        _lblGalat.SetBounds(pad, y, lc, _fKecil.Height + Px(2))
        y += _lblGalat.Height + Px(8)

        ' Footer
        _sepFooter.SetBounds(0, y, lebar, 1)
        y += 1 + Px(16)
        Dim hBtn As Integer = Px(40)
        Dim wSimpan As Integer = Px(If(_modeUbah, 160, 130))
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
        _txtNama.FokusDanPilih()           ' fokus awal: Nama Lengkap
    End Sub

#End Region

#Region "Interaksi & validasi"

    Private Sub AturBawah(lbl As Label, pesan As String, bantuan As String)
        If pesan.Length > 0 Then
            lbl.Text = pesan
            lbl.ForeColor = Warna.Galat
        Else
            lbl.Text = bantuan
            lbl.ForeColor = Warna.TeksSekunder
        End If
    End Sub

    Private Sub AturGalat(pesan As String)
        _lblGalat.Text = pesan
    End Sub

    Private Sub PerbaruiHint()
        If _cmbRole.NilaiTerpilih = "admin" Then
            _hint.Atur(TeksHintAdmin, WarnaUser.HintAdminLatar, WarnaUser.HintAdminTepi, Warna.TeksUtama)
        Else
            _hint.Atur(TeksHintKasir, WarnaUser.HintKasirLatar, WarnaUser.HintKasirTepi, WarnaUser.HintKasirTeks)
        End If
    End Sub

    Private Sub CmbRole_PilihanBerubah(sender As Object, e As EventArgs) Handles _cmbRole.PilihanBerubah
        PerbaruiHint()
    End Sub

    Private Sub LnkSandi_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles _lnkSandi.LinkClicked
        _txtSandi.Tampilkan = Not _txtSandi.Tampilkan
        _lnkSandi.Text = If(_txtSandi.Tampilkan, "Sembunyikan", "Tampilkan")
        _lnkSandi.AccessibleName = If(_txtSandi.Tampilkan, "Sembunyikan kata sandi", "Tampilkan kata sandi")
        _lnkSandi.LinkVisited = False
        _txtSandi.FokusKan()
    End Sub

    ' Error hilang segera saat pengguna mengetik; divalidasi saat kolom ditinggalkan.
    Private Sub TxtNama_TextChanged(sender As Object, e As EventArgs) Handles _txtNama.TextChanged
        If _txtNama.PesanError.Length > 0 Then SetErrNama(String.Empty)
    End Sub

    Private Sub TxtUsername_TextChanged(sender As Object, e As EventArgs) Handles _txtUsername.TextChanged
        If _txtUsername.PesanError.Length > 0 Then SetErrUsername(String.Empty)
    End Sub

    Private Sub TxtHp_TextChanged(sender As Object, e As EventArgs) Handles _txtHp.TextChanged
        If _txtHp.PesanError.Length > 0 Then SetErrHp(String.Empty)
    End Sub

    Private Sub TxtSandi_TextChanged(sender As Object, e As EventArgs) Handles _txtSandi.TextChanged
        If _txtSandi.PesanError.Length > 0 Then SetErrSandi(String.Empty)
    End Sub

    Private Sub TxtNama_Keluar(sender As Object, e As EventArgs) Handles _txtNama.Keluar
        ValidasiNama()
    End Sub

    Private Sub TxtUsername_Keluar(sender As Object, e As EventArgs) Handles _txtUsername.Keluar
        ValidasiUsername()
    End Sub

    Private Sub TxtHp_Keluar(sender As Object, e As EventArgs) Handles _txtHp.Keluar
        ValidasiHp()
    End Sub

    Private Sub TxtSandi_Keluar(sender As Object, e As EventArgs) Handles _txtSandi.Keluar
        ValidasiSandi()
    End Sub

    Private Sub SetErrNama(pesan As String)
        _txtNama.PesanError = pesan
        _txtNama.DeskripsiAksesibel = pesan
        AturBawah(_errNama, pesan, String.Empty)
    End Sub

    Private Sub SetErrUsername(pesan As String)
        _txtUsername.PesanError = pesan
        _txtUsername.DeskripsiAksesibel = pesan
        AturBawah(_errUsername, pesan, "Huruf, angka, titik, strip, underscore (3-50 karakter).")
    End Sub

    Private Sub SetErrHp(pesan As String)
        _txtHp.PesanError = pesan
        _txtHp.DeskripsiAksesibel = pesan
        AturBawah(_errHp, pesan, String.Empty)
    End Sub

    Private Sub SetErrSandi(pesan As String)
        _txtSandi.PesanError = pesan
        _txtSandi.DeskripsiAksesibel = pesan
        AturBawah(_infoSandi, pesan, "Disimpan dalam bentuk hash terenkripsi di database.")
    End Sub

    Private Function ValidasiNama() As Boolean
        Dim v As String = _txtNama.Text.Trim()
        Dim pesan As String = String.Empty
        If v.Length = 0 Then
            pesan = "Nama lengkap wajib diisi."
        ElseIf v.Length > 100 Then
            pesan = "Nama lengkap maksimal 100 karakter."
        End If
        SetErrNama(pesan)
        Return pesan.Length = 0
    End Function

    Private Function ValidasiUsername() As Boolean
        Dim pesan As String = String.Empty
        If Not PolaUsername.IsMatch(_txtUsername.Text.Trim()) Then
            pesan = "Username 3-50 karakter: huruf, angka, titik, strip, atau underscore tanpa spasi."
        End If
        SetErrUsername(pesan)
        Return pesan.Length = 0
    End Function

    Private Function ValidasiHp() As Boolean
        Dim v As String = _txtHp.Text.Trim()
        Dim pesan As String = String.Empty
        If v.Length > 20 OrElse Not PolaNoHp.IsMatch(v) Then pesan = "Nomor HP tidak valid."
        SetErrHp(pesan)
        Return pesan.Length = 0
    End Function

    Private Function ValidasiSandi() As Boolean
        If _modeUbah Then Return True
        Dim pesan As String = String.Empty
        If _txtSandi.Text.Length < UserAdminDAO.MinPanjangSandi Then
            pesan = "Minimal " & UserAdminDAO.MinPanjangSandi & " karakter."
        End If
        SetErrSandi(pesan)
        Return pesan.Length = 0
    End Function

    ''' <summary>Validasi semua kolom; fokus ke kolom pertama yang salah.</summary>
    Private Function ValidasiSemua() As Boolean
        Dim pertama As Action = Nothing
        If Not ValidasiNama() Then pertama = Sub() _txtNama.FokusDanPilih()
        If Not ValidasiUsername() AndAlso pertama Is Nothing Then pertama = Sub() _txtUsername.FokusDanPilih()
        If Not ValidasiHp() AndAlso pertama Is Nothing Then pertama = Sub() _txtHp.FokusDanPilih()
        If Not ValidasiSandi() AndAlso pertama Is Nothing Then pertama = Sub() _txtSandi.FokusKan()
        If pertama IsNot Nothing Then
            pertama()
            Return False
        End If
        Return True
    End Function

    Private Function BuatUserDariForm() As UserRow
        Dim u As New UserRow()
        If _modeUbah Then
            u.IdUser = _awal.IdUser
            u.IsActive = _awal.IsActive
            u.CreatedAt = _awal.CreatedAt
        End If
        u.NamaLengkap = _txtNama.Text.Trim()
        u.Username = _txtUsername.Text.Trim()
        u.NoHp = _txtHp.Text.Trim()
        u.Alamat = _txtAlamat.Text.Trim()
        Dim admin As Boolean = _akunSendiri OrElse _cmbRole.NilaiTerpilih = "admin"
        u.Role = If(admin, "admin", "kasir")
        Return u
    End Function

    Private Sub SetSibuk(sibuk As Boolean)
        UseWaitCursor = sibuk
        _btnSimpan.Enabled = Not sibuk
        _btnBatal.Enabled = Not sibuk
        _btnTutup.Enabled = Not sibuk
        If sibuk Then Refresh()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles _btnSimpan.Click
        AturGalat(String.Empty)
        If Not ValidasiSemua() Then Return

        Dim u As UserRow = BuatUserDariForm()
        Dim hasil As HasilAksi
        SetSibuk(True)
        Try
            If _modeUbah Then
                hasil = UserAdminDAO.UbahUser(u, _idPemanggil)
            Else
                hasil = UserAdminDAO.TambahUser(u, _txtSandi.Text)
            End If
        Finally
            SetSibuk(False)
        End Try

        Select Case hasil
            Case HasilAksi.Sukses
                If _modeUbah Then
                    _pesanToast = "Data user """ & u.NamaLengkap & """ berhasil diperbarui."
                Else
                    _pesanToast = "User baru """ & u.NamaLengkap & """ (@" & u.Username & ") berhasil ditambahkan!"
                End If
                _txtSandi.Text = String.Empty
                DialogResult = DialogResult.OK

            Case HasilAksi.UsernameDuplikat
                SetErrUsername("Username ""@" & u.Username & """ sudah digunakan oleh user lain.")
                _txtUsername.FokusDanPilih()

            Case Else
                AturGalat(UserAdminDAO.PesanHasil(hasil))
                _btnSimpan.Focus()
        End Select
    End Sub

#End Region

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        _txtSandi.Text = String.Empty      ' sandi tidak boleh tertinggal di kontrol (7.2 butir 5)
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        MyBase.Dispose(disposing)
        If disposing Then
            For Each f As Font In New Font() {_fJudul, _fSub, _fLabel, _fKecil, _fHint, _fTombol}
                If f IsNot Nothing Then f.Dispose()
            Next
        End If
    End Sub

End Class