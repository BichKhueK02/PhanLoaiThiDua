Imports System.IO

Module ModuleLog

    ' Biến toàn cục lưu tài khoản đang hoạt động
    Public TenNguoiDungDangNhap As String = "Chua xac dinh"

    ' Hàm gọi từ mọi nơi để ghi nhật ký
    Public Sub GhiNhatKy(hanhDong As String)
        Try
            ' Đường dẫn thư mục chứa log
            Dim thuMucChinh As String = Path.Combine(Application.StartupPath, "Log_sys")

            ' Tạo thư mục nếu chưa tồn tại
            If Not Directory.Exists(thuMucChinh) Then
                Directory.CreateDirectory(thuMucChinh)
            End If

            ' Tên tệp log theo ngày hôm nay
            Dim tenTep As String = "log_" & DateTime.Now.ToString("d.M.yyyy") & ".txt"
            Dim duongDanTep As String = Path.Combine(thuMucChinh, tenTep)

            ' Kiểm tra ngôn ngữ đã chọn
            Dim ngonNgu As String = My.Settings.NgonNguNhatKy
            Dim thuTiengViet As String = ""
            Dim thuTiengAnh As String = DateTime.Now.DayOfWeek.ToString()

            ' Lấy tên thứ trong Tiếng Việt không dấu
            Select Case DateTime.Now.DayOfWeek
                Case DayOfWeek.Monday : thuTiengViet = "Thu Hai"
                Case DayOfWeek.Tuesday : thuTiengViet = "Thu Ba"
                Case DayOfWeek.Wednesday : thuTiengViet = "Thu Tu"
                Case DayOfWeek.Thursday : thuTiengViet = "Thu Nam"
                Case DayOfWeek.Friday : thuTiengViet = "Thu Sau"
                Case DayOfWeek.Saturday : thuTiengViet = "Thu Bay"
                Case DayOfWeek.Sunday : thuTiengViet = "Chu Nhat"
            End Select

            ' Nếu ngôn ngữ là Tiếng Anh, sử dụng tên thứ bằng tiếng Anh, ngược lại dùng Tiếng Việt không dấu
            Dim thuHienThi As String = If(ngonNgu = "English", thuTiengAnh, thuTiengViet)

            ' Chuỗi ghi log
            Dim dongLog As String = $"[{thuHienThi}, {DateTime.Now:dd/MM/yyyy HH:mm:ss}] [Tai khoan: {TenNguoiDungDangNhap}] {hanhDong}"

            ' Ghi vào tệp
            File.AppendAllText(duongDanTep, dongLog & Environment.NewLine)

        Catch ex As Exception
            ' Xử lý lỗi ghi nhật ký nếu cần
        End Try
    End Sub

End Module
