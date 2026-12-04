Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization

Public Class PelangganAdmin

    ' =========================================================================
    ' 0. KONSTANTA, TEMA, DAN STATE
    ' =========================================================================
    Private Const RADIUS_TOMBOL As Integer = 10
    Private Const RADIUS_KARTU As Integer = 14

    Private Const KOLOM_PELANGGAN As Integer = 0
    Private Const KOLOM_STATUS As Integer = 5
    Private Const KOLOM_AKSI As Integer = 6

    Private Const AVATAR_DIAMETER As Integer = 32
    Private Const BADGE_TINGGI As Integer = 22
    Private Const TOMBOL_DETAIL_LEBAR As Integer = 58
    Private Const TOMBOL_DETAIL_TINGGI As Integer = 28

    Private Const TINGGI_BARIS_TARGET As Integer = 48
    Private Const MIN_BARIS_PER_HALAMAN As Integer = 6
    Private _detailAktif As PelangganDetailForm

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")
    Private Shared ReadOnly UrutanFilterStatus As String() = {
        "Semua status", "Aktif", "Baru", "Tidak aktif"
    }

    Private NotInheritable Class Tema
        Public Shared ReadOnly Ungu As Color = Color.FromArgb(108, 60, 233)
        Public Shared ReadOnly UnguMuda As Color = Color.FromArgb(237, 233, 254)
        Public Shared ReadOnly UnguSangatMuda As Color = Color.FromArgb(245, 243, 255)

        Public Shared ReadOnly Kuning As Color = Color.FromArgb(245, 166, 35)
        Public Shared ReadOnly Hijau As Color = Color.FromArgb(16, 185, 129)
        Public Shared ReadOnly HijauMuda As Color = Color.FromArgb(209, 250, 229)
        Public Shared ReadOnly Biru As Color = Color.FromArgb(59, 130, 246)
        Public Shared ReadOnly AbuMuda As Color = Color.FromArgb(241, 243, 247)
        Public Shared ReadOnly AbuTeksBadge As Color = Color.FromArgb(100, 105, 120)

        Public Shared ReadOnly BorderAbu As Color = Color.FromArgb(222, 225, 234)
        Public Shared ReadOnly GarisTabel As Color = Color.FromArgb(240, 242, 246)

        Public Shared ReadOnly TeksUtama As Color = Color.FromArgb(45, 50, 65)
        Public Shared ReadOnly TeksFilter As Color = Color.FromArgb(70, 75, 90)
        Public Shared ReadOnly TeksRedup As Color = Color.FromArgb(140, 145, 160)

        Public Shared ReadOnly BrushUngu As New SolidBrush(Ungu)
        Public Shared ReadOnly BrushUnguMuda As New SolidBrush(UnguMuda)
        Public Shared ReadOnly BrushKuning As New SolidBrush(Kuning)
        Public Shared ReadOnly BrushHijau As New SolidBrush(Hijau)
        Public Shared ReadOnly BrushHijauMuda As New SolidBrush(HijauMuda)
        Public Shared ReadOnly BrushBiru As New SolidBrush(Biru)
        Public Shared ReadOnly BrushAbuMuda As New SolidBrush(AbuMuda)
        Public Shared ReadOnly BrushTeksUtama As New SolidBrush(TeksUtama)
        Public Shared ReadOnly BrushTeksRedup As New SolidBrush(TeksRedup)

        Public Shared ReadOnly PenBorderAbu As New Pen(BorderAbu, 1)

        Public Shared ReadOnly FontBadge As Font = Segoe(7.5F, FontStyle.Bold)
        Public Shared ReadOnly FontSedang As Font = Segoe(8.5F)
        Public Shared ReadOnly FontSedangTebal As Font = Segoe(8.5F, FontStyle.Bold)
        Public Shared ReadOnly FontTabel As Font = Segoe(9.0F)
        Public Shared ReadOnly FontTabelTebal As Font = Segoe(9.0F, FontStyle.Bold)

        Private Shared Function Segoe(ukuran As Single, Optional gaya As FontStyle = FontStyle.Regular) As Font
            Return New Font("Segoe UI", ukuran, gaya)
        End Function
    End Class

    Private _semuaPelanggan As List(Of PelangganModel.PelangganItemModel) = New List(Of PelangganModel.PelangganItemModel)()
    Private _hasilFilter As List(Of PelangganModel.PelangganItemModel) = New List(Of PelangganModel.PelangganItemModel)()
    Private _indeksStatusFilter As Integer = 0
    Private _halamanAktif As Integer = 1
    Private _ukuranHalamanTerakhir As Integer = 0
    Private _sedangMemuat As Boolean = False

    ' =========================================================================
    ' 1. LOAD & INISIALISASI
    ' =========================================================================
    Private Sub PelangganAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InisialisasiKontrol()
        SetupTabelPelanggan()
        MuatRingkasanKpi()
        MuatDaftarPelanggan()
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        ' Hitung ulang setelah form & parent container selesai di-dock/di-layout
        RenderHalamanAktif()
    End Sub

    Private Sub InisialisasiKontrol()
        UiHelper.TerapkanTombolBulat(btnTambahPelanggan99, RADIUS_TOMBOL)
        UiHelper.TerapkanTombolBulat(btnFilterStatus99, RADIUS_TOMBOL, Tema.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnEksporPelanggan99, RADIUS_TOMBOL, Tema.BorderAbu)

        pnlCariWrap99.Invalidate()

        For Each btn As Button In {btnPrevPage99, btnPage199, btnPage299, btnPage399, btnNextPage99}
            UiHelper.TerapkanTombolBulat(btn, 8, Tema.BorderAbu)
        Next
    End Sub

    ' =========================================================================
    ' 2. PEMUATAN DATA, FILTER & PAGINASI
    ' =========================================================================
    Private Sub MuatRingkasanKpi()
        Try
            Dim ringkasan As PelangganModel.PelangganRingkasanModel = PelangganDAO.AmbilRingkasan()

            lblValTotalPelanggan99.Text = ringkasan.TotalPelanggan.ToString("N0", CultureID)
            lblValPelangganBaru99.Text = ringkasan.PelangganBaru7Hari.ToString("N0", CultureID)
            lblValPelangganAktif99.Text = ringkasan.PelangganAktif30Hari.ToString("N0", CultureID)
            lblValRataOrder99.Text = $"{ringkasan.RataRataOrder7Hari:0.#}x".Replace(".", ",")
        Catch ex As Exception
            TampilkanErrorDb("ringkasan pelanggan", ex)
        End Try
    End Sub

    Private Sub MuatDaftarPelanggan()
        Try
            _semuaPelanggan = PelangganDAO.AmbilSemuaPelanggan()
            TerapkanFilterDanRender(resetHalaman:=True)
        Catch ex As Exception
            TampilkanErrorDb("daftar pelanggan", ex)
        End Try
    End Sub

    Private Sub TerapkanFilterDanRender(resetHalaman As Boolean)
        If resetHalaman Then _halamanAktif = 1

        Dim kataKunci As String = txtCariPelanggan99.Text.Trim().ToLowerInvariant()
        Dim statusDipilih As String = UrutanFilterStatus(_indeksStatusFilter)

        _hasilFilter = _semuaPelanggan.Where(
            Function(p)
                Dim cocokStatus As Boolean =
                    (statusDipilih = "Semua status") OrElse
                    String.Equals(p.Status, statusDipilih, StringComparison.OrdinalIgnoreCase)

                If Not cocokStatus Then Return False
                If String.IsNullOrEmpty(kataKunci) Then Return True

                Return p.Nama.ToLowerInvariant().Contains(kataKunci) OrElse
                       p.Telepon.ToLowerInvariant().Contains(kataKunci) OrElse
                       p.Alamat.ToLowerInvariant().Contains(kataKunci)
            End Function).ToList()

        RenderHalamanAktif()
    End Sub

    Private Sub RenderHalamanAktif()
        If _sedangMemuat Then Return
        _sedangMemuat = True
        Try
            Dim ukuranHalaman As Integer = HitungUkuranHalaman()
            _ukuranHalamanTerakhir = ukuranHalaman

            Dim totalItem As Integer = _hasilFilter.Count
            Dim totalHalaman As Integer = Math.Max(1, CInt(Math.Ceiling(totalItem / CDbl(ukuranHalaman))))
            _halamanAktif = Math.Max(1, Math.Min(_halamanAktif, totalHalaman))

            Dim itemHalaman As List(Of PelangganModel.PelangganItemModel) = _hasilFilter.
                Skip((_halamanAktif - 1) * ukuranHalaman).
                Take(ukuranHalaman).
                ToList()

            dgvPelanggan99.Rows.Clear()
            Dim hariIni As DateTime = DateTime.Today

            For Each item As PelangganModel.PelangganItemModel In itemHalaman
                Dim rowIdx As Integer = dgvPelanggan99.Rows.Add(
                    item.Nama,
                    item.Telepon,
                    item.Alamat,
                    item.TotalPesanan.ToString(CultureID),
                    FormatTerakhirOrder(item.TerakhirOrder, hariIni),
                    item.Status,
                    "Detail"
                )
                dgvPelanggan99.Rows(rowIdx).Tag = item
            Next

            dgvPelanggan99.ClearSelection()
            SesuaikanTinggiBarisTabel(ukuranHalaman)
            PerbaruiInfoDanPaginasi(totalItem, itemHalaman.Count, totalHalaman)
        Finally
            _sedangMemuat = False
        End Try
    End Sub

    Private Sub PerbaruiInfoDanPaginasi(totalItem As Integer, jumlahTampil As Integer, totalHalaman As Integer)
        lblInfoPagination99.Text = $"Menampilkan {jumlahTampil} dari {totalItem} pelanggan"

        Dim tampilkanPaginasi As Boolean = (totalHalaman > 1)

        btnPrevPage99.Visible = tampilkanPaginasi
        btnNextPage99.Visible = tampilkanPaginasi
        btnPrevPage99.Enabled = tampilkanPaginasi AndAlso (_halamanAktif > 1)
        btnNextPage99.Enabled = tampilkanPaginasi AndAlso (_halamanAktif < totalHalaman)

        Dim tombolAngka As Button() = {btnPage199, btnPage299, btnPage399}
        Dim halamanAwal As Integer = If(_halamanAktif > 2 AndAlso totalHalaman > 3,
                                        Math.Min(_halamanAktif - 1, totalHalaman - 2), 1)

        For i As Integer = 0 To tombolAngka.Length - 1
            Dim nomorHal As Integer = halamanAwal + i
            Dim btn As Button = tombolAngka(i)
            btn.Visible = tampilkanPaginasi AndAlso (nomorHal <= totalHalaman)
            btn.Text = nomorHal.ToString(CultureID)
            btn.Tag = nomorHal

            Dim aktif As Boolean = (nomorHal = _halamanAktif)
            btn.BackColor = If(aktif, Tema.Ungu, Color.White)
            btn.ForeColor = If(aktif, Color.White, Tema.TeksFilter)
            btn.Font = If(aktif, Tema.FontSedangTebal, Tema.FontSedang)
            btn.Invalidate()
        Next
    End Sub

    ' =========================================================================
    ' 3. EVENT HANDLER
    ' =========================================================================
    Private Sub txtCariPelanggan99_TextChanged(sender As Object, e As EventArgs) Handles txtCariPelanggan99.TextChanged
        If _sedangMemuat Then Return
        TerapkanFilterDanRender(resetHalaman:=True)
    End Sub

    Private Sub btnFilterStatus99_Click(sender As Object, e As EventArgs) Handles btnFilterStatus99.Click
        _indeksStatusFilter = (_indeksStatusFilter + 1) Mod UrutanFilterStatus.Length
        btnFilterStatus99.Text = UrutanFilterStatus(_indeksStatusFilter)
        TerapkanFilterDanRender(resetHalaman:=True)
    End Sub

    Private Sub HalamanTombol_Click(sender As Object, e As EventArgs) _
        Handles btnPage199.Click, btnPage299.Click, btnPage399.Click

        Dim btn As Button = DirectCast(sender, Button)
        If btn.Tag Is Nothing Then Return
        _halamanAktif = CInt(btn.Tag)
        RenderHalamanAktif()
    End Sub

    Private Sub btnPrevPage99_Click(sender As Object, e As EventArgs) Handles btnPrevPage99.Click
        If _halamanAktif > 1 Then
            _halamanAktif -= 1
            RenderHalamanAktif()
        End If
    End Sub

    Private Sub btnNextPage99_Click(sender As Object, e As EventArgs) Handles btnNextPage99.Click
        Dim ukuranHalaman As Integer = HitungUkuranHalaman()
        Dim totalHalaman As Integer = Math.Max(1, CInt(Math.Ceiling(_hasilFilter.Count / CDbl(ukuranHalaman))))
        If _halamanAktif < totalHalaman Then
            _halamanAktif += 1
            RenderHalamanAktif()
        End If
    End Sub

    Private Sub btnTambahPelanggan99_Click(sender As Object, e As EventArgs) Handles btnTambahPelanggan99.Click
        Dim parentForm As Form = Me.FindForm()
        Using dlg As New TambahPelangganDialog()
            If dlg.ShowDialog(parentForm) = DialogResult.OK Then
                MuatRingkasanKpi()
                MuatDaftarPelanggan()
            End If
        End Using
    End Sub

    Private Sub btnEksporPelanggan99_Click(sender As Object, e As EventArgs) Handles btnEksporPelanggan99.Click
        MessageBox.Show($"Siap mengekspor {_hasilFilter.Count} data pelanggan terfilter.", "Ekspor Pelanggan",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub dgvPelanggan99_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPelanggan99.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex <> KOLOM_AKSI Then Return

        Dim item As PelangganModel.PelangganItemModel =
            TryCast(dgvPelanggan99.Rows(e.RowIndex).Tag, PelangganModel.PelangganItemModel)
        If item Is Nothing Then Return

        TampilkanDetailInPage(item)
    End Sub
    Private Sub TampilkanDetailInPage(item As PelangganModel.PelangganItemModel)
        Dim host As Control = If(Me.Parent, CType(Me, Control))

        TutupDetailInPage()

        _detailAktif = New PelangganDetailForm(item) With {
            .TopLevel = False,
            .FormBorderStyle = FormBorderStyle.None,
            .Dock = DockStyle.Fill
        }

        AddHandler _detailAktif.KembaliDiminta,
            Sub()
                TutupDetailInPage()
                Me.Visible = True
                MuatRingkasanKpi()
                MuatDaftarPelanggan()
            End Sub

        AddHandler _detailAktif.DataPelangganBerubah,
            Sub()
                MuatRingkasanKpi()
                MuatDaftarPelanggan()
            End Sub

        Me.Visible = False
        host.Controls.Add(_detailAktif)
        _detailAktif.BringToFront()
        _detailAktif.Show()
    End Sub
    Public Sub TutupDetailInPage()
        If _detailAktif Is Nothing Then Return
        Dim host As Control = _detailAktif.Parent
        If host IsNot Nothing Then
            host.Controls.Remove(_detailAktif)
        End If
        _detailAktif.Dispose()
        _detailAktif = Nothing
        Me.Visible = True
    End Sub

    Private Sub dgvPelanggan99_Resize(sender As Object, e As EventArgs) Handles dgvPelanggan99.Resize
        If _sedangMemuat OrElse _semuaPelanggan.Count = 0 Then Return

        Dim ukuranBaru As Integer = HitungUkuranHalaman()
        If ukuranBaru <> _ukuranHalamanTerakhir Then
            RenderHalamanAktif()
        Else
            SesuaikanTinggiBarisTabel(ukuranBaru)
        End If
    End Sub

    ' =========================================================================
    ' 4. HELPER FORMAT & LAYOUT
    ' =========================================================================
    Private Function HitungUkuranHalaman() As Integer
        If dgvPelanggan99 Is Nothing OrElse dgvPelanggan99.ClientSize.Height <= dgvPelanggan99.ColumnHeadersHeight Then
            Return MIN_BARIS_PER_HALAMAN
        End If

        Dim tinggiAreaData As Integer = dgvPelanggan99.ClientSize.Height - dgvPelanggan99.ColumnHeadersHeight
        Return Math.Max(MIN_BARIS_PER_HALAMAN, tinggiAreaData \ TINGGI_BARIS_TARGET)
    End Function

    Private Sub SesuaikanTinggiBarisTabel(jumlahBaris As Integer)
        If dgvPelanggan99.Height <= dgvPelanggan99.ColumnHeadersHeight Then Return
        Dim pembagi As Integer = Math.Max(MIN_BARIS_PER_HALAMAN, jumlahBaris)
        Dim ruangTersedia As Integer = dgvPelanggan99.ClientSize.Height - dgvPelanggan99.ColumnHeadersHeight
        Dim tinggiPerBaris As Integer = Math.Max(40, Math.Min(64, ruangTersedia \ pembagi))

        dgvPelanggan99.RowTemplate.Height = tinggiPerBaris
        For Each row As DataGridViewRow In dgvPelanggan99.Rows
            row.Height = tinggiPerBaris
        Next
    End Sub

    Private Shared Function FormatTerakhirOrder(waktu As DateTime?, hariIni As DateTime) As String
        If Not waktu.HasValue Then Return "-"
        If waktu.Value.Date = hariIni Then Return "Hari ini"
        Return waktu.Value.ToString("dd MMM yyyy", CultureID)
    End Function

    Private Shared Function BuatInisial(nama As String) As String
        If String.IsNullOrWhiteSpace(nama) Then Return "?"
        Dim bagian As String() = nama.Trim().Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        If bagian.Length = 1 Then
            Return bagian(0).Substring(0, Math.Min(2, bagian(0).Length)).ToUpperInvariant()
        End If
        Return (bagian(0).Substring(0, 1) & bagian(bagian.Length - 1).Substring(0, 1)).ToUpperInvariant()
    End Function

    Private Shared Sub TampilkanErrorDb(konteks As String, ex As Exception)
        MessageBox.Show($"Gagal memuat {konteks}: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ' =========================================================================
    ' 5. CUSTOM PAINTING (KARTU, INDIKATOR TITIK KPI, AVATAR, BADGE, DETAIL)
    ' =========================================================================
    Private Sub KartuPutih_Paint(sender As Object, e As PaintEventArgs) _
        Handles pnlKpiTotal99.Paint, pnlKpiBaru99.Paint, pnlKpiAktif99.Paint,
                pnlKpiRataOrder99.Paint, pnlTabelCard99.Paint

        UiHelper.GambarKartuPutih(e.Graphics, DirectCast(sender, Panel).ClientRectangle, RADIUS_KARTU)
    End Sub

    Private Sub pnlCariWrap99_Paint(sender As Object, e As PaintEventArgs) Handles pnlCariWrap99.Paint
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_TOMBOL)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.FillPath(Brushes.White, path)
            e.Graphics.DrawPath(Tema.PenBorderAbu, path)
        End Using
    End Sub

    Private Shared Sub IsiRounded(g As Graphics, rect As Rectangle, radius As Integer, kuas As Brush)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, radius)
            g.FillPath(kuas, path)
        End Using
    End Sub

    Private Sub IndikatorTitikKpi_Paint(sender As Object, e As PaintEventArgs) _
        Handles lblTitTotal99.Paint, lblTitBaru99.Paint, lblTitAktif99.Paint, lblTitRataOrder99.Paint

        Dim lbl As Label = DirectCast(sender, Label)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim kuasTitik As Brush = If(lbl Is lblTitTotal99, Tema.BrushUngu,
                                 If(lbl Is lblTitBaru99, Tema.BrushKuning,
                                 If(lbl Is lblTitAktif99, Tema.BrushHijau, Tema.BrushBiru)))

        g.FillEllipse(kuasTitik, 0, (lbl.Height - 8) \ 2, 8, 8)
        g.DrawString(lbl.Text, lbl.Font, Tema.BrushTeksRedup, 14.0F, (lbl.Height - lbl.Font.Height) / 2.0F)
    End Sub

    Private Sub SetupTabelPelanggan()
        With dgvPelanggan99
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = Tema.GarisTabel
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowTemplate.Height = 48
            .EnableHeadersVisualStyles = False

            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersHeight = 36
            With .ColumnHeadersDefaultCellStyle
                .BackColor = Color.White
                .ForeColor = Tema.TeksRedup
                .SelectionBackColor = Color.White
                .SelectionForeColor = Tema.TeksRedup
                .Font = Tema.FontSedang
            End With

            With .DefaultCellStyle
                .Font = Tema.FontTabel
                .ForeColor = Tema.TeksUtama
                .SelectionBackColor = Tema.UnguSangatMuda
                .SelectionForeColor = Tema.TeksUtama
            End With

            For Each col As DataGridViewColumn In .Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next
        End With
    End Sub

    Private Sub dgvPelanggan99_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) _
        Handles dgvPelanggan99.CellPainting

        If e.RowIndex < 0 Then Return

        If e.ColumnIndex = KOLOM_PELANGGAN Then
            e.PaintBackground(e.CellBounds, True)
            GambarSelPelanggan(e.Graphics, e.CellBounds, Convert.ToString(e.Value))
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = KOLOM_STATUS Then
            e.PaintBackground(e.CellBounds, True)
            GambarBadgeStatus(e.Graphics, e.CellBounds, Convert.ToString(e.Value))
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = KOLOM_AKSI Then
            e.PaintBackground(e.CellBounds, True)
            GambarTombolDetail(e.Graphics, e.CellBounds)
            e.Handled = True
        End If
    End Sub

    Private Shared Sub GambarSelPelanggan(g As Graphics, cellBounds As Rectangle, nama As String)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim xAvatar As Integer = cellBounds.X + 8
        Dim yAvatar As Integer = cellBounds.Y + (cellBounds.Height - AVATAR_DIAMETER) \ 2
        g.FillEllipse(Tema.BrushUnguMuda, xAvatar, yAvatar, AVATAR_DIAMETER, AVATAR_DIAMETER)

        Dim inisial As String = BuatInisial(nama)
        TextRenderer.DrawText(g, inisial, Tema.FontBadge,
                              New Rectangle(xAvatar, yAvatar, AVATAR_DIAMETER, AVATAR_DIAMETER),
                              Tema.Ungu, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

        Dim xTeks As Integer = xAvatar + AVATAR_DIAMETER + 10
        TextRenderer.DrawText(g, nama, Tema.FontTabelTebal,
                              New Rectangle(xTeks, cellBounds.Y, Math.Max(40, cellBounds.Right - xTeks - 6), cellBounds.Height),
                              Tema.TeksUtama, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
    End Sub

    Private Shared Sub GambarBadgeStatus(g As Graphics, cellBounds As Rectangle, status As String)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim kuasBg As Brush = Tema.BrushUnguMuda
        Dim warnaTeks As Color = Tema.Ungu

        Select Case status.Trim().ToLowerInvariant()
            Case "aktif"
                kuasBg = Tema.BrushHijauMuda
                warnaTeks = Tema.Hijau
            Case "tidak aktif"
                kuasBg = Tema.BrushAbuMuda
                warnaTeks = Tema.AbuTeksBadge
        End Select

        Dim lebarBadge As Integer = Math.Max(56, TextRenderer.MeasureText(status, Tema.FontBadge).Width + 18)
        Dim badgeRect As New Rectangle(
            cellBounds.X + 6,
            cellBounds.Y + (cellBounds.Height - BADGE_TINGGI) \ 2,
            lebarBadge,
            BADGE_TINGGI)

        IsiRounded(g, badgeRect, BADGE_TINGGI \ 2, kuasBg)
        TextRenderer.DrawText(g, status, Tema.FontBadge, badgeRect, warnaTeks,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Shared Sub GambarTombolDetail(g As Graphics, cellBounds As Rectangle)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rectBtn As New Rectangle(
            cellBounds.X + 6,
            cellBounds.Y + (cellBounds.Height - TOMBOL_DETAIL_TINGGI) \ 2,
            TOMBOL_DETAIL_LEBAR,
            TOMBOL_DETAIL_TINGGI)

        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rectBtn, 8)
            g.FillPath(Brushes.White, path)
            g.DrawPath(Tema.PenBorderAbu, path)
        End Using

        TextRenderer.DrawText(g, "Detail", Tema.FontSedang, rectBtn, Tema.TeksUtama,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Sub lblJudulPlg99_Click(sender As Object, e As EventArgs) Handles lblJudulPlg99.Click

    End Sub
End Class