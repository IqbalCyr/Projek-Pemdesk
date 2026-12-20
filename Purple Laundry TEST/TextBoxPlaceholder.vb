Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Friend Module TextBoxPlaceholder
    Private Const EM_SETCUEBANNER As Integer = &H1501

    Friend Sub SetCueBanner(textBox As TextBox, text As String)
        If textBox Is Nothing Then Throw New ArgumentNullException(NameOf(textBox))

        Dim cue As String = If(text, String.Empty)
        If textBox.IsHandleCreated Then
            SendMessage(textBox.Handle, EM_SETCUEBANNER, IntPtr.Zero, cue)
        Else
            AddHandler textBox.HandleCreated,
                Sub(sender As Object, e As EventArgs) SetCueBanner(textBox, cue)
        End If
    End Sub

    <DllImport("user32.dll", EntryPoint:="SendMessageW", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
    Private Function SendMessage(handle As IntPtr, message As Integer, wParam As IntPtr, lParam As String) As IntPtr
    End Function
End Module
