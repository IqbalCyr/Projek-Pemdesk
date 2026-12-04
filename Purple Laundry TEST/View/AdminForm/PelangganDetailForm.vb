Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Net

Public Class PelangganDetailForm

    Private Const RADIUS_TOMBOL As Integer = 10
    Private Const RADIUS_KARTU As Integer = 14

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")
    Private Shared ReadOnly DaftarFilterStatus As String() = {
        "Semua", "Proses", "Selesai", "Diambil", "Belum Lunas", "Batal"
    }

    Private NotInheritable Class TemaDet
        Public Shared ReadOnly Ungu As Color = Color.FromArgb(108, 60, 233)
        Public Shared ReadOnly UnguMuda As Color = Color.FromArgb(237, 233, 254)
        Public Shared ReadOnly UnguSangatMuda As Color = Color.FromArgb(245, 243, 255)
        Public Shared ReadOnly Hijau As Color = Color.FromArgb(16, 185, 129)
        Public Shared ReadOnly HijauWa As Color = Color.FromArgb(34, 197, 94)
        Public Shared ReadOnly Merah As Color = Color.FromArgb(220, 38, 38)
        Public Shared ReadOnly MerahMuda As Color = Color.FromArgb(254, 226, 226)
        Public Shared ReadOnly BorderAbu As Color = Color.FromArgb(222, 225, 234)
        Public Shared ReadOnly GarisTabel As Color = Color.FromArgb(240, 242, 246)

        Public Shared ReadOnly TeksUtama As Color = Color.FromArgb(30, 34, 48)
        Public Shared ReadOnly TeksSedang As Color = Color.FromArgb(100, 105, 120)
        Public Shared ReadOnly TeksRedup As Color = Color.FromArgb(140, 145, 160)

        Public Shared ReadOnly FontBadge As New Font("Segoe UI", 7.5F, FontStyle.Bold)
        Public Shared ReadOnly FontSedang As New Font("Segoe UI", 8.25F)
        Public Shared ReadOnly FontSedangTebal As New Font("Segoe UI", 8.25F, FontStyle.Bold)
        Public Shared ReadOnly FontTabel As New Font("Segoe UI", 9.0F)
    End Class

    Private _pelanggan As PelangganModel.PelangganItemModel
    Private _semuaRiwayat As DataTable
    Private _totalTagihan As Decimal
    Private _filterAktif As String = "Semua"
    Private _tombolFilterMap As New Dictionary(Of String, Button)()

    Public Event KembaliDiminta()
    Public Event DataPelangganBerubah()

    Public Sub New(pelanggan As PelangganModel.PelangganItemModel)
        InitializeComponent()
        _pelanggan = pelanggan
    End Sub

    Private Sub PelangganDetailForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiHelper.TerapkanTombolBulat(btnKembaliDet99, RADIUS_TOMBOL, TemaDet.BorderAbu)
        UiHelper.TerapkanTombolBulat(btnToggleAktifDet99, RADIUS_TOMBOL, Color.FromArgb(254, 202, 202))
        UiHelper.TerapkanTombolBulat(btnEditDet99, RADIUS_TOMBOL, Color.FromArgb(221, 214, 254))
        UiHelper.TerapkanTombolBulat(btnWaDet99, RADIUS_TOMBOL)
        UiHelper.TerapkanLabelBulat(lblBadgeStatusDet99, RADIUS_TOMBOL)

        BangunTombolFilterRiwayat()
        SetupTabelRiwayat()
        RenderProfilDanKpi()
        MuatRiwayatTransaksi()
    End Sub

    Private Sub BangunTombolFilterRiwayat()
        flpFilterRiwayatDet99.Controls.Clear()
        _tombolFilterMap.Clear()

        For Each statusLabel As String In DaftarFilterStatus
            Dim lebarBtn As Integer = Math.Max(62, TextRenderer.MeasureText(statusLabel, TemaDet.FontSedangTebal).Width + 20)
            Dim btn As New Button() With {
                .Text = statusLabel,
                .Size = New Size(lebarBtn, 28),
                .Margin = New Padding(3, 2, 3, 2),
                .FlatStyle = FlatStyle.Flat,
                .Cursor = Cursors.Hand,
                .Tag = statusLabel
            }
            btn.FlatAppearance.BorderSize = 0
            UiHelper.TerapkanTombolBulat(btn, 14)

            AddHandler btn.Click,
                Sub(s, ev)
                    _filterAktif = CStr(DirectCast(s, Button).Tag)
                    PerbaruiGayaFilterRiwayat()
                    TerapkanFilterRiwayat()
                End Sub

            _tombolFilterMap(statusLabel) = btn
            flpFilterRiwayatDet99.Controls.Add(btn)
        Next

        PerbaruiGayaFilterRiwayat()
    End Sub

    Private Sub PerbaruiGayaFilterRiwayat()
        For Each kvp In _tombolFilterMap
            Dim aktif As Boolean = String.Equals(kvp.Key, _filterAktif, StringComparison.OrdinalIgnoreCase)
            kvp.Value.BackColor = If(aktif, TemaDet.UnguMuda, Color.FromArgb(244, 245, 248))
            kvp.Value.ForeColor = If(aktif, TemaDet.Ungu, TemaDet.TeksSedang)
            kvp.Value.Font = If(aktif, TemaDet.FontSedangTebal, TemaDet.FontSedang)
            kvp.Value.Invalidate()
        Next
    End Sub

    Private Sub RenderProfilDanKpi()
        If _pelanggan Is Nothing Then Return

        lblNamaDet99.Text = _pelanggan.Nama
        lblBadgeStatusDet99.Text = _pelanggan.Status
        lblBadgeStatusDet99.Left = lblNamaDet99.Right + 10
        lblBadgeStatusDet99.Invalidate()

        lblKontakDet99.Text = $"Telepon: {_pelanggan.Telepon}  •  Alamat: {_pelanggan.Alamat}"
        lblMetaDet99.Text = $"Kode Pelanggan: #CUST-{_pelanggan.IdPelanggan:000}"

        If _pelanggan.IsActive Then
            btnToggleAktifDet99.Text = "Nonaktifkan Akun"
            btnToggleAktifDet99.ForeColor = TemaDet.Merah
            btnToggleAktifDet99.BackColor = Color.White
            btnToggleAktifDet99.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202)
        Else
            btnToggleAktifDet99.Text = "Aktifkan Akun"
            btnToggleAktifDet99.ForeColor = TemaDet.Hijau
            btnToggleAktifDet99.BackColor = Color.FromArgb(236, 253, 245)
            btnToggleAktifDet99.FlatAppearance.BorderColor = Color.FromArgb(167, 243, 208)
        End If
        btnToggleAktifDet99.Invalidate()

        lblValTrxDet99.Text = $"{_pelanggan.TotalPesanan} Nota"
        lblKetTrxDet99.Text = If(_pelanggan.TotalPesanan > 0, "Akumulasi order masuk", "Belum ada order masuk")

        picAvatarDet99.Invalidate()
        picEmptyIconDet99.Invalidate()
        PosiskanEmptyState()
    End Sub

    Private Sub MuatRiwayatTransaksi()
        If _pelanggan Is Nothing Then Return
        Try
            _semuaRiwayat = PelangganDAO.AmbilRiwayatTransaksiPelanggan(_pelanggan.IdPelanggan)

            Dim totalBelanja As Decimal = 0D
            Dim totalTagihan As Decimal = 0D
            Dim jumlahValid As Integer = 0

            If _semuaRiwayat IsNot Nothing Then
                For Each row As DataRow In _semuaRiwayat.Rows
                    Dim stOrder As String = Convert.ToString(row("status_order")).Trim()
                    Dim stBayar As String = Convert.ToString(row("status_bayar")).Trim()
                    Dim total As Decimal = If(IsDBNull(row("total_harga")), 0D, Convert.ToDecimal(row("total_harga")))

                    If Not String.Equals(stOrder, "batal", StringComparison.OrdinalIgnoreCase) Then
                        totalBelanja += total
                        jumlahValid += 1
                        If Not String.Equals(stBayar, "lunas", StringComparison.OrdinalIgnoreCase) Then
                            totalTagihan += total
                        End If
                    End If
                Next
            End If

            lblValTrxDet99.Text = $"{jumlahValid} Nota"
            lblKetTrxDet99.Text = If(jumlahValid > 0, "Akumulasi order masuk", "Belum ada order masuk")
            lblValBelanjaDet99.Text = Rupiah(totalBelanja)
            _totalTagihan = totalTagihan
            lblValTagihanDet99.Text = Rupiah(totalTagihan)
            lblKetTagihanDet99.Text = If(totalTagihan > 0D, "Ada sisa tagihan belum lunas", "Tidak ada sisa tagihan")

            TerapkanFilterRiwayat()
        Catch ex As Exception
            MessageBox.Show($"Gagal memuat riwayat transaksi: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TerapkanFilterRiwayat()
        End Try
    End Sub

    Private Sub TerapkanFilterRiwayat()
        Dim totalBaris As Integer = If(_semuaRiwayat Is Nothing, 0, _semuaRiwayat.Rows.Count)
        dgvRiwayatDet99.Rows.Clear()

        Dim tampilRows As New List(Of DataRow)()
        If _semuaRiwayat IsNot Nothing Then
            For Each row As DataRow In _semuaRiwayat.Rows
                Dim stOrder As String = Convert.ToString(row("status_order")).Trim()
                Dim stBayar As String = Convert.ToString(row("status_bayar")).Trim()

                Dim cocok As Boolean = False
                Select Case _filterAktif
                    Case "Semua" : cocok = True
                    Case "Proses" : cocok = String.Equals(stOrder, "proses", StringComparison.OrdinalIgnoreCase)
                    Case "Selesai" : cocok = String.Equals(stOrder, "selesai", StringComparison.OrdinalIgnoreCase)
                    Case "Diambil" : cocok = String.Equals(stOrder, "diambil", StringComparison.OrdinalIgnoreCase)
                    Case "Batal" : cocok = String.Equals(stOrder, "batal", StringComparison.OrdinalIgnoreCase)
                    Case "Belum Lunas"
                        cocok = Not String.Equals(stOrder, "batal", StringComparison.OrdinalIgnoreCase) AndAlso
                            Not String.Equals(stBayar, "lunas", StringComparison.OrdinalIgnoreCase)
                End Select

                If cocok Then tampilRows.Add(row)
            Next
        End If

        For Each r As DataRow In tampilRows
            Dim tgl As DateTime = If(IsDBNull(r("tanggal_trx")), DateTime.Now, Convert.ToDateTime(r("tanggal_trx")))
            Dim kodeNota As String = If(_semuaRiwayat.Columns.Contains("no_nota") AndAlso Not IsDBNull(r("no_nota")) AndAlso Not String.IsNullOrWhiteSpace(Convert.ToString(r("no_nota"))),
                                  Convert.ToString(r("no_nota")),
                                  $"TRX-{r("id_transaksi")}")

            dgvRiwayatDet99.Rows.Add(
            kodeNota,
            tgl.ToString("dd MMM yyyy", CultureID),
            Convert.ToString(r("layanan")),
            Convert.ToString(r("jumlah_ket")),
            Rupiah(If(IsDBNull(r("total_harga")), 0D, Convert.ToDecimal(r("total_harga")))),
            FormatStatusBayar(Convert.ToString(r("status_bayar"))),
            FormatStatusOrder(Convert.ToString(r("status_order")))
        )
        Next
        dgvRiwayatDet99.ClearSelection()

        lblSubRiwayatDet99.Text = $"Menampilkan {tampilRows.Count} dari {totalBaris} riwayat transaksi"

        Dim adaData As Boolean = (tampilRows.Count > 0)
        dgvRiwayatDet99.Visible = adaData
        pnlEmptyRiwayatDet99.Visible = Not adaData
        If Not adaData Then
            Dim namaPelanggan As String = If(_pelanggan IsNot Nothing, _pelanggan.Nama, "Pelanggan")
            lblEmptyJudulDet99.Text = If(_filterAktif = "Semua",
            "Belum ada riwayat transaksi untuk pelanggan ini",
            $"Tidak ada transaksi dengan filter ""{_filterAktif}""")
            lblEmptySubDet99.Text = $"{namaPelanggan} belum memiliki catatan transaksi pada kategori ini."
            PosiskanEmptyState()
        End If
    End Sub

    Private Sub PosiskanEmptyState()
        If pnlEmptyRiwayatDet99 Is Nothing Then Return
        Dim cx As Integer = pnlEmptyRiwayatDet99.Width \ 2
        picEmptyIconDet99.Left = cx - (picEmptyIconDet99.Width \ 2)
        lblEmptyJudulDet99.Left = cx - (lblEmptyJudulDet99.Width \ 2)
        lblEmptySubDet99.Left = cx - (lblEmptySubDet99.Width \ 2)
    End Sub

    Private Sub pnlEmptyRiwayatDet99_Resize(sender As Object, e As EventArgs) Handles pnlEmptyRiwayatDet99.Resize
        PosiskanEmptyState()
    End Sub

    ' =====================================================================
    ' AKSI TOMBOL: KEMBALI, NONAKTIFKAN/AKTIFKAN, EDIT, WHATSAPP
    ' =====================================================================
    Private Sub btnKembaliDet99_Click(sender As Object, e As EventArgs) Handles btnKembaliDet99.Click
        RaiseEvent KembaliDiminta()
    End Sub

    Private Sub btnToggleAktifDet99_Click(sender As Object, e As EventArgs) Handles btnToggleAktifDet99.Click
        If _pelanggan Is Nothing Then Return

        Using dlg As New DialogKonfirmasiStatus(_pelanggan)
            If dlg.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                Dim targetAktif As Boolean = Not _pelanggan.IsActive
                If PelangganDAO.UbahStatusAktif(_pelanggan.IdPelanggan, targetAktif) Then
                    _pelanggan.IsActive = targetAktif
                    _pelanggan.Status = If(targetAktif, "Aktif", "Tidak aktif")
                    RenderProfilDanKpi()
                    RaiseEvent DataPelangganBerubah()
                End If
            End If
        End Using
    End Sub

    Private Sub btnEditDet99_Click(sender As Object, e As EventArgs) Handles btnEditDet99.Click
        If _pelanggan Is Nothing Then Return

        Using dlg As New DialogEditPelanggan(_pelanggan)
            If dlg.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                If PelangganDAO.UpdatePelanggan(_pelanggan.IdPelanggan, dlg.NamaBaru, dlg.HpBaru, dlg.AlamatBaru, "") Then
                    _pelanggan.Nama = dlg.NamaBaru
                    _pelanggan.Telepon = dlg.HpBaru
                    _pelanggan.Alamat = If(String.IsNullOrWhiteSpace(dlg.AlamatBaru), "-", dlg.AlamatBaru)
                    RenderProfilDanKpi()
                    RaiseEvent DataPelangganBerubah()
                End If
            End If
        End Using
    End Sub

    Private Sub btnWaDet99_Click(sender As Object, e As EventArgs) Handles btnWaDet99.Click
        If _pelanggan Is Nothing Then Return
        Using dlg As New DialogKirimWhatsApp(_pelanggan, _totalTagihan)
            dlg.ShowDialog(Me.FindForm())
        End Using
    End Sub

    ' =====================================================================
    ' CUSTOM PAINTING & HELPER
    ' =====================================================================
    Private Sub KartuPutih_Paint(sender As Object, e As PaintEventArgs) _
        Handles pnlProfilCardDet99.Paint, pnlKpiTrxDet99.Paint, pnlKpiBelanjaDet99.Paint,
                pnlKpiTagihanDet99.Paint, pnlRiwayatCardDet99.Paint

        UiHelper.GambarKartuPutih(e.Graphics, DirectCast(sender, Panel).ClientRectangle, RADIUS_KARTU)
    End Sub

    Private Sub picAvatarDet99_Paint(sender As Object, e As PaintEventArgs) Handles picAvatarDet99.Paint
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)
        Using br As New SolidBrush(TemaDet.UnguMuda)
            g.FillEllipse(br, 0, 0, picAvatarDet99.Width - 1, picAvatarDet99.Height - 1)
        End Using
        Dim inisial As String = BuatInisial(If(_pelanggan?.Nama, "?"))
        TextRenderer.DrawText(g, inisial, New Font("Segoe UI", 10.5F, FontStyle.Bold),
                              picAvatarDet99.ClientRectangle, TemaDet.Ungu,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Sub picEmptyIconDet99_Paint(sender As Object, e As PaintEventArgs) Handles picEmptyIconDet99.Paint
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)
        Using path = UiHelper.BuatRoundedPath(New Rectangle(0, 0, picEmptyIconDet99.Width - 1, picEmptyIconDet99.Height - 1), 12),
              br = New SolidBrush(TemaDet.UnguMuda)
            g.FillPath(br, path)
        End Using
        TextRenderer.DrawText(g, "📄", New Font("Segoe UI", 13.0F), picEmptyIconDet99.ClientRectangle,
                              TemaDet.Ungu, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Sub SetupTabelRiwayat()
        With dgvRiwayatDet99
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = TemaDet.GarisTabel
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowTemplate.Height = 38
            .EnableHeadersVisualStyles = False
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersHeight = 32
            .ColumnHeadersDefaultCellStyle.BackColor = Color.White
            .ColumnHeadersDefaultCellStyle.ForeColor = TemaDet.TeksRedup
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = TemaDet.TeksRedup
            .ColumnHeadersDefaultCellStyle.Font = TemaDet.FontSedang
            .DefaultCellStyle.Font = TemaDet.FontTabel
            .DefaultCellStyle.ForeColor = TemaDet.TeksUtama
            .DefaultCellStyle.SelectionBackColor = TemaDet.UnguSangatMuda
            .DefaultCellStyle.SelectionForeColor = TemaDet.TeksUtama
            For Each col As DataGridViewColumn In .Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next
        End With
    End Sub

    Private Shared Function Rupiah(nilai As Decimal) As String
        Return "Rp " & nilai.ToString("N0", CultureID)
    End Function

    Private Shared Function BuatInisial(nama As String) As String
        If String.IsNullOrWhiteSpace(nama) Then Return "?"
        Dim bagian = nama.Trim().Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        If bagian.Length = 1 Then Return bagian(0).Substring(0, Math.Min(2, bagian(0).Length)).ToUpperInvariant()
        Return (bagian(0).Substring(0, 1) & bagian(bagian.Length - 1).Substring(0, 1)).ToUpperInvariant()
    End Function
    Private Shared Function FormatStatusOrder(stOrder As String) As String
        Select Case stOrder.Trim().ToLowerInvariant()
            Case "proses" : Return "Proses"
            Case "selesai" : Return "Selesai"
            Case "diambil" : Return "Diambil"
            Case "batal" : Return "Batal"
            Case Else : Return stOrder
        End Select
    End Function

    Private Shared Function FormatStatusBayar(stBayar As String) As String
        Select Case stBayar.Trim().ToLowerInvariant()
            Case "lunas" : Return "Lunas"
            Case "cicilan" : Return "Cicilan"
            Case "belum_lunas" : Return "Belum Lunas"
            Case Else : Return stBayar
        End Select
    End Function


End Class