Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Module UiHelper

    Public Function BuatRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        If d > rect.Width Then d = rect.Width
        If d > rect.Height Then d = rect.Height

        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Public Sub GambarKartuPutih(g As Graphics, bounds As Rectangle, Optional radius As Integer = 14)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, bounds.Width - 1, bounds.Height - 1)
        Using path As GraphicsPath = BuatRoundedPath(rect, radius)
            Using brushPutih As New SolidBrush(Color.White)
                g.FillPath(brushPutih, path)
            End Using
            Using penBorder As New Pen(Color.FromArgb(230, 232, 240), 1)
                g.DrawPath(penBorder, path)
            End Using
        End Using
    End Sub

    ' Membuat Button bersudut bulat halus + mendukung warna border
    Public Sub TerapkanTombolBulat(btn As Button, Optional radius As Integer = 10, Optional warnaBorder As Color? = Nothing)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = Color.Transparent
        btn.FlatAppearance.MouseDownBackColor = Color.Transparent

        AddHandler btn.Paint, Sub(sender As Object, e As PaintEventArgs)
                                  Dim b As Button = DirectCast(sender, Button)
                                  Dim g As Graphics = e.Graphics
                                  g.SmoothingMode = SmoothingMode.AntiAlias

                                  ' Isi area luar sudut dengan warna latar belakang induknya
                                  Dim bgParent As Color = If(b.Parent IsNot Nothing AndAlso b.Parent.BackColor <> Color.Transparent,
                                                             b.Parent.BackColor, Color.White)
                                  g.Clear(bgParent)

                                  Dim rect As New Rectangle(0, 0, b.Width - 1, b.Height - 1)
                                  Using path As GraphicsPath = BuatRoundedPath(rect, radius)
                                      Using brushFill As New SolidBrush(b.BackColor)
                                          g.FillPath(brushFill, path)
                                      End Using

                                      If warnaBorder.HasValue Then
                                          Using penBorder As New Pen(warnaBorder.Value, 1)
                                              g.DrawPath(penBorder, path)
                                          End Using
                                      End If
                                  End Using

                                  TextRenderer.DrawText(g, b.Text, b.Font, rect, b.ForeColor,
                                                        TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                              End Sub
    End Sub

    ' Membuat Label badge ("3 item") bersudut bulat
    Public Sub TerapkanLabelBulat(lbl As Label, Optional radius As Integer = 10)
        AddHandler lbl.Paint, Sub(sender As Object, e As PaintEventArgs)
                                  Dim l As Label = DirectCast(sender, Label)
                                  Dim g As Graphics = e.Graphics
                                  g.SmoothingMode = SmoothingMode.AntiAlias
                                  g.Clear(Color.White)

                                  Dim rect As New Rectangle(0, 0, l.Width - 1, l.Height - 1)
                                  Using path As GraphicsPath = BuatRoundedPath(rect, radius)
                                      Using brushFill As New SolidBrush(l.BackColor)
                                          g.FillPath(brushFill, path)
                                      End Using
                                  End Using

                                  TextRenderer.DrawText(g, l.Text, l.Font, rect, l.ForeColor,
                                                        TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                              End Sub
    End Sub
    ' Di dalam class/module UiHelper milikmu:
    Public Sub TerapkanTombolBulat(ctrl As Control, radius As Integer)
        If ctrl Is Nothing OrElse ctrl.Width <= 2 OrElse ctrl.Height <= 2 Then Return
        Dim rect As New Rectangle(0, 0, ctrl.Width, ctrl.Height)
        Using path As GraphicsPath = BuatRoundedPath(rect, radius)
            Dim lama As Region = ctrl.Region
            ctrl.Region = New Region(path)
            If lama IsNot Nothing Then lama.Dispose()
        End Using
    End Sub

End Module