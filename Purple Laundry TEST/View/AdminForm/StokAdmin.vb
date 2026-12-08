Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports Google.Protobuf.WellKnownTypes

Public Class StokAdmin

    Private Const RADIUS_KARTU As Integer = 14
    Private Const RADIUS_TOMBOL As Integer = 10

    Private Enum FilterStatusStok
        Semua
        Menipis
        Aman
    End Enum

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")

    Private NotInheritable Class TemaStok
        Public Shared ReadOnly BrandTeal As Color = Color.FromArgb(14, 107, 134)
        Public Shared ReadOnly BrandTealSoft As Color = Color.FromArgb(220, 239, 244)
        Public Shared ReadOnly TealBar As Color = Color.FromArgb(15, 118, 110)

        Public Shared ReadOnly HijauTeks As Color = Color.FromArgb(6, 95, 70)
        Public Shared ReadOnly HijauBg As Color = Color.FromArgb(209, 250, 229)

        Public Shared ReadOnly KuningTeks As Color = Color.FromArgb(146, 64, 14)
        Public Shared ReadOnly KuningBg As Color = Color.FromArgb(254, 243, 199)
        Public Shared ReadOnly KuningBar As Color = Color.FromArgb(217, 119, 6)
        Public Shared ReadOnly KuningBorder As Color = Color.FromArgb(253, 230, 138)

        Public Shared ReadOnly TrackBg As Color = Color.FromArgb(226, 232, 240)
        Public Shared ReadOnly GarisMin As Color = Color.FromArgb(30, 41, 59)
        Public Shared ReadOnly AbuSoft As Color = Color.FromArgb(248, 250, 252)
        Public Shared ReadOnly BorderAbu As Color = Color.FromArgb(226, 232, 240)
        Public Shared ReadOnly GarisTabel As Color = Color.FromArgb(241, 245, 249)

        Public Shared ReadOnly TeksUtama As Color = Color.FromArgb(15, 23, 42)
        Public Shared ReadOnly TeksSedang As Color = Color.FromArgb(71, 85, 105)
        Public Shared ReadOnly TeksRedup As Color = Color.FromArgb(148, 163, 184)

        Public Shared ReadOnly BrushHijauBg As New SolidBrush(HijauBg)
        Public Shared ReadOnly BrushKuningBg As New SolidBrush(KuningBg)
        Public Shared ReadOnly BrushTrackBg As New SolidBrush(TrackBg)
        Public Shared ReadOnly BrushTealBar As New SolidBrush(TealBar)
        Public Shared ReadOnly BrushKuningBar As New SolidBrush(KuningBar)
        Public Shared ReadOnly BrushGarisMin As New SolidBrush(GarisMin)

        Public Shared ReadOnly PenBorderAbu As New Pen(BorderAbu, 1.0F)
        Public Shared ReadOnly PenBorderTeal As New Pen(BrandTeal, 1.2F)
        Public Shared ReadOnly PenBorderKuning As New Pen(KuningBorder, 1.0F)

        Public Shared ReadOnly FontBadge As Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        Public Shared ReadOnly FontAksi As Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        Public Shared ReadOnly FontHeader As Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        Public Shared ReadOnly FontIsi As Font = New Font("Segoe UI", 8.75F, FontStyle.Regular)
        Public Shared ReadOnly FontIsiTebal As Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        Public Shared ReadOnly FontPanelJudul As Font = New Font("Segoe UI", 7.25F, FontStyle.Bold)
        Public Shared ReadOnly FontPanelNama As Font = New Font("Segoe UI", 12.5F, FontStyle.Bold)
        Public Shared ReadOnly FontPanelAngka As Font = New Font("Segoe UI", 18.5F, FontStyle.Bold)
        Public Shared ReadOnly FontPanelKecil As Font = New Font("Segoe UI", 8.0F, FontStyle.Regular)
        Public Shared ReadOnly FontPanelKecilTebal As Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
    End Class

    Private _daftarStok As New List(Of StokModel.BarangStokItem)()
    Private _daftarLog As New List(Of StokModel.StokLogItem)()
    Private _pemakaianLayanan As New List(Of StokModel.PemakaianLayananItem)()
    Private _totalPembelianBulanIni As Decimal = 0D
    Private _jumlahTransaksiBulanIni As Integer = 0

    Private _filterAktif As FilterStatusStok = FilterStatusStok.Semua
    Private _idStokTerpilih As Integer = 0
    Private _idUserAktif As Integer = 1

    ' Kontrol di dalam panel Detail Bahan (di-render ulang saat barang terpilih berubah)
    Private _btnDetailBeli As Button
    Private _btnDetailKoreksi As Button
    Private _btnDetailEditMaster As Button
    Private _lnkSemuaRiwayat As LinkLabel
    Private _dialogPembelian As DialogBeliStok
    Private Enum ModePanel
        Detail
        Koreksi
        MasterBaru
        MasterEdit
    End Enum

    Private _modePanel As ModePanel = ModePanel.Detail
    Private _idKoreksiAwal As Integer = 0

    Private Sub StokAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tombol utama teal (tanpa border)
        UiHelper.TerapkanTombolBulat(btnCatatPembelian, RADIUS_TOMBOL)

        ' Tombol putih dengan border abu-abu membulat
        UiHelper.TerapkanTombolBulat(btnMasterBahan, RADIUS_TOMBOL, TemaStok.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnRiwayatStok, RADIUS_TOMBOL, TemaStok.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnKoreksiStok, RADIUS_TOMBOL, TemaStok.BorderAbu)

        ' Tombol pill filter & banner
        UiHelper.TerapkanTombolBulat(btnFilterSemua, 14, TemaStok.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnFilterMenipis, 14, TemaStok.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnFilterAman, 14, TemaStok.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnBannerAksi, RADIUS_TOMBOL, TemaStok.KuningBorder)

        UiHelper.TerapkanTombolBulat(btnBannerAksi, RADIUS_TOMBOL)


        TerapkanRegionBulat(pnlKpi1, RADIUS_KARTU)
        TerapkanRegionBulat(pnlKpi2, RADIUS_KARTU)
        TerapkanRegionBulat(pnlKpi3, RADIUS_KARTU)
        TerapkanRegionBulat(pnlTabelCard, RADIUS_KARTU)
        TerapkanRegionBulat(pnlDetailCard, RADIUS_KARTU)
        TerapkanRegionBulat(pnlBannerMenipis, RADIUS_KARTU)
        pnlBannerMenipis.Visible = False
        SetupTabelStok()
        MuatSemuaData()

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

    Private Sub Kartu_SizeChanged(sender As Object, e As EventArgs) _
        Handles pnlKpi1.SizeChanged, pnlKpi2.SizeChanged, pnlKpi3.SizeChanged,
                pnlTabelCard.SizeChanged, pnlDetailCard.SizeChanged, pnlBannerMenipis.SizeChanged

        Dim ctrl As Control = DirectCast(sender, Control)
        TerapkanRegionBulat(ctrl, RADIUS_KARTU)
        ctrl.Invalidate()
    End Sub

    Private Sub pnlDetailKonten_SizeChanged(sender As Object, e As EventArgs) _
    Handles pnlDetailKonten.SizeChanged
        ' Hanya render ulang saat mode Detail, supaya isian form tidak hilang
        If IsHandleCreated AndAlso _idStokTerpilih <> 0 AndAlso _modePanel = ModePanel.Detail Then
            RenderPanelDetail()
        End If
    End Sub

    Private Sub KartuPutih_Paint(sender As Object, e As PaintEventArgs) _
        Handles pnlKpi1.Paint, pnlKpi2.Paint, pnlKpi3.Paint, pnlTabelCard.Paint, pnlDetailCard.Paint

        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_KARTU)
            g.FillPath(Brushes.White, path)
            g.DrawPath(TemaStok.PenBorderAbu, path)
        End Using
    End Sub

    Private Sub pnlBannerMenipis_Paint(sender As Object, e As PaintEventArgs) Handles pnlBannerMenipis.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(pnlBannerMenipis.BackColor)

        Dim rect As New Rectangle(0, 0, pnlBannerMenipis.Width - 1, pnlBannerMenipis.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_KARTU)
            g.FillPath(New SolidBrush(pnlBannerMenipis.BackColor), path)
            g.DrawPath(TemaStok.PenBorderKuning, path)
        End Using
    End Sub

    Private Sub pnlCariWrap_Paint(sender As Object, e As PaintEventArgs) Handles pnlCariWrap.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim rect As New Rectangle(0, 0, pnlCariWrap.Width - 1, pnlCariWrap.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_TOMBOL)
            g.FillPath(Brushes.White, path)
            g.DrawPath(If(txtCariBahan.Focused, TemaStok.PenBorderTeal, TemaStok.PenBorderAbu), path)
        End Using

        Using penLup As New Pen(TemaStok.TeksRedup, 1.5F)
            penLup.StartCap = LineCap.Round
            penLup.EndCap = LineCap.Round
            Dim cy As Integer = pnlCariWrap.Height \ 2
            g.DrawEllipse(penLup, 10, cy - 5, 8, 8)
            g.DrawLine(penLup, 17, cy + 2, 20, cy + 5)
        End Using
    End Sub

    Private Sub txtCariBahan_EnterLeave(sender As Object, e As EventArgs) _
        Handles txtCariBahan.Enter, txtCariBahan.Leave
        pnlCariWrap.Invalidate()
    End Sub

    Private Sub MuatSemuaData(Optional pilihIdStok As Integer? = Nothing)
        Try
            _daftarStok = StokDAO.AmbilSemuaBarangStok()
            _daftarLog = StokDAO.AmbilStokLog(Nothing, 200)
            _pemakaianLayanan = StokDAO.AmbilPemakaianPerLayanan()

            Dim ringkasanBulan = StokDAO.AmbilRingkasanExpenseBulan(Date.Today.Year, Date.Today.Month)
            _totalPembelianBulanIni = ringkasanBulan.Total
            _jumlahTransaksiBulanIni = ringkasanBulan.JumlahTransaksi

            Dim namaBulan As String = Date.Today.ToString("MMMM", CultureID)
            lblKpi3Jdl.Text = $"Total pembelian {namaBulan}"

            If pilihIdStok.HasValue AndAlso _daftarStok.Any(Function(s) s.IdStok = pilihIdStok.Value) Then
                _idStokTerpilih = pilihIdStok.Value
            ElseIf Not _daftarStok.Any(Function(s) s.IdStok = _idStokTerpilih) Then
                Dim menipisPertama = _daftarStok.FirstOrDefault(Function(s) s.IsMenipis)
                _idStokTerpilih = If(menipisPertama IsNot Nothing, menipisPertama.IdStok,
                                     If(_daftarStok.Count > 0, _daftarStok(0).IdStok, 0))
            End If

            PerbaruiKpiDanBanner()
            PerbaruiTampilanFilterPill()
            RenderTabelStok()
            RenderPanelDetail()
        Catch ex As Exception
            MessageBox.Show($"Gagal memuat data stok: {ex.Message}", "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Public Sub PerbaruiKpiDanBanner()

        Dim totalAktif As Integer = _daftarStok.Count

        Dim daftarMenipis = _daftarStok.
        Where(Function(s) s.IsMenipis).
        ToList()

        Dim jmlMenipis As Integer = daftarMenipis.Count
        Dim jmlAman As Integer = totalAktif - jmlMenipis

        ' KPI
        lblKpi1Val.Text = totalAktif.ToString(CultureID)

        lblKpi2Val.Text = jmlMenipis.ToString(CultureID)

        lblKpi2Val.ForeColor =
        If(jmlMenipis > 0,
           TemaStok.KuningTeks,
           TemaStok.HijauTeks)

        lblKpi3Val.Text = FormatRupiah(_totalPembelianBulanIni)
        lblKpi3Sub.Text = $"{_jumlahTransaksiBulanIni} transaksi"

        ' Filter
        btnFilterSemua.Text = $"Semua {totalAktif}"
        btnFilterMenipis.Text = $"Menipis {jmlMenipis}"
        btnFilterAman.Text = $"Aman {jmlAman}"

        ' =================================================
        ' KONTROL VISIBILITAS BANNER STOK MENIPIS
        ' =================================================

        If jmlMenipis > 0 Then

            ' Tampilkan banner jika ada bahan menipis
            pnlBannerMenipis.Visible = True

            Dim daftarNama As String =
            String.Join(", ", daftarMenipis.Select(
                Function(x) x.NamaBarang))

            lblBannerTeks.Text =
            $"! {jmlMenipis} dari {totalAktif} bahan di bawah batas minimum: {daftarNama}."

        Else

            ' Sembunyikan banner jika seluruh bahan aman
            pnlBannerMenipis.Size = Size.Empty

            ' Bersihkan teks lama
            lblBannerTeks.Text = String.Empty

        End If

    End Sub

    Private Sub PerbaruiTampilanFilterPill()
        Dim pills = {
            (btnFilterSemua, _filterAktif = FilterStatusStok.Semua),
            (btnFilterMenipis, _filterAktif = FilterStatusStok.Menipis),
            (btnFilterAman, _filterAktif = FilterStatusStok.Aman)
        }

        For Each p In pills
            Dim btn = p.Item1
            Dim aktif = p.Item2
            If aktif Then
                btn.BackColor = TemaStok.TeksUtama
                btn.ForeColor = Color.White
                btn.FlatAppearance.BorderSize = 0
            Else
                btn.BackColor = Color.White
                btn.ForeColor = TemaStok.TeksSedang
                btn.FlatAppearance.BorderSize = 1
                btn.FlatAppearance.BorderColor = TemaStok.BorderAbu
            End If
        Next

        btnBannerAksi.Text = If(_filterAktif = FilterStatusStok.Menipis,
                               "Tampilkan semua bahan",
                               "Tampilkan yang menipis")
    End Sub

    Private Sub btnFilterSemua_Click(sender As Object, e As EventArgs) Handles btnFilterSemua.Click
        _filterAktif = FilterStatusStok.Semua
        PerbaruiTampilanFilterPill()
        RenderTabelStok()
    End Sub

    Private Sub btnFilterMenipis_Click(sender As Object, e As EventArgs) Handles btnFilterMenipis.Click
        _filterAktif = FilterStatusStok.Menipis
        PerbaruiTampilanFilterPill()
        RenderTabelStok()
    End Sub

    Private Sub btnFilterAman_Click(sender As Object, e As EventArgs) Handles btnFilterAman.Click
        _filterAktif = FilterStatusStok.Aman
        PerbaruiTampilanFilterPill()
        RenderTabelStok()
    End Sub

    Private Sub btnBannerAksi_Click(sender As Object, e As EventArgs) Handles btnBannerAksi.Click
        If _filterAktif = FilterStatusStok.Menipis Then
            _filterAktif = FilterStatusStok.Semua
        Else
            _filterAktif = FilterStatusStok.Menipis
        End If
        PerbaruiTampilanFilterPill()
        RenderTabelStok()
    End Sub

    Private Sub txtCariBahan_TextChanged(sender As Object, e As EventArgs) Handles txtCariBahan.TextChanged
        RenderTabelStok()
    End Sub

    Private Sub RenderTabelStok()
        Dim kataKunci As String = txtCariBahan.Text.Trim().ToLowerInvariant()

        Dim terfilter = _daftarStok.Where(
            Function(s)
                Select Case _filterAktif
                    Case FilterStatusStok.Menipis
                        If Not s.IsMenipis Then Return False
                    Case FilterStatusStok.Aman
                        If s.IsMenipis Then Return False
                End Select

                If String.IsNullOrEmpty(kataKunci) Then Return True
                Return s.NamaBarang.ToLowerInvariant().Contains(kataKunci) OrElse
                       s.Satuan.ToLowerInvariant().Contains(kataKunci)
            End Function).
            OrderBy(Function(s) If(s.MinStok > 0D, s.Qty / s.MinStok, 999D)).
            ToList()

        dgvStok.Rows.Clear()

        For Each item In terfilter
            Dim idx As Integer = dgvStok.Rows.Add(
                item.NamaBarang,
                "",
                $"{FormatAngka(item.Qty)} {item.Satuan}",
                $"{FormatAngka(item.MinStok)} {item.Satuan}",
                If(item.IsMenipis, "Menipis", "Aman"),
                "Tambah stok"
            )
            dgvStok.Rows(idx).Tag = item
            dgvStok.Rows(idx).Height = 52
        Next

        dgvStok.ClearSelection()
    End Sub

    Private Sub dgvStok_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvStok.CellMouseDown
        If e.Button <> MouseButtons.Left OrElse e.RowIndex < 0 Then Return
        Dim item As StokModel.BarangStokItem = TryCast(dgvStok.Rows(e.RowIndex).Tag, StokModel.BarangStokItem)
        If item Is Nothing Then Return

        _idStokTerpilih = item.IdStok
        _modePanel = ModePanel.Detail
        RenderPanelDetail()
        dgvStok.InvalidateRow(e.RowIndex)

        If e.ColumnIndex = colAksi.Index Then
            BukaDialogPembelian(item.IdStok)
        End If
    End Sub

    Private Sub dgvStok_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvStok.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = colAksi.Index Then
            dgvStok.Cursor = Cursors.Hand
        Else
            dgvStok.Cursor = Cursors.Default
        End If
    End Sub

    ' =====================================================================
    ' PANEL DETAIL BAHAN (KANAN)
    ' =====================================================================
    Private Sub RenderPanelDetail()
        pnlDetailKonten.SuspendLayout()
        Try
            Select Case _modePanel
                Case ModePanel.Koreksi
                    RenderFormKoreksi()
                Case ModePanel.MasterBaru
                    RenderFormMaster(Nothing)
                Case ModePanel.MasterEdit
                    RenderFormMaster(_daftarStok.FirstOrDefault(Function(s) s.IdStok = _idStokTerpilih))
                Case Else
                    RenderDetailBahan()
            End Select
        Finally
            pnlDetailKonten.ResumeLayout()
        End Try
    End Sub
    Private Sub RenderDetailBahan()
        pnlDetailKonten.Controls.Clear()

        Dim item As StokModel.BarangStokItem = _daftarStok.FirstOrDefault(Function(s) s.IdStok = _idStokTerpilih)
        If item Is Nothing Then
            Dim lblKosong As New Label() With {
            .Text = "Pilih salah satu bahan untuk melihat detail stok.",
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter,
            .ForeColor = TemaStok.TeksRedup,
            .Font = TemaStok.FontIsi
        }
            pnlDetailKonten.Controls.Add(lblKosong)
            Return
        End If

        Dim yPos As Integer = 0
        Dim w As Integer = Math.Max(1, pnlDetailKonten.ClientSize.Width - pnlDetailKonten.Padding.Horizontal)

        ' Header: DETAIL BAHAN + Badge Status
        Dim lblKicker As New Label() With {
        .Text = "DETAIL BAHAN",
        .Font = TemaStok.FontPanelJudul,
        .ForeColor = TemaStok.TeksRedup,
        .Location = New Point(0, yPos + 3),
        .AutoSize = True
    }
        pnlDetailKonten.Controls.Add(lblKicker)

        Dim badgeText As String = If(item.IsMenipis, "Menipis", "Aman")
        Dim badgeBg As Color = If(item.IsMenipis, TemaStok.KuningBg, TemaStok.HijauBg)
        Dim badgeFg As Color = If(item.IsMenipis, TemaStok.KuningTeks, TemaStok.HijauTeks)
        Dim lebarBadge As Integer = Math.Max(64, TextRenderer.MeasureText(badgeText, TemaStok.FontBadge).Width + 20)
        Dim xBadge As Integer = Math.Max(0, w - lebarBadge)

        Dim lblBadge As New Label() With {
        .Text = badgeText,
        .Font = TemaStok.FontBadge,
        .BackColor = badgeBg,
        .ForeColor = badgeFg,
        .TextAlign = ContentAlignment.MiddleCenter,
        .Size = New Size(lebarBadge, 22),
        .Location = New Point(xBadge, yPos)
    }
        pnlDetailKonten.Controls.Add(lblBadge)
        UiHelper.TerapkanTombolBulat(lblBadge, 11)

        yPos += 26

        ' Nama Barang + tombol edit master
        Dim lblNama As New Label() With {
        .Text = item.NamaBarang,
        .Font = TemaStok.FontPanelNama,
        .ForeColor = TemaStok.TeksUtama,
        .Location = New Point(0, yPos),
        .AutoSize = True
    }
        pnlDetailKonten.Controls.Add(lblNama)

        _btnDetailEditMaster = New Button() With {
        .Text = "✎",
        .Font = New Font("Segoe UI", 9.0F),
        .ForeColor = TemaStok.TeksSedang,
        .BackColor = Color.Transparent,
        .FlatStyle = FlatStyle.Flat,
        .Size = New Size(24, 24),
        .Location = New Point(lblNama.Location.X + TextRenderer.MeasureText(item.NamaBarang, TemaStok.FontPanelNama).Width + 6, yPos + 3),
        .Cursor = Cursors.Hand
    }
        _btnDetailEditMaster.FlatAppearance.BorderSize = 0
        AddHandler _btnDetailEditMaster.Click, Sub() BukaDialogMasterBahan(item)
        pnlDetailKonten.Controls.Add(_btnDetailEditMaster)

        yPos += 34

        ' Angka Saldo Besar + Satuan
        Dim lblSaldoBesar As New Label() With {
        .Text = FormatAngka(item.Qty),
        .Font = TemaStok.FontPanelAngka,
        .ForeColor = TemaStok.TeksUtama,
        .Location = New Point(0, yPos),
        .AutoSize = True
    }
        pnlDetailKonten.Controls.Add(lblSaldoBesar)

        Dim lebarAngka As Integer = TextRenderer.MeasureText(FormatAngka(item.Qty), TemaStok.FontPanelAngka).Width
        Dim lblSatuanBesar As New Label() With {
        .Text = item.Satuan,
        .Font = TemaStok.FontIsi,
        .ForeColor = TemaStok.TeksSedang,
        .Location = New Point(lebarAngka - 4, yPos + 14),
        .AutoSize = True
    }
        pnlDetailKonten.Controls.Add(lblSatuanBesar)

        yPos += 36

        ' Keterangan Batas Minimum & Selisih
        Dim selisih As Decimal = item.MinStok - item.Qty
        Dim statusSelisih As String = If(item.IsMenipis,
                                     $"kurang {FormatAngka(selisih)} {item.Satuan}",
                                     $"surplus {FormatAngka(Math.Abs(selisih))} {item.Satuan}")

        Dim lblMinInfo As New Label() With {
        .Text = $"Batas minimum {FormatAngka(item.MinStok)} {item.Satuan} · {statusSelisih}",
        .Font = TemaStok.FontPanelKecil,
        .ForeColor = If(item.IsMenipis, TemaStok.KuningTeks, TemaStok.HijauTeks),
        .Location = New Point(0, yPos),
        .AutoSize = True
    }
        pnlDetailKonten.Controls.Add(lblMinInfo)

        yPos += 28

        ' Tombol Aksi Cepat: + Catat pembelian & Koreksi
        Dim lebarKoreksi As Integer = 88
        Dim jarakTombol As Integer = 8
        Dim lebarBeli As Integer = Math.Max(120, w - lebarKoreksi - jarakTombol)

        _btnDetailBeli = New Button() With {
        .Text = "+ Catat pembelian",
        .Font = TemaStok.FontAksi,
        .BackColor = Color.FromArgb(142, 68, 173),
        .ForeColor = Color.White,
        .FlatStyle = FlatStyle.Flat,
        .Size = New Size(lebarBeli, 36),
        .Location = New Point(0, yPos),
        .Cursor = Cursors.Hand
    }
        _btnDetailBeli.FlatAppearance.BorderSize = 0
        UiHelper.TerapkanTombolBulat(_btnDetailBeli, RADIUS_TOMBOL)
        AddHandler _btnDetailBeli.Click, Sub() BukaDialogPembelian(item.IdStok)
        pnlDetailKonten.Controls.Add(_btnDetailBeli)

        _btnDetailKoreksi = New Button() With {
        .Text = "Koreksi",
        .Font = TemaStok.FontAksi,
        .BackColor = Color.White,
        .ForeColor = TemaStok.TeksSedang,
        .FlatStyle = FlatStyle.Flat,
        .Size = New Size(lebarKoreksi, 36),
        .Location = New Point(lebarBeli + jarakTombol, yPos),
        .Cursor = Cursors.Hand
    }
        _btnDetailKoreksi.FlatAppearance.BorderSize = 0
        _btnDetailKoreksi.FlatAppearance.MouseOverBackColor = TemaStok.AbuSoft
        UiHelper.TerapkanTombolBulat(_btnDetailKoreksi, RADIUS_TOMBOL, TemaStok.BorderAbu)
        AddHandler _btnDetailKoreksi.Click, Sub() BukaDialogKoreksi(item.IdStok)
        pnlDetailKonten.Controls.Add(_btnDetailKoreksi)

        yPos += 50

        ' Garis pemisah 1
        pnlDetailKonten.Controls.Add(BuatGarisPemisah(yPos, w))
        yPos += 12

        ' DIPAKAI OLEH LAYANAN
        pnlDetailKonten.Controls.Add(New Label() With {
        .Text = "DIPAKAI OLEH LAYANAN",
        .Font = TemaStok.FontPanelJudul,
        .ForeColor = TemaStok.TeksRedup,
        .Location = New Point(0, yPos),
        .AutoSize = True
    })
        yPos += 22

        Dim daftarLayanan = _pemakaianLayanan.Where(Function(p) p.IdStok = item.IdStok).ToList()
        If daftarLayanan.Count = 0 Then
            pnlDetailKonten.Controls.Add(New Label() With {
            .Text = "Belum terhubung dengan layanan.",
            .Font = TemaStok.FontPanelKecil,
            .ForeColor = TemaStok.TeksRedup,
            .Location = New Point(0, yPos),
            .AutoSize = True
        })
            yPos += 24
        Else
            For Each p In daftarLayanan
                Dim lblLayanan As New Label() With {
                .Text = p.NamaLayanan,
                .Font = TemaStok.FontPanelKecilTebal,
                .ForeColor = TemaStok.TeksUtama,
                .Location = New Point(0, yPos),
                .AutoSize = True
            }
                Dim lblTakaran As New Label() With {
                .Text = $"{FormatAngka(p.QtyPerUnit)} {item.Satuan}/{p.UnitLayanan}",
                .Font = TemaStok.FontPanelKecil,
                .ForeColor = TemaStok.TeksSedang,
                .Location = New Point(Math.Max(120, w - 120), yPos),
                .Size = New Size(120, 16),
                .TextAlign = ContentAlignment.MiddleRight
            }
                pnlDetailKonten.Controls.Add(lblLayanan)
                pnlDetailKonten.Controls.Add(lblTakaran)
                yPos += 20
            Next
        End If

        yPos += 8
        pnlDetailKonten.Controls.Add(BuatGarisPemisah(yPos, w))
        yPos += 12

        ' RIWAYAT TERAKHIR (dari stok_log)
        pnlDetailKonten.Controls.Add(New Label() With {
        .Text = "RIWAYAT TERAKHIR",
        .Font = TemaStok.FontPanelJudul,
        .ForeColor = TemaStok.TeksRedup,
        .Location = New Point(0, yPos),
        .AutoSize = True
    })
        yPos += 22

        Dim logBarang = _daftarLog.Where(Function(l) l.IdStok = item.IdStok).Take(3).ToList()
        If logBarang.Count = 0 Then
            pnlDetailKonten.Controls.Add(New Label() With {
            .Text = "Belum ada riwayat mutasi stok.",
            .Font = TemaStok.FontPanelKecil,
            .ForeColor = TemaStok.TeksRedup,
            .Location = New Point(0, yPos),
            .AutoSize = True
        })
            yPos += 24
        Else
            For Each lg In logBarang
                Dim labelTipe As String = Kapitalisasi(lg.Tipe)
                Dim tglSingkat As String = lg.Tanggal.ToString("d MMM", CultureID)

                Dim lblBarisAtas As New Label() With {
                .Text = $"{tglSingkat} · {labelTipe}",
                .Font = TemaStok.FontPanelKecilTebal,
                .ForeColor = TemaStok.TeksUtama,
                .Location = New Point(0, yPos),
                .AutoSize = True
            }

                Dim tandaPlus As String = If(lg.Qty > 0D, "+", "")
                Dim lblAngkaLog As New Label() With {
                .Text = $"{tandaPlus}{FormatAngka(lg.Qty)}",
                .Font = TemaStok.FontPanelKecilTebal,
                .ForeColor = If(lg.Qty > 0D, TemaStok.HijauTeks, TemaStok.TeksUtama),
                .Location = New Point(Math.Max(160, w - 85), yPos),
                .Size = New Size(85, 16),
                .TextAlign = ContentAlignment.MiddleRight
            }

                pnlDetailKonten.Controls.Add(lblBarisAtas)
                pnlDetailKonten.Controls.Add(lblAngkaLog)
                yPos += 16

                Dim ketTampil As String = If(String.IsNullOrWhiteSpace(lg.Keterangan), "-", lg.Keterangan)
                Dim lblKet As New Label() With {
                .Text = ketTampil,
                .Font = New Font("Segoe UI", 7.5F),
                .ForeColor = TemaStok.TeksRedup,
                .Location = New Point(0, yPos),
                .Size = New Size(w, 15)
            }
                pnlDetailKonten.Controls.Add(lblKet)
                yPos += 20
            Next
        End If

        _lnkSemuaRiwayat = New LinkLabel() With {
        .Text = $"Lihat semua riwayat {item.NamaBarang}",
        .Font = TemaStok.FontPanelKecilTebal,
        .LinkColor = TemaStok.BrandTeal,
        .Location = New Point(0, yPos + 4),
        .AutoSize = True
    }
        AddHandler _lnkSemuaRiwayat.LinkClicked, Sub() BukaDialogRiwayat(item.IdStok)
        pnlDetailKonten.Controls.Add(_lnkSemuaRiwayat)
    End Sub

    Private Function BuatGarisPemisah(yPos As Integer, lebar As Integer) As Panel
        Return New Panel() With {
            .BackColor = TemaStok.GarisTabel,
            .Location = New Point(0, yPos),
            .Size = New Size(lebar, 1)
        }
    End Function

    ' =====================================================================
    ' AKSI HEADER & DIALOG PENDUKUNG
    ' =====================================================================
    Private Sub btnCatatPembelian_Click(sender As Object, e As EventArgs) Handles btnCatatPembelian.Click
        BukaDialogPembelian(Nothing)
    End Sub

    Private Sub btnKoreksiStok_Click(sender As Object, e As EventArgs) Handles btnKoreksiStok.Click
        BukaDialogKoreksi(If(_idStokTerpilih > 0, _idStokTerpilih, CType(Nothing, Integer?)))
    End Sub

    Private Sub btnRiwayatStok_Click(sender As Object, e As EventArgs) Handles btnRiwayatStok.Click
        BukaDialogRiwayat(Nothing)
    End Sub

    Private Sub btnMasterBahan_Click(sender As Object, e As EventArgs) Handles btnMasterBahan.Click
        BukaDialogMasterBahan(Nothing)
    End Sub

    Private Sub BukaDialogPembelian(idStokAwal As Integer?)
        If _dialogPembelian IsNot Nothing Then Return

        _dialogPembelian = New DialogBeliStok(_daftarStok, _idUserAktif, idStokAwal) With {
            .TopLevel = False,
            .FormBorderStyle = FormBorderStyle.None,
            .Dock = DockStyle.Fill,
            .ShowInTaskbar = False
        }

        For Each ctrl As Control In pnlUtama.Controls
            ctrl.Visible = False
        Next

        AddHandler _dialogPembelian.SelesaiPembelian, AddressOf DialogPembelian_Selesai
        pnlUtama.Controls.Add(_dialogPembelian)
        _dialogPembelian.BringToFront()
        _dialogPembelian.Show()
    End Sub

    Private Sub DialogPembelian_Selesai(tersimpan As Boolean)
        Dim dlg As DialogBeliStok = _dialogPembelian
        If dlg Is Nothing Then Return

        RemoveHandler dlg.SelesaiPembelian, AddressOf DialogPembelian_Selesai
        pnlUtama.Controls.Remove(dlg)
        dlg.Hide()
        dlg.Dispose()

        For Each ctrl As Control In pnlUtama.Controls
            ctrl.Visible = True
        Next

        _dialogPembelian = Nothing

        If tersimpan Then
            MuatSemuaData(_idStokTerpilih)
        End If
    End Sub

    Private Sub BukaDialogKoreksi(idStokAwal As Integer?)
        _idKoreksiAwal = If(idStokAwal.HasValue, idStokAwal.Value, 0)
        _modePanel = ModePanel.Koreksi
        RenderPanelDetail()
    End Sub

    Private Sub BukaDialogRiwayat(idStokFilter As Integer?)
        Using dlg As New FormRiwayatStokLog(_daftarStok, _daftarLog, idStokFilter)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BukaDialogMasterBahan(itemEdit As StokModel.BarangStokItem)
        If itemEdit Is Nothing Then
            _modePanel = ModePanel.MasterBaru
        Else
            _idStokTerpilih = itemEdit.IdStok
            _modePanel = ModePanel.MasterEdit
        End If
        RenderPanelDetail()
    End Sub

    ' =====================================================================
    ' STYLING & CUSTOM PAINTING TABEL STOK
    ' =====================================================================
    Private Sub SetupTabelStok()
        colBahan.HeaderText = "Bahan"
        colLevelStok.HeaderText = "Level stok (garis = batas min.)"
        colSaldo.HeaderText = "Saldo"
        colMinStok.HeaderText = "Min."
        colStatus.HeaderText = "Status"
        colAksi.HeaderText = "Aksi"

        With dgvStok
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = TemaStok.GarisTabel
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToResizeRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .EnableHeadersVisualStyles = False

            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .ColumnHeadersHeight = 44
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None

            With .ColumnHeadersDefaultCellStyle
                .BackColor = Color.White
                .ForeColor = TemaStok.TeksSedang
                .SelectionBackColor = Color.White
                .SelectionForeColor = TemaStok.TeksSedang
                .Font = TemaStok.FontHeader
                .Padding = New Padding(6, 0, 6, 0)
            End With

            With .DefaultCellStyle
                .Font = TemaStok.FontIsi
                .ForeColor = TemaStok.TeksUtama
                .SelectionBackColor = TemaStok.AbuSoft
                .SelectionForeColor = TemaStok.TeksUtama
            End With
        End With

        colBahan.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        colLevelStok.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        colSaldo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        colMinStok.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        colAksi.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub dgvStok_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvStok.CellPainting
        If e.RowIndex < 0 Then Return
        Dim item As StokModel.BarangStokItem = TryCast(dgvStok.Rows(e.RowIndex).Tag, StokModel.BarangStokItem)
        If item Is Nothing Then Return

        Dim terpilih As Boolean = (item.IdStok = _idStokTerpilih)
        Dim bgRow As Color = If(terpilih, TemaStok.AbuSoft, Color.White)

        e.Graphics.FillRectangle(New SolidBrush(bgRow), e.CellBounds)
        Using penGaris As New Pen(TemaStok.GarisTabel, 1.0F)
            e.Graphics.DrawLine(penGaris, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1)
        End Using

        If e.ColumnIndex = colBahan.Index Then
            If terpilih Then
                Using penAksen As New Pen(TemaStok.BrandTeal, 3.0F)
                    penAksen.StartCap = LineCap.Round
                    penAksen.EndCap = LineCap.Round
                    e.Graphics.DrawLine(penAksen, e.CellBounds.Left + 8, e.CellBounds.Top + 12,
                                        e.CellBounds.Left + 8, e.CellBounds.Bottom - 12)
                End Using
            End If

            Dim rectTeks As New Rectangle(e.CellBounds.X + 18, e.CellBounds.Y, e.CellBounds.Width - 22, e.CellBounds.Height)
            TextRenderer.DrawText(e.Graphics, item.NamaBarang, TemaStok.FontIsiTebal, rectTeks, TemaStok.TeksUtama,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colLevelStok.Index Then
            GambarBarLevelStok(e.Graphics, e.CellBounds, item)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colSaldo.Index Then
            Dim teksSaldo As String = $"{FormatAngka(item.Qty)} "
            Dim teksSatuan As String = item.Satuan
            Dim rectAngka As New Rectangle(e.CellBounds.X, e.CellBounds.Y, e.CellBounds.Width - 6, e.CellBounds.Height)
            TextRenderer.DrawText(e.Graphics, $"{FormatAngka(item.Qty)} {item.Satuan}", TemaStok.FontIsiTebal, rectAngka, TemaStok.TeksUtama,
                                  TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colMinStok.Index Then
            Dim rectMin As New Rectangle(e.CellBounds.X, e.CellBounds.Y, e.CellBounds.Width - 6, e.CellBounds.Height)
            TextRenderer.DrawText(e.Graphics, Convert.ToString(e.Value), TemaStok.FontIsi, rectMin, TemaStok.TeksSedang,
                                  TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colStatus.Index Then
            GambarBadgeStatus(e.Graphics, e.CellBounds, item.IsMenipis)
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = colAksi.Index Then
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Dim lebarBtn As Integer = 94
            Dim tinggiBtn As Integer = 30
            Dim rectBtn As New Rectangle(
                e.CellBounds.Right - lebarBtn - 8,
                e.CellBounds.Y + (e.CellBounds.Height - tinggiBtn) \ 2,
                lebarBtn,
                tinggiBtn)

            Using pathBtn As GraphicsPath = UiHelper.BuatRoundedPath(rectBtn, 9)
                e.Graphics.FillPath(Brushes.White, pathBtn)
                e.Graphics.DrawPath(TemaStok.PenBorderAbu, pathBtn)
            End Using

            TextRenderer.DrawText(e.Graphics, "Tambah stok", TemaStok.FontAksi, rectBtn, TemaStok.TeksUtama,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            e.Handled = True
            Return
        End If
    End Sub

    Private Shared Sub GambarBarLevelStok(g As Graphics, cellBounds As Rectangle, item As StokModel.BarangStokItem)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim lebarBar As Integer = Math.Min(130, Math.Max(70, cellBounds.Width - 28))
        Dim tinggiBar As Integer = 6
        Dim xBar As Integer = cellBounds.X + 8
        Dim yBar As Integer = cellBounds.Y + (cellBounds.Height - tinggiBar) \ 2

        Dim rectTrack As New Rectangle(xBar, yBar, lebarBar, tinggiBar)
        Using pathTrack As GraphicsPath = UiHelper.BuatRoundedPath(rectTrack, 3)
            g.FillPath(TemaStok.BrushTrackBg, pathTrack)
        End Using

        ' Garis batas minimum berada di tengah (50% dari kapasitas skala = 2 * min_stok)
        Dim kapasitasSkala As Decimal = If(item.MinStok > 0D, item.MinStok * 2D, 1D)
        Dim rasio As Double = CDbl(item.Qty / kapasitasSkala)
        rasio = Math.Max(0.04, Math.Min(1.0, rasio))

        Dim lebarIsi As Integer = CInt(Math.Round(lebarBar * rasio))
        If lebarIsi > 0 Then
            Dim rectIsi As New Rectangle(xBar, yBar, Math.Max(6, lebarIsi), tinggiBar)
            Dim brushIsi As Brush = If(item.IsMenipis, TemaStok.BrushKuningBar, TemaStok.BrushTealBar)
            Using pathIsi As GraphicsPath = UiHelper.BuatRoundedPath(rectIsi, 3)
                g.FillPath(brushIsi, pathIsi)
            End Using
        End If

        ' Garis vertikal penanda batas minimum di posisi 50%
        Dim xMin As Integer = xBar + (lebarBar \ 2)
        g.FillRectangle(TemaStok.BrushGarisMin, xMin - 1, yBar - 4, 2, tinggiBar + 8)
    End Sub

    Private Shared Sub GambarBadgeStatus(g As Graphics, cellBounds As Rectangle, isMenipis As Boolean)
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim teks As String = If(isMenipis, "⚠ Menipis", "✓ Aman")
        Dim bgBrush As Brush = If(isMenipis, TemaStok.BrushKuningBg, TemaStok.BrushHijauBg)
        Dim fgColor As Color = If(isMenipis, TemaStok.KuningTeks, TemaStok.HijauTeks)

        Dim lebarBadge As Integer = 84
        Dim tinggiBadge As Integer = 24
        Dim rectBadge As New Rectangle(
            cellBounds.X + (cellBounds.Width - lebarBadge) \ 2,
            cellBounds.Y + (cellBounds.Height - tinggiBadge) \ 2,
            lebarBadge,
            tinggiBadge)

        Using pathBadge As GraphicsPath = UiHelper.BuatRoundedPath(rectBadge, 12)
            g.FillPath(bgBrush, pathBadge)
        End Using

        TextRenderer.DrawText(g, teks, TemaStok.FontBadge, rectBadge, fgColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Shared Function FormatAngka(nilai As Decimal) As String
        Return nilai.ToString("0.###", CultureID)
    End Function

    Private Shared Function FormatRupiah(nilai As Decimal) As String
        Return "Rp " & Math.Round(nilai).ToString("N0", CultureID)
    End Function

    Private Shared Function Kapitalisasi(teks As String) As String
        If String.IsNullOrWhiteSpace(teks) Then Return ""
        Return Char.ToUpper(teks(0), CultureID) & teks.Substring(1).ToLowerInvariant()
    End Function
    ' =====================================================================
    ' FORM INLINE DI PANEL DETAIL
    ' =====================================================================
    Private Function TambahTombolKembali() As Integer
        Dim btn As New Button() With {
            .Text = "←  Kembali",
            .Font = TemaStok.FontAksi,
            .ForeColor = TemaStok.TeksSedang,
            .BackColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Size = New Size(100, 30),
            .Location = New Point(0, 0),
            .Cursor = Cursors.Hand
        }
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = TemaStok.AbuSoft
        UiHelper.TerapkanTombolBulat(btn, RADIUS_TOMBOL, TemaStok.BorderAbu)
        AddHandler btn.Click,
            Sub()
                _modePanel = ModePanel.Detail
                RenderPanelDetail()
            End Sub
        pnlDetailKonten.Controls.Add(btn)
        Return 44
    End Function

    Private Function BuatLabelField(teks As String, y As Integer) As Label
        Dim lbl As New Label() With {
            .Text = teks,
            .Font = TemaStok.FontPanelKecilTebal,
            .ForeColor = TemaStok.TeksSedang,
            .Location = New Point(0, y),
            .AutoSize = True
        }
        pnlDetailKonten.Controls.Add(lbl)
        Return lbl
    End Function

    Private Function BuatInput(y As Integer, w As Integer, Optional teks As String = "") As TextBox
        Dim t As New TextBox() With {
            .Font = New Font("Segoe UI", 10.0F),
            .ForeColor = TemaStok.TeksUtama,
            .BorderStyle = BorderStyle.FixedSingle,
            .Location = New Point(0, y),
            .Width = w,
            .Text = teks
        }
        pnlDetailKonten.Controls.Add(t)
        Return t
    End Function

    Private Function BuatCombo(y As Integer, w As Integer, style As ComboBoxStyle) As ComboBox
        Dim c As New ComboBox() With {
            .Font = New Font("Segoe UI", 10.0F),
            .ForeColor = TemaStok.TeksUtama,
            .DropDownStyle = style,
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(0, y),
            .Width = w
        }
        pnlDetailKonten.Controls.Add(c)
        Return c
    End Function

    Private Function BuatTombolSimpan(teks As String, y As Integer, w As Integer) As Button
        Dim b As New Button() With {
            .Text = teks,
            .Font = TemaStok.FontAksi,
            .BackColor = Color.FromArgb(142, 68, 173),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Size = New Size(w, 38),
            .Location = New Point(0, y),
            .Cursor = Cursors.Hand
        }
        b.FlatAppearance.BorderSize = 0
        UiHelper.TerapkanTombolBulat(b, RADIUS_TOMBOL)
        pnlDetailKonten.Controls.Add(b)
        Return b
    End Function

    ' Terima "8,5" maupun "8.5"
    Private Shared Function ParseDesimal(teks As String, ByRef hasil As Decimal) As Boolean
        Dim bersih As String = If(teks, "").Trim().Replace(".", ",")
        Return Decimal.TryParse(bersih, NumberStyles.Number, CultureID, hasil)
    End Function

    ' ---------------------------------------------------------------------
    ' FORM KOREKSI STOK
    ' ---------------------------------------------------------------------
    Private Sub RenderFormKoreksi()
        pnlDetailKonten.Controls.Clear()

        Dim w As Integer = Math.Max(220, pnlDetailKonten.ClientSize.Width - pnlDetailKonten.Padding.Horizontal)
        Dim y As Integer = TambahTombolKembali()
        y += 4

        ' Header kecil di panel detail
        pnlDetailKonten.Controls.Add(New Label() With {
        .Text = "KOREKSI STOK",
        .Font = New Font("Segoe UI", 7.5F, FontStyle.Bold),
        .ForeColor = TemaStok.TeksRedup,
        .Location = New Point(0, y),
        .AutoSize = True
    })
        y += 16

        pnlDetailKonten.Controls.Add(New Label() With {
        .Text = "Sesuaikan saldo sistem dengan hasil hitung fisik.",
        .Font = New Font("Segoe UI", 8.25F),
        .ForeColor = TemaStok.TeksSedang,
        .Location = New Point(0, y),
        .Size = New Size(w, 18)
    })
        y += 24

        ' Garis pemisah tipis
        pnlDetailKonten.Controls.Add(New Panel() With {
        .BackColor = Color.FromArgb(241, 245, 249),
        .Location = New Point(0, y),
        .Size = New Size(w, 1)
    })
        y += 12

        ' 1. Pilih Bahan
        BuatLabelField("Bahan", y)
        y += 18
        Dim cmbBahan = BuatCombo(y, w, ComboBoxStyle.DropDownList)
        cmbBahan.DisplayMember = "NamaBarang"
        cmbBahan.ValueMember = "IdStok"
        cmbBahan.DataSource = _daftarStok.ToList()

        Dim idAwal As Integer = If(_idKoreksiAwal > 0, _idKoreksiAwal, _idStokTerpilih)
        If _daftarStok.Any(Function(s) s.IdStok = idAwal) Then
            cmbBahan.SelectedValue = idAwal
        End If
        y += 34

        ' 2. Kartu Ringkasan: Saldo Sistem & Selisih Penyesuaian
        Dim pnlInfo As New Panel() With {
        .Location = New Point(0, y),
        .Size = New Size(w, 54),
        .BackColor = Color.FromArgb(248, 250, 252)
    }
        AddHandler pnlInfo.Paint,
        Sub(s, ev)
            Dim g = ev.Graphics
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using path = UiHelper.BuatRoundedPath(New Rectangle(0, 0, pnlInfo.Width - 1, pnlInfo.Height - 1), 8),
                  pen = New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                g.FillPath(Brushes.White, path)
                Using bg = New SolidBrush(Color.FromArgb(248, 250, 252))
                    g.FillPath(bg, path)
                End Using
                g.DrawPath(pen, path)
            End Using
            Dim midX As Integer = pnlInfo.Width \ 2
            Using garisTengah = New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                g.DrawLine(garisTengah, midX, 10, midX, pnlInfo.Height - 10)
            End Using
        End Sub

        Dim halfW As Integer = w \ 2
        Dim lblJdlSistem As New Label() With {
        .Text = "Saldo sistem",
        .Font = New Font("Segoe UI", 7.5F),
        .ForeColor = TemaStok.TeksSedang,
        .BackColor = Color.Transparent,
        .Location = New Point(10, 8),
        .Size = New Size(halfW - 14, 14)
    }
        Dim lblSistem As New Label() With {
        .Text = "-",
        .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
        .ForeColor = TemaStok.TeksUtama,
        .BackColor = Color.Transparent,
        .Location = New Point(10, 24),
        .Size = New Size(halfW - 14, 22)
    }

        Dim lblJdlSelisih As New Label() With {
        .Text = "Selisih",
        .Font = New Font("Segoe UI", 7.5F),
        .ForeColor = TemaStok.TeksSedang,
        .BackColor = Color.Transparent,
        .Location = New Point(halfW + 10, 8),
        .Size = New Size(halfW - 16, 14)
    }
        Dim lblSelisih As New Label() With {
        .Text = "0 (Sesuai)",
        .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
        .ForeColor = TemaStok.TeksRedup,
        .BackColor = Color.Transparent,
        .Location = New Point(halfW + 10, 25),
        .Size = New Size(halfW - 16, 20)
    }

        pnlInfo.Controls.AddRange({lblJdlSistem, lblSistem, lblJdlSelisih, lblSelisih})
        pnlDetailKonten.Controls.Add(pnlInfo)
        y += 64

        ' 3. Saldo Fisik + Satuan Menyatu
        BuatLabelField("Saldo fisik (hasil hitung)", y)
        y += 18

        Dim satuanW As Integer = 48
        Dim pnlFisikBox As New Panel() With {
        .Location = New Point(0, y),
        .Size = New Size(w, 28),
        .BackColor = Color.White
    }
        AddHandler pnlFisikBox.Paint,
        Sub(s, ev)
            Dim g = ev.Graphics
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using path = UiHelper.BuatRoundedPath(New Rectangle(0, 0, pnlFisikBox.Width - 1, pnlFisikBox.Height - 1), 7),
                  pen = New Pen(Color.FromArgb(203, 213, 225), 1.0F)
                g.FillPath(Brushes.White, path)
                g.DrawPath(pen, path)
            End Using
            Dim splitX As Integer = pnlFisikBox.Width - satuanW
            Using penSplit = New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                g.DrawLine(penSplit, splitX, 5, splitX, pnlFisikBox.Height - 5)
            End Using
        End Sub

        Dim txtFisik As New TextBox() With {
        .BorderStyle = BorderStyle.None,
        .Font = New Font("Segoe UI", 9.0F),
        .ForeColor = TemaStok.TeksUtama,
        .Location = New Point(8, 6),
        .Size = New Size(Math.Max(60, w - satuanW - 14), 16),
        .TextAlign = HorizontalAlignment.Right
    }
        Dim lblSatuanFisik As New Label() With {
        .Text = "",
        .Font = New Font("Segoe UI", 8.0F),
        .ForeColor = TemaStok.TeksSedang,
        .BackColor = Color.Transparent,
        .Location = New Point(w - satuanW + 2, 2),
        .Size = New Size(satuanW - 4, 24),
        .TextAlign = ContentAlignment.MiddleCenter
    }

        pnlFisikBox.Controls.AddRange({txtFisik, lblSatuanFisik})
        pnlDetailKonten.Controls.Add(pnlFisikBox)
        y += 38

        ' 4. Alasan
        BuatLabelField("Alasan", y)
        y += 18
        Dim cmbAlasan = BuatCombo(y, w, ComboBoxStyle.DropDownList)
        cmbAlasan.Items.AddRange({"Stok opname", "Tumpah / rusak", "Hilang", "Salah catat", "Lainnya"})
        cmbAlasan.SelectedIndex = 0
        y += 34

        ' 5. Catatan (opsional)
        BuatLabelField("Catatan (opsional)", y)
        y += 18
        Dim txtCatatan = BuatInput(y, w)
        y += 40

        ' 6. Tombol Simpan Koreksi
        Dim btnSimpan = BuatTombolSimpan("Simpan koreksi", y, w)

        ' Sinkronisasi saldo awal saat bahan dipilih
        Dim isSinkron As Boolean = False
        Dim muatSaldoBahan As Action =
        Sub()
            Dim it = TryCast(cmbBahan.SelectedItem, StokModel.BarangStokItem)
            If it Is Nothing Then Return
            lblSistem.Text = $"{FormatAngka(it.Qty)} {it.Satuan}"
            lblSatuanFisik.Text = it.Satuan
            isSinkron = True
            txtFisik.Text = FormatAngka(it.Qty)
            isSinkron = False
        End Sub

        Dim hitungSelisih As Action =
        Sub()
            Dim it = TryCast(cmbBahan.SelectedItem, StokModel.BarangStokItem)
            If it Is Nothing Then Return
            Dim fisik As Decimal
            If ParseDesimal(txtFisik.Text, fisik) AndAlso fisik >= 0D Then
                Dim d As Decimal = fisik - it.Qty
                If Math.Abs(d) < 0.0001D Then
                    lblSelisih.Text = "0 (Sesuai)"
                    lblSelisih.ForeColor = TemaStok.TeksRedup
                ElseIf d > 0D Then
                    lblSelisih.Text = $"+{FormatAngka(d)} {it.Satuan}"
                    lblSelisih.ForeColor = TemaStok.HijauTeks
                Else
                    lblSelisih.Text = $"{FormatAngka(d)} {it.Satuan}"
                    lblSelisih.ForeColor = TemaStok.KuningTeks
                End If
            Else
                lblSelisih.Text = "Tidak valid"
                lblSelisih.ForeColor = TemaStok.KuningTeks
            End If
        End Sub

        AddHandler cmbBahan.SelectedIndexChanged,
        Sub()
            muatSaldoBahan()
            hitungSelisih()
        End Sub

        AddHandler txtFisik.TextChanged,
        Sub()
            If isSinkron Then Return
            hitungSelisih()
        End Sub

        muatSaldoBahan()
        hitungSelisih()

        AddHandler btnSimpan.Click,
        Sub()
            Dim it = TryCast(cmbBahan.SelectedItem, StokModel.BarangStokItem)
            If it Is Nothing Then Return

            Dim fisik As Decimal
            If Not ParseDesimal(txtFisik.Text, fisik) OrElse fisik < 0D Then
                MessageBox.Show("Isi saldo fisik dengan angka yang valid (0 atau lebih).", "Koreksi Stok",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtFisik.Focus()
                Return
            End If

            If Math.Abs(fisik - it.Qty) < 0.0001D Then
                MessageBox.Show("Saldo fisik sama dengan saldo sistem, tidak ada perubahan disimpan.", "Koreksi Stok",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim ket As String = cmbAlasan.Text
            If Not String.IsNullOrWhiteSpace(txtCatatan.Text) Then
                ket &= " - " & txtCatatan.Text.Trim()
            End If

            Try
                btnSimpan.Enabled = False
                Dim sukses As Boolean = StokDAO.KoreksiSaldoStok(it.IdStok, fisik, ket, _idUserAktif)
                If sukses Then
                    _idStokTerpilih = it.IdStok
                    _modePanel = ModePanel.Detail
                    MuatSemuaData(it.IdStok)
                End If
            Catch ex As Exception
                MessageBox.Show($"Gagal menyimpan koreksi: {ex.Message}", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                btnSimpan.Enabled = True
            End Try
        End Sub
    End Sub

    ' ---------------------------------------------------------------------
    ' FORM MASTER BAHAN (BARU / EDIT)
    ' ---------------------------------------------------------------------
    Private Sub RenderFormMaster(itemEdit As StokModel.BarangStokItem)
        pnlDetailKonten.Controls.Clear()

        Dim modeEdit As Boolean = (itemEdit IsNot Nothing)
        Dim w As Integer = Math.Max(220, pnlDetailKonten.ClientSize.Width - pnlDetailKonten.Padding.Horizontal)
        Dim y As Integer = TambahTombolKembali()
        y += 4

        ' Header ringkas di panel detail
        pnlDetailKonten.Controls.Add(New Label() With {
            .Text = If(modeEdit, "EDIT MASTER BAHAN", "BAHAN BARU"),
            .Font = New Font("Segoe UI", 7.5F, FontStyle.Bold),
            .ForeColor = TemaStok.TeksRedup,
            .Location = New Point(0, y),
            .AutoSize = True
        })
        y += 16

        pnlDetailKonten.Controls.Add(New Label() With {
            .Text = If(modeEdit, "Ubah data dasar bahan. Saldo diubah lewat Koreksi.",
                       "Daftarkan bahan baru ke master stok."),
            .Font = New Font("Segoe UI", 8.25F),
            .ForeColor = TemaStok.TeksSedang,
            .Location = New Point(0, y),
            .Size = New Size(w, 18)
        })
        y += 24

        ' Garis pemisah halus
        pnlDetailKonten.Controls.Add(New Panel() With {
            .BackColor = Color.FromArgb(241, 245, 249),
            .Location = New Point(0, y),
            .Size = New Size(w, 1)
        })
        y += 12

        ' 1. Nama bahan
        BuatLabelField("Nama bahan", y)
        y += 18
        Dim txtNama = BuatInput(y, w, If(modeEdit, itemEdit.NamaBarang, ""))
        y += 34

        ' 2. Satuan
        BuatLabelField("Satuan", y)
        y += 18
        Dim cmbSatuan = BuatCombo(y, w, ComboBoxStyle.DropDown)
        cmbSatuan.Items.AddRange({"liter", "ml", "kg", "gram", "pcs", "pak", "botol"})
        cmbSatuan.Text = If(modeEdit, itemEdit.Satuan, "liter")
        y += 34

        ' Helper pembuat input angka dengan badge satuan di kanan
        Dim satuanW As Integer = 48
        Dim buatInputBersatuan =
            Function(posY As Integer, nilaiAwal As String, ByRef outBox As TextBox, ByRef outSatuan As Label) As Panel
                Dim wrap As New Panel() With {
                    .Location = New Point(0, posY),
                    .Size = New Size(w, 28),
                    .BackColor = Color.White
                }
                AddHandler wrap.Paint,
                    Sub(s, ev)
                        Dim g = ev.Graphics
                        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                        Using path = UiHelper.BuatRoundedPath(New Rectangle(0, 0, wrap.Width - 1, wrap.Height - 1), 7),
                              pen = New Pen(Color.FromArgb(203, 213, 225), 1.0F)
                            g.FillPath(Brushes.White, path)
                            g.DrawPath(pen, path)
                        End Using
                        Dim splitX As Integer = wrap.Width - satuanW
                        Using penSplit = New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                            g.DrawLine(penSplit, splitX, 5, splitX, wrap.Height - 5)
                        End Using
                    End Sub

                outBox = New TextBox() With {
                    .BorderStyle = BorderStyle.None,
                    .Font = New Font("Segoe UI", 9.0F),
                    .ForeColor = TemaStok.TeksUtama,
                    .Location = New Point(8, 6),
                    .Size = New Size(Math.Max(60, w - satuanW - 14), 16),
                    .Text = nilaiAwal,
                    .TextAlign = HorizontalAlignment.Right
                }
                outSatuan = New Label() With {
                    .Text = If(String.IsNullOrWhiteSpace(cmbSatuan.Text), "liter", cmbSatuan.Text.Trim()),
                    .Font = New Font("Segoe UI", 8.0F),
                    .ForeColor = TemaStok.TeksSedang,
                    .BackColor = Color.Transparent,
                    .Location = New Point(w - satuanW + 2, 2),
                    .Size = New Size(satuanW - 4, 24),
                    .TextAlign = ContentAlignment.MiddleCenter
                }

                wrap.Controls.AddRange({outBox, outSatuan})
                Return wrap
            End Function

        ' 3. Batas minimum stok
        BuatLabelField("Batas minimum stok", y)
        y += 18
        Dim txtMin As TextBox = Nothing
        Dim lblSatMin As Label = Nothing
        pnlDetailKonten.Controls.Add(buatInputBersatuan(y, If(modeEdit, FormatAngka(itemEdit.MinStok), "0"), txtMin, lblSatMin))
        y += 36

        ' 4. Saldo awal (hanya saat tambah bahan baru)
        Dim txtAwal As TextBox = Nothing
        Dim lblSatAwal As Label = Nothing
        If Not modeEdit Then
            BuatLabelField("Saldo awal", y)
            y += 18
            pnlDetailKonten.Controls.Add(buatInputBersatuan(y, "0", txtAwal, lblSatAwal))
            y += 36
        End If

        ' Sinkronkan label satuan saat satuan diubah
        AddHandler cmbSatuan.TextChanged,
            Sub()
                Dim s As String = If(String.IsNullOrWhiteSpace(cmbSatuan.Text), "-", cmbSatuan.Text.Trim())
                If lblSatMin IsNot Nothing Then lblSatMin.Text = s
                If lblSatAwal IsNot Nothing Then lblSatAwal.Text = s
            End Sub

        y += 6
        Dim btnSimpan = BuatTombolSimpan(If(modeEdit, "Simpan perubahan", "Simpan bahan"), y, w)

        AddHandler btnSimpan.Click,
            Sub()
                Dim nama As String = txtNama.Text.Trim()
                Dim satuan As String = cmbSatuan.Text.Trim()
                Dim minStok As Decimal
                Dim saldoAwal As Decimal = 0D

                If String.IsNullOrWhiteSpace(nama) OrElse String.IsNullOrWhiteSpace(satuan) Then
                    MessageBox.Show("Nama bahan dan satuan wajib diisi.", "Master Bahan",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                    txtNama.Focus()
                    Return
                End If

                If Not ParseDesimal(txtMin.Text, minStok) OrElse minStok < 0D Then
                    MessageBox.Show("Batas minimum harus berupa angka (0 atau lebih).", "Master Bahan",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                    txtMin.Focus()
                    Return
                End If

                If txtAwal IsNot Nothing Then
                    If Not ParseDesimal(txtAwal.Text, saldoAwal) OrElse saldoAwal < 0D Then
                        MessageBox.Show("Saldo awal harus berupa angka (0 atau lebih).", "Master Bahan",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtAwal.Focus()
                        Return
                    End If
                End If

                Try
                    btnSimpan.Enabled = False
                    Dim idEdit As Integer? = If(modeEdit, CType(itemEdit.IdStok, Integer?), Nothing)
                    Dim idHasil As Integer = StokDAO.SimpanMasterBahan(
                        nama,
                        satuan,
                        minStok,
                        saldoAwal,
                        _idUserAktif,
                        idEdit
                    )

                    If idHasil <= 0 Then
                        MessageBox.Show("Data bahan tidak tersimpan.", "Master Bahan",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    _idStokTerpilih = idHasil
                    _modePanel = ModePanel.Detail
                    MuatSemuaData(idHasil)
                Catch ex As Exception
                    MessageBox.Show($"Gagal menyimpan bahan: {ex.Message}", "Database Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Finally
                    btnSimpan.Enabled = True
                End Try
            End Sub
    End Sub

End Class