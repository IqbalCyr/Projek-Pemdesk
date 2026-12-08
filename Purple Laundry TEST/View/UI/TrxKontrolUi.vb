#Disable Warning WFO1000
' ============================================================================
'  TrxKontrolUi.vb  -  Modul Transaksi (POS) Purple Laundry   (Unit 7, berkas 2 dari 2)
'  Isi : kontrol gambar-sendiri untuk UI Transaksi: kartu/kotak bersudut bulat,
'        tombol (beberapa gaya + keadaan terpilih), kartu pilihan layanan,
'        kotak angka (TextBox hanya digit, pemisah ribuan otomatis).
'        TANPA logika bisnis dan TANPA akses DB.
'  Butuh : UiHelper.vb (BuatRoundedPath).
'  Catatan desain (lihat HANDOFF.md):
'    - Tidak bergantung pada KontrolModern.vb (palet ungu di sana berbeda dengan tema teal A1).
'    - Seluruh warna aksen = teal aplikasi 13,115,119 (A1).
'    - Hanya teks ASCII di berkas ini (aman dari masalah encoding).
' ============================================================================
Imports System
Imports System.ComponentModel
Imports System.Globalization
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>Gaya tombol TrxTombol.</summary>
Friend Enum GayaTrxTombol
    ''' <summary>Isi teal, teks putih (aksi utama).</summary>
    Utama
    ''' <summary>Putih berbingkai (aksi pendukung).</summary>
    Sekunder
    ''' <summary>Abu sangat muda tanpa bingkai (chip).</summary>
    Lembut
    ''' <summary>Pil filter: Terpilih = teal penuh, selain itu abu muda.</summary>
    Pil
    ''' <summary>Pilihan bergantian: Terpilih = bingkai teal tebal + isi teal muda.</summary>
    Toggle
    ''' <summary>Putih berbingkai merah, teks merah (aksi merusak, mis. Batal).</summary>
    Bahaya
End Enum

