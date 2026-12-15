Public Class Form8

    Private originalFormSize As Size
    Private originalControls As New Dictionary(Of Control, Rectangle) ' Khai báo Dictionary

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle ' Không cho resize
        Me.MaximizeBox = False
        Me.MinimizeBox = True ' Có thể để True hoặc False tùy ý
        originalFormSize = Me.Size
        For Each ctrl As Control In Me.Controls
            originalControls(ctrl) = ctrl.Bounds
        Next
        With Text_phanmem
            .Focus()
            .SelectionStart = 0 ' Đặt con trỏ ở đầu văn bản
            .SelectionLength = 0 ' Không chọn văn bản nào
        End With
        Me.AcceptButton = Btn_dong
    End Sub

    Private Sub Btn_dong_Click_1(sender As Object, e As EventArgs) Handles Btn_dong.Click
        Close()
        Console.Beep(1200, 200)
    End Sub
End Class