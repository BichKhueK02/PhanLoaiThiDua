Public Class Form14
    Private Sub Form14_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Thiết lập giao diện form
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = True
        Me.MinimumSize = New Size(600, 400)
        Me.AcceptButton = Btn_dongthongbao
        RichTextBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Btn_dongthongbao.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        HienThongTinUngDung()
    End Sub

    Private Sub Form14_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        ' Căn giữa form thủ công (khi form đã hiển thị, tránh bị chớp)
        Me.Location = New Point(
            (Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
    End Sub
    Private Sub Btn_dongthongbao_Click(sender As Object, e As EventArgs) Handles Btn_dongthongbao.Click
        Me.Close()
    End Sub
    Public Sub HienThongTinUngDung()
        Try
            Dim noidung As String =
                "Phần mềm này được Mèo Cam phát triển vào tháng 9/2024 với mục tiêu chính là hỗ trợ tự động hóa, tiết kiệm thời gian cho các tác vụ thống kê, tổng hợp mang tính lặp lại trong công tác thi đua." & vbCrLf & vbCrLf &
                "Lưu ý khi sử dụng:" & vbCrLf &
                "1. Về hiệu suất: Do hạn chế về cấu hình phần cứng trên từng thiết bị cài đặt, thuật toán dùng cơ sở dữ liệu Access có thể hoạt động chưa ổn định hoặc phát sinh lỗi khi xử lý dữ liệu lớn (đặc biệt với trên 3000 mã ID CBCS)." & vbCrLf &
                "2. Quyền sử dụng: Đồng chí được cấp quyền sử dụng phần mềm nhưng không thể can thiệp vào các module mã nguồn." & vbCrLf &
                "3. An toàn dữ liệu: Việc xóa các sheet gốc trong Excel có thể gây lỗi xử lý. Vui lòng đóng tệp Excel trước khi chạy phần mềm." & vbCrLf &
                "4. Thông tin kỹ thuật và phản hồi: Phần mềm viết bằng VB.NET (.NET 8.0), phát triển trên Visual Studio 2022. Nếu có lỗi hoặc bất tiện, mong nhận được góp ý để hoàn thiện chương trình. Đây là một kỷ niệm của tác giả cùng anh Võ Thành Công (Tổ trưởng Tổ Chính trị D2) năm 2024." & vbCrLf &
                "Trân trọng cảm ơn!"
            ' Lấy font và cỡ chữ từ Settings, có fallback nếu không hợp lệ
            Dim tenFont As String = My.Settings.SysFontName
            Dim coChu As Single = My.Settings.SysFontSize
            If String.IsNullOrEmpty(tenFont) OrElse coChu <= 0 OrElse Not FontFamily.Families.Any(Function(f) f.Name = tenFont) Then
                tenFont = "Arial"
                coChu = 12
            End If
            ' Cấu hình RichTextBox1
            With RichTextBox1
                .Clear()
                .Text = noidung
                .Font = New Font(tenFont, coChu)
                .ReadOnly = True
                .TabStop = False
                .BorderStyle = BorderStyle.None
                .Dock = DockStyle.Fill
            End With
            Me.Text = "Thông tin ứng dụng"
        Catch ex As Exception
            MessageBox.Show("Không thể hiển thị thông tin ứng dụng." & vbCrLf & "Chi tiết: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