''' <summary>
''' Panel bersudut bulat (kartu atau kotak). BackColor = warna isi. WarnaLatarLuar = warna
''' induk di balik sudut. Bila Text terisi, teks digambar di tengah (dipakai sebagai badge).
''' </summary>
<DesignerCategory("Code")>
Friend Class TrxKartu
    Inherits Panel

    Private _isi As Color = Color.White
    Private _tepi As Color = Color.FromArgb(226, 232, 240)
    Private _latarLuar As Color = Color.FromArgb(245, 247, 250)
    Private _radius As Integer = 12
    Private _adaTepi As Boolean = True

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
    End Sub

    Public Overrides Property BackColor As Color
        Get
            Return MyBase.BackColor
        End Get
        Set(value As Color)
            MyBase.BackColor = value
            _isi = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Warna bingkai.</summary>
    Public Property WarnaTepi As Color
        Get
            Return _tepi
        End Get
        Set(value As Color)
            _tepi = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Warna di luar sudut bulat (warna latar induk).</summary>
    Public Property WarnaLatarLuar As Color
        Get
            Return _latarLuar
        End Get
        Set(value As Color)
            _latarLuar = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Jari-jari sudut (piksel).</summary>
    Public Property Radius As Integer
        Get
            Return _radius
        End Get
        Set(value As Integer)
            _radius = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    ''' <summary>False = tanpa bingkai.</summary>
    Public Property AdaTepi As Boolean
        Get
            Return _adaTepi
        End Get
        Set(value As Boolean)
            _adaTepi = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(_latarLuar)
        If Width <= 2 OrElse Height <= 2 Then Return
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, _radius)
            Using sikat As New SolidBrush(_isi)
                g.FillPath(sikat, path)
            End Using
            If _adaTepi Then
                Using pena As New Pen(_tepi, 1.0F)
                    g.DrawPath(pena, path)
                End Using
            End If
        End Using

        If Not String.IsNullOrEmpty(Text) Then
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                                  TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or
                                  TextFormatFlags.NoPrefix)
        End If
    End Sub

End Class

''' <summary>Tombol bersudut bulat dengan gaya, keadaan Terpilih, hover/tekan, dan cincin fokus.</summary>
<DesignerCategory("Code")>
Friend Class TrxTombol
    Inherits Button

    Private Shared ReadOnly Aksen As Color = Color.FromArgb(142, 68, 173)
    Private Shared ReadOnly AksenHover As Color = Color.FromArgb(125, 60, 152)
    Private Shared ReadOnly AksenTekan As Color = Color.FromArgb(108, 52, 131)
    Private Shared ReadOnly AksenLembut As Color = Color.FromArgb(243, 232, 247)
    Private Shared ReadOnly TepiNetral As Color = Color.FromArgb(203, 213, 225)
    Private Shared ReadOnly HoverNetral As Color = Color.FromArgb(241, 245, 249)
    Private Shared ReadOnly TekanNetral As Color = Color.FromArgb(226, 232, 240)
    Private Shared ReadOnly LembutIsi As Color = Color.FromArgb(241, 245, 249)
    Private Shared ReadOnly TeksUtama As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly TeksSekunder As Color = Color.FromArgb(71, 85, 105)
    Private Shared ReadOnly TeksMati As Color = Color.FromArgb(148, 163, 184)
    Private Shared ReadOnly Merah As Color = Color.FromArgb(225, 29, 72)
    Private Shared ReadOnly MerahLembut As Color = Color.FromArgb(255, 241, 242)
    Private Shared ReadOnly MerahTepi As Color = Color.FromArgb(253, 164, 175)

    Private _gaya As GayaTrxTombol = GayaTrxTombol.Sekunder
    Private _terpilih As Boolean = False
    Private _radius As Integer = 10
    Private _hover As Boolean = False
    Private _ditekan As Boolean = False

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Cursor = Cursors.Hand
        UseMnemonic = False
        Font = New Font("Calibri", 10.5F, FontStyle.Bold)
    End Sub

    Public Property Gaya As GayaTrxTombol
        Get
            Return _gaya
        End Get
        Set(value As GayaTrxTombol)
            _gaya = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Dipakai gaya Pil dan Toggle (pilihan aktif).</summary>
    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            Invalidate()
        End Set
    End Property

    Public Property Radius As Integer
        Get
            Return _radius
        End Get
        Set(value As Integer)
            _radius = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        _ditekan = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        MyBase.OnMouseDown(mevent)
        If mevent.Button = MouseButtons.Left Then
            _ditekan = True
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        MyBase.OnMouseUp(mevent)
        _ditekan = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        Dim g As Graphics = pevent.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, SystemColors.Control))
        If Width <= 2 OrElse Height <= 2 Then Return
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim isi As Color = Color.White
        Dim teks As Color = TeksUtama
        Dim tepi As Color = Color.Transparent
        Dim adaTepi As Boolean = False
        Dim tebal As Integer = 1

        Select Case _gaya
            Case GayaTrxTombol.Utama
                isi = If(_ditekan, AksenTekan, If(_hover, AksenHover, Aksen))
                teks = Color.White

            Case GayaTrxTombol.Sekunder
                isi = If(_ditekan, TekanNetral, If(_hover, HoverNetral, Color.White))
                teks = TeksUtama
                tepi = TepiNetral
                adaTepi = True

            Case GayaTrxTombol.Lembut
                isi = If(_ditekan, TekanNetral, If(_hover, TekanNetral, LembutIsi))
                teks = TeksSekunder

            Case GayaTrxTombol.Pil
                If _terpilih Then
                    isi = If(_ditekan, AksenTekan, If(_hover, AksenHover, Aksen))
                    teks = Color.White
                Else
                    isi = If(_ditekan, TekanNetral, If(_hover, TekanNetral, LembutIsi))
                    teks = TeksSekunder
                End If

            Case GayaTrxTombol.Bahaya
                isi = If(_ditekan, Color.FromArgb(255, 205, 211), If(_hover, MerahLembut, Color.White))
                teks = Merah
                tepi = MerahTepi
                adaTepi = True

            Case Else ' Toggle
                If _terpilih Then
                    isi = AksenLembut
                    teks = Aksen
                    tepi = Aksen
                    adaTepi = True
                    tebal = 2
                Else
                    isi = If(_ditekan, TekanNetral, If(_hover, HoverNetral, Color.White))
                    teks = TeksSekunder
                    tepi = TepiNetral
                    adaTepi = True
                End If
        End Select

        If Not Enabled Then
            If _gaya = GayaTrxTombol.Utama OrElse (_gaya = GayaTrxTombol.Pil AndAlso _terpilih) Then
                isi = Color.FromArgb(205, 175, 220)
                teks = Color.White
            Else
                isi = Color.FromArgb(248, 250, 252)
                teks = TeksMati
                tepi = TekanNetral
                adaTepi = (_gaya <> GayaTrxTombol.Lembut AndAlso _gaya <> GayaTrxTombol.Pil)
                tebal = 1
            End If
        End If

        Dim inset As Integer = If(tebal > 1, tebal \ 2, 0)
        Dim rect As New Rectangle(inset, inset, Width - 1 - inset * 2, Height - 1 - inset * 2)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, _radius)
            Using sikat As New SolidBrush(isi)
                g.FillPath(sikat, path)
            End Using
            If adaTepi Then
                Using pena As New Pen(tepi, CSng(tebal))
                    g.DrawPath(pena, path)
                End Using
            End If
        End Using

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, teks,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                              TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or
                              TextFormatFlags.NoPrefix)

        ' Cincin fokus keyboard (terlihat saat Tab)
        If Focused AndAlso ShowFocusCues AndAlso Enabled Then
            Dim fokus As New Rectangle(2, 2, Width - 5, Height - 5)
            Using pathF As GraphicsPath = UiHelper.BuatRoundedPath(fokus, Math.Max(2, _radius - 2))
                Using penaF As New Pen(If(_gaya = GayaTrxTombol.Utama, Color.White, Aksen), 1.5F)
                    g.DrawPath(penaF, pathF)
                End Using
            End Using
        End If
    End Sub

