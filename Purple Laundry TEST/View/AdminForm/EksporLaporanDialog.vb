Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO

''' <summary>
''' Form ekspor laporan bergaya "Tambah pelanggan": latar gelap, kartu putih, input bersudut bulat.
''' Tata letak ada di EksporLaporanDialog.Designer.vb; file ini hanya berisi logika.
''' Nama laporan dibuat otomatis dari tanggal awal & akhir (dikirim lewat konstruktor).
''' Pakai: dlg.ShowDialog(formUtama)
''' </summary>
Public Class EksporLaporanDialog

    Private Shared ReadOnly BorderAbu As Color = Color.FromArgb(222, 225, 234)

    Private _overlay As Form
    Private ReadOnly _namaOtomatis As String

    Public ReadOnly Property PilihCsv As Boolean
        Get
            Return chkCsv99.Checked
        End Get
    End Property

    Public ReadOnly Property PilihPdf As Boolean
        Get
            Return chkPdf99.Checked
        End Get
    End Property

    Public ReadOnly Property FolderTujuan As String
        Get
            Return tbFolder99.Text.Trim()
        End Get
    End Property

    ''' <summary>Nama file (tanpa ekstensi): isian pengguna bila ada, jika kosong memakai nama otomatis.</summary>
    Public ReadOnly Property NamaLaporan As String
        Get
            Dim nama As String = BersihkanNamaFile(tbNama99.Text)
            Return If(nama = "", _namaOtomatis, nama)
        End Get
    End Property

    Private Shared Function BersihkanNamaFile(teks As String) As String
        Dim nama As String = If(teks, "").Trim()
        For Each ekstensi As String In {".csv", ".pdf"}
            If nama.EndsWith(ekstensi, StringComparison.OrdinalIgnoreCase) Then
                nama = nama.Substring(0, nama.Length - ekstensi.Length)
            End If
        Next
        For Each ch As Char In Path.GetInvalidFileNameChars()
            nama = nama.Replace(ch.ToString(), "")
        Next
        Return nama.Trim().TrimEnd("."c)
    End Function

    Public Sub New(namaLaporanOtomatis As String)
        InitializeComponent()

        _namaOtomatis = namaLaporanOtomatis
        lblHint99.Text = "Nama otomatis: " & namaLaporanOtomatis
        tbFolder99.Text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

        AcceptButton = btnEkspor99
        CancelButton = btnBatal99

        ' Tombol bulat seperti tombol di menu lain
        UiHelper.TerapkanTombolBulat(btnEkspor99, 10)
        UiHelper.TerapkanTombolBulat(btnBatal99, 10, BorderAbu)
        UiHelper.TerapkanTombolBulat(btnPilihFolder99, 10, BorderAbu)
    End Sub

    ' ------------------------------------------------------------------ Gambar kolom input bulat
    Private Sub Input_Paint(sender As Object, e As PaintEventArgs) Handles pnlNama99.Paint, pnlFolder99.Paint
        Dim pnl As Panel = DirectCast(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using path As GraphicsPath = BuatPath(New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 10),
              pen As New Pen(BorderAbu, 1)
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

    Private Shared Function BuatPath(r As Rectangle, radius As Integer) As GraphicsPath
        Dim d As Integer = radius * 2
        Dim path As New GraphicsPath()
        path.AddArc(r.X, r.Y, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    ' ------------------------------------------------------------------ Latar gelap
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        If Owner IsNot Nothing Then
            _overlay = New Form() With {
                .FormBorderStyle = FormBorderStyle.None,
                .StartPosition = FormStartPosition.Manual,
                .ShowInTaskbar = False,
                .BackColor = Color.Black,
                .Opacity = 0.55,
                .Bounds = Owner.RectangleToScreen(Owner.ClientRectangle)
            }
            _overlay.Show(Owner)
        End If
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        BringToFront()
        Activate()
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If _overlay IsNot Nothing Then
            _overlay.Close()
            _overlay.Dispose()
            _overlay = Nothing
        End If
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using pen As New Pen(BorderAbu, 1)
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1)
        End Using
    End Sub

    ' ------------------------------------------------------------------ Event
    Private Sub PilihanBerubah(sender As Object, e As EventArgs) _
        Handles chkCsv99.CheckedChanged, chkPdf99.CheckedChanged
        btnEkspor99.Enabled = chkCsv99.Checked OrElse chkPdf99.Checked
    End Sub

    Private Sub btnPilihFolder99_Click(sender As Object, e As EventArgs) Handles btnPilihFolder99.Click
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "Pilih folder tujuan ekspor"
            If Directory.Exists(tbFolder99.Text) Then fbd.SelectedPath = tbFolder99.Text
            If fbd.ShowDialog(Me) = DialogResult.OK Then tbFolder99.Text = fbd.SelectedPath
        End Using
    End Sub

    Private Sub btnBatal99_Click(sender As Object, e As EventArgs) Handles btnBatal99.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub btnEkspor99_Click(sender As Object, e As EventArgs) Handles btnEkspor99.Click
        If Not (chkCsv99.Checked OrElse chkPdf99.Checked) Then
            MessageBox.Show(Me, "Pilih minimal satu format file.", "Ekspor Data",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not Directory.Exists(tbFolder99.Text) Then
            MessageBox.Show(Me, "Folder tujuan tidak ditemukan. Silakan pilih folder lain.", "Ekspor Data",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        DialogResult = DialogResult.OK
        Close()
    End Sub

End Class
