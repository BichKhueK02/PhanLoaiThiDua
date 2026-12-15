Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Diagnostics
Imports System.Windows.Forms

Public Module ModuleCSDL2

    Private ReadOnly BackupFolder As String = "csdlbackup"
    Private ReadOnly SystemFolder1 As String = "csdl_system_1"
    Private ReadOnly SystemFolder2 As String = "csdl_system_2"

    Private ReadOnly DatabaseFiles As New Dictionary(Of String, String) From {
        {"csdlacc1.mdf", "csdlaccesschinh.accdb"},
        {"csdlacc2.mdf", "csdlaccessphu.accdb"},
        {"csdl_exc.mdf", "csdl_excel.xlsx"}
    }

    Public Sub KhoiphucCSDLsys()
        Try
            ' Tạo thư mục nếu chưa tồn tại
            If Not Directory.Exists(SystemFolder1) Then Directory.CreateDirectory(SystemFolder1)
            If Not Directory.Exists(SystemFolder2) Then
                MessageBox.Show("Không tìm thấy thư mục SystemFolder2 để khôi phục!", "Thiếu thư mục", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            For Each entry In DatabaseFiles
                Dim mdfFile As String = entry.Key
                Dim finalFileName As String = entry.Value

                Dim destPath As String = Path.Combine(SystemFolder1, finalFileName)
                Dim backupPath As String = Path.Combine(SystemFolder2, finalFileName)
                Dim needRestore As Boolean = False

                ' Kiểm tra tệp trong SystemFolder1 có lỗi không
                If Not File.Exists(destPath) Then
                    needRestore = True
                Else
                    Try
                        Using fs As FileStream = File.Open(destPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                        End Using
                    Catch
                        needRestore = True
                    End Try
                End If

                If needRestore Then
                    Dim restored As Boolean = False

                    ' Thử phục hồi từ system 2
                    If File.Exists(backupPath) Then
                        Try
                            File.Copy(backupPath, destPath, True)
                            restored = True
                        Catch
                            restored = False
                        End Try
                    End If

                    ' Nếu thất bại, thử từ thư mục dự phòng
                    If Not restored Then
                        Dim sourceFromBackup As String = Path.Combine(BackupFolder, mdfFile)
                        If File.Exists(sourceFromBackup) Then
                            Try
                                File.Copy(sourceFromBackup, destPath, True)
                            Catch ex As Exception
                                MessageBox.Show($"Lỗi khi khôi phục từ dự phòng: {ex.Message}", "Lỗi sao chép", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End Try
                        Else
                            MessageBox.Show($"Không tìm thấy {mdfFile} trong thư mục dự phòng để khôi phục!", "Thiếu tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Lỗi hệ thống khi kiểm tra và khôi phục CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub RestoreBackup()
        Try
            CloseAccessProcesses()
            For Each entry In DatabaseFiles
                Dim mdfFile As String = entry.Key
                Dim finalName As String = entry.Value

                Dim sourceFile As String = Path.Combine(BackupFolder, mdfFile)
                Dim destFile1 As String = Path.Combine(SystemFolder1, finalName)
                Dim destFile2 As String = Path.Combine(SystemFolder2, finalName)

                If File.Exists(sourceFile) Then
                    Try
                        File.Copy(sourceFile, destFile1, True)
                        File.Copy(sourceFile, destFile2, True)
                    Catch ex As Exception
                        MessageBox.Show($"Lỗi sao chép {mdfFile} từ backup: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Lỗi khi khôi phục CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CloseAccessProcesses()
        For Each p As Process In Process.GetProcessesByName("MSACCESS")
            Try
                p.Kill()
                p.WaitForExit()
            Catch
            End Try
        Next
    End Sub

    Public Sub XoaThuMucChuaExcelKhongThongBao()
        Try
            Dim excelPath As String = Path.Combine(Application.StartupPath, "csdl_system_1", "csdl_excel.xlsx")
            If Not File.Exists(excelPath) Then Exit Sub
            Dim thuMucExcel As String = Path.GetDirectoryName(excelPath)
            For Each p As Process In Process.GetProcessesByName("EXCEL")
                Try
                    p.Kill()
                    p.WaitForExit()
                Catch
                End Try
            Next
            ForceDeleteFolder(thuMucExcel)
        Catch
        End Try
    End Sub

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
                End Try
            Next
            Directory.Delete(folderPath, True)
        Catch
        End Try
    End Sub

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
