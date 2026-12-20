Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Numerics

Public Class FormInputLayanan

    Private Const RADIUS_TOMBOL As Integer = 10
    Private Const RADIUS_PANEL As Integer = 12
    Private Shared ReadOnly CultureID As New CultureInfo("id-ID")

    Private NotInheritable Class TemaForm
        Public Shared ReadOnly Ungu As Color = Color.FromArgb(79, 70, 229)
        Public Shared ReadOnly UnguGelap As Color = Color.FromArgb(67, 56, 202)

        ' Warna panel express saat AKTIF
        Public Shared ReadOnly UnguPanelBg As Color = Color.FromArgb(245, 243, 255)
        Public Shared ReadOnly UnguPanelBorder As Color = Color.FromArgb(221, 214, 254)

        ' Warna panel express saat NONAKTIF / PUDAR (Disabled UX)
        Public Shared ReadOnly DisabledPanelBg As Color = Color.FromArgb(248, 250, 252)
        Public Shared ReadOnly DisabledPanelBorder As Color = Color.FromArgb(226, 232, 240)
        Public Shared ReadOnly DisabledInputBg As Color = Color.FromArgb(241, 245, 249)
        Public Shared ReadOnly DisabledTeks As Color = Color.FromArgb(148, 163, 184)

        Public Shared ReadOnly AbuBorder As Color = Color.FromArgb(226, 232, 240)
        Public Shared ReadOnly TeksUtama As Color = Color.FromArgb(15, 23, 42)
        Public Shared ReadOnly TeksSedang As Color = Color.FromArgb(71, 85, 105)
        Public Shared ReadOnly TeksRedup As Color = Color.FromArgb(148, 163, 184)
        Public Shared ReadOnly OranyeLepas As Color = Color.FromArgb(217, 119, 6)

        Public Shared ReadOnly FontInput As Font = New Font("Segoe UI", 9.25F, FontStyle.Regular)
        Public Shared ReadOnly FontSatuan As Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        Public Shared ReadOnly FontLepas As Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
    End Class

    Private ReadOnly _itemEdit As LayananModel.LayananItemModel
    Private _daftarMasterBahan As New List(Of BahanStokOption)()

    Private Class BahanStokOption
        Public Property IdBahan As Integer
        Public Property NamaBahan As String
        Public Property Satuan As String

        Public Overrides Function ToString() As String
            Return NamaBahan
        End Function
    End Class

    Private Class BarisBahanRow
        Public Property PanelBaris As Panel
        Public Property ComboBahan As ComboBox
        Public Property TextJumlah As TextBox
        Public Property LabelSatuan As Label
        Public Property LinkLepas As Label
    End Class

    Private ReadOnly _barisBahan As New List(Of BarisBahanRow)()

    Public Sub New(Optional item As LayananModel.LayananItemModel = Nothing)
        InitializeComponent()
        _itemEdit = item
    End Sub

    Private Sub FormInputLayanan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AturTampilanDasar()
        MuatPilihanDropdown()
        MuatMasterBahanStok()

        If _itemEdit Is Nothing Then
            ' MODE TAMBAH
            lblJudulForm.Text = "Tambah layanan"
            lblSubjudulForm.Text = "Tambahkan jenis layanan baru, tarif reguler, opsi express, dan bahan stok."
            chkAktif.Checked = True
            chkExpress.Checked = False
            txtHargaReguler.Text = FormatRupiah(0D)
            txtEstimasiHari.Text = "1"
            txtTambahanExpress.Text = FormatRupiah(0D)
            txtDurasiExpress.Text = "0"
            TambahBarisBahan()
        Else
            ' MODE UBAH
            lblJudulForm.Text = "Ubah layanan"
            lblSubjudulForm.Text = "Perubahan harga, durasi, status, dan bahan dicatat di Log Aktivitas."
            IsiDataDariItem(_itemEdit)
        End If

        PerbaruiStatusPanelExpress()
    End Sub

    ' ------------------------------------------------------------------
    ' Inisialisasi tampilan & pilihan dropdown
    ' ------------------------------------------------------------------
    Private Sub AturTampilanDasar()
        UiHelper.TerapkanTombolBulat(btnSimpan, RADIUS_TOMBOL)
        UiHelper.TerapkanTombolBulat(btnBatal, RADIUS_TOMBOL, TemaForm.AbuBorder)
    End Sub

    Private Sub MuatPilihanDropdown()
        cmbKategori.Items.Clear()
        cmbKategori.Items.AddRange(New Object() {"Kiloan", "Satuan", "Luas", "Lainnya"})

        cmbSatuan.Items.Clear()
        cmbSatuan.Items.AddRange(New Object() {"kg", "pcs", "m2", "pasang", "set"})
    End Sub

    Private Sub MuatMasterBahanStok()
        'TO DO: melakukan query ke database untuk mengambil daftar bahan stok aktif
        _daftarMasterBahan.Clear()
        For Each s In LayananDAO.AmbilDaftarStokAktif()
            _daftarMasterBahan.Add(New BahanStokOption With {
            .IdBahan = s.IdStok,
            .NamaBahan = s.NamaBarang,
            .Satuan = s.Satuan
        })
        Next
    End Sub

    ' ------------------------------------------------------------------
    ' Isi data saat Mode Ubah
    ' ------------------------------------------------------------------
    Private Sub IsiDataDariItem(item As LayananModel.LayananItemModel)
        txtNamaLayanan.Text = item.NamaLayanan

        If Not String.IsNullOrWhiteSpace(item.Kategori) Then
            Dim idxKat As Integer = cmbKategori.FindStringExact(item.Kategori)
            If idxKat >= 0 Then
                cmbKategori.SelectedIndex = idxKat
            Else
                cmbKategori.Text = item.Kategori
            End If
        End If

        If Not String.IsNullOrWhiteSpace(item.Unit) Then
            Dim idxSat As Integer = cmbSatuan.FindStringExact(item.Unit)
            If idxSat >= 0 Then
                cmbSatuan.SelectedIndex = idxSat
            Else
                cmbSatuan.Text = item.Unit
            End If
        End If

        txtHargaReguler.Text = FormatRupiah(item.Harga)
        txtEstimasiHari.Text = Math.Max(0, item.EstimasiHari).ToString(CultureID)

        chkExpress.Checked = item.IsExpress
        If item.IsExpress Then
            Dim selisih As Decimal = If(item.HargaExpress.HasValue,
                                    Math.Max(0D, item.HargaExpress.Value - item.Harga),
                                    0D)
            txtTambahanExpress.Text = FormatRupiah(selisih)
            txtDurasiExpress.Text = If(item.EstimasiExpressHari.HasValue,
                                   Math.Max(0, item.EstimasiExpressHari.Value).ToString(CultureID),
                                   "0")
        Else
            txtTambahanExpress.Text = FormatRupiah(0D)
            txtDurasiExpress.Text = "0"
        End If

        chkAktif.Checked = item.IsActive

        ' Bersihkan baris bahan sebelumnya lalu muat relasi bahan dari database
        For Each b In _barisBahan
            If b.PanelBaris IsNot Nothing AndAlso Not b.PanelBaris.IsDisposed Then
                b.PanelBaris.Dispose()
            End If
        Next
        _barisBahan.Clear()
        flpBahanStok.Controls.Clear()

        Dim daftarBahan As List(Of LayananModel.LayananBahanItemModel) = LayananDAO.AmbilBahanByLayanan(item.IdLayanan)
        For Each b In daftarBahan
            TambahBarisBahan(b.IdStok, b.QtyPerUnit)
        Next

        If _barisBahan.Count = 0 Then
            TambahBarisBahan()
        End If
    End Sub

    ' ------------------------------------------------------------------
    ' Logika CheckBox Express (Visual pudar saat nonaktif, cerah saat aktif)
    ' ------------------------------------------------------------------
    Private Sub chkExpress_CheckedChanged(sender As Object, e As EventArgs) Handles chkExpress.CheckedChanged
        PerbaruiStatusPanelExpress()
    End Sub

    Private Sub PerbaruiStatusPanelExpress()
        Dim aktif As Boolean = chkExpress.Checked

        ' Tetap terlihat (Visible = True), tapi disabled & warnanya dibuat pudar
        pnlExpressDetail.Visible = True
        pnlExpressDetail.Enabled = aktif

        If aktif Then
            lblJdlHargaExp.ForeColor = TemaForm.TeksSedang
            lblJdlDurasiExp.ForeColor = TemaForm.TeksSedang
            lblSatuanDurasiExp.ForeColor = TemaForm.TeksSedang

            txtTambahanExpress.BackColor = Color.White
            txtTambahanExpress.ForeColor = TemaForm.TeksUtama
            txtDurasiExpress.BackColor = Color.White
            txtDurasiExpress.ForeColor = TemaForm.TeksUtama

            If String.IsNullOrWhiteSpace(txtTambahanExpress.Text) Then
                txtTambahanExpress.Text = FormatRupiah(0D)
            End If
        Else
            lblJdlHargaExp.ForeColor = TemaForm.DisabledTeks
            lblJdlDurasiExp.ForeColor = TemaForm.DisabledTeks
            lblSatuanDurasiExp.ForeColor = TemaForm.DisabledTeks

            txtTambahanExpress.BackColor = TemaForm.DisabledInputBg
            txtTambahanExpress.ForeColor = TemaForm.DisabledTeks
            txtDurasiExpress.BackColor = TemaForm.DisabledInputBg
            txtDurasiExpress.ForeColor = TemaForm.DisabledTeks

            txtTambahanExpress.Text = FormatRupiah(0D)
            txtDurasiExpress.Text = "0"
        End If

        pnlExpressDetail.Invalidate()
    End Sub

    Private Sub pnlExpressDetail_Paint(sender As Object, e As PaintEventArgs) Handles pnlExpressDetail.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim aktif As Boolean = chkExpress.Checked
        Dim warnaBg As Color = If(aktif, TemaForm.UnguPanelBg, TemaForm.DisabledPanelBg)
        Dim warnaBorder As Color = If(aktif, TemaForm.UnguPanelBorder, TemaForm.DisabledPanelBorder)

        Dim rect As New Rectangle(0, 0, pnlExpressDetail.Width - 1, pnlExpressDetail.Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, RADIUS_PANEL)
            Using br As New SolidBrush(warnaBg)
                g.FillPath(br, path)
            End Using
            Using pen As New Pen(warnaBorder, 1.0F)
                g.DrawPath(pen, path)
            End Using
        End Using
    End Sub

    ' ------------------------------------------------------------------
    ' Baris dinamis "Bahan stok yang dipakai"
    ' ------------------------------------------------------------------
    Private Sub lnkTambahBahan_Click(sender As Object, e As EventArgs) Handles lnkTambahBahan.Click
        TambahBarisBahan()
    End Sub

    Private Sub TambahBarisBahan(Optional idBahanTerpilih As Integer? = Nothing,
                                 Optional jumlahPakai As Decimal? = Nothing)
        Dim pnlBaris As New Panel With {
            .Width = Math.Max(300, flpBahanStok.ClientSize.Width - 8),
            .Height = 40,
            .Margin = New Padding(0, 0, 0, 8),
            .BackColor = Color.Transparent
        }

        Dim lebarLepas As Integer = 52
        Dim lebarSatuan As Integer = 48
        Dim lebarJumlah As Integer = 74
        Dim jarak As Integer = 8
        Dim lebarCombo As Integer = Math.Max(120, pnlBaris.Width - lebarLepas - lebarSatuan - lebarJumlah - (jarak * 3))

        Dim cmbBahan As New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = TemaForm.FontInput,
            .ForeColor = TemaForm.TeksUtama,
            .Location = New Point(0, 4),
            .Size = New Size(lebarCombo, 32)
        }
        For Each opt In _daftarMasterBahan
            cmbBahan.Items.Add(opt)
        Next

        Dim txtJumlah As New TextBox With {
            .Font = TemaForm.FontInput,
            .ForeColor = TemaForm.TeksUtama,
            .Location = New Point(cmbBahan.Right + jarak, 5),
            .Size = New Size(lebarJumlah, 30),
            .TextAlign = HorizontalAlignment.Center,
            .Text = If(jumlahPakai.HasValue, jumlahPakai.Value.ToString("0.##", CultureID), "0,00")
        }

        Dim lblSatuan As New Label With {
            .Font = TemaForm.FontSatuan,
            .ForeColor = TemaForm.TeksSedang,
            .Location = New Point(txtJumlah.Right + jarak, 10),
            .Size = New Size(lebarSatuan, 22),
            .Text = "liter"
        }

        Dim lblLepas As New Label With {
            .Font = TemaForm.FontLepas,
            .ForeColor = TemaForm.OranyeLepas,
            .Cursor = Cursors.Hand,
            .Location = New Point(lblSatuan.Right + jarak, 10),
            .Size = New Size(lebarLepas, 22),
            .Text = "Lepas",
            .TextAlign = ContentAlignment.MiddleRight
        }

        Dim rowObj As New BarisBahanRow With {
            .PanelBaris = pnlBaris,
            .ComboBahan = cmbBahan,
            .TextJumlah = txtJumlah,
            .LabelSatuan = lblSatuan,
            .LinkLepas = lblLepas
        }

        AddHandler cmbBahan.SelectedIndexChanged,
            Sub(s, ev)
                Dim terpilih = TryCast(cmbBahan.SelectedItem, BahanStokOption)
                lblSatuan.Text = If(terpilih IsNot Nothing, terpilih.Satuan, "")
            End Sub

        AddHandler lblLepas.Click,
            Sub(s, ev)
                HapusBarisBahan(rowObj)
            End Sub

        pnlBaris.Controls.AddRange(New Control() {cmbBahan, txtJumlah, lblSatuan, lblLepas})
        flpBahanStok.Controls.Add(pnlBaris)
        _barisBahan.Add(rowObj)

        If idBahanTerpilih.HasValue Then
            For i As Integer = 0 To cmbBahan.Items.Count - 1
                Dim opt = TryCast(cmbBahan.Items(i), BahanStokOption)
                If opt IsNot Nothing AndAlso opt.IdBahan = idBahanTerpilih.Value Then
                    cmbBahan.SelectedIndex = i
                    Exit For
                End If
            Next
        ElseIf cmbBahan.Items.Count > 0 Then
            cmbBahan.SelectedIndex = 0
        End If
    End Sub

    Private Sub HapusBarisBahan(rowObj As BarisBahanRow)
        _barisBahan.Remove(rowObj)
        flpBahanStok.Controls.Remove(rowObj.PanelBaris)
        rowObj.PanelBaris.Dispose()
    End Sub

    ' ------------------------------------------------------------------
    ' Validasi & Simpan
    ' ------------------------------------------------------------------
    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim namaLayanan As String = txtNamaLayanan.Text.Trim()
        If String.IsNullOrWhiteSpace(namaLayanan) Then
            MessageBox.Show("Nama layanan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaLayanan.Focus()
            Return
        End If

        Dim hargaReguler As Decimal
        If Not CobaParseRupiah(txtHargaReguler.Text, hargaReguler) OrElse hargaReguler < 0D Then
            MessageBox.Show("Harga per satuan tidak valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaReguler.Focus()
            Return
        End If

        Dim estimasiHari As Integer
        If Not Integer.TryParse(txtEstimasiHari.Text.Trim(), NumberStyles.Integer, CultureID, estimasiHari) OrElse estimasiHari < 0 Then
            MessageBox.Show("Estimasi durasi harus berupa angka hari yang valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEstimasiHari.Focus()
            Return
        End If

        Dim isExpress As Boolean = chkExpress.Checked
        Dim hargaExpress As Decimal? = Nothing
        Dim durasiExpress As Integer? = Nothing

        If isExpress Then
            Dim tambahan As Decimal
            If Not CobaParseRupiah(txtTambahanExpress.Text, tambahan) OrElse tambahan < 0D Then
                MessageBox.Show("Tambahan harga express tidak valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtTambahanExpress.Focus()
                Return
            End If

            Dim durasiExp As Integer
            If Not Integer.TryParse(txtDurasiExpress.Text.Trim(), NumberStyles.Integer, CultureID, durasiExp) OrElse durasiExp < 0 Then
                MessageBox.Show("Durasi express harus berupa angka (>= 0).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDurasiExpress.Focus()
                Return
            End If

            hargaExpress = hargaReguler + tambahan
            durasiExpress = durasiExp
        End If

        ' Validasi & kumpulkan bahan stok dari baris dinamis di form
        Dim daftarSimpanBahan As New List(Of LayananModel.LayananBahanItemModel)()
        Dim bahanDipilihIds As New HashSet(Of Integer)()

        For Each b In _barisBahan
            Dim opt = TryCast(b.ComboBahan.SelectedItem, BahanStokOption)
            If opt Is Nothing Then Continue For

            If bahanDipilihIds.Contains(opt.IdBahan) Then
                MessageBox.Show($"Bahan ""{opt.NamaBahan}"" dipilih lebih dari satu kali.", "Validasi Bahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                b.ComboBahan.Focus()
                Return
            End If
            bahanDipilihIds.Add(opt.IdBahan)

            Dim jumlah As Decimal
            If Not Decimal.TryParse(b.TextJumlah.Text.Trim(), NumberStyles.Number, CultureID, jumlah) OrElse jumlah <= 0D Then
                MessageBox.Show($"Jumlah pemakaian untuk ""{opt.NamaBahan}"" harus lebih dari 0.", "Validasi Bahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                b.TextJumlah.Focus()
                Return
            End If

            daftarSimpanBahan.Add(New LayananModel.LayananBahanItemModel With {
            .IdStok = opt.IdBahan,
            .NamaBarang = opt.NamaBahan,
            .Satuan = opt.Satuan,
            .QtyPerUnit = jumlah
        })
        Next

        Dim dataSimpan As New LayananModel.LayananItemModel With {
        .IdLayanan = If(_itemEdit IsNot Nothing, _itemEdit.IdLayanan, 0),
        .NamaLayanan = namaLayanan,
        .Unit = If(cmbSatuan.SelectedItem IsNot Nothing, cmbSatuan.SelectedItem.ToString(), cmbSatuan.Text.Trim()),
        .Harga = hargaReguler,
        .EstimasiHari = estimasiHari,
        .IsExpress = isExpress,
        .HargaExpress = hargaExpress,
        .EstimasiExpressHari = durasiExpress,
        .IsActive = chkAktif.Checked
    }

        Try
            Dim berhasil As Boolean
            If _itemEdit Is Nothing Then
                berhasil = LayananDAO.TambahLayanan(dataSimpan)
            Else
                berhasil = LayananDAO.PerbaruiLayanan(dataSimpan)
            End If

            If berhasil Then
                Dim targetId As Integer = dataSimpan.IdLayanan
                If _itemEdit Is Nothing Then
                    targetId = LayananDAO.AmbilIdLayananByNama(dataSimpan.NamaLayanan)
                    dataSimpan.IdLayanan = targetId
                End If

                If targetId > 0 Then
                    LayananDAO.SimpanBahanLayanan(targetId, daftarSimpanBahan)
                End If

                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                MessageBox.Show("Data layanan tidak tersimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Gagal menyimpan layanan: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Function FormatRupiah(nilai As Decimal) As String
        Return "Rp " & Math.Round(nilai).ToString("N0", CultureID)
    End Function

    Private Shared Function CobaParseRupiah(teks As String, ByRef hasil As Decimal) As Boolean
        If String.IsNullOrWhiteSpace(teks) Then
            hasil = 0D
            Return True
        End If

        Dim bersih As String = Global.Microsoft.VisualBasic.Strings.Replace(teks, "Rp", "", Compare:=CompareMethod.Text).
                                    Replace(".", "").
                                    Trim()
        Return Decimal.TryParse(bersih, NumberStyles.Number, CultureID, hasil)
    End Function

End Class