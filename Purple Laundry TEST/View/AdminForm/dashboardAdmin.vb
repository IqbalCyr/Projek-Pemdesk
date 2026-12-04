Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Text.RegularExpressions

Public Class DashboardAdmin

    ' =========================================================================
    ' 0. KONSTANTA, TEMA, DAN STATE
    ' =========================================================================
    Private Const PERIODE_7_HARI As String = "7HARI"
    Private Const PERIODE_30_HARI As String = "30HARI"
    Private Const PERIODE_BULAN As String = "BULAN"

    Private Const RADIUS_TOMBOL As Integer = 10
    Private Const RADIUS_KARTU As Integer = 14
    Private Const RADIUS_BATANG As Integer = 5
    Private Const RADIUS_PROGRESS As Integer = 4

    ' Grafik batang
    Private Const CHART_MARGIN_KIRI As Integer = 52
    Private Const CHART_MARGIN_KANAN As Integer = 16
    Private Const CHART_MARGIN_ATAS As Integer = 16
    Private Const CHART_MARGIN_BAWAH As Integer = 32
    Private Const CHART_JUMLAH_GARIS As Integer = 4
    Private Const CHART_NILAI_MAKS_DEFAULT As Integer = 1000
    Private Const CHART_PEMBULATAN As Integer = 500
    Private Const CHART_JARAK_BATANG As Integer = 3
    Private Const CHART_BATAS_LABEL_LEBAR As Integer = 5
    Private Const CHART_BATANG_LEBAR As Integer = 26
    Private Const CHART_BATANG_RAMPING As Integer = 18

    ' Progress bar status & badge tabel
    Private Const PROGRESS_LEBAR_MIN As Integer = 12
    Private Const KOLOM_STATUS As Integer = 5
    Private Const BADGE_LEBAR As Integer = 96
    Private Const BADGE_TINGGI As Integer = 24

    ' Legenda berbentuk titik berwarna
    Private Const LEGEND_DIAMETER_DOT As Integer = 8
    Private Const LEGEND_JARAK_DOT_TEKS As Single = 6.0F
    Private Const LEGEND_JARAK_ANTAR_ITEM As Single = 14.0F
    Private Const LEGEND_PADDING_KANAN As Integer = 12
    Private Const LEGEND_TINGGI_MIN As Integer = 22

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")
    Private Shared ReadOnly PolaJudulGrafik As New Regex("\b(dan|vs)\b", RegexOptions.IgnoreCase)

    Private NotInheritable Class Tema
        Public Shared ReadOnly Ungu As Color = Color.FromArgb(108, 60, 233)
        Public Shared ReadOnly UnguMuda As Color = Color.FromArgb(237, 233, 254)
        Public Shared ReadOnly UnguSangatMuda As Color = Color.FromArgb(245, 243, 255)
        Public Shared ReadOnly Kuning As Color = Color.FromArgb(245, 166, 35)
        Public Shared ReadOnly Hijau As Color = Color.FromArgb(16, 185, 129)
        Public Shared ReadOnly Biru As Color = Color.FromArgb(59, 130, 246)

        Public Shared ReadOnly BorderAbu As Color = Color.FromArgb(222, 225, 234)
        Public Shared ReadOnly GarisGrid As Color = Color.FromArgb(238, 240, 245)
        Public Shared ReadOnly GarisTabel As Color = Color.FromArgb(240, 242, 246)
        Public Shared ReadOnly TrackProgress As Color = Color.FromArgb(228, 230, 238)

        Public Shared ReadOnly TeksUtama As Color = Color.FromArgb(45, 50, 65)
        Public Shared ReadOnly TeksFilter As Color = Color.FromArgb(70, 75, 90)
        Public Shared ReadOnly TeksLegend As Color = Color.FromArgb(100, 105, 120)
        Public Shared ReadOnly TeksHari As Color = Color.FromArgb(110, 115, 130)
        Public Shared ReadOnly TeksRedup As Color = Color.FromArgb(140, 145, 160)

        Public Shared ReadOnly BrushUngu As New SolidBrush(Ungu)
        Public Shared ReadOnly BrushUnguMuda As New SolidBrush(UnguMuda)
        Public Shared ReadOnly BrushKuning As New SolidBrush(Kuning)
        Public Shared ReadOnly BrushHijau As New SolidBrush(Hijau)
        Public Shared ReadOnly BrushBiru As New SolidBrush(Biru)
        Public Shared ReadOnly BrushTrack As New SolidBrush(TrackProgress)
        Public Shared ReadOnly BrushTeksLegend As New SolidBrush(TeksLegend)
        Public Shared ReadOnly BrushTeksHari As New SolidBrush(TeksHari)
        Public Shared ReadOnly BrushTeksRedup As New SolidBrush(TeksRedup)

        Public Shared ReadOnly PenGrid As New Pen(GarisGrid, 1)

        Public Shared ReadOnly FontKecil As Font = Segoe(8.0F)
        Public Shared ReadOnly FontBadge As Font = Segoe(8.0F, FontStyle.Bold)
        Public Shared ReadOnly FontSedang As Font = Segoe(8.5F)
        Public Shared ReadOnly FontSedangTebal As Font = Segoe(8.5F, FontStyle.Bold)
        Public Shared ReadOnly FontTabel As Font = Segoe(9.0F)

        Private Shared Function Segoe(ukuran As Single, Optional gaya As FontStyle = FontStyle.Regular) As Font
            Return New Font("Segoe UI", ukuran, gaya)
        End Function
    End Class

    Private Structure ItemLegend
        Public ReadOnly Teks As String
        Public ReadOnly Kuas As Brush

        Public Sub New(teksItem As String, kuasItem As Brush)
            Teks = teksItem
            Kuas = kuasItem
        End Sub
    End Structure

    Private Shared ReadOnly DaftarLegend As ItemLegend() = {
        New ItemLegend("Pemasukan", Tema.BrushUngu),
        New ItemLegend("Pengeluaran", Tema.BrushKuning),
        New ItemLegend("Laba bersih", Tema.BrushHijau),
        New ItemLegend("Total pesanan", Tema.BrushBiru)
    }

    Private NotInheritable Class SlotStok
        Private ReadOnly _nama As Label
        Private ReadOnly _nilai As Label
        Private ReadOnly _bar As ProgressBar

        Public Sub New(nama As Label, nilai As Label, bar As ProgressBar)
            _nama = nama
            _nilai = nilai
            _bar = bar
        End Sub

        Public Sub Tampilkan(item As StokMenipisModel)
            _nama.Text = item.NamaBahan
            _nilai.Text = $"{item.StokSekarang:0.##} dari {item.StokMaksimal:0.##} {item.Satuan}"
            _bar.Value = Math.Max(_bar.Minimum, Math.Min(_bar.Maximum, item.PersentaseSisa))
            AturVisible(True)
        End Sub

        Public Sub Sembunyikan()
            AturVisible(False)
        End Sub

        Private Sub AturVisible(tampil As Boolean)
            _nama.Visible = tampil
            _nilai.Visible = tampil
            _bar.Visible = tampil
        End Sub
    End Class

    Private _hariLabels As String() = Array.Empty(Of String)()
    Private _dataPemasukan As Integer() = Array.Empty(Of Integer)()
    Private _dataPengeluaran As Integer() = Array.Empty(Of Integer)()
    Private _nilaiMaksChart As Integer = CHART_NILAI_MAKS_DEFAULT
    Private _jumlahProses As Integer
    Private _jumlahDiambil As Integer

    Private _periodePerTombol As Dictionary(Of Button, String)
    Private _slotStok As SlotStok()

    ' =========================================================================
    ' 1. LOAD & INISIALISASI
    ' =========================================================================
    Private Sub DashboardAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSubJudulDash99.Text = "Selamat datang, " & KasirAktif.Namalengkap

        _periodePerTombol = New Dictionary(Of Button, String) From {
            {btnFilter7Hari99, PERIODE_7_HARI},
            {btnFilter30Hari99, PERIODE_30_HARI},
            {btnFilterBulan99, PERIODE_BULAN}
        }
        _slotStok = {
            New SlotStok(lblNamaStok199, lblValStok199, pbStok199),
            New SlotStok(lblNamaStok299, lblValStok299, pbStok299),
            New SlotStok(lblNamaStok399, lblValStok399, pbStok399)
        }

        InisialisasiTombolBulat()
        SetupTabelPesananTerdekat()
        TerapkanLegendRekursif(Me)

        MuatTabelPesananTerdekat()
        MuatStokMenipis()
        PilihPeriode(btnFilter7Hari99)
    End Sub

    Private Sub InisialisasiTombolBulat()
        Dim tombolOutline As Button() = {
            btnFilter7Hari99, btnFilter30Hari99, btnFilterBulan99, btnLihatSemuaTrx99
        }
        For Each btn As Button In tombolOutline
            UiHelper.TerapkanTombolBulat(btn, RADIUS_TOMBOL, Tema.BorderAbu)
        Next

        UiHelper.TerapkanTombolBulat(btnTambahStokDash99, RADIUS_TOMBOL)
        UiHelper.TerapkanLabelBulat(lblBadgeStokCount99, RADIUS_TOMBOL)
    End Sub

    ' =========================================================================
    ' 2. FILTER PERIODE (7 HARI / 30 HARI / BULAN INI)
    ' =========================================================================
    Private Sub FilterPeriode_Click(sender As Object, e As EventArgs) _
        Handles btnFilter7Hari99.Click, btnFilter30Hari99.Click, btnFilterBulan99.Click

        PilihPeriode(DirectCast(sender, Button))
    End Sub

    Private Sub PilihPeriode(tombolAktif As Button)
        For Each btn As Button In _periodePerTombol.Keys
            TerapkanGayaFilter(btn, btn Is tombolAktif)
        Next
        MuatDataPeriode(_periodePerTombol(tombolAktif))
    End Sub

    Private Shared Sub TerapkanGayaFilter(btn As Button, aktif As Boolean)
        btn.BackColor = If(aktif, Tema.Ungu, Color.White)
        btn.ForeColor = If(aktif, Color.White, Tema.TeksFilter)
        btn.Font = If(aktif, Tema.FontSedangTebal, Tema.FontSedang)
        btn.Invalidate()
    End Sub

    ' =========================================================================
    ' 3. PEMUATAN DATA DARI DAO & MODEL
    ' =========================================================================
    Private Sub MuatDataPeriode(periode As String)
        Try
            Dim data As DashboardPeriodeModel = DashboardDAO.AmbilDataPeriode(periode)

            PerbaruiStateGrafik(data)
            PerbaruiTampilanKpi(data)

            picChartCanvas99.Invalidate()
            pnlProgressStatus99.Invalidate()

        Catch ex As Exception
            TampilkanErrorDb("statistik dashboard", ex)
        End Try
    End Sub

    Private Sub PerbaruiStateGrafik(data As DashboardPeriodeModel)
        _hariLabels = If(data.LabelSumbuX, Array.Empty(Of String)())
        _dataPemasukan = If(data.DataPemasukanRibu, Array.Empty(Of Integer)())
        _dataPengeluaran = If(data.DataPengeluaranRibu, Array.Empty(Of Integer)())
        _jumlahProses = data.JumlahDalamProses
        _jumlahDiambil = data.JumlahDiambil
        _nilaiMaksChart = HitungNilaiMaksChart(_dataPemasukan, _dataPengeluaran)
    End Sub

    Private Sub PerbaruiTampilanKpi(data As DashboardPeriodeModel)
        lblSubChart99.Text = data.SubJudulGrafik

        lblValPemasukan99.Text = Rupiah(data.TotalPemasukan)
        lblValPengeluaran99.Text = Rupiah(data.TotalPengeluaran)
        lblValLaba99.Text = Rupiah(data.LabaBersih)
        lblValPesanan99.Text = data.TotalPesanan.ToString()
        lblKetPesanan99.Text = $"Dari {data.TotalPelangganUnik} pelanggan"
        lblKetPelanggan7H99.Text = data.KeteranganPelanggan

        lblValProses99.Text = _jumlahProses.ToString()
        lblValDiambil99.Text = _jumlahDiambil.ToString()
    End Sub

    Private Shared Function HitungNilaiMaksChart(pemasukan As Integer(), pengeluaran As Integer()) As Integer
        Dim maksData As Integer = pemasukan.Concat(pengeluaran).DefaultIfEmpty(0).Max()
        If maksData <= 0 Then Return CHART_NILAI_MAKS_DEFAULT

        Return CInt(Math.Ceiling(CDbl(maksData) / CHART_PEMBULATAN) * CHART_PEMBULATAN)
    End Function

    Private Sub MuatTabelPesananTerdekat()
        Try
            Dim daftarPesanan As List(Of PesananTerdekatModel) = DashboardDAO.AmbilPesananTerdekat()
            Dim hariIni As DateTime = DateTime.Today

            dgvPesananTerdekat99.Rows.Clear()
            For Each item As PesananTerdekatModel In daftarPesanan
                dgvPesananTerdekat99.Rows.Add(
                    item.KodeTransaksi,
                    item.NamaPelanggan,
                    item.RingkasanLayanan,
                    FormatEstimasi(item.EstimasiSelesai, hariIni),
                    Rupiah(item.TotalHarga),
                    item.Status
                )
            Next
            dgvPesananTerdekat99.ClearSelection()

        Catch ex As Exception
            TampilkanErrorDb("pesanan terdekat", ex)
        End Try
    End Sub

    Private Sub MuatStokMenipis()
        Try
            Dim daftarStok As List(Of StokMenipisModel) = DashboardDAO.AmbilStokMenipis()

            lblBadgeStokCount99.Text = $"{daftarStok.Count} item"
            lblBadgeStokCount99.Invalidate()

            For i As Integer = 0 To _slotStok.Length - 1
                If i < daftarStok.Count Then
                    _slotStok(i).Tampilkan(daftarStok(i))
                Else
                    _slotStok(i).Sembunyikan()
                End If
            Next

        Catch ex As Exception
            TampilkanErrorDb("peringatan stok", ex)
        End Try
    End Sub

    ' =========================================================================
    ' 4. HELPER FORMAT & PESAN ERROR
    ' =========================================================================
    Private Shared Function Rupiah(nilai As Decimal) As String
        Return "Rp " & nilai.ToString("N0", CultureID)
    End Function

    Private Shared Function FormatEstimasi(waktu As DateTime, hariIni As DateTime) As String
        If waktu.Date = hariIni Then Return $"Hari ini, {waktu:HH.mm}"
        If waktu.Date = hariIni.AddDays(1) Then Return $"Besok, {waktu:HH.mm}"

        Return waktu.ToString("dd MMM, HH.mm", CultureID)
    End Function

    Private Shared Sub TampilkanErrorDb(konteks As String, ex As Exception)
        MessageBox.Show($"Gagal memuat {konteks}: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ' =========================================================================
    ' 5. CUSTOM PAINTING (KARTU PUTIH, GRAFIK BATANG, PROGRESS BAR)
    ' =========================================================================
    Private Sub KartuPutih_Paint(sender As Object, e As PaintEventArgs) _
        Handles pnlKpiPemasukan99.Paint, pnlKpiPengeluaran99.Paint, pnlKpiLaba99.Paint, pnlKpiPesanan99.Paint,
                pnlChartCard99.Paint, pnlStatusCard99.Paint, pnlTabelCard99.Paint, pnlStokCard99.Paint

        UiHelper.GambarKartuPutih(e.Graphics, DirectCast(sender, Panel).ClientRectangle, RADIUS_KARTU)
    End Sub

    Private Shared Sub IsiRounded(g As Graphics, rect As Rectangle, radius As Integer, kuas As Brush)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, radius)
            g.FillPath(kuas, path)
        End Using
    End Sub

    Private Sub picChartCanvas99_Paint(sender As Object, e As PaintEventArgs) Handles picChartCanvas99.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim area As New Rectangle(
            CHART_MARGIN_KIRI,
            CHART_MARGIN_ATAS,
            picChartCanvas99.Width - CHART_MARGIN_KIRI - CHART_MARGIN_KANAN,
            picChartCanvas99.Height - CHART_MARGIN_ATAS - CHART_MARGIN_BAWAH)
        If area.Width <= 0 OrElse area.Height <= 0 Then Return

        GambarGarisBantu(g, area)
        GambarBatangPerHari(g, area)
    End Sub

    Private Function HitungTinggi(nilai As Integer, tinggiArea As Integer) As Integer
        If _nilaiMaksChart <= 0 Then Return 0
        Return CInt(Math.Round((CDbl(nilai) / CDbl(_nilaiMaksChart)) * CDbl(tinggiArea)))
    End Function

    Private Sub GambarGarisBantu(g As Graphics, area As Rectangle)
        Dim langkah As Integer = Math.Max(1, _nilaiMaksChart \ CHART_JUMLAH_GARIS)

        For i As Integer = 0 To CHART_JUMLAH_GARIS
            Dim nilai As Integer = i * langkah
            Dim y As Integer = area.Bottom - HitungTinggi(nilai, area.Height)

            g.DrawLine(Tema.PenGrid, area.Left, y, area.Right, y)
            g.DrawString(nilai.ToString("N0", CultureID), Tema.FontKecil, Tema.BrushTeksRedup, 2, y - 7)
        Next
    End Sub

    Private Sub GambarBatangPerHari(g As Graphics, area As Rectangle)
        If _hariLabels.Length = 0 Then Return

        Dim lebarSlot As Integer = area.Width \ _hariLabels.Length
        Dim lebarBatang As Integer = If(_hariLabels.Length <= CHART_BATAS_LABEL_LEBAR, CHART_BATANG_LEBAR, CHART_BATANG_RAMPING)

        For i As Integer = 0 To _hariLabels.Length - 1
            Dim tengahX As Integer = area.Left + (i * lebarSlot) + (lebarSlot \ 2)

            GambarSatuBatang(g, Tema.BrushUngu, NilaiDi(_dataPemasukan, i),
                             tengahX - lebarBatang - CHART_JARAK_BATANG, lebarBatang, area)
            GambarSatuBatang(g, Tema.BrushKuning, NilaiDi(_dataPengeluaran, i),
                             tengahX + CHART_JARAK_BATANG, lebarBatang, area)

            Dim ukuranTeks As SizeF = g.MeasureString(_hariLabels(i), Tema.FontSedang)
            g.DrawString(_hariLabels(i), Tema.FontSedang, Tema.BrushTeksHari,
                         tengahX - ukuranTeks.Width / 2.0F, area.Bottom + 8)
        Next
    End Sub

    Private Sub GambarSatuBatang(g As Graphics, kuas As Brush, nilai As Integer,
                                 x As Integer, lebar As Integer, area As Rectangle)
        Dim tinggi As Integer = HitungTinggi(nilai, area.Height)
        If tinggi <= 0 Then Return

        IsiRounded(g, New Rectangle(x, area.Bottom - tinggi, lebar, tinggi), RADIUS_BATANG, kuas)
    End Sub

    Private Shared Function NilaiDi(data As Integer(), indeks As Integer) As Integer
        Return If(indeks < data.Length, data(indeks), 0)
    End Function

    Private Sub pnlProgressStatus99_Paint(sender As Object, e As PaintEventArgs) Handles pnlProgressStatus99.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim lebar As Integer = pnlProgressStatus99.Width - 1
        Dim tinggi As Integer = pnlProgressStatus99.Height - 1
        If lebar <= 0 OrElse tinggi <= 0 Then Return

        IsiRounded(g, New Rectangle(0, 0, lebar, tinggi), RADIUS_PROGRESS, Tema.BrushTrack)

        Dim total As Integer = _jumlahProses + _jumlahDiambil
        If total <= 0 OrElse _jumlahProses <= 0 Then Return

        Dim rasio As Double = CDbl(_jumlahProses) / CDbl(total)
        Dim lebarUngu As Integer = Math.Max(PROGRESS_LEBAR_MIN, CInt(Math.Round(rasio * lebar)))
        lebarUngu = Math.Min(lebar, lebarUngu)
        IsiRounded(g, New Rectangle(0, 0, lebarUngu, tinggi), RADIUS_PROGRESS, Tema.BrushUngu)
    End Sub

    ' =========================================================================
    ' 6. TABEL PESANAN TERDEKAT
    ' =========================================================================
    Private Sub SetupTabelPesananTerdekat()
        With dgvPesananTerdekat99
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = Tema.GarisTabel
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowTemplate.Height = 40
            .EnableHeadersVisualStyles = False

            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersHeight = 32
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

            ' Perlebar porsi kolom ID agar no_nota tidak mudah terpotong
            colIdTrx99.FillWeight = 135.0F
            colPelanggan99.FillWeight = 105.0F
            colLayanan99.FillWeight = 130.0F
            colEstimasi99.FillWeight = 100.0F
            colTotal99.FillWeight = 85.0F
            colStatus99.FillWeight = 95.0F

            For Each col As DataGridViewColumn In .Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next
        End With
    End Sub

    Private Sub dgvPesananTerdekat99_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) _
        Handles dgvPesananTerdekat99.CellPainting

        If e.RowIndex < 0 OrElse e.ColumnIndex <> KOLOM_STATUS Then Return

        e.PaintBackground(e.CellBounds, True)

        Dim badgeX As Integer = e.CellBounds.X + Math.Max(4, (e.CellBounds.Width - BADGE_LEBAR) \ 2)
        Dim badgeY As Integer = e.CellBounds.Y + Math.Max(4, (e.CellBounds.Height - BADGE_TINGGI) \ 2)
        Dim badgeRect As New Rectangle(badgeX, badgeY, BADGE_LEBAR, BADGE_TINGGI)

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        IsiRounded(e.Graphics, badgeRect, BADGE_TINGGI \ 2, Tema.BrushUnguMuda)

        TextRenderer.DrawText(e.Graphics, Convert.ToString(e.Value), Tema.FontBadge, badgeRect, Tema.Ungu,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        e.Handled = True
    End Sub

    ' =========================================================================
    ' 7. LEGENDA TITIK BERWARNA
    ' =========================================================================
    Private Sub TerapkanLegendRekursif(induk As Control)
        For Each ctrl As Control In induk.Controls
            Dim lbl As Label = TryCast(ctrl, Label)
            If lbl IsNot Nothing AndAlso PerluLegend(lbl) Then JadikanLabelLegend(lbl)

            If ctrl.HasChildren Then TerapkanLegendRekursif(ctrl)
        Next
    End Sub

    Private Shared Function PerluLegend(lbl As Label) As Boolean
        If lbl.Name = "lblKetLaba99" Then Return False
        Return Not PolaJudulGrafik.IsMatch(lbl.Text) AndAlso CariItemLegend(lbl.Text).Any()
    End Function

    Private Shared Function CariItemLegend(teks As String) As IEnumerable(Of ItemLegend)
        Return DaftarLegend.Where(Function(item) teks.Contains(item.Teks))
    End Function

    Private Sub JadikanLabelLegend(lbl As Label)
        Dim items As List(Of ItemLegend) = CariItemLegend(lbl.Text).ToList()
        If items.Count = 0 Then Return

        Dim lebarButuh As Single = 4.0F
        Using g As Graphics = lbl.CreateGraphics()
            For Each item As ItemLegend In items
                lebarButuh += LEGEND_DIAMETER_DOT + LEGEND_JARAK_DOT_TEKS + g.MeasureString(item.Teks, lbl.Font).Width
            Next
        End Using
        lebarButuh += Math.Max(0, items.Count - 1) * LEGEND_JARAK_ANTAR_ITEM + LEGEND_PADDING_KANAN

        Dim kananSemula As Integer = lbl.Right
        lbl.AutoSize = False
        lbl.BackColor = Color.White
        lbl.Width = Math.Max(lbl.Width, CInt(Math.Ceiling(lebarButuh)))
        lbl.Height = Math.Max(lbl.Height, LEGEND_TINGGI_MIN)

        ' Jika label di-anchor ke kanan, jaga posisi tepi kanannya tetap rapi
        If (lbl.Anchor And AnchorStyles.Right) = AnchorStyles.Right AndAlso lbl.Parent IsNot Nothing Then
            lbl.Left = Math.Max(lbl.Parent.Padding.Left, kananSemula - lbl.Width)
        End If

        AddHandler lbl.Paint, AddressOf IndikatorTitik_Paint
        lbl.Invalidate()
    End Sub

    Private Sub IndikatorTitik_Paint(sender As Object, e As PaintEventArgs)
        Dim lbl As Label = DirectCast(sender, Label)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim yDot As Integer = (lbl.Height - LEGEND_DIAMETER_DOT) \ 2
        Dim yTeks As Single = (lbl.Height - lbl.Font.Height) / 2.0F
        Dim posX As Single = 2.0F

        For Each item As ItemLegend In CariItemLegend(lbl.Text)
            GambarItemLegend(g, item, lbl.Font, posX, yDot, yTeks)
            posX += LEGEND_JARAK_ANTAR_ITEM
        Next
    End Sub

    Private Shared Sub GambarItemLegend(g As Graphics, item As ItemLegend, fontTeks As Font,
                                        ByRef posX As Single, yDot As Integer, yTeks As Single)
        g.FillEllipse(item.Kuas, posX, yDot, LEGEND_DIAMETER_DOT, LEGEND_DIAMETER_DOT)
        posX += LEGEND_DIAMETER_DOT + LEGEND_JARAK_DOT_TEKS

        g.DrawString(item.Teks, fontTeks, Tema.BrushTeksLegend, posX, yTeks)
        posX += g.MeasureString(item.Teks, fontTeks).Width
    End Sub


    Private Sub btnLihatSemuaTrx99_Click(sender As Object, e As EventArgs) _
        Handles btnLihatSemuaTrx99.Click, lblLinkLihatSemua99.Click

        Try
            Dim daftarTrx As List(Of transaksimodel.transaksimdl) = DashboardDAO.AmbilSemuaTransaksi()
            Using frmTrx As New FormSemuaTransaksi(daftarTrx)
                frmTrx.ShowDialog(Me.FindForm())
            End Using
        Catch ex As Exception
            TampilkanErrorDb("daftar semua transaksi", ex)
        End Try
    End Sub

    Private Sub btnTambahStokDash99_Click(sender As Object, e As EventArgs) Handles btnTambahStokDash99.Click
        Dim menuAdmin As MenuAdmin = Nothing

        If Parent IsNot Nothing Then
            menuAdmin = TryCast(Parent.FindForm(), MenuAdmin)
        End If

        If menuAdmin IsNot Nothing Then
            menuAdmin.BukaMenuStok()
        End If
    End Sub
End Class