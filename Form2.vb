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
Imports System.Windows.Forms
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Public Class TrangChu
    Private Shared ReadOnly DanhSachPhanLoai As String() = {"Loại 1", "Loại 2", "Loại 3", "Loại 4", "Chưa PL"}
    Private currentExpression As String = ""
    Private WithEvents Timer1 As New System.Windows.Forms.Timer()
    Public tenFontMacDinh As String = "Times New Roman"
    Private originalBackColor_LoaiXuat As Color
    Private originalBackColor_XemBanIn As Color
    Private cts As New CancellationTokenSource()
    Private Shared ReadOnly CachXLItems As String() = {"Phương thức 1", "Phương thức 2"}

    Private Sub TrangChu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' 1. Cấu hình form
            Me.WindowState = FormWindowState.Maximized
            Me.MaximizeBox = True
            Me.FormBorderStyle = FormBorderStyle.Sizable
            Me.StartPosition = FormStartPosition.Manual
            Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                                (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
            Me.AcceptButton = Btn_Refresh

            ' 2. Gọi Form5 xử lý nền, ẩn hoàn toàn
            Using frm5 As New Form5()
                With frm5
                    .Opacity = 0
                    .ShowInTaskbar = False
                    .Show()
                    .XuLyTatCa()
                    .Close()
                End With
            End Using

            ' 3. Khởi chạy ProgressBar (nếu có hàm riêng)
            ChayTienTrinhProgressBar()

            ' 4. Nạp dữ liệu lên ListBox1 với BeginUpdate/EndUpdate để mượt
            Dim ngayHienTai As String = DateTime.Now.ToString("dddd, 'ngày' dd 'tháng' MM 'năm' yyyy", New Globalization.CultureInfo("vi-VN"))
            ListBox1.BeginUpdate()
            Try
                ListBox1.Items.Clear()
                ListBox1.Items.AddRange(New String() {
                ngayHienTai,
                "🎉 Chào mừng bạn! Hệ thống đã sẵn sàng.",
                "✅ Hệ thống đang load CSDL!"
            })
                ' Đặt chọn item cuối cùng
                If ListBox1.Items.Count > 0 Then
                    ListBox1.SelectedIndex = ListBox1.Items.Count - 1
                End If
            Finally
                ListBox1.EndUpdate()
            End Try

            ' 5. Cấu hình font cho ListBox1
            With ListBox1
                Try
                    If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
                        .Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
                    Else
                        .Font = New Font("Arial", 12)
                    End If
                Catch
                    ' Mặc định khi lỗi font
                    .Font = New Font("Arial", 12)
                End Try
                .BorderStyle = BorderStyle.None
                .ItemHeight = 22
            End With

            ' 6. Cập nhật font, màu nền, màu chữ (nếu có hàm riêng)
            HamCapNhatFontListBox()
            HamCapNhatMauNenListBox()
            HamCapNhatMauChuListBox()

            ' 7. Nạp combobox tháng, năm
            Com_thang.BeginUpdate()
            Try
                Com_thang.Items.Clear()
                For i As Integer = 1 To 12
                    Com_thang.Items.Add(i.ToString("D2"))
                Next
            Finally
                Com_thang.EndUpdate()
            End Try

            Com_nam.BeginUpdate()
            Try
                Com_nam.Items.Clear()
                Dim namHienTai As Integer = DateTime.Now.Year
                For i As Integer = namHienTai To namHienTai + 5
                    Com_nam.Items.Add(i.ToString())
                Next
            Finally
                Com_nam.EndUpdate()
            End Try

            Com_thang.SelectedItem = DateTime.Now.Month.ToString("D2")
            Com_nam.SelectedItem = DateTime.Now.Year.ToString()

            ' 8. Nạp danh sách phân loại, chọn giá trị mặc định
            If DanhSachPhanLoai IsNot Nothing Then
                Com_phanloaid2.BeginUpdate()
                Try
                    Com_phanloaid2.Items.Clear()
                    Com_phanloaid2.Items.AddRange(DanhSachPhanLoai)
                Finally
                    Com_phanloaid2.EndUpdate()
                End Try
            End If
            Com_phanloaid2.SelectedItem = My.Settings.PhanLoaiTapTheD2

            ' 9. Các Combobox khác chọn theo Settings
            Com_KhaiBaoDiaDiem.SelectedItem = My.Settings.KhaiBaoThongTinDiaChi
            Com_chihuyd.SelectedItem = My.Settings.KhaiBaoThongTinChiHuy
            Com_chucvu.SelectedItem = My.Settings.KhaiBaoThongTinChucVu
            Com_quytac.SelectedItem = My.Settings.DieuKienXuatDuLieu

            ' 10. Cách xử lý
            If Com_CachXL.Items.Count = 0 Then
                Com_CachXL.BeginUpdate()
                Try
                    Com_CachXL.Items.AddRange(CachXLItems)
                Finally
                    Com_CachXL.EndUpdate()
                End Try
            End If
            If Com_CachXL.Items.Contains(My.Settings.CachXuLyMacDinh) Then
                Com_CachXL.SelectedItem = My.Settings.CachXuLyMacDinh
            Else
                Com_CachXL.SelectedIndex = 0
            End If

            ' 11. Các thiết lập âm báo, checkbox
            If My.Settings.ComAmbaoValue IsNot Nothing Then
                Com_ambao.Text = My.Settings.ComAmbaoValue
            End If
            CheckBox_1.Checked = My.Settings.CheckBox_1_State

            ' 12. Nạp dữ liệu hỗ trợ (danh sách tỉnh, chỉ huy, chức vụ)
            NapDanhSachTinhThanh()
            LoadcomboboxChiHuy()
            LoadChucVu()

            ' 13. Bắt đầu Timer
            Timer1.Interval = 1000
            Timer1.Start()

            ' 14. Lưu màu gốc để dùng sau
            originalBackColor_LoaiXuat = Com_LoaiXuat.BackColor
            originalBackColor_XemBanIn = Com_xembanin.BackColor

            ' 15. Cập nhật trạng thái Beep
            ModuleBeep.CapNhatTrangThaiBeep()

            ' 16. Focus combobox Khai báo địa điểm
            Com_KhaiBaoDiaDiem.Focus()

            ' 17. Cập nhật ListBox2 mượt hơn (nếu hàm có BeginUpdate/EndUpdate)
            CapNhatListBox2()

        Catch ex As Exception
            MessageBox.Show("Lỗi khi khởi động chương trình: " & ex.Message,
                        "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Async Sub ChayTienTrinhProgressBar()
        ProgressBar1.Visible = True
        ProgressBar1.ForeColor = Color.LimeGreen
        ProgressBar1.Value = 0
        Dim token = cts.Token
        Try
            Await Task.Run(Sub()
                               For i = 0 To 100
                                   If token.IsCancellationRequested Then Exit Sub
                                   Threading.Thread.Sleep(5)

                                   Dim index = i ' biến cục bộ

                                   If Not Me.IsDisposed AndAlso Me.IsHandleCreated Then
                                       Me.BeginInvoke(Sub()
                                                          If index <= ProgressBar1.Maximum Then
                                                              ProgressBar1.Value = index
                                                          End If
                                                      End Sub)
                                   Else
                                       Exit For ' Nếu form đã bị dispose thì thoát vòng lặp
                                   End If
                               Next

                               Threading.Thread.Sleep(500)

                               If Not token.IsCancellationRequested AndAlso Not Me.IsDisposed AndAlso Me.IsHandleCreated Then
                                   Me.BeginInvoke(Sub()
                                                      ProgressBar1.Value = 0
                                                  End Sub)
                               End If
                           End Sub, token)
        Catch ex As OperationCanceledException
            ' Bỏ qua nếu bị hủy
        End Try
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ModuleTrangthai.KiemTraTrangThaiCSDL(Text_trangthaics1, Text_trangthaics2, Text_trangthaics3)
    End Sub
    Public Sub HamCapNhatFontListBox()
        With ListBox1
            If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
                .Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            Else
                .Font = New Font("Arial", 12)
            End If
            .BorderStyle = BorderStyle.None
            .ItemHeight = 22
        End With
        With ListBox2
            If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
                .Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            Else
                .Font = New Font("Arial", 12)
            End If
            .BorderStyle = BorderStyle.None
            .ItemHeight = 22
        End With
    End Sub

    Public Sub HamCapNhatMauNenListBox()
        Dim mauList = New Dictionary(Of String, Color) From {
        {"Màu trắng", Color.White},
        {"Màu đen", Color.Black},
        {"Màu xám", Color.Silver}
    }
        Dim mauChon = My.Settings.ComMauNenListbox
        Dim mau As Color
        If mauList.TryGetValue(mauChon, mau) Then
            ListBox1.BackColor = mau
            ListBox2.BackColor = mau
        Else
            ListBox1.BackColor = SystemColors.Window
            ListBox2.BackColor = SystemColors.Window
        End If
    End Sub

    Public Sub HamCapNhatMauChuListBox()
        Select Case My.Settings.ComMauChuListbox
            Case "Màu xanh"
                ListBox1.ForeColor = Color.Green
                ListBox2.ForeColor = Color.Green
            Case "Màu xanh đậm"
                ListBox1.ForeColor = Color.Blue
                ListBox2.ForeColor = Color.Blue
            Case "Màu đỏ"
                ListBox1.ForeColor = Color.Red
                ListBox2.ForeColor = Color.Red
            Case "Màu đen"
                If My.Settings.ComMauNenListbox = "Màu đen" Then
                    ListBox1.ForeColor = Color.White
                    ListBox2.ForeColor = Color.White
                Else
                    ListBox1.ForeColor = Color.Black
                    ListBox2.ForeColor = Color.Black
                End If
            Case Else
                ListBox1.ForeColor = SystemColors.WindowText
                ListBox2.ForeColor = SystemColors.WindowText
        End Select
    End Sub
    ' Các biến toàn cục
    Public DemLoai1 As Integer
    Public DemLoai2 As Integer
    Public DemLoai3 As Integer
    Public DemLoai4 As Integer
    Public DemChuaPL As Integer
    Public TongQuanSo As Integer
    Public ketNoiChuoi As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
    Public Sub DemPhanLoai()
        ' Reset các biến đếm
        DemLoai1 = 0
        DemLoai2 = 0
        DemLoai3 = 0
        DemLoai4 = 0
        DemChuaPL = 0
        TongQuanSo = 0
        Try
            Using conn As New OleDb.OleDbConnection(ketNoiChuoi)
                conn.Open()

                ' Đếm tổng số dòng
                Using cmdTong As New OleDb.OleDbCommand("SELECT COUNT(*) FROM DANH_SACH", conn)
                    TongQuanSo = Convert.ToInt32(cmdTong.ExecuteScalar())
                End Using

                ' Đếm theo từng phân loại
                Using cmd As New OleDb.OleDbCommand("SELECT PHANLOAI FROM DANH_SACH", conn)
                    Using reader As OleDb.OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ' Kiểm tra dữ liệu NULL
                            Dim plObj = reader("PHANLOAI")
                            Dim pl As String = If(plObj IsNot DBNull.Value, plObj.ToString().Trim(), "")

                            ' Chuẩn hóa chữ hoa/thường, bỏ khoảng trắng dư thừa
                            pl = pl.ToLowerInvariant()

                            Select Case pl
                                Case "loai 1"
                                    DemLoai1 += 1
                                Case "loai 2"
                                    DemLoai2 += 1
                                Case "loai 3"
                                    DemLoai3 += 1
                                Case "loai 4"
                                    DemLoai4 += 1
                                Case Else
                                    DemChuaPL += 1
                            End Select
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi khi đếm phân loại: " & ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public ThoiGianTruyCap As DateTime = DateTime.Now
    Public Sub CapNhatListBox2()
        DemPhanLoai()

        ' Thời gian hiện tại và thời gian truy cập
        Dim nowDate As Date = DateTime.Now
        Dim Duongdanexe As String = Application.ExecutablePath

        ' Lấy thông tin từ Settings hoặc dùng mặc định
        Dim ngay As String = If(String.IsNullOrEmpty(My.Settings.KhaiBaoThongTinNgay), nowDate.Day.ToString("D2"), My.Settings.KhaiBaoThongTinNgay)
        Dim thang As String = If(String.IsNullOrEmpty(My.Settings.KhaiBaoThongTinThang), nowDate.Month.ToString("D2"), My.Settings.KhaiBaoThongTinThang)
        Dim nam As String = If(String.IsNullOrEmpty(My.Settings.KhaiBaoThongTinNam), nowDate.Year.ToString(), My.Settings.KhaiBaoThongTinNam)
        Dim diachi As String = If(String.IsNullOrEmpty(My.Settings.KhaiBaoThongTinDiaChi), "Địa chỉ chưa khai báo", My.Settings.KhaiBaoThongTinDiaChi)

        ' Chuỗi ngày tháng
        Dim ngayThangDon As String = If(ngay.Trim() <> "",
            $"{diachi}, ngày {ngay} tháng {thang} năm {nam}",
            $"{diachi}, ngày            tháng {thang} năm {nam}")

        ' Các thông tin cấu hình
        Dim trungdoancanhsat As String = My.Settings.DonViTrucThuoc
        Dim donViGoc As String = My.Settings.DonViBanHanh
        Dim chiHuy As String = My.Settings.KhaiBaoThongTinChiHuy
        Dim chucVu As String = My.Settings.KhaiBaoThongTinChucVu
        Dim trangThaiBeep As String = My.Settings.TrangThaiBeep
        Dim sysFontName As String = My.Settings.SysFontName
        Dim sysFontSize As String = My.Settings.SysFontSize.ToString()
        Dim amBaoValue As String = My.Settings.ComAmbaoValue
        Dim phanLoaiTapTheD2 As String = My.Settings.PhanLoaiTapTheD2

        ' Cập nhật ListBox2 theo từng nhóm
        With ListBox2
            .Items.Clear()
            ' Nhóm: Thông tin khai báo
            .Items.AddRange(New String() {
        "Thời gian khởi động hệ thống: " & ThoiGianTruyCap.ToString("HH:mm:ss dd/MM/yyyy"),
        "",
        "Khai báo: " & ngayThangDon,
        "Đơn vị ban hành: " & donViGoc,
        "Trực thuộc: " & trungdoancanhsat,
        "Chỉ huy: " & chiHuy & ", chức vụ: " & chucVu
    })

            ' Nhóm: Hệ thống cấu hình
            .Items.AddRange(New String() {
        "Font hệ thống: " & sysFontName & ", cỡ: " & sysFontSize,
        "Âm thanh: Thông báo - " & amBaoValue & ", Âm khởi động hệ thống - " & trangThaiBeep,
        "Quy tắc xuất tệp:  " & Com_quytac.Text
    })

            ' Nhóm: Phân loại nhân sự
            .Items.AddRange(New String() {
        "Phân loại tập thể Cụm D2: " & phanLoaiTapTheD2,
        $"Tổng quân số: {TongQuanSo} đồng chí",
        $"Số lượng CBCS: Chưa phân loại: {DemChuaPL}; Loại 1: {DemLoai1}; Loại 2: {DemLoai2}; Loại 3: {DemLoai3}; Loại 4: {DemLoai4}"
    })

            ' Nhóm: Thông tin hệ thống
            .Items.AddRange(New String() {
        "Đường dẫn exe: " & Duongdanexe
    })
        End With
        ' Chọn dòng đầu tiên
        If ListBox2.Items.Count > 0 Then
            ListBox2.SelectedIndex = 0
        End If
    End Sub
    Public Sub ChuyenConTroVeDongCuoiListbox1()
        Dim lb As ListBox = ListBox1
        If lb.Items.Count > 0 Then
            lb.SelectedIndex = lb.Items.Count - 1
            lb.TopIndex = lb.SelectedIndex ' Đảm bảo dòng cuối hiển thị trên màn hình
        End If
    End Sub

    Public Sub LoadcomboboxChiHuy()
        Dim ketNoiChuoi As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu
        Dim querySelect As String = "SELECT DISTINCT CAP_BAC_HO_TEN FROM CHI_HUY_D2 WHERE CAP_BAC_HO_TEN IS NOT NULL ORDER BY CAP_BAC_HO_TEN"
        Using ketNoi As New OleDbConnection(ketNoiChuoi)
            ketNoi.Open()
            Dim lenhSelect As New OleDbCommand(querySelect, ketNoi)
            Dim reader As OleDbDataReader = lenhSelect.ExecuteReader()
            Com_chihuyd.Items.Clear()
            Dim danhSachChiHuy As New List(Of String)
            While reader.Read()
                danhSachChiHuy.Add(reader("CAP_BAC_HO_TEN").ToString())
            End While
            danhSachChiHuy.Reverse()
            For Each chiHuy As String In danhSachChiHuy
                Com_chihuyd.Items.Add(chiHuy)
                Com_chihuyd.SelectedItem = My.Settings.KhaiBaoThongTinChiHuy
            Next
            reader.Close()
            ketNoi.Close()
        End Using
    End Sub
    Public Sub LoadChucVu()
        Dim ketNoiChuoi As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu
        Dim querySelect As String = "SELECT DISTINCT CHUC_VU FROM CHI_HUY_D2 WHERE CHUC_VU IS NOT NULL ORDER BY CHUC_VU"
        Using ketNoi As New OleDbConnection(ketNoiChuoi)
            Try
                ketNoi.Open()
                Dim lenhSelect As New OleDbCommand(querySelect, ketNoi)
                Dim reader As OleDbDataReader = lenhSelect.ExecuteReader()
                Com_chucvu.Items.Clear()
                Dim danhSachChucVu As New List(Of String)
                While reader.Read()
                    danhSachChucVu.Add(reader("CHUC_VU").ToString())
                End While
                reader.Close()
                danhSachChucVu = danhSachChucVu.Distinct().ToList()
                danhSachChucVu.Reverse()
                For Each chucVu As String In danhSachChucVu
                    Com_chucvu.Items.Add(chucVu)
                    Com_chucvu.SelectedItem = My.Settings.KhaiBaoThongTinChucVu
                Next
            Catch ex As Exception
                MessageBox.Show("Lỗi kết nối hoặc truy vấn: " & ex.Message)
            Finally
                ketNoi.Close()
            End Try
        End Using
    End Sub

    Public Sub Amthanhsys()
        Try
            My.Settings.ComAmbaoValue = Com_ambao.Text
            My.Settings.Save()
            If Com_ambao.Text = "On" Then
                Try
                    Console.Beep(1200, 200)
                Catch ex As Exception
                    ' Nếu máy không hỗ trợ Beep thì ghi log hoặc thông báo nhẹ
                    Debug.WriteLine("Máy không hỗ trợ Console.Beep: " & ex.Message)
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi kiểm tra âm báo: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub RunProgressBar(maxValue As Integer, speed As Integer)
        For i As Integer = 1 To maxValue
            UpdateProgress(i)
            Threading.Thread.Sleep(1) ' Chạy siêu tốc (0.5 giây)
        Next
        Threading.Thread.Sleep(50)
        If ProgressBar1.InvokeRequired Then
            ProgressBar1.Invoke(Sub() UpdateProgress(0))
        Else
            ProgressBar1.Visible = False
        End If
        If ListBox1.InvokeRequired Then
            ListBox1.Invoke(Sub()
                                'ListBox1.Items.Clear() ' Xóa danh sách cũ
                                ListBox1.Items.Add("✅ Hệ thống đã load dữ liệu thành công!") ' Thêm dòng mới
                            End Sub)
        Else
            ListBox1.Items.Clear()
            ListBox1.Items.Add("✅ Hệ thống đã load dữ liệu thành công!")
        End If
    End Sub
    Private Sub TrangChu_Closing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        modulecsdl.SaoLuuDuLieu()
        ModuleBeep.XoaTepAmThanhKhiDong()
        GhiNhatKy("Tu dong sao luu data khi thoat")
    End Sub

    Private Sub TrangChu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        SaoLuuDuLieu()
        'Application.Exit()
    End Sub
    Private Sub Com_phanloaid2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_phanloaid2.SelectedIndexChanged
        ' Xử lý khi chọn giá trị trong ComboBox
        Select Case Com_phanloaid2.Text
            Case "Loại 1"
                Text_loai1.Text = 20.ToString()
                Text_loai2.Text = 80.ToString()
                Text_loai3.Text = 20.ToString()
            Case "Loại 2"
                Text_loai1.Text = 18.ToString()
                Text_loai2.Text = 75.ToString()
                Text_loai3.Text = 25.ToString()
            Case "Loại 3"
                Text_loai1.Text = 16.ToString()
                Text_loai2.Text = 70.ToString()
                Text_loai3.Text = 30.ToString()
            Case "Loại 4"
                Text_loai1.Text = 16.ToString()
                Text_loai2.Text = 70.ToString()
                Text_loai3.Text = 30.ToString()
            Case Else
                Text_loai1.Text = "0"
                Text_loai2.Text = "0"
                Text_loai3.Text = "0"
        End Select
        My.Settings.PhanLoaiTapTheD2 = Com_phanloaid2.Text
        My.Settings.Save()
    End Sub
    Private Function LayThongTinRegistry(keyName As String) As String
        Try
            Dim keyPath As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
            Using baseKey As RegistryKey = Registry.LocalMachine.OpenSubKey(keyPath)
                If baseKey IsNot Nothing Then
                    For Each subKeyName In baseKey.GetSubKeyNames()
                        Using subKey As RegistryKey = baseKey.OpenSubKey(subKeyName)
                            If subKey IsNot Nothing AndAlso subKey.GetValue("DisplayName") IsNot Nothing AndAlso subKey.GetValue("DisplayName").ToString().Contains("Microsoft Office") Then
                                Return If(subKey.GetValue(keyName) IsNot Nothing, subKey.GetValue(keyName).ToString(), "Không có dữ liệu")
                            End If
                        End Using
                    Next
                End If
            End Using
        Catch ex As Exception
            Return "Không xác định"
        End Try
        Return "Không có dữ liệu"
    End Function
    Private Function LayThongTinDxDiag() As List(Of String)
        Dim danhSach As New List(Of String)
        Dim tempFile As String = Path.GetTempPath() & "dxdiag.txt"
        Try
            Dim process As New Process()
            process.StartInfo.FileName = "dxdiag"
            process.StartInfo.Arguments = "/t " & tempFile
            process.StartInfo.UseShellExecute = False
            process.StartInfo.CreateNoWindow = True
            process.Start()
            If Not process.WaitForExit(25000) Then
                process.Kill()
                danhSach.Add("⚠️ Lấy thông tin dxdiag quá lâu, đã hủy bỏ!")
                Return danhSach
            End If
            If File.Exists(tempFile) Then
                Dim lines As String() = File.ReadAllLines(tempFile)
                For Each line In lines
                    If line.Contains("Processor") OrElse line.Contains("Memory") OrElse line.Contains("Operating System") OrElse line.Contains("Card name") Then
                        danhSach.Add("   💻 " & line.Trim())
                    End If
                Next
                File.Delete(tempFile) ' Xóa file sau khi lấy dữ liệu
            End If
        Catch ex As Exception
            danhSach.Add("⚠️ Lỗi khi lấy thông tin dxdiag")
        End Try
        Return danhSach
    End Function
    Public Shared Function LayThongTinCPU() As String
        Dim danhSach As New List(Of String)
        Try
            Dim key As RegistryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\DESCRIPTION\System\CentralProcessor\0", False)
            If key IsNot Nothing Then
                Dim cpuName As String = key.GetValue("ProcessorNameString", "Không xác định").ToString().Trim()
                danhSach.Add("💻 CPU: " & cpuName)
            End If
        Catch ex As Exception
            danhSach.Add("⚠️ Không lấy được thông tin CPU")
        End Try
        Try
            Dim soLoi As Integer = Environment.ProcessorCount
            danhSach.Add("🔹 Số lõi/luồng: " & soLoi)
        Catch ex As Exception
            danhSach.Add("⚠️ Không lấy được số lõi CPU")
        End Try
        Return String.Join(vbCrLf, danhSach)
    End Function
    Private AccessConnection As OleDbConnection
    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs)
        GhiNhatKy("Khoi dong tien trinh thoat an toan")
        GC.Collect() ' Thu gom rác' 1. Giải phóng bộ nhớ RAM
        GC.WaitForPendingFinalizers() ' Đợi các tài nguyên chưa giải phóng
        ' 2. Đóng tất cả kết nối đang mở với Access
        If AccessConnection IsNot Nothing Then
            If AccessConnection.State = ConnectionState.Open Then
                AccessConnection.Close()
            End If
            AccessConnection.Dispose()
            AccessConnection = Nothing ' Giải phóng bộ nhớ
        End If
        Try
            Dim tempFiles = Path.GetTempPath
            Dim files = Directory.GetFiles(tempFiles, "*.*", SearchOption.TopDirectoryOnly) ' Chỉ lấy file, không lấy thư mục con
            For Each filePath In files
                Try
                    If File.Exists(filePath) Then
                        File.Delete(filePath) ' Xóa file nếu tồn tại
                    End If
                Catch ex As IOException
                End Try
            Next
        Catch ex As Exception
        End Try
        Application.Exit()
    End Sub
    Private Function IsFileOpen(filePath As String) As Boolean
        Try
            Using fs As FileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None)
                fs.Close()
                Return False
            End Using
        Catch ex As IOException
            Return True
        End Try
    End Function
    Private Sub DongFileDangMo(duongDanFile As String)
        If String.IsNullOrEmpty(duongDanFile) Then Exit Sub
        Try
            Dim tenFile As String = Path.GetFileName(duongDanFile)
            For Each proc As Process In Process.GetProcesses()
                Try
                    If Not String.IsNullOrEmpty(proc.MainWindowTitle) AndAlso proc.MainWindowTitle.Contains(tenFile) Then
                        proc.Kill()
                        ListBox1.Items.Add("⚠ Đã đóng file: " & tenFile)
                        Exit For
                    End If
                Catch ex As Exception
                End Try
            Next
        Catch ex As Exception
            ListBox1.Items.Add("❌ Lỗi khi đóng file: " & ex.Message)
        End Try
    End Sub
    Private Sub Btn_luuthongtin_Click_1(sender As Object, e As EventArgs) Handles Btn_luuthongtin.Click
        Dim gocMau = Btn_luuthongtin.BackColor
        Dim gocText = Btn_luuthongtin.Text
        Dim gocTrangThai = Btn_luuthongtin.Enabled
        ' Cập nhật giao diện nút khi xử lý
        With Btn_luuthongtin
            .Text = "Đang xử lý..."
            .BackColor = Color.LimeGreen
            .Enabled = False
        End With
        Dim Tientrinhhethong = 0 ' Khai báo biến tiến trình
        Dim totalRows = 100 ' Đặt số dòng giả định (hoặc lấy từ CSDL)
        ProgressBar1.Value = 0 ' Reset thanh tiến trình
        ProgressBar1.ForeColor = Color.LimeGreen ' Đặt màu xanh lá cây
        'ListBox1.Items.Clear()
        ListBox1.Items.Add("✅ Hệ thống đang xử lý")
        Dim loiNhapLieu As New List(Of String)
        If String.IsNullOrWhiteSpace(Com_phanloaid2.Text) Then loiNhapLieu.Add("Phân loại tập thể")
        If String.IsNullOrWhiteSpace(Com_KhaiBaoDiaDiem.Text) Then loiNhapLieu.Add("Địa điểm")
        If String.IsNullOrWhiteSpace(Com_thang.Text) Then loiNhapLieu.Add("Tháng")
        If String.IsNullOrWhiteSpace(Com_nam.Text) Then loiNhapLieu.Add("Năm")
        If String.IsNullOrWhiteSpace(Com_chihuyd.Text) Then loiNhapLieu.Add("Chỉ huy đơn vị")
        If String.IsNullOrWhiteSpace(Com_chucvu.Text) Then loiNhapLieu.Add("Chức vụ")
        ' Nếu có lỗi, hiển thị danh sách lỗi và thoát
        If loiNhapLieu.Count > 0 Then
            ListBox1.Items.Add("❌ Lỗi: Các ô sau không được để trống:")
            For Each loi In loiNhapLieu
                ListBox1.Items.Add("- " & loi)
            Next
            With Btn_luuthongtin
                .Text = gocText
                .BackColor = gocMau
                .Enabled = gocTrangThai
            End With
            Exit Sub
        End If
        ' ✅ BẮT ĐẦU THANH TIẾN TRÌNH
        For ii = 1 To totalRows
            Dim percent As Integer = ii / totalRows * 100
            UpdateProgress(percent)
            Application.DoEvents ' Cập nhật giao diện để hiển thị tiến trình
            Thread.Sleep(20) ' Điều chỉnh tốc độ tiến trình
        Next
        ' ✅ ĐÓNG CSDL & EXCEL NẾU ĐANG MỞ
        DongFileDangMo(csdlaccesschinh)  ' Đóng Access
        DongFileDangMo(csdl_excel) ' Đóng Excel
        ' ✅ KIỂM TRA FILE CSDL VÀ EXCEL
        If Not File.Exists(csdlaccesschinh) Then
            ListBox1.Items.Add("❌ Không tìm thấy CSDL Access!")
            Exit Sub
        End If
        If Not File.Exists(csdl_excel) Then
            ListBox1.Items.Add("❌ Không tìm thấy tệp Excel!")
            Exit Sub
        End If
        ' ✅ XÓA THUỘC TÍNH READ-ONLY CỦA EXCEL
        Try
            Dim fileInfo As New FileInfo(csdl_excel)
            If fileInfo.IsReadOnly Then
                fileInfo.IsReadOnly = False
                ListBox1.Items.Add("✅ Đã xóa thuộc tính Read-Only của tệp Excel.")
            End If
        Catch ex As Exception
            ListBox1.Items.Add("⚠ Không thể thay đổi thuộc tính Read-Only: " & ex.Message)
            With Btn_luuthongtin
                .Text = gocText
                .BackColor = gocMau
                .Enabled = gocTrangThai
            End With
        End Try
        ' ✅ ĐÓNG TIẾN TRÌNH EXCEL
        Try
            For Each p In Process.GetProcessesByName("EXCEL")
                p.Kill
            Next
            Thread.Sleep(1000)
        Catch ex As Exception
            ListBox1.Items.Add("⚠ Lỗi khi đóng tiến trình Excel: " & ex.Message)
            With Btn_luuthongtin
                .Text = gocText
                .BackColor = gocMau
                .Enabled = gocTrangThai
            End With
        End Try
        ' ✅ MỞ FILE EXCEL
        Dim app As Excel.Application = Nothing
        Dim wb As Excel.Workbook = Nothing
        Try
            app = New Excel.Application
            wb = app.Workbooks.Open(csdl_excel, ReadOnly:=False, IgnoreReadOnlyRecommended:=True)
            ListBox1.Items.Add("✅ Đã mở tệp Excel thành công!")
        Catch ex As Exception
            ListBox1.Items.Add("❌ Lỗi khi mở tệp Excel: " & ex.Message)
            With Btn_luuthongtin
                .Text = gocText
                .BackColor = gocMau
                .Enabled = gocTrangThai
            End With
            Exit Sub
        End Try
        ' ✅ LƯU DỮ LIỆU VÀO EXCEL
        Try
            Dim sheetloai1 = CType(wb.Sheets("KHAI_BAO"), Excel.Worksheet)
            With sheetloai1
                .Range("D6").Value = Com_KhaiBaoDiaDiem.Text.Trim
                .Range("D7").Value = Com_ngay.Text.Trim
                .Range("D8").Value = Com_thang.Text.Trim
                .Range("D9").Value = Com_nam.Text.Trim
                .Range("D25").Value = Com_chihuyd.Text.Trim
                .Range("D26").Value = Com_chucvu.Text.Trim
            End With

            wb.Save
            ListBox1.Items.Add("✅ Dữ liệu đã lưu thành công vào CSDL Excel!")
            ' Lưu các giá trị Loại vào CSDL Access
            Dim loai1 = Text_loai1.Text.Trim
            Dim loai2 = Text_loai2.Text.Trim
            Dim loai3 = Text_loai3.Text.Trim
            ' Kiểm tra nếu giá trị trong các TextBox không trống
            If String.IsNullOrWhiteSpace(loai1) OrElse String.IsNullOrWhiteSpace(loai2) OrElse String.IsNullOrWhiteSpace(loai3) Then
                ListBox1.Items.Add("❌ Các giá trị Loại không được để trống!")
                Exit Sub
            End If
            ' ✅ CẬP NHẬT CHUỖI KẾT NỐI
            Dim connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh & ";Persist Security Info=False;"
            Using conn As New OleDbConnection(connectionString)
                Try
                    conn.Open
                    ' Cập nhật vào bảng TY_LE_PHAN_TRAM dựa trên STT và cột KQ_CANDAT
                    Dim cmd As New OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET TY_LE = @Loai1 WHERE STT = 1", conn)
                    cmd.Parameters.AddWithValue("@Loai1", loai1)
                    cmd.ExecuteNonQuery
                    cmd = New OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET TY_LE = @Loai2 WHERE STT = 2", conn)
                    cmd.Parameters.AddWithValue("@Loai2", loai2)
                    cmd.ExecuteNonQuery
                    cmd = New OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET TY_LE = @Loai3 WHERE STT = 3", conn)
                    cmd.Parameters.AddWithValue("@Loai3", loai3)
                    cmd.ExecuteNonQuery
                    ListBox1.Items.Add("✅ Đã cập nhật giá trị vào bảng Access thành công!")
                Catch ex As Exception
                    ListBox1.Items.Add("❌ Lỗi khi cập nhật vào Access: " & ex.Message)
                End Try
            End Using
            ' ✅ HOÀN TẤT TIẾN TRÌNH
            ListBox1.Items.Add("✅ Tiến trình hoàn tất!")
        Catch ex As Exception
            ListBox1.Items.Add("❌ Lỗi khi cập nhật Excel: " & ex.Message)
            With Btn_luuthongtin
                .Text = gocText
                .BackColor = gocMau
                .Enabled = gocTrangThai
            End With
        Finally
            ' ✅ ĐÓNG FILE EXCEL AN TOÀN
            If wb IsNot Nothing Then
                wb.Close(False)
                Marshal.ReleaseComObject(wb)
            End If
            If app IsNot Nothing Then
                app.Quit
                Marshal.ReleaseComObject(app)
            End If
        End Try
        UpdateProgress(100)
        ListBox1.Items.Add("✅ Thông tin đã được lưu thành công vào CSDL!")
        CapNhatListBox2()
        ChuyenConTroVeDongCuoiListbox1()
        UpdateProgress(0)

        With Btn_luuthongtin
            .Text = gocText
            .BackColor = gocMau
            .Enabled = gocTrangThai
        End With
        GhiNhatKy("Nap thong tin vao csdl cua phan mem")
        Amthanhsys()
    End Sub



    Private Sub TruyToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Dim frmDangNhap As New Form9
        Dim result = frmDangNhap.ShowDialog
        If result <> DialogResult.OK Then
            With ListBox1.Items
                .Clear()
                .Add("Đăng nhập không thành công!")
                .Add("Cơ chế tự bảo vệ CSDL đã được kích hoạt, từ chối truy cập!")
            End With
            GhiNhatKy("Truy cap vao CSDL EX khong thanh cong")
            Exit Sub
        End If
        ' Kiểm tra tệp Excel
        If Not File.Exists(csdl_excel) Then
            MessageBox.Show("❌ Không tìm thấy tệp Excel! Kiểm tra lại đường dẫn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Try
            Dim excelApp As New Excel.Application
            Dim excelWorkbook = excelApp.Workbooks.Open(csdl_excel)
            excelApp.Visible = True
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi mở tệp Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        GhiNhatKy("Truy cap vao CSDL EX")
    End Sub
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh & ";Persist Security Info=False;"
    Dim connection As New OleDbConnection(connString)
    ' 📌 HÀM ĐÓNG KẾT NỐI TRƯỚC KHI MỞ
    Private Sub DongKetNoi()
        Try
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi đóng kết nối: " & ex.Message)
        End Try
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
    Private conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
    Private cancelOperation As Boolean = False ' Biến kiểm tra nếu người dùng đã bấm thoát
    Private Sub UpdateProgress(value As Integer)
        Try
            ' Kiểm tra nếu người dùng đã bấm thoát (hoặc một số trạng thái hủy khác)
            If cancelOperation Then
                Exit Sub
            End If
            If ProgressBar1.InvokeRequired Then
                ProgressBar1.Invoke(Sub() ProgressBar1.Value = value)
            Else
                ProgressBar1.Value = value
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub UpdateProgressBar(ByVal percent As Integer)
        With ProgressBar1
            .Value = percent
            .ForeColor = Color.LimeGreen
            .Refresh() ' Đảm bảo tiến trình được cập nhật
        End With
    End Sub
    Public Shared Sub Lammoidulieuphanloai()
        Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' Xóa toàn bộ dữ liệu trong bảng PHAN_LOAI
                Using cmdClear As New OleDbCommand("DELETE FROM PHAN_LOAI", conn)
                    cmdClear.ExecuteNonQuery()
                End Using
                ' Sao chép dữ liệu từ DANH_SACH vào PHAN_LOAI, sắp xếp theo STT tăng dần
                Dim insertQuery As String = "
                INSERT INTO PHAN_LOAI (STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI)
                SELECT STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI
                FROM DANH_SACH
                ORDER BY STT ASC"

                Using cmdCopy As New OleDbCommand(insertQuery, conn)
                    cmdCopy.ExecuteNonQuery()
                End Using

                ' Tùy chọn: Sắp xếp lại bảng THONG_KE theo STT tăng dần (chỉ thao tác nội bộ, không hiển thị)
                Using cmdSort As New OleDbCommand("SELECT * FROM THONG_KE ORDER BY STT ASC", conn)
                    Using adapter As New OleDbDataAdapter(cmdSort)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        ' Không gán lên DataGridView, chỉ lấy dữ liệu sắp xếp nội bộ nếu cần dùng
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi xử lý", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Btn_xuatloai1_Click(sender As Object, e As EventArgs)
        XuatLoaiExcel("Loai 1")
    End Sub
    Private Sub Btn_xuatloai2_Click(sender As Object, e As EventArgs)
        XuatLoaiExcel("Loai 2")
    End Sub
    Private Sub Btn_xuatloai3_Click(sender As Object, e As EventArgs)
        XuatLoaiExcel("Loai 3")
    End Sub
    Private Sub Btn_xuatloai4_Click(sender As Object, e As EventArgs)
        XuatLoaiExcel("Loai 4")

    End Sub
    Private Sub ReleaseExcelObject(ByVal obj As Object)
        Try
            If obj IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
                obj = Nothing
            End If
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub
    Private Sub Btn_Refresh_Click(sender As Object, e As EventArgs) Handles Btn_Refresh.Click
        Dim originalBackColor = Btn_Refresh.BackColor
        Dim originalForeColor = Btn_Refresh.ForeColor
        Dim originalText = Btn_Refresh.Text
        ' Đổi màu, trạng thái nút khi bắt đầu xử lý
        With Btn_Refresh
            .BackColor = Color.LimeGreen
            .ForeColor = Color.White
            .Text = "Đang xử lý ..."
            .Enabled = False
            .Refresh()
        End With

        ListBox1.Items.Add("🔄 Đang khởi động tiến trình làm mới hệ thống...")
        ' Thiết lập kết nối Access
        Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Dim connection As New OleDb.OleDbConnection(connectionString)
        ' Cấu hình ProgressBar
        With ProgressBar1
            .Value = 0
            .Maximum = 100
            .Visible = True
        End With
        ' Biến Excel
        Dim excelApp As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing
        Dim worksheet As Excel.Worksheet = Nothing
        Try
            excelApp = New Excel.Application
            workbook = excelApp.Workbooks.Open(csdl_excel, ReadOnly:=False)
            worksheet = workbook.Sheets(1)
            ' Hiển thị tiến trình làm mới giả lập
            For i = 0 To 100
                ProgressBar1.Value = i
                Application.DoEvents()
                Threading.Thread.Sleep(10)
            Next
            ' Kết nối Access
            If connection.State <> ConnectionState.Open Then connection.Open()
            ' Thực hiện làm mới hệ thống
            Refresh() ' Hoặc gọi hàm LamMoiHeThong()
            ListBox1.Items.Add("✅ Hệ thống đã được làm mới thành công.")
        Catch ex As Exception
            ListBox1.Items.Add("❌ Lỗi trong quá trình làm mới: " & ex.Message)
        Finally
            ' Đóng Excel
            Try
                If workbook IsNot Nothing Then workbook.Close(False)
            Catch
            End Try
            ' Giải phóng tài nguyên Excel
            Giaiphongexcel(worksheet)
            Giaiphongexcel(workbook)
            Giaiphongexcel(excelApp)
            Try
                If excelApp IsNot Nothing Then
                    excelApp.Quit()
                    Giaiphongexcel(excelApp)
                End If
            Catch
            End Try
            ' Đóng mọi tiến trình Excel nếu cần
            CloseAllExcelProcesses()
            If connection.State = ConnectionState.Open Then connection.Close()
            connection.Dispose()
            With ProgressBar1
                .Value = 0
                .Visible = False
            End With
            With Btn_Refresh
                .BackColor = originalBackColor
                .ForeColor = originalForeColor
                .Text = originalText
                .Enabled = True
            End With
            ListBox1.Items.Add("♻️ Đã giải phóng Excel và đóng kết nối CSDL.")
            ChuyenConTroVeDongCuoiListbox1()
        End Try
        ' Ghi nhật ký và âm thanh nếu cần
        GhiNhatKy("Lam moi he thong")
        Amthanhsys()
    End Sub
    ' Hàm giải phóng đối tượng COM (Excel)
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

        LamMoiHeThong(False)
    End Sub

    Public Shared Sub LamMoiHeThong(Optional hienThongBao As Boolean = True)
        Try
            ' Đóng tất cả tiến trình Excel đang chạy
            For Each proc As Process In Process.GetProcessesByName("EXCEL")
                Try
                    proc.Kill()
                Catch ex As Exception
                    ' Có thể ghi log nếu cần
                End Try
            Next
            ' Thu gom rác hệ thống
            GC.Collect()
            GC.WaitForPendingFinalizers()
            ' Thông báo nếu được yêu cầu
            If hienThongBao Then
                MessageBox.Show("Hệ thống đã được làm mới thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi làm mới hệ thống: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Public kiemtraExcelProcesses As New List(Of Integer)
    Public Sub CloseAllExcelProcesses()
        For Each proc As Process In Process.GetProcessesByName("EXCEL")
            Try
                If Not proc.HasExited Then
                    proc.Kill()
                End If
            Catch ex As Exception
                ' Bỏ qua lỗi nếu process đã đóng hoặc không thể kill
            End Try
        Next
        kiemtraExcelProcesses.Clear()
    End Sub

    Private Async Function AddMessageWithDelay(message As String) As Task
        ListBox1.Items.Add(message)
        ListBox1.TopIndex = ListBox1.Items.Count - 1 ' Cuộn xuống dòng mới nhất
        Await Task.Delay(1500) ' Chờ 1.5 giây để hiển thị từng dòng một
    End Function
    ' ======================= [2] KIỂM TRA & SỬA LỖI TỆP EXCEL =======================
    Private Async Function KiemTraVaSuaLoiTepAsync(filePath As String) As Task
        Dim canSaveAs As Boolean = False ' Biến kiểm tra có cần lưu lại tệp không
        Try
            ' Kiểm tra nếu tệp ở chế độ Read-Only
            Dim fileInfo As New FileInfo(filePath)
            If fileInfo.IsReadOnly Then
                fileInfo.IsReadOnly = False
                Await AddMessageWithDelay("🟢 Đã tắt chế độ Read-Only cho tệp: " & Path.GetFileName(filePath))
            End If
            ' Thử mở tệp để kiểm tra lỗi
            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.ReadWrite)
                ' Nếu mở thành công, tệp hoạt động bình thường
            End Using
            Await AddMessageWithDelay("✅ Tệp hoạt động bình thường: " & Path.GetFileName(filePath))

        Catch ex As IOException
            ' Đánh dấu cần lưu lại tệp mới (không dùng Await trong Catch)
            canSaveAs = True
        End Try
        ' Nếu phát hiện lỗi, thực hiện Save As bên ngoài Catch
        If canSaveAs Then
            Await AddMessageWithDelay("⚠ Phát hiện lỗi khi mở tệp: " & Path.GetFileName(filePath))
            Await SaveAsVaThayTheAsync(filePath)
        End If
    End Function
    Private Async Function SaveAsVaThayTheAsync(filePath As String) As Task
        Try
            ' Kiểm tra xem tệp có bị khóa không
            While IsFileLocked(filePath)
                ' Nếu tệp đang bị khóa, đợi và thử lại
                Await Task.Delay(100)
            End While
            Dim backupPath As String = filePath & ".bak"
            If File.Exists(filePath) Then
                ' Tạo bản sao lưu trước khi ghi đè
                File.Copy(filePath, backupPath, True)
            End If
            ' Thực hiện sửa chữa tệp hoặc ghi đè bằng cách tạo tệp mới
            Await Task.Run(Sub()
                               Using fs As New FileStream(filePath, FileMode.Create, FileAccess.Write)
                                   ' Giả lập việc sửa chữa tệp bằng cách ghi dữ liệu rỗng
                               End Using
                           End Sub)

            Await AddMessageWithDelay("✅ Đã lưu thay thế tệp lỗi: " & Path.GetFileName(filePath))
        Catch ex As Exception
            ' Nếu lỗi khi lưu, hiển thị thông báo lỗi bằng MessageBox
            MessageBox.Show("❌ Lỗi khi lưu thay thế tệp: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    ' Hàm kiểm tra xem tệp có bị khóa không
    Private Function IsFileLocked(filePath As String) As Boolean
        Try
            Using fileStream As New FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
            End Using
            Return False
        Catch ex As IOException
            Return True
        End Try
    End Function
    ' === HỆ ĐIỀU HÀNH ===
    Public Shared Function GetSystemInfoFromCMD() As List(Of String)
        Dim lines As New List(Of String)
        Try
            Dim psi As New ProcessStartInfo("cmd.exe", "/c systeminfo") With {
            .RedirectStandardOutput = True,
            .UseShellExecute = False,
            .CreateNoWindow = True
        }

            Using process As Process = Process.Start(psi)
                Using reader As StreamReader = process.StandardOutput
                    Dim output As String = reader.ReadToEnd()
                    For Each line In output.Split({Environment.NewLine}, StringSplitOptions.None)
                        If line.Trim.StartsWith("OS Name") OrElse
                       line.Trim.StartsWith("OS Version") OrElse
                       line.Trim.StartsWith("System Type") Then
                            lines.Add(line.Trim())
                        End If
                    Next
                End Using
            End Using
        Catch ex As Exception
            lines.Add("❌ Lỗi hệ điều hành: " & ex.Message)
        End Try
        Return lines
    End Function
    ' === OFFICE VÀ ĐÁNH GIÁ TƯƠNG THÍCH ===
    Public Shared Function GetOfficeInfoAndCompatibility() As List(Of String)
        Dim result As New List(Of String)
        Dim versions = {"16.0", "15.0", "14.0", "12.0"} ' 2016 → 2007
        Dim baseKeys = {
        "HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Office\",
        "HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Microsoft\Office\"}
        Dim found = False
        For Each baseKey In baseKeys
            For Each ver In versions
                Dim regPath = baseKey & ver & "\Common\InstallRoot"
                Dim installPath = CStr(Registry.GetValue(regPath, "Path", ""))

                If Not String.IsNullOrEmpty(installPath) Then
                    result.Add("✅ Tìm thấy Office phiên bản: " & ver)

                    Dim bitness = CStr(Registry.GetValue(baseKey & ver & "\Outlook", "Bitness", "Không xác định"))
                    result.Add("Kiến trúc: " & bitness)
                    result.Add("Đường dẫn: " & installPath)
                    ' Đánh giá tương thích với mã nguồn
                    result.Add("→ Đánh giá với mã nguồn:")
                    If ver = "16.0" Or ver = "15.0" Then
                        result.Add("✔ Tương thích tốt với 'Microsoft.ACE.OLEDB.12.0'")
                    ElseIf ver = "14.0" Then
                        result.Add("⚠ Có thể cần cài lại ACE 12.0 nếu bị lỗi Provider")
                    Else
                        result.Add("❌ Không tương thích hoàn toàn. Cần cập nhật Office/ACE")
                    End If

                    Return result ' Thoát sớm nếu đã tìm thấy
                End If
            Next
        Next
        If Not found Then
            result.Add("❌ Không tìm thấy Office trong Registry.")
        End If
        Return result
    End Function
    Private Function GetInstalledOfficeApps() As List(Of String)
        Dim results As New List(Of String)
        Try
            Dim officeKeys = {
            "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            "SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
        }
            Dim rootKeys = {Registry.LocalMachine, Registry.CurrentUser}
            For Each root In rootKeys
                For Each keyPath In officeKeys
                    Using uninstallKey = root.OpenSubKey(keyPath)
                        If uninstallKey IsNot Nothing Then
                            For Each subkeyName In uninstallKey.GetSubKeyNames()
                                Using appKey = uninstallKey.OpenSubKey(subkeyName)
                                    If appKey IsNot Nothing Then
                                        Dim displayName = TryCast(appKey.GetValue("DisplayName"), String)
                                        Dim displayVersion = TryCast(appKey.GetValue("DisplayVersion"), String)
                                        If Not String.IsNullOrEmpty(displayName) AndAlso
                                       (displayName.Contains("Microsoft Office") OrElse
                                        displayName.Contains("Access") OrElse
                                        displayName.Contains("Word") OrElse
                                        displayName.Contains("Excel") OrElse
                                        displayName.Contains("PowerPoint")) Then

                                            results.Add("📦 " & displayName & " - Version: " & displayVersion)
                                        End If
                                    End If
                                End Using
                            Next
                        End If
                    End Using
                Next
            Next
            If results.Count = 0 Then
                results.Add("❌ Không tìm thấy bộ Office nào đã cài.")
            End If
        Catch ex As Exception
            results.Add("❌ Lỗi khi kiểm tra Office: " & ex.Message)
        End Try
        Return results
    End Function
    Private Function GetOfficeVersionFromCOM() As String
        Try
            Dim excelApp As Object = CreateObject("Excel.Application")
            Dim version As String = excelApp.Version
            excelApp.Quit()
            Marshal.ReleaseComObject(excelApp)
            Return "Phiên bản Excel: " & version
        Catch ex As Exception
            Return "Không thể tạo đối tượng Excel COM: " & ex.Message
        End Try
    End Function
    Private Function GetAccessVersion() As String
        Try
            Dim accessApp As Object = CreateObject("Access.Application")
            Dim version As String = accessApp.Version
            accessApp.Quit()
            Marshal.ReleaseComObject(accessApp)
            Return "Phiên bản Access: " & version
        Catch ex As Exception
            Return "Không thể tạo đối tượng Access COM: " & ex.Message
        End Try
    End Function
    Private Function GetWordVersion() As String
        Try
            Dim wordApp As Object = CreateObject("Word.Application")
            Dim version As String = wordApp.Version
            wordApp.Quit()
            Marshal.ReleaseComObject(wordApp)
            Return "Phiên bản Word: " & version
        Catch ex As Exception
            Return "Không thể tạo đối tượng Word COM: " & ex.Message
        End Try
    End Function
    Private Sub CậpNhậtThanhTiếnTrình(progress As Integer)
        ProgressBar1.Value = progress
        If progress >= ProgressBar1.Maximum Then
            ProgressBar1.ForeColor = Color.Green
        End If
    End Sub
    Private Function GetOSInfo() As String
        Try
            Return My.Computer.Info.OSFullName & " - " & My.Computer.Info.OSVersion
        Catch ex As Exception
            Return "Không lấy được thông tin hệ điều hành"
        End Try
    End Function
    Private Function GetArchitectureInfo() As String
        If Environment.Is64BitOperatingSystem Then
            Return "64-bit"
        Else
            Return "32-bit"
        End If
    End Function
    ' Hàm lấy thông tin phiên bản Office từ Registry
    Private Function GetOfficeVersion() As String
        Return GetOfficeRegistryValue("Common\ProductVersion", "LastProduct")
    End Function
    ' Hàm lấy đường dẫn cài đặt Office
    Private Function GetOfficeInstallPath() As String
        Return GetOfficeRegistryValue("Common\InstallRoot", "Path")
    End Function
    ' Hàm lấy kiến trúc Office (32-bit hoặc 64-bit)
    Private Function GetOfficeBitness() As String
        Return GetOfficeRegistryValue("ClickToRun\Configuration", "Platform")
    End Function
    ' Hàm lấy tên sản phẩm Office
    Private Function GetOfficeProductName() As String
        Return GetOfficeRegistryValue("Registration", "ProductName")
    End Function
    ' Hàm lấy giá trị từ Registry với kiểm tra khóa Registration
    Private Function GetOfficeRegistryValue(subKey As String, valueName As String) As String
        Try
            Dim officeRegistryKeys As String() = {
                "SOFTWARE\Microsoft\Office",
                "SOFTWARE\WOW6432Node\Microsoft\Office"
            }
            For Each keyPath As String In officeRegistryKeys
                Using regKey As RegistryKey = Registry.LocalMachine.OpenSubKey(keyPath & "\" & subKey, False)
                    If regKey IsNot Nothing Then
                        Dim value As Object = regKey.GetValue(valueName)
                        If value IsNot Nothing Then
                            Return value.ToString()
                        End If
                    End If
                End Using
            Next
            Return "Không tìm thấy thông tin"
        Catch ex As Exception
            Return "Lỗi: " & ex.Message
        End Try
    End Function
    ' Hàm đánh giá độ tương thích với Access
    Private Function EvaluateAccessCompatibility(officeVersion As String) As String
        Select Case officeVersion
            Case "12.0" : Return "Office 2007 - Có thể gặp vấn đề"
            Case "14.0" : Return "Office 2010 - Tương thích tốt"
            Case "15.0" : Return "Office 2013 - Tương thích tốt"
            Case "16.0" : Return "Office 2016/2019/2021 - Tương thích tốt"
            Case "17.0" : Return "Microsoft 365 - Có thể có thay đổi"
            Case Else : Return "Không xác định - Có thể gặp vấn đề"
        End Select
    End Function
    Private Function EvaluateExcelCompatibility(officeVersion As String) As String
        Return EvaluateAccessCompatibility(officeVersion)
    End Function

    Shared Function KiemTraMatKhauHopLe() As Boolean
        Dim formDangNhap As New Form11()
        Dim ketQua As DialogResult = formDangNhap.ShowDialog()
        ' Nếu đăng nhập thành công thì Form11 trả về DialogResult.OK
        If ketQua = DialogResult.OK Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function CheckPassword() As Boolean
        Dim inputPassword As String = InputBox("Nhập mật khẩu để khôi phục dữ liệu:", "Nhập mật khẩu")
        Return inputPassword = "0000"
    End Function

    Private createdExcelProcesses As New List(Of Integer)
    Private Sub ReleaseObject(ByVal obj As Object)
        Try
            If obj IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
                obj = Nothing
            End If
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    Private Sub XuấtDataTừCSDLToolStripMenuItem_Click(sender As Object, e As EventArgs)
        XuatDuLieuTuAccessRaExcel()
        GhiNhatKy("Xuat data tu csdl ra tep Excel")
    End Sub
    Public Sub XuatDuLieuTuAccessRaExcel()
        ' Khởi tạo SaveFileDialog với cú pháp ngắn gọn
        Dim saveDialog As New SaveFileDialog With {
        .Filter = "Excel Files (*.xlsx)|*.xlsx",
        .Title = "Chọn nơi lưu tệp Excel",
        .FileName = "DanhSach"
    }
        If saveDialog.ShowDialog() <> DialogResult.OK Then Exit Sub
        Dim duongDanExcel As String = saveDialog.FileName
        ' Khởi tạo kết nối và command với cú pháp ngắn gọn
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

            ' Kiểm tra nếu DataTable rỗng
            If dt.Rows.Count = 0 Then
                MessageBox.Show("CSDL không có dữ liệu để xuất!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            ' Khởi tạo Excel (không sử dụng 'Using' vì Excel.Application không triển khai IDisposable)
            Dim excelApp As New Excel.Application
            Dim workbook As Excel.Workbook = excelApp.Workbooks.Add()
            Dim worksheet As Excel.Worksheet = workbook.Sheets(1)
            worksheet.Name = "DANH_SACH"
            ' Ghi tiêu đề vào hàng đầu tiên
            For i As Integer = 0 To dt.Columns.Count - 1
                worksheet.Cells(1, i + 1) = dt.Columns(i).ColumnName
            Next
            ' Xây dựng mảng dữ liệu để ghi vào Excel
            Dim data(dt.Rows.Count - 1, dt.Columns.Count - 1) As String
            ' Các cột cần thêm dấu nháy
            Dim cotCanThemDauNhay As String() = {"SOHIEU", "NAMSINH", "VAOCAND"}
            ' Lấy dữ liệu vào mảng
            For i As Integer = 0 To dt.Rows.Count - 1
                For j As Integer = 0 To dt.Columns.Count - 1
                    Dim colName As String = dt.Columns(j).ColumnName
                    Dim val As String = dt.Rows(i)(j).ToString()

                    If cotCanThemDauNhay.Contains(colName) Then
                        data(i, j) = "'" & val ' thêm dấu nháy
                    Else
                        data(i, j) = val
                    End If
                Next
            Next
            ' Ghi toàn bộ mảng dữ liệu vào Excel một lần
            worksheet.Range("A2").Resize(dt.Rows.Count, dt.Columns.Count).Value = data

            ' Lưu và đóng Excel
            workbook.SaveAs(duongDanExcel)
            workbook.Close()
            excelApp.Quit()
            ' Giải phóng tài nguyên COM
            GiaiPhongCOM(worksheet)
            GiaiPhongCOM(workbook)
            GiaiPhongCOM(excelApp)
            MessageBox.Show("Xuất Excel thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Using
    End Sub
    Private Sub GiaiPhongCOM(ByVal obj As Object)
        Try
            ' Giải phóng đối tượng COM
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
        Catch ex As Exception
            ' Xử lý ngoại lệ nếu có (có thể ghi log nếu cần)
        Finally
            ' Không cần gán obj = Nothing
            GC.Collect() ' Thu gom bộ nhớ
        End Try
    End Sub
    Private Sub Btn_Xuat_Phan_Loai_Click_(sender As Object, e As EventArgs) Handles Btn_Xuat_Phan_Loai.Click
        ProgressBar1.Visible = True
        Dim btn As System.Windows.Forms.Button = CType(sender, System.Windows.Forms.Button)
        Dim mauNenMacDinh As Color = btn.BackColor
        Dim mauChuMacDinh As Color = btn.ForeColor
        Dim tenNutMacDinh As String = btn.Text
        Try
            ' Đổi tên nút và màu xanh lá cây khi xử lý
            With btn
                .Text = "Đang xử lý..."
                .BackColor = Color.LightGreen
                .ForeColor = Color.White
                .Enabled = False
            End With

            If Com_LoaiXuat.SelectedItem IsNot Nothing Then
                Dim loaiDuocChon As String = Com_LoaiXuat.SelectedItem.ToString()
                XuatLoaiExcel(loaiDuocChon)
            Else
                MessageBox.Show("Đồng chí vui lòng chọn loại cần xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Trả lại trạng thái cũ
            With btn
                .Text = tenNutMacDinh
                .BackColor = mauNenMacDinh
                .ForeColor = mauChuMacDinh
                .Enabled = True
            End With
        End Try
    End Sub

    Public Shared Function VietHoaChuCaiDau(chuoi As String) As String
        If String.IsNullOrWhiteSpace(chuoi) Then Return ""

        Dim tu() As String = chuoi.ToLower().Split(" "c)
        For i As Integer = 0 To tu.Length - 1
            If tu(i).Length > 0 Then
                tu(i) = Char.ToUpper(tu(i)(0)) & tu(i).Substring(1)
            End If
        Next
        Return String.Join(" ", tu)
    End Function

    Private Sub XuatLoaiExcel(loai As String)
        Dim Tientrinhhethong = 0 ' Khai báo biến tiến trình

        If Com_quytac.Text <> "TRUE" Then
            Dim tieptuc = MessageBox.Show("Tỷ lệ của bạn đang không đảm bảo, bạn có muốn tiếp tục quá trình xuất không?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If tieptuc = DialogResult.No Then
                MsgBox("Vào: Menu > Thi đua > 2.Tỷ lệ phần trăm từng đơn vị để chỉnh sửa tỷ lệ của đơn vị lại.", MsgBoxStyle.Exclamation, "Thông báo")
                Exit Sub
            End If
        End If

        If Text_trangthaics2.Text = "True" Then

            ProgressBar1.Value = 0
            ProgressBar1.ForeColor = Color.LimeGreen
            Try
                'ListBox1.Items.Clear()
                ListBox1.Items.Add("🔄 Bắt đầu xuất danh sách " & loai & "...")
                ' Kết nối CSDL
                Dim connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
                Using conn As New OleDbConnection(connectionString)
                    conn.Open()
                    Dim checkQuery = "SELECT COUNT(*) FROM DANH_SACH WHERE PHANLOAI = ?"
                    Dim checkCmd As New OleDbCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("?", loai)
                    Dim countLoai = Convert.ToInt32(checkCmd.ExecuteScalar())
                    Dim diachi As String = My.Settings.KhaiBaoThongTinDiaChi
                    Dim ngay As String = My.Settings.KhaiBaoThongTinNgay
                    Dim thang As String = My.Settings.KhaiBaoThongTinThang.PadLeft(2, "0"c)
                    Dim nam As String = My.Settings.KhaiBaoThongTinNam.ToString() ' Đảm bảo không bị mất số
                    Dim chihuy As String = My.Settings.KhaiBaoThongTinChiHuy
                    Dim chucvu As String = My.Settings.KhaiBaoThongTinChucVu
                    If countLoai = 0 Then
                        With ListBox1.Items
                            '.Clear()
                            .Add("⚠ Trong CSDL hiện không có CBCS nào được đề nghị " & loai & "!")
                            .Add("⛔ Không tìm thấy dữ liệu " & loai & " trong CSDL, hệ thống đã tự động thoát chương trình")
                            ChuyenConTroVeDongCuoiListbox1()
                        End With
                        UpdateProgress(50)
                        conn.Close()
                        For Each proc In Process.GetProcessesByName("excel")
                            Try
                                proc.Kill()
                            Catch ex As Exception
                            End Try
                        Next
                        UpdateProgress(0)
                        Exit Sub
                    End If
                    Dim query = "SELECT * FROM DANH_SACH WHERE PHANLOAI = ? ORDER BY STT"
                    Dim cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("?", loai)
                    Dim adapter As New OleDbDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    ' Thêm thứ tự đơn vị ưu tiên
                    Dim donviUuTien() As String = {"BCH", "TTM,D2", "TCT,D2", "THC,D2", "C1,D2", "C2,D2", "C3,D2", "CCG,D2"}
                    dt.Columns.Add("SORTINDEX", GetType(Integer))

                    For Each row As DataRow In dt.Rows
                        Dim donvi As String = row("DONVI").ToString().Trim()
                        Dim index As Integer = Array.IndexOf(donviUuTien, donvi)
                        row("SORTINDEX") = If(index >= 0, index, Integer.MaxValue)
                    Next
                    ' Sắp xếp theo đơn vị ưu tiên STT
                    Dim dv As New DataView(dt)
                    dv.Sort = "STT ASC"
                    dt = dv.ToTable()

                    ' Xử lý file Excel
                    Dim fInfo As New FileInfo(csdl_excel)
                    If fInfo.IsReadOnly Then fInfo.IsReadOnly = False

                    Dim excelApp As New Excel.Application
                    Dim workbook = excelApp.Workbooks.Open(csdl_excel, ReadOnly:=False)
                    Dim sheetName As String = ""
                    Select Case loai
                        Case "Loai 1"
                            sheetName = "LOAI_1"
                        Case "Loai 2"
                            sheetName = "LOAI_2"
                        Case "Loai 3"
                            sheetName = "LOAI_3"
                        Case "Loai 4"
                            sheetName = "LOAI_4"
                        Case Else
                            sheetName = "LOAI_1" ' Mặc định nếu không khớp
                    End Select
                    Dim sheet As Excel.Worksheet = workbook.Sheets(sheetName)
                    ' Xóa dữ liệu, bỏ ghép ô
                    With sheet.Range("A9:XFD1048576")
                        .UnMerge()
                        .ClearContents()
                        .ClearFormats()
                    End With
                    ' ... Các dòng code định dạng chung giống bạn đã có ...
                    Dim sheetkhaibao As Excel.Worksheet = workbook.Sheets("KHAI_BAO")
                    ' Xóa toàn bộ các ô đã ghép và xóa dữ liệu

                    With sheet
                        .Range("E1").Value = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM"
                        .Range("E1:J1").Merge()
                        .Range("E1:J1").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("E1:J1").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("E1:J1").Font.Bold = True
                        .Range("E1:J1").Font.Size = 13
                        .Range("E1:J1").Font.Name = tenFontMacDinh
                    End With
                    With sheet
                        .Range("E2").Value = "Độc lập - Tự do - Hạnh phúc"
                        .Range("E2:J2").Merge()
                        .Range("E2:J2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("E2:J2").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("E2:J2").Font.Bold = True
                        .Range("E2:J2").Font.Size = 14
                        .Range("E2:J2").Font.Name = tenFontMacDinh
                    End With
                    ' Cập nhật tiến trình mỗi lần thay đổi (tránh cập nhật liên tục)
                    Dim totalRows = dt.Rows.Count
                    Dim dataArr(totalRows - 1, 9) As Object
                    ' Cập nhật tiến trình mỗi lần tiến độ tăng
                    For i = 0 To totalRows - 1
                        Dim row = dt.Rows(i)
                        dataArr(i, 0) = i + 1 ' STT
                        dataArr(i, 1) = row("HOVATEN")
                        dataArr(i, 2) = "'" & row("SOHIEU")
                        dataArr(i, 3) = "'" & row("NAMSINH")
                        dataArr(i, 4) = row("QUEQUAN")
                        dataArr(i, 5) = "'" & row("VAOCAND")
                        dataArr(i, 6) = row("CAPBAC")
                        dataArr(i, 7) = row("CHUCVU")
                        dataArr(i, 8) = row("DONVI")
                        dataArr(i, 9) = "" ' Ghi chú
                    Next
                    For i = 0 To totalRows - 1
                        ' Khai báo biến percent để tính toán tỷ lệ phần trăm
                        Dim percent As Integer = i / totalRows * 100
                        ' Nếu phần trăm chia hết cho 2 thì cập nhật tiến trình
                        If percent Mod 2 = 0 Then
                            ' Cập nhật tiến trình dần dần (10% + 90% còn lại)
                            ProgressBar1.Value = 10 + CInt(percent * 0.9) ' 10% + 90% còn lại
                        End If
                    Next
                    ' Đổ toàn bộ dữ liệu vào Excel cùng lúc
                    Dim startCell As Excel.Range = sheet.Cells(10, 1)
                    Dim endCell As Excel.Range = sheet.Cells(9 + totalRows, 10)
                    sheet.Range(startCell, endCell).Value = dataArr
                    Dim lastRow = 9 + totalRows
                    ' Cập nhật tiến trình từ từ
                    For ii = 0 To totalRows - 1
                        Dim percent As Integer = ii / totalRows * 100
                        If percent Mod 2 = 0 Then
                            UpdateProgress(percent)
                        End If
                    Next
                    ' Định dạng Excel
                    With sheet.Range("A10:J" & lastRow)
                        .HorizontalAlignment = Excel.Constants.xlCenter
                        .Font.Name = tenFontMacDinh
                        .Font.Size = 13
                        .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                    End With
                    ' Định dạng tiêu đề
                    With sheet.Range("A9:J9")
                        .Value = {"STT", "Họ và tên", "Số hiệu CAND", "Năm sinh", "Quê quán", "Vào CAND", "Cấp bậc", "Chức vụ", "Đơn vị", "Ghi chú"}
                        .Font.Bold = True
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                    End With
                    ' Tạo nội dung tiêu đề
                    Dim trungdoancanhsat As String = My.Settings.DonViTrucThuoc
                    With sheet
                        .Range("A1").Value = trungdoancanhsat
                        .Range("A1:C2").Merge()
                        .Range("A1:c2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A1:c2").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A1:c2").Font.Size = 13
                        .Range("A1:c2").Font.Name = tenFontMacDinh
                        .Range("A1:c2").WrapText = True
                    End With
                    ' Tạo nội dung tiêu đề
                    Dim Tieudoan2 As String = My.Settings.DonViBanHanh
                    With sheet
                        .Range("A3:C3").Merge()
                        .Range("A3").Value = Tieudoan2
                    End With
                    With sheet.Range("A3:C3")
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Font.Size = 13
                        .Font.Bold = True
                        .Font.Name = tenFontMacDinh
                        .WrapText = True
                    End With
                    ' Tạo nội dung tiêu đề
                    Dim DanhSach As String = "DANH SÁCH"
                    With sheet
                        .Range("A5").Value = DanhSach
                        .Range("A5:J5").Merge() ' Gộp ô từ A5 đến F5
                        .Range("A5:J5").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A5:J5").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A5:J5").Font.Bold = True
                        .Range("A5:J5").Font.Size = 14
                        .Range("A5:J5").Font.Name = tenFontMacDinh
                        .Range("A5:J5").WrapText = True ' Thêm tính năng ngắt dòng
                    End With
                    Dim ngayThangDon As String

                    If ngay.Trim() <> "" Then
                        ngayThangDon = diachi & ", ngày " & ngay & " tháng " & thang & " năm " & nam
                    Else
                        ngayThangDon = diachi & ", ngày            " & " tháng " & thang & " năm " & nam
                    End If

                    With sheet ' Gán giá trị từ D10 vào E4 và gộp ô từ E4:J4
                        .Range("E4").Value = ngayThangDon
                        .Range("E4:J4").Merge() ' Gộp ô từ E4 đến J4
                        .Range("E4:J4").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("E4:J4").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("E4:J4").Font.Bold = False
                        .Range("E4:J4").Font.Italic = True
                        .Range("E4:J4").Font.Size = 13
                        .Range("E4:J4").Font.Name = tenFontMacDinh
                    End With
                    Dim soLoai As String = loai.Replace("Loai ", "").Trim()
                    Dim tieuDe As String = "CBCS ĐỀ NGHỊ LOẠI " & soLoai & " TRONG PHONG TRÀO 'VÌ ANTQ' THÁNG " & thang & "/" & nam

                    With sheet
                        .Range("A6").Value = tieuDe
                        .Range("A6:J6").Merge()
                        .Range("A6:J6").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A6:J6").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A6:J6").Font.Bold = True
                        .Range("A6:J6").Font.Size = 13
                        .Range("A6:J6").Font.Name = tenFontMacDinh
                        .Range("A6:J6").WrapText = True
                    End With
                    ' Lấy giá trị đơn vị từ My.Settings
                    Dim donViGoc As String = My.Settings.DonViBanHanh  ' VD: "TIỂU ĐOÀN 2"
                    ' Chuẩn hóa đơn vị gốc: viết hoa chữ cái đầu
                    Dim dvTieuDoan2 As String = VietHoaChuCaiDau(donViGoc)
                    ' Sửa lỗi viết hoa không đúng trong từ "Tiểu Đoàn"
                    dvTieuDoan2 = dvTieuDoan2.Replace("Tiểu Đoàn", "Tiểu đoàn")
                    Dim tbso As String = "(Kèm theo Báo cáo số:             /BC-D2-TCT, ngày           /" & thang & "/" & nam & " của " & dvTieuDoan2 & ")"
                    With sheet
                        .Range("A7").Value = tbso
                        .Range("A7:J7").Merge()
                        .Range("A7:J7").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A7:J7").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A7:J7").Font.Bold = False
                        .Range("A7:J7").Font.Size = 13
                        .Range("A7:J7").Font.Italic = True
                        .Range("A7:J7").Font.Name = tenFontMacDinh
                        .Range("A7:J7").WrapText = True
                    End With
                    ' --- Gộp ô sau khi dán ---
                    With sheet.Range("A1:J7")
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter ' Căn giữa theo chiều ngang
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter ' Căn giữa theo chiều dọc
                        .Font.Name = tenFontMacDinh  ' Đặt font là Times New Roman
                    End With
                    ' Căn giữa toàn bộ bảng từ A9 đến J (dữ liệu bảng)
                    Dim dongcuoicotb = 9 + totalRows
                    Dim targetRange = sheet.Range("A9:J" & dongcuoicotb)

                    With targetRange
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter ' Căn giữa theo chiều ngang
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter ' Căn giữa theo chiều dọc
                        .WrapText = True ' Tự động ngắt dòng
                        .Font.Size = 13 ' Cỡ chữ
                        .Font.Name = tenFontMacDinh  ' Đặt font
                        .Borders.LineStyle = Excel.XlLineStyle.xlContinuous ' Kẻ viền
                    End With
                    ' Tổng cộng vào cột A  ' Kiểm tra dòng cuối cùng trong cột A từ A10 trở đi
                    Dim lastRowA As Integer
                    lastRowA = sheet.Cells(sheet.Rows.Count, 1).End(Excel.XlDirection.xlUp).Row
                    ' Đếm số dữ liệu từ A10 đến dòng cuối cùng
                    Dim dataCount As Integer
                    dataCount = lastRowA - 9 ' Vì bắt đầu từ A10, nên trừ đi 9
                    ' Tìm dòng mới để dán kết quả (tăng thêm 1 dòng sau dòng cuối)
                    Dim newRow As Integer
                    newRow = lastRowA + 1
                    ' Dán kết quả vào ô A của dòng mới
                    With sheet.Cells(newRow, 1)
                        .Value = "Tổng cộng: " & dataCount & " đồng chí./."
                        .Font.Bold = True ' In đậm
                        .Font.Name = tenFontMacDinh
                        .Font.Italic = True ' In nghiêng
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter ' Căn giữa theo chiều ngang
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter ' Căn giữa theo chiều dọc
                        .HorizontalAlignment = 1 ' Căn phải (3 là giá trị số cho căn phải)
                        .Font.Size = 13 ' Cỡ chữ
                    End With
                    ' Kiểm tra dòng cuối cùng trong cột A từ A10 trở đi
                    Dim lastRowcotB As Integer
                    lastRowcotB = sheet.Cells(sheet.Rows.Count, 1).End(Excel.XlDirection.xlUp).Row
                    With sheet.Range("B10:B" & lastRowcotB)
                        .HorizontalAlignment = 1 ' Căn trái
                    End With
                    Dim lastRowcotE As Integer
                    lastRowcotE = sheet.Cells(sheet.Rows.Count, 5).End(Excel.XlDirection.xlUp).Row
                    With sheet.Range("E10:E" & lastRowcotE)
                        .HorizontalAlignment = 1 ' Căn trái
                    End With
                    Dim valueD25 As String = My.Settings.KhaiBaoThongTinChiHuy
                    Dim valueD26 As String = My.Settings.KhaiBaoThongTinChucVu
                    Dim lastRowF As Integer = sheet.Cells(sheet.Rows.Count, 6).End(Excel.XlDirection.xlUp).Row
                    Dim rowStart As Integer = lastRowF + 2
                    If valueD26.IndexOf("PHÓ", StringComparison.OrdinalIgnoreCase) >= 0 Then
                        ' Nếu chức vụ có chữ "PHÓ"
                        Dim chucVuKhongPho As String = valueD26.Replace("PHÓ", "", StringComparison.OrdinalIgnoreCase).Trim()
                        ' Dòng 1: KT. <chức vụ chính>
                        With sheet.Range("F" & rowStart & ":J" & rowStart)
                            .Merge()
                            .Value = "KT. " & chucVuKhongPho.ToUpper()
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With
                        ' Dòng 2: nguyên văn chức vụ PHÓ
                        Dim rowPho As Integer = rowStart + 1
                        With sheet.Range("F" & rowPho & ":J" & rowPho)
                            .Merge()
                            .Value = valueD26.ToUpper()
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With

                        ' Dòng 3: CHỮ KÝ
                        Dim rowAI As Integer = rowPho + 5
                        With sheet.Range("F" & rowAI & ":J" & rowAI)
                            .Merge()
                            .Value = valueD25
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With
                    Else
                        ' Nếu không có "PHÓ"
                        With sheet.Range("F" & rowStart & ":J" & rowStart)
                            .Merge()
                            .Value = valueD26.ToUpper()
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With

                        ' Dòng 2: CHỮ KÝ
                        Dim rowAI As Integer = rowStart + 5
                        With sheet.Range("F" & rowAI & ":J" & rowAI)
                            .Merge()
                            .Value = valueD25
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With
                    End If


                    With sheet
                        .Range(startCell, endCell).Value = dataArr
                        ' Định dạng vùng dữ liệu
                        .Range("A10:J" & 9 + totalRows).HorizontalAlignment = Excel.Constants.xlCenter
                        .Range("A10:J" & 9 + totalRows).Font.Name = tenFontMacDinh
                        .Range("A10:J" & 9 + totalRows).Font.Size = 13
                        .Range("A10:J" & 9 + totalRows).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        ' Tiêu đề cột
                        .Range("A9:J9").Value = {"STT", "Họ và tên", "Số hiệu CAND", "Năm sinh", "Quê quán", "Vào CAND", "Cấp bậc", "Chức vụ", "Đơn vị", "Ghi chú"}
                        .Range("A9:J9").Font.Bold = True
                        .Range("A9:J9").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        ' Căn trái cột Họ và tên (B) và Quê quán (E)
                        .Range("B10:B" & lastRow).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                        .Range("E10:E" & lastRow).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                    End With
                    ' Các nội dung khác tương tự, dùng biến để thay đổi nội dung tiêu đề theo loại

                    ' Lưu và đóng
                    workbook.Save()
                    workbook.Close()
                    excelApp.Quit()
                    UpdateProgress(100)
                    With ListBox1.Items
                        '.Clear()
                        .Add("✅ Xuất danh sách " & loai & " thành công!")
                    End With
                    ChuyenConTroVeDongCuoiListbox1()
                    Dim worksheet As New Excel.Application
                    Giaiphongexcel(worksheet)
                    Giaiphongexcel(workbook)
                    Giaiphongexcel(excelApp)
                    UpdateProgress(0)
                End Using
            Catch ex As Exception
                MsgBox("Lỗi: " & ex.Message)
            End Try
        End If
        ProgressBar1.Value = 0
        Amthanhsys()
    End Sub


    Private Sub Btn_BCtonghop_Click(sender As Object, e As EventArgs) Handles Btn_BCtonghop.Click
        ' ===== GIAO DIỆN NÚT =====
        Dim originalBackColor = Btn_BCtonghop.BackColor
        Dim originalForeColor = Btn_BCtonghop.ForeColor
        Dim originalText = Btn_BCtonghop.Text

        With Btn_BCtonghop
            .BackColor = Color.LimeGreen
            .ForeColor = Color.White
            .Text = "Đang xử lý..."
            .Enabled = False
            .Refresh()
        End With

        Try
            ' ===== MỞ FORM12 NHẬP THÔNG TIN =====
            Dim frm As New Form12()
            If frm.ShowDialog() <> DialogResult.OK Then GoTo KhoiPhucNut ' Nếu người dùng không nhấn Lưu thì dừng lại

            ' ===== NẠP LẠI THÔNG TIN TỪ My.Settings =====
            Dim thang As String = My.Settings.KhaiBaoThongTinThang.PadLeft(2, "0"c)
            Dim nam As String = My.Settings.KhaiBaoThongTinNam
            Dim diaChi As String = My.Settings.KhaiBaoThongTinDiaChi
            Dim ngay As String = My.Settings.KhaiBaoThongTinNgay.Trim()
            Dim donViGoc As String = My.Settings.DonViBanHanh

            Dim fontChinh As String = tenFontMacDinh
            Dim dvTrucThuoc As String = "TRUNG ĐOÀN CẢNH SÁT CƠ ĐỘNG ĐÔNG NAM THÀNH PHỐ HỒ CHÍ MINH"
            Dim dvBanHanh As String = VietHoaChuCaiDau(donViGoc).Replace("Tiểu Đoàn", "Tiểu đoàn")
            Dim tieuDe As String = $"DANH SÁCH TỔNG HỢP CÁC LOẠI THÁNG {thang}/{nam}"
            Dim ngayThangDon As String = If(ngay <> "", $"{diaChi}, ngày {ngay} tháng {thang} năm {nam}", $"{diaChi}, ngày            tháng {thang} năm {nam}")
            Dim thongBao As String = $"(Kèm theo Báo cáo số:             /BC-D2-TCT, ngày           /{thang}/{nam} của {dvBanHanh})"

            ' ===== MỞ FILE EXCEL & VIẾT DỮ LIỆU =====
            Dim csdl_excel As String = Path.Combine(Application.StartupPath, "csdl_system_1", "csdl_excel.xlsx")
            If Not File.Exists(csdl_excel) Then
                MessageBox.Show("Không tìm thấy tệp Excel: " & csdl_excel, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GoTo KhoiPhucNut
            End If

            Dim excelApp As New Excel.Application
            Dim workbook As Excel.Workbook = excelApp.Workbooks.Open(csdl_excel, [ReadOnly]:=False)
            Dim sheet As Excel.Worksheet = CType(workbook.Sheets("BAO CAO TONG HOP"), Excel.Worksheet)

            ' Ghi nội dung vào các vùng cần thiết
            With sheet.Range("A1:F2")
                .Merge()
                .Value = dvTrucThuoc
                .Font.Name = fontChinh
                .Font.Size = 13
                .WrapText = True
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            End With

            With sheet.Range("H1:M1")
                .Merge()
                .Value = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM"
                .Font.Name = fontChinh
                .Font.Size = 13
                .Font.Bold = True
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            End With

            With sheet.Range("H2:M2")
                .Merge()
                .Value = "Độc lập - Tự do - Hạnh phúc"
                .Font.Name = fontChinh
                .Font.Size = 14
                .Font.Bold = True
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            End With

            With sheet.Range("A3:F3")
                .Merge()
                .Value = donViGoc
                .Font.Name = fontChinh
                .Font.Size = 13
                .Font.Bold = True
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .WrapText = True
            End With

            With sheet.Range("H4:M4")
                .Merge()
                .Value = ngayThangDon
                .Font.Name = fontChinh
                .Font.Size = 13
                .Font.Italic = True
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .WrapText = True
            End With

            With sheet.Range("A6:M6")
                .Merge()
                .Value = tieuDe
                .Font.Name = fontChinh
                .Font.Size = 14
                .Font.Bold = True
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .WrapText = True
            End With

            With sheet.Range("A7:M7")
                .Merge()
                .Value = thongBao
                .Font.Name = fontChinh
                .Font.Size = 13
                .Font.Italic = True
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .WrapText = True
            End With

            ' Lưu và đóng Excel
            workbook.Save()
            workbook.Close(False)
            excelApp.Quit()

            ' Ghi nhật ký
            GhiNhatKy("Gọi trang phân loại thi đua")

            Exit Sub ' Không khôi phục nút nếu thành công

KhoiPhucNut:
            ' ===== PHỤC HỒI NÚT =====
            With Btn_BCtonghop
                .BackColor = originalBackColor
                .ForeColor = originalForeColor
                .Text = originalText
                .Enabled = True
            End With
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GoTo KhoiPhucNut
        End Try
    End Sub


    Private Sub Btn_kiemtra_Click(sender As Object, e As EventArgs) Handles Btn_kiemtra.Click
        ' Lưu trạng thái ban đầu của nút
        Dim originalBackColor = Btn_kiemtra.BackColor
        Dim originalForeColor = Btn_kiemtra.ForeColor
        Dim originalText = Btn_kiemtra.Text
        ' Đổi màu và nội dung nút khi đang xử lý
        With Btn_kiemtra
            .BackColor = Color.LimeGreen
            .ForeColor = Color.White
            .Text = "Đang xử lý ..."
            .Enabled = False
            .Refresh()
        End With

        Try
            Dim frm As New Form15

            ' Khi form đóng thì khôi phục trạng thái nút
            AddHandler frm.FormClosed, Sub()
                                           With Btn_kiemtra
                                               .BackColor = originalBackColor
                                               .ForeColor = originalForeColor
                                               .Text = originalText
                                               .Enabled = True
                                           End With
                                           Amthanhsys()
                                       End Sub

            frm.Show()
            ChuyenConTroVeDongCuoiListbox1()
            GhiNhatKy("Goi trang tinh % don vi")
            ListBox1.Items.Add("Goi trang tinh % don vi")
        Catch ex As Exception
            MessageBox.Show("LỖI: " & ex.Message, "LỖI", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Trả lại trạng thái nếu có lỗi
            With Btn_kiemtra
                .BackColor = originalBackColor
                .ForeColor = originalForeColor
                .Text = originalText
                .Enabled = True
            End With
        End Try
    End Sub

    Private Sub But_maytinh_Click(sender As Object, e As EventArgs) Handles But_maytinh.Click
        ' Lưu trạng thái ban đầu của nút
        Dim originalBackColor = But_maytinh.BackColor
        Dim originalForeColor = But_maytinh.ForeColor
        Dim originalText = But_maytinh.Text
        ' Đổi màu và nội dung nút khi đang xử lý
        With But_maytinh
            .BackColor = Color.LimeGreen
            .ForeColor = Color.White
            .Text = "Đang xử lý ..."
            .Enabled = False
            .Refresh()
        End With
        Try
            Dim frm As New Form6

            ' Gắn sự kiện khi form đóng để khôi phục nút
            AddHandler frm.FormClosed, Sub()
                                           With But_maytinh
                                               .BackColor = originalBackColor
                                               .ForeColor = originalForeColor
                                               .Text = originalText
                                               .Enabled = True
                                           End With
                                           Amthanhsys()
                                       End Sub

            frm.Show()
            GhiNhatKy("Goi may tinh bo tui")
            ListBox1.Items.Add("Goi may tinh CASIO")
            ChuyenConTroVeDongCuoiListbox1()
        Catch ex As Exception
            MessageBox.Show("LỖI: " & ex.Message, "LỖI", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ' Trả lại trạng thái nếu có lỗi
            With But_maytinh
                .BackColor = originalBackColor
                .ForeColor = originalForeColor
                .Text = originalText
                .Enabled = True
            End With
        End Try
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter
        GroupBox1.Height = 200
    End Sub
    Private Async Sub Btn_xemvanban_Click(sender As Object, e As EventArgs) Handles Btn_xemvanban.Click
        If Com_xembanin.SelectedIndex < 0 Then
            MessageBox.Show("Đồng chí vui lòng chọn loại văn bản cần xem.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        ' Lưu lại trạng thái ban đầu của nút
        Dim originalText As String = Btn_xemvanban.Text
        Dim originalBackColor As Color = Btn_xemvanban.BackColor
        Dim originalEnabled As Boolean = Btn_xemvanban.Enabled
        ' Đổi trạng thái nút thành "Đang xử lý"
        With Btn_xemvanban
            .Text = "Đang xử lý..."
            .BackColor = Color.LightGreen
            .Enabled = False
        End With
        Application.DoEvents()
        Dim selectedSheetName As String = Com_xembanin.Text.Trim()
        Dim pdfFolder As String = IO.Path.Combine(Application.StartupPath, "filepdf")
        If Not IO.Directory.Exists(pdfFolder) Then IO.Directory.CreateDirectory(pdfFolder)
        Dim baseName As String = "VanBan_" & selectedSheetName & "_" & Now.ToString("yyyyMMdd_HHmmss") & "_Software_written_by_LTK"
        Dim fullPdfPath As String = IO.Path.Combine(pdfFolder, baseName & ".pdf")
        Dim counter As Integer = 1
        While IO.File.Exists(fullPdfPath)
            fullPdfPath = IO.Path.Combine(pdfFolder, baseName & "_" & counter.ToString() & ".pdf")
            counter += 1
        End While
        With ListBox1
            .Items.Add("[" & Now.ToString("HH:mm:ss") & "] Đang tạo pdf từ sheet: " & selectedSheetName)
            .TopIndex = .Items.Count - 1
        End With
        Dim success As Boolean = Await Task.Run(Function()
                                                    Dim excelApp As Microsoft.Office.Interop.Excel.Application = Nothing
                                                    Dim workbook As Microsoft.Office.Interop.Excel.Workbook = Nothing
                                                    Dim sheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing
                                                    Try
                                                        excelApp = New Microsoft.Office.Interop.Excel.Application
                                                        excelApp.Visible = False
                                                        excelApp.DisplayAlerts = False
                                                        Application.DoEvents()

                                                        workbook = excelApp.Workbooks.Open(csdl_excel)

                                                        For Each s As Microsoft.Office.Interop.Excel.Worksheet In workbook.Sheets
                                                            If String.Equals(s.Name.Trim(), selectedSheetName, StringComparison.OrdinalIgnoreCase) Then
                                                                sheet = s
                                                                Exit For
                                                            End If
                                                        Next

                                                        If sheet Is Nothing Then Throw New Exception("Không tìm thấy sheet: " & selectedSheetName)

                                                        sheet.ExportAsFixedFormat(
                                                        Type:=Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF,
                                                        Filename:=fullPdfPath,
                                                        Quality:=Microsoft.Office.Interop.Excel.XlFixedFormatQuality.xlQualityStandard,
                                                        IncludeDocProperties:=True,
                                                        IgnorePrintAreas:=False,
                                                        OpenAfterPublish:=False
                                                    )
                                                        Return True

                                                    Catch ex As Exception
                                                        Invoke(Sub()
                                                                   ListBox1.Items.Add("[" & Now.ToString("HH:mm:ss") & "] Lỗi khi xuất PDF: " & ex.Message)
                                                                   ListBox1.TopIndex = ListBox1.Items.Count - 1
                                                               End Sub)
                                                        Return False

                                                    Finally
                                                        If sheet IsNot Nothing Then Runtime.InteropServices.Marshal.ReleaseComObject(sheet)
                                                        If workbook IsNot Nothing Then workbook.Close(False) : Runtime.InteropServices.Marshal.ReleaseComObject(workbook)
                                                        If excelApp IsNot Nothing Then excelApp.Quit() : Runtime.InteropServices.Marshal.ReleaseComObject(excelApp)
                                                        sheet = Nothing : workbook = Nothing : excelApp = Nothing
                                                        GC.Collect()
                                                        GC.WaitForPendingFinalizers()
                                                    End Try
                                                End Function)

        ' Mở file hoặc thông báo lỗi
        If success AndAlso IO.File.Exists(fullPdfPath) Then
            Process.Start(New ProcessStartInfo(fullPdfPath) With {.UseShellExecute = True})
            With ListBox1
                .Items.Add("[" & Now.ToString("HH:mm:ss") & "] Đã tạo và mở file PDF thành công.")
                .Items.Add("[" & Now.ToString("HH:mm:ss") & "] Đường dẫn: " & fullPdfPath)
                .TopIndex = .Items.Count - 1
            End With
        Else
            MessageBox.Show("Không thể tạo file PDF.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        ' Khôi phục lại trạng thái ban đầu của nút
        With Btn_xemvanban
            .Text = originalText
            .BackColor = originalBackColor
            .Enabled = originalEnabled
        End With
        GhiNhatKy("Xem văn bản trước khi in (tạo PDF)")
        ChuyenConTroVeDongCuoiListbox1()
    End Sub

    Private Sub CSDL1ToolStripMenuItem_Click(sender As Object, e As EventArgs)
        GhiNhatKy("Truy cap CSDL chinh")
        Dim filePath1 = Path.Combine(Application.StartupPath, "csdl_system_1", "csdlaccesschinh.accdb")
        ' Đường dẫn tệp trong thư mục csdl_system_2
        Dim filePath2 = Path.Combine(Application.StartupPath, "csdl_system_2", "csdlaccesschinh.accdb")
        ' Kiểm tra xem tệp có tồn tại trong cả hai thư mục
        If Not File.Exists(filePath1) AndAlso Not File.Exists(filePath2) Then
            MessageBox.Show("❌ Không tìm thấy tệp CSDL chính trong cả hai thư mục (csdl_system_1 và csdl_system_2): " & vbCrLf & filePath1 & vbCrLf & filePath2, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy("Truy cap CSDL chinh, khong tim thay tep CSDL 1")
            Exit Sub
        End If
        ' Mở kết nối đến CSDL phụ để kiểm tra mật khẩu
        Dim connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Path.Combine(Application.StartupPath, "csdl_system_1", "csdlaccessphu.accdb")
        If Not File.Exists(Path.Combine(Application.StartupPath, "csdl_system_1", "csdlaccessphu.accdb")) Then
            connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Path.Combine(Application.StartupPath, "csdl_system_2", "csdlaccessphu.accdb")
        End If
        Dim conn As New OleDbConnection(connStr)

        Try
            conn.Open()
            ' Yêu cầu người dùng nhập mật khẩu
            Dim enteredPassword = InputBox("Nhập mật khẩu để mở CSDL chính:", "Mật khẩu", "")
            ' Kiểm tra nếu người dùng không nhập mật khẩu hoặc mật khẩu sai
            If String.IsNullOrEmpty(enteredPassword) Then
                MessageBox.Show("❌ Mật khẩu không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GhiNhatKy("Truy cap CSDL chinh, khai bao mat khau khong hop le")
                Exit Sub
            End If
            ' Kiểm tra mật khẩu trong bảng ADMIN (với STT = 1 hoặc STT = 2)
            Dim query = "SELECT MATKHAU FROM ADMIN WHERE STT = 1 OR STT = 2"
            Dim cmd As New OleDbCommand(query, conn)
            Dim reader = cmd.ExecuteReader
            Dim passwordValid = False
            While reader.Read
                If enteredPassword = reader("MATKHAU").ToString Then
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

    Private Sub Btn_ChuaPL_Click(sender As Object, e As EventArgs)
        If Text_trangthaics2.Text = "True" Then
            ProgressBar1.Value = 0
            ProgressBar1.ForeColor = Color.LimeGreen
            Try
                'ListBox1.Items.Clear()
                ListBox1.Items.Add("🔄 Bắt đầu xuất danh sách chưa phân loại..")
                ProgressBar1.Value = 5
                ' KẾT NỐI CSDL ACCESS
                Dim connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
                Using conn As New OleDbConnection(connectionString)
                    conn.Open()
                    ' Kiểm tra xem có dữ liệu Loai 1 trong bảng PHAN_LOAI không
                    Dim checkLoai1Query = "SELECT COUNT(*) FROM DANH_SACH WHERE PHANLOAI = 'Chua PL'"
                    Dim checkCmd As New OleDbCommand(checkLoai1Query, conn)
                    Dim countLoai1 As Integer = checkCmd.ExecuteScalar
                    If countLoai1 = 0 Then
                        With ListBox1.Items
                            .Clear()
                            .Add("⚠ Trong CSDL hiện không có CBCS nào được đề nghị Loại 4!")
                            .Add("⛔ Không tìm thấy dữ liệu chưa phân loại trong CSDL, hệ thống đã tự động thoát chương trình")
                        End With
                        UpdateProgress(50)
                        conn.Close()
                        ' Đóng tất cả tiến trình Excel nếu đang chạy
                        For Each proc In Process.GetProcessesByName("excel")
                            Try
                                proc.Kill()
                            Catch ex As Exception
                            End Try
                        Next
                        UpdateProgress(0)
                        Exit Sub
                    End If
                    ' Bước 1: Truy vấn dữ liệu từ CSDL Access
                    Dim query = "SELECT * FROM DANH_SACH WHERE PHANLOAI = 'Chua PL' ORDER BY STT"
                    Dim cmd As New OleDbCommand(query, conn)
                    Dim adapter As New OleDbDataAdapter(cmd)
                    Dim dt As New DataTable
                    adapter.Fill(dt)
                    ' Bước 2: Bỏ thuộc tính ReadOnly nếu file Excel đang ở trạng thái chỉ đọc
                    Dim fInfo As New FileInfo(csdl_excel)
                    If fInfo.IsReadOnly Then
                        fInfo.IsReadOnly = False ' Tắt ReadOnly
                    End If
                    ' Bước 3: Mở file Excel và lấy các sheet
                    Dim excelApp As New Excel.Application
                    Dim workbook = excelApp.Workbooks.Open(csdl_excel, ReadOnly:=False)
                    Dim sheetloai1 As Excel.Worksheet = workbook.Sheets("CHUA_PL")
                    Dim sheetkhaibao As Excel.Worksheet = workbook.Sheets("KHAI_BAO")
                    ' Xóa toàn bộ các ô đã ghép và xóa dữ liệu
                    With sheetloai1
                        .Range("A1:XFD1048576").UnMerge() ' Bỏ ghép các ô
                        .Range("A1:XFD1048576").Clear() ' Xóa toàn bộ dữ liệu trong sheet
                    End With
                    ' Lưu tệp Excel sau khi xóa dữ liệu
                    With sheetloai1
                        .Range("E1").Value = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM"
                        .Range("E1:J1").Merge()
                        .Range("E1:J1").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("E1:J1").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("E1:J1").Font.Bold = True
                        .Range("E1:J1").Font.Size = 13
                        .Range("E1:J1").Font.Name = tenFontMacDinh
                    End With
                    With sheetloai1
                        .Range("E2").Value = "Độc lập - Tự do - Hạnh phúc"
                        .Range("E2:J2").Merge()
                        .Range("E2:J2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("E2:J2").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("E2:J2").Font.Bold = True
                        .Range("E2:J2").Font.Size = 14
                        .Range("E2:J2").Font.Name = tenFontMacDinh
                    End With
                    Dim totalRows = dt.Rows.Count
                    Dim dataArr(totalRows - 1, 9) As Object
                    ' Cập nhật tiến trình mỗi lần tiến độ tăng
                    For i = 0 To totalRows - 1
                        Dim row = dt.Rows(i)
                        dataArr(i, 0) = i + 1 ' STT
                        dataArr(i, 1) = row("HOVATEN")
                        dataArr(i, 2) = "'" & row("SOHIEU")
                        dataArr(i, 3) = "'" & row("NAMSINH")
                        dataArr(i, 4) = row("QUEQUAN")
                        dataArr(i, 5) = "'" & row("VAOCAND")
                        dataArr(i, 6) = row("CAPBAC")
                        dataArr(i, 7) = row("CHUCVU")
                        dataArr(i, 8) = row("DONVI")
                        dataArr(i, 9) = "" ' Ghi chú
                    Next
                    For i = 0 To totalRows - 1
                        Dim percent As Integer = i / totalRows * 100
                        If percent Mod 2 = 0 Then
                            ProgressBar1.Value = 10 + CInt(percent * 0.9) ' 10% + 90% còn lại
                        End If
                    Next
                    Dim startCell As Excel.Range = sheetloai1.Cells(10, 1)
                    Dim endCell As Excel.Range = sheetloai1.Cells(9 + totalRows, 10)
                    sheetloai1.Range(startCell, endCell).Value = dataArr
                    For ii = 0 To totalRows - 1
                        Dim percent As Integer = ii / totalRows * 100
                        If percent Mod 2 = 0 Then
                            UpdateProgress(percent)
                        End If
                    Next
                    Dim lastRow = 9 + totalRows
                    With sheetloai1.Range("A10:J" & lastRow)
                        .HorizontalAlignment = Excel.Constants.xlCenter
                        .Font.Name = tenFontMacDinh
                        .Font.Size = 13
                        .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                    End With
                    ' Định dạng tiêu đề
                    With sheetloai1.Range("A9:J9")
                        .Value = {"STT", "Họ và tên", "Số hiệu CAND", "Năm sinh", "Quê quán", "Vào CAND", "Cấp bậc", "Chức vụ", "Đơn vị", "Ghi chú"}
                        .Font.Bold = True
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                    End With
                    With sheetloai1 'TRUNG ĐOÀN CẢNH SÁT ...
                        .Range("A1").Value = My.Settings.DonViTrucThuoc
                        .Range("A1:D2").Merge()
                        .Range("A1:D2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A1:D2").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A1:D2").Font.Bold = False
                        .Range("A1:D2").Font.Size = 13
                        .Range("A1:D2").Font.Name = tenFontMacDinh
                        .Range("A1:D2").WrapText = True ' Thêm tính năng ngắt dòng
                    End With

                    With sheetloai1 'TIỂU ĐOÀN 2
                        .Range("A3").Value = My.Settings.DonViBanHanh
                        .Range("A3:D3").Merge()
                        .Range("A3:D3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A3:D3").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A3:D3").Font.Bold = True
                        .Range("A3:D3").Font.Size = 13
                        .Range("A3:D3").Font.Name = tenFontMacDinh
                        .Range("A3:D3").WrapText = True ' Thêm tính năng ngắt dòng
                    End With

                    sheetkhaibao.Range("D10").Copy() 'Tây Ninh, ngày ,,,,,
                    With sheetloai1 ' Gán giá trị từ D10 vào E4 và gộp ô từ E4:J4
                        .Range("E4").PasteSpecial(Excel.XlPasteType.xlPasteValues)
                        .Range("E4:J4").Merge() ' Gộp ô từ E4 đến J4
                        .Range("E4:J4").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("E4:J4").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("E4:J4").Font.Bold = False
                        .Range("E4:J4").Font.Italic = True
                        .Range("E4:J4").Font.Size = 13
                        .Range("E4:J4").Font.Name = tenFontMacDinh
                    End With

                    Dim diachi As String = My.Settings.KhaiBaoThongTinDiaChi
                    Dim ngay As String = My.Settings.KhaiBaoThongTinNgay
                    Dim thang As String = My.Settings.KhaiBaoThongTinThang.PadLeft(2, "0"c)
                    Dim nam As String = My.Settings.KhaiBaoThongTinNam.ToString()
                    Dim ngayThangDon As String
                    If ngay.Trim() <> "" Then
                        ngayThangDon = diachi & ", ngày " & ngay & " tháng " & thang & " năm " & nam
                    Else
                        ngayThangDon = diachi & ", ngày            tháng " & thang & " năm " & nam
                    End If

                    With sheetloai1 ' Gán trực tiếp vào Excel mà không cần Copy
                        .Range("A5").Value = ngayThangDon
                        .Range("A5:J5").Merge()
                        .Range("A5:J5").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A5:J5").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A5:J5").Font.Bold = True
                        .Range("A5:J5").Font.Size = 14
                        .Range("A5:J5").Font.Name = tenFontMacDinh
                        .Range("A5:J5").WrapText = True
                    End With

                    sheetkhaibao.Range("D35").Copy() 'DANH SÁCH ĐỀ NGHỊ CBCS LOẠI 1
                    With sheetloai1 ' Gán giá trị từ D4 vào A6 và gộp ô từ A6:F6
                        .Range("A6").PasteSpecial(Excel.XlPasteType.xlPasteValues)
                        .Range("A6:J6").Merge() ' Gộp ô từ A6 đến F6
                        .Range("A6:J6").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A6:J6").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A6:J6").Font.Bold = True
                        .Range("A6:J6").Font.Size = 13
                        .Range("A6:J6").Font.Name = tenFontMacDinh
                        .Range("A6:J6").WrapText = True ' Thêm tính năng ngắt dòng
                    End With
                    sheetkhaibao.Range("D14").Copy()

                    With sheetloai1 ' Gán giá trị từ D14 vào A7 và gộp ô từ A7:F7
                        .Range("A7").PasteSpecial(Excel.XlPasteType.xlPasteValues)
                        .Range("A7:j7").Merge() ' Gộp ô từ A7 đến F7
                        .Range("A7:J7").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Range("A7:J7").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                        .Range("A7:J7").Font.Bold = False
                        .Range("A7:J7").Font.Italic = True
                        .Range("A7:J7").Font.Size = 13
                        .Range("A7:J7").Font.Name = tenFontMacDinh
                        .Range("A7:J7").WrapText = True ' Thêm tính năng ngắt dòng
                    End With
                    ' --- Gộp ô sau khi dán ---
                    With sheetloai1.Range("A1:J7")
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter ' Căn giữa theo chiều ngang
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter ' Căn giữa theo chiều dọc
                        .Font.Name = tenFontMacDinh ' Đặt font là Times New Roman
                    End With
                    ' Căn giữa toàn bộ bảng từ A9 đến J (dữ liệu bảng)
                    Dim dongcuoicotb = 9 + totalRows
                    Dim targetRange = sheetloai1.Range("A9:J" & dongcuoicotb)
                    With targetRange
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter ' Căn giữa theo chiều ngang
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter ' Căn giữa theo chiều dọc
                        .WrapText = True ' Tự động ngắt dòng
                        .Font.Size = 13 ' Cỡ chữ
                        .Font.Name = tenFontMacDinh ' Đặt font
                        .Borders.LineStyle = Excel.XlLineStyle.xlContinuous ' Kẻ viền
                    End With
                    Dim lastRowA As Integer
                    lastRowA = sheetloai1.Cells(sheetloai1.Rows.Count, 1).End(Excel.XlDirection.xlUp).Row
                    Dim dataCount As Integer
                    dataCount = lastRowA - 9 ' Vì bắt đầu từ A10, nên trừ đi 9
                    Dim newRow As Integer
                    newRow = lastRowA + 1
                    With sheetloai1.Cells(newRow, 1)
                        .Value = "Tổng cộng: " & dataCount & " đồng chí./."
                        .Font.Bold = True ' In đậm
                        .Font.Name = tenFontMacDinh
                        .Font.Italic = True ' In nghiêng
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter ' Căn giữa theo chiều ngang
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter ' Căn giữa theo chiều dọc
                        .HorizontalAlignment = 1 ' Căn phải (3 là giá trị số cho căn phải)
                        .Font.Size = 13 ' Cỡ chữ
                    End With
                    ' Kiểm tra dòng cuối cùng trong cột A từ A10 trở đi
                    Dim lastRowcotB As Integer
                    lastRowcotB = sheetloai1.Cells(sheetloai1.Rows.Count, 1).End(Excel.XlDirection.xlUp).Row
                    With sheetloai1.Range("B10:B" & lastRowcotB)
                        .HorizontalAlignment = 1 ' Căn trái
                    End With
                    Dim lastRowcotE As Integer
                    lastRowcotE = sheetloai1.Cells(sheetloai1.Rows.Count, 5).End(Excel.XlDirection.xlUp).Row
                    With sheetloai1.Range("E10:E" & lastRowcotE)
                        .HorizontalAlignment = 1 ' Căn trái
                    End With

                    'CHUC VU KY
                    Dim valueD26 = sheetkhaibao.Range("D26").Text.ToString.Trim
                    Dim valueD25 = sheetkhaibao.Range("D25").Text.ToString.Trim
                    Dim lastRowF As Integer = sheetloai1.Cells(sheetloai1.Rows.Count, 6).End(Excel.XlDirection.xlUp).Row
                    Dim rowStart = lastRowF + 2
                    If valueD26.Contains("PHÓ", StringComparison.OrdinalIgnoreCase) Then
                        ' Tách chức vụ không có "PHÓ"
                        Dim chucVuKhongPho = valueD26.Replace("PHÓ", "", StringComparison.OrdinalIgnoreCase).Trim                        ' Dòng 1: KT. <chức vụ không PHÓ>
                        With sheetloai1.Range("F" & rowStart & ":J" & rowStart)
                            .Merge()
                            .Value = "KT. " & chucVuKhongPho.ToUpper
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With
                        ' Dòng 2: nguyên văn chức vụ có "PHÓ"
                        Dim rowPho = rowStart + 1
                        With sheetloai1.Range("F" & rowPho & ":J" & rowPho)
                            .Merge()
                            .Value = valueD26.ToUpper
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With

                        ' Dòng chữ ký: cách 5 dòng
                        Dim rowAI = rowPho + 5
                        With sheetloai1.Range("F" & rowAI & ":J" & rowAI)
                            .Merge()
                            .Value = valueD25
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With
                    Else
                        ' Không có "PHÓ", chỉ ghi 1 dòng chức vụ + chữ ký
                        With sheetloai1.Range("F" & rowStart & ":J" & rowStart)
                            .Merge()
                            .Value = valueD26.ToUpper
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With
                        Dim rowAI = rowStart + 5
                        With sheetloai1.Range("F" & rowAI & ":J" & rowAI)
                            .Merge()
                            .Value = valueD25
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                            .Font.Name = tenFontMacDinh
                            .Font.Size = 14
                            .Font.Bold = True
                            .WrapText = True
                        End With
                    End If

                    ' Lưu và đóng workbook
                    workbook.Save()
                    workbook.Close(SaveChanges:=False)
                    excelApp.Quit()
                    ' Giải phóng tài nguyên
                    Marshal.ReleaseComObject(sheetloai1)
                    Marshal.ReleaseComObject(sheetkhaibao)
                    Marshal.ReleaseComObject(workbook)
                    Marshal.ReleaseComObject(excelApp)
                    sheetloai1 = Nothing
                    sheetkhaibao = Nothing
                    workbook = Nothing
                    excelApp = Nothing
                    GC.Collect()
                    UpdateProgress(100)
                    'ListBox1.Items.Clear()
                    ListBox1.Items.Add("✅ Xuất dữ liệu chưa phân loại hoàn tất!")
                    ProgressBar1.Value = 0
                End Using
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi: " & ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            UpdateProgress(0)
        Else 'Thoát nếu là False "FIle excel đang mở"
            Exit Sub
        End If
        ChuyenConTroVeDongCuoiListbox1()
        GhiNhatKy("Xuat data chua phan loai")
        Amthanhsys()
    End Sub

    Private Sub Com_ambao_SelectedValueChanged(sender As Object, e As EventArgs) Handles Com_ambao.SelectedValueChanged
        My.Settings.ComAmbaoValue = Com_ambao.Text.Trim()
        My.Settings.Save() ' Lưu lại giá trị vào Settings
    End Sub
    Private Sub Form2_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            modulecsdl.SaoLuuDuLieu()
            ModuleCSDL3.SaoluuCSDLsys()
            Dim pdfFolder As String = IO.Path.Combine(Application.StartupPath, "filepdf")
            If IO.Directory.Exists(pdfFolder) Then
                For Each file In IO.Directory.GetFiles(pdfFolder, "*.pdf")
                    Try
                        IO.File.Delete(file)
                    Catch
                        ' Có thể file đang được mở → bỏ qua
                    End Try
                Next
            End If
        Catch
            ' Bỏ qua lỗi xóa rác
        End Try
    End Sub

    ' Lưu trạng thái của CheckBox_1 vào My.Settings và lưu lại
    Private Sub CheckBox_1_CheckedChanged_1(sender As Object, e As EventArgs) Handles CheckBox_1.CheckedChanged
        My.Settings.CheckBox_1_State = CheckBox_1.Checked
        My.Settings.Save()
    End Sub

    Private Sub CapNhatNgay()
        Dim thang As Integer
        Dim nam As Integer
        If Integer.TryParse(Com_thang.Text, thang) AndAlso Integer.TryParse(Com_nam.Text, nam) Then
            Dim soNgay As Integer = DateTime.DaysInMonth(nam, thang)
            ' Cập nhật AutoComplete cho Com_ngay
            Com_ngay.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            Com_ngay.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim ngayList As New AutoCompleteStringCollection()
            ' Thêm các ngày vào AutoComplete
            For i As Integer = 1 To soNgay
                ngayList.Add(i.ToString())
            Next
            ' Gán danh sách vào AutoCompleteCustomSource của Com_ngay
            Com_ngay.AutoCompleteCustomSource = ngayList
            ' Kiểm tra và cập nhật giá trị ngày hiện tại
            Dim ngayHienTai As Integer
            If Integer.TryParse(Com_ngay.Text, ngayHienTai) Then
                If ngayHienTai > soNgay Then
                    ' Nếu ngày hiện tại lớn hơn số ngày trong tháng, đặt lại ngày hợp lệ nhất
                    Com_ngay.Text = soNgay.ToString()
                End If
            Else
                ' Nếu không có ngày hợp lệ trong Com_ngay, đặt lại ngày là 1
                Com_ngay.Text = "1"
            End If
        End If
    End Sub

    Private Sub Com_ngay_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_ngay.SelectedIndexChanged
        My.Settings.KhaiBaoThongTinNgay = Com_ngay.Text
        My.Settings.Save()
    End Sub

    Private Sub CapNhatNgayTrongThang()
        Try
            ' Đảm bảo đã chọn năm và tháng
            If Com_nam.SelectedItem Is Nothing Or Com_thang.SelectedItem Is Nothing Then
                Exit Sub
            End If
            ' Lấy giá trị năm và tháng
            Dim nam As Integer = Integer.Parse(Com_nam.SelectedItem.ToString())
            Dim thang As Integer = Integer.Parse(Com_thang.SelectedItem.ToString())
            ' Tính số ngày trong tháng
            Dim soNgay As Integer = Date.DaysInMonth(nam, thang)
            ' Cập nhật ComboBox ngày
            Com_ngay.Items.Clear()
            For i As Integer = 1 To soNgay
                Com_ngay.Items.Add(i.ToString("00")) ' Định dạng 01, 02, ...
            Next
            ' Tùy chọn: chọn ngày đầu tiên mặc định
            Com_ngay.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật ngày: " & ex.Message)
        End Try
    End Sub

    Private Sub CheckBox_1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_1.CheckedChanged
        ' Nếu người dùng bật CheckBox → gợi ý danh sách ngày cho tháng hiện tại
        If CheckBox_1.Checked Then
            Dim today As DateTime = DateTime.Now
            Dim thang As Integer = today.Month
            Dim nam As Integer = today.Year
            Dim soNgay As Integer = DateTime.DaysInMonth(nam, thang)
            ' Không bị giật nếu chỉ cập nhật khi cần
            If Com_ngay.Items.Count <> soNgay Then
                Com_ngay.BeginUpdate()
                Com_ngay.Items.Clear()
                For i As Integer = 1 To soNgay
                    Com_ngay.Items.Add(i.ToString())
                Next
                Com_ngay.EndUpdate()
            End If
            ' Gợi ý ngày hiện tại
            Com_ngay.Text = today.Day.ToString()
        Else
            ' Bỏ chọn → chỉ xóa nội dung, KHÔNG khóa ComboBox
            Com_ngay.Text = ""
            Com_ngay.SelectedIndex = -1
        End If
    End Sub

    Private Sub Com_thang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_thang.SelectedIndexChanged
        ' Lưu thiết lập tháng
        My.Settings.KhaiBaoThongTinThang = Com_thang.Text
        My.Settings.Save()
        ' Cập nhật danh sách ngày
        CapNhatNgayTrongThang()
    End Sub

    Private Sub Com_nam_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_nam.SelectedIndexChanged
        My.Settings.KhaiBaoThongTinNam = Com_nam.Text
        My.Settings.Save()
        CapNhatNgayTrongThang()
    End Sub
    ' Khai báo màu mặc định ban đầu để có thể phục hồi
    Private originalBackColor As Color

    Private Sub Com_KhaiBaoDiaDiem_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_KhaiBaoDiaDiem.SelectedIndexChanged
        ' Lưu giá trị đã chọn vào Settings
        My.Settings.KhaiBaoThongTinDiaChi = Com_KhaiBaoDiaDiem.Text
        My.Settings.Save()
    End Sub
    Private Sub NapDanhSachTinhThanh()
        ''  com_khaibaodiadiem.DropDownStyle = ComboBoxStyle.DropDownList
        Dim tinhThanh() As String = {
        "An Giang", "Bà Rịa - Vũng Tàu", "Bắc Giang", "Bắc Kạn", "Bạc Liêu",
        "Bắc Ninh", "Bến Tre", "Bình Định", "Bình Dương", "Bình Phước",
        "Bình Thuận", "Cà Mau", "Cần Thơ", "Cao Bằng", "Đà Nẵng", "Đắk Lắk",
        "Đắk Nông", "Điện Biên", "Đồng Nai", "Đồng Tháp", "Gia Lai", "Hà Giang",
        "Hà Nam", "Hà Nội", "Hà Tĩnh", "Hải Dương", "Hải Phòng", "Hậu Giang",
        "Hòa Bình", "Hưng Yên", "Khánh Hòa", "Kiên Giang", "Kon Tum", "Lai Châu",
        "Lâm Đồng", "Lạng Sơn", "Lào Cai", "Long An", "Nam Định", "Nghệ An",
        "Ninh Bình", "Ninh Thuận", "Phú Thọ", "Phú Yên", "Quảng Bình", "Quảng Nam",
        "Quảng Ngãi", "Quảng Ninh", "Quảng Trị", "Sóc Trăng", "Sơn La",
        "Tây Ninh", "Thái Bình", "Thái Nguyên", "Thanh Hóa", "Thừa Thiên Huế",
        "Tiền Giang", "TP. Hồ Chí Minh", "Trà Vinh", "Tuyên Quang", "Vĩnh Long",
        "Vĩnh Phúc", "Yên Bái"
    }
        Com_KhaiBaoDiaDiem.Items.Clear()
        Com_KhaiBaoDiaDiem.Items.AddRange(tinhThanh)
    End Sub

    Private Sub Com_KhaiBaoDiaDiem_MouseEnter(sender As Object, e As EventArgs) Handles Com_KhaiBaoDiaDiem.MouseEnter
        Com_KhaiBaoDiaDiem.BackColor = Color.FromArgb(200, 255, 200) ' Xanh lá cây nhạt ' Màu khi con trỏ chuột đi vào
    End Sub

    Private Sub Com_KhaiBaoDiaDiem_MouseLeave(sender As Object, e As EventArgs) Handles Com_KhaiBaoDiaDiem.MouseLeave
        Com_KhaiBaoDiaDiem.BackColor = originalBackColor ' Trả lại màu nền ban đầu
    End Sub

    Private Sub Com_chihuyd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_chihuyd.SelectedIndexChanged
        My.Settings.KhaiBaoThongTinChiHuy = Com_chihuyd.Text
        My.Settings.Save()
    End Sub

    Private Sub Com_chucvu_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_chucvu.SelectedIndexChanged
        My.Settings.KhaiBaoThongTinChucVu = Com_chucvu.Text
        My.Settings.Save()
    End Sub
    Private Sub Com_LoaiXuat_MouseEnter(sender As Object, e As EventArgs) Handles Com_LoaiXuat.MouseEnter
        Com_LoaiXuat.BackColor = Color.LightGreen
    End Sub
    Private Sub Com_LoaiXuat_MouseLeave(sender As Object, e As EventArgs) Handles Com_LoaiXuat.MouseLeave
        Com_LoaiXuat.BackColor = SystemColors.Window ' Màu mặc định của ô nhập liệu
    End Sub
    Private Sub Com_xembanin_MouseEnter(sender As Object, e As EventArgs) Handles Com_xembanin.MouseEnter
        Com_xembanin.BackColor = Color.LightGreen
    End Sub
    Private Sub Com_xembanin_MouseLeave(sender As Object, e As EventArgs) Handles Com_xembanin.MouseLeave
        Com_xembanin.BackColor = SystemColors.Window
    End Sub
    Private Sub Com_xembanin_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_xembanin.SelectedIndexChanged
        ' Xử lý màu khi chọn mục mới
    End Sub

    Private Sub Com_CachXL_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_CachXL.SelectedIndexChanged
        My.Settings.CachXuLyMacDinh = Com_CachXL.SelectedItem.ToString()
        My.Settings.Save()
    End Sub

    Private Sub Btn_trinhky_Click(sender As Object, e As EventArgs) Handles Btn_trinhky.Click
        Dim luaChon As String = Com_CachXL.SelectedItem?.ToString()
        Select Case luaChon
            Case "Phương thức 1"
                XuLy_PhươngAn1()
                Amthanhsys()
            Case "Phương thức 2"
                XuLy_PhươngAn2()
                Amthanhsys()
            Case Else
                MessageBox.Show(
     "Đồng chí vui lòng chọn một thuật toán trước khi xử lý." & vbCrLf & vbCrLf &
     "Hướng dẫn:" & vbCrLf &
     "Phương thức 1: Sắp xếp theo thứ tự Loại 1, Loại 2, Loại 3, Loại 4... theo danh sách tập thể." & vbCrLf &
     "Phương thức 2: Sắp xếp theo tỷ lệ % của từng nhóm đơn vị, trong đó sắp theo Loại 1, 2, 3, 4.",
     "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Select
    End Sub

    Private Sub XuLy_PhươngAn1()
        Dim oldText = Btn_trinhky.Text
        Dim oldBackColor = Btn_trinhky.BackColor
        Dim oldForeColor = Btn_trinhky.ForeColor
        Dim oldEnabled = Btn_trinhky.Enabled
        With Btn_trinhky
            .Text = "Đang xử lý..."
            .BackColor = Color.LightGreen
            .ForeColor = Color.White
            .Enabled = False
        End With
        If Com_quytac.Text <> "TRUE" Then
            Dim tieptuc = MessageBox.Show(
        "Tỷ lệ của bạn đang không đảm bảo, bạn có muốn tiếp tục quá trình xuất không?" & vbCrLf & vbCrLf &
        "Hướng dẫn:" & vbCrLf &
        "Phương thức 1: Sắp xếp theo thứ tự Loại 1, Loại 2, Loại 3, Loại 4... theo danh sách tập thể." & vbCrLf &
        "Phương thức 2: Sắp xếp theo tỷ lệ % của từng nhóm đơn vị, trong đó sắp theo Loại 1, 2, 3, 4.",
        "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If tieptuc = DialogResult.No Then
                MsgBox("Vào: Menu > Thi đua > 2. Tỷ lệ phần trăm từng đơn vị để chỉnh sửa tỷ lệ của đơn vị lại.", MsgBoxStyle.Exclamation, "Thông báo")

                With Btn_trinhky
                    .Text = oldText
                    .BackColor = oldBackColor
                    .ForeColor = oldForeColor
                    .Enabled = oldEnabled
                End With

                Exit Sub ' Dừng xuất Excel
            End If
        End If


        If Text_trangthaics2.Text = "True" Then
            Try
                Dim excelApp As New Excel.Application
                Dim wb As Excel.Workbook = excelApp.Workbooks.Open(csdl_excel)

                ' === Khai báo biến trước ===
                Dim sheet As Excel.Worksheet = Nothing
                Dim sheetTonTai As Boolean = False

                ' === Kiểm tra sheet "TRINH_KY" có tồn tại không ===
                For Each ws As Excel.Worksheet In wb.Sheets
                    If String.Equals(ws.Name.Trim(), "TRINH_KY", StringComparison.OrdinalIgnoreCase) Then

                        sheetTonTai = True
                        sheet = ws
                        Exit For
                    End If
                Next

                ' Nếu không tồn tại thì tạo mới
                If Not sheetTonTai Then
                    sheet = CType(wb.Sheets.Add(After:=wb.Sheets(wb.Sheets.Count)), Excel.Worksheet)
                    sheet.Name = "TRINH_KY"
                End If

                ' === Sau đó tiếp tục xử lý ===
                Dim cacLoai As New List(Of String)
                Dim moTaLoai As New List(Of String)
                ProgressBar1.Value = 0
                ProgressBar1.ForeColor = Color.Orange
                With ListBox1
                    '.Items.Clear()
                    .Items.Add("🔄 Đang xuất trình ký...")
                    .Items.Add("Thuật toán xử lý dữ liệu/ Phương thức 1")
                End With

                Dim connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
                Dim dt As New DataTable()
                Dim dtTL_DON_VI As New DataTable()
                Dim tongQuanSo As Integer = 0
                Dim danhSachDT As New DataTable()
                Dim tyleDT As New DataTable()

                Dim diachi As String = My.Settings.KhaiBaoThongTinDiaChi
                Dim ngay As String = My.Settings.KhaiBaoThongTinNgay
                Dim thang As String = My.Settings.KhaiBaoThongTinThang.PadLeft(2, "0"c)
                Dim nam As String = My.Settings.KhaiBaoThongTinNam.ToString() ' Đảm bảo không bị mất số
                Dim chihuy As String = My.Settings.KhaiBaoThongTinChiHuy
                Dim chucvu As String = My.Settings.KhaiBaoThongTinChucVu
                Dim tieuDe As String = "DANH SÁCH ĐỀ NGHỊ XÉT PHÂN LOẠI THI ĐUA THÁNG " & thang & "/" & nam

                Dim ngayText As String = If(String.IsNullOrWhiteSpace(ngay), "       ", ngay)
                Dim thangText As String = If(String.IsNullOrWhiteSpace(thang), "      ", thang)
                Dim namText As String = If(String.IsNullOrWhiteSpace(nam), "      ", nam)
                Dim ngayThangDon As String = diachi & ", ngày " & ngayText & " tháng " & thangText & " năm " & namText


                Using conn As New OleDbConnection(connectionString)
                    conn.Open()
                    ' Lấy bảng DANH_SACH
                    Dim query = "SELECT * FROM DANH_SACH"
                    Dim adapter As New OleDbDataAdapter(query, conn)
                    adapter.Fill(dt)
                    ' Lấy bảng TL_DON_VI
                    Dim query2 = "SELECT * FROM TL_DON_VI"
                    Dim adapter2 As New OleDbDataAdapter(query2, conn)
                    adapter2.Fill(dtTL_DON_VI)
                    ' Tổng quân số không có "Chua PL"
                    Dim cmd1 As New OleDbCommand("SELECT COUNT(*) FROM DANH_SACH WHERE PHANLOAI <> 'Chua PL'", conn)
                    tongQuanSo = Convert.ToInt32(cmd1.ExecuteScalar())

                    ' Lấy dữ liệu từ bảng TY_LE_PHAN_TRAM
                    Dim cmd2 As New OleDbDataAdapter("SELECT PHAN_LOAI, TY_LE, KQ_THUCTE FROM TY_LE_PHAN_TRAM", conn)
                    cmd2.Fill(tyleDT)
                End Using

                With sheet.Range("A9:XFD1048576")
                    .UnMerge()
                    .ClearContents()
                    .ClearFormats()
                End With

                For Each row As DataRow In tyleDT.Rows
                    Dim loaiGoc As String = row("PHAN_LOAI").ToString().Trim()
                    ' Bỏ qua các loại không phải Loại 1~3
                    If Not loaiGoc.StartsWith("Loai ") Then Continue For
                    If loaiGoc = "Chua PL" Then Continue For
                    Dim soLoai As String = loaiGoc.Replace("Loai ", "")
                    Dim tyle As Decimal = If(IsDBNull(row("TY_LE")), 0D, Convert.ToDecimal(row("TY_LE")))
                    If tyle <= 0 Then Continue For ' Bỏ nếu không có tỷ lệ
                    Dim deNghi As Integer = CInt(Math.Round(tongQuanSo * tyle / 100))
                    moTaLoai.Add($"Loại {soLoai} ({tyle}%) = {deNghi} người")
                Next

                Dim chuoiKetQua As String = $"Tổng QS {tongQuanSo} đồng chí {vbLf} (Trong đó: {String.Join("; ", moTaLoai)})"
                With sheet.Range("A7:G7")
                    .Merge()
                    .Value = chuoiKetQua
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .Font.Bold = True
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                    .WrapText = True ' Cho phép xuống dòng trong ô
                End With
                With sheet.Range("C4:G4") 'Tay Ninh, ngay ,,,,
                    .Merge()
                    .Value = ngayThangDon
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .Font.Bold = False
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                End With
                With sheet.Range("A6:G6")
                    .Merge()
                    .Value = tieuDe
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .Font.Bold = True
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                End With
                With sheet.Range("A9:G9")
                    .RowHeight = 22 ' tương đương ~28 pixel
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                End With

                Dim danhSachLoai As New List(Of String) From {"Loai 1", "Loai 2", "Loai 3", "Loai 4", "Chua PL"}
                Dim currentRow As Integer = 10 ' Dòng bắt đầu ghi dữ liệu
                Dim hasChuaPL As Boolean = False

                ' Ghi tiêu đề cột tại A9:G9 bằng mảng
                Dim headerValues As Object(,) = {
    {"Stt", "Họ và tên", "Năm sinh", "Chức vụ", "Đơn vị", "Đề xuất", "Ghi chú"}
}
                sheet.Range("A9:G9").Value = headerValues

                ' Định dạng tiêu đề
                With sheet.Range("A9:G9")
                    .Font.Bold = True
                    .Font.Name = "Times New Roman"
                    .Font.Size = 14
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray)
                End With
                Dim sttToanBo As Integer = 1
                For Each loai In danhSachLoai
                    Dim rowsLoai = dt.Select($"PHANLOAI = '{loai}'")
                    Dim countLoai As Integer = rowsLoai.Length
                    If countLoai = 0 Then Continue For

                    If loai = "Chua PL" Then hasChuaPL = True

                    With sheet.Range($"A{currentRow}:G{currentRow}")
                        .Merge()
                        .Value = $"Tổng số {loai} gồm: {countLoai} đồng chí"
                        .Font.Bold = True
                        .Font.Italic = True
                        .Font.Size = 14
                        .Font.Name = tenFontMacDinh
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        .Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightYellow)
                    End With

                    currentRow += 1
                    Dim data(countLoai - 1, 5) As Object
                    For i = 0 To countLoai - 1
                        Dim row = rowsLoai(i)
                        data(i, 0) = sttToanBo
                        data(i, 1) = row("HOVATEN").ToString()
                        data(i, 2) = row("NAMSINH").ToString()
                        data(i, 3) = row("CHUCVU").ToString()
                        data(i, 4) = row("DONVI").ToString()
                        data(i, 5) = row("PHANLOAI").ToString()
                        sttToanBo += 1
                    Next

                    Dim dataRange = sheet.Range($"A{currentRow}:F{currentRow + countLoai - 1}")
                    currentRow += countLoai ' KHÔNG thêm dòng trống ở đây
                    With dataRange
                        .Value = data
                        .Font.Name = tenFontMacDinh
                        .Font.Size = 14
                        .Font.Bold = False
                        .Font.Italic = False
                        .Font.Color = Color.Black
                        .Interior.Color = Color.White ' Hoặc ColorIndex = xlNone nếu muốn trắng hoàn toàn
                    End With
                Next
                ' === Thay thế "Loai" thành "Loại" trong cột F (PHANLOAI) từ hàng 10 trở xuống ===
                Dim lastRowf As Integer = sheet.Cells(sheet.Rows.Count, "F").End(Excel.XlDirection.xlUp).Row

                For r As Integer = 10 To lastRowf
                    Dim cell As Excel.Range = sheet.Cells(r, "F")
                    If Not IsNothing(cell.Value) AndAlso cell.Value.ToString().Contains("Loai") Then
                        cell.Value = cell.Value.ToString().Replace("Loai", "Loại")
                    End If
                Next

                ' Kẻ khung toàn bộ bảng từ A9:G cuối
                Dim lastRow As Integer = currentRow - 1
                With sheet.Range($"A9:G{lastRow}")
                    .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                    .Borders.Weight = Excel.XlBorderWeight.xlThin
                End With

                ' Xóa phần nội dung thừa còn sót lại phía sau nếu từng bị ghi nhầm
                Dim totalRowsToClear = sheet.Rows.Count ' Excel có thể là 65536 hoặc 1 triệu tùy phiên bản
                If currentRow < totalRowsToClear Then
                    sheet.Range($"A{currentRow}:J{totalRowsToClear}").Clear()
                End If

                wb.Save()
                wb.Close()
                excelApp.Quit()
                Marshal.ReleaseComObject(sheet)
                Marshal.ReleaseComObject(wb)
                Marshal.ReleaseComObject(excelApp)
                GC.Collect()
                GC.WaitForPendingFinalizers()
                ProgressBar1.Value = 100
                ListBox1.Items.Add("✅ Đã xuất danh sách trình ký thành công!")
                ChuyenConTroVeDongCuoiListbox1()
                ProgressBar1.Value = 0
            Catch ex As Exception
                MsgBox("Lỗi khi xuất trình ký: " & ex.Message)
            End Try
        Else
            MsgBox("Cảnh báo cơ sở dữ liệu excel đang được mở, hãy đóng và bấm nút Refesh")
            With Btn_trinhky
                .Text = oldText
                .BackColor = oldBackColor
                .ForeColor = oldForeColor
                .Enabled = oldEnabled
            End With
        End If
        With Btn_trinhky
            .Text = oldText
            .BackColor = oldBackColor
            .ForeColor = oldForeColor
            .Enabled = oldEnabled
        End With
    End Sub

    Private Sub XuLy_PhươngAn2()
        Dim oldText = Btn_trinhky.Text
        Dim oldBackColor = Btn_trinhky.BackColor
        Dim oldForeColor = Btn_trinhky.ForeColor
        Dim oldEnabled = Btn_trinhky.Enabled
        With Btn_trinhky
            .Text = "Đang xử lý..."
            .BackColor = Color.LightGreen
            .ForeColor = Color.White
            .Enabled = False
        End With
        If Com_quytac.Text <> "TRUE" Then
            Dim tieptuc = MessageBox.Show(
        "Tỷ lệ của bạn đang không đảm bảo, bạn có muốn tiếp tục quá trình xuất không?" & vbCrLf & vbCrLf &
        "Hướng dẫn:" & vbCrLf &
        "Phương thức 1: Sắp xếp theo thứ tự Loại 1, Loại 2, Loại 3, Loại 4... theo danh sách tập thể." & vbCrLf &
        "Phương thức 2: Sắp xếp theo tỷ lệ % của từng nhóm đơn vị, trong đó sắp theo Loại 1, 2, 3, 4.",
        "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If tieptuc = DialogResult.No Then
                MsgBox("Vào: Menu > Thi đua > 2. Tỷ lệ phần trăm từng đơn vị để chỉnh sửa tỷ lệ của đơn vị lại.", MsgBoxStyle.Exclamation, "Thông báo")
                With Btn_trinhky
                    .Text = oldText
                    .BackColor = oldBackColor
                    .ForeColor = oldForeColor
                    .Enabled = oldEnabled
                End With

                Exit Sub ' Dừng xuất Excel
            End If
        End If
        If Text_trangthaics2.Text = "True" Then
            Try
                ProgressBar1.Value = 0
                ProgressBar1.ForeColor = Color.Orange
                With ListBox1
                    '.Items.Clear()
                    .Items.Add("🔄 Đang xuất trình ký...")
                    .Items.Add("Thuật toán xử lý dữ liệu/ Phương thức 2")
                End With

                Dim connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
                Dim dt As New DataTable()
                Dim dtTL_DON_VI As New DataTable()
                Dim tongQuanSo As Integer = 0
                Dim danhSachDT As New DataTable()
                Dim tyleDT As New DataTable()

                Dim diachi As String = My.Settings.KhaiBaoThongTinDiaChi
                Dim ngay As String = My.Settings.KhaiBaoThongTinNgay
                Dim thang As String = My.Settings.KhaiBaoThongTinThang.PadLeft(2, "0"c)
                Dim nam As String = My.Settings.KhaiBaoThongTinNam.ToString() ' Đảm bảo không bị mất số
                Dim chihuy As String = My.Settings.KhaiBaoThongTinChiHuy
                Dim chucvu As String = My.Settings.KhaiBaoThongTinChucVu

                Dim tieuDe As String = "DANH SÁCH ĐỀ NGHỊ XÉT PHÂN LOẠI THI ĐUA THÁNG " & thang & "/" & nam

                Dim ngayText As String = If(String.IsNullOrWhiteSpace(ngay), "      ", ngay)
                Dim thangText As String = If(String.IsNullOrWhiteSpace(thang), "     ", thang)
                Dim namText As String = If(String.IsNullOrWhiteSpace(nam), "        ", nam)
                Dim ngayThangDon As String = diachi & ", ngày " & ngayText & " tháng " & thangText & " năm " & namText

                Using conn As New OleDbConnection(connectionString)
                    conn.Open()
                    ' Lấy bảng DANH_SACH
                    Dim query = "SELECT * FROM DANH_SACH"
                    Dim adapter As New OleDbDataAdapter(query, conn)
                    adapter.Fill(dt)

                    ' Lấy bảng TL_DON_VI
                    Dim query2 = "SELECT * FROM TL_DON_VI"
                    Dim adapter2 As New OleDbDataAdapter(query2, conn)
                    adapter2.Fill(dtTL_DON_VI)


                    ' Tổng quân số không có "Chua PL"
                    Dim cmd1 As New OleDbCommand("SELECT COUNT(*) FROM DANH_SACH WHERE PHANLOAI <> 'Chua PL'", conn)
                    tongQuanSo = Convert.ToInt32(cmd1.ExecuteScalar())

                    ' Lấy dữ liệu từ bảng TY_LE_PHAN_TRAM
                    Dim cmd2 As New OleDbDataAdapter("SELECT PHAN_LOAI, TY_LE, KQ_THUCTE FROM TY_LE_PHAN_TRAM", conn)
                    cmd2.Fill(tyleDT)
                End Using

                ' Danh sách đơn vị theo thứ tự
                Dim thuTuDonVi As New List(Of String) From {
            "BCH", "TTM,D2", "TCT,D2", "THC,D2", "C1,D2", "C2,D2", "C3,D2", "CCG,D2"
        }

                Dim dicTenDonVi As New Dictionary(Of String, String) From {
            {"BCH", "Bộ Chỉ huy"},
            {"TTM,D2", "Tổ Tham mưu"},
            {"TCT,D2", "Tổ Chính trị"},
            {"THC,D2", "Tổ Hậu cần"},
            {"C1,D2", "Đại đội 1"},
            {"C2,D2", "Đại đội 2"},
            {"C3,D2", "Đại đội 3"},
            {"CCG,D2", "Đại đội cơ giới"}
        }

                Dim excelApp As New Excel.Application
                Dim wb As Excel.Workbook = excelApp.Workbooks.Open(csdl_excel)
                Dim sheet As Excel.Worksheet = wb.Sheets("TRINH_KY")

                With sheet.Range("A9:XFD1048576")
                    .UnMerge()
                    .ClearContents()
                    .ClearFormats()
                End With

                Dim cacLoai As New List(Of String)
                Dim moTaLoai As New List(Of String)
                For Each row As DataRow In tyleDT.Rows
                    Dim loai As String = row("PHAN_LOAI").ToString().Trim()
                    Dim loai_ As String = row("PHAN_LOAI").ToString().Replace("Loai ", "")

                    If loai = "Chua PL" Then Continue For ' Bỏ qua Chưa PL
                    Dim tyle As Decimal = If(IsDBNull(row("TY_LE")), 0D, Convert.ToDecimal(row("TY_LE")))
                    If tyle <= 0 Then Continue For ' Bỏ nếu không có tỷ lệ

                    Dim deNghi As Integer = CInt(Math.Round(tongQuanSo * tyle / 100))

                    moTaLoai.Add($"Loại {loai_} {tyle}% = {deNghi}")
                Next

                Dim chuoiKetQua As String = $"Tổng QS {tongQuanSo} đồng chí {vbLf} (Trong đó: {String.Join("; ", moTaLoai)})"
                With sheet.Range("A7:G7")
                    .Merge()
                    .Value = chuoiKetQua
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .Font.Bold = True
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                    .WrapText = True ' Cho phép xuống dòng trong ô
                End With

                With sheet.Range("C4:G4") 'Tay Ninh, ngay ,,,,
                    .Merge()
                    .Value = ngayThangDon
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                End With

                With sheet.Range("A6:G6")
                    .Merge()
                    .Value = tieuDe
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .Font.Bold = True
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                End With
                ' Định dạng tiêu đề
                With sheet.Range("A9:G9")
                    .Value = {"STT", "Họ và tên", "Năm sinh", "Chức vụ", "Đơn vị", "Đề xuất", "Xin ý kiến"}
                    .Font.Bold = True
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                End With
                Dim currentRow As Integer = 10
                For Each dv In thuTuDonVi
                    Dim rowsDV = dt.AsEnumerable().Where(Function(r) r.Field(Of String)("DONVI") = dv).ToList()
                    If rowsDV.Count = 0 Then Continue For
                    Dim tenDV As String = Nothing
                    If Not dicTenDonVi.TryGetValue(dv, tenDV) Then
                        tenDV = dv
                    End If

                    If dv = "BCH" Then
                        ' Đếm số lượng theo PHANLOAI
                        Dim demLoai As New Dictionary(Of String, Integer) From {
                            {"Loai 1", 0},
                            {"Loai 2", 0},
                            {"Loai 3", 0},
                            {"Loai 4", 0}
                        }

                        For Each r In rowsDV
                            Dim loai = r("PHANLOAI").ToString().Trim()
                            If demLoai.ContainsKey(loai) Then
                                demLoai(loai) += 1
                            End If
                        Next

                        Dim duKien As String = ""
                        Dim TQSBCH As Integer = rowsDV.Count
                        Dim SoLoai1 As Integer = 0
                        Dim SoLoai2 As Integer = 0
                        Dim SoLoai3 As Integer = 0

                        Select Case My.Settings.PhanLoaiTapTheD2
                            Case "Loại 1"
                                SoLoai1 = Math.Round(TQSBCH * 0.75)
                                SoLoai2 = TQSBCH - SoLoai1
                                duKien &= "Loại 1: " & SoLoai1 & " đồng chí " & "Loại 2: " & SoLoai2 & " đồng chí"
                            Case "Loại 2"
                                SoLoai1 = Math.Round(TQSBCH * 0.5)
                                SoLoai2 = TQSBCH - SoLoai1
                                duKien &= "Loại 1: " & SoLoai1 & " đồng chí " & "Loại 2: " & SoLoai2 & " đồng chí"
                            Case Else
                                SoLoai2 = Math.Round(TQSBCH / 2)
                                SoLoai3 = TQSBCH - SoLoai2
                                duKien &= "Loại 2: " & SoLoai2 & " đồng chí " & "Loại 3: " & SoLoai3 & " đồng chí"
                        End Select

                        ' Tiêu đề đặc biệt cho BCH
                        sheet.Range("A" & currentRow & ":G" & currentRow).Merge()
                        With sheet.Range("A" & currentRow & ":G" & currentRow)
                            .Font.Bold = True
                            .Font.Size = 13
                            .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                        End With
                        sheet.Range("A" & currentRow).Value = $"BCH Tiểu đoàn {rowsDV.Count.ToString().PadLeft(2, "0"c)} đồng chí (Dự kiến {duKien})"
                        currentRow += 1

                        ' In danh sách không phân loại
                        Dim stt_bch As Integer = 1
                        For Each r In rowsDV
                            With sheet
                                .Cells(currentRow, 1).Value = stt_bch
                                .Cells(currentRow, 2).Value = r("HOVATEN")
                                .Cells(currentRow, 3).Value = "'" & r("NAMSINH")
                                .Cells(currentRow, 4).Value = r("CHUCVU")
                                .Cells(currentRow, 5).Value = r("DONVI")
                                .Cells(currentRow, 6).Value = ""
                                .Cells(currentRow, 7).Value = ""
                            End With
                            currentRow += 1
                            stt_bch += 1
                        Next

                    Else
                        ' Xử lý đơn vị bình thường
                        sheet.Range("A" & currentRow & ":G" & currentRow).Merge()
                        With sheet.Range("A" & currentRow & ":G" & currentRow)
                            .Font.Bold = True
                            .Font.Size = 13
                            .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                            .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                        End With
                        sheet.Range("A" & currentRow).Value = tenDV & " (" & rowsDV.Count & " đồng chí)"
                        currentRow += 1

                        Dim stt_dv As Integer = 1

                        For Each loai In {"1", "2", "3", "4"}
                            Dim rowsLoai = rowsDV.Where(Function(r) r.Field(Of String)("PHANLOAI") = "Loai " & loai).ToList()
                            If rowsLoai.Count = 0 Then Continue For

                            ' Lấy phần trăm từ TL_DON_VI
                            Dim tlRow = dtTL_DON_VI.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("DON_VI") = dv)
                            Dim phanTram As String = "0"
                            If tlRow IsNot Nothing Then
                                Dim colName As String = "TL_LOAI_" & loai
                                If dtTL_DON_VI.Columns.Contains(colName) Then
                                    phanTram = tlRow.Field(Of Object)(colName).ToString()
                                End If
                            End If

                            ' In tiêu đề loại
                            With sheet
                                .Range("A" & currentRow & ":G" & currentRow).Merge()
                                .Range("A" & currentRow).Value = $"Loại {loai}: {rowsLoai.Count} đồng chí đạt {phanTram}%"
                                .Range("A" & currentRow).Font.Italic = True
                                .Range("A" & currentRow).Font.Underline = False
                                .Range("A" & currentRow).Font.Bold = True
                                .Range("A" & currentRow & ":G" & currentRow).Merge()
                            End With
                            currentRow += 1

                            For Each r In rowsLoai
                                With sheet
                                    .Cells(currentRow, 1).Value = stt_dv
                                    .Cells(currentRow, 2).Value = r("HOVATEN")
                                    .Cells(currentRow, 2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                                    .Cells(currentRow, 3).Value = "'" & r("NAMSINH")
                                    .Cells(currentRow, 4).Value = r("CHUCVU")
                                    .Cells(currentRow, 5).Value = r("DONVI")
                                    .Cells(currentRow, 6).Value = Replace(r("PHANLOAI"), "PHANLOAI", "Đề xuất")
                                    .Cells(currentRow, 7).Value = ""
                                End With

                                ' Nếu loại = "1" thì in đậm và đổi màu chữ cả dòng người đó
                                If loai = "1" Then
                                    Dim rangeRow = sheet.Range("A" & currentRow & ":G" & currentRow)
                                    rangeRow.Font.Bold = True
                                    rangeRow.Font.Italic = False
                                    rangeRow.Font.Color = RGB(0, 112, 192) ' Màu chữ xanh dương
                                End If

                                currentRow += 1
                                stt_dv += 1
                            Next
                        Next
                    End If
                Next
                With sheet.Range("A9:G" & currentRow - 1)
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                End With
                With sheet.Range("A8:G8")
                    .Merge()
                    .Font.Name = tenFontMacDinh
                    .Font.Size = 12
                    .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                    .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                End With
                sheet.Range("B10:B" & currentRow - 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                wb.Save()
                wb.Close()
                excelApp.Quit()
                Marshal.ReleaseComObject(sheet)
                Marshal.ReleaseComObject(wb)
                Marshal.ReleaseComObject(excelApp)
                GC.Collect()
                GC.WaitForPendingFinalizers()
                ProgressBar1.Value = 100
                ListBox1.Items.Add("✅ Đã xuất danh sách trình ký thành công!")
                ChuyenConTroVeDongCuoiListbox1()
                GhiNhatKy("Tao danh sach Trinh ky thanh cong")
                ProgressBar1.Value = 0
            Catch ex As Exception
                MsgBox("Lỗi khi xuất trình ký: " & ex.Message)
            End Try
        Else
            MsgBox("Cảnh báo cơ sở dữ liệu excel đang được mở, hãy đóng và bấm nút Refesh")
            With Btn_trinhky
                .Text = oldText
                .BackColor = oldBackColor
                .ForeColor = oldForeColor
                .Enabled = oldEnabled
            End With
        End If
        With Btn_trinhky
            .Text = oldText
            .BackColor = oldBackColor
            .ForeColor = oldForeColor
            .Enabled = oldEnabled
        End With
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Try
            Dim frm13 As Form13 = Nothing
            ' Tìm Form13 đã mở chưa
            For Each frm As Form In Application.OpenForms
                If TypeOf frm Is Form13 AndAlso Not frm.IsDisposed Then
                    frm13 = CType(frm, Form13)
                    Exit For
                End If
            Next
            If frm13 IsNot Nothing Then
                ' Form đã mở, cố gắng hiện lên trên cùng
                Try
                    frm13.BringToFront
                    frm13.Activate
                Catch ex As Exception
                    ' Nếu có lỗi thì có thể log hoặc bỏ qua
                End Try
            Else
                ' Tạo mới form và hiển thị
                frm13 = New Form13
                frm13.Show
                ChuyenConTroVeDongCuoiListbox1
                GhiNhatKy("Goi cai dat tu Trang Chu")
            End If
        Catch ex As Exception
            ' Bắt lỗi chung, tránh ứng dụng bị crash
            MessageBox.Show("Có lỗi xảy ra khi mở Form cài đặt: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Btn_xuattep_Click(sender As Object, e As EventArgs) Handles Btn_xuattep.Click
        ' Lưu trạng thái ban đầu của nút
        Dim originalBackColor = Btn_xuattep.BackColor
        Dim originalForeColor = Btn_xuattep.ForeColor
        Dim originalText = Btn_xuattep.Text
        ' Cập nhật giao diện nút khi xử lý
        With Btn_xuattep
            .BackColor = Color.LimeGreen ' Nền xanh lá cây
            .ForeColor = Color.White
            .Text = "Đang xử lý..."
            .Enabled = False
            .Refresh()
        End With
        Try
            ' Khởi tạo và hiển thị Form16
            Dim f As New Form16 With {
            .StartPosition = FormStartPosition.CenterScreen
        }
            ' Khi form đóng thì khôi phục lại trạng thái nút
            AddHandler f.FormClosed, Sub()
                                         With Btn_xuattep
                                             .BackColor = originalBackColor
                                             .ForeColor = originalForeColor
                                             .Text = originalText
                                             .Enabled = True
                                         End With
                                     End Sub

            f.Show() ' hoặc f.ShowDialog() nếu muốn chặn form chính
            GhiNhatKy("Goi trinh xuat tep")
            ListBox1.Items.Add("Goi chuong trinh xuat tep")
            ChuyenConTroVeDongCuoiListbox1()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Nếu có lỗi, khôi phục lại trạng thái nút ngay lập tức
            With Btn_xuattep
                .BackColor = originalBackColor
                .ForeColor = originalForeColor
                .Text = originalText
                .Enabled = True
            End With
        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        ' Gọi form đăng nhập và kiểm tra kết quả
        Dim frmDangNhap As New Form9
        Dim result = frmDangNhap.ShowDialog
        If result <> DialogResult.OK Then
            GhiNhatKy("Truy cap vao co so du lieu khong thanh cong!")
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


End Class