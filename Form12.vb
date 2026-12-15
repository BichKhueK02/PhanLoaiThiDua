Imports Microsoft.Office.Interop
Imports System.Runtime.InteropServices
Public Class Form12
    Private Sub Form12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle ' Không cho resize
        Me.MaximizeBox = False
        Me.MinimizeBox = True ' Có thể để True hoặc False tùy ý
        Btn_upload.Text = "➡"
        UpdateCharacterCount()
        LoadDataFromExcelToRichTextBox()
        Me.AcceptButton = Btn_napdulieubc
    End Sub
    Private Sub Btn_upload_Click(sender As Object, e As EventArgs) Handles Btn_upload.Click
        RichTextBox1.Clear()
        RichTextBox1.Text = RichTextBox2.Text
    End Sub
    Private Sub CapNhatTienTrinh(startVal As Integer, endVal As Integer, Optional delay As Integer = 20)
        For i As Integer = startVal To endVal
            Label4.Text = $"Đang lưu: {i}%"
            Label4.Refresh()
            Threading.Thread.Sleep(delay)
        Next
    End Sub

    Private Sub Btn_napdulieubc_Click(sender As Object, e As EventArgs) Handles Btn_napdulieubc.Click
        If String.IsNullOrWhiteSpace(RichTextBox1.Text) Then
            MsgBox("❗ Chưa có văn bản để lưu.", MsgBoxStyle.Information, "Thông báo")
            Label4.Text = ""
            Exit Sub
        End If

        ' Kiểm tra số lượng ký tự vượt quá 1000
        If RichTextBox1.Text.Length > 1000 Then
            Label7.Text = "❌ Văn bản vượt quá 1000 ký tự. Không thể lưu."
            Label7.ForeColor = Color.Red
            Label4.Text = ""
            GhiNhatKy("Van ban vuot qua 1000 ky tu. Khong the luu.")
            Exit Sub
        End If

        If RichTextBox1.Text.Length > 690 Then
            Label7.Text = "❗ Quá 690 ký tự, văn bản sẽ tràn sang trang Sheet 2."
            Label7.ForeColor = Color.Red
        Else
            Label7.Text = ""
        End If
        Label4.Text = "0%"
        Label4.Refresh()
        Dim app As Excel.Application = Nothing
        Dim wb As Excel.Workbook = Nothing
        Try
            app = New Excel.Application
            wb = app.Workbooks.Open(csdl_excel, ReadOnly:=False, IgnoreReadOnlyRecommended:=True)

            CapNhatTienTrinh(0, 10)

            Dim sheetBaoCao As Excel.Worksheet = CType(wb.Sheets("BAO CAO TONG HOP"), Excel.Worksheet)

            sheetBaoCao.Range("L11:L12").ClearContents()
            sheetBaoCao.Range("L11:L12").Value = RichTextBox1.Text

            CapNhatTienTrinh(10, 30)

            With sheetBaoCao.Range("L11:L12")
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .Font.Size = 12
                .Font.Name = "Times New Roman"
                .NumberFormat = "@"
            End With
            CapNhatTienTrinh(30, 60)
            wb.Save()
            CapNhatTienTrinh(60, 90)
            Label3.Text = "✅ Đã cập nhật dữ liệu vào BAO CAO TONG HOP thành công!"
            Label3.ForeColor = Color.Green
            CapNhatTienTrinh(90, 100)
        Catch ex As Exception
            MsgBox("❌ Lỗi khi cập nhật vào Excel: " & ex.Message, MsgBoxStyle.Critical, "Lỗi")
            Label4.Text = "Lỗi"
            Label4.ForeColor = Color.Red
        Finally
            If wb IsNot Nothing Then
                wb.Close(False)
                Marshal.ReleaseComObject(wb)
            End If
            If app IsNot Nothing Then
                app.Quit()
                Marshal.ReleaseComObject(app)
            End If
        End Try
        Label4.Text = ""
        Label7.Text = ""

        GhiNhatKy("Cap nhat du lieu vao BAO CAO TONG HOP thanh cong")
    End Sub
    Private Sub UpdateCharacterCount()
        ' Đếm số lượng ký tự trong RichTextBox1 và RichTextBox2
        Dim countRichTextBox1 As Integer = RichTextBox1.Text.Length
        Dim countRichTextBox2 As Integer = RichTextBox2.Text.Length
        ' Cập nhật số lượng ký tự lên Label5 nếu có ký tự
        If countRichTextBox1 > 0 Then
            Label5.Text = "Số lượng ký tự: " & countRichTextBox1.ToString()
        Else
            Label5.Text = "" ' Không hiển thị gì nếu không có ký tự
        End If

        ' Cập nhật số lượng ký tự lên Label6 nếu có ký tự
        If countRichTextBox2 > 0 Then
            Label6.Text = "Số lượng ký tự: " & countRichTextBox2.ToString()
        Else
            Label6.Text = "" ' Không hiển thị gì nếu không có ký tự
        End If
    End Sub
    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        UpdateCharacterCount()
    End Sub
    Private Sub RichTextBox2_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox2.TextChanged
        UpdateCharacterCount()
    End Sub
    Private Sub LoadDataFromExcelToRichTextBox()
        Static app As Excel.Application = Nothing
        Static wb As Excel.Workbook = Nothing
        Static sheetBaoCao As Excel.Worksheet = Nothing
        Try
            ' 👉 Hiển thị thông báo chờ ngay từ đầu
            Label6.Text = "🔄 Vui lòng chờ giây lát để hệ thống upload dữ liệu lên"
            Label6.ForeColor = Color.Blue
            Application.DoEvents() ' Cho phép cập nhật UI ngay lập tức

            ' Nếu Excel chưa được khởi tạo, tạo mới và mở file
            If app Is Nothing Then
                app = New Excel.Application With {
                .Visible = False,
                .DisplayAlerts = False
            }
            End If
            ' Nếu Workbook chưa được mở, mở lại workbook
            If wb Is Nothing Then
                wb = app.Workbooks.Open(csdl_excel, ReadOnly:=True)
                sheetBaoCao = CType(wb.Sheets("BAO CAO TONG HOP"), Excel.Worksheet)
            End If
            ' Đọc toàn bộ phạm vi dữ liệu vào mảng (sử dụng một phạm vi rộng để tối ưu tốc độ)
            Dim range As Excel.Range = sheetBaoCao.Range("L11:L12")
            Dim data As Object(,) = range.Value2  ' Dữ liệu từ Excel sẽ được lưu vào mảng
            ' Kiểm tra nếu L11 và L12 không có dữ liệu
            If (data IsNot Nothing) Then
                If (data(1, 1) IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(data(1, 1).ToString())) _
            OrElse (data(2, 1) IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(data(2, 1).ToString())) Then
                    ' Lấy dữ liệu từ mảng vào RichTextBox2
                    Dim cellValue As String = String.Join(" ", data.Cast(Of Object)().Select(Function(x) If(x IsNot Nothing, x.ToString(), "")))

                    ' Gán giá trị vào RichTextBox2
                    RichTextBox2.Text = cellValue
                Else
                    ' Không có dữ liệu => xóa thông báo
                    Label6.Text = ""
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            MsgBox("❌ Lỗi khi nạp dữ liệu từ Excel: " & ex.Message, MsgBoxStyle.Critical, "Lỗi")
        End Try
    End Sub

End Class