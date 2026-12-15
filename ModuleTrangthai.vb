Imports System.IO
Imports System.Runtime.InteropServices
Imports Microsoft.Office.Interop

Module ModuleTrangthai
    ' Đường dẫn đến các tệp CSDL
    Public csdlAccess As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_1", "csdlaccesschinh.accdb")
    Public ktcsdlAccessphu As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_1", "csdlaccessphu.accdb")
    Public csdlExcel As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_1", "csdl_excel.xlsx")
    ' Kiểm tra trạng thái của các tệp CSDL và cập nhật vào TextBox
    Public Sub KiemTraTrangThaiCSDL(ByVal TrangthaiCS1 As TextBox, ByVal TrangthaiCS2 As TextBox, ByVal TrangthaiCS3 As TextBox)
        ' Kiểm tra trạng thái của CSDL Access
        If KiemTraFile(csdlAccess) Then
            TrangthaiCS1.Text = "True"
        Else
            TrangthaiCS1.Text = "False"
        End If
        If KiemTraFile(ktcsdlAccessphu) Then
            TrangthaiCS3.Text = "True"
        Else
            TrangthaiCS3.Text = "False"
        End If
        ' Kiểm tra trạng thái của CSDL Excel
        If KiemTraFile(csdlExcel) Then
            TrangthaiCS2.Text = "True"
        Else
            TrangthaiCS2.Text = "False"
        End If
    End Sub

    ' Kiểm tra trạng thái của tệp (tồn tại, không phải ReadOnly và không bị mở)
    Public Function KiemTraFile(ByVal duongDan As String) As Boolean
            Try
                Dim fileInfo As New FileInfo(duongDan)

                ' Kiểm tra tệp có tồn tại, không phải ReadOnly và không bị mở
                If fileInfo.Exists AndAlso Not fileInfo.IsReadOnly AndAlso Not IsFileOpen(duongDan) Then
                    Return True
                End If
            Catch ex As Exception
                ' Nếu có lỗi hoặc tệp không tồn tại, trả về False
                Return False
            End Try
            Return False
        End Function

    ' Kiểm tra xem tệp có đang mở hay không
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


End Module
