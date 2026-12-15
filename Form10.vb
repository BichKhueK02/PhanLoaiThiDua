Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form10
    Private allLogLines As New List(Of String)

    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With Me
            .StartPosition = FormStartPosition.CenterScreen
            .WindowState = FormWindowState.Maximized
            .FormBorderStyle = FormBorderStyle.Sizable
            .MaximizeBox = True
        End With
        ' Ghi nhật ký khi mở nhật ký
        If ComboBox1.Items.Count = 0 Then
            ComboBox1.Items.Add("Tieng Viet")
            ComboBox1.Items.Add("English")
        End If
        If Com_kiemtra.Items.Count = 0 Then
            Com_kiemtra.Items.Add("[Acount All]")  ' Thêm tùy chọn "Acount All"
            Com_kiemtra.Items.Add("[Tai Khoan Admin]")
            Com_kiemtra.Items.Add("[Khach]")
            Com_kiemtra.SelectedIndex = 0
        End If
        ' Gán lựa chọn từ Settings
        If Not String.IsNullOrEmpty(My.Settings.NgonNguNhatKy) Then
            ComboBox1.SelectedItem = My.Settings.NgonNguNhatKy
        End If
        ListBox1.Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
        ' Đảm bảo TextBox không thể xóa, chỉ có thể copy
        Text_ngaythangnam.ReadOnly = True
        Text_thu.ReadOnly = True
        Text_thu.Focus()
        Text_thu.SelectionStart = 0 ' hoặc = 0 nếu muốn con trỏ ở đầu
        Text_thu.SelectionLength = 0
        If ListBox1.Items.Count > 0 Then
            ListBox1.SelectedIndex = ListBox1.Items.Count - 2
        End If
        ' Đặt DropDownStyle thành DropDownList để không cho chỉnh sửa
        Com_kiemtra.DropDownStyle = ComboBoxStyle.DropDownList
        Com_lietke.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ' Chặn việc gõ phím vào ComboBox
        AddHandler Com_kiemtra.KeyPress, AddressOf PreventEdit
        AddHandler Com_lietke.KeyPress, AddressOf PreventEdit
        AddHandler ComboBox1.KeyPress, AddressOf PreventEdit
        Dim thuMucLog As String = Path.Combine(Application.StartupPath, "Log_sys")
        If Not Directory.Exists(thuMucLog) Then
            Directory.CreateDirectory(thuMucLog)
        End If
        Dim danhSachFile = Directory.GetFiles(thuMucLog, "log_*.txt")
        If danhSachFile.Length = 0 Then
            Com_lietke.Items.Clear()
            Com_lietke.Text = "(Không có tệp log)"
            ListBox1.Items.Clear()
            ListBox1.Items.Add("Chưa có tệp log nào trong thư mục Log_sys.")
            Return
        End If
        Dim danhSachFileSapXep = danhSachFile.OrderByDescending(Function(f) File.GetLastWriteTime(f)).ToList()
        Com_lietke.Items.Clear()
        For Each tep In danhSachFileSapXep
            Com_lietke.Items.Add(Path.GetFileName(tep))
        Next

        Dim tenTepHomNay As String = $"log_{DateTime.Now.ToString("d.M.yyyy")}.txt"

        Dim indexHomNay As Integer = Com_lietke.Items.IndexOf(tenTepHomNay)
        If indexHomNay >= 0 Then
            Com_lietke.SelectedIndex = indexHomNay
        Else
            Com_lietke.SelectedIndex = 0
        End If
        CapNhatSoDongListBox()
        LoadLogMoiNhat()
        GhiNhatKy("Mo nhat ky log_system.")
    End Sub
    Private Sub PreventEdit(sender As Object, e As KeyPressEventArgs)
        e.Handled = True
    End Sub
    Private Sub Form10_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        HienNgayVaThu()
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        My.Settings.NgonNguNhatKy = ComboBox1.SelectedItem.ToString
        My.Settings.Save()
    End Sub
    Private Sub HienNgayVaThu()
        Dim homNay As Date = Date.Now
        ' Hiển thị ngày tháng năm theo định dạng dd/MM/yyyy
        Text_ngaythangnam.Text = homNay.ToString("dd/MM/yyyy")
        ' Xác định thứ tiếng Việt
        Dim thuTiengViet As String = ""

        Select Case homNay.DayOfWeek
            Case DayOfWeek.Monday : thuTiengViet = "Thứ Hai"
            Case DayOfWeek.Tuesday : thuTiengViet = "Thứ Ba"
            Case DayOfWeek.Wednesday : thuTiengViet = "Thứ Tư"
            Case DayOfWeek.Thursday : thuTiengViet = "Thứ Năm"
            Case DayOfWeek.Friday : thuTiengViet = "Thứ Sáu"
            Case DayOfWeek.Saturday : thuTiengViet = "Thứ Bảy"
            Case DayOfWeek.Sunday : thuTiengViet = "Chủ Nhật"
        End Select

        Text_thu.Text = thuTiengViet
    End Sub
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        Me.Close()
    End Sub

    Private logHienTai As String = "log_" & Date.Now.ToString("ddMMyyyy") & ".txt"
    Private Sub LoadDanhSachLog()
        Try
            Dim thuMucLog As String = Path.Combine(Application.StartupPath, "Log_sys")
            If Not Directory.Exists(thuMucLog) Then
                Directory.CreateDirectory(thuMucLog)
            End If

            ' Tìm tất cả các file bắt đầu bằng "log_" và kết thúc bằng ".txt"
            Dim danhSachFile = Directory.GetFiles(thuMucLog, "log_*.txt")



            Com_lietke.Items.Clear()

            For Each tep In danhSachFile.OrderByDescending(Function(f) File.GetLastWriteTime(f))
                Com_lietke.Items.Add(Path.GetFileName(tep))
            Next

            ' Định dạng tên file log hôm nay
            Dim tenLogHomNay As String = "log_" & DateTime.Now.ToString("d.M.yyyy") & ".txt"

            ' Nếu hôm nay có log, chọn nó
            If Com_lietke.Items.Contains(tenLogHomNay) Then
                Com_lietke.SelectedItem = tenLogHomNay
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải danh sách log: " & ex.Message)
        End Try
    End Sub
    ' Xử lý lọc tài khoản trong ComboBox
    Private Sub Com_kiemtra_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_kiemtra.SelectedIndexChanged
        ' Gọi hàm lọc và cập nhật lại ListBox khi thay đổi lựa chọn
        FilterLogs()
        CapNhatSoDongListBox()
    End Sub
    Private Sub LoadLogMoiNhat()
        Try
            Dim thuMucLog As String = Application.StartupPath & "\Log_sys"
            If Not Directory.Exists(thuMucLog) Then
                MessageBox.Show("Chưa có thư mục log.", "Thông báo")
                Exit Sub
            End If

            ' Lấy danh sách file log
            Dim danhSachFile = Directory.GetFiles(thuMucLog, "log_*.txt")

            If danhSachFile.Length = 0 Then
                MessageBox.Show("Không tìm thấy tệp log.", "Thông báo")
                Exit Sub
            End If

            ' Sắp xếp theo ngày tạo mới nhất
            Dim tepMoiNhat = danhSachFile.OrderByDescending(Function(f) File.GetLastWriteTime(f)).First()
            ' Hiển thị nội dung vào ListBox1
            Dim dongLog = File.ReadAllLines(tepMoiNhat)
            allLogLines = dongLog.ToList() ' ← lưu log gốc
            ListBox1.Items.Clear()
            ListBox1.Items.AddRange(dongLog)
            FilterLogs()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải log: " & ex.Message)
        End Try
    End Sub
    Private Sub Com_lietke_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_lietke.SelectedIndexChanged
        Try
            ListBox1.Items.Clear()

            Dim selectedFile As String = Com_lietke.SelectedItem.ToString()
            Dim logFolder As String = Path.Combine(Application.StartupPath, "Log_sys")
            Dim logFilePath As String = Path.Combine(logFolder, selectedFile)

            If File.Exists(logFilePath) Then
                Dim lines() As String = File.ReadAllLines(logFilePath)
                allLogLines = lines.ToList() ' ← sửa lỗi tại đây: cập nhật log hiện tại
                ListBox1.Items.AddRange(lines)
                FilterLogs() ' ← lọc theo lựa chọn [Acount All] hoặc Admin, Khach

                ' Tự động cuộn đến dòng cuối
                If ListBox1.Items.Count > 0 Then
                    ListBox1.SelectedIndex = ListBox1.Items.Count - 1
                End If
            Else
                MessageBox.Show("Tệp không tồn tại hoặc đã bị xóa.")
            End If

            ' Trả lại con trỏ ComboBox về đầu
            Com_lietke.Select(0, 0)

        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
        CapNhatSoDongListBox()
    End Sub
    Private Sub FilterLogs()
        Dim selectedType As String = Com_kiemtra.SelectedItem.ToString()
        Dim filteredLogs As New List(Of String)

        Dim allLogs As New List(Of String)(allLogLines) ' ← dùng danh sách gốc

        For Each item As String In allLogs
            If selectedType = "[Tai Khoan Admin]" AndAlso item.Contains("[Tai khoan: Admin]") Then
                filteredLogs.Add(item)
            ElseIf selectedType = "[Khach]" AndAlso item.Contains("[Tai khoan: Khach]") Then
                filteredLogs.Add(item)
            ElseIf selectedType = "[Acount All]" Then
                filteredLogs.Add(item)
            End If
        Next
        ListBox1.Items.Clear()
        If filteredLogs.Count = 0 Then
            ListBox1.Items.Add("Không có kết quả phù hợp.")
        Else
            ListBox1.Items.AddRange(filteredLogs.ToArray())
            ' Tự động chọn dòng cuối
            ListBox1.SelectedIndex = ListBox1.Items.Count - 1
            ListBox1.TopIndex = ListBox1.Items.Count - 1
        End If

        ' Đưa con trỏ ComboBox về đầu dòng
        Com_kiemtra.SelectionStart = 0
        Com_kiemtra.SelectionLength = 0
    End Sub

    Private Sub Btn_XoaTep_Click(sender As Object, e As EventArgs) Handles Btn_XoaTep.Click
        ' Lấy tên tệp từ ComboBox
        Dim tenTep As String = Com_lietke.Text.Trim()

        If tenTep = "" Then
            MessageBox.Show("Vui lòng chọn tên tệp cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Đường dẫn đầy đủ tới tệp
        Dim duongDanTep As String = Path.Combine(Application.StartupPath, "Log_sys", tenTep)

        ' Kiểm tra tồn tại
        If Not File.Exists(duongDanTep) Then
            MessageBox.Show("Tệp không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Hỏi xác nhận
        Dim kq As DialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa tệp này không?" & vbCrLf & tenTep,
                                                 "Xác nhận xóa",
                                                 MessageBoxButtons.OKCancel,
                                                 MessageBoxIcon.Question)

        ' Nếu chọn OK thì xóa
        If kq = DialogResult.OK Then
            Try
                File.Delete(duongDanTep)
                MessageBox.Show("Đã xóa tệp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ' Làm mới lại danh sách
                CapNhatCom_lietke()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xóa tệp: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub CapNhatCom_lietke()
        Dim thuMuc As String = Path.Combine(Application.StartupPath, "Log_sys")
        If Directory.Exists(thuMuc) Then
            Dim dsTep As String() = Directory.GetFiles(thuMuc, "*.txt") ' Hoặc đổi thành *.txt nếu tệp bạn là txt
            Com_lietke.Items.Clear()
            For Each tep In dsTep
                Com_lietke.Items.Add(Path.GetFileName(tep))
            Next
            If Com_lietke.Items.Count > 0 Then
                Com_lietke.SelectedIndex = 0
            End If
        End If
    End Sub

    Private Sub CapNhatSoDongListBox()
        Dim soDong As Integer = ListBox1.Items.Count
        Lab_sodong.Text = "Logsys: " & soDong.ToString() & " list."
    End Sub

    Private Sub FlowLayoutPanel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub
End Class
