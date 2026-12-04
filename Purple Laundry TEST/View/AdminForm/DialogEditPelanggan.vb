Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

Public Class DialogEditPelanggan

    Private Const RADIUS_FORM As Integer = 16
    Private Const TINGGI_FOOTER As Integer = 64
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    ''' <summary>Satu kolom form beserta slot teks bantuan/error di bawahnya.</summary>
    Private NotInheritable Class BidangForm
        Public Kolom As KolomTeksModern
        Public Info As Label
        Public Bantuan As String = String.Empty
        Public Validator As Func(Of String)
    End Class

    Private ReadOnly _bidang As New List(Of BidangForm)()
    Private _sedangFokusPaksa As Boolean

#Region "Properti hasil dialog (tidak berubah)"

    Public ReadOnly Property NamaBaru As String
        Get
            Return txtNamaEdit99.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property HpBaru As String
        Get
            Return txtHpEdit99.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property AlamatBaru As String
        Get
            Return txtAlamatEdit99.Text.Trim()
        End Get
    End Property

#End Region

    Public Sub New(pelanggan As PelangganModel.PelangganItemModel)
        InitializeComponent()
        Me.DoubleBuffered = True

        If pelanggan IsNot Nothing Then
            lblSubEdit99.Text = $"Perbarui profil #CUST-{pelanggan.IdPelanggan:000}"
            txtNamaEdit99.Text = pelanggan.Nama
            txtHpEdit99.Text = pelanggan.Telepon
            txtAlamatEdit99.Text = If(String.IsNullOrWhiteSpace(pelanggan.Alamat) OrElse pelanggan.Alamat = "-",
                                     String.Empty,
                                     pelanggan.Alamat)
        End If

        SiapkanBidang()
        PerbaruiPreviewWa()
        PerbaruiAvatar()
        TerapkanRoundedForm()

        ' Header juga bisa dipakai untuk menyeret dialog (bukan hanya area kosong)
        AddHandler avatarEdit99.MouseDown, AddressOf MulaiSeret
        AddHandler lblJudulEdit99.MouseDown, AddressOf MulaiSeret
        AddHandler lblSubEdit99.MouseDown, AddressOf MulaiSeret
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        ' Fokus awal di kolom pertama supaya langsung bisa mengetik
        txtNamaEdit99.FokusDanPilih()
    End Sub

#Region "Validasi (blur-first, error hilang saat fokus / mengetik)"

    Private Sub SiapkanBidang()
        _bidang.Add(New BidangForm With {
            .Kolom = txtNamaEdit99,
            .Info = lblInfoNamaEdit99,
            .Bantuan = String.Empty,
            .Validator = New Func(Of String)(AddressOf ValidasiNama)})

        _bidang.Add(New BidangForm With {
            .Kolom = txtHpEdit99,
            .Info = lblInfoHpEdit99,
            .Bantuan = "Awalan 0 otomatis menjadi 62 untuk WhatsApp.",
            .Validator = New Func(Of String)(AddressOf ValidasiHp)})

        ' Alamat opsional: tidak ada validasi dan tidak ada slot info
        _bidang.Add(New BidangForm With {.Kolom = txtAlamatEdit99})

        For Each item As BidangForm In _bidang
            Dim b As BidangForm = item
            AddHandler b.Kolom.Masuk, Sub(s, e) SaatMasuk(b)
            AddHandler b.Kolom.Keluar, Sub(s, e) SaatKeluar(b)
            AddHandler b.Kolom.TextChanged, Sub(s, e) SaatBerubah(b)
            TerapkanInfo(b)
        Next
    End Sub

    Private Function ValidasiNama() As String
        If String.IsNullOrWhiteSpace(txtNamaEdit99.Text) Then
            Return "Isi nama lengkap pelanggan."
        End If
        Return String.Empty
    End Function

    Private Function ValidasiHp() As String
        Dim teks As String = txtHpEdit99.Text.Trim()
        If teks.Length = 0 Then
            Return "Isi nomor telepon, contoh 08123456789."
        End If
        If teks.Any(Function(c) Not Char.IsDigit(c) AndAlso " +-()".IndexOf(c) < 0) Then
            Return "Isi dengan angka, contoh 08123456789."
        End If
        Dim jumlah As Integer = teks.Count(Function(c) Char.IsDigit(c))
        If jumlah < 8 OrElse jumlah > 15 Then
            Return "Nomor harus 8 sampai 15 digit, contoh 08123456789."
        End If
        Return String.Empty
    End Function

    ' Fokus masuk: error langsung dihapus agar pengguna bisa memperbaiki tanpa "dihakimi"
    Private Sub SaatMasuk(b As BidangForm)
        If _sedangFokusPaksa Then Return
        If Not String.IsNullOrEmpty(b.Kolom.PesanError) Then BersihkanError(b)
    End Sub

    ' Fokus keluar: pertama kali kolom boleh dinilai
    Private Sub SaatKeluar(b As BidangForm)
        Validasi(b)
    End Sub

    ' Ketikan pertama setelah error: error hilang seketika
    Private Sub SaatBerubah(b As BidangForm)
        If Not String.IsNullOrEmpty(b.Kolom.PesanError) Then BersihkanError(b)
    End Sub

    Private Function Validasi(b As BidangForm) As Boolean
        Dim pesan As String = If(b.Validator Is Nothing, String.Empty, b.Validator.Invoke())
        b.Kolom.PesanError = pesan
        TerapkanInfo(b)
        Return String.IsNullOrEmpty(pesan)
    End Function

    Private Sub BersihkanError(b As BidangForm)
        b.Kolom.PesanError = String.Empty
        TerapkanInfo(b)
    End Sub

    ' Slot di bawah kolom: error menggantikan teks bantuan (tidak bertumpuk, tidak menggeser layout)
    Private Sub TerapkanInfo(b As BidangForm)
        Dim adaError As Boolean = Not String.IsNullOrEmpty(b.Kolom.PesanError)
        If b.Info IsNot Nothing Then
            b.Info.Text = If(adaError, b.Kolom.PesanError, b.Bantuan)
            b.Info.ForeColor = If(adaError, Warna.Galat, Warna.TeksSekunder)
        End If
        b.Kolom.DeskripsiAksesibel = If(adaError, b.Kolom.PesanError, b.Bantuan)
    End Sub

#End Region

#Region "Aksi"

    ' Tombol simpan tidak pernah dinonaktifkan. Jika ada yang belum benar,
    ' semua pesan tampil sekaligus dan fokus pindah ke kolom pertama yang bermasalah.
    Private Sub btnSimpanEdit99_Click(sender As Object, e As EventArgs) Handles btnSimpanEdit99.Click
        Dim pertamaBermasalah As BidangForm = Nothing

        For Each b As BidangForm In _bidang
            If Not Validasi(b) AndAlso pertamaBermasalah Is Nothing Then
                pertamaBermasalah = b
            End If
        Next

        If pertamaBermasalah IsNot Nothing Then
            _sedangFokusPaksa = True   ' agar pesan tidak langsung terhapus oleh event fokus
            Try
                pertamaBermasalah.Kolom.FokusDanPilih()
            Finally
                _sedangFokusPaksa = False
            End Try
            Return
        End If

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub txtNamaEdit99_TextChanged(sender As Object, e As EventArgs) Handles txtNamaEdit99.TextChanged
        PerbaruiAvatar()
    End Sub

    Private Sub txtHpEdit99_TextChanged(sender As Object, e As EventArgs) Handles txtHpEdit99.TextChanged
        PerbaruiPreviewWa()
    End Sub

    Private Sub PerbaruiPreviewWa()
        Dim digits As New String(txtHpEdit99.Text.Where(Function(c) Char.IsDigit(c)).ToArray())
        If digits.StartsWith("0") Then
            digits = "62" & digits.Substring(1)
        End If
        lblWaPreviewEdit99.Text = If(String.IsNullOrEmpty(digits), "WA: -", $"WA: {digits}")
    End Sub

    Private Sub PerbaruiAvatar()
        avatarEdit99.Inisial = HitungInisial(txtNamaEdit99.Text)
    End Sub

    Private Shared Function HitungInisial(nama As String) As String
        If String.IsNullOrWhiteSpace(nama) Then Return "?"
        Dim kata As String() = nama.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        Dim hasil As String = kata(0).Substring(0, 1)
        If kata.Length > 1 Then
            hasil &= kata(kata.Length - 1).Substring(0, 1)
        End If
        Return hasil.ToUpperInvariant()
    End Function

#End Region

#Region "Tampilan form: sudut membulat, footer, border, seret jendela"

    Private Sub TerapkanRoundedForm()
        If Me.Width <= 0 OrElse Me.Height <= 0 Then Return
        Using path As GraphicsPath = PathBulat(New RectangleF(0, 0, Me.Width, Me.Height), Skala(Me, RADIUS_FORM))
            Dim lama As Region = Me.Region
            Me.Region = New Region(path)
            If lama IsNot Nothing Then lama.Dispose()
        End Using
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        TerapkanRoundedForm()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim yFooter As Single = Me.ClientSize.Height - Skala(Me, TINGGI_FOOTER)

        ' Footer: permukaan satu tingkat di atas kanvas, dipisah garis tipis
        Using sikat As New SolidBrush(Warna.Permukaan)
            g.FillRectangle(sikat, 0.0F, yFooter, CSng(Me.Width), Me.Height - yFooter)
        End Using
        Using penGaris As New Pen(Warna.GarisHalus, 1.0F)
            g.DrawLine(penGaris, 0.0F, yFooter, CSng(Me.Width), yFooter)
        End Using

        ' Border form (digambar terakhir agar menutup tepi footer)
        Dim rectBorder As New RectangleF(0.5F, 0.5F, Me.Width - 1.0F, Me.Height - 1.0F)
        Using path As GraphicsPath = PathBulat(rectBorder, Skala(Me, RADIUS_FORM)),
              penBorder As New Pen(Warna.GarisHalus, 1.0F)
            g.DrawPath(penBorder, path)
        End Using
    End Sub

    Private Sub MulaiSeret(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            ReleaseCapture()
            SendMessage(Me.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        MulaiSeret(Me, e)
    End Sub

#End Region

End Class