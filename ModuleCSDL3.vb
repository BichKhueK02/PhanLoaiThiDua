Imports System.IO

Public Module ModuleCSDL3

    ' Đường dẫn các thư mục hệ thống
    Private ReadOnly BackupFolder As String = "csdlbackup"
    Private ReadOnly SystemFolder1 As String = "csdl_system_1"
    Private ReadOnly SystemFolder2 As String = "csdl_system_2"

    ' Biến đánh dấu sao lưu sau khi thoát
    Public NeedBackupOnExit As Boolean = False

    ' Danh sách tên tệp và tên sao lưu
    Private ReadOnly DatabaseFiles As New Dictionary(Of String, String) From {
        {"csdlaccesschinh.accdb", "csdlacc1.mdf"},
        {"csdlaccessphu.accdb", "csdlacc2.mdf"},
        {"csdl_excel.xlsx", "csdl_exc.mdf"}
    }
    Private Sub EnsureFolderExists(path As String)
        If Not Directory.Exists(path) Then Directory.CreateDirectory(path)
    End Sub

    Private Function IsFileUsable(filePath As String) As Boolean
        Try
            If Not File.Exists(filePath) Then Return False
            Using fs As FileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
            End Using
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Function SafeCopyFile(sourcePath As String, destinationPath As String) As Boolean
        Try
            If Not File.Exists(sourcePath) Then Return False
            If Not IsFileUsable(sourcePath) Then Return False
            File.Copy(sourcePath, destinationPath, True)
            Return True
        Catch
            Return False
        End Try
    End Function

    ' Sub chính để sao lưu vào thư mục csdlbackup
    Public Sub SaoluuCSDLsys()
        Try
            EnsureFolderExists(BackupFolder)
            Dim thongbao As String = ""

            For Each kv In DatabaseFiles
                Dim tenGoc As String = kv.Key
                Dim tenBackup As String = kv.Value
                Dim file1 As String = Path.Combine(SystemFolder1, tenGoc)
                Dim file2 As String = Path.Combine(SystemFolder2, tenGoc)
                Dim fileBackup As String = Path.Combine(BackupFolder, tenBackup)
                Dim daSaoLuu As Boolean = False
                If SafeCopyFile(file1, fileBackup) Then
                    thongbao &= $"Da sao luu {tenGoc} tu csdl_system_1.{vbCrLf}"
                    daSaoLuu = True
                ElseIf SafeCopyFile(file2, fileBackup) Then
                    thongbao &= $"Loi file {tenGoc} trong csdl_system_1. Sao luu tu csdl_system_2.{vbCrLf}"
                    thongbao &= $"He thong se tu dong sao luu co so du lieu khi ban khoi dong lai ung dung.{vbCrLf}"
                    daSaoLuu = True
                Else
                    thongbao &= $"Khong the sao luu {tenGoc} tu ca 2 nguon.{vbCrLf}"
                End If
                ' Nếu file chính không sao lưu được, đánh dấu cờ
                If tenGoc = "csdlaccesschinh.accdb" AndAlso Not daSaoLuu Then
                    NeedBackupOnExit = True
                End If
            Next
            ' Ghi log nội bộ thay vì hiển thị MessageBox
            GhiNhatKy("[SaoluuCSDLsys] Kết quả sao lưu:" & vbCrLf & thongbao)
        Catch ex As Exception
            ' Ghi lỗi vào nhật ký thay vì MessageBox
            GhiNhatKy("[SaoluuCSDLsys] Lỗi: " & ex.Message)
        End Try
    End Sub

    ' Sao lưu tất cả từ csdl_system_1 → csdl_system_2 khi thoát ứng dụng
    Public Sub BackupSauKhiThoat()
        Try
            EnsureFolderExists(SystemFolder2)
            For Each kv In DatabaseFiles
                Dim tenGoc As String = kv.Key
                Dim fileNguon As String = Path.Combine(SystemFolder1, tenGoc)
                Dim fileDich As String = Path.Combine(SystemFolder2, tenGoc)
                If File.Exists(fileNguon) AndAlso IsFileUsable(fileNguon) Then
                    File.Copy(fileNguon, fileDich, True)
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub

End Module