End Class

''' <summary>
''' Kartu pilihan layanan (digambar sendiri: nama, harga, info). Klik / Spasi / Enter
''' menaikkan event Dipilih. Tag boleh dipakai pemilik untuk menyimpan LayananItem.
''' </summary>
<DesignerCategory("Code")>
Friend Class TrxKartuLayananUi
    Inherits Control

    Private Shared ReadOnly Aksen As Color = Color.FromArgb(142, 68, 173)
    Private Shared ReadOnly AksenLembut As Color = Color.FromArgb(243, 232, 247)
    Private Shared ReadOnly TeksUtama As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly TeksRedup As Color = Color.FromArgb(100, 116, 139)

    Public Event Dipilih As EventHandler

    Private _nama As String = ""
    Private _teksHarga As String = ""
    Private _teksInfo As String = ""
    Private _terpilih As Boolean = False
    Private _hover As Boolean = False

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.Selectable, True)
        TabStop = True
        Cursor = Cursors.Hand
        Size = New Size(160, 80)
    End Sub

    Public Property NamaLayanan As String
        Get
            Return _nama
        End Get
        Set(value As String)
            _nama = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>Teks harga, mis. "Rp 8.000 / kg".</summary>
    Public Property TeksHarga As String
        Get
            Return _teksHarga
        End Get
        Set(value As String)
            _teksHarga = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>Teks kecil di bawah harga, mis. "kg  |  Estimasi 2 hari".</summary>
    Public Property TeksInfo As String
        Get
            Return _teksInfo
        End Get
        Set(value As String)
            _teksInfo = If(value, "")
            Invalidate()
        End Set
    End Property

    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            Invalidate()
        End Set
    End Property

    Private Function S(nilai As Integer) As Integer
        Return CInt(Math.Round(nilai * DeviceDpi / 96.0))
    End Function

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        RaiseEvent Dipilih(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter Then
            e.Handled = True
            RaiseEvent Dipilih(Me, EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        If Width <= 2 OrElse Height <= 2 Then Return
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim tebal As Integer = If(_terpilih, 2, 1)
        Dim inset As Integer = tebal \ 2
        Dim isi As Color = If(_terpilih, AksenLembut, If(_hover, Color.FromArgb(248, 250, 252), Color.White))
        Dim tepi As Color = If(_terpilih, Aksen, If(_hover, Color.FromArgb(203, 213, 225), Color.FromArgb(226, 232, 240)))

        Dim rect As New Rectangle(inset, inset, Width - 1 - inset * 2, Height - 1 - inset * 2)
        Using path As GraphicsPath = UiHelper.BuatRoundedPath(rect, S(10))
            Using sikat As New SolidBrush(isi)
                g.FillPath(sikat, path)
            End Using
            Using pena As New Pen(tepi, CSng(tebal))
                g.DrawPath(pena, path)
            End Using
        End Using

        Dim flag As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                                      TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or
                                      TextFormatFlags.NoPrefix
        Dim pad As Integer = S(12)
        Dim lebar As Integer = Math.Max(10, Width - pad * 2)

        Using fNama As New Font("Calibri", 11.0F, FontStyle.Bold),
              fHarga As New Font("Calibri", 12.0F, FontStyle.Bold),
              fInfo As New Font("Calibri", 9.0F, FontStyle.Regular)
            Dim y As Integer = S(8)
            TextRenderer.DrawText(g, _nama, fNama, New Rectangle(pad, y, lebar, fNama.Height),
                                  TeksUtama, flag)
            y += fNama.Height + S(2)
            TextRenderer.DrawText(g, _teksHarga, fHarga, New Rectangle(pad, y, lebar, fHarga.Height),
                                  Aksen, flag)
            y += fHarga.Height + S(1)
            TextRenderer.DrawText(g, _teksInfo, fInfo, New Rectangle(pad, y, lebar, fInfo.Height),
                                  TeksRedup, flag)
        End Using

        If Focused AndAlso ShowFocusCues Then
            Dim fokus As New Rectangle(S(3), S(3), Width - S(6) - 1, Height - S(6) - 1)
            Using pathF As GraphicsPath = UiHelper.BuatRoundedPath(fokus, S(8))
                Using penaF As New Pen(Aksen, 1.0F)
                    penaF.DashStyle = DashStyle.Dot
                    g.DrawPath(penaF, pathF)
                End Using
            End Using
        End If
    End Sub

End Class

''' <summary>
''' Kotak isian bilangan bulat non-negatif (rupiah): hanya digit, pemisah ribuan otomatis (id-ID),
''' tanpa tombol naik/turun. Tempel (paste) dan seret-lepas teks disaring menjadi digit.
''' NilaiBerubah = tiap perubahan teks; NilaiDikonfirmasi = saat kehilangan fokus atau tombol Enter.
''' </summary>
<DesignerCategory("Code")>
Friend Class TrxKotakAngka
    Inherits TextBox

    Private Shared ReadOnly BudayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    Public Event NilaiBerubah As EventHandler
    Public Event NilaiDikonfirmasi As EventHandler

    Private _maksDigit As Integer = 9
    Private _memformat As Boolean = False
    Private _fokusDariMouse As Boolean = False

    Public Sub New()
        BorderStyle = BorderStyle.FixedSingle
        TextAlign = HorizontalAlignment.Right
        ImeMode = ImeMode.Disable
        Text = "0"
    End Sub

    ''' <summary>Jumlah digit maksimum (bawaan 9 = Rp 999.999.999).</summary>
    Public Property MaksDigit As Integer
        Get
            Return _maksDigit
        End Get
        Set(value As Integer)
            _maksDigit = Math.Max(1, Math.Min(12, value))
        End Set
    End Property

    Public ReadOnly Property MaksNilai As Decimal
        Get
            Dim m As Decimal = 1D
            For i As Integer = 1 To _maksDigit
                m *= 10D
            Next
            Return m - 1D
        End Get
    End Property

    ''' <summary>Nilai bilangan bulat (0 bila kosong). Nilai di luar rentang dipangkas saat diisi.</summary>
    Public Property Nilai As Decimal
        Get
            Dim d As String = HanyaDigit(Text)
            If d.Length = 0 Then Return 0D
            If d.Length > _maksDigit Then d = d.Substring(0, _maksDigit)
            Return Decimal.Parse(d, CultureInfo.InvariantCulture)
        End Get
        Set(value As Decimal)
            Dim v As Decimal = Math.Max(0D, Math.Min(MaksNilai, Math.Round(value, 0, MidpointRounding.AwayFromZero)))
            Text = v.ToString("N0", BudayaId)
        End Set
    End Property

    Private Shared Function HanyaDigit(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return ""
        Dim sb As New System.Text.StringBuilder(teks.Length)
        For Each c As Char In teks
            If c >= "0"c AndAlso c <= "9"c Then sb.Append(c)
        Next
        Return sb.ToString()
    End Function

    Protected Overrides Sub OnKeyPress(e As KeyPressEventArgs)
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "0"c OrElse e.KeyChar > "9"c) Then
            e.Handled = True
        End If
        MyBase.OnKeyPress(e)
    End Sub

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        If _memformat Then Return

        ' Hitung digit di kiri kursor agar kursor bisa dipulihkan setelah diformat ulang.
        Dim pos As Integer = Math.Min(SelectionStart, Text.Length)
        Dim digitSebelum As Integer = 0
        For i As Integer = 0 To pos - 1
            If Text(i) >= "0"c AndAlso Text(i) <= "9"c Then digitSebelum += 1
        Next

        Dim digits As String = HanyaDigit(Text)
        If digits.Length > _maksDigit Then digits = digits.Substring(0, _maksDigit)
        Dim bersih As String = digits.TrimStart("0"c)
        If bersih.Length = 0 AndAlso digits.Length > 0 Then bersih = "0"
        digitSebelum = Math.Min(digitSebelum, bersih.Length)

        Dim format As String = ""
        If bersih.Length > 0 Then
            format = Decimal.Parse(bersih, CultureInfo.InvariantCulture).ToString("N0", BudayaId)
        End If

        If format <> Text Then
            _memformat = True
            Try
                Text = format
                Dim kursor As Integer = 0
                If digitSebelum > 0 Then
                    Dim hitung As Integer = 0
                    For i As Integer = 0 To format.Length - 1
                        If format(i) >= "0"c AndAlso format(i) <= "9"c Then hitung += 1
                        If hitung = digitSebelum Then
                            kursor = i + 1
                            Exit For
                        End If
                    Next
                End If
                SelectionStart = kursor
                SelectionLength = 0
            Finally
                _memformat = False
            End Try
        End If

        MyBase.OnTextChanged(e)
        RaiseEvent NilaiBerubah(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Sub OnEnter(e As EventArgs)
        MyBase.OnEnter(e)
        _fokusDariMouse = (Control.MouseButtons <> MouseButtons.None)
        SelectAll()
    End Sub

    ' Klik pertama yang memberi fokus tetap memilih seluruh isi (mengetik langsung mengganti).
    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        MyBase.OnMouseUp(mevent)
        If _fokusDariMouse AndAlso SelectionLength = 0 Then SelectAll()
        _fokusDariMouse = False
    End Sub

    Protected Overrides Sub OnLeave(e As EventArgs)
        MyBase.OnLeave(e)
        _fokusDariMouse = False
        Konfirmasi()
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Konfirmasi()
        End If
    End Sub

    Private Sub Konfirmasi()
        If Text.Length = 0 Then Text = "0"
        RaiseEvent NilaiDikonfirmasi(Me, EventArgs.Empty)
    End Sub

End Class