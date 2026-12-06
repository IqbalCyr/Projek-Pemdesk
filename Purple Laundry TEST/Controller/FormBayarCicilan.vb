#Disable Warning WFO1000
' ============================================================================
'  FormBayarCicilan.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 12)
'  Isi : dialog modal pelunasan / cicilan (HANDOFF 6.6), dibangun lewat kode (K2),
'        gaya overlay seperti FormStrukNota (A43). Pesan kesalahan = label di dalam
'        dialog (K11: tanpa MsgBox). Di akhir berkas: Partial Class Transaksi berisi
'        implementasi titik sambung BukaDialogBayar, dan Friend Module TrxBayarTeks
'        (teks/aturan murni + uji).
'  Butuh : TrxModels.vb, TrxHelper.vb, TrxKontrolUi.vb (TrxKartu, TrxTombol, TrxKotakAngka),
'          TrxRepository.vb (GetTransaksi), TrxRepository.Tulis.vb (CatatPembayaran),
'          Sesi.vb (KasirAktif), Transaksi.vb (TampilkanToast, PerbaruiBadgeWa),
'          FormStrukNota.vb (TampilkanStruk; deklarasi BukaDialogBayar),
'          Transaksi.Daftar.vb (MuatUlangDaftar).
'  Catatan desain (lihat HANDOFF.md: K11, K12, A26, A43-A45, A51):
'    - pembayaran.jumlah = uang DITERIMA (K12); kembalian hanya untuk tunai.
'    - Non-tunai tidak boleh melebihi sisa (A26): jumlah dikoreksi ke sisa saat kotak
'      dikonfirmasi / metode diganti, dan ditolak lagi saat simpan bila masih melebihi.
'    - Status akhir pembayaran dihitung repository (kumulatif), dialog hanya menampilkan perkiraan.
'    - Hanya teks ASCII di berkas ini; karakter khusus lewat ChrW.
' ============================================================================
Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Globalization
Imports System.Text
Imports System.Windows.Forms

