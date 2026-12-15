Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Diagnostics
Imports System.Text
Imports System.Threading.Tasks
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.IO
Imports System.Globalization
Imports Microsoft.Win32
Imports System.Net
Imports System.Threading
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports System.Net.Sockets
Imports System.Management
Imports System.Reflection
Imports System.Windows.Forms ' Dòng này đủ để sử dụng ProgressBar
Imports System.Net.NetworkInformation

Public Class FormMain
    Private conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
    Private connphu As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu)
    Private currentChildForm As Form = Nothing
    Private WithEvents BackgroundWorker As New System.ComponentModel.BackgroundWorker
    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.IsMdiContainer = True
        Me.WindowState = FormWindowState.Maximized
        Me.MaximizeBox = True
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Size(1124, 720)

        If conn.State <> ConnectionState.Open Then conn.Open()
        Timer1.Interval = 100
        Timer1.Start()
        Me.KeyPreview = True
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
        OpenChildForm(New TrangChu)
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Dim result As DialogResult = MessageBox.Show("Đồng chí có muốn thoát ứng dụng không?", "HỆ THỐNG YÊU CẦU XÁC NHẬN", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            ' Khi bấm nút ESC  - X của MessageBox, result cũng sẽ là DialogResult.No (mặc định)
            If result = DialogResult.Yes Then
                Try
                    modulecsdl.SaoLuuDuLieu()
                Catch ex As Exception
                    MessageBox.Show("Lỗi trong SaoLuuDuLieu: " & ex.Message)
                End Try

                Try
                    ModuleCSDL3.SaoluuCSDLsys()
                Catch ex As Exception
                    MessageBox.Show("Lỗi trong BackupCSDL: " & ex.Message)
                End Try

                Application.Exit()
            End If
        End If
    End Sub
    Private Async Sub OpenChildForm(childForm As Form)
        ' Kiểm tra nếu form đã mở rồi thì không làm gì cả
        If currentChildForm IsNot Nothing AndAlso currentChildForm.GetType() = childForm.GetType() Then
            Exit Sub
        End If
        ' Hiển thị form loading
        Dim loadingForm As New Loading With {
        .StartPosition = FormStartPosition.CenterScreen,
        .TopMost = True
    }
        loadingForm.Show()
        loadingForm.Refresh() ' Bắt buộc để đảm bảo form hiện ngay
        ' Delay nhẹ để đảm bảo người dùng thấy hiệu ứng
        Await Task.Delay(500) ' Có thể tăng nếu dữ liệu nặng
        ' Đóng form hiện tại nếu có
        If currentChildForm IsNot Nothing Then
            Try
                currentChildForm.Hide()
                currentChildForm.Dispose()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi đóng form cũ: " & ex.Message)
            End Try
        End If
        ' Mở form mới
        currentChildForm = childForm
        With childForm
            .MdiParent = Me
            .ControlBox = False
            .MaximizeBox = False
            .MinimizeBox = False
            .FormBorderStyle = FormBorderStyle.None
            .WindowState = FormWindowState.Maximized
            .Show()
        End With
        loadingForm.Close()
    End Sub
    Private Sub Thoat_he_thong_Click(sender As Object, e As EventArgs) Handles Thoat_he_thong.Click
        ' Đóng tất cả các Form đang mở (trừ Form hiện tại)
        For Each f As Form In Application.OpenForms.OfType(Of Form)().ToList()
            If f IsNot Me Then f.Close()
        Next
        If My.Settings.Chex_AutoSaveCSDL = True Then
            ' Người dùng đã chọn tự động sao lưu, thực hiện sao lưu
            Try
                GhiNhatKy("Sao luu co so du lieu tu dong khi thoat ung dung")
            Catch ex As Exception
                ' Ở đây tắt thông báo lỗi để tránh phiền phức khi thoát
                ' MessageBox.Show("Lỗi ghi nhật ký: " & ex.Message)
            End Try
            Try
                modulecsdl.SaoLuuDuLieu()
            Catch ex As Exception
                ' MessageBox.Show("Lỗi khi sao lưu dữ liệu chính: " & ex.Message)
            End Try
            Try
                ModuleCSDL3.SaoluuCSDLsys()
            Catch ex As Exception
                ' MessageBox.Show("Lỗi khi sao lưu hệ thống: " & ex.Message)
            End Try
        End If
        ' Ngắt kết nối cơ sở dữ liệu (luôn thực hiện)
        Try
            NgatKetNoiCSDL()
        Catch ex As Exception
            ' MessageBox.Show("Lỗi khi ngắt kết nối CSDL: " & ex.Message)
        End Try
        ' Thoát chương trình
        Application.Exit()
    End Sub

    Private Sub NgatKetNoiCSDL()
        Try
            If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            conn.Dispose()
        Catch
            ' BỎ QUA LỖI, KHÔNG HIỂN THỊ THÔNG BÁO
        End Try
    End Sub
    ' Sự kiện khi FormMain đóng
    Private Sub FormMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            modulecsdl.SaoLuuDuLieu() ' GỌI HÀM SAO LƯU DỮ LIỆU
            ModuleCSDL3.SaoluuCSDLsys()
            GhiNhatKy("He thong kich hoat che do tu dong sao luu database he thong, truoc khi ung dung bi thoat")
            NgatKetNoiCSDL() ' NGẮT KẾT NỐI CSDL ACCESS
            Application.Exit() ' THOÁT ỨNG DỤNG
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thoát ứng dụng: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles Thongke_thiduacanhanthang.Click
        OpenChildForm(New Form18)
        GhiNhatKy("Goi trang Thong ke phan loai thi dua trong thang")
    End Sub

    Private Sub EToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Thidua_phanloai.Click
        OpenChildForm(New Form3)
        GhiNhatKy("Goi trang phan loai thi dua")
    End Sub
    Private Sub TrangChu_Click(sender As Object, e As EventArgs) Handles TrangChu.Click
        Try
            ' Nếu form hiện tại đã là TrangChu thì không làm gì cả
            If currentChildForm IsNot Nothing AndAlso TypeOf currentChildForm Is TrangChu Then
                Exit Sub
            End If
            ' Mở form TrangChu mới
            OpenChildForm(New TrangChu())
        Catch ex As Exception
            MessageBox.Show("Lỗi khi mở Trang chủ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Congcu_kiemtracauhinh_Click(sender As Object, e As EventArgs) Handles Congcu_kiemtracauhinh.Click
        Dim cauHinh As List(Of String) = LayThongTinCauHinh()
        Dim ketQua As String = String.Join(Environment.NewLine, cauHinh)

        Dim f17 As New Form17(ketQua)

        ' Sử dụng font theo cài đặt người dùng
        Dim fontName As String = If(String.IsNullOrEmpty(My.Settings.SysFontName), "Segoe UI", My.Settings.SysFontName)
        Dim fontSize As Single = If(My.Settings.SysFontSize <= 0, 10, My.Settings.SysFontSize)
        With f17.Label1
            .Font = New Font(fontName, fontSize)
            .AutoSize = False
            .TextAlign = ContentAlignment.TopLeft
            .Dock = DockStyle.Fill
        End With
        With f17
            .StartPosition = FormStartPosition.CenterScreen
            .Show()
        End With

    End Sub

    Public Function LayThongTinCauHinh() As List(Of String)
        Dim danhSach As New List(Of String)
        Try
            With danhSach
                .Add("️[1] PHẦN CỨNG")
                .Add("   CPU: " & LayThongTinWMI("Win32_Processor", "Name"))
                .Add("   Số lõi: " & LayThongTinWMI("Win32_Processor", "NumberOfCores"))
                .Add("   RAM: " & LayThongTinRAM() & " GB")
                .Add("   Ổ cứng: " & LayThongTinWMI("Win32_DiskDrive", "Model"))
                .Add("   Dung lượng ổ cứng: " & LayThongTinWMI("Win32_LogicalDisk", "Size"))
                .Add("   Card màn hình: " & LayThongTinWMI("Win32_VideoController", "Name"))
                .Add("   Địa chỉ MAC: " & LayThongTinMAC())
                .Add("   IP: " & LayDiaChiIP())
                .Add("️[2] HỆ ĐIỀU HÀNH")
                .Add("   " & LayThongTinHeDieuHanh())
            End With
        Catch ex As Exception
            danhSach.Add("Lỗi lấy thông tin: " & ex.Message)
        End Try
        Return danhSach
    End Function

    Private Function LayThongTinRAM() As String
        Try
            Return Math.Round(My.Computer.Info.TotalPhysicalMemory / (1024 ^ 3), 2).ToString()
        Catch
            Return "Không tìm thấy"
        End Try
    End Function
    Private Function LayThongTinMAC() As String
        Try
            Dim nics = NetworkInterface.GetAllNetworkInterfaces()
            For Each adapter In nics
                If adapter.OperationalStatus = OperationalStatus.Up Then
                    Return adapter.GetPhysicalAddress().ToString()
                End If
            Next
        Catch
        End Try
        Return "Không tìm thấy"
    End Function
    Private Function LayDiaChiIP() As String
        Try
            Dim host = Dns.GetHostEntry(Dns.GetHostName())
            For Each ip In host.AddressList
                If ip.AddressFamily = AddressFamily.InterNetwork Then
                    Return ip.ToString()
                End If
            Next
        Catch
        End Try
        Return "Không tìm thấy"
    End Function
    Private Function LayThongTinWMI(className As String, propertyName As String) As String
        Try
            Using searcher As New ManagementObjectSearcher("SELECT " & propertyName & " FROM " & className)
                For Each obj As ManagementObject In searcher.Get()
                    Dim result = obj(propertyName)
                    If result IsNot Nothing Then Return result.ToString()
                Next
            End Using
        Catch ex As Exception
            Return "Lỗi: " & ex.Message
        End Try
        Return "Không tìm thấy"
    End Function
    Private Function LayThongTinHeDieuHanh() As String
        Try
            Dim name = LayThongTinWMI("Win32_OperatingSystem", "Caption")
            Dim version = LayThongTinWMI("Win32_OperatingSystem", "Version")
            Dim arch = LayThongTinWMI("Win32_OperatingSystem", "OSArchitecture")
            Return $"{name} - Phiên bản: {version} - Kiểu: {arch}"
        Catch ex As Exception
            Return "Không tìm thấy thông tin hệ điều hành: " & ex.Message
        End Try
    End Function

    Dim form7Instance As Form7 = Nothing
    Private Sub Congcu_doimatkhau_Click(sender As Object, e As EventArgs) Handles Congcu_doimatkhau.Click
        If form7Instance Is Nothing OrElse form7Instance.IsDisposed Then
            form7Instance = New Form7 With {.StartPosition = FormStartPosition.CenterScreen}
            form7Instance.Show()
        Else
            ' Nếu form đang mở, sử dụng Activate và BringToFront để đảm bảo nó hiển thị lên trên
            form7Instance.BringToFront()
            form7Instance.Activate()
        End If
        GhiNhatKy("Doi mat khau dang nhap phan mem")
    End Sub
    Private Async Sub Congcu_saoluuhethong_Click(sender As Object, e As EventArgs) Handles Congcu_saoluuhethong.Click
        ' Tạo một Form hiển thị tiến trình
        Dim thongBao As New Form With {
            .Size = New Size(350, 150),
            .StartPosition = FormStartPosition.CenterScreen,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .ControlBox = False,
            .TopMost = True,
            .Text = " Đang sao lưu CSDL"
        }
        ' Tạo Label để hiển thị thông báo
        Dim lblMessage As New Label With {
            .Text = "🔄 Đang xử lý ... 0 %",
            .AutoSize = True,
            .Location = New Point(30, 20)
        }
        ' Tạo ProgressBar để hiển thị tiến trình
        Dim progressBar As New System.Windows.Forms.ProgressBar With {
            .Location = New Point(30, 50),
            .Size = New Size(280, 25),
            .Maximum = 100,
            .Value = 0
        }
        With thongBao
            .Controls.Add(lblMessage)
            .Controls.Add(progressBar)
            .Show()
        End With
        For i As Integer = 1 To 100
            Await Task.Delay(50) ' Chờ 50ms
            lblMessage.Text = "🔄 Đang xử lý ... " & i.ToString() & " %" ' Cập nhật phần trăm
            progressBar.Value = i ' Cập nhật giá trị của ProgressBar
            ' Cập nhật giao diện để tránh đơ UI
            Application.DoEvents()
        Next
        ModuleCSDL3.SaoluuCSDLsys()
        thongBao.Close()
        GhiNhatKy("Sao luu he thong (cac co so du lieu)")
    End Sub

    Private Async Sub Congcu_khoiphucquyenadmin_Click(sender As Object, e As EventArgs) Handles Congcu_khoiphucquyenadmin.Click
        If Not KiemTraMatKhauHopLe() Then
            Exit Sub
        End If
        Dim thongBao As New Form With {
    .Size = New Size(400, 150),
    .StartPosition = FormStartPosition.CenterScreen,
    .FormBorderStyle = FormBorderStyle.FixedDialog,
    .ControlBox = False,
    .TopMost = True,
    .Text = "Đang khôi phục cơ sở dữ liệu"
}
        ' Tạo Label để hiển thị thông báo
        Dim lblMessage As New Label With {
    .Text = "🔄 Tiến trình ...  0 %",
    .AutoSize = True,
    .Location = New Point(30, 20)
}
        ' Tạo ProgressBar để hiển thị tiến trình
        Dim progressBar As New System.Windows.Forms.ProgressBar With {
    .Location = New Point(30, 60),
    .Size = New Size(thongBao.ClientSize.Width - 60, 25), ' Điều chỉnh chiều dài của thanh tiến trình phù hợp với form
    .Maximum = 100, ' Điều chỉnh để thanh tiến trình phù hợp với % từ 0 đến 100
    .Value = 0
}
        ' Thêm Label và ProgressBar vào Form
        thongBao.Controls.Add(lblMessage)
        thongBao.Controls.Add(progressBar)
        thongBao.Show()
        Dim restoreTask As Task = Task.Run(Async Function()
                                               ' Giả lập tiến trình sao lưu
                                               For i As Integer = 1 To 100
                                                   Dim currentProgress = i ' Tạo biến cục bộ để gán giá trị vòng lặp
                                                   ' Giả lập độ trễ
                                                   Await Task.Delay(50) ' Chờ 50ms
                                                   ' Cập nhật phần trăm và thanh tiến trình
                                                   lblMessage.Invoke(Sub() lblMessage.Text = "🔄 Đang khôi phục cơ sở dữ liệu ... " & currentProgress.ToString() & " %")
                                                   progressBar.Invoke(Sub() progressBar.Value = currentProgress)
                                                   ' Cập nhật giao diện để tránh đơ UI
                                                   Application.DoEvents()
                                               Next
                                               Await Task.Run(Sub()
                                                                  ModuleCSDL4.RestoreBackup()
                                                              End Sub)
                                               ' Ghi nhật ký
                                               GhiNhatKy("Khôi phục cơ sở dữ liệu quyền hạn người dùng")
                                           End Function)
        Await restoreTask
        thongBao.Invoke(Sub() thongBao.Close())
        GhiNhatKy("Khôi phục quyền Admin và đưa CSDL về mặc định")
        OpenChildForm(New TrangChu)
    End Sub
    Shared Function KiemTraMatKhauHopLe() As Boolean
        Dim formDangNhap As New Form11()
        Dim ketQua As DialogResult = formDangNhap.ShowDialog()
        If ketQua = DialogResult.OK Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub Congcu_caidat_Click(sender As Object, e As EventArgs) Handles Congcu_caidat.Click
        Try
            Dim frm As Form13 = Nothing

            ' Kiểm tra xem Form13 đã mở chưa
            For Each f As Form In Application.OpenForms
                If TypeOf f Is Form13 AndAlso Not f.IsDisposed Then
                    frm = CType(f, Form13)
                    Exit For
                End If
            Next

            If frm IsNot Nothing Then
                ' Nếu đã mở, đưa lên trước và active
                frm.BringToFront()
                frm.Activate()
            Else
                ' Nếu chưa mở thì tạo mới và show
                frm = New Form13() With {
                    .StartPosition = FormStartPosition.CenterScreen
                }
                frm.Show()

            End If

            GhiNhatKy("Goi cai dat")

        Catch ex As Exception
            MessageBox.Show("Lỗi khi mở form cài đặt: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Trogiup_thongtinnhaphattrien_Click(sender As Object, e As EventArgs) Handles Trogiup_thongtinnhaphattrien.Click
        Dim f As New Form8 With {
        .StartPosition = FormStartPosition.CenterScreen
    }
        f.Show() ' hoặc ShowDialog() nếu muốn chặn form cha
        GhiNhatKy("Khai thac thong tin ve nguoi phat trien")
    End Sub

    Private Sub Trogiup_nhatky_Click(sender As Object, e As EventArgs) Handles Trogiup_nhatky.Click
        ' Initialize and set properties in a single statement
        Dim f As New Form10 With {
        .StartPosition = FormStartPosition.CenterScreen
    }
        ' Show the form
        f.Show() ' or ShowDialog() if you want to block the parent form until this one is closed
        ' Log the event
        GhiNhatKy("Vao xem nhat ky")
    End Sub
    Private Sub Thidua_tyle_Click(sender As Object, e As EventArgs) Handles Thidua_tyle.Click
        OpenChildForm(New Form5)
        GhiNhatKy("Vao trang kiem tra ty le %")
    End Sub
    Private Sub Thongke_thiduacanhannam_Click(sender As Object, e As EventArgs) Handles Thongke_thiduacanhannam.Click
        OpenChildForm(New Form19)
        GhiNhatKy("Goi trang Thong ke phan loai thi dua theo nam")
    End Sub
    Private Sub Thongke_thiduatapthehangnam_Click(sender As Object, e As EventArgs) Handles Thongke_thiduatapthehangnam.Click
        OpenChildForm(New Form22)
        GhiNhatKy("Goi trang Thong ke phan loai thi dua")
    End Sub

    Private Sub CSDL_napdata_Click(sender As Object, e As EventArgs) Handles CSDL_napdata.Click
        NhapExcelVaoAccess()
        GhiNhatKy("Nap data tu tep Excel vao CSDL")
    End Sub

    Public Sub GiaiphongConEx()
        Dim openDialog As New OpenFileDialog With {
        .Filter = "Excel Files (*.xlsx)|*.xlsx",
        .Title = "Chọn tệp Excel cần nạp vào Access"
    }

        Dim excelApp As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing

        Try
            If openDialog.ShowDialog() <> DialogResult.OK Then Return

            excelApp = New Excel.Application()
            workbook = excelApp.Workbooks.Open(openDialog.FileName)

            ' TODO: Xử lý dữ liệu ở đây

        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            If workbook IsNot Nothing Then
                workbook.Close(False)
                Marshal.ReleaseComObject(workbook)
                workbook = Nothing
            End If

            If excelApp IsNot Nothing Then
                excelApp.Quit()
                Marshal.ReleaseComObject(excelApp)
                excelApp = Nothing
            End If

            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub
    Public Sub NhapExcelVaoAccess()
        ' B1: Mở hộp thoại chọn tệp Excel
        Dim openDialog As New OpenFileDialog With {
        .Filter = "Excel Files (*.xlsx)|*.xlsx",
        .Title = "Chọn tệp Excel cần nạp vào Access"
    }
        If openDialog.ShowDialog() <> DialogResult.OK Then
            ' Người dùng bấm Hủy -> thoát ngay, không chạy tiếp
            Exit Sub
        End If
        Dim excelFile As String = openDialog.FileName
        Dim excelApp As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing
        Dim worksheet As Excel.Worksheet = Nothing
        Dim dt As New DataTable()

        Try
            ' B2: Mở Excel và lấy danh sách sheet
            excelApp = New Excel.Application
            workbook = excelApp.Workbooks.Open(excelFile)

            Dim danhSachSheet As New List(Of String)
            For Each sheet As Excel.Worksheet In workbook.Sheets
                danhSachSheet.Add(sheet.Name)
            Next

            ' B3: Hiển thị danh sách và chọn sheet
            Dim dsSheetStr As String = "📄 Các sheet trong file:" & vbCrLf
            For i As Integer = 0 To danhSachSheet.Count - 1
                dsSheetStr &= (i + 1).ToString() & ". " & danhSachSheet(i) & vbCrLf
            Next

            Dim nhapSo As String = InputBox(dsSheetStr & vbCrLf & "👉 Nhập số thứ tự sheet đồng chí muốn nạp:", "Chọn sheet")
            If Not Integer.TryParse(nhapSo, Nothing) OrElse CInt(nhapSo) < 1 OrElse CInt(nhapSo) > danhSachSheet.Count Then
                MessageBox.Show("❌ Lựa chọn không hợp lệ. Hủy thao tác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' B4: Xác định sheet và vùng dữ liệu
            worksheet = workbook.Sheets(CInt(nhapSo))
            Dim range As Excel.Range = worksheet.UsedRange
            Dim soCot As Integer = range.Columns.Count
            Dim soDong As Integer = range.Rows.Count

            ' B5: Kiểm tra tiêu đề
            Dim cotChuan() As String = {"STT", "HOVATEN", "SOHIEU", "NAMSINH", "QUEQUAN", "VAOCAND", "CAPBAC", "CHUCVU", "DONVI", "PHANLOAI"}
            dt.Columns.Clear()

            For i As Integer = 1 To soCot
                Dim tenCot = If(range.Cells(1, i).Value IsNot Nothing, range.Cells(1, i).Value.ToString().Trim(), "")
                If String.IsNullOrWhiteSpace(tenCot) Then
                    Throw New Exception("❌ Thiếu tên cột tại vị trí số " & i)
                End If
                dt.Columns.Add(tenCot)
            Next

            ' B6: So sánh cột
            Dim cotExcel = dt.Columns.Cast(Of DataColumn).Select(Function(c) c.ColumnName.Trim().ToUpper()).ToArray()
            If cotExcel.Length <> cotChuan.Length OrElse Not cotChuan.SequenceEqual(cotExcel) Then
                Throw New Exception("❌ Cột không hợp lệ. Yêu cầu đúng thứ tự: " & String.Join(", ", cotChuan))
            End If

            ' B7: Đọc dữ liệu từ Excel
            Dim data(soDong - 2, soCot - 1) As String
            For i As Integer = 2 To soDong
                For j As Integer = 1 To soCot
                    data(i - 2, j - 1) = If(range.Cells(i, j).Value IsNot Nothing, range.Cells(i, j).Value.ToString().Trim(), "")
                Next
            Next

            ' B8: Kết nối Access và nạp dữ liệu
            Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
            Using conn As New OleDbConnection(connStr)
                conn.Open()

                ' Xóa bảng cũ nếu có
                ' Xóa bảng cũ nếu có
                Dim schemaTable As DataTable = conn.GetSchema("Tables")
                If schemaTable.AsEnumerable().Any(Function(row) String.Equals(row("TABLE_NAME").ToString(), "DANH_SACH", StringComparison.OrdinalIgnoreCase)) Then
                    Using cmdDrop As New OleDbCommand("DROP TABLE DANH_SACH", conn)
                        cmdDrop.ExecuteNonQuery()
                    End Using
                End If

                ' Tạo bảng mới
                Dim taoBang As String = "
            CREATE TABLE DANH_SACH (
                ID AUTOINCREMENT PRIMARY KEY,
                STT INT,
                HOVATEN LONGTEXT,
                SOHIEU TEXT,
                NAMSINH TEXT,
                QUEQUAN TEXT,
                VAOCAND TEXT,
                CAPBAC TEXT,
                CHUCVU TEXT,
                DONVI TEXT,
                PHANLOAI TEXT
            )"
                Using cmdTao As New OleDbCommand(taoBang, conn)
                    cmdTao.ExecuteNonQuery()
                End Using

                ' Ghi dữ liệu
                Using transaction = conn.BeginTransaction()
                    Using insertCmd As New OleDbCommand("
                INSERT INTO DANH_SACH 
                (STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI)
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", conn, transaction)

                        For i = 0 To 9
                            insertCmd.Parameters.Add(New OleDbParameter())
                        Next

                        Dim stt As Integer = 1
                        For i As Integer = 0 To data.GetLength(0) - 1
                            insertCmd.Parameters(0).Value = stt
                            insertCmd.Parameters(1).Value = data(i, 1)
                            insertCmd.Parameters(2).Value = Replace(data(i, 2), "'", "")
                            insertCmd.Parameters(3).Value = Replace(data(i, 3), "'", "")
                            insertCmd.Parameters(4).Value = data(i, 4)
                            insertCmd.Parameters(5).Value = Replace(data(i, 5), "'", "")
                            insertCmd.Parameters(6).Value = data(i, 6)
                            insertCmd.Parameters(7).Value = data(i, 7)
                            insertCmd.Parameters(8).Value = data(i, 8)
                            insertCmd.Parameters(9).Value = data(i, 9)
                            insertCmd.ExecuteNonQuery()
                            stt += 1
                        Next

                        transaction.Commit()
                    End Using
                End Using
            End Using

            ' B9: Thông báo thành công
            MessageBox.Show("✅ Đã nạp dữ liệu thành công vào CSDL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            GhiNhatKy("Nạp dữ liệu từ Excel vào Access")
            OpenChildForm(New TrangChu)

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            ' B10: Giải phóng Excel
            Try
                If workbook IsNot Nothing Then
                    workbook.Close(False)
                    Marshal.ReleaseComObject(workbook)
                End If
                If excelApp IsNot Nothing Then
                    excelApp.Quit()
                    Marshal.ReleaseComObject(excelApp)
                End If
            Catch
            End Try
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    Private Sub CSDL_xuatdata_Click(sender As Object, e As EventArgs) Handles CSDL_xuatdata.Click
        XuatDuLieuTuAccessRaExcel()
        GhiNhatKy("Xuat data tu csdl ra tep Excel")
    End Sub


    Public Sub XuatDuLieuTuAccessRaExcel()
        ' Xác định thư mục mặc định là "Desktop cho chắc
        Dim thuMucMacDinh As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        Dim tenGoc As String = "DanhSach"
        Dim extension As String = ".xlsx"
        Dim tenFile As String = tenGoc & extension
        Dim dem As Integer = 1
        ' Tìm tên file chưa tồn tại
        Do While System.IO.File.Exists(System.IO.Path.Combine(thuMucMacDinh, tenFile))
            tenFile = tenGoc & "_" & dem & extension
            dem += 1
        Loop
        ' Hiển thị SaveFileDialog với tên file gợi ý không trùng
        Dim saveDialog As New SaveFileDialog With {
        .Filter = "Excel Files (*.xlsx)|*.xlsx",
        .Title = "Chọn nơi lưu tệp Excel",
        .InitialDirectory = thuMucMacDinh,
        .FileName = tenFile
    }
        If saveDialog.ShowDialog() <> DialogResult.OK Then Exit Sub
        Dim duongDanExcel As String = saveDialog.FileName
        ' Kết nối Access và truy xuất dữ liệu
        Using conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh),
          cmd As New OleDbCommand("SELECT STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI FROM DANH_SACH ORDER BY STT", conn),
          adapter As New OleDbDataAdapter(cmd)
            Dim dt As New DataTable()
            Try
                conn.Open()
                adapter.Fill(dt)
            Catch ex As Exception
                MessageBox.Show("Không thể kết nối CSDL: " & ex.Message)
                Exit Sub
            End Try

            If dt.Rows.Count = 0 Then
                MessageBox.Show("CSDL không có dữ liệu để xuất!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            ' Tạo ứng dụng Excel
            Dim excelApp As New Excel.Application
            Dim workbook As Excel.Workbook = excelApp.Workbooks.Add()
            Dim worksheet As Excel.Worksheet = workbook.Sheets(1)
            worksheet.Name = "DANH_SACH"
            ' Ghi tiêu đề
            For i As Integer = 0 To dt.Columns.Count - 1
                worksheet.Cells(1, i + 1) = dt.Columns(i).ColumnName
            Next
            ' Tạo mảng dữ liệu 2 chiều để ghi nhanh
            Dim data(dt.Rows.Count - 1, dt.Columns.Count - 1) As String
            Dim cotCanThemDauNhay As String() = {"SOHIEU", "NAMSINH", "VAOCAND"}

            For i As Integer = 0 To dt.Rows.Count - 1
                For j As Integer = 0 To dt.Columns.Count - 1
                    Dim colName As String = dt.Columns(j).ColumnName
                    Dim val As String = dt.Rows(i)(j).ToString()

                    If cotCanThemDauNhay.Contains(colName) Then
                        data(i, j) = "'" & val
                    Else
                        data(i, j) = val
                    End If
                Next
            Next
            ' Ghi dữ liệu vào Excel
            worksheet.Range("A2").Resize(dt.Rows.Count, dt.Columns.Count).Value = data
            workbook.SaveAs(duongDanExcel)
            workbook.Close()
            excelApp.Quit()
            ' Giải phóng tài nguyên
            GiaiPhongCOM(worksheet)
            GiaiPhongCOM(workbook)
            GiaiPhongCOM(excelApp)
            MessageBox.Show("Xuất Excel thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Using
    End Sub
    Private Sub GiaiPhongCOM(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
        Catch ex As Exception
        Finally
            GC.Collect()
        End Try
    End Sub

    Private Sub CSDL_truycap_csdl1_Click(sender As Object, e As EventArgs) Handles CSDL_truycap_csdl1.Click
        GhiNhatKy("Truy cap CSDL chinh")
        Dim filePath1 As String = Path.Combine(Application.StartupPath, "csdl_system_1", "csdlaccesschinh.accdb")
        ' Đường dẫn tệp trong thư mục csdl_system_2
        Dim filePath2 As String = Path.Combine(Application.StartupPath, "csdl_system_2", "csdlaccesschinh.accdb")

        ' Kiểm tra xem tệp có tồn tại trong cả hai thư mục
        If Not File.Exists(filePath1) AndAlso Not File.Exists(filePath2) Then
            MessageBox.Show("❌ Không tìm thấy tệp CSDL chính trong cả hai thư mục (csdl_system_1 và csdl_system_2): " & vbCrLf & filePath1 & vbCrLf & filePath2, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy("Truy cap CSDL chinh, khong tim thay tep CSDL 1")
            Exit Sub
        End If
        ' Mở kết nối đến CSDL phụ để kiểm tra mật khẩu
        Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Path.Combine(Application.StartupPath, "csdl_system_1", "csdlaccessphu.accdb")
        If Not File.Exists(Path.Combine(Application.StartupPath, "csdl_system_1", "csdlaccessphu.accdb")) Then
            connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Path.Combine(Application.StartupPath, "csdl_system_2", "csdlaccessphu.accdb")
        End If
        Dim conn As New OleDb.OleDbConnection(connStr)

        Try
            conn.Open()
            ' Yêu cầu người dùng nhập mật khẩu
            Dim enteredPassword As String = InputBox("Nhập mật khẩu để mở CSDL chính:", "Mật khẩu", "")
            ' Kiểm tra nếu người dùng không nhập mật khẩu hoặc mật khẩu sai
            If String.IsNullOrEmpty(enteredPassword) Then
                MessageBox.Show("❌ Mật khẩu không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GhiNhatKy("Truy cap CSDL chinh, khai bao mat khau khong hop le")
                Exit Sub
            End If
            ' Kiểm tra mật khẩu trong bảng ADMIN (với STT = 1 hoặc STT = 2)
            Dim query As String = "SELECT MATKHAU FROM ADMIN WHERE STT = 1 OR STT = 2"
            Dim cmd As New OleDb.OleDbCommand(query, conn)
            Dim reader As OleDb.OleDbDataReader = cmd.ExecuteReader()
            Dim passwordValid As Boolean = False
            While reader.Read()
                If enteredPassword = reader("MATKHAU").ToString() Then
                    passwordValid = True
                    Exit While
                End If
            End While
            reader.Close()
            ' Nếu mật khẩu không hợp lệ
            If Not passwordValid Then
                MessageBox.Show("❌ Mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GhiNhatKy("Truy cap CSDL chinh, khai bao mat khau khong hop le")
                Exit Sub
            End If
            Dim psi As New ProcessStartInfo(filePath1)
            If Not File.Exists(filePath1) Then
                psi.FileName = filePath2
            End If
            psi.UseShellExecute = True
            Process.Start(psi)
        Catch ex As Exception
            MessageBox.Show("❌ Không thể mở CSDL chính: " & vbCrLf & ex.Message, "Lỗi khi mở", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy("Truy cap CSDL chinh, loikhong mo duoc tep csdl")
        Finally
            ' Đóng kết nối khi xong
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
        GhiNhatKy("Truy cap CSDL chinh, thanh cong mo duoc tep CSDL")
    End Sub

    Private Sub CSDL_truycapcsdlexcel_Click(sender As Object, e As EventArgs) Handles CSDL_truycapcsdlexcel.Click
        ' Gọi form đăng nhập và kiểm tra kết quả
        Dim frmDangNhap As New Form9
        Dim result = frmDangNhap.ShowDialog
        If result <> DialogResult.OK Then
            GhiNhatKy("Truy cập vao co so du lieu tu Menu TrangChu khong thanh cong")
            Exit Sub
        End If

        ' Kiểm tra tệp Excel có tồn tại không
        If Not File.Exists(csdl_excel) Then
            MessageBox.Show("❌ Không tìm thấy tệp Excel! Kiểm tra lại đường dẫn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Mở Excel
        Dim excelApp As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing

        Try
            excelApp = New Excel.Application
            workbook = excelApp.Workbooks.Open(csdl_excel, [ReadOnly]:=False)
            excelApp.Visible = True

            ' Chọn sheet LOAI_1 và ô A1
            Dim worksheet As Excel.Worksheet = TryCast(workbook.Sheets("LOAI_1"), Excel.Worksheet)
            If worksheet IsNot Nothing Then
                worksheet.Activate()
                worksheet.Range("A1").Select()
            Else
                MessageBox.Show("Không tìm thấy Sheet 'LOAI_1' trong tệp Excel.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            GhiNhatKy("Truy cập vào CSDL EX thành công")

            ' ⚠ KHÔNG GIẢI PHÓNG COM Ở ĐÂY → giữ Excel mở sau khi code kết thúc

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi mở tệp Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy("Lỗi khi mở Excel: " & ex.Message)
            ' Nếu có lỗi → đóng và giải phóng
            If workbook IsNot Nothing Then workbook.Close(False)
            If excelApp IsNot Nothing Then excelApp.Quit()
            If workbook IsNot Nothing Then Giaiphongexcel(workbook)
            If excelApp IsNot Nothing Then Giaiphongexcel(excelApp)
        End Try
    End Sub
    Public Shared Sub Giaiphongexcel(ByRef obj As Object)
        Try
            If obj IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
                obj = Nothing
            End If
        Catch
            obj = Nothing
        Finally
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    Private Sub CSDL_truycap_csdl2_Click(sender As Object, e As EventArgs) Handles CSDL_truycap_csdl2.Click
        ' Đường dẫn tệp trong thư mục csdl_system_1
        Dim filePath1 As String = Path.Combine(Application.StartupPath, "csdl_system_1", "csdlaccessphu.accdb")
        ' Đường dẫn tệp trong thư mục csdl_system_2
        Dim filePath2 As String = Path.Combine(Application.StartupPath, "csdl_system_2", "csdlaccessphu.accdb")

        ' Kiểm tra xem tệp có tồn tại trong cả hai thư mục
        If Not File.Exists(filePath1) AndAlso Not File.Exists(filePath2) Then
            MessageBox.Show("❌ Không tìm thấy tệp CSDL phụ trong cả hai thư mục (csdl_system_1 và csdl_system_2): " & vbCrLf & filePath1 & vbCrLf & filePath2, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy("Truy cap CSDL chinh, khai bao mat khau khong hop le")
            Exit Sub
        End If
        ' Mở kết nối đến CSDL phụ
        Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & If(File.Exists(filePath1), filePath1, filePath2)
        Using conn As New OleDb.OleDbConnection(connStr)
            Try
                conn.Open()
                ' Yêu cầu người dùng nhập mật khẩu
                Dim enteredPassword As String = InputBox("Nhập mật khẩu để mở CSDL phụ:", "Mật khẩu", "")
                ' Kiểm tra nếu người dùng không nhập mật khẩu hoặc mật khẩu sai
                If String.IsNullOrEmpty(enteredPassword) Then
                    MessageBox.Show("❌ Mật khẩu không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    GhiNhatKy("Truy cap CSDL chinh, khai bao mat khau khong hop le")
                    Exit Sub
                End If
                ' Kiểm tra mật khẩu trong bảng ADMIN (với STT = 1 hoặc STT = 2)
                Dim query As String = "SELECT MATKHAU FROM ADMIN WHERE STT = 1 OR STT = 2"
                Using cmd As New OleDb.OleDbCommand(query, conn)
                    Using reader As OleDb.OleDbDataReader = cmd.ExecuteReader()
                        Dim passwordValid As Boolean = False
                        While reader.Read()
                            If enteredPassword = reader("MATKHAU").ToString() Then
                                passwordValid = True
                                Exit While
                            End If
                        End While

                        ' Nếu mật khẩu không hợp lệ
                        If Not passwordValid Then
                            MessageBox.Show("❌ Mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If
                    End Using
                End Using
                ' Nếu mật khẩu hợp lệ, mở tệp CSDL phụ
                Dim psi As New ProcessStartInfo(filePath1) With {
                .UseShellExecute = True
            }
                Process.Start(psi)
            Catch ex As Exception
                MessageBox.Show("❌ Không thể mở CSDL phụ: " & vbCrLf & ex.Message, "Lỗi khi mở", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GhiNhatKy("Truy cap CSDL chinh, loikhong mo duoc tep csdl")
            End Try
        End Using
        GhiNhatKy("Truy cap CSDL chinh, thanh cong mo duoc tep CSDL")
    End Sub

    Private Async Sub CSDL_kiemtraketnoiac_Click(sender As Object, e As EventArgs) Handles CSDL_kiemtraketnoiac.Click
        ' Tạo form thông báo có ProgressBar
        Dim thongBao As New Form With {
        .Size = New Size(350, 150),
        .StartPosition = FormStartPosition.CenterScreen,
        .FormBorderStyle = FormBorderStyle.FixedDialog,
        .ControlBox = False,
        .TopMost = True,
        .Text = "Đang kiểm tra kết nối"
    }

        Dim lblMessage As New Label With {
        .Text = "🔄 Đang xử lý ... 0 %",
        .AutoSize = True,
        .Location = New Point(30, 20)
    }

        Dim progressBar As New ProgressBar With {
        .Location = New Point(30, 50),
        .Size = New Size(280, 25),
        .Maximum = 100,
        .Value = 0
    }

        With thongBao
            .Controls.Add(lblMessage)
            .Controls.Add(progressBar)
            .Show()
        End With
        Dim msg As String = ""
        Dim basePath = AppDomain.CurrentDomain.BaseDirectory
        Dim csdl1 = Path.Combine(basePath, "csdl_system_1", "csdlaccesschinh.accdb")
        Dim csdl2 = Path.Combine(basePath, "csdl_system_2", "csdlaccessphu.accdb")
        Dim TonTaiCSDL1 As Boolean = File.Exists(csdl1)
        Dim TonTaiCSDL2 As Boolean = File.Exists(csdl2)

        Try
            ' Bước 1: Kiểm tra tồn tại tệp
            Await Task.Delay(500)
            progressBar.Value = 20
            lblMessage.Text = "🔄 Đang xử lý ... 20 %"

            ' Kiểm tra tồn tại CSDL và tạo thông báo
            If TonTaiCSDL1 AndAlso TonTaiCSDL2 Then
                msg &= "✅ Cả hai CSDL 1 và 2 đều tồn tại." & vbCrLf
            ElseIf TonTaiCSDL1 Then
                msg &= "⚠ CSDL 2 không tồn tại! Chỉ còn CSDL 1." & vbCrLf
            ElseIf TonTaiCSDL2 Then
                msg &= "⚠ CSDL 1 không tồn tại! Chỉ còn CSDL 2." & vbCrLf
            Else
                msg &= "❌ Cả hai CSDL 1 và 2 đều không tồn tại!" & vbCrLf
            End If
            ' Bước 2: Xác định đang dùng CSDL nào
            Await Task.Delay(500)
            progressBar.Value = 40
            lblMessage.Text = "🔄 Đang xử lý ... 40 %"

            If csdlaccesschinh = csdl1 Then
                msg &= "🟢 Hệ thống đang sử dụng CSDL 1." & vbCrLf
            ElseIf csdlaccesschinh = csdl2 Then
                msg &= "🟠 Hệ thống đang sử dụng CSDL 2." & vbCrLf
            Else
                msg &= "🔴 Hệ thống không tìm thấy CSDL nào để sử dụng!" & vbCrLf
            End If

            ' Bước 3: Kiểm tra kết nối CSDL hiện tại
            Await Task.Delay(500)
            progressBar.Value = 60
            lblMessage.Text = "🔄 Đang xử lý ... 60 %"

            If Not String.IsNullOrEmpty(csdlaccesschinh) AndAlso File.Exists(csdlaccesschinh) Then
                Using conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh & ";Persist Security Info=False;Mode=Share Deny None;")
                    Try
                        conn.Open()
                        progressBar.Value = 90
                        lblMessage.Text = "🔄 Đang xử lý ... 90 %"
                        msg &= "✅ Kết nối CSDL thành công!" & vbCrLf
                    Catch ex As Exception
                        msg &= "❌ Lỗi kết nối: " & ex.Message & vbCrLf
                    End Try
                End Using
            Else
                msg &= "❌ Không thể kiểm tra kết nối: CSDL không tồn tại!" & vbCrLf
            End If

        Catch ex As Exception
            msg &= "❌ Lỗi khi kiểm tra kết nối: " & ex.Message & vbCrLf
        End Try

        ' Hoàn tất
        Await Task.Delay(300)
        progressBar.Value = 100
        lblMessage.Text = "✅ Hoàn tất kiểm tra!"
        Await Task.Delay(800)
        thongBao.Close()

        MessageBox.Show(msg, "Kết quả kiểm tra CSDL", MessageBoxButtons.OK, MessageBoxIcon.Information)
        GhiNhatKy("Kiem tra ket noi duong truyen csdl Acess 1 & 2 voi phan mem")
        Amthanhsys()
    End Sub

    Public Sub Amthanhsys()
        Try
            Dim giaTriAmBao As String = My.Settings.ComAmbaoValue
            If giaTriAmBao = "On" Then
                Try
                    Console.Beep(1200, 200)
                Catch ex As Exception
                    Debug.WriteLine("Máy không hỗ trợ Console.Beep: " & ex.Message)
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi kiểm tra âm báo: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Trogiup_thongtinveungdung_Click(sender As Object, e As EventArgs) Handles Trogiup_thongtinveungdung.Click
        If Not Form14.Visible Then Form14.Show()
        Form14.HienThongTinUngDung()
        GhiNhatKy("Khai thac thong tin phan mem")
        Amthanhsys()
    End Sub

    Private Function KiểmTraTươngThíchCSQL(connectionString As String) As String
        Dim result As String = ""
        Try
            ' Tạo kết nối tới CSDL Access
            Using connection As New OleDbConnection(connectionString)
                connection.Open()
                ' Nếu kết nối thành công, trả về thông báo tương thích
                result = "1. Token	- Chứa mã xác nhận quyền truy cập hệ thống hợp lệ."
            End Using
        Catch ex As OleDbException
            ' Nếu có lỗi xảy ra, hiển thị thông báo lỗi về tương thích
            If ex.Message.Contains("Could not find file") Then
                result = "Lỗi: Không tìm thấy tệp CSDL hoặc tệp bị hỏng."
            ElseIf ex.Message.Contains("No process is on the other end of the pipe") Then
                result = "Lỗi: Không thể kết nối tới Access. Kiểm tra lại phiên bản và cấu hình."
            Else
                result = "Lỗi kết nối: " & ex.Message
            End If
        End Try
        Return result
    End Function

    ' Hàm kiểm tra tương thích CSDL (đổi tên hàm để tránh xung đột)
    Private Function KiểmTraCSDL(connectionString As String) As String
        Try
            ' Kiểm tra kết nối đến CSDL
            Using conn As New OleDb.OleDbConnection(connectionString)
                conn.Open()
                If conn.State = ConnectionState.Open Then
                    Return "Kết nối thành công với CSDL."
                Else
                    Return "Lỗi kết nối CSDL."
                End If
            End Using
        Catch ex As Exception
            Return "Lỗi khi kết nối CSDL: " & ex.Message
        End Try
    End Function

    Private Function GetSystemInfoFromCMD() As List(Of String)
        Dim output As New List(Of String)()
        Dim p As New Process()
        With p.StartInfo
            .FileName = "cmd.exe"
            .Arguments = "/c systeminfo"
            .RedirectStandardOutput = True
            .UseShellExecute = False
            .CreateNoWindow = True
        End With
        p.Start()
        While Not p.StandardOutput.EndOfStream
            Dim line = p.StandardOutput.ReadLine()
            If Not String.IsNullOrWhiteSpace(line) AndAlso
            (line.Contains("OS") OrElse line.Contains("Processor") OrElse line.Contains("Domain") OrElse line.Contains("Host")) Then
                output.Add(line.Trim())
            End If
        End While
        p.WaitForExit()
        Return output
    End Function

    Private Function GetOfficeVersionFromCOM() As String
        Try
            Dim obj = CreateObject("Excel.Application")
            Dim ver = obj.Version
            obj.Quit()
            Return "Excel COM version: " & ver
        Catch
            Return "Không tìm thấy Excel thông qua COM."
        End Try
    End Function

    Private Function GetAccessVersion() As String
        Try
            Dim obj = CreateObject("Access.Application")
            Dim ver = obj.Version
            obj.Quit()
            Return "Access COM version: " & ver
        Catch
            Return "Không tìm thấy Access thông qua COM."
        End Try
    End Function

    Private Function GetWordVersion() As String
        Try
            Dim obj = CreateObject("Word.Application")
            Dim ver = obj.Version
            obj.Quit()
            Return "Word COM version: " & ver
        Catch
            Return "Không tìm thấy Word thông qua COM."
        End Try
    End Function

    Private Function KiemTraTuongThichCSQL(connStr As String) As String
        Try
            Using conn As New OleDb.OleDbConnection(connStr)
                conn.Open()
                Dim cmd As New OleDb.OleDbCommand("SELECT COUNT(*) FROM DANH_SACH", conn)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                conn.Close()
                Return "Kết nối CSDL thành công. Số bản ghi: " & count
            End Using
        Catch ex As Exception
            Return "Lỗi truy cập CSDL: " & ex.Message
        End Try
    End Function

    Private Sub Trogiup_thongtinoffice_Click(sender As Object, e As EventArgs) Handles Trogiup_thongtinoffice.Click
        ' Tạo Form hiển thị tiến trình
        Dim progressForm As New Form With {
        .Size = New Size(350, 150),
        .StartPosition = FormStartPosition.CenterScreen,
        .FormBorderStyle = FormBorderStyle.FixedDialog,
        .ControlBox = False,
        .TopMost = True,
        .Text = "Kết quả khai thác thông tin"
    }

        ' Tạo Label để hiển thị thông báo
        Dim lblMessage As New Label With {
        .Text = "🔄 Đang xử lý ... 10 %",
        .AutoSize = True,
        .Location = New Point(30, 20),
        .Font = New Font("Arial", 10, FontStyle.Regular)
    }
        progressForm.Controls.Add(lblMessage)

        ' Tạo ProgressBar để hiển thị tiến trình
        Dim progressBar As New ProgressBar With {
        .Location = New Point(30, 50),
        .Size = New Size(280, 25),
        .Maximum = 100,
        .Value = 10, ' Bắt đầu với giá trị là 10
        .Style = ProgressBarStyle.Blocks ' Thay đổi kiểu để có thanh tiến trình dễ nhìn
    }
        progressForm.Controls.Add(progressBar)

        ' Hiển thị form tiến trình
        progressForm.Show()
        Application.DoEvents() ' Đảm bảo rằng form được vẽ xong trước khi tiếp tục xử lý

        Dim thongBao As New System.Text.StringBuilder()
        thongBao.AppendLine("🔍 KẾT QUẢ KHẢO SÁT HỆ THỐNG")

        ' 1. Hệ điều hành
        Try
            thongBao.AppendLine(vbCrLf & "===== HỆ ĐIỀU HÀNH =====")
            Dim sysInfo = GetSystemInfoFromCMD()
            For i As Integer = 0 To sysInfo.Count - 1
                thongBao.AppendLine("• " & sysInfo(i))
                progressBar.Value = CInt(10 + ((i + 1) / sysInfo.Count) * 30) ' Cập nhật tiến trình từ 10% đến 40%
                lblMessage.Text = $"🔄 Đang xử lý ... {progressBar.Value} %"
                Application.DoEvents() ' Cập nhật giao diện
            Next
        Catch ex As Exception
            thongBao.AppendLine("❌ Lỗi hệ điều hành: " & ex.Message)
            GhiNhatKy("Lỗi hệ điều hành: " & ex.Message)
        End Try

        ' 2. Office
        Try
            With thongBao
                .AppendLine(vbCrLf & "===== THÔNG TIN OFFICE =====")
                .AppendLine("• " & GetOfficeVersionFromCOM())
                .AppendLine("• " & GetAccessVersion())
                .AppendLine("• " & GetWordVersion())
            End With
            progressBar.Value = 40 ' Cập nhật tiến trình lên 40%
            lblMessage.Text = $"🔄 Đang xử lý ... {progressBar.Value} %"
            Application.DoEvents()
        Catch ex As Exception
            thongBao.AppendLine("❌ Lỗi Office: " & ex.Message)
            GhiNhatKy("Lỗi Office: " & ex.Message)
        End Try

        ' 3. CSDL
        Try
            thongBao.AppendLine(vbCrLf & "===== KIỂM TRA CSDL =====")
            If String.IsNullOrEmpty(csdlaccesschinh) OrElse Not IO.File.Exists(csdlaccesschinh) Then
                thongBao.AppendLine("❌ CSDL không hợp lệ hoặc không tồn tại!")
            Else
                Dim ketQua As String = KiemTraTuongThichCSQL("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
                thongBao.AppendLine("• " & ketQua)
            End If
            progressBar.Value = 60 ' Cập nhật tiến trình lên 60%
            lblMessage.Text = $"🔄 Đang xử lý ... {progressBar.Value} %"
            Application.DoEvents()
        Catch ex As Exception
            thongBao.AppendLine("❌ Lỗi kiểm tra CSDL: " & ex.Message)
            GhiNhatKy("Lỗi kiểm tra CSDL: " & ex.Message)
        End Try

        thongBao.AppendLine(vbCrLf & "✅ Đã hoàn tất khảo sát.")
        progressBar.Value = 100 ' Cập nhật tiến trình lên 100%
        lblMessage.Text = "✅ Xử lý hoàn tất!"
        ' Đảm bảo tiến trình được cập nhật và form đóng lại sau khi hoàn thành
        Application.DoEvents()
        progressForm.Close()
        ' Sao chép vào clipboard (nếu cần)
        Try : Clipboard.SetText(thongBao.ToString()) : Catch : End Try
        ' Hiển thị thông báo bằng MsgBox (chia nhỏ nếu quá dài)
        Dim message As String = thongBao.ToString()
        If message.Length < 4000 Then
            MsgBox(message, MsgBoxStyle.Information, "Thông tin hệ thống")
        Else
            ' Nếu quá dài, chia đôi và hiển thị 2 MsgBox
            Dim midPoint As Integer = message.Length \ 2
            MsgBox(message.Substring(0, midPoint), MsgBoxStyle.Information, "Thông tin hệ thống (1/2)")
            MsgBox(message.Substring(midPoint), MsgBoxStyle.Information, "Thông tin hệ thống (2/2)")
        End If
    End Sub

    Private Async Sub CSDL_kiemtraketnoiex_Click(sender As Object, e As EventArgs) Handles CSDL_kiemtraketnoiex.Click
        Try
            ' Ghi nhật ký + phát âm
            GhiNhatKy("Kiem tra ket noi duong truyen csdl voi phan mem")
            Amthanhsys()
            ' Tạo form thông báo
            Dim frmThongBao As New Form With {
            .Size = New Size(400, 150),
            .StartPosition = FormStartPosition.CenterScreen,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .ControlBox = False,
            .TopMost = True,
            .Text = "🔍 Đang kiểm tra kết nối Excel"
        }
            ' Label thông báo
            Dim lblMessage As New Label With {
            .Text = "🔄 Bắt đầu kiểm tra...",
            .AutoSize = False,
            .Size = New Size(350, 30),
            .Location = New Point(25, 20)
        }

            ' ProgressBar tiến trình
            Dim progressBar As New ProgressBar With {
            .Location = New Point(25, 60),
            .Size = New Size(340, 25),
            .Minimum = 0,
            .Maximum = 100,
            .Value = 0
        }
            With frmThongBao
                .Controls.Add(lblMessage)
                .Controls.Add(progressBar)
                .Show()
            End With
            ' Bắt đầu kiểm tra
            Await Task.Delay(500)
            progressBar.Value = 10
            lblMessage.Text = "🔍 Đang kiểm tra tồn tại tệp Excel..."
            Dim basePath = AppDomain.CurrentDomain.BaseDirectory
            Dim excel1 = Path.Combine(basePath, "csdl_system_1", "csdl_excel.xlsx")
            Dim excel2 = Path.Combine(basePath, "csdl_system_2", "csdl_excel.xlsx")
            Dim tonTaiExcel1 = Await Task.Run(Function() File.Exists(excel1))
            Dim tonTaiExcel2 = Await Task.Run(Function() File.Exists(excel2))
            progressBar.Value = 40
            lblMessage.Text = "🛠 Đang kiểm tra và xử lý lỗi tệp Excel..."

            If tonTaiExcel1 Then Await KiemTraVaSuaLoiTepAsync(excel1)
            If tonTaiExcel2 Then Await KiemTraVaSuaLoiTepAsync(excel2)

            progressBar.Value = 70
            lblMessage.Text = "📋 Đang tạo nội dung thông báo..."

            Dim thongBao As New Text.StringBuilder()
            thongBao.AppendLine("📄 Kết quả kiểm tra CSDL Excel:")

            If tonTaiExcel1 AndAlso tonTaiExcel2 Then
                thongBao.AppendLine("✅ Cả hai tệp Excel 1 và 2 đều tồn tại và đã kiểm tra lỗi.")
            ElseIf tonTaiExcel1 Then
                thongBao.AppendLine("⚠ Chỉ tìm thấy tệp Excel 1. Tệp Excel 2 không tồn tại!")
            ElseIf tonTaiExcel2 Then
                thongBao.AppendLine("⚠ Chỉ tìm thấy tệp Excel 2. Tệp Excel 1 không tồn tại!")
            Else
                thongBao.AppendLine("❌ Không tìm thấy cả hai tệp Excel 1 và 2!")
            End If

            If csdl_excel = excel1 Then
                thongBao.AppendLine("🟢 Hệ thống đang sử dụng tệp Excel 1.")
            ElseIf csdl_excel = excel2 Then
                thongBao.AppendLine("🟠 Hệ thống đang sử dụng tệp Excel 2.")
            Else
                thongBao.AppendLine("🔴 Không có tệp Excel nào đang được sử dụng!")
            End If
            progressBar.Value = 100
            lblMessage.Text = "✅ Hoàn tất kiểm tra!"
            Await Task.Delay(700)
            frmThongBao.Close()
            MessageBox.Show(thongBao.ToString(), "Kết quả kiểm tra CSDL Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi kiểm tra tệp Excel: " & ex.Message, "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As UInteger, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    Private Const WM_CLOSE As UInteger = &H10
    Public Shared Async Function KiemTraVaSuaLoiTepAsync(filePath As String) As Task
        Try
            ' Giả lập thời gian kiểm tra
            Await Task.Delay(1000)
            Dim connectionString As String =
        "Provider=Microsoft.ACE.OLEDB.12.0;" &
        "Data Source=" & filePath & ";" &
        "Extended Properties='Excel 12.0 Xml;HDR=YES;'"

            Using conn As New OleDb.OleDbConnection(connectionString)
                Await Task.Run(Sub()
                                   conn.Open()
                                   Dim schemaTable = conn.GetOleDbSchemaTable(OleDb.OleDbSchemaGuid.Tables, Nothing)
                               End Sub)
            End Using

        Catch ex As Exception
            ' Ghi log bằng MsgBox
            MessageBox.Show("❌ Không thể mở tệp: " & Path.GetFileName(filePath) &
                    vbCrLf & "→ " & ex.Message,
                    "Lỗi khi kiểm tra tệp Excel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
        End Try
    End Function

    Public Sub Trogiup_huongdannapmoicsdl_Click(sender As Object, e As EventArgs) Handles Trogiup_huongdannapmoicsdl.Click
        Try
            Dim exePath As String = Application.StartupPath
            Dim sourceFile As String = Path.Combine(exePath, "csdl_ho_tro", "hotro1.dll")
            Dim tempDocx As String = Path.Combine(exePath, "csdl_ho_tro", "Huong_dan_nap_data.docx")
            ' 1. Tìm xem file .docx có đang mở không
            For Each proc As Process In Process.GetProcessesByName("WINWORD")
                Try
                    If Not proc.HasExited AndAlso proc.MainWindowTitle.Contains("huong_dan_nap_data", StringComparison.OrdinalIgnoreCase) Then
                        ' Gửi tín hiệu đóng cửa sổ Word
                        SendMessage(proc.MainWindowHandle, WM_CLOSE, 0, 0)
                        proc.WaitForExit()
                    End If
                Catch ex As Exception
                    ' Bỏ qua lỗi nếu không thể đóng
                End Try
            Next
            ' 2. Nếu file .docx đã tồn tại thì mở luôn, không cần copy
            If File.Exists(tempDocx) Then
                OpenWordFile(tempDocx)
                Exit Sub
            End If
            ' 3. Nếu chưa có thì kiểm tra file gốc .mdf
            If Not File.Exists(sourceFile) Then
                MessageBox.Show("Không tìm thấy tệp hỗ trợ: " & sourceFile, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            ' 4. Copy và đổi tên từ .mdf sang .docx
            File.Copy(sourceFile, tempDocx)
            ' 5. Mở file .docx vừa tạo
            OpenWordFile(tempDocx)
        Catch ex As Exception
            MessageBox.Show("Đã xảy ra lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        GhiNhatKy("Doc huong dan nap data vao CSDL")
    End Sub

    Private Sub OpenWordFile(docxPath As String)
        Try
            ' Khởi tạo đối tượng Process với cú pháp ngắn gọn
            Dim p As New Process With {
            .StartInfo = New ProcessStartInfo(docxPath) With {
                .UseShellExecute = True
            },
            .EnableRaisingEvents = True
        }
            ' Khi người dùng đóng file Word thì xóa
            AddHandler p.Exited, Sub()
                                     Try
                                         If File.Exists(docxPath) Then
                                             File.Delete(docxPath)
                                         End If
                                     Catch ex As Exception
                                         ' Bỏ qua nếu lỗi khi xóa
                                     End Try
                                 End Sub
            p.Start()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi mở file Word: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub Congcu_khoiphuchethong_Click(sender As Object, e As EventArgs) Handles Congcu_khoiphuchethong.Click
        ' Tạo một Form hiển thị tiến trình
        Dim thongBao As New Form With {
        .Size = New Size(400, 150),
        .StartPosition = FormStartPosition.CenterScreen,
        .FormBorderStyle = FormBorderStyle.FixedDialog,
        .ControlBox = False,
        .TopMost = True,
        .Text = "🔄 Đang khôi phục cơ sở dữ liệu"
    }

        ' Label hiển thị phần trăm
        Dim lblMessage As New Label With {
        .Text = "🔄 Tiến trình ... 0%",
        .AutoSize = True,
        .Location = New Point(30, 20)
    }

        ' ProgressBar hiển thị % tiến trình
        Dim progressBar As New ProgressBar With {
        .Location = New Point(30, 60),
        .Size = New Size(thongBao.ClientSize.Width - 60, 25),
        .Maximum = 100,
        .Minimum = 0,
        .Value = 0
    }

        ' Thêm vào form
        thongBao.Controls.Add(lblMessage)
        thongBao.Controls.Add(progressBar)
        thongBao.Show()

        ' Tạo Task chạy song song tiến trình
        Dim restoreTask As Task = Task.Run(Sub()
                                               Try
                                                   ' Mô phỏng tiến trình
                                                   For i As Integer = 1 To 100
                                                       Threading.Thread.Sleep(20) ' Mô phỏng độ trễ
                                                       Dim percent As Integer = i
                                                       ' Cập nhật giao diện từ luồng UI
                                                       lblMessage.Invoke(Sub() lblMessage.Text = $"🔄 Đang khôi phục cơ sở dữ liệu ... {percent} %")
                                                       progressBar.Invoke(Sub() progressBar.Value = percent)
                                                   Next

                                                   ' Gọi hàm khôi phục sau mô phỏng tiến trình
                                                   ''ModuleCSDL2.RestoreBackup()
                                                   ModuleCSDL2.KhoiphucCSDLsys()

                                                   ' Ghi nhật ký
                                                   GhiNhatKy("Khôi phục cơ sở dữ liệu hệ thống")
                                               Catch ex As Exception
                                                   MessageBox.Show("Lỗi trong quá trình khôi phục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                               End Try
                                           End Sub)

        Await restoreTask

        ' Đóng form tiến trình sau khi xong
        If thongBao.InvokeRequired Then
            thongBao.Invoke(Sub() thongBao.Close())
        Else
            thongBao.Close()
        End If

        ' Mở lại form TrangChu
        OpenChildForm(New TrangChu)
    End Sub

    Private Sub ToolStripMenuItem2_Click_2(sender As Object, e As EventArgs) Handles Btn_thongkebangkhen.Click
        OpenChildForm(New DanhSachNguoiCoGiayKhen)
    End Sub
End Class
