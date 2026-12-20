' File: Forms/FormSemuaTransaksi.vb
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

Public Class FormSemuaTransaksi
    Inherits Form

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")
    Private ReadOnly _daftarTransaksi As List(Of transaksimodel.transaksimdl)

    ' Kontrol UI
    Private lblTitle As Label
    Private lblSubtitle As Label
    Private cmbStatusOrder As ComboBox
    Private cmbStatusBayar As ComboBox
    Private dtpDari As DateTimePicker
    Private dtpSampai As DateTimePicker
    Private chkFilterTanggal As CheckBox
    Private txtCari As TextBox
    Private btnResetFilter As Button
    Private lblSummaryCount As Label
    Private lblSummaryOmzet As Label
    Private lblSummaryPiutang As Label
    Private dgvTransaksi As DataGridView
    Private btnTutup As Button

    Public Sub New(daftarTransaksi As List(Of transaksimodel.transaksimdl))
        _daftarTransaksi = If(daftarTransaksi, New List(Of transaksimodel.transaksimdl)())

        InitializeCustomComponents()
        LoadFilterOptions()
        TerapkanFilter()
    End Sub

    Private Sub InitializeCustomComponents()
        Me.Text = "Semua Riwayat Transaksi"
        Me.Size = New Size(1120, 670)
        Me.MinimumSize = New Size(940, 560)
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
            .Text = "Daftar Semua Transaksi Laundry",
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .AutoSize = True,
            .Location = New Point(24, 12)
        }

        lblSubtitle = New Label() With {
            .Text = "Pantau seluruh nota masuk, status pengerjaan, status pembayaran, serta estimasi selesai.",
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

        Dim lblStatusOrder As New Label() With {.Text = "Status Order:", .Location = New Point(24, 10), .AutoSize = True, .ForeColor = Color.FromArgb(71, 85, 105)}
        cmbStatusOrder = New ComboBox() With {
            .Location = New Point(24, 30),
            .Width = 175,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        AddHandler cmbStatusOrder.SelectedIndexChanged, AddressOf FilterChanged

        Dim lblStatusBayar As New Label() With {.Text = "Status Pembayaran:", .Location = New Point(211, 10), .AutoSize = True, .ForeColor = Color.FromArgb(71, 85, 105)}
        cmbStatusBayar = New ComboBox() With {
            .Location = New Point(211, 30),
            .Width = 175,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        AddHandler cmbStatusBayar.SelectedIndexChanged, AddressOf FilterChanged

        chkFilterTanggal = New CheckBox() With {
            .Text = "Filter Tanggal:",
            .Location = New Point(398, 8),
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
            .Location = New Point(398, 30),
            .Width = 120,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Now.AddMonths(-1),
            .Enabled = False
        }
        AddHandler dtpDari.ValueChanged, AddressOf FilterChanged

        Dim lblSd As New Label() With {.Text = "s/d", .Location = New Point(523, 34), .AutoSize = True, .ForeColor = Color.FromArgb(100, 116, 139)}

        dtpSampai = New DateTimePicker() With {
            .Location = New Point(549, 30),
            .Width = 120,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Now,
            .Enabled = False
        }
        AddHandler dtpSampai.ValueChanged, AddressOf FilterChanged

        Dim lblCari As New Label() With {.Text = "Cari Nota / Pelanggan / Layanan:", .Location = New Point(682, 10), .AutoSize = True, .ForeColor = Color.FromArgb(71, 85, 105)}
        txtCari = New TextBox() With {
            .Location = New Point(682, 30),
            .Width = 305
        }
        TextBoxPlaceholder.SetCueBanner(txtCari, "Misal: INV-2026, Rina, Cuci Kering...")
        AddHandler txtCari.TextChanged, AddressOf FilterChanged

        btnResetFilter = New Button() With {
            .Text = "Reset",
            .Location = New Point(997, 29),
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
            .Text = "Menampilkan 0 transaksi",
            .Location = New Point(24, 76),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(51, 65, 85)
        }

        lblSummaryOmzet = New Label() With {
            .Text = "Total Nilai Order: Rp 0",
            .Location = New Point(230, 76),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(108, 60, 233)
        }

        lblSummaryPiutang = New Label() With {
            .Text = "Belum Lunas / Cicilan: Rp 0",
            .Location = New Point(440, 76),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(217, 119, 6)
        }

        pnlTopControls.Controls.AddRange({
            lblStatusOrder, cmbStatusOrder, lblStatusBayar, cmbStatusBayar,
            chkFilterTanggal, dtpDari, lblSd, dtpSampai,
            lblCari, txtCari, btnResetFilter,
            lblSummaryCount, lblSummaryOmzet, lblSummaryPiutang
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
            .Location = New Point(972, 11),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(108, 60, 233),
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

        dgvTransaksi = New DataGridView() With {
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

        dgvTransaksi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249)
        dgvTransaksi.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105)
        dgvTransaksi.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvTransaksi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        dgvTransaksi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 243, 255)
        dgvTransaksi.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42)

        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colNota", .HeaderText = "No. Nota", .FillWeight = 16})
        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colTanggal", .HeaderText = "Tgl Masuk", .FillWeight = 14})
        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colPelanggan", .HeaderText = "Pelanggan", .FillWeight = 16})
        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLayanan", .HeaderText = "Layanan", .FillWeight = 19})
        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colTotal", .HeaderText = "Total", .FillWeight = 12})
        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colBayar", .HeaderText = "Pembayaran", .FillWeight = 12})
        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colStatus", .HeaderText = "Status", .FillWeight = 11})
        dgvTransaksi.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colKasir", .HeaderText = "Kasir", .FillWeight = 12})

        dgvTransaksi.Columns("colTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvTransaksi.Columns("colBayar").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvTransaksi.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        AddHandler dgvTransaksi.CellFormatting, AddressOf DgvTransaksi_CellFormatting

        pnlGrid.Controls.Add(dgvTransaksi)

        Me.Controls.Add(pnlGrid)
        Me.Controls.Add(pnlTopControls)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(pnlHeader)
    End Sub

    Private Sub LoadFilterOptions()
        Dim opsiOrder As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("ALL", "Semua Status"),
            New KeyValuePair(Of String, String)("proses", "Proses"),
            New KeyValuePair(Of String, String)("selesai", "Selesai"),
            New KeyValuePair(Of String, String)("diambil", "Diambil"),
            New KeyValuePair(Of String, String)("batal", "Batal")
        }
        cmbStatusOrder.DataSource = opsiOrder
        cmbStatusOrder.DisplayMember = "Value"
        cmbStatusOrder.ValueMember = "Key"
        cmbStatusOrder.SelectedIndex = 0

        Dim opsiBayar As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("ALL", "Semua Pembayaran"),
            New KeyValuePair(Of String, String)("lunas", "Lunas"),
            New KeyValuePair(Of String, String)("cicilan", "Cicilan"),
            New KeyValuePair(Of String, String)("belum_lunas", "Belum Lunas")
        }
        cmbStatusBayar.DataSource = opsiBayar
        cmbStatusBayar.DisplayMember = "Value"
        cmbStatusBayar.ValueMember = "Key"
        cmbStatusBayar.SelectedIndex = 0
    End Sub

    Private Sub FilterChanged(sender As Object, e As EventArgs)
        TerapkanFilter()
    End Sub

    Private Sub ResetFilter_Click(sender As Object, e As EventArgs)
        cmbStatusOrder.SelectedIndex = 0
        cmbStatusBayar.SelectedIndex = 0
        chkFilterTanggal.Checked = False
        txtCari.Clear()
        TerapkanFilter()
    End Sub

    Private Sub TerapkanFilter()
        If cmbStatusOrder.SelectedItem Is Nothing OrElse cmbStatusBayar.SelectedItem Is Nothing Then Return

        Dim selectedOrder As String = DirectCast(cmbStatusOrder.SelectedItem, KeyValuePair(Of String, String)).Key
        Dim selectedBayar As String = DirectCast(cmbStatusBayar.SelectedItem, KeyValuePair(Of String, String)).Key
        Dim keyword As String = txtCari.Text.Trim().ToLowerInvariant()

        Dim hasil = _daftarTransaksi.AsEnumerable()

        If selectedOrder <> "ALL" Then
            hasil = hasil.Where(Function(x) x.Status IsNot Nothing AndAlso x.Status.Equals(selectedOrder, StringComparison.OrdinalIgnoreCase))
        End If

        If selectedBayar <> "ALL" Then
            hasil = hasil.Where(Function(x) x.Status_pembayaran IsNot Nothing AndAlso x.Status_pembayaran.Equals(selectedBayar, StringComparison.OrdinalIgnoreCase))
        End If

        If chkFilterTanggal.Checked Then
            Dim tglDari As DateTime = dtpDari.Value.Date
            Dim tglSampai As DateTime = dtpSampai.Value.Date.AddDays(1).AddSeconds(-1)
            hasil = hasil.Where(Function(x) x.Tanggal_trx >= tglDari AndAlso x.Tanggal_trx <= tglSampai)
        End If

        If Not String.IsNullOrEmpty(keyword) Then
            hasil = hasil.Where(Function(x)
                                    Return (x.No_Nota IsNot Nothing AndAlso x.No_Nota.ToLowerInvariant().Contains(keyword)) OrElse
                                           (x.Cust IsNot Nothing AndAlso x.Cust.ToLowerInvariant().Contains(keyword)) OrElse
                                           (x.Layanan IsNot Nothing AndAlso x.Layanan.ToLowerInvariant().Contains(keyword)) OrElse
                                           (x.Catatan IsNot Nothing AndAlso x.Catatan.ToLowerInvariant().Contains(keyword))
                                End Function)
        End If

        Dim listTampil = hasil.OrderByDescending(Function(x) x.Tanggal_trx).ThenByDescending(Function(x) x.Id_transaksi).ToList()

        dgvTransaksi.Rows.Clear()
        Dim totalOmzetValid As Decimal = 0D
        Dim totalBelumLunas As Decimal = 0D

        For Each trx In listTampil
            Dim statusOrderLower As String = If(trx.Status, String.Empty).Trim().ToLowerInvariant()
            Dim statusBayarLower As String = If(trx.Status_pembayaran, String.Empty).Trim().ToLowerInvariant()

            If statusOrderLower <> "batal" Then
                totalOmzetValid += trx.Total_Harga
                If statusBayarLower <> "lunas" Then
                    totalBelumLunas += trx.Total_Harga
                End If
            End If

            Dim teksLayanan As String = $"{trx.Layanan} ({trx.Qty:0.##} {trx.Unit_layanan})"
            If trx.Is_expres Then teksLayanan &= " ⚡"

            Dim rowIdx As Integer = dgvTransaksi.Rows.Add(
                trx.No_Nota,
                trx.Tanggal_trx.ToString("dd MMM yyyy HH:mm", CultureID),
                trx.Cust,
                teksLayanan,
                "Rp " & trx.Total_Harga.ToString("N0", CultureID),
                FormatStatusBayar(trx.Status_pembayaran),
                FormatStatusOrder(trx.Status),
                trx.User
            )
            dgvTransaksi.Rows(rowIdx).Tag = trx
        Next

        dgvTransaksi.ClearSelection()

        lblSummaryCount.Text = $"Menampilkan {listTampil.Count} transaksi"
        lblSummaryOmzet.Text = "Total Nilai Order: Rp " & totalOmzetValid.ToString("N0", CultureID)
        lblSummaryPiutang.Text = "Belum Lunas / Cicilan: Rp " & totalBelumLunas.ToString("N0", CultureID)

        lblSummaryOmzet.Left = lblSummaryCount.Right + 24
        lblSummaryPiutang.Left = lblSummaryOmzet.Right + 24
    End Sub

    Private Shared Function FormatStatusOrder(status As String) As String
        If String.IsNullOrWhiteSpace(status) Then Return "-"
        Select Case status.Trim().ToLowerInvariant()
            Case "proses" : Return "PROSES"
            Case "selesai" : Return "SELESAI"
            Case "diambil" : Return "DIAMBIL"
            Case "batal" : Return "BATAL"
            Case Else : Return status.Trim().ToUpperInvariant()
        End Select
    End Function

    Private Shared Function FormatStatusBayar(status As String) As String
        If String.IsNullOrWhiteSpace(status) Then Return "-"
        Select Case status.Trim().ToLowerInvariant()
            Case "lunas" : Return "LUNAS"
            Case "cicilan" : Return "CICILAN"
            Case "belum_lunas" : Return "BELUM LUNAS"
            Case Else : Return status.Trim().ToUpperInvariant()
        End Select
    End Function

    Private Sub DgvTransaksi_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 Then Return
        Dim trx = TryCast(dgvTransaksi.Rows(e.RowIndex).Tag, transaksimodel.transaksimdl)
        If trx Is Nothing Then Return

        Dim colName As String = dgvTransaksi.Columns(e.ColumnIndex).Name

        If colName = "colStatus" Then
            e.CellStyle.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
            Select Case If(trx.Status, String.Empty).Trim().ToLowerInvariant()
                Case "proses"
                    e.CellStyle.BackColor = Color.FromArgb(237, 233, 254)
                    e.CellStyle.ForeColor = Color.FromArgb(108, 60, 233)
                Case "selesai"
                    e.CellStyle.BackColor = Color.FromArgb(219, 234, 254)
                    e.CellStyle.ForeColor = Color.FromArgb(30, 64, 175)
                Case "diambil"
                    e.CellStyle.BackColor = Color.FromArgb(209, 250, 229)
                    e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70)
                Case "batal"
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27)
            End Select
        ElseIf colName = "colBayar" Then
            e.CellStyle.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
            Select Case If(trx.Status_pembayaran, String.Empty).Trim().ToLowerInvariant()
                Case "lunas"
                    e.CellStyle.BackColor = Color.FromArgb(209, 250, 229)
                    e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70)
                Case "cicilan"
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199)
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14)
                Case "belum_lunas"
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27)
            End Select
        ElseIf colName = "colTotal" Then
            e.CellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        End If
    End Sub

End Class