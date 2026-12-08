Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization

Public Class DialogBeliStok

    Public Event SelesaiPembelian(tersimpan As Boolean)

    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")
    Private Shared ReadOnly WarnaTeal As Color = Color.FromArgb(14, 107, 134)
    Private Shared ReadOnly WarnaBorder As Color = Color.FromArgb(226, 232, 240)
    Private Shared ReadOnly WarnaGaris As Color = Color.FromArgb(241, 245, 249)
    Private Shared ReadOnly WarnaBgAbu As Color = Color.FromArgb(248, 250, 252)
    Private Shared ReadOnly TeksUtama As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly TeksSedang As Color = Color.FromArgb(71, 85, 105)
    Private Shared ReadOnly TeksRedup As Color = Color.FromArgb(148, 163, 184)
    Private Shared ReadOnly HijauTeks As Color = Color.FromArgb(6, 95, 70)
    Private Shared ReadOnly KuningTeks As Color = Color.FromArgb(146, 64, 14)

    Private Structure BarisInputPembelian
        Public PanelBaris As Panel
        Public CmbBahan As ComboBox
        Public PnlJumlahWrap As Panel
        Public TxtJumlah As TextBox
        Public LblSatuan As Label
        Public PnlHargaWrap As Panel
        Public TxtHargaSatuan As TextBox
        Public LblSubtotal As Label
        Public BtnHapus As Button
    End Structure

    Private ReadOnly _daftarStok As List(Of StokModel.BarangStokItem)
    Private ReadOnly _idUserAktif As Integer
    Private ReadOnly _idStokAwal As Integer?
    Private ReadOnly _barisList As New List(Of BarisInputPembelian)()

    Public Sub New(daftarStok As List(Of StokModel.BarangStokItem),
                   idUserAktif As Integer,
                   Optional idStokAwal As Integer? = Nothing)
        InitializeComponent()

        _daftarStok = If(daftarStok, New List(Of StokModel.BarangStokItem)())
        _idUserAktif = idUserAktif
        _idStokAwal = idStokAwal

        dtpTanggal.Value = Date.Today
        lnkBreadcrumbStok.LinkColor = TeksSedang
        lnkBreadcrumbStok.ActiveLinkColor = WarnaTeal
        lnkBreadcrumbStok.LinkBehavior = LinkBehavior.HoverUnderline
        lblDicatatOleh.Text = $"Dicatat oleh User {KasirAktif.Namalengkap}"

        TerapkanRegionBulat(pnlKiriCard, 14)
        TerapkanRegionBulat(pnlKananCard, 14)
        UiHelper.TerapkanTombolBulat(btnTambahBahan, 8, WarnaBorder)
        UiHelper.TerapkanTombolBulat(btnSimpan, 10)

        AddHandler pnlKiriCard.Paint, AddressOf KartuCard_Paint
        AddHandler pnlKananCard.Paint, AddressOf KartuCard_Paint
        AddHandler pnlKiriCard.SizeChanged,
            Sub()
                TerapkanRegionBulat(pnlKiriCard, 14)
                pnlKiriCard.Invalidate()
                SesuaikanUkuranBaris()
            End Sub
        AddHandler pnlKananCard.SizeChanged,
            Sub()
                TerapkanRegionBulat(pnlKananCard, 14)
                pnlKananCard.Invalidate()
            End Sub

        AddHandler lnkBreadcrumbStok.LinkClicked, Sub() TutupAtauKembali(False)
        AddHandler dtpTanggal.ValueChanged, Sub() RenderRingkasan()
        AddHandler txtSupplier.TextChanged, Sub() RenderRingkasan()
        AddHandler btnTambahBahan.Click, AddressOf TambahBarisBahan_Click
        AddHandler btnSimpan.Click, AddressOf SimpanPembelian_Click
        AddHandler btnBatal.Click, Sub() TutupAtauKembali(False)

        If _idStokAwal.HasValue AndAlso _daftarStok.Any(Function(s) s.IdStok = _idStokAwal.Value) Then
            TambahBarisBahan(_idStokAwal.Value)
        Else
            TambahBarisBahan(Nothing)
        End If

        RenderRingkasan()
    End Sub

    Private Sub TutupAtauKembali(tersimpan As Boolean)
        RaiseEvent SelesaiPembelian(tersimpan)
        If Me.TopLevel Then
            Me.DialogResult = If(tersimpan, DialogResult.OK, DialogResult.Cancel)

            Me.Close()
        End If
    End Sub

    Private Sub TerapkanRegionBulat(ctrl As Control, radius As Integer)
        If ctrl Is Nothing OrElse ctrl.Width <= 2 OrElse ctrl.Height <= 2 Then Return
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(New Rectangle(0, 0, ctrl.Width, ctrl.Height), radius)
            Dim lama As Region = ctrl.Region
            ctrl.Region = New Region(path)
            If lama IsNot Nothing Then lama.Dispose()
        End Using
    End Sub

    Private Sub KartuCard_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Using path As GraphicsPath = UiHelper.BuatRoundedPath(New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 14),
              pen As New Pen(WarnaBorder, 1.0F)
            g.FillPath(Brushes.White, path)
            g.DrawPath(pen, path)
        End Using
    End Sub

    Private Sub WadahInputGanda_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Using path As GraphicsPath = UiHelper.BuatRoundedPath(New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 8),
              pen As New Pen(WarnaBorder, 1.0F)
            g.DrawPath(pen, path)
        End Using
    End Sub

    Private Sub TambahBarisBahan_Click(sender As Object, e As EventArgs)
        TambahBarisBahan(Nothing)
        RenderRingkasan()
    End Sub

    Private Sub TambahBarisBahan(idStokTerpilih As Integer?)
        Dim idx As Integer = _barisList.Count
        Dim tinggiBaris As Integer = 44
        Dim yPos As Integer = idx * tinggiBaris

        Dim pnlRow As New Panel() With {
            .Location = New Point(0, yPos),
            .Size = New Size(Math.Max(520, pnlBarisBahan.ClientSize.Width - 4), tinggiBaris - 4),
            .BackColor = Color.White
        }

        ' 1. ComboBox Bahan
        Dim cmb As New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 8.75F),
            .Location = New Point(0, 4),
            .Size = New Size(146, 30),
            .DisplayMember = "NamaBarang",
            .ValueMember = "IdStok",
            .DataSource = _daftarStok.ToList()
        }

        ' 2. Wadah Jumlah + Satuan menempel di kanan
        Dim pnlJumlah As New Panel() With {
            .Location = New Point(156, 4),
            .Size = New Size(142, 30),
            .BackColor = Color.White
        }
        AddHandler pnlJumlah.Paint, AddressOf WadahInputGanda_Paint

        Dim txtJumlah As New TextBox() With {
            .BorderStyle = BorderStyle.None,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(10, 7),
            .Size = New Size(82, 16),
            .Text = "1",
            .TextAlign = HorizontalAlignment.Right
        }

        Dim lblSatuan As New Label() With {
            .Font = New Font("Segoe UI", 8.0F),
            .ForeColor = TeksSedang,
            .BackColor = WarnaBgAbu,
            .Location = New Point(96, 2),
            .Size = New Size(44, 26),
            .TextAlign = ContentAlignment.MiddleCenter
        }

        pnlJumlah.Controls.Add(txtJumlah)
        pnlJumlah.Controls.Add(lblSatuan)

        ' 3. Wadah "Rp" di kiri + Harga satuan
        Dim pnlHarga As New Panel() With {
            .Location = New Point(308, 4),
            .Size = New Size(176, 30),
            .BackColor = Color.White
        }
        AddHandler pnlHarga.Paint, AddressOf WadahInputGanda_Paint

        Dim lblRp As New Label() With {
            .Text = "Rp",
            .Font = New Font("Segoe UI", 8.0F),
            .ForeColor = TeksSedang,
            .BackColor = WarnaBgAbu,
            .Location = New Point(2, 2),
            .Size = New Size(30, 26),
            .TextAlign = ContentAlignment.MiddleCenter
        }

        Dim txtHarga As New TextBox() With {
            .BorderStyle = BorderStyle.None,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(38, 7),
            .Size = New Size(128, 16),
            .Text = "0",
            .TextAlign = HorizontalAlignment.Right
        }

        pnlHarga.Controls.Add(lblRp)
        pnlHarga.Controls.Add(txtHarga)

        ' 4. Subtotal & Tombol Hapus
        Dim xSub As Integer = Math.Max(494, pnlRow.Width - 150)
        Dim lblSubtotal As New Label() With {
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = TeksUtama,
            .Location = New Point(xSub, 4),
            .Size = New Size(112, 30),
            .Text = "Rp 0",
            .TextAlign = ContentAlignment.MiddleRight
        }

        Dim btnHapus As New Button() With {
            .Text = "🗑",
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = TeksSedang,
            .BackColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(xSub + 118, 5),
            .Size = New Size(28, 28),
            .Cursor = Cursors.Hand
        }
        btnHapus.FlatAppearance.BorderSize = 0

        If idStokTerpilih.HasValue Then
            cmb.SelectedValue = idStokTerpilih.Value
        ElseIf cmb.Items.Count > 0 Then
            cmb.SelectedIndex = 0
        End If

        Dim itemAwal = TryCast(cmb.SelectedItem, StokModel.BarangStokItem)
        If itemAwal IsNot Nothing Then
            lblSatuan.Text = itemAwal.Satuan
            txtHarga.Text = itemAwal.HargaBeliTerakhir.ToString("0.##", CultureID)
        End If

        Dim rowStruct As New BarisInputPembelian With {
            .PanelBaris = pnlRow,
            .CmbBahan = cmb,
            .PnlJumlahWrap = pnlJumlah,
            .TxtJumlah = txtJumlah,
            .LblSatuan = lblSatuan,
            .PnlHargaWrap = pnlHarga,
            .TxtHargaSatuan = txtHarga,
            .LblSubtotal = lblSubtotal,
            .BtnHapus = btnHapus
        }

        AddHandler cmb.SelectedIndexChanged,
            Sub()
                Dim sel = TryCast(cmb.SelectedItem, StokModel.BarangStokItem)
                lblSatuan.Text = If(sel IsNot Nothing, sel.Satuan, "")
                If sel IsNot Nothing Then
                    txtHarga.Text = sel.HargaBeliTerakhir.ToString("0.##", CultureID)
                End If
                HitungUlangBaris(rowStruct)
                RenderRingkasan()
            End Sub

        AddHandler txtJumlah.TextChanged,
            Sub()
                HitungUlangBaris(rowStruct)
                RenderRingkasan()
            End Sub

        AddHandler txtHarga.TextChanged,
            Sub()
                HitungUlangBaris(rowStruct)
                RenderRingkasan()
            End Sub

        AddHandler btnHapus.Click,
            Sub()
                If _barisList.Count <= 1 Then
                    MessageBox.Show("Minimal harus ada 1 baris bahan yang dibeli.", "Info",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                pnlBarisBahan.Controls.Remove(pnlRow)
                _barisList.Remove(rowStruct)
                SusunUlangBaris()
                RenderRingkasan()
            End Sub

        pnlRow.Controls.Add(cmb)
        pnlRow.Controls.Add(pnlJumlah)
        pnlRow.Controls.Add(pnlHarga)
        pnlRow.Controls.Add(lblSubtotal)
        pnlRow.Controls.Add(btnHapus)

        _barisList.Add(rowStruct)
        pnlBarisBahan.Controls.Add(pnlRow)
        HitungUlangBaris(rowStruct)
    End Sub

    Private Sub SesuaikanUkuranBaris()
        If _barisList.Count = 0 Then Return
        Dim lebarWadah As Integer = Math.Max(520, pnlBarisBahan.ClientSize.Width - 4)
        For Each r In _barisList
            r.PanelBaris.Width = lebarWadah
            Dim xSub As Integer = Math.Max(494, lebarWadah - 150)
            r.LblSubtotal.Location = New Point(xSub, 4)
            r.BtnHapus.Location = New Point(xSub + 118, 5)
        Next
    End Sub

    Private Sub SusunUlangBaris()
        For i As Integer = 0 To _barisList.Count - 1
            _barisList(i).PanelBaris.Location = New Point(0, i * 44)
        Next
    End Sub

    Private Sub HitungUlangBaris(row As BarisInputPembelian)
        Dim qtyVal As Decimal = ParseAngka(row.TxtJumlah.Text)
        Dim hargaVal As Decimal = ParseAngka(row.TxtHargaSatuan.Text)
        Dim subtotal As Decimal = Math.Max(0D, qtyVal) * Math.Max(0D, hargaVal)
        row.LblSubtotal.Text = FormatRupiah(subtotal)
    End Sub

    Private Sub RenderRingkasan()
        pnlRingkasanKonten.Controls.Clear()

        Dim y As Integer = 0
        Dim w As Integer = pnlRingkasanKonten.ClientSize.Width
        Dim supplierText As String = If(String.IsNullOrWhiteSpace(txtSupplier.Text), "-", txtSupplier.Text.Trim())

        Dim agregatQty = New Dictionary(Of Integer, (Item As StokModel.BarangStokItem, TambahQty As Decimal, Subtotal As Decimal))()
        Dim totalBelanja As Decimal = 0D

        For Each row In _barisList
            Dim bahan = TryCast(row.CmbBahan.SelectedItem, StokModel.BarangStokItem)
            If bahan Is Nothing Then Continue For
            Dim qtyVal As Decimal = Math.Max(0D, ParseAngka(row.TxtJumlah.Text))
            Dim hargaVal As Decimal = Math.Max(0D, ParseAngka(row.TxtHargaSatuan.Text))
            Dim subVal As Decimal = qtyVal * hargaVal
            totalBelanja += subVal

            If agregatQty.ContainsKey(bahan.IdStok) Then
                Dim existing = agregatQty(bahan.IdStok)
                agregatQty(bahan.IdStok) = (bahan, existing.TambahQty + qtyVal, existing.Subtotal + subVal)
            Else
                agregatQty(bahan.IdStok) = (bahan, qtyVal, subVal)
            End If
        Next

        TambahBarisRingkasan("Tanggal", dtpTanggal.Value.ToString("d MMM yyyy", CultureID), y, w)
        y += 22
        TambahBarisRingkasan("Supplier / toko", supplierText, y, w)
        y += 22
        TambahBarisRingkasan("Jumlah bahan", $"{agregatQty.Count} jenis", y, w)
        y += 28

        pnlRingkasanKonten.Controls.Add(New Panel() With {
            .BackColor = WarnaGaris,
            .Location = New Point(0, y),
            .Size = New Size(w, 1)
        })
        y += 12

        Dim lblTotalJdl As New Label() With {
            .Text = "Total",
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = TeksUtama,
            .Location = New Point(0, y + 5),
            .AutoSize = True
        }
        Dim lblTotalVal As New Label() With {
            .Text = FormatRupiah(totalBelanja),
            .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold),
            .ForeColor = TeksUtama,
            .Location = New Point(76, y),
            .Size = New Size(w - 76, 26),
            .TextAlign = ContentAlignment.MiddleRight
        }
        pnlRingkasanKonten.Controls.Add(lblTotalJdl)
        pnlRingkasanKonten.Controls.Add(lblTotalVal)
        y += 36

        Dim lblSimJudul As New Label() With {
            .Text = "STOK SETELAH DISIMPAN",
            .Font = New Font("Segoe UI", 7.25F, FontStyle.Bold),
            .ForeColor = TeksRedup,
            .Location = New Point(0, y),
            .AutoSize = True
        }
        pnlRingkasanKonten.Controls.Add(lblSimJudul)
        y += 20

        Dim semuaKembaliAman As Boolean = (agregatQty.Count > 0)
        For Each kvp In agregatQty.Values
            Dim stokBaru As Decimal = kvp.Item.Qty + kvp.TambahQty
            If stokBaru < kvp.Item.MinStok Then semuaKembaliAman = False

            Dim lblNama As New Label() With {
                .Text = kvp.Item.NamaBarang,
                .Font = New Font("Segoe UI", 8.25F),
                .ForeColor = TeksUtama,
                .Location = New Point(0, y),
                .Size = New Size(124, 18)
            }
            Dim lblProyeksi As New Label() With {
                .Text = $"{FormatAngka(kvp.Item.Qty)} → {FormatAngka(stokBaru)} {kvp.Item.Satuan}",
                .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
                .ForeColor = TeksUtama,
                .Location = New Point(124, y),
                .Size = New Size(w - 124, 18),
                .TextAlign = ContentAlignment.MiddleRight
            }
            pnlRingkasanKonten.Controls.Add(lblNama)
            pnlRingkasanKonten.Controls.Add(lblProyeksi)
            y += 20
        Next

        If agregatQty.Count > 0 Then
            Dim lblKetStatus As New Label() With {
                .Text = If(semuaKembaliAman,
                           "Semuanya memenuhi / di atas batas minimum.",
                           "Masih ada bahan di bawah batas minimum."),
                .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
                .ForeColor = If(semuaKembaliAman, HijauTeks, KuningTeks),
                .Location = New Point(0, y + 4),
                .Size = New Size(w, 20)
            }
            pnlRingkasanKonten.Controls.Add(lblKetStatus)
            y += 26
        End If

        ' Rapikan tinggi panel ringkasan & posisi tombol di bawahnya
        pnlRingkasanKonten.Height = Math.Max(140, y + 4)
        Dim yTombol As Integer = pnlRingkasanKonten.Bottom + 14
        btnSimpan.Top = yTombol
        btnBatal.Top = btnSimpan.Bottom + 8
        lblDicatatOleh.Top = btnBatal.Bottom + 6
        pnlKananCard.Height = lblDicatatOleh.Bottom + 18
        TerapkanRegionBulat(pnlKananCard, 14)
        pnlKananCard.Invalidate()
    End Sub

    Private Sub TambahBarisRingkasan(labelKiri As String, nilaiKanan As String, y As Integer, w As Integer)
        pnlRingkasanKonten.Controls.Add(New Label() With {
            .Text = labelKiri,
            .Font = New Font("Segoe UI", 8.25F),
            .ForeColor = TeksSedang,
            .Location = New Point(0, y),
            .Size = New Size(112, 18)
        })
        pnlRingkasanKonten.Controls.Add(New Label() With {
            .Text = nilaiKanan,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = TeksUtama,
            .Location = New Point(112, y),
            .Size = New Size(w - 112, 18),
            .TextAlign = ContentAlignment.MiddleRight
        })
    End Sub

    Private Sub SimpanPembelian_Click(sender As Object, e As EventArgs)
        Dim itemsInput As New List(Of StokModel.ItemPembelianInput)()

        For Each row In _barisList
            Dim bahan = TryCast(row.CmbBahan.SelectedItem, StokModel.BarangStokItem)
            If bahan Is Nothing Then Continue For

            Dim qtyVal As Decimal = ParseAngka(row.TxtJumlah.Text)
            Dim hargaVal As Decimal = ParseAngka(row.TxtHargaSatuan.Text)

            If qtyVal <= 0D Then
                MessageBox.Show($"Jumlah beli untuk '{bahan.NamaBarang}' harus lebih dari 0.",
                                "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                row.TxtJumlah.Focus()
                Return
            End If

            If hargaVal < 0D Then
                MessageBox.Show($"Harga satuan untuk '{bahan.NamaBarang}' tidak boleh negatif.",
                                "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                row.TxtHargaSatuan.Focus()
                Return
            End If

            itemsInput.Add(New StokModel.ItemPembelianInput() With {
                .IdStok = bahan.IdStok,
                .NamaBarang = bahan.NamaBarang,
                .Qty = qtyVal,
                .HargaSatuan = hargaVal
            })
        Next

        If itemsInput.Count = 0 Then
            MessageBox.Show("Pilih minimal satu bahan untuk dicatat.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            btnSimpan.Enabled = False
            Dim sukses As Boolean = StokDAO.SimpanPembelianMultiItem(
                dtpTanggal.Value,
                txtSupplier.Text,
                _idUserAktif,
                itemsInput
            )

            If sukses Then
                TutupAtauKembali(True)
            End If
        Catch ex As Exception
            MessageBox.Show($"Gagal menyimpan pembelian stok:{Environment.NewLine}{ex.Message}",
                            "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnSimpan.Enabled = True
        End Try
    End Sub

    Private Shared Function ParseAngka(teks As String) As Decimal
        If String.IsNullOrWhiteSpace(teks) Then Return 0D
        Dim bersih As String = teks.Trim().Replace(" ", "")
        If bersih.Contains(",") AndAlso bersih.Contains(".") Then
            bersih = bersih.Replace(".", "").Replace(",", ".")
        ElseIf bersih.Contains(",") Then
            bersih = bersih.Replace(",", ".")
        End If

        Dim hasil As Decimal
        If Decimal.TryParse(bersih, NumberStyles.Any, CultureInfo.InvariantCulture, hasil) Then
            Return hasil
        End If
        Return 0D
    End Function

    Private Shared Function FormatAngka(nilai As Decimal) As String
        Return nilai.ToString("0.###", CultureID)
    End Function

    Private Shared Function FormatRupiah(nilai As Decimal) As String
        Return "Rp " & Math.Round(nilai).ToString("N0", CultureID)
    End Function

    Private Sub DialogBeliStok_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class