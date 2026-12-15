Imports System.IO
Imports System.IO.Compression
Imports Microsoft.Office.Interop
Imports System.Runtime.InteropServices

Module modulecsdl
    ' Biến toàn cục lưu đường dẫn CSDL
    Public csdlaccesschinh As String = ""
    Public csdlaccessphu As String = ""
    Public csdl_excel As String = ""

    ' Xác định đường dẫn CSDL khi khởi động
    Public Sub KiemTraVaKhoiDongCSDL()
        ' Đây là code đúng
        Dim thuMucChinh As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_1")
        Dim thuMucDuPhong As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_2")

        csdlaccesschinh = Path.Combine(thuMucChinh, "csdlaccesschinh.accdb")
        csdlaccessphu = Path.Combine(thuMucChinh, "csdlaccessphu.accdb")
        csdl_excel = Path.Combine(thuMucChinh, "csdl_excel.xlsx")

        Dim ketNoiChuoi As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh

    End Sub

    ' Kiểm tra và phục hồi tệp nếu bị lỗi hoặc không tồn tại
    Public Sub KiemTraVaPhucHoi(duongDanChinh As String, duongDanDuPhong As String)
        Try
            ' Nếu file chính không tồn tại hoặc lỗi mở, thì copy từ dự phòng
            If Not File.Exists(duongDanChinh) Then
                If File.Exists(duongDanDuPhong) Then
                    File.Copy(duongDanDuPhong, duongDanChinh, True)
                Else
                    ''  MessageBox.Show("Không tìm thấy file dự phòng: " & duongDanDuPhong, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi phục hồi CSDL: " & ex.Message)
        End Try
    End Sub
    Private Sub DongFileNeuDangMo(duongDan As String)
        Try
            If IsFileOpen(duongDan) Then
                ' Tìm kiếm tiến trình liên quan đến MS Access
                Dim processList() As Process = Process.GetProcessesByName("MSACCESS")
                For Each proc As Process In processList
                    ' Kiểm tra nếu tệp MS Access đang mở
                    If proc.MainWindowTitle.Contains(duongDan) Then
                        ' Giết tiến trình MS Access nếu cần
                        proc.Kill()
                    End If
                Next
            End If
        Catch ex As Exception
            ' Ghi log nếu cần
            MessageBox.Show("Lỗi khi đóng file đang mở: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' Kiểm tra xem tệp có bị lỗi không
    Private Function IsFileCorrupt(filePath As String) As Boolean
        Try
            If filePath.EndsWith(".xlsx") Then
                Dim fileInfo As New FileInfo(filePath)
                Return fileInfo.IsReadOnly
            Else
                Return False
            End If
        Catch ex As Exception
            Return True
        End Try
    End Function

    ' Kiểm tra xem tệp có đang mở không
    Private Function IsFileOpen(filePath As String) As Boolean
        Try
            Using fs As FileStream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                fs.Close()
                Return False ' Không mở
            End Using
        Catch ex As IOException
            Return True ' Đang mở
        End Try
    End Function

    ' Sao lưu dữ liệu khi thoát
    Public Sub SaoLuuDuLieu()
        Try
            Dim thuMucChinh As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_1")
            Dim thuMucBackupTam As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_backup")
            Dim thuMucDuPhong As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_2")

            ' Xóa thư mục backup tạm nếu tồn tại
            If Directory.Exists(thuMucBackupTam) Then
                Directory.Delete(thuMucBackupTam, True)
            End If

            ' Sao chép csdl_system_1 sang thư mục tạm
            DirectoryCopy(thuMucChinh, thuMucBackupTam, True)

            ' Xóa thư mục csdl_system_2 nếu tồn tại
            If Directory.Exists(thuMucDuPhong) Then
                Directory.Delete(thuMucDuPhong, True)
            End If

            ' Đổi tên thư mục backup tạm thành csdl_system_2
            Directory.Move(thuMucBackupTam, thuMucDuPhong)

        Catch ex As Exception
            ' Ghi log nếu cần
        End Try
    End Sub

    ' Hàm sao chép thư mục
    Private Sub DirectoryCopy(sourceDir As String, destDir As String, copySubDirs As Boolean)
        Dim dir As New DirectoryInfo(sourceDir)
        Dim dirs As DirectoryInfo() = dir.GetDirectories()

        ' Tạo thư mục đích nếu chưa tồn tại
        If Not Directory.Exists(destDir) Then
            Directory.CreateDirectory(destDir)
        End If

        ' Sao chép tất cả các file trong thư mục nguồn
        Dim files As FileInfo() = dir.GetFiles()
        For Each file As FileInfo In files
            Dim tempPath As String = Path.Combine(destDir, file.Name)
            file.CopyTo(tempPath, True)
        Next

        ' Sao chép thư mục con nếu copySubDirs = True
        If copySubDirs Then
            For Each subdir As DirectoryInfo In dirs
                Dim tempPath As String = Path.Combine(destDir, subdir.Name)
                DirectoryCopy(subdir.FullName, tempPath, copySubDirs)
            Next
        End If
    End Sub


    Public Sub KiemTraVaPhucHoiTephoTro()
        Try
            ' Đường dẫn thư mục ứng dụng
            Dim duongDanGoc As String = Application.StartupPath

            ' Thư mục nguồn chứa file gốc
            Dim thuMucNguon As String = Path.Combine(duongDanGoc, "System.Data.Microsoft")
            ' Thư mục đích cần kiểm tra
            Dim thuMucDich As String = Path.Combine(duongDanGoc, "csdl_ho_tro")

            ' Danh sách các file cần sao chép
            Dim danhSachTep As String() = {"hotro1.dll", "hotro2.dll"}

            ' Tạo thư mục đích nếu chưa có
            If Not Directory.Exists(thuMucDich) Then
                Directory.CreateDirectory(thuMucDich)
            End If

            ' Duyệt từng tệp cần copy
            For Each tenTep In danhSachTep
                Dim tepDich As String = Path.Combine(thuMucDich, tenTep)
                Dim tepNguon As String = Path.Combine(thuMucNguon, tenTep)

                If Not File.Exists(tepDich) Then
                    If File.Exists(tepNguon) Then
                        File.Copy(tepNguon, tepDich, True)
                    Else
                        Debug.WriteLine("Không tìm thấy file nguồn: " & tepNguon)
                    End If
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Lỗi kiểm tra/copy file hỗ trợ: " & ex.Message)
        End Try
    End Sub
End Module


