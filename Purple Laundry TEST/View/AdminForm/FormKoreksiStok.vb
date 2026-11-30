Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization

Public Class FormKoreksiStok

    Private Const RADIUS_KARTU As Integer = 16
    Private Const RADIUS_INPUT As Integer = 12
    Private Const RADIUS_TOMBOL As Integer = 11

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")

    Private ReadOnly _daftarStok As List(Of StokModel.BarangStokItem)
    Private ReadOnly _idUserAktif As Integer
    Private ReadOnly _idStokAwal As Integer?

    Private _sedangMemuat As Boolean = False
    Private _barangTerpilih As StokModel.BarangStokItem

    Public IdStokDiproses As Integer

    Public Sub New(daftarStok As List(Of StokModel.BarangStokItem),
                   idUserAktif As Integer,
                   Optional idStokAwal As Integer? = Nothing)
        InitializeComponent()

        _daftarStok = If(daftarStok, New List(Of StokModel.BarangStokItem)())
        _idUserAktif = idUserAktif
        _idStokAwal = idStokAwal
    End Sub

    Private Sub FormKoreksiStok_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _sedangMemuat = True

        UiHelper.TerapkanTombolBulat(btnSimpanKoreksi, RADIUS_TOMBOL)
        UiHelper.TerapkanTombolBulat(btnBatal, RADIUS_TOMBOL)
        TerapkanRegionBulat(pnlCard, RADIUS_KARTU)
        TerapkanRegionBulat(pnlRingkasan, RADIUS_INPUT)
        TerapkanRegionBulat(pnlInputFisikWrap, RADIUS_INPUT)
        TerapkanRegionBulat(pnlInputAlasanWrap, RADIUS_INPUT)

        lblPlaceholderAlasan.Visible = True
        MuatPilihanBahan()

        _sedangMemuat = False
        SinkronkanBarangTerpilih()
        HitungSelisih()
        PosisikanCardDiTengah()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        PosisikanCardDiTengah()
    End Sub

    Private Sub PosisikanCardDiTengah()
        If pnlCard Is Nothing OrElse ClientSize.Width <= 0 OrElse ClientSize.Height <= 0 Then Return

        Dim lebarMaks As Integer = Math.Max(360, Math.Min(560, ClientSize.Width - 48))
        Dim tinggiMaks As Integer = Math.Max(420, Math.Min(560, ClientSize.Height - 48))

        pnlCard.Size = New Size(lebarMaks, tinggiMaks)
        pnlCard.Location = New Point(
            (ClientSize.Width - pnlCard.Width) \ 2,
            (ClientSize.Height - pnlCard.Height) \ 2
        )
        TerapkanRegionBulat(pnlCard, RADIUS_KARTU)
        pnlCard.Invalidate()
    End Sub

    Private Sub MuatPilihanBahan()
        cmbBahan.Items.Clear()

        For Each item In _daftarStok
            cmbBahan.Items.Add(New PilihanBahanItem(item))
        Next

        If cmbBahan.Items.Count = 0 Then Return

        Dim indeksTarget As Integer = 0
        If _idStokAwal.HasValue Then
            For i As Integer = 0 To cmbBahan.Items.Count - 1
                Dim opt = DirectCast(cmbBahan.Items(i), PilihanBahanItem)
                If opt.Data.IdStok = _idStokAwal.Value Then
                    indeksTarget = i
                    Exit For
                End If
            Next
        End If

        cmbBahan.SelectedIndex = indeksTarget
    End Sub

    Private Sub cmbBahan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbBahan.SelectedIndexChanged
        If _sedangMemuat Then Return
        SinkronkanBarangTerpilih()
        HitungSelisih()
    End Sub

    Private Sub SinkronkanBarangTerpilih()
        Dim opt = TryCast(cmbBahan.SelectedItem, PilihanBahanItem)
        _barangTerpilih = If(opt IsNot Nothing, opt.Data, Nothing)

        If _barangTerpilih Is Nothing Then
            lblSaldoTercatatVal.Text = "0"
            lblSatuanFisik.Text = "-"
            txtSaldoFisik.Text = "0"
            Return
        End If

        IdStokDiproses = _barangTerpilih.IdStok
        lblSaldoTercatatVal.Text = $"{FormatAngka(_barangTerpilih.Qty)} {_barangTerpilih.Satuan}"
        lblSatuanFisik.Text = _barangTerpilih.Satuan

        _sedangMemuat = True
        txtSaldoFisik.Text = FormatAngka(_barangTerpilih.Qty)
        _sedangMemuat = False
    End Sub

    Private Sub txtSaldoFisik_TextChanged(sender As Object, e As EventArgs) Handles txtSaldoFisik.TextChanged
        If _sedangMemuat Then Return
        HitungSelisih()
    End Sub

    Private Sub txtSaldoFisik_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSaldoFisik.KeyPress
        If Char.IsControl(e.KeyChar) Then Return
        If Char.IsDigit(e.KeyChar) Then Return

        If (e.KeyChar = ","c OrElse e.KeyChar = "."c) AndAlso
           Not txtSaldoFisik.Text.Contains(","c) AndAlso
           Not txtSaldoFisik.Text.Contains("."c) Then
            Return
        End If

        e.Handled = True
    End Sub

    Private Sub HitungSelisih()
        If _barangTerpilih Is Nothing Then
            lblSelisihVal.Text = "0 (Sesuai)"
            lblSelisihVal.ForeColor = Color.FromArgb(15, 23, 42)
            Return
        End If

        Dim saldoFisik As Decimal
        If Not CobaParseDesimal(txtSaldoFisik.Text, saldoFisik) OrElse saldoFisik < 0D Then
            lblSelisihVal.Text = $"Input tidak valid"
            lblSelisihVal.ForeColor = Color.FromArgb(180, 83, 9)
            Return
        End If

        Dim selisih As Decimal = saldoFisik - _barangTerpilih.Qty
        Dim satuan As String = _barangTerpilih.Satuan

        If Math.Abs(selisih) < 0.0001D Then
            lblSelisihVal.Text = $"0 {satuan} (Sesuai)"
            lblSelisihVal.ForeColor = Color.FromArgb(15, 23, 42)
        ElseIf selisih > 0D Then
            lblSelisihVal.Text = $"+{FormatAngka(selisih)} {satuan} (Surplus)"
            lblSelisihVal.ForeColor = Color.FromArgb(6, 95, 70)
        Else
            lblSelisihVal.Text = $"{FormatAngka(selisih)} {satuan} (Minus)"
            lblSelisihVal.ForeColor = Color.FromArgb(146, 64, 14)
        End If
    End Sub

    Private Sub txtAlasan_TextChanged(sender As Object, e As EventArgs) Handles txtAlasan.TextChanged
        lblPlaceholderAlasan.Visible = String.IsNullOrEmpty(txtAlasan.Text)
        pnlInputAlasanWrap.Invalidate()
    End Sub

    Private Sub lblPlaceholderAlasan_Click(sender As Object, e As EventArgs) Handles lblPlaceholderAlasan.Click
        txtAlasan.Focus()
    End Sub

    Private Sub txtSaldoFisik_EnterLeave(sender As Object, e As EventArgs) _
        Handles txtSaldoFisik.Enter, txtSaldoFisik.Leave
        pnlInputFisikWrap.Invalidate()
    End Sub

    Private Sub txtAlasan_EnterLeave(sender As Object, e As EventArgs) _
        Handles txtAlasan.Enter, txtAlasan.Leave
        pnlInputAlasanWrap.Invalidate()
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        BatalDanTutup()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        BatalDanTutup()
    End Sub

    Private Sub BatalDanTutup()
        If TopLevel Then
            DialogResult = DialogResult.Cancel
            Close()
        Else
            Hide()
        End If
    End Sub

    Private Sub btnSimpanKoreksi_Click(sender As Object, e As EventArgs) Handles btnSimpanKoreksi.Click
        If _barangTerpilih Is Nothing Then
            MessageBox.Show("Silakan pilih bahan terlebih dahulu.", "Validasi Koreksi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbBahan.Focus()
            Return
        End If

        Dim saldoFisik As Decimal
        If Not CobaParseDesimal(txtSaldoFisik.Text, saldoFisik) OrElse saldoFisik < 0D Then
            MessageBox.Show("Saldo fisik sebenarnya harus berupa angka 0 atau lebih.", "Validasi Koreksi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSaldoFisik.Focus()
            Return
        End If

        Dim alasan As String = txtAlasan.Text.Trim()
        If String.IsNullOrWhiteSpace(alasan) Then
            MessageBox.Show("Alasan atau keterangan koreksi wajib diisi.", "Validasi Koreksi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAlasan.Focus()
            Return
        End If

        Try
            ' Sesuaikan nama method DAO jika di proyekmu bernama berbeda (mis. CatatKoreksiStok)
            StokDAO.KoreksiSaldoStok(_barangTerpilih.IdStok, saldoFisik, alasan, _idUserAktif)
            IdStokDiproses = _barangTerpilih.IdStok

            If TopLevel Then
                DialogResult = DialogResult.OK
                Close()
            Else
                Hide()
            End If
        Catch ex As Exception
            MessageBox.Show($"Gagal menyimpan koreksi stok: {ex.Message}", "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' CUSTOM PAINTING & HELPER VISUAL
    ' =====================================================================
    Private Sub FormKoreksiStok_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Using overlayBrush As New SolidBrush(Color.FromArgb(110, 15, 23, 42))
            e.Graphics.FillRectangle(overlayBrush, ClientRectangle)
        End Using
    End Sub

    Private Sub pnlCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlCard.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.Transparent)

        Dim rect As New Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_KARTU)
            g.FillPath(Brushes.White, path)
            Using penBorder As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                g.DrawPath(penBorder, path)
            End Using
        End Using

        ' Garis pemisah tipis di bawah header modal
        Using penGaris As New Pen(Color.FromArgb(241, 245, 249), 1.0F)
            g.DrawLine(penGaris, 24, 92, pnlCard.Width - 24, 92)
        End Using
    End Sub

    Private Sub pnlRingkasan_Paint(sender As Object, e As PaintEventArgs) Handles pnlRingkasan.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim rect As New Rectangle(0, 0, pnlRingkasan.Width - 1, pnlRingkasan.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_INPUT)
            Using bgBrush As New SolidBrush(Color.FromArgb(248, 250, 252))
                g.FillPath(bgBrush, path)
            End Using
            Using penBorder As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                g.DrawPath(penBorder, path)
            End Using
        End Using
    End Sub

    Private Sub pnlInputFisikWrap_Paint(sender As Object, e As PaintEventArgs) Handles pnlInputFisikWrap.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim rect As New Rectangle(0, 0, pnlInputFisikWrap.Width - 1, pnlInputFisikWrap.Height - 1)
        Dim borderColor As Color = If(txtSaldoFisik.Focused,
                                      Color.FromArgb(14, 107, 134),
                                      Color.FromArgb(203, 213, 225))

        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_INPUT)
            g.FillPath(Brushes.White, path)
            Using penBorder As New Pen(borderColor, If(txtSaldoFisik.Focused, 1.5F, 1.0F))
                g.DrawPath(penBorder, path)
            End Using
        End Using

        ' Garis pemisah vertikal sebelum label satuan di kanan
        Dim xSplit As Integer = pnlInputFisikWrap.Width - lblSatuanFisik.Width - 20
        Using penSplit As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
            g.DrawLine(penSplit, xSplit, 8, xSplit, pnlInputFisikWrap.Height - 8)
        End Using
    End Sub

    Private Sub pnlInputAlasanWrap_Paint(sender As Object, e As PaintEventArgs) Handles pnlInputAlasanWrap.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim rect As New Rectangle(0, 0, pnlInputAlasanWrap.Width - 1, pnlInputAlasanWrap.Height - 1)
        Dim borderColor As Color = If(txtAlasan.Focused,
                                      Color.FromArgb(14, 107, 134),
                                      Color.FromArgb(203, 213, 225))

        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_INPUT)
            g.FillPath(Brushes.White, path)
            Using penBorder As New Pen(borderColor, If(txtAlasan.Focused, 1.5F, 1.0F))
                g.DrawPath(penBorder, path)
            End Using
        End Using
    End Sub

    Private Sub TerapkanRegionBulat(ctrl As Control, radius As Integer)
        If ctrl Is Nothing OrElse ctrl.Width <= 2 OrElse ctrl.Height <= 2 Then Return
        Dim rect As New Rectangle(0, 0, ctrl.Width, ctrl.Height)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, radius)
            Dim lama As Region = ctrl.Region
            ctrl.Region = New Region(path)
            If lama IsNot Nothing Then lama.Dispose()
        End Using
    End Sub

    Private Shared Function CobaParseDesimal(teks As String, ByRef hasil As Decimal) As Boolean
        If String.IsNullOrWhiteSpace(teks) Then
            hasil = 0D
            Return False
        End If

        Dim normalisasi As String = teks.Trim().Replace(","c, "."c)
        Return Decimal.TryParse(normalisasi, NumberStyles.Any, CultureInfo.InvariantCulture, hasil)
    End Function

    Private Shared Function FormatAngka(nilai As Decimal) As String
        Return nilai.ToString("0.###", CultureID)
    End Function

    Private NotInheritable Class PilihanBahanItem
        Public ReadOnly Data As StokModel.BarangStokItem

        Public Sub New(data As StokModel.BarangStokItem)
            Me.Data = data
        End Sub

        Public Overrides Function ToString() As String
            Return $"{Data.NamaBarang} ({FormatAngka(Data.Qty)} {Data.Satuan})"
        End Function
    End Class

End Class