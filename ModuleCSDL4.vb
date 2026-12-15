Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Diagnostics
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Module ModuleCSDL4

    Private ReadOnly BackupFolder As String = "System.Data.Microsoft" ' Thư mục chứa các tệp dự phòng  
    Private ReadOnly SystemFolder1 As String = "csdl_system_1"
    Private ReadOnly SystemFolder2 As String = "csdl_system_2"

    ' Danh sách file cần khôi phục: file .dll đổi tên thành .accdb hoặc .xlsx  
    Private ReadOnly DatabaseFiles As New Dictionary(Of String, String) From {
        {"csdlacc1.dll", "csdlaccesschinh.accdb"},
        {"csdlacc2.dll", "csdlaccessphu.accdb"},
        {"csdl_exc.dll", "csdl_excel.xlsx"}
    }

    ' Hàm đảm bảo thư mục tồn tại  
    Private Sub EnsureDirectoryExists(folderPath As String)
        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If
    End Sub

    Private Sub CloseAccessProcesses()
        For Each p As Process In Process.GetProcessesByName("MSACCESS")
            Try
                p.Kill()  ' Dừng tiến trình
                p.WaitForExit() ' Đảm bảo tiến trình đã thoát
            Catch ex As Exception
                ' Bỏ qua nếu không thể dừng tiến trình
            End Try
        Next
    End Sub

    ' Hàm chính: khôi phục từ backup và khởi động lại app  
    ' Cập nhật tệp sao lưu vào hệ thống mà không cần xóa thư mục
    Public Sub RestoreBackup()
        Try
            ' Đóng tất cả các tiến trình Access (nếu cần)
            CloseAccessProcesses()

            ' 🟢 2. Ghi đè tệp vào thư mục hệ thống
            Dim progressStep As Integer = 80 / DatabaseFiles.Count
            Dim currentProgress As Integer = 60
            For Each entry In DatabaseFiles
                Dim sourceFile As String = Path.Combine(BackupFolder, entry.Key) ' Tệp `.dll` dự phòng
                Dim destFile1 As String = Path.Combine(SystemFolder1, entry.Value) ' Đổi lại tên gốc
                Dim destFile2 As String = Path.Combine(SystemFolder2, entry.Value)

                ' Kiểm tra nếu tệp nguồn tồn tại thì ghi đè lên tệp đích
                If File.Exists(sourceFile) Then
                    File.Copy(sourceFile, destFile1, True) ' Ghi đè lên tệp trong thư mục system 1
                    File.Copy(sourceFile, destFile2, True) ' Ghi đè lên tệp trong thư mục system 2
                End If
                currentProgress += progressStep
            Next

            ' 🟢 3. Bỏ qua hai bảng MAT_KHAU và ADMIN khi khôi phục
            SkipTablesDuringRestore()

            'MessageBox.Show("Đã cập nhật dữ liệu sao lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Lỗi khi khôi phục CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm bỏ qua bảng MAT_KHAU và ADMIN khi khôi phục dữ liệu
    Private Sub SkipTablesDuringRestore()
        Try
            ' Cập nhật file csdlaccesschinh.accdb
            Dim connString1 As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Path.Combine(SystemFolder1, "csdlaccesschinh.accdb")
            Using conn1 As New OleDbConnection(connString1)
                conn1.Open()
                Dim cmd1 As New OleDbCommand("DELETE FROM MAT_KHAU", conn1) ' Xóa bảng MAT_KHAU
                cmd1.ExecuteNonQuery()
                conn1.Close()
            End Using

            ' Cập nhật file csdlaccessphu.accdb
            Dim connString2 As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Path.Combine(SystemFolder2, "csdlaccessphu.accdb")
            Using conn2 As New OleDbConnection(connString2)
                conn2.Open()
                Dim cmd2 As New OleDbCommand("DELETE FROM ADMIN", conn2) ' Xóa bảng ADMIN
                cmd2.ExecuteNonQuery()
                conn2.Close()
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi khi bỏ qua các bảng trong quá trình khôi phục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm mạnh mẽ: xóa thư mục chứa Excel nếu đang bị khóa  
    Public Sub XoaThuMucChuaExcelKhongThongBao()
        Try
            Dim excelPath As String = Path.Combine(Application.StartupPath, "csdl_system_1", "csdl_excel.xlsx")
            If Not File.Exists(excelPath) Then Exit Sub

            Dim thuMucExcel As String = Path.GetDirectoryName(excelPath)

            ' Đóng tất cả tiến trình Excel  
            For Each p As Process In Process.GetProcessesByName("EXCEL")
                Try
                    p.Kill()
                    p.WaitForExit()
                Catch
                    ' Bỏ qua lỗi  
                End Try
            Next

            ' Xóa thư mục chứa Excel  
            ForceDeleteFolder(thuMucExcel)

        Catch
            ' Không thông báo lỗi  
        End Try
    End Sub

    ' Hàm xóa mạnh thư mục, bỏ qua file ReadOnly  
    Public Sub ForceDeleteFolder(folderPath As String)
        Try
            If Not Directory.Exists(folderPath) Then Exit Sub

            For Each filePath In Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories)
                Try
                    Dim attr As FileAttributes = File.GetAttributes(filePath)
                    If (attr And FileAttributes.ReadOnly) = FileAttributes.ReadOnly Then
                        File.SetAttributes(filePath, attr And Not FileAttributes.ReadOnly)
                    End If
                    DeleteFileWithRetry(filePath)
                Catch
                    ' Bỏ qua lỗi  
                End Try
            Next

            Directory.Delete(folderPath, True)
        Catch
            ' Bỏ qua lỗi  
        End Try
    End Sub

    ' Xóa file, thử lại nếu bị lỗi  
    Private Sub DeleteFileWithRetry(filePath As String)
        Dim retries As Integer = 5
        For attempt As Integer = 1 To retries
            Try
                File.Delete(filePath)
                Exit For
            Catch
                Thread.Sleep(300)
            End Try
        Next
    End Sub

End Module
