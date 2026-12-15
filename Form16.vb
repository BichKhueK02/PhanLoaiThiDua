Imports Microsoft.Office.Interop
Imports System.IO

Public Class Form16
    Private Sub Form16_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog ' Không cho phép thay đổi kích thước
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        Check_mopdf.Checked = My.Settings.OpenPDF
        CheckBox2_taoexcel.Checked = My.Settings.CheckBox2_TaoExcel
        Text_duongdanexcel.Text = My.Settings.duongdanexcel
        Text_duongdanpdf.Text = My.Settings.duongdanpdf
        CapNhatMauNenCacNutDuongDan()
    End Sub
    Private Sub Btn_taopdf_Click(sender As Object, e As EventArgs) Handles Btn_taopdf.Click
        With Btn_taopdf
            .Text = "Đang xử lý..."
            .BackColor = Color.LightGreen
            .Enabled = False
        End With
        Dim excelApp As New Excel.Application
        Dim workbook As Excel.Workbook = Nothing
        Dim pdfPath As String = ""
        Try
            ' Kiểm tra đường dẫn xuất PDF
            If String.IsNullOrEmpty(Text_duongdanpdf.Text) OrElse Not Directory.Exists(Text_duongdanpdf.Text) Then
                MessageBox.Show("Vui lòng chọn đường dẫn hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Try
            End If
            ' Kiểm tra file Excel
            If Not File.Exists(csdl_excel) Then
                MessageBox.Show("Tệp Excel không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Try
                Exit Sub
            End If
            ' Mở workbook
            workbook = excelApp.Workbooks.Open(csdl_excel, ReadOnly:=False)
            ' Gợi ý chọn sheet
            Dim danhSachSheets As String = "Chọn Sheet để xuất PDF:" & vbCrLf
            For i = 1 To workbook.Sheets.Count
                danhSachSheets &= i.ToString & ". " & workbook.Sheets(i).Name & vbCrLf
            Next
            Dim chon As String = InputBox(danhSachSheets, "Chọn Sheet", "1")
            If String.IsNullOrWhiteSpace(chon) OrElse Not IsNumeric(chon) _
            OrElse CInt(chon) < 1 OrElse CInt(chon) > workbook.Sheets.Count Then
                MessageBox.Show("Lựa chọn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Try
                Exit Sub
            End If
            ' Lấy sheet và đường dẫn PDF
            Dim sheet As Excel.Worksheet = workbook.Sheets(CInt(chon))
            Dim tenSheet As String = sheet.Name
            Dim fileName As String = Path.GetFileNameWithoutExtension(csdl_excel)
            pdfPath = Path.Combine(Text_duongdanpdf.Text, $"{fileName}_{tenSheet}.pdf")
            ' Xuất PDF
            sheet.ExportAsFixedFormat(Type:=Excel.XlFixedFormatType.xlTypePDF, Filename:=pdfPath)
            ' Mở File Explorer và chọn file nếu được yêu cầu
            If Check_mopdf.Checked AndAlso File.Exists(pdfPath) Then
                Process.Start("explorer.exe", "/select,""" & pdfPath & """")
            End If
            GhiNhatKy("Tao file .pdf")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tạo PDF: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If workbook IsNot Nothing Then workbook.Close(False)
            excelApp.Quit()
            ReleaseObjectz(workbook)
            ReleaseObjectz(excelApp)
            ' Trả lại giao diện nút
            With Btn_taopdf
                .Text = "Tạo file PDF"
                .BackColor = SystemColors.Control
                .Enabled = True
            End With
        End Try
    End Sub
    Private Sub ReleaseObjectz(ByRef obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
        Catch
        Finally
            obj = Nothing
            GC.Collect()
        End Try
    End Sub
    Private Sub Check_mopdf_CheckedChanged(sender As Object, e As EventArgs)
        My.Settings.OpenPDF = Check_mopdf.Checked
        My.Settings.Save()
    End Sub
    Private Sub CheckBox2_taoexcel_CheckedChanged(sender As Object, e As EventArgs)
        My.Settings.CheckBox2_TaoExcel = CheckBox2_taoexcel.Checked
        My.Settings.Save() ' Lưu cài đặt vào file Settings
    End Sub
    Private Sub Btn_taofilexcel_Click_1(sender As Object, e As EventArgs) Handles Btn_taofilexcel.Click
        With Btn_taofilexcel
            .Text = "Đang xử lý..."
            .BackColor = Color.LightGreen
            .Enabled = False
        End With
        ' Kiểm tra tệp gốc
        If String.IsNullOrEmpty(csdl_excel) OrElse Not File.Exists(csdl_excel) Then
            MessageBox.Show("Chưa có đường dẫn file Excel gốc (csdl_excel)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GoTo KetThuc
        End If
        ' Kiểm tra thư mục đích
        Dim thuMucDich = Text_duongdanexcel.Text.Trim
        If String.IsNullOrEmpty(thuMucDich) OrElse Not Directory.Exists(thuMucDich) Then
            MessageBox.Show("Vui lòng chọn thư mục hợp lệ để lưu file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            GoTo KetThuc
        End If
        ' Tạo tên và đường dẫn file mới
        Dim thangNam = Date.Now.ToString("MM.yyyy")
        Dim tenFile = $"DANH SACH PHAN LOAI THI DUA D2 THANG {thangNam}.xlsx"
        Dim duongDanMoi = Path.Combine(thuMucDich, tenFile)
        ' Xoá file cũ nếu đã tồn tại
        If File.Exists(duongDanMoi) Then
            Try
                File.Delete(duongDanMoi)
            Catch ex As Exception
                MessageBox.Show("Không thể xoá tệp cũ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GoTo KetThuc
            End Try
        End If
        ' Sao chép tệp mới
        Try
            File.Copy(csdl_excel, duongDanMoi)
        Catch ex As Exception
            MessageBox.Show("Không thể sao chép file: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GoTo KetThuc
        End Try
        ' Xử lý Excel
        Dim app As New Excel.Application
        Dim wbMoi As Excel.Workbook = Nothing
        Try
            app.DisplayAlerts = False
            wbMoi = app.Workbooks.Open(duongDanMoi)
            ' Xoá sheet KHAI_BAO nếu có
            For Each sh As Excel.Worksheet In wbMoi.Sheets
                If String.Equals(sh.Name, "KHAI_BAO", StringComparison.OrdinalIgnoreCase) Then
                    sh.Delete()
                    Exit For
                End If
            Next
            wbMoi.Save()
            wbMoi.Close()
            app.Quit()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xử lý Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GoTo KetThuc
        Finally
            ReleaseObject2(wbMoi)
            ReleaseObject2(app)
        End Try
        ' Nếu có chọn mở thư mục thì chỉ mở hộp thoại chứa tệp và chọn tệp
        If CheckBox2_taoexcel.Checked Then
            If File.Exists(duongDanMoi) Then
                Process.Start("explorer.exe", "/select,""" & duongDanMoi & """")
            End If
        End If
KetThuc:
        With Btn_taofilexcel
            .Text = "Tạo file Excel"
            .BackColor = SystemColors.Control
            .Enabled = True
        End With
    End Sub

    Private Sub ReleaseObject2(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub

    Private Sub CapNhatMauNut(btn As Button, text As String)
        If String.IsNullOrWhiteSpace(text) Then
            btn.BackColor = Color.Red
            btn.ForeColor = Color.White
        Else
            btn.BackColor = Color.LightGreen
            btn.ForeColor = Color.Black
        End If
    End Sub
    Private Sub CapNhatMauNenCacNutDuongDan()
        CapNhatMauNut(Btn_chonduongdan, Text_duongdanpdf.Text)
        CapNhatMauNut(But_Chonduongdanexcel, Text_duongdanexcel.Text)
    End Sub


    Private Sub Btn_chonduongdan_Click_1(sender As Object, e As EventArgs) Handles Btn_chonduongdan.Click
        Dim folderDlg As New FolderBrowserDialog With {
        .Description = "Đồng chí hãy chọn thư mục để lưu file pdf"
    }
        If folderDlg.ShowDialog = DialogResult.OK Then
            Text_duongdanpdf.Text = folderDlg.SelectedPath
            My.Settings.duongdanpdf = folderDlg.SelectedPath
            My.Settings.Save()
        End If
        CapNhatMauNenCacNutDuongDan()
        GhiNhatKy("Chọn đường dẫn nơi chứa tệp PDF")
    End Sub
    Private Sub But_Chonduongdanexcel_Click_1(sender As Object, e As EventArgs) Handles But_Chonduongdanexcel.Click
        Using folderDialog As New FolderBrowserDialog
            folderDialog.Description = "Đồng chí hãy chọn thư mục để lưu file Excel"

            If folderDialog.ShowDialog = DialogResult.OK Then
                Text_duongdanexcel.Text = folderDialog.SelectedPath
                My.Settings.duongdanexcel = folderDialog.SelectedPath
                My.Settings.Save()
            End If
        End Using
        CapNhatMauNenCacNutDuongDan()
        GhiNhatKy("Chọn đường dẫn nơi chứa tệp Excel")
    End Sub

End Class