
Public Class Form17
    ' Constructor nhận tham số nội dung hiển thị
    Public Sub New(noiDung As String)
        InitializeComponent()
        ' Gán nội dung cho Label1
        Label1.Text = noiDung
    End Sub
    ' Sự kiện khi mất focus (bấm ngoài form sẽ đóng form)
    Private Sub Form17_LostFocus(sender As Object, e As EventArgs) Handles Me.LostFocus
        Me.Close()
    End Sub

    Private Sub Form17_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
End Class

