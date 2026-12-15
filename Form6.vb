Public Class Form6
    ' Biến lưu trữ biểu thức và kết quả
    Dim expression As String = ""
    Dim result As String = ""
    Private originalFormSize As Size
    Private originalControls As New Dictionary(Of Control, Rectangle)

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedSingle ' Ngăn chặn thay đổi kích thước form
        ' Lưu vị trí và kích thước gốc của tất cả controls
        For Each ctrl As Control In Me.Controls
            originalControls(ctrl) = ctrl.Bounds
        Next
        If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
            ListBox1.Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
        Else
            ListBox1.Font = New Font("Arial", 13)
        End If
        Me.AcceptButton = Btn_phimdaubang
    End Sub
    Private Sub Btn_somot_Click(sender As Object, e As EventArgs) Handles Btn_somot.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)  ' Phát âm thanh Beep nếu CheckBox1 được chọn
        expression &= "1"
        UpdateListBox()
    End Sub

    Private Sub Btn_sohai_Click(sender As Object, e As EventArgs) Handles Btn_sohai.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "2"
        UpdateListBox
    End Sub

    Private Sub Btn_soba_Click(sender As Object, e As EventArgs) Handles Btn_soba.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "3"
        UpdateListBox
    End Sub

    Private Sub Btn_sobon_Click(sender As Object, e As EventArgs) Handles Btn_sobon.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "4"
        UpdateListBox()
    End Sub

    Private Sub Btn_sonam_Click(sender As Object, e As EventArgs) Handles Btn_sonam.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "5"
        UpdateListBox()
    End Sub

    Private Sub Btn_sosau_Click(sender As Object, e As EventArgs) Handles Btn_sosau.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "6"
        UpdateListBox()
    End Sub

    Private Sub Btn_sobay_Click(sender As Object, e As EventArgs) Handles Btn_sobay.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "7"
        UpdateListBox()
    End Sub

    Private Sub Btn_sotam_Click(sender As Object, e As EventArgs) Handles Btn_sotam.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "8"
        UpdateListBox()
    End Sub

    Private Sub Btn_sochin_Click(sender As Object, e As EventArgs) Handles Btn_sochin.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "9"
        UpdateListBox()
    End Sub

    Private Sub Btn_sokhong_Click(sender As Object, e As EventArgs) Handles Btn_sokhong.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "0"
        UpdateListBox()
    End Sub
    Private Sub Btn_phimdaucong_Click(sender As Object, e As EventArgs) Handles Btn_phimdaucong.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "+"
        UpdateListBox
    End Sub

    Private Sub Btn_phimdautru_Click(sender As Object, e As EventArgs) Handles Btn_phimdautru.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "-"
        UpdateListBox()
    End Sub
    Private Sub Btn_phimdauchia_Click(sender As Object, e As EventArgs) Handles Btn_phimdauchia.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "/"
        UpdateListBox()
    End Sub
    Private Sub Btn_phimdauphay_Click(sender As Object, e As EventArgs) Handles Btn_phimdauphay.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= ","
        UpdateListBox()
    End Sub
    Private Sub Btn_phimdauxoa_Click(sender As Object, e As EventArgs) Handles Btn_phimdauxoa.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        If expression.Length > 0 Then
            expression = expression.Substring(0, expression.Length - 1)
        End If
        UpdateListBox
    End Sub
    Private Sub Btn_phimdauxoaall_Click(sender As Object, e As EventArgs) Handles Btn_phimdauxoaall.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression = ""
        result = ""
        UpdateListBox
    End Sub
    Private Sub Btn_phimdaubang_Click(sender As Object, e As EventArgs) Handles Btn_phimdaubang.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        If expression <> "" Then
            Try
                result = New DataTable().Compute(expression, Nothing).ToString()
            Catch ex As Exception
                result = "Error"
            End Try
        End If
        UpdateListBox(True)  ' Cập nhật lại ListBox sau khi tính toán
    End Sub
    Private Sub Btn_phimmo_Click(sender As Object, e As EventArgs) Handles Btn_phimmo.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "("
        UpdateListBox
    End Sub
    Private Sub Btn_phimdong_Click(sender As Object, e As EventArgs) Handles Btn_phimdong.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= ")"
        UpdateListBox
    End Sub
    Private Sub Btn_phimdaunhan_Click(sender As Object, e As EventArgs) Handles Btn_phimdaunhan.Click
        If CheckBox1.Checked Then Console.Beep(1200, 200)
        expression &= "*"
        UpdateListBox()
    End Sub

    Private Sub UpdateListBox(Optional ByVal showResult As Boolean = False)
        ListBox1.Items.Clear()
        If expression <> "" Then
            ListBox1.Items.Add(expression)
        Else
            ListBox1.Items.Add("") ' Hiển thị một dòng trống nếu chưa có biểu thức
        End If
        If showResult AndAlso result <> "" Then
            ListBox1.Items.Add(result)
        End If
    End Sub


End Class

