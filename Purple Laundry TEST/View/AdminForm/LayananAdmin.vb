Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization

Public Class LayananAdmin

    Private Const RADIUS_TOMBOL As Integer = 10
    Private Const RADIUS_KARTU As Integer = 14
    Private Const PAD_SEL As Integer = 12   ' padding kiri/kanan isi sel (konsisten dengan header)

    Private Enum FilterKpiMode
        Semua
        Aktif
        Nonaktif
        Express
    End Enum

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")
    Private Shared ReadOnly UrutanFilterKategori As String() = {
        "Semua Kategori", "Kiloan", "Satuan", "Luas", "Lainnya"
    }
    Private Shared ReadOnly UrutanFilterStatus As String() = {
        "Semua Status", "Aktif", "Nonaktif"
    }

    Private NotInheritable Class Tema
        Public Shared ReadOnly Ungu As Color = Color.FromArgb(79, 70, 229)
        Public Shared ReadOnly UnguMuda As Color = Color.FromArgb(238, 242, 255)
        Public Shared ReadOnly UnguBorder As Color = Color.FromArgb(199, 210, 254)
        Public Shared ReadOnly UnguSangatMuda As Color = Color.FromArgb(245, 247, 255)

        Public Shared ReadOnly Hijau As Color = Color.FromArgb(16, 185, 129)
        Public Shared ReadOnly HijauMuda As Color = Color.FromArgb(209, 250, 229)
        Public Shared ReadOnly TeksHijau As Color = Color.FromArgb(4, 120, 87)

        Public Shared ReadOnly Merah As Color = Color.FromArgb(220, 38, 38)
        Public Shared ReadOnly MerahMuda As Color = Color.FromArgb(254, 226, 226)
        Public Shared ReadOnly BorderMerah As Color = Color.FromArgb(252, 165, 165)

        ' Warna hover tombol nonaktifkan (rose, lembut)
        Public Shared ReadOnly RoseBg As Color = Color.FromArgb(255, 241, 242)
        Public Shared ReadOnly RoseTeks As Color = Color.FromArgb(225, 29, 72)
        Public Shared ReadOnly RoseBorder As Color = Color.FromArgb(254, 205, 211)

        Public Shared ReadOnly Kuning As Color = Color.FromArgb(245, 158, 11)
        Public Shared ReadOnly KuningMuda As Color = Color.FromArgb(254, 243, 199)
        Public Shared ReadOnly TeksKuning As Color = Color.FromArgb(146, 64, 14)

        Public Shared ReadOnly BiruMuda As Color = Color.FromArgb(224, 242, 254)
        Public Shared ReadOnly TeksBiru As Color = Color.FromArgb(3, 105, 161)

        Public Shared ReadOnly AbuMuda As Color = Color.FromArgb(241, 245, 249)
        Public Shared ReadOnly AbuTeks As Color = Color.FromArgb(100, 116, 139)
        Public Shared ReadOnly BarisNonaktif As Color = Color.FromArgb(250, 251, 253)
        Public Shared ReadOnly HeaderBg As Color = Color.FromArgb(248, 250, 252)

        Public Shared ReadOnly BorderAbu As Color = Color.FromArgb(226, 232, 240)
        Public Shared ReadOnly GarisTabel As Color = Color.FromArgb(241, 245, 249)

        Public Shared ReadOnly TeksUtama As Color = Color.FromArgb(15, 23, 42)
        Public Shared ReadOnly TeksSedang As Color = Color.FromArgb(71, 85, 105)
        Public Shared ReadOnly TeksRedup As Color = Color.FromArgb(148, 163, 184)

        Public Shared ReadOnly BrushUngu As New SolidBrush(Ungu)
        Public Shared ReadOnly BrushUnguMuda As New SolidBrush(UnguMuda)
        Public Shared ReadOnly BrushHijau As New SolidBrush(Hijau)
        Public Shared ReadOnly BrushHijauMuda As New SolidBrush(HijauMuda)
        Public Shared ReadOnly BrushMerahMuda As New SolidBrush(MerahMuda)
        Public Shared ReadOnly BrushKuning As New SolidBrush(Kuning)
        Public Shared ReadOnly BrushKuningMuda As New SolidBrush(KuningMuda)
        Public Shared ReadOnly BrushBiruMuda As New SolidBrush(BiruMuda)
        Public Shared ReadOnly BrushAbuMuda As New SolidBrush(AbuMuda)
        Public Shared ReadOnly BrushAbuTeks As New SolidBrush(AbuTeks)
        Public Shared ReadOnly BrushTeksRedup As New SolidBrush(TeksRedup)
        Public Shared ReadOnly BrushTeksSedang As New SolidBrush(TeksSedang)
        Public Shared ReadOnly BrushPutih As New SolidBrush(Color.White)
        Public Shared ReadOnly BrushRoseBg As New SolidBrush(RoseBg)

        Public Shared ReadOnly PenBorderAbu As New Pen(BorderAbu, 1.0F)
        Public Shared ReadOnly PenBorderUngu As New Pen(Ungu, 1.5F)
        Public Shared ReadOnly PenBorderUnguMuda As New Pen(UnguBorder, 1.0F)
        Public Shared ReadOnly PenBorderMerah As New Pen(BorderMerah, 1.0F)
        Public Shared ReadOnly PenBorderHijau As New Pen(HijauMuda, 1.0F)
        Public Shared ReadOnly PenBorderRose As New Pen(RoseBorder, 1.0F)

        Public Shared ReadOnly FontBadge As Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        Public Shared ReadOnly FontAksi As Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        Public Shared ReadOnly FontAksiNormal As Font = New Font("Segoe UI", 8.5F, FontStyle.Regular)
        Public Shared ReadOnly FontHeader As Font = New Font("Segoe UI", 7.75F, FontStyle.Bold)
        Public Shared ReadOnly FontIsi As Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        Public Shared ReadOnly FontIsiTebal As Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
    End Class

    Private _semuaLayanan As List(Of LayananModel.LayananItemModel) = New List(Of LayananModel.LayananItemModel)()
    Private _indeksKategoriFilter As Integer = 0
    Private _indeksStatusFilter As Integer = 0
    Private _filterKpiAktif As FilterKpiMode = FilterKpiMode.Semua
    Private _kartuHover As Panel = Nothing

    ' Dropdown filter (pengganti klik-berputar)
    Private ReadOnly _menuKategori As New ContextMenuStrip()
    Private ReadOnly _menuStatus As New ContextMenuStrip()

    ' Hover tombol di dalam grid
    Private _hoverRow As Integer = -1
    Private _hoverCol As Integer = -1

    ' Area tombol "Reset Semua Filter" pada empty state
    Private _rectResetFilter As Rectangle = Rectangle.Empty

    Private Sub LayananAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' [FIX 1] "&" pada Label dianggap mnemonic -> tampil "Layanan  Harga". Matikan.
        lblJudulLyn.UseMnemonic = False
        lblJudulLyn.Text = "Layanan & Harga"

        ' Placeholder pencarian yang informatif
        TextBoxPlaceholder.SetCueBanner(txtCariLayananLyn, "Cari nama layanan atau satuan (mis. kg, pcs)...")
        PusatkanTextBoxCari()

        ' [FIX 2] Tombol filter: teks rata kiri + chevron digambar sendiri
        For Each b As Button In {btnFilterKategoriLyn, btnFilterStatusLyn}
            b.TextAlign = ContentAlignment.MiddleLeft
            b.Padding = New Padding(14, 0, 30, 0)
        Next
        PerbaruiTeksFilter()

        UiHelper.TerapkanTombolBulat(btnTambahLayananLyn, RADIUS_TOMBOL)
        UiHelper.TerapkanTombolBulat(btnFilterKategoriLyn, RADIUS_TOMBOL, Tema.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnFilterStatusLyn, RADIUS_TOMBOL, Tema.BorderAbu)

        ' Label judul kartu dengan titik warna butuh ruang ekstra untuk titik
        For Each lbl As Label In {lblTitLynAktif, lblTitLynNonaktif, lblTitLynExpress}
            lbl.AutoSize = False
            lbl.Width = TextRenderer.MeasureText(lbl.Text, lbl.Font).Width + 24
        Next

        TerapkanRegionBulat(pnlKpiTotalLyn, RADIUS_KARTU)
        TerapkanRegionBulat(pnlKpiAktifLyn, RADIUS_KARTU)
        TerapkanRegionBulat(pnlKpiNonaktifLyn, RADIUS_KARTU)
        TerapkanRegionBulat(pnlKpiExpressLyn, RADIUS_KARTU)
        TerapkanRegionBulat(pnlTabelCardLyn, RADIUS_KARTU)

        PasangInteraksiKartuKpi(pnlKpiTotalLyn, FilterKpiMode.Semua)
        PasangInteraksiKartuKpi(pnlKpiAktifLyn, FilterKpiMode.Aktif)
        PasangInteraksiKartuKpi(pnlKpiNonaktifLyn, FilterKpiMode.Nonaktif)
        PasangInteraksiKartuKpi(pnlKpiExpressLyn, FilterKpiMode.Express)

        _menuKategori.Font = Tema.FontIsi
        _menuStatus.Font = Tema.FontIsi

        pnlCariWrapLyn.Invalidate()
        SetupTabelLayanan()
        MuatRingkasanKpi()
        MuatDaftarLayanan()
    End Sub

    ' ------------------------------------------------------------------
    ' Helper tampilan
    ' ------------------------------------------------------------------
    Private Sub PerbaruiTeksFilter()
        btnFilterKategoriLyn.Text = UrutanFilterKategori(_indeksKategoriFilter)
        btnFilterStatusLyn.Text = UrutanFilterStatus(_indeksStatusFilter)
    End Sub

    Private Sub PusatkanTextBoxCari()
        Dim v As Integer = Math.Max(4, (pnlCariWrapLyn.Height - txtCariLayananLyn.Font.Height - 2) \ 2)
        pnlCariWrapLyn.Padding = New Padding(48, v, 16, v)
    End Sub

    Private Sub pnlCariWrapLyn_SizeChanged(sender As Object, e As EventArgs) Handles pnlCariWrapLyn.SizeChanged
        PusatkanTextBoxCari()
        pnlCariWrapLyn.Invalidate()
    End Sub

    Private Sub TerapkanRegionBulat(ctrl As Control, radius As Integer)
        If ctrl Is Nothing OrElse ctrl.Width <= 2 OrElse ctrl.Height <= 2 Then Return
        Dim rect As New Rectangle(0, 0, ctrl.Width, ctrl.Height)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, radius)
            Dim oldRegion As Region = ctrl.Region
            ctrl.Region = New Region(path)
            If oldRegion IsNot Nothing Then oldRegion.Dispose()
        End Using
    End Sub

    Private Sub KartuAtauCard_SizeChanged(sender As Object, e As EventArgs) _
        Handles pnlKpiTotalLyn.SizeChanged, pnlKpiAktifLyn.SizeChanged,
                pnlKpiNonaktifLyn.SizeChanged, pnlKpiExpressLyn.SizeChanged, pnlTabelCardLyn.SizeChanged

        Dim ctrl As Control = DirectCast(sender, Control)
        TerapkanRegionBulat(ctrl, RADIUS_KARTU)
        ctrl.Invalidate()
    End Sub

    ' ------------------------------------------------------------------
    ' Kartu KPI = filter cepat
    ' ------------------------------------------------------------------
    Private Sub PasangInteraksiKartuKpi(kartu As Panel, mode As FilterKpiMode)
        kartu.Tag = mode
        kartu.Cursor = Cursors.Hand
        AddHandler kartu.MouseEnter, AddressOf InteraksiHoverKartu
        AddHandler kartu.MouseLeave, AddressOf InteraksiHoverKartu
        AddHandler kartu.MouseMove, AddressOf InteraksiHoverKartu
        AddHandler kartu.MouseClick, AddressOf KartuKpi_MouseClick

        For Each ctrl As Control In kartu.Controls
            ctrl.Tag = mode
            ctrl.Cursor = Cursors.Hand
            AddHandler ctrl.MouseEnter, AddressOf InteraksiHoverKartu
            AddHandler ctrl.MouseLeave, AddressOf InteraksiHoverKartu
            AddHandler ctrl.MouseMove, AddressOf InteraksiHoverKartu
            AddHandler ctrl.MouseClick, AddressOf AnakKartuKpi_MouseClick
        Next
    End Sub

    Private Sub InteraksiHoverKartu(sender As Object, e As EventArgs)
        PerbaruiStatusHoverKartu()
    End Sub

    Private Sub PerbaruiStatusHoverKartu()
        Dim targetHover As Panel = Nothing
        Dim daftarKartu As Panel() = {pnlKpiTotalLyn, pnlKpiAktifLyn, pnlKpiNonaktifLyn, pnlKpiExpressLyn}

        For Each k In daftarKartu
            If k.Visible AndAlso k.ClientRectangle.Contains(k.PointToClient(Cursor.Position)) Then
                targetHover = k
                Exit For
            End If
        Next

        If _kartuHover IsNot targetHover Then
            _kartuHover = targetHover
            RefreshVisualKartuKpi()
        End If
    End Sub

    Private Sub KartuKpi_MouseClick(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        Dim pnl As Panel = TryCast(sender, Panel)
        If pnl Is Nothing OrElse Not TypeOf pnl.Tag Is FilterKpiMode Then Return
        TerapkanFilterDariKpi(DirectCast(pnl.Tag, FilterKpiMode))
    End Sub

    Private Sub AnakKartuKpi_MouseClick(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        Dim ctrl As Control = TryCast(sender, Control)
        If ctrl Is Nothing OrElse Not TypeOf ctrl.Tag Is FilterKpiMode Then Return
        TerapkanFilterDariKpi(DirectCast(ctrl.Tag, FilterKpiMode))
    End Sub

    Private Sub TerapkanFilterDariKpi(mode As FilterKpiMode)
        _filterKpiAktif = mode

        Select Case mode
            Case FilterKpiMode.Aktif : _indeksStatusFilter = 1
            Case FilterKpiMode.Nonaktif : _indeksStatusFilter = 2
            Case Else : _indeksStatusFilter = 0
        End Select

        PerbaruiTeksFilter()
        RefreshVisualKartuKpi()
        TerapkanFilterDanRender()
    End Sub

    Private Sub RefreshVisualKartuKpi()
        pnlKpiTotalLyn.Invalidate()
        pnlKpiAktifLyn.Invalidate()
        pnlKpiNonaktifLyn.Invalidate()
        pnlKpiExpressLyn.Invalidate()
    End Sub

    Private Sub MuatRingkasanKpi()
        Try
            Dim r As LayananModel.LayananRingkasanModel = LayananDAO.AmbilRingkasan()
            Dim totalJenis As Integer = r.LayananAktif + r.LayananNonaktif

            lblValLynTotal.Text = totalJenis.ToString("N0", CultureID)
            lblValLynAktif.Text = r.LayananAktif.ToString("N0", CultureID)
            lblValLynNonaktif.Text = r.LayananNonaktif.ToString("N0", CultureID)
            lblValLynExpress.Text = r.LayananExpress.ToString("N0", CultureID)
        Catch ex As Exception
            MessageBox.Show($"Gagal memuat ringkasan layanan: {ex.Message}", "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' Data & filter
    ' ------------------------------------------------------------------
    Private Sub MuatDaftarLayanan()
        Try
            _semuaLayanan = LayananDAO.AmbilSemuaLayanan()
            TerapkanFilterDanRender()
        Catch ex As Exception
            MessageBox.Show($"Gagal memuat daftar layanan: {ex.Message}", "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub TerapkanFilterDanRender()
        Dim kataKunci As String = txtCariLayananLyn.Text.Trim().ToLowerInvariant()
        Dim kategoriDipilih As String = UrutanFilterKategori(_indeksKategoriFilter)
        Dim statusDipilih As String = UrutanFilterStatus(_indeksStatusFilter)

        Dim hasil = _semuaLayanan.Where(
            Function(x)
                Dim cocokKat As Boolean = (kategoriDipilih = "Semua Kategori") OrElse
                                        String.Equals(x.Kategori, kategoriDipilih, StringComparison.OrdinalIgnoreCase)
                If Not cocokKat Then Return False

                Dim cocokStatus As Boolean = (statusDipilih = "Semua Status") OrElse
                                           String.Equals(x.StatusTeks, statusDipilih, StringComparison.OrdinalIgnoreCase)
                If Not cocokStatus Then Return False

                If _filterKpiAktif = FilterKpiMode.Express AndAlso Not x.IsExpress Then
                    Return False
                End If

                If String.IsNullOrEmpty(kataKunci) Then Return True
                Return x.NamaLayanan.ToLowerInvariant().Contains(kataKunci) OrElse
                       x.Unit.ToLowerInvariant().Contains(kataKunci) OrElse
                       (x.Kategori IsNot Nothing AndAlso x.Kategori.ToLowerInvariant().Contains(kataKunci))
            End Function).ToList()

        dgvLayananLyn.Rows.Clear()

        For Each item In hasil
            Dim idx As Integer = dgvLayananLyn.Rows.Add(
                item.NamaLayanan,
                item.Kategori,
                item.Unit,
                FormatRupiah(item.Harga),
                FormatEstimasi(item.EstimasiHari),
                FormatBadgeExpress(item),
                item.StatusTeks,
                "Ubah",
                If(item.IsActive, "Nonaktifkan", "Aktifkan")
            )
            dgvLayananLyn.Rows(idx).Tag = item
            dgvLayananLyn.Rows(idx).Height = 54
            ' Baris nonaktif tampil lebih redup
            If Not item.IsActive Then
                dgvLayananLyn.Rows(idx).DefaultCellStyle.BackColor = Tema.BarisNonaktif
            End If
        Next

        dgvLayananLyn.ClearSelection()
        dgvLayananLyn.Invalidate()
        lblInfoTampilLyn.Text = $"Menampilkan {hasil.Count} dari {_semuaLayanan.Count} layanan"
    End Sub

    Private Sub ResetSemuaFilter()
        txtCariLayananLyn.Text = ""
        _indeksKategoriFilter = 0
        TerapkanFilterDariKpi(FilterKpiMode.Semua)
    End Sub

    Private Shared Function FormatRupiah(nilai As Decimal) As String
        Return "Rp " & Math.Round(nilai).ToString("N0", CultureID)
    End Function

    Private Shared Function FormatEstimasi(hari As Integer) As String
        If hari <= 0 Then Return "Hari ini"
        Return $"{hari} hari"
    End Function

    Private Shared Function FormatBadgeExpress(item As LayananModel.LayananItemModel) As String
        If Not item.IsExpress Then Return "-"

        Dim selisih As Decimal = If(item.HargaExpress.HasValue,
                                    Math.Max(0D, item.HargaExpress.Value - item.Harga),
                                    0D)
        Dim teksSelisih As String = "+" & FormatRupiah(selisih)

        Dim teksDurasi As String = If(item.EstimasiExpressHari.HasValue,
                                      FormatEstimasi(item.EstimasiExpressHari.Value),
                                      "Hari ini")

        Return $"{teksSelisih} · {teksDurasi}"
    End Function

    Private Sub txtCariLayananLyn_TextChanged(sender As Object, e As EventArgs) Handles txtCariLayananLyn.TextChanged
        TerapkanFilterDanRender()
    End Sub

    ' ------------------------------------------------------------------
    ' Dropdown filter (menu muncul di bawah tombol, bukan berputar)
    ' ------------------------------------------------------------------
    Private Sub TampilkanMenuFilter(tombol As Button, menu As ContextMenuStrip,
                                    daftar As String(), indeksAktif As Integer,
                                    saatDipilih As Action(Of Integer))
        menu.Items.Clear()
        For i As Integer = 0 To daftar.Length - 1
            Dim idx As Integer = i
            Dim mi As New ToolStripMenuItem(daftar(i)) With {
                .Checked = (i = indeksAktif),
                .Padding = New Padding(4, 6, 4, 6)
            }
            AddHandler mi.Click, Sub(s, ev) saatDipilih(idx)
            menu.Items.Add(mi)
        Next
        menu.Show(tombol, New Point(0, tombol.Height + 4))
    End Sub

    Private Sub btnFilterKategoriLyn_Click(sender As Object, e As EventArgs) Handles btnFilterKategoriLyn.Click
        TampilkanMenuFilter(btnFilterKategoriLyn, _menuKategori, UrutanFilterKategori, _indeksKategoriFilter,
                            Sub(idx)
                                _indeksKategoriFilter = idx
                                PerbaruiTeksFilter()
                                TerapkanFilterDanRender()
                            End Sub)
    End Sub

    Private Sub btnFilterStatusLyn_Click(sender As Object, e As EventArgs) Handles btnFilterStatusLyn.Click
        TampilkanMenuFilter(btnFilterStatusLyn, _menuStatus, UrutanFilterStatus, _indeksStatusFilter,
                            Sub(idx)
                                ' Sinkron dengan kartu KPI (sama seperti desain web)
                                Select Case idx
                                    Case 1 : TerapkanFilterDariKpi(FilterKpiMode.Aktif)
                                    Case 2 : TerapkanFilterDariKpi(FilterKpiMode.Nonaktif)
                                    Case Else : TerapkanFilterDariKpi(FilterKpiMode.Semua)
                                End Select
                            End Sub)
    End Sub

    ' Chevron digambar manual (lebih tajam dibanding karakter "⌄")
    Private Sub TombolFilter_Paint(sender As Object, e As PaintEventArgs) _
        Handles btnFilterKategoriLyn.Paint, btnFilterStatusLyn.Paint

        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Using pen As New Pen(Tema.TeksRedup, 1.8F)
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            pen.LineJoin = LineJoin.Round
            Dim cx As Integer = btn.Width - 22
            Dim cy As Integer = btn.Height \ 2
            g.DrawLines(pen, New Point() {
                New Point(cx - 4, cy - 2),
                New Point(cx, cy + 2),
                New Point(cx + 4, cy - 2)})
        End Using
    End Sub

    ' ------------------------------------------------------------------
    ' Tombol Tambah / Ubah / Toggle
    ' ------------------------------------------------------------------
    Private Sub btnTambahLayananLyn_Click(sender As Object, e As EventArgs) Handles btnTambahLayananLyn.Click
        Dim parentForm As Form = Me.FindForm()
        Using dlg As New FormInputLayanan(Nothing)
            If dlg.ShowDialog(parentForm) = DialogResult.OK Then
                MuatRingkasanKpi()
                MuatDaftarLayanan()
            End If
        End Using
    End Sub

    Private Sub dgvLayananLyn_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) _
    Handles dgvLayananLyn.CellMouseDown

        If e.Button <> MouseButtons.Left OrElse e.RowIndex < 0 Then Return
        If e.ColumnIndex <> colLynAksi.Index AndAlso e.ColumnIndex <> colLynToggle.Index Then Return

        Dim item As LayananModel.LayananItemModel = TryCast(dgvLayananLyn.Rows(e.RowIndex).Tag, LayananModel.LayananItemModel)
        If item Is Nothing Then Return

        If e.ColumnIndex = colLynAksi.Index Then
            Dim parentForm As Form = Me.FindForm()
            Using dlg As New FormInputLayanan(item)
                If dlg.ShowDialog(parentForm) = DialogResult.OK Then
                    MuatRingkasanKpi()
                    MuatDaftarLayanan()
                End If
            End Using

        ElseIf e.ColumnIndex = colLynToggle.Index Then
            Dim targetAktif As Boolean = Not item.IsActive
            Dim labelAksi As String = If(targetAktif, "mengaktifkan", "menonaktifkan")
            Dim konfirmasi = MessageBox.Show($"Yakin ingin {labelAksi} layanan ""{item.NamaLayanan}""?",
                                         "Konfirmasi Status Layanan",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If konfirmasi = DialogResult.Yes Then
                Try
                    If LayananDAO.UbahStatusAktif(item.IdLayanan, targetAktif) Then
                        MuatRingkasanKpi()
                        MuatDaftarLayanan()
                    End If
                Catch ex As Exception
                    MessageBox.Show($"Gagal memperbarui status layanan: {ex.Message}", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub

    Private Sub dgvLayananLyn_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) _
        Handles dgvLayananLyn.CellMouseMove

        Dim bisaKlik As Boolean = e.RowIndex >= 0 AndAlso
                                  (e.ColumnIndex = colLynAksi.Index OrElse e.ColumnIndex = colLynToggle.Index)
        dgvLayananLyn.Cursor = If(bisaKlik, Cursors.Hand, Cursors.Default)

        Dim baruRow As Integer = If(bisaKlik, e.RowIndex, -1)
        Dim baruCol As Integer = If(bisaKlik, e.ColumnIndex, -1)
        If baruRow <> _hoverRow OrElse baruCol <> _hoverCol Then
            InvalidasiSelHover()
            _hoverRow = baruRow
            _hoverCol = baruCol
            InvalidasiSelHover()
        End If
    End Sub

    Private Sub dgvLayananLyn_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dgvLayananLyn.CellMouseLeave

        InvalidasiSelHover()
        _hoverRow = -1
        _hoverCol = -1
    End Sub

    Private Sub InvalidasiSelHover()
        If _hoverRow >= 0 AndAlso _hoverRow < dgvLayananLyn.RowCount AndAlso _hoverCol >= 0 Then
            dgvLayananLyn.InvalidateCell(_hoverCol, _hoverRow)
        End If
    End Sub

    ' ------------------------------------------------------------------
    ' Painting kartu, panel, search
    ' ------------------------------------------------------------------
    Private Shared Function WarnaHoverKpi(mode As FilterKpiMode) As Color
        Select Case mode
            Case FilterKpiMode.Aktif : Return Color.FromArgb(110, 231, 183)    ' emerald-300
            Case FilterKpiMode.Nonaktif : Return Color.FromArgb(203, 213, 225) ' slate-300
            Case FilterKpiMode.Express : Return Color.FromArgb(252, 211, 77)   ' amber-300
            Case Else : Return Tema.Ungu
        End Select
    End Function

    Private Sub KartuKpi_Paint(sender As Object, e As PaintEventArgs) _
        Handles pnlKpiTotalLyn.Paint, pnlKpiAktifLyn.Paint, pnlKpiNonaktifLyn.Paint, pnlKpiExpressLyn.Paint

        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim mode As FilterKpiMode = If(TypeOf pnl.Tag Is FilterKpiMode, DirectCast(pnl.Tag, FilterKpiMode), FilterKpiMode.Semua)
        Dim sedangAktif As Boolean = (_filterKpiAktif = mode)
        Dim sedangHover As Boolean = (_kartuHover Is pnl)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim warnaBorder As Color = Tema.BorderAbu
        Dim tebal As Single = 1.0F
        If sedangAktif Then
            ' Kartu yang sedang jadi filter: border ungu tebal (seperti border-2 indigo)
            warnaBorder = Tema.Ungu
            tebal = 2.0F
        ElseIf sedangHover Then
            warnaBorder = WarnaHoverKpi(mode)
            tebal = 1.5F
        End If

        Dim rect As New Rectangle(1, 1, pnl.Width - 3, pnl.Height - 3)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_KARTU)
            g.FillPath(Brushes.White, path)
            Using pen As New Pen(warnaBorder, tebal)
                g.DrawPath(pen, path)
            End Using
        End Using
    End Sub

    Private Sub pnlTabelCardLyn_Paint(sender As Object, e As PaintEventArgs) Handles pnlTabelCardLyn.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim rect As New Rectangle(0, 0, pnlTabelCardLyn.Width - 1, pnlTabelCardLyn.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_KARTU)
            g.FillPath(Brushes.White, path)
            g.DrawPath(Tema.PenBorderAbu, path)
        End Using
    End Sub

    Private Sub pnlCariWrapLyn_Paint(sender As Object, e As PaintEventArgs) Handles pnlCariWrapLyn.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim rect As New Rectangle(0, 0, pnlCariWrapLyn.Width - 1, pnlCariWrapLyn.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_TOMBOL)
            g.FillPath(Brushes.White, path)
            g.DrawPath(Tema.PenBorderAbu, path)
        End Using

        Using penLup As New Pen(Tema.TeksRedup, 1.6F)
            penLup.StartCap = LineCap.Round
            penLup.EndCap = LineCap.Round
            Dim cy As Integer = pnlCariWrapLyn.Height \ 2
            g.DrawEllipse(penLup, 18, cy - 7, 11, 11)
            g.DrawLine(penLup, 27, cy + 3, 31, cy + 7)
        End Using
    End Sub

    Private Sub IndikatorTitikKpi_Paint(sender As Object, e As PaintEventArgs) _
        Handles lblTitLynAktif.Paint, lblTitLynNonaktif.Paint, lblTitLynExpress.Paint

        Dim lbl As Label = DirectCast(sender, Label)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim kuas As Brush = If(lbl Is lblTitLynAktif, Tema.BrushHijau,
                               If(lbl Is lblTitLynNonaktif, Tema.BrushAbuTeks, Tema.BrushKuning))

        g.FillEllipse(kuas, 0, (lbl.Height - 8) \ 2, 8, 8)
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        g.DrawString(lbl.Text, lbl.Font, Tema.BrushTeksSedang, 14.0F, (lbl.Height - lbl.Font.Height) / 2.0F)
    End Sub

    ' ------------------------------------------------------------------
    ' Tabel
    ' ------------------------------------------------------------------
    Private Sub SetupTabelLayanan()
        With dgvLayananLyn
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = Tema.GarisTabel
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToResizeRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .EnableHeadersVisualStyles = False

            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersHeight = 42
            With .ColumnHeadersDefaultCellStyle
                .BackColor = Tema.HeaderBg
                .ForeColor = Tema.AbuTeks
                .SelectionBackColor = Tema.HeaderBg
                .SelectionForeColor = Tema.AbuTeks
                .Font = Tema.FontHeader
                .Alignment = DataGridViewContentAlignment.MiddleLeft
                .Padding = New Padding(PAD_SEL, 0, PAD_SEL, 0)
            End With

            With .DefaultCellStyle
                .Font = Tema.FontIsi
                .ForeColor = Tema.TeksUtama
                .SelectionBackColor = Tema.UnguSangatMuda
                .SelectionForeColor = Tema.TeksUtama
            End With
        End With

        ' Kolom harga: header + isi rata kanan
        colLynHarga.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        colLynHarga.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        ' Header kolom toggle tidak perlu tampil kosong berbeda warna
        colLynToggle.HeaderText = ""
    End Sub

    Private Shared Function RectIsi(b As Rectangle) As Rectangle
        Return New Rectangle(b.X + PAD_SEL, b.Y, Math.Max(1, b.Width - PAD_SEL * 2), b.Height)
    End Function

    Private Sub dgvLayananLyn_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) _
        Handles dgvLayananLyn.CellPainting

        If e.RowIndex < 0 Then Return
        Dim item As LayananModel.LayananItemModel = TryCast(dgvLayananLyn.Rows(e.RowIndex).Tag, LayananModel.LayananItemModel)
        If item Is Nothing Then Return

        Dim redup As Boolean = Not item.IsActive
        Dim warnaTeksUtama As Color = If(redup, Tema.TeksSedang, Tema.TeksUtama)
        Dim warnaTeksSedang As Color = If(redup, Tema.TeksRedup, Tema.TeksSedang)

        If e.ColumnIndex = colLynNama.Index Then
            e.PaintBackground(e.CellBounds, True)
            TextRenderer.DrawText(e.Graphics, item.NamaLayanan, Tema.FontIsiTebal, RectIsi(e.CellBounds), warnaTeksUtama,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colLynKategori.Index Then
            e.PaintBackground(e.CellBounds, True)
            Dim isSatuan As Boolean = String.Equals(item.Kategori, "Satuan", StringComparison.OrdinalIgnoreCase)
            Dim bgKat As Brush = If(isSatuan, Tema.BrushBiruMuda, Tema.BrushAbuMuda)
            Dim fgKat As Color = If(isSatuan, Tema.TeksBiru, Tema.TeksSedang)
            GambarPill(e.Graphics, e.CellBounds, item.Kategori, bgKat, fgKat)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colLynSatuan.Index OrElse e.ColumnIndex = colLynEstimasi.Index Then
            e.PaintBackground(e.CellBounds, True)
            TextRenderer.DrawText(e.Graphics, Convert.ToString(e.Value), Tema.FontIsi, RectIsi(e.CellBounds), warnaTeksSedang,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colLynHarga.Index Then
            e.PaintBackground(e.CellBounds, True)
            TextRenderer.DrawText(e.Graphics, Convert.ToString(e.Value), Tema.FontIsiTebal, RectIsi(e.CellBounds), warnaTeksUtama,
                                  TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colLynExpress.Index Then
            e.PaintBackground(e.CellBounds, True)
            If item.IsExpress Then
                GambarPill(e.Graphics, e.CellBounds, Convert.ToString(e.Value), Tema.BrushKuningMuda, Tema.TeksKuning)
            Else
                TextRenderer.DrawText(e.Graphics, "Tidak tersedia", Tema.FontIsi, RectIsi(e.CellBounds), Tema.TeksRedup,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
            End If
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colLynStatus.Index Then
            e.PaintBackground(e.CellBounds, True)
            If item.IsActive Then
                GambarPill(e.Graphics, e.CellBounds, "• Aktif", Tema.BrushHijauMuda, Tema.TeksHijau)
            Else
                GambarPill(e.Graphics, e.CellBounds, "• Nonaktif", Tema.BrushAbuMuda, Tema.AbuTeks)
            End If
            e.Handled = True
            Return
        End If

        ' Aksi utama: "Ubah" (menonjol, ungu)
        If e.ColumnIndex = colLynAksi.Index Then
            e.PaintBackground(e.CellBounds, True)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

            Dim tinggiBtn As Integer = 30
            Dim hover As Boolean = (e.RowIndex = _hoverRow AndAlso e.ColumnIndex = _hoverCol)
            Dim rectUbah As New Rectangle(
                e.CellBounds.X + PAD_SEL - 4,
                e.CellBounds.Y + (e.CellBounds.Height - tinggiBtn) \ 2,
                64,
                tinggiBtn)

            Using pathUbah As GraphicsPath = UiHelper.BuatRoundedPath(rectUbah, 8)
                Using br As New SolidBrush(If(hover, Color.FromArgb(224, 231, 255), Tema.UnguMuda))
                    e.Graphics.FillPath(br, pathUbah)
                End Using
                e.Graphics.DrawPath(Tema.PenBorderUnguMuda, pathUbah)
            End Using

            TextRenderer.DrawText(e.Graphics, "Ubah", Tema.FontAksi, rectUbah, Color.FromArgb(67, 56, 202),
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            e.Handled = True
            Return
        End If

        ' Aksi sekunder: toggle (netral; merah hanya saat hover)
        If e.ColumnIndex = colLynToggle.Index Then
            e.PaintBackground(e.CellBounds, True)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

            Dim tinggiBtn As Integer = 30
            Dim teksToggle As String = If(item.IsActive, "Nonaktifkan", "Aktifkan")
            Dim lebarToggle As Integer = Math.Max(84, TextRenderer.MeasureText(teksToggle, Tema.FontAksi).Width + 20)
            Dim rectToggle As New Rectangle(
                e.CellBounds.X + 2,
                e.CellBounds.Y + (e.CellBounds.Height - tinggiBtn) \ 2,
                lebarToggle,
                tinggiBtn)

            Dim hover As Boolean = (e.RowIndex = _hoverRow AndAlso e.ColumnIndex = _hoverCol)
            Dim bgToggle As Brush
            Dim penToggle As Pen
            Dim fgToggle As Color
            Dim fontToggle As Font = Tema.FontAksiNormal

            If item.IsActive Then
                If hover Then
                    bgToggle = Tema.BrushRoseBg
                    penToggle = Tema.PenBorderRose
                    fgToggle = Tema.RoseTeks
                Else
                    bgToggle = Tema.BrushPutih
                    penToggle = Tema.PenBorderAbu
                    fgToggle = Tema.TeksSedang
                End If
            Else
                bgToggle = Tema.BrushHijauMuda
                penToggle = Tema.PenBorderHijau
                fgToggle = Tema.TeksHijau
                fontToggle = Tema.FontAksi
            End If

            Using pathToggle As GraphicsPath = UiHelper.BuatRoundedPath(rectToggle, 8)
                e.Graphics.FillPath(bgToggle, pathToggle)
                e.Graphics.DrawPath(penToggle, pathToggle)
            End Using

            TextRenderer.DrawText(e.Graphics, teksToggle, fontToggle, rectToggle, fgToggle,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            e.Handled = True
            Return
        End If
    End Sub

    Private Shared Sub GambarPill(g As Graphics, cellBounds As Rectangle, teks As String, kuasBg As Brush, warnaTeks As Color)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim tinggiPill As Integer = 24
        Dim lebarTeks As Integer = TextRenderer.MeasureText(teks, Tema.FontBadge).Width
        Dim lebarPill As Integer = Math.Max(52, lebarTeks + 16)

        Dim pillRect As New Rectangle(
            cellBounds.X + PAD_SEL,
            cellBounds.Y + (cellBounds.Height - tinggiPill) \ 2,
            lebarPill,
            tinggiPill)

        Using path As GraphicsPath = UiHelper.BuatRoundedPath(pillRect, tinggiPill \ 2)
            g.FillPath(kuasBg, path)
        End Using

        TextRenderer.DrawText(g, teks, Tema.FontBadge, pillRect, warnaTeks,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    ' ------------------------------------------------------------------
    ' Empty state ("Layanan tidak ditemukan" + Reset Semua Filter)
    ' ------------------------------------------------------------------
    Private Sub dgvLayananLyn_Paint(sender As Object, e As PaintEventArgs) Handles dgvLayananLyn.Paint
        _rectResetFilter = Rectangle.Empty
        If dgvLayananLyn.Rows.Count > 0 Then Return

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim area As New Rectangle(0, dgvLayananLyn.ColumnHeadersHeight,
                                  dgvLayananLyn.ClientSize.Width,
                                  dgvLayananLyn.ClientSize.Height - dgvLayananLyn.ColumnHeadersHeight)
        If area.Height < 120 Then Return

        Dim adaData As Boolean = _semuaLayanan.Count > 0
        Dim judul As String = If(adaData, "Layanan tidak ditemukan", "Belum ada layanan")
        Dim deskripsi As String = If(adaData,
            "Tidak ada layanan yang cocok dengan kata kunci atau filter yang Anda pilih.",
            "Klik ""+ Tambah Layanan"" untuk membuat layanan pertama Anda.")

        Dim cx As Integer = area.X + area.Width \ 2
        Dim y As Integer = area.Y + Math.Max(10, (area.Height - (If(adaData, 150, 110))) \ 2)

        ' Ikon bulat
        Dim ikon As New Rectangle(cx - 24, y, 48, 48)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(ikon, 16)
            g.FillPath(Tema.BrushAbuMuda, path)
        End Using
        Using pen As New Pen(Tema.TeksRedup, 2.0F)
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            g.DrawEllipse(pen, cx - 8, y + 12, 16, 16)
            g.DrawLine(pen, cx + 5, y + 25, cx + 12, y + 32)
        End Using
        y += 58

        TextRenderer.DrawText(g, judul, Tema.FontIsiTebal, New Rectangle(area.X, y, area.Width, 22),
                              Tema.TeksUtama, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        y += 24
        TextRenderer.DrawText(g, deskripsi, Tema.FontBadge, New Rectangle(area.X, y, area.Width, 20),
                              Tema.TeksRedup, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        y += 32

        If adaData Then
            Dim lebar As Integer = TextRenderer.MeasureText("Reset Semua Filter", Tema.FontAksi).Width + 32
            _rectResetFilter = New Rectangle(cx - lebar \ 2, y, lebar, 32)
            Using path As GraphicsPath = UiHelper.BuatRoundedPath(_rectResetFilter, 10)
                g.FillPath(Tema.BrushUnguMuda, path)
            End Using
            TextRenderer.DrawText(g, "Reset Semua Filter", Tema.FontAksi, _rectResetFilter, Tema.Ungu,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End If
    End Sub

    Private Sub dgvLayananLyn_MouseClick(sender As Object, e As MouseEventArgs) Handles dgvLayananLyn.MouseClick
        If e.Button = MouseButtons.Left AndAlso dgvLayananLyn.Rows.Count = 0 AndAlso
           Not _rectResetFilter.IsEmpty AndAlso _rectResetFilter.Contains(e.Location) Then
            ResetSemuaFilter()
        End If
    End Sub

    Private Sub dgvLayananLyn_MouseMove(sender As Object, e As MouseEventArgs) Handles dgvLayananLyn.MouseMove
        If dgvLayananLyn.Rows.Count = 0 Then
            dgvLayananLyn.Cursor = If(Not _rectResetFilter.IsEmpty AndAlso _rectResetFilter.Contains(e.Location),
                                      Cursors.Hand, Cursors.Default)
        End If
    End Sub


End Class