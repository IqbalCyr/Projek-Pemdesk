Imports System.Globalization
Imports System.IO

Public Class Laporan

    ' Nama kontrol yang dipakai (samakan dengan Designer, atau rename di sini):
    '   cmbStatus99 (ComboBox) | dtpAwal99, dtpAkhir99 (DateTimePicker)
    '   btnEkspor99 (Button)   | dgvLaporan99 (DataGridView)

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")
    Private Shared ReadOnly WarnaMasuk As Color = Color.FromArgb(5, 150, 105)
    Private Shared ReadOnly WarnaKeluar As Color = Color.FromArgb(217, 119, 6)
    Private Shared ReadOnly WarnaTeksUtama As Color = Color.FromArgb(45, 50, 65)
    Private Shared ReadOnly WarnaTeksRedup As Color = Color.FromArgb(140, 145, 160)
    Private Shared ReadOnly WarnaGarisTabel As Color = Color.FromArgb(240, 242, 246)
    Private Shared ReadOnly WarnaPilih As Color = Color.FromArgb(245, 243, 255)
    Private Const RADIUS_TOMBOL As Integer = 10
    Private Const RADIUS_KARTU As Integer = 14

    Private _memuat As Boolean = False
    Private _barisSaatIni As New List(Of LaporanModel.LaporanBaris)()
    Private _ringkasan As New LaporanModel.LaporanRingkasan()

    Private lblMasuk As Label
    Private lblKeluar As Label
    Private lblLaba As Label
    Private btnCrystalReport As Button

    ' =========================================================================
    ' LOAD
    ' =========================================================================
    Private Sub Laporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _memuat = True

        cmbStatus99.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus99.Items.Clear()
        cmbStatus99.Items.AddRange(New Object() {"Semua", "Pemasukan", "Pengeluaran"})
        cmbStatus99.SelectedIndex = 0

        dtpAwal99.Value = New Date(Date.Today.Year, Date.Today.Month, 1)   ' awal bulan ini
        dtpAkhir99.Value = Date.Today

        SetupTabel()
        BuatPanelRingkasan()
        TerapkanGayaKomponen()
        TambahkanTombolCrystalReport()

        _memuat = False
        MuatLaporan()
    End Sub

    Private Sub TambahkanTombolCrystalReport()
        btnCrystalReport = New Button() With {
            .BackColor = Color.FromArgb(45, 50, 65),
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(btnEkspor99.Right + 12, btnEkspor99.Top),
            .Name = "btnCrystalReport",
            .Size = btnEkspor99.Size,
            .Text = "Lihat / Cetak",
            .UseVisualStyleBackColor = False
        }
        btnCrystalReport.FlatAppearance.BorderSize = 0
        pnlHeader99.Controls.Add(btnCrystalReport)
        AddHandler btnCrystalReport.Click, AddressOf btnCrystalReport_Click
    End Sub

    Private Sub btnCrystalReport_Click(sender As Object, e As EventArgs)
        Dim awal As Date = dtpAwal99.Value.Date
        Dim akhir As Date = dtpAkhir99.Value.Date
        If awal > akhir Then
            MessageBox.Show("Tanggal Awal tidak boleh lebih besar dari tanggal Akhir.",
                            "Laporan Crystal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using preview As New LaporanPenjualanPreview(awal, akhir)
            preview.ShowDialog(FindForm())
        End Using
    End Sub

    ' =========================================================================
    ' TABEL
    ' =========================================================================
    Private Sub SetupTabel()
        With dgvLaporan99
            .AutoGenerateColumns = False
            .Columns.Clear()
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .ReadOnly = True
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = WarnaGarisTabel
            .RowTemplate.Height = 48
            .EnableHeadersVisualStyles = False

            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .ColumnHeadersHeight = 36
            With .ColumnHeadersDefaultCellStyle
                .BackColor = Color.White
                .ForeColor = WarnaTeksRedup
                .SelectionBackColor = Color.White
                .SelectionForeColor = WarnaTeksRedup
                .Font = New Font("Segoe UI", 8.5F)
            End With

            With .DefaultCellStyle
                .BackColor = Color.White
                .Font = New Font("Segoe UI", 9.0F)
                .ForeColor = WarnaTeksUtama
                .SelectionBackColor = WarnaPilih
                .SelectionForeColor = WarnaTeksUtama
            End With

            TambahKolom("colTransaksi", "Transaksi", 14, DataGridViewContentAlignment.MiddleLeft)
            TambahKolom("colTanggal", "Tanggal", 12, DataGridViewContentAlignment.MiddleLeft)
            TambahKolom("colStatus", "Status", 12, DataGridViewContentAlignment.MiddleLeft)
            TambahKolom("colItem", "Item", 24, DataGridViewContentAlignment.MiddleLeft)
            TambahKolom("colJumlah", "Jumlah", 10, DataGridViewContentAlignment.MiddleRight)
            TambahKolom("colSubTotal", "SubTotal", 14, DataGridViewContentAlignment.MiddleRight)
            TambahKolom("colTotal", "Total", 14, DataGridViewContentAlignment.MiddleRight)
        End With
    End Sub

    Private Sub TambahKolom(nama As String, judul As String, bobot As Single, rata As DataGridViewContentAlignment)
        Dim col As New DataGridViewTextBoxColumn() With {
            .Name = nama,
            .HeaderText = judul,
            .FillWeight = bobot,
            .SortMode = DataGridViewColumnSortMode.NotSortable
        }
        col.DefaultCellStyle.Alignment = rata
        col.HeaderCell.Style.Alignment = rata
        dgvLaporan99.Columns.Add(col)
    End Sub

    Private Sub TerapkanGayaKomponen()
        ' Tombol bulat seperti tombol di menu lain
        UiHelper.TerapkanTombolBulat(btnEkspor99, RADIUS_TOMBOL)

        ' Panel filter & tabel digambar sebagai kartu putih bersudut bulat
        For Each pnl As Panel In {pnlFilter99, pnlTabel99}
            pnl.BackColor = Me.BackColor
            RemoveHandler pnl.Paint, AddressOf Kartu_Paint
            AddHandler pnl.Paint, AddressOf Kartu_Paint
            pnl.Invalidate()
        Next
    End Sub

    Private Sub Kartu_Paint(sender As Object, e As PaintEventArgs)
        UiHelper.GambarKartuPutih(e.Graphics, DirectCast(sender, Panel).ClientRectangle, RADIUS_KARTU)
    End Sub

    Private Sub BuatPanelRingkasan()
        Dim pnl As New TableLayoutPanel() With {
            .Dock = DockStyle.Bottom, .Height = 46, .ColumnCount = 3,
            .BackColor = Color.White
        }
        For i As Integer = 1 To 3
            pnl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        Next

        lblMasuk = BuatLabelRingkasan(WarnaMasuk)
        lblKeluar = BuatLabelRingkasan(WarnaKeluar)
        lblLaba = BuatLabelRingkasan(Color.FromArgb(45, 50, 65))
        pnl.Controls.Add(lblMasuk, 0, 0)
        pnl.Controls.Add(lblKeluar, 1, 0)
        pnl.Controls.Add(lblLaba, 2, 0)

        Dim induk As Control = dgvLaporan99.Parent
        induk.Controls.Add(pnl)
        pnl.BringToFront()
        dgvLaporan99.BringToFront()     ' supaya grid (Dock=Fill) mengisi sisa ruang di atas panel
    End Sub

    Private Shared Function BuatLabelRingkasan(warna As Color) As Label
        Return New Label() With {
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = warna
        }
    End Function

    ' =========================================================================
    ' MUAT DATA
    ' =========================================================================
    Private Sub MuatLaporan()
        If _memuat Then Return

        If dtpAwal99.Value.Date > dtpAkhir99.Value.Date Then
            MessageBox.Show("Tanggal Awal tidak boleh lebih besar dari tanggal Akhir.",
                            "Laporan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            _barisSaatIni = LaporanDAO.AmbilLaporan(dtpAwal99.Value, dtpAkhir99.Value,
                                                   cmbStatus99.SelectedItem.ToString())
            _ringkasan = LaporanDAO.HitungRingkasan(_barisSaatIni)
            IsiTabel()
            IsiRingkasan()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat laporan: " & ex.Message, "Laporan",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub IsiTabel()
        dgvLaporan99.SuspendLayout()
        dgvLaporan99.Rows.Clear()

        For Each b As LaporanModel.LaporanBaris In _barisSaatIni
            Dim idx As Integer = dgvLaporan99.Rows.Add(
                b.Transaksi,
                b.Tanggal.ToString("dd MMM yyyy", CultureID),
                b.Jenis,
                b.Item,
                b.Jumlah,
                FormatRp(b.SubTotal),
                FormatRp(b.Total))

            dgvLaporan99.Rows(idx).Cells("colStatus").Style.ForeColor =
                If(b.Jenis = "Pemasukan", WarnaMasuk, WarnaKeluar)
        Next

        dgvLaporan99.ResumeLayout()
    End Sub

    Private Sub IsiRingkasan()
        lblMasuk.Text = "Pemasukan: " & FormatRp(_ringkasan.TotalPemasukan)
        lblKeluar.Text = "Pengeluaran: " & FormatRp(_ringkasan.TotalPengeluaran)
        lblLaba.Text = "Laba bersih: " & FormatRp(_ringkasan.LabaBersih)
        lblLaba.ForeColor = If(_ringkasan.LabaBersih < 0, Color.FromArgb(220, 38, 38), WarnaMasuk)
    End Sub

    Private Shared Function FormatRp(nilai As Decimal?) As String
        If Not nilai.HasValue Then Return ""
        If nilai.Value < 0 Then Return "-Rp " & Math.Abs(nilai.Value).ToString("N0", CultureID)
        Return "Rp " & nilai.Value.ToString("N0", CultureID)
    End Function

    ' =========================================================================
    ' FILTER
    ' =========================================================================
    Private Sub cmbStatus99_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles cmbStatus99.SelectedIndexChanged
        MuatLaporan()
    End Sub

    Private Sub dtpAwal99_ValueChanged(sender As Object, e As EventArgs) Handles dtpAwal99.ValueChanged
        MuatLaporan()
    End Sub

    Private Sub dtpAkhir99_ValueChanged(sender As Object, e As EventArgs) Handles dtpAkhir99.ValueChanged
        MuatLaporan()
    End Sub

    ' =========================================================================
    ' EKSPOR (pilih format lewat form kecil: CSV dan/atau PDF)
    ' =========================================================================
    Private Sub btnEkspor99_Click(sender As Object, e As EventArgs) Handles btnEkspor99.Click
        If _barisSaatIni.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk diekspor pada periode ini.", "Ekspor Data",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Nama otomatis dari tanggal awal & akhir (pengguna boleh menggantinya di form ekspor)
        Dim awal As Date = dtpAwal99.Value.Date
        Dim akhir As Date = dtpAkhir99.Value.Date
        Dim namaDasar As String = If(awal = akhir,
            $"Laporan_{awal:yyyyMMdd}",
            $"Laporan_{awal:yyyyMMdd}_{akhir:yyyyMMdd}")

        ' Dimmer menutupi seluruh jendela utama (MenuAdmin), bukan hanya form Laporan
        Dim pemilik As Form = TryCast(Me.TopLevelControl, Form)
        If pemilik Is Nothing Then pemilik = Me.FindForm()

        Dim folder As String, pilihCsv As Boolean, pilihPdf As Boolean
        Using dlg As New EksporLaporanDialog(namaDasar)
            If dlg.ShowDialog(pemilik) <> DialogResult.OK Then Return
            namaDasar = dlg.NamaLaporan     ' nama dari pengguna, atau otomatis bila dikosongkan
            folder = dlg.FolderTujuan
            pilihCsv = dlg.PilihCsv
            pilihPdf = dlg.PilihPdf
        End Using

        Dim berhasil As New List(Of String)()
        Try
            Cursor = Cursors.WaitCursor
            If pilihCsv Then
                Dim pathCsv As String = BuatPathUnik(folder, namaDasar, ".csv")
                LaporanEkspor.EksporCsv(pathCsv, _barisSaatIni, _ringkasan)
                berhasil.Add(pathCsv)
            End If
            If pilihPdf Then
                Dim pathPdf As String = BuatPathUnik(folder, namaDasar, ".pdf")
                LaporanEkspor.EksporPdf(pathPdf, _barisSaatIni, _ringkasan, awal, akhir,
                                        cmbStatus99.SelectedItem.ToString())
                berhasil.Add(pathPdf)
            End If
            MessageBox.Show("Laporan berhasil diekspor:" & Environment.NewLine & String.Join(Environment.NewLine, berhasil),
                            "Ekspor Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Dim sudah As String = If(berhasil.Count > 0,
                Environment.NewLine & Environment.NewLine & "Sudah tersimpan: " & String.Join(", ", berhasil), "")
            MessageBox.Show("Gagal mengekspor: " & ex.Message & sudah, "Ekspor Data",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ' Bila nama sudah ada, tambahkan (2), (3), ... agar file lama tidak tertimpa
    Private Shared Function BuatPathUnik(folder As String, nama As String, ekstensi As String) As String
        Dim path As String = System.IO.Path.Combine(folder, nama & ekstensi)
        Dim n As Integer = 2
        While File.Exists(path)
            path = System.IO.Path.Combine(folder, $"{nama} ({n}){ekstensi}")
            n += 1
        End While
        Return path
    End Function

End Class
