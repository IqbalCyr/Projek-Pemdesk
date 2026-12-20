' File: Forms/FormRiwayatStokLog.vb
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormRiwayatStokLog
    Inherits Form

    Private ReadOnly _daftarStok As List(Of StokModel.BarangStokItem)
    Private ReadOnly _daftarLog As List(Of StokModel.StokLogItem)
    Private ReadOnly _initialIdStokFilter As Integer?

    ' Kontrol UI
    Private lblTitle As Label
    Private lblSubtitle As Label
    Private cmbBahan As ComboBox
    Private cmbTipe As ComboBox
    Private dtpDari As DateTimePicker
    Private dtpSampai As DateTimePicker
    Private chkFilterTanggal As CheckBox
    Private txtCari As TextBox
    Private btnResetFilter As Button
    Private lblSummaryCount As Label
    Private lblSummaryMasuk As Label
    Private lblSummaryKeluar As Label
    Private dgvRiwayat As DataGridView
    Private btnTutup As Button

    Public Sub New(daftarStok As List(Of StokModel.BarangStokItem), daftarLog As List(Of StokModel.StokLogItem), Optional idStokFilter As Integer? = Nothing)
        _daftarStok = If(daftarStok, New List(Of StokModel.BarangStokItem)())
        _daftarLog = If(daftarLog, New List(Of StokModel.StokLogItem)())
        _initialIdStokFilter = idStokFilter

        InitializeCustomComponents()
        LoadFilterOptions()
        TerapkanFilter()
    End Sub

    Private Sub InitializeCustomComponents()
        ' Pengaturan Dasar Form
        Me.Text = "Riwayat Mutasi Stok"
        Me.Size = New Size(1050, 660)
        Me.MinimumSize = New Size(900, 560)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        ' 1. Header Panel
        Dim pnlHeader As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 72,
            .BackColor = Color.White,
            .Padding = New Padding(24, 14, 24, 10)
        }
        AddHandler pnlHeader.Paint, Sub(s, e)
                                        e.Graphics.DrawLine(New Pen(Color.FromArgb(226, 232, 240)), 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
                                    End Sub

        lblTitle = New Label() With {
            .Text = "Riwayat Mutasi Stok Bahan",
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .AutoSize = True,
            .Location = New Point(24, 12)
        }

        lblSubtitle = New Label() With {
            .Text = "Log lengkap barang masuk (pembelian), pemakaian layanan, pembatalan nota, dan koreksi opname.",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .AutoSize = True,
            .Location = New Point(24, 40)
        }

        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(lblSubtitle)

        ' 2. Filter & Summary Container
        Dim pnlTopControls As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 115,
            .BackColor = Color.FromArgb(248, 250, 252),
            .Padding = New Padding(24, 12, 24, 8)
        }

        ' Baris Filter
        Dim lblBahan As New Label() With {.Text = "Filter Bahan:", .Location = New Point(24, 10), .AutoSize = True, .ForeColor = Color.FromArgb(71, 85, 105)}
        cmbBahan = New ComboBox() With {
            .Location = New Point(24, 30),
            .Width = 210,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        AddHandler cmbBahan.SelectedIndexChanged, AddressOf FilterChanged

        Dim lblTipe As New Label() With {.Text = "Tipe Mutasi:", .Location = New Point(246, 10), .AutoSize = True, .ForeColor = Color.FromArgb(71, 85, 105)}
        cmbTipe = New ComboBox() With {
            .Location = New Point(246, 30),
            .Width = 145,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        AddHandler cmbTipe.SelectedIndexChanged, AddressOf FilterChanged

        chkFilterTanggal = New CheckBox() With {
            .Text = "Filter Tanggal:",
            .Location = New Point(404, 8),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(71, 85, 105),
            .Checked = False
        }
        AddHandler chkFilterTanggal.CheckedChanged, Sub(s, e)
                                                        dtpDari.Enabled = chkFilterTanggal.Checked
                                                        dtpSampai.Enabled = chkFilterTanggal.Checked
                                                        TerapkanFilter()
                                                    End Sub

        dtpDari = New DateTimePicker() With {
            .Location = New Point(404, 30),
            .Width = 120,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Now.AddMonths(-1),
            .Enabled = False
        }
        AddHandler dtpDari.ValueChanged, AddressOf FilterChanged

        Dim lblSd As New Label() With {.Text = "s/d", .Location = New Point(529, 34), .AutoSize = True, .ForeColor = Color.FromArgb(100, 116, 139)}

        dtpSampai = New DateTimePicker() With {
            .Location = New Point(555, 30),
            .Width = 120,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Now,
            .Enabled = False
        }
        AddHandler dtpSampai.ValueChanged, AddressOf FilterChanged

        Dim lblCari As New Label() With {.Text = "Cari Nota / Keterangan:", .Location = New Point(688, 10), .AutoSize = True, .ForeColor = Color.FromArgb(71, 85, 105)}
        txtCari = New TextBox() With {
            .Location = New Point(688, 30),
            .Width = 225
        }
        TextBoxPlaceholder.SetCueBanner(txtCari, "Misal: INV-2026 atau Pembelian...")
        AddHandler txtCari.TextChanged, AddressOf FilterChanged

        btnResetFilter = New Button() With {
            .Text = "Reset",
            .Location = New Point(923, 29),
            .Size = New Size(85, 27),
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(51, 65, 85),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnResetFilter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        AddHandler btnResetFilter.Click, AddressOf ResetFilter_Click

        ' Baris Info Ringkasan
        lblSummaryCount = New Label() With {
            .Text = "Menampilkan 0 riwayat",
            .Location = New Point(24, 76),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(51, 65, 85)
        }

        lblSummaryMasuk = New Label() With {
            .Text = "Total Masuk: +0",
            .Location = New Point(230, 76),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(13, 148, 136)
        }

        lblSummaryKeluar = New Label() With {
            .Text = "Total Keluar: 0",
            .Location = New Point(420, 76),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(220, 38, 38)
        }

        pnlTopControls.Controls.AddRange({
            lblBahan, cmbBahan, lblTipe, cmbTipe,
            chkFilterTanggal, dtpDari, lblSd, dtpSampai,
            lblCari, txtCari, btnResetFilter,
            lblSummaryCount, lblSummaryMasuk, lblSummaryKeluar
        })

        ' 3. Footer Panel
        Dim pnlFooter As New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 58,
            .BackColor = Color.White,
            .Padding = New Padding(24, 10, 24, 10)
        }
        AddHandler pnlFooter.Paint, Sub(s, e)
                                        e.Graphics.DrawLine(New Pen(Color.FromArgb(226, 232, 240)), 0, 0, pnlFooter.Width, 0)
                                    End Sub

        btnTutup = New Button() With {
            .Text = "Tutup",
            .Size = New Size(110, 36),
            .Location = New Point(898, 11),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(15, 118, 110),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnTutup.FlatAppearance.BorderSize = 0
        AddHandler btnTutup.Click, Sub(s, e) Me.Close()

        pnlFooter.Controls.Add(btnTutup)

        ' 4. DataGridView Panel
        Dim pnlGrid As New Panel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(24, 0, 24, 14)
        }

        dgvRiwayat = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = True,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .ColumnHeadersHeight = 38,
            .RowTemplate = New DataGridViewRow() With {.Height = 36},
            .GridColor = Color.FromArgb(241, 245, 249),
            .EnableHeadersVisualStyles = False
        }

        ' Styling Header Grid
        dgvRiwayat.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249)
        dgvRiwayat.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105)
        dgvRiwayat.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvRiwayat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        dgvRiwayat.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 253, 250)
        dgvRiwayat.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42)

        ' Definisi Kolom
        dgvRiwayat.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colTanggal", .HeaderText = "Waktu", .FillWeight = 15})
        dgvRiwayat.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colBahan", .HeaderText = "Nama Bahan", .FillWeight = 18})
        dgvRiwayat.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colTipe", .HeaderText = "Tipe", .FillWeight = 11})
        dgvRiwayat.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colQty", .HeaderText = "Perubahan", .FillWeight = 13})
        dgvRiwayat.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colRef", .HeaderText = "Referensi", .FillWeight = 16})
        dgvRiwayat.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colKeterangan", .HeaderText = "Keterangan", .FillWeight = 27})
        dgvRiwayat.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colUser", .HeaderText = "Oleh", .FillWeight = 13})

        dgvRiwayat.Columns("colTipe").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvRiwayat.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        AddHandler dgvRiwayat.CellFormatting, AddressOf DgvRiwayat_CellFormatting

        pnlGrid.Controls.Add(dgvRiwayat)

        ' Susun urutan Docking
        Me.Controls.Add(pnlGrid)
        Me.Controls.Add(pnlTopControls)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(pnlHeader)
    End Sub

    Private Sub LoadFilterOptions()
        ' Isi Dropdown Bahan
        Dim opsiBahan As New List(Of KeyValuePair(Of Integer?, String))()
        opsiBahan.Add(New KeyValuePair(Of Integer?, String)(Nothing, "Semua Bahan"))

        For Each s In _daftarStok
            opsiBahan.Add(New KeyValuePair(Of Integer?, String)(s.IdStok, $"{s.NamaBarang} ({s.Satuan})"))
        Next

        cmbBahan.DataSource = opsiBahan
        cmbBahan.DisplayMember = "Value"
        cmbBahan.ValueMember = "Key"

        If _initialIdStokFilter.HasValue Then
            cmbBahan.SelectedValue = _initialIdStokFilter.Value
        Else
            cmbBahan.SelectedIndex = 0
        End If

        ' Isi Dropdown Tipe
        Dim opsiTipe As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("ALL", "Semua Tipe"),
            New KeyValuePair(Of String, String)("masuk", "Masuk (Pembelian)"),
            New KeyValuePair(Of String, String)("keluar", "Keluar (Layanan)"),
            New KeyValuePair(Of String, String)("koreksi", "Koreksi Stok"),
            New KeyValuePair(Of String, String)("batal", "Batal Transaksi")
        }

        cmbTipe.DataSource = opsiTipe
        cmbTipe.DisplayMember = "Value"
        cmbTipe.ValueMember = "Key"
        cmbTipe.SelectedIndex = 0
    End Sub

    Private Sub FilterChanged(sender As Object, e As EventArgs)
        TerapkanFilter()
    End Sub

    Private Sub ResetFilter_Click(sender As Object, e As EventArgs)
        cmbBahan.SelectedIndex = 0
        cmbTipe.SelectedIndex = 0
        chkFilterTanggal.Checked = False
        txtCari.Clear()
        TerapkanFilter()
    End Sub

    Private Sub TerapkanFilter()
        If cmbBahan.SelectedItem Is Nothing OrElse cmbTipe.SelectedItem Is Nothing Then Return

        Dim selectedBahan = DirectCast(cmbBahan.SelectedItem, KeyValuePair(Of Integer?, String)).Key
        Dim selectedTipe = DirectCast(cmbTipe.SelectedItem, KeyValuePair(Of String, String)).Key
        Dim keyword = txtCari.Text.Trim().ToLower()

        Dim hasil = _daftarLog.AsEnumerable()

        ' 1. Filter Bahan
        If selectedBahan.HasValue Then
            hasil = hasil.Where(Function(x) x.IdStok = selectedBahan.Value)
        End If

        ' 2. Filter Tipe
        If selectedTipe <> "ALL" Then
            hasil = hasil.Where(Function(x) x.Tipe.Equals(selectedTipe, StringComparison.OrdinalIgnoreCase))
        End If

        ' 3. Filter Tanggal
        If chkFilterTanggal.Checked Then
            Dim tglDari = dtpDari.Value.Date
            Dim tglSampai = dtpSampai.Value.Date.AddDays(1).AddSeconds(-1)
            hasil = hasil.Where(Function(x) x.Tanggal >= tglDari AndAlso x.Tanggal <= tglSampai)
        End If

        ' 4. Filter Pencarian
        If Not String.IsNullOrEmpty(keyword) Then
            hasil = hasil.Where(Function(x)
                                    Return (x.Keterangan IsNot Nothing AndAlso x.Keterangan.ToLower().Contains(keyword)) OrElse
                                           (x.NoNota IsNot Nothing AndAlso x.NoNota.ToLower().Contains(keyword)) OrElse
                                           (x.NamaSupplier IsNot Nothing AndAlso x.NamaSupplier.ToLower().Contains(keyword)) OrElse
                                           (x.NamaBarang IsNot Nothing AndAlso x.NamaBarang.ToLower().Contains(keyword))
                                End Function)
        End If

        Dim listTampil = hasil.OrderByDescending(Function(x) x.Tanggal).ThenByDescending(Function(x) x.IdLog).ToList()

        ' Render ke DataGridView
        dgvRiwayat.Rows.Clear()
        Dim totalMasuk As Decimal = 0
        Dim totalKeluar As Decimal = 0

        For Each logItem In listTampil
            If logItem.Qty > 0 Then
                totalMasuk += logItem.Qty
            ElseIf logItem.Qty < 0 Then
                totalKeluar += Math.Abs(logItem.Qty)
            End If

            ' Tentukan teks referensi
            Dim referensi As String = "-"
            If Not String.IsNullOrEmpty(logItem.NoNota) Then
                referensi = logItem.NoNota
            ElseIf Not String.IsNullOrEmpty(logItem.NamaSupplier) Then
                referensi = logItem.NamaSupplier
            ElseIf logItem.IdExpenseDetail.HasValue Then
                referensi = $"Pembelian #{logItem.IdExpenseDetail.Value}"
            End If

            ' Format Qty dengan tanda + atau -
            Dim qtyFormatted As String = If(logItem.Qty > 0,
                                            $"+{logItem.Qty:0.##} {logItem.Satuan}",
                                            $"{logItem.Qty:0.##} {logItem.Satuan}")

            Dim rowIndex = dgvRiwayat.Rows.Add(
                logItem.Tanggal.ToString("dd MMM yyyy HH:mm"),
                logItem.NamaBarang,
                logItem.Tipe.ToUpper(),
                qtyFormatted,
                referensi,
                If(String.IsNullOrEmpty(logItem.Keterangan), "-", logItem.Keterangan),
                logItem.NamaUser
            )

            ' Simpan objek asli di Tag baris untuk formatting
            dgvRiwayat.Rows(rowIndex).Tag = logItem
        Next

        ' Update label ringkasan
        lblSummaryCount.Text = $"Menampilkan {listTampil.Count} riwayat"
        If selectedBahan.HasValue Then
            Dim bahanDipilih = _daftarStok.FirstOrDefault(Function(s) s.IdStok = selectedBahan.Value)
            Dim satuanBahan As String = If(bahanDipilih IsNot Nothing, bahanDipilih.Satuan, String.Empty)

            lblSummaryMasuk.Text = $"Total Masuk: +{totalMasuk:0.##} {satuanBahan}".Trim()
            lblSummaryKeluar.Text = $"Total Keluar: -{totalKeluar:0.##} {satuanBahan}".Trim()
        Else
            lblSummaryMasuk.Text = $"Total Masuk: +{totalMasuk:0.##} (unit campuran)"
            lblSummaryKeluar.Text = $"Total Keluar: -{totalKeluar:0.##} (unit campuran)"
        End If
    End Sub

    Private Sub DgvRiwayat_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 Then Return
        Dim logItem = TryCast(dgvRiwayat.Rows(e.RowIndex).Tag, StokModel.StokLogItem)
        If logItem Is Nothing Then Return

        Dim colName = dgvRiwayat.Columns(e.ColumnIndex).Name

        If colName = "colTipe" Then
            e.CellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            Select Case logItem.Tipe.ToLower()
                Case "masuk"
                    e.CellStyle.BackColor = Color.FromArgb(209, 250, 229)
                    e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70)
                Case "keluar"
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27)
                Case "koreksi"
                    e.CellStyle.BackColor = Color.FromArgb(219, 234, 254)
                    e.CellStyle.ForeColor = Color.FromArgb(30, 64, 175)
                Case "batal"
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199)
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14)
            End Select
        ElseIf colName = "colQty" Then
            e.CellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            If logItem.Qty > 0 Then
                e.CellStyle.ForeColor = Color.FromArgb(13, 148, 136)
            ElseIf logItem.Qty < 0 Then
                e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38)
            Else
                e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139)
            End If
        End If
    End Sub
End Class