''' <summary>
''' Dialog "Input Pelunasan / Cicilan". Pemakaian:
'''   Using dlg As New FormBayarCicilan(noNota) : dlg.ShowDialog(TopLevelControl)
''' Setelah ShowDialog, pemanggil membaca Berhasil dan JumlahDibayar.
''' </summary>
<DesignerCategory("Code")>
Friend Class FormBayarCicilan
    Inherits Form

    ' ------------------------------------------------------------------ Karakter non-ASCII
    Private Shared ReadOnly TandaKali As String = ChrW(&HD7)

    ' ------------------------------------------------------------------ Palet (A1, 6.9)
    Private Shared ReadOnly PalAksen As Color = Color.FromArgb(13, 115, 119)
    Private Shared ReadOnly PalLatar As Color = Color.FromArgb(248, 250, 252)
    Private Shared ReadOnly PalTepi As Color = Color.FromArgb(226, 232, 240)
    Private Shared ReadOnly PalTeks As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly PalRedup As Color = Color.FromArgb(100, 116, 139)
    Private Shared ReadOnly PalHijauLatar As Color = Color.FromArgb(209, 250, 229)
    Private Shared ReadOnly PalHijauTepi As Color = Color.FromArgb(167, 243, 208)
    Private Shared ReadOnly PalHijauTeks As Color = Color.FromArgb(4, 120, 87)
    Private Shared ReadOnly PalKuningLatar As Color = Color.FromArgb(254, 243, 199)
    Private Shared ReadOnly PalKuningTepi As Color = Color.FromArgb(253, 230, 138)
    Private Shared ReadOnly PalKuningTeks As Color = Color.FromArgb(146, 64, 14)
    Private Shared ReadOnly PalMerahTeks As Color = Color.FromArgb(190, 18, 60)
    Private Shared ReadOnly PalAbuLatar As Color = Color.FromArgb(241, 245, 249)
    Private Shared ReadOnly PalAbuTepi As Color = Color.FromArgb(203, 213, 225)
    Private Shared ReadOnly PalAbuTeks As Color = Color.FromArgb(71, 85, 105)

    ' ------------------------------------------------------------------ Keadaan
    Private ReadOnly _noNota As String
    Private _trx As TransaksiItem
    Private _sisa As Decimal
    Private _metode As String = TrxKonstanta.MetodeTunai
    Private _siap As Boolean
    Private _menyusun As Boolean
    Private _memuat As Boolean
    Private _sedangMenyimpan As Boolean

    ''' <summary>True bila pembayaran tersimpan di DB.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Friend Property Berhasil As Boolean

    ''' <summary>Uang yang diterima pada pembayaran yang baru dicatat (0 bila belum/ gagal).</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Friend Property JumlahDibayar As Decimal

    ' ------------------------------------------------------------------ Font
    Private ReadOnly _fReg As New Font("Calibri", 10.0F, FontStyle.Regular)
    Private ReadOnly _fBold As New Font("Calibri", 10.0F, FontStyle.Bold)
    Private ReadOnly _fKecil As New Font("Calibri", 9.0F, FontStyle.Regular)
    Private ReadOnly _fKecilBold As New Font("Calibri", 9.0F, FontStyle.Bold)
    Private ReadOnly _fJudul As New Font("Calibri", 13.0F, FontStyle.Bold)
    Private ReadOnly _fMonoBold As New Font("Consolas", 10.0F, FontStyle.Bold)
    Private ReadOnly _fBesar As New Font("Calibri", 15.0F, FontStyle.Bold)
    Private ReadOnly _fTombolX As New Font("Calibri", 14.0F, FontStyle.Bold)

    ' ------------------------------------------------------------------ Kontrol
    Private kartuUtama As TrxKartu
    Private pnlHeader As Panel
    Private pnlBody As Panel
    Private pnlFooter As Panel
    Private lblJudul As Label
    Private lblSubJudul As Label
    Private WithEvents btnTutupX As TrxTombol
    Private WithEvents btnBatal As TrxTombol
    Private WithEvents btnSimpan As TrxTombol

    Private kartuForm As TrxKartu
    Private keyNota As Label
    Private valNota As Label
    Private keyPelanggan As Label
    Private valPelanggan As Label
    Private keySisa As Label
    Private valSisa As Label
    Private garis As Panel
    Private lblJumlahCap As Label
    Private WithEvents txtJumlah As TrxKotakAngka
    Private WithEvents btnLunasi As TrxTombol
    Private lblMetodeCap As Label
    Private WithEvents btnMetodeTunai As TrxTombol
    Private WithEvents btnMetodeQris As TrxTombol
    Private WithEvents btnMetodeTransfer As TrxTombol
    Private kotakInfo As TrxKartu
    Private lblInfoStatusCap As Label
    Private lblInfoStatus As Label
    Private lblInfoSelisihCap As Label
    Private lblInfoSelisih As Label
    Private lblKesalahan As Label
    Private tipAlat As ToolTip

    ' ================================================================== Konstruktor

    Friend Sub New(noNota As String)
        _noNota = If(noNota, "")
        BangunUi()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        MyBase.Dispose(disposing)
        If disposing Then
            If tipAlat IsNot Nothing Then tipAlat.Dispose()
            _fReg.Dispose()
            _fBold.Dispose()
            _fKecil.Dispose()
            _fKecilBold.Dispose()
            _fJudul.Dispose()
            _fMonoBold.Dispose()
            _fBesar.Dispose()
            _fTombolX.Dispose()
        End If
    End Sub

    Private Function Px(nilai As Integer) As Integer
        Return CInt(Math.Round(nilai * DeviceDpi / 96.0))
    End Function

    ' ================================================================== Pembangun UI

    Private Sub BangunUi()
        SuspendLayout()
        AutoScaleMode = AutoScaleMode.None
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.Manual
        ShowInTaskbar = False
        KeyPreview = True
        BackColor = Color.Black
        Opacity = 0.88
        DoubleBuffered = True
        Font = _fReg
        Text = "Input Pelunasan / Cicilan"

        tipAlat = New ToolTip()

        kartuUtama = New TrxKartu()
        kartuUtama.BackColor = Color.White
        kartuUtama.WarnaLatarLuar = Color.Black
        kartuUtama.AdaTepi = False
        kartuUtama.Radius = Px(18)
        kartuUtama.Padding = New Padding(Px(6))
        kartuUtama.Size = New Size(Px(480), Px(580))
        Controls.Add(kartuUtama)

        ' Urutan Controls.Add: Fill dulu, lalu Bottom, lalu Top (pola docking proyek)
        pnlBody = New Panel()
        pnlBody.Dock = DockStyle.Fill
        pnlBody.AutoScroll = True
        pnlBody.BackColor = PalLatar
        kartuUtama.Controls.Add(pnlBody)

        pnlFooter = New Panel()
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Height = Px(62)
        pnlFooter.BackColor = Color.White
        kartuUtama.Controls.Add(pnlFooter)

        pnlHeader = New Panel()
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = Px(64)
        pnlHeader.BackColor = Color.White
        kartuUtama.Controls.Add(pnlHeader)

        BangunHeader()
        BangunFooter()
        BangunForm()

        AcceptButton = btnSimpan
        CancelButton = btnBatal
        btnBatal.DialogResult = DialogResult.Cancel
        btnTutupX.DialogResult = DialogResult.Cancel

        AddHandler pnlBody.Resize, AddressOf SaatUkuranBerubah
        AddHandler pnlHeader.Resize, AddressOf SusunHeader
        AddHandler pnlFooter.Resize, AddressOf SusunFooter

        ResumeLayout(False)
        _siap = True
    End Sub

    Private Sub BangunHeader()
        Dim g As New Panel()
        g.Dock = DockStyle.Bottom
        g.Height = 1
        g.BackColor = PalTepi
        pnlHeader.Controls.Add(g)

        lblJudul = Lb("Input Pelunasan / Cicilan", _fJudul, PalTeks, Color.White)
        lblJudul.AutoEllipsis = True
        lblJudul.Location = New Point(Px(18), Px(9))
        pnlHeader.Controls.Add(lblJudul)

        lblSubJudul = Lb("Catat pembayaran lanjutan untuk nota ini", _fKecil, PalRedup, Color.White)
        lblSubJudul.AutoEllipsis = True
        lblSubJudul.Location = New Point(Px(18), lblJudul.Bottom)
        pnlHeader.Controls.Add(lblSubJudul)

        btnTutupX = New TrxTombol()
        btnTutupX.Text = TandaKali
        btnTutupX.Font = _fTombolX
        btnTutupX.Gaya = GayaTrxTombol.Lembut
        btnTutupX.Radius = Px(10)
        btnTutupX.Size = New Size(Px(34), Px(34))
        pnlHeader.Controls.Add(btnTutupX)
        tipAlat.SetToolTip(btnTutupX, "Tutup (Esc)")
    End Sub

    Private Sub BangunFooter()
        Dim g As New Panel()
        g.Dock = DockStyle.Top
        g.Height = 1
        g.BackColor = PalTepi
        pnlFooter.Controls.Add(g)

        btnBatal = New TrxTombol()
        btnBatal.Text = "Batal"
        btnBatal.Gaya = GayaTrxTombol.Sekunder
        btnBatal.Radius = Px(10)
        pnlFooter.Controls.Add(btnBatal)

        btnSimpan = New TrxTombol()
        btnSimpan.Text = "Simpan Pembayaran"
        btnSimpan.Gaya = GayaTrxTombol.Utama
        btnSimpan.Radius = Px(10)
        pnlFooter.Controls.Add(btnSimpan)
    End Sub

    Private Sub BangunForm()
        kartuForm = New TrxKartu()
        kartuForm.BackColor = Color.White
        kartuForm.WarnaTepi = PalTepi
        kartuForm.WarnaLatarLuar = PalLatar
        kartuForm.Radius = Px(12)
        pnlBody.Controls.Add(kartuForm)

        keyNota = Lb("No. Nota", _fReg, PalRedup, Color.White)
        valNota = Lb("-", _fMonoBold, PalAksen, Color.White)
        valNota.TextAlign = ContentAlignment.MiddleRight
        keyPelanggan = Lb("Pelanggan", _fReg, PalRedup, Color.White)
        valPelanggan = Lb("-", _fBold, PalTeks, Color.White)
        valPelanggan.TextAlign = ContentAlignment.MiddleRight
        keySisa = Lb("Sisa Tagihan", _fBold, PalTeks, Color.White)
        valSisa = Lb("Rp 0", _fBesar, PalMerahTeks, Color.White)
        valSisa.TextAlign = ContentAlignment.MiddleRight
        For Each l As Label In New Label() {keyNota, valNota, keyPelanggan, valPelanggan, keySisa, valSisa}
            l.AutoEllipsis = True
        Next

        garis = New Panel()
        garis.BackColor = PalTepi

        lblJumlahCap = Lb("Jumlah Dibayar / Uang Diterima (Rp)", _fBold, PalTeks, Color.White)
        lblJumlahCap.AutoEllipsis = True

        txtJumlah = New TrxKotakAngka()
        txtJumlah.Font = New Font("Calibri", 12.0F, FontStyle.Bold)
        txtJumlah.ForeColor = PalTeks
        txtJumlah.BackColor = Color.White
        txtJumlah.MaksDigit = 9
        txtJumlah.Nilai = 0D

        btnLunasi = New TrxTombol()
        btnLunasi.Text = "Lunasi"
        btnLunasi.Gaya = GayaTrxTombol.Sekunder
        btnLunasi.Radius = Px(10)
        tipAlat.SetToolTip(btnLunasi, "Isi jumlah dengan seluruh sisa tagihan")

        lblMetodeCap = Lb("Metode Pembayaran", _fBold, PalTeks, Color.White)

        btnMetodeTunai = BuatTombolMetode("Tunai")
        btnMetodeQris = BuatTombolMetode("QRIS")
        btnMetodeTransfer = BuatTombolMetode("Transfer")
        btnMetodeTunai.Terpilih = True

        kotakInfo = New TrxKartu()
        kotakInfo.Radius = Px(10)
        kotakInfo.WarnaLatarLuar = Color.White
        lblInfoStatusCap = Lb("STATUS SETELAH BAYAR", New Font("Calibri", 8.5F, FontStyle.Bold), PalHijauTeks, PalHijauLatar)
        lblInfoStatus = Lb("LUNAS", New Font("Calibri", 14.0F, FontStyle.Bold), PalHijauTeks, PalHijauLatar)
        lblInfoSelisihCap = Lb("Kembalian", New Font("Calibri", 9.5F, FontStyle.Bold), PalHijauTeks, PalHijauLatar)
        lblInfoSelisih = Lb("Rp 0", New Font("Calibri", 14.0F, FontStyle.Bold), PalHijauTeks, PalHijauLatar)
        lblInfoSelisihCap.TextAlign = ContentAlignment.MiddleRight
        lblInfoSelisih.TextAlign = ContentAlignment.MiddleRight
        kotakInfo.Controls.AddRange(New Control() {lblInfoStatusCap, lblInfoStatus, lblInfoSelisihCap, lblInfoSelisih})

        lblKesalahan = Lb("", _fBold, PalMerahTeks, Color.White)
        lblKesalahan.AutoEllipsis = False
        lblKesalahan.Visible = False

        kartuForm.Controls.AddRange(New Control() {
            keyNota, valNota, keyPelanggan, valPelanggan, keySisa, valSisa, garis,
            lblJumlahCap, txtJumlah, btnLunasi, lblMetodeCap,
            btnMetodeTunai, btnMetodeQris, btnMetodeTransfer, kotakInfo, lblKesalahan})
    End Sub

    Private Function BuatTombolMetode(teks As String) As TrxTombol
        Dim b As New TrxTombol()
        b.Text = teks
        b.Gaya = GayaTrxTombol.Toggle
        b.Radius = Px(10)
        Return b
    End Function

    ''' <summary>Label satu baris (AutoSize False) berukuran sesuai teks.</summary>
    Private Function Lb(teks As String, f As Font, warna As Color, latar As Color) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.UseMnemonic = False
        l.Font = f
        l.ForeColor = warna
        l.BackColor = latar
        l.Text = teks
        Dim contoh As String = If(String.IsNullOrEmpty(teks), "Ag", teks)
        Dim ukuran As Size = TextRenderer.MeasureText(contoh, f)
        l.Size = New Size(ukuran.Width + Px(6), ukuran.Height + Px(2))
        Return l
    End Function

    ' ================================================================== Tata letak

    Private Sub SaatUkuranBerubah(sender As Object, e As EventArgs)
        If _siap Then SusunUlang()
    End Sub

    Private Sub SusunHeader(sender As Object, e As EventArgs)
        If Not _siap Then Return
        btnTutupX.Location = New Point(pnlHeader.ClientSize.Width - Px(16) - btnTutupX.Width, Px(14))
        Dim lebar As Integer = Math.Max(Px(100), btnTutupX.Left - Px(18) - Px(10))
        lblJudul.Width = lebar
        lblSubJudul.Width = lebar
    End Sub

    Private Sub SusunFooter(sender As Object, e As EventArgs)
        If Not _siap Then Return
        Dim w As Integer = pnlFooter.ClientSize.Width
        Dim tinggi As Integer = Px(40)
        Dim y As Integer = (pnlFooter.ClientSize.Height - tinggi) \ 2 + 1
        Dim lebarSimpan As Integer = Math.Min(Px(220), w - Px(32) - Px(96) - Px(8))
        Dim lebarBatal As Integer = Math.Min(Px(110), Math.Max(Px(80), w - Px(32) - lebarSimpan - Px(8)))
        btnSimpan.SetBounds(w - Px(16) - lebarSimpan, y, lebarSimpan, tinggi)
        btnBatal.SetBounds(btnSimpan.Left - Px(8) - lebarBatal, y, lebarBatal, tinggi)
    End Sub

    Private Sub PosisikanKartu()
        If kartuUtama Is Nothing Then Return
        Dim lebar As Integer = Math.Max(Px(340), Math.Min(Px(480), ClientSize.Width - Px(32)))
        Dim tinggi As Integer = Math.Max(Px(420), Math.Min(Px(580), ClientSize.Height - Px(32)))
        kartuUtama.Size = New Size(lebar, tinggi)
        kartuUtama.Location = New Point(Math.Max(0, (ClientSize.Width - lebar) \ 2),
                                        Math.Max(0, (ClientSize.Height - tinggi) \ 2))
    End Sub

    Private Sub SusunUlang()
        If Not _siap OrElse _menyusun Then Return
        _menyusun = True
        pnlBody.SuspendLayout()
        Try
            Dim m As Integer = Px(16)
            Dim tersedia As Integer = pnlBody.ClientSize.Width
            If Not pnlBody.VerticalScroll.Visible Then tersedia -= SystemInformation.VerticalScrollBarWidth
            Dim w As Integer = Math.Max(Px(260), tersedia - 2 * m)
            Dim pad As Integer = Px(16)
            Dim inner As Integer = w - 2 * pad
            Dim y As Integer = pad

            Dim wKey As Integer = CInt(inner * 0.34)
            Dim hBaris As Integer = Px(26)

            keyNota.SetBounds(pad, y, wKey, hBaris)
            valNota.SetBounds(pad + wKey, y, inner - wKey, hBaris)
            y += hBaris
            keyPelanggan.SetBounds(pad, y, wKey, hBaris)
            valPelanggan.SetBounds(pad + wKey, y, inner - wKey, hBaris)
            y += hBaris + Px(4)

            garis.SetBounds(pad, y, inner, 1)
            y += Px(8)

            Dim hSisa As Integer = Px(36)
            keySisa.SetBounds(pad, y, wKey, hSisa)
            valSisa.SetBounds(pad + wKey, y, inner - wKey, hSisa)
            y += hSisa + Px(12)

            lblJumlahCap.SetBounds(pad, y, inner, lblJumlahCap.Height)
            y += lblJumlahCap.Height + Px(4)
            Dim hIn As Integer = txtJumlah.PreferredHeight
            Dim hTombol As Integer = Math.Max(Px(36), hIn)
            Dim wLunasi As Integer = Px(96)
            txtJumlah.SetBounds(pad, y + (hTombol - hIn) \ 2, inner - wLunasi - Px(8), hIn)
            btnLunasi.SetBounds(pad + inner - wLunasi, y, wLunasi, hTombol)
            y += hTombol + Px(14)

            lblMetodeCap.SetBounds(pad, y, inner, lblMetodeCap.Height)
            y += lblMetodeCap.Height + Px(4)
            Dim jarak As Integer = Px(6)
            Dim wBtn As Integer = (inner - jarak * 2) \ 3
            Dim hBtn As Integer = Px(36)
            btnMetodeTunai.SetBounds(pad, y, wBtn, hBtn)
            btnMetodeQris.SetBounds(pad + wBtn + jarak, y, wBtn, hBtn)
            btnMetodeTransfer.SetBounds(pad + (wBtn + jarak) * 2, y, inner - (wBtn + jarak) * 2, hBtn)
            y += hBtn + Px(14)

            Dim hInfo As Integer = Px(66)
            kotakInfo.SetBounds(pad, y, inner, hInfo)
            Dim ip As Integer = Px(14)
            Dim wk As Integer = inner - ip * 2
            Dim wSetengah As Integer = wk \ 2
            lblInfoStatusCap.SetBounds(ip, Px(8), wSetengah, Px(18))
            lblInfoStatus.SetBounds(ip, Px(28), wSetengah, Px(30))
            lblInfoSelisihCap.SetBounds(ip + wSetengah, Px(8), wk - wSetengah, Px(18))
            lblInfoSelisih.SetBounds(ip + wSetengah, Px(28), wk - wSetengah, Px(30))
            y += hInfo

            If lblKesalahan.Visible Then
                y += Px(8)
                Dim hTeks As Integer = TextRenderer.MeasureText(lblKesalahan.Text, lblKesalahan.Font,
                                           New Size(inner, 0), TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix).Height + Px(4)
                lblKesalahan.SetBounds(pad, y, inner, hTeks)
                y += hTeks
            End If
            y += pad

            kartuForm.SetBounds(m, m, w, y)
            pnlBody.AutoScrollMinSize = New Size(0, y + 2 * m)
        Finally
            pnlBody.ResumeLayout(True)
            _menyusun = False
        End Try
    End Sub

    ' ================================================================== Siklus form

    Protected Overrides Sub OnLoad(e As EventArgs)
        If Owner IsNot Nothing Then
            Bounds = Owner.Bounds
        Else
            Bounds = Screen.FromControl(Me).WorkingArea
        End If
        MyBase.OnLoad(e)
        PosisikanKartu()
        SusunHeader(Me, EventArgs.Empty)
        SusunFooter(Me, EventArgs.Empty)
        MuatData()
        SusunUlang()
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        PosisikanKartu()
        SusunUlang()
        If txtJumlah.Enabled Then
            ActiveControl = txtJumlah
        Else
            ActiveControl = btnBatal
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If _siap Then PosisikanKartu()
    End Sub

    ' ================================================================== Data

    Private Sub MuatData()
        _memuat = True
        Try
            Dim pesanGagal As String = ""
            _trx = Nothing
            Try
                _trx = TrxRepository.GetTransaksi(_noNota)
            Catch ex As Exception
                pesanGagal = ex.Message
            End Try

            If _trx Is Nothing Then
                NonaktifkanForm(If(pesanGagal.Length > 0, pesanGagal, "Nota " & _noNota & " tidak ditemukan."))
                Return
            End If

            valNota.Text = _trx.NoNota
            Dim plg As String = _trx.NamaCust
            If Not String.IsNullOrWhiteSpace(_trx.HpCust) Then plg &= " (" & _trx.HpCust & ")"
            valPelanggan.Text = plg
            tipAlat.SetToolTip(valPelanggan, plg)

            If _trx.Status = TrxKonstanta.StatusBatal Then
                _sisa = 0D
                valSisa.Text = TrxHelper.FormatRupiah(0D)
                NonaktifkanForm("Nota ini sudah dibatalkan. Pembayaran tidak dapat dicatat.")
                Return
            End If

            _sisa = _trx.SisaBayar
            valSisa.Text = TrxHelper.FormatRupiah(_sisa)
            If _sisa <= 0D Then
                NonaktifkanForm("Nota ini sudah lunas. Tidak ada sisa tagihan.")
                Return
            End If

            txtJumlah.Nilai = _sisa      ' bawaan = sisa (6.6)
            PilihMetode(TrxKonstanta.MetodeTunai)
        Finally
            _memuat = False
        End Try
        PerbaruiInfo()
    End Sub

    Private Sub NonaktifkanForm(pesan As String)
        txtJumlah.Enabled = False
        btnLunasi.Enabled = False
        btnMetodeTunai.Enabled = False
        btnMetodeQris.Enabled = False
        btnMetodeTransfer.Enabled = False
        btnSimpan.Enabled = False
        AcceptButton = Nothing
        TerapkanWarnaInfo(PalAbuLatar, PalAbuTepi, PalAbuTeks)
        lblInfoStatus.Text = "-"
        lblInfoSelisihCap.Text = ""
        lblInfoSelisih.Text = ""
        TampilkanKesalahan(pesan)
    End Sub

    ' ================================================================== Logika tampilan

    Private Sub PilihMetode(metode As String)
        _metode = metode
        btnMetodeTunai.Terpilih = (metode = TrxKonstanta.MetodeTunai)
        btnMetodeQris.Terpilih = (metode = TrxKonstanta.MetodeQris)
        btnMetodeTransfer.Terpilih = (metode = TrxKonstanta.MetodeTransfer)

        ' A26: non-tunai tidak boleh melebihi sisa
        Dim koreksi As Decimal = TrxBayarTeks.NormalkanJumlah(_sisa, txtJumlah.Nilai, _metode)
        If koreksi <> txtJumlah.Nilai Then txtJumlah.Nilai = koreksi

        BersihkanKesalahan()
        If Not _memuat Then PerbaruiInfo()
    End Sub

    Private Sub PerbaruiInfo()
        If _trx Is Nothing OrElse _sisa <= 0D Then Return
        Dim jumlah As Decimal = txtJumlah.Nilai
        Dim status As String = TrxBayarTeks.TeksStatus(_sisa, jumlah)

        If status = "LUNAS" Then
            TerapkanWarnaInfo(PalHijauLatar, PalHijauTepi, PalHijauTeks)
        ElseIf status = "CICILAN" Then
            TerapkanWarnaInfo(PalKuningLatar, PalKuningTepi, PalKuningTeks)
        Else
            TerapkanWarnaInfo(PalAbuLatar, PalAbuTepi, PalAbuTeks)
        End If

        lblInfoStatus.Text = status
        lblInfoSelisihCap.Text = TrxBayarTeks.LabelSelisih(_sisa, jumlah)
        lblInfoSelisih.Text = TrxHelper.FormatRupiah(TrxBayarTeks.NilaiSelisih(_sisa, jumlah, _metode))
    End Sub

    Private Sub TerapkanWarnaInfo(latar As Color, tepi As Color, teks As Color)
        kotakInfo.BackColor = latar
        kotakInfo.WarnaTepi = tepi
        For Each l As Label In New Label() {lblInfoStatusCap, lblInfoStatus, lblInfoSelisihCap, lblInfoSelisih}
            l.BackColor = latar
            l.ForeColor = teks
        Next
    End Sub

    Private Sub TampilkanKesalahan(pesan As String)
        lblKesalahan.Text = pesan
        lblKesalahan.Visible = (pesan.Length > 0)
        SusunUlang()
    End Sub

    Private Sub BersihkanKesalahan()
        If lblKesalahan.Visible Then TampilkanKesalahan("")
    End Sub

    ' ================================================================== Handler

    Private Sub txtJumlah_NilaiBerubah(sender As Object, e As EventArgs) Handles txtJumlah.NilaiBerubah
        If _memuat Then Return
        BersihkanKesalahan()
        PerbaruiInfo()
    End Sub

    Private Sub txtJumlah_NilaiDikonfirmasi(sender As Object, e As EventArgs) Handles txtJumlah.NilaiDikonfirmasi
        If _memuat OrElse _trx Is Nothing Then Return
        Dim koreksi As Decimal = TrxBayarTeks.NormalkanJumlah(_sisa, txtJumlah.Nilai, _metode)
        If koreksi <> txtJumlah.Nilai Then txtJumlah.Nilai = koreksi
        PerbaruiInfo()
    End Sub

    Private Sub btnLunasi_Click(sender As Object, e As EventArgs) Handles btnLunasi.Click
        txtJumlah.Nilai = _sisa
        txtJumlah.Focus()
    End Sub

    Private Sub btnMetodeTunai_Click(sender As Object, e As EventArgs) Handles btnMetodeTunai.Click
        PilihMetode(TrxKonstanta.MetodeTunai)
    End Sub

    Private Sub btnMetodeQris_Click(sender As Object, e As EventArgs) Handles btnMetodeQris.Click
        PilihMetode(TrxKonstanta.MetodeQris)
    End Sub

    Private Sub btnMetodeTransfer_Click(sender As Object, e As EventArgs) Handles btnMetodeTransfer.Click
        PilihMetode(TrxKonstanta.MetodeTransfer)
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If _trx Is Nothing OrElse _sedangMenyimpan Then Return

        Dim jumlah As Decimal = txtJumlah.Nilai
        Dim pesan As String = TrxBayarTeks.PesanValidasi(_sisa, jumlah, _metode)
        If pesan.Length > 0 Then
            TampilkanKesalahan(pesan)
            Return
        End If

        If KasirAktif Is Nothing Then
            TampilkanKesalahan("Sesi kasir tidak ditemukan. Silakan login ulang.")
            Return
        End If

        _sedangMenyimpan = True
        btnSimpan.Enabled = False
        Try
            TrxRepositoryTulis.CatatPembayaran(_noNota, jumlah, _metode, KasirAktif.Id_Kasir)
            Berhasil = True
            JumlahDibayar = jumlah
            DialogResult = DialogResult.OK
        Catch ex As Exception
            TampilkanKesalahan(ex.Message)
            btnSimpan.Enabled = True
        Finally
            _sedangMenyimpan = False
        End Try
    End Sub

End Class

' ============================================================================
'  Penyambung ke form Transaksi (Partial Class; tanpa Inherits)
' ============================================================================
Partial Class Transaksi

    ''' <summary>
    ''' Implementasi titik sambung BukaDialogBayar (dideklarasikan di FormStrukNota.vb). Dipanggil
    ''' tombol Bayar tab Daftar dan tombol "+ Input Pelunasan" pada dialog struk. Sukses ->
    ''' segarkan badge & daftar, toast, lalu buka dialog struk (HANDOFF 6.6).
    ''' </summary>
    Private Sub BukaDialogBayar(noNota As String)
        Dim berhasil As Boolean = False
        Dim jumlah As Decimal = 0D

        Using dlg As New FormBayarCicilan(noNota)
            dlg.ShowDialog(TopLevelControl)
            berhasil = dlg.Berhasil
            jumlah = dlg.JumlahDibayar
        End Using

        If Not berhasil Then Return

        Try
            PerbaruiBadgeWa()
            MuatUlangDaftar()
        Catch ex As Exception
            TampilkanToast(ex.Message, True)
        End Try

        TampilkanToast(TrxBayarTeks.ToastBerhasil(jumlah, noNota))
        TampilkanStruk(noNota, False)
    End Sub

End Class

''' <summary>
''' Aturan & teks murni dialog pelunasan (tanpa UI/DB) agar bisa diuji:
'''   ?TrxBayarTeks.Jalankan()
''' </summary>
Friend Module TrxBayarTeks

    ''' <summary>LUNAS (jumlah &gt;= sisa) | CICILAN (0 &lt; jumlah &lt; sisa) | "-" (jumlah 0).</summary>
    Public Function TeksStatus(sisa As Decimal, jumlah As Decimal) As String
        If jumlah >= sisa AndAlso jumlah > 0D Then Return "LUNAS"
        If jumlah > 0D Then Return "CICILAN"
        Return "-"
    End Function

    ''' <summary>"Kembalian" bila lunas, selain itu "Sisa Setelah Bayar".</summary>
    Public Function LabelSelisih(sisa As Decimal, jumlah As Decimal) As String
        If TeksStatus(sisa, jumlah) = "LUNAS" Then Return "Kembalian"
        Return "Sisa Setelah Bayar"
    End Function

    ''' <summary>Lunas: kembalian = jumlah - sisa hanya untuk tunai (non-tunai 0); selain itu sisa - jumlah.</summary>
    Public Function NilaiSelisih(sisa As Decimal, jumlah As Decimal, metode As String) As Decimal
        If TeksStatus(sisa, jumlah) = "LUNAS" Then
            If metode = TrxKonstanta.MetodeTunai Then Return jumlah - sisa
            Return 0D
        End If
        Return Math.Max(0D, sisa - Math.Max(0D, jumlah))
    End Function

    ''' <summary>A26: non-tunai tidak boleh melebihi sisa -> dipotong ke sisa; tunai dibiarkan.</summary>
    Public Function NormalkanJumlah(sisa As Decimal, jumlah As Decimal, metode As String) As Decimal
        If metode <> TrxKonstanta.MetodeTunai AndAlso jumlah > sisa Then Return sisa
        Return jumlah
    End Function

    Public Function LabelMetode(metode As String) As String
        Select Case metode
            Case TrxKonstanta.MetodeTunai
                Return "Tunai"
            Case TrxKonstanta.MetodeQris
                Return "QRIS"
            Case TrxKonstanta.MetodeTransfer
                Return "Transfer"
            Case Else
                Return metode
        End Select
    End Function

    ''' <summary>Pesan kesalahan simpan; "" bila valid (HANDOFF 6.6 + A26).</summary>
    Public Function PesanValidasi(sisa As Decimal, jumlah As Decimal, metode As String) As String
        If jumlah <= 0D Then Return "Masukkan nominal pembayaran yang valid!"
        If metode <> TrxKonstanta.MetodeTunai AndAlso metode <> TrxKonstanta.MetodeQris AndAlso
           metode <> TrxKonstanta.MetodeTransfer Then
            Return "Metode pembayaran tidak dikenal."
        End If
        If metode <> TrxKonstanta.MetodeTunai AndAlso jumlah > sisa Then
            Return "Pembayaran " & LabelMetode(metode) & " tidak boleh melebihi sisa tagihan (" &
                   TrxHelper.FormatRupiah(sisa) & ")."
        End If
        Return ""
    End Function

    Public Function ToastBerhasil(jumlah As Decimal, noNota As String) As String
        Return "Pembayaran " & TrxHelper.FormatRupiah(jumlah) & " untuk " & noNota & " berhasil dicatat."
    End Function

    ''' <summary>Uji tanpa UI/DB. Immediate Window: ?TrxBayarTeks.Jalankan()</summary>
    Public Function Jalankan() As String
        Dim sb As New StringBuilder()
        Dim gagal As Integer = 0
        Dim tunai As String = TrxKonstanta.MetodeTunai
        Dim qris As String = TrxKonstanta.MetodeQris
        Dim transfer As String = TrxKonstanta.MetodeTransfer

        Cek(sb, gagal, "Status pas / lebih = LUNAS", TeksStatus(24000D, 24000D) = "LUNAS" AndAlso TeksStatus(24000D, 30000D) = "LUNAS")
        Cek(sb, gagal, "Status sebagian = CICILAN", TeksStatus(24000D, 10000D) = "CICILAN")
        Cek(sb, gagal, "Status jumlah 0 = -", TeksStatus(24000D, 0D) = "-")

        Cek(sb, gagal, "Label selisih", LabelSelisih(24000D, 30000D) = "Kembalian" AndAlso
            LabelSelisih(24000D, 10000D) = "Sisa Setelah Bayar" AndAlso LabelSelisih(24000D, 0D) = "Sisa Setelah Bayar")

        Cek(sb, gagal, "Kembalian tunai 30000 untuk 24000 = 6000", NilaiSelisih(24000D, 30000D, tunai) = 6000D)
        Cek(sb, gagal, "Kembalian non-tunai = 0", NilaiSelisih(24000D, 30000D, qris) = 0D AndAlso NilaiSelisih(24000D, 24000D, transfer) = 0D)
        Cek(sb, gagal, "Sisa setelah bayar", NilaiSelisih(24000D, 10000D, tunai) = 14000D AndAlso NilaiSelisih(24000D, 0D, tunai) = 24000D)

        Cek(sb, gagal, "Normalkan: non-tunai dipotong ke sisa", NormalkanJumlah(24000D, 30000D, qris) = 24000D AndAlso NormalkanJumlah(24000D, 30000D, transfer) = 24000D)
        Cek(sb, gagal, "Normalkan: tunai & kurang dari sisa dibiarkan", NormalkanJumlah(24000D, 30000D, tunai) = 30000D AndAlso NormalkanJumlah(24000D, 10000D, qris) = 10000D)

        Cek(sb, gagal, "Validasi jumlah 0", PesanValidasi(24000D, 0D, tunai) = "Masukkan nominal pembayaran yang valid!")
        Cek(sb, gagal, "Validasi QRIS melebihi sisa", PesanValidasi(24000D, 30000D, qris) = "Pembayaran QRIS tidak boleh melebihi sisa tagihan (Rp 24.000).")
        Cek(sb, gagal, "Validasi Transfer melebihi sisa", PesanValidasi(24000D, 30000D, transfer).StartsWith("Pembayaran Transfer", StringComparison.Ordinal))
        Cek(sb, gagal, "Validasi tunai lebih besar = valid", PesanValidasi(24000D, 30000D, tunai) = "")
        Cek(sb, gagal, "Validasi metode tak dikenal", PesanValidasi(24000D, 10000D, "kartu") = "Metode pembayaran tidak dikenal.")

        Cek(sb, gagal, "Toast berhasil", ToastBerhasil(24000D, "INV-X") = "Pembayaran Rp 24.000 untuk INV-X berhasil dicatat.")

        sb.AppendLine(If(gagal = 0, "SEMUA UJI LULUS", gagal & " UJI GAGAL"))
        Return sb.ToString()
    End Function

    Private Sub Cek(sb As StringBuilder, ByRef gagal As Integer, nama As String, kondisi As Boolean)
        If kondisi Then
            sb.AppendLine("OK     " & nama)
        Else
            gagal += 1
            sb.AppendLine("GAGAL  " & nama)
        End If
    End Sub

End Module
