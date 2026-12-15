Imports System.Data.OleDb
Imports System.IO
Imports ClosedXML.Excel

Public Class Form19
    Private WithEvents ThoiGianTimKiem As New Timer()
    Private Sub Form19_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.WindowState = FormWindowState.Maximized
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = True
        DataGridView1.Visible = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        ThoiGianTimKiem.Interval = 500
        CreateStatisticsFolder()
        LoadTextFilesToComboBox()
        Dim columnHeaders As New Dictionary(Of String, String) From {
    {"STT", "Số TT"},
    {"HOVATEN", "Họ và tên"},
    {"SOHIEU", "Số hiệu"},
    {"VAOCAND", "Vào CAND"},
    {"DONVI", "Đơn vị"},
    {"XEP_LOAI_CB", "Xếp loại CB"},
    {"DANH_HIEU_TD", "Danh hiệu TĐ"},
    {"TINH_TRANG", "Tình trạng"},
    {"THANG_12", "Tháng 12"},
    {"THANG_1", "Tháng 1"},
    {"THANG_2", "Tháng 2"},
    {"THANG_3", "Tháng 3"},
    {"THANG_4", "Tháng 4"},
    {"THANG_5", "Tháng 5"},
    {"THANG_6", "Tháng 6"},
    {"THANG_7", "Tháng 7"},
    {"THANG_8", "Tháng 8"},
    {"THANG_9", "Tháng 9"},
    {"THANG_10", "Tháng 10"},
    {"THANG_11", "Tháng 11"},
    {"GHI_CHU", "Ghi chú"}
}
        For Each col In columnHeaders
            If DataGridView1.Columns.Contains(col.Key) Then
                DataGridView1.Columns(col.Key).HeaderText = col.Value
            End If
        Next
        CapNhatSoDong()
        DataGridView1.RowHeadersVisible = False
    End Sub
    Private Sub CapNhatSoDong()
        ' Đếm số dòng có dữ liệu thực trong DataGridView1 (trừ dòng mới nếu có)
        Dim soDong As Integer = DataGridView1.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow)

        ' Cập nhật vào Label
        Lab_sodong.Text = "Tổng cộng " & soDong.ToString() & " đồng chí./."
    End Sub

    Private Sub CreateStatisticsFolder()
        Dim folderPath = Path.Combine(Application.StartupPath, "Statistics")
        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If
    End Sub

    Private Sub LoadTextFilesToComboBox()
        Dim folderPath = Path.Combine(Application.StartupPath, "Statistics")
        Com_lietke.Items.Clear()
        If Directory.Exists(folderPath) Then
            Dim files = Directory.GetFiles(folderPath, "*.txt")
            For Each filePath In files
                Com_lietke.Items.Add(Path.GetFileName(filePath))
            Next
            If Com_lietke.Items.Count > 0 Then Com_lietke.SelectedIndex = 0
        End If
    End Sub

    Private Async Sub Form19_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await Task.Delay(100)
        InitializeForm()
    End Sub
    Private Sub InitializeForm()
        Try
            Dim fontName = If(String.IsNullOrWhiteSpace(My.Settings.SysFontName), "Arial", My.Settings.SysFontName)
            Dim fontSize = If(My.Settings.SysFontSize <= 0, 10, My.Settings.SysFontSize)
            If Not FontFamily.Families.Any(Function(f) f.Name.Equals(fontName, StringComparison.OrdinalIgnoreCase)) Then
                fontName = "Arial"
            End If

            With DataGridView1
                .Font = New Font(fontName, fontSize)
                .ColumnHeadersDefaultCellStyle.Font = New Font(fontName, fontSize, FontStyle.Bold)
                .RowTemplate.DefaultCellStyle.Font = New Font(fontName, fontSize)
            End With
            DataGridView1.Visible = True
        Catch ex As Exception
            MessageBox.Show("Lỗi khởi tạo: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub Btn_xuatxlsx_Click(sender As Object, e As EventArgs) Handles Btn_xuatxlsx.Click
        With Btn_xuatxlsx
            .Text = "🔄 Đang xử lý..."
            .BackColor = Color.Orange
            .Enabled = False
        End With
        Label3.Text = ""
        Application.DoEvents()

        Try
            Dim fileName = Com_lietke.SelectedItem?.ToString()
            If String.IsNullOrEmpty(fileName) Then
                MessageBox.Show("Vui lòng chọn tệp.", "Thông báo")
                Exit Try
            End If
            Dim txtPath = Path.Combine(Application.StartupPath, "Statistics", fileName)
            If Not File.Exists(txtPath) Then
                MessageBox.Show("Tệp không tồn tại.", "Thông báo")
                Exit Try
            End If
            Dim sfd As New SaveFileDialog With {
                .Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                .FileName = "KET_QUA_" & Path.GetFileNameWithoutExtension(fileName)
            }
            If sfd.ShowDialog() <> DialogResult.OK Then Exit Try
            Dim lines = Await Task.Run(Function() File.ReadAllLines(txtPath))
            If lines.Length = 0 Then
                MessageBox.Show("Tệp không có dữ liệu.", "Thông báo")
                Exit Try
            End If
            Using wb As New XLWorkbook()
                Dim ws = wb.Worksheets.Add("THONG_KE")
                Dim headers = lines(0).Split("-"c).Select(Function(h) h.Trim()).ToArray()
                For i = 0 To headers.Length - 1
                    ws.Cell(1, i + 1).Value = headers(i)
                    ws.Cell(1, i + 1).Style.Font.Bold = True
                Next
                For row = 1 To lines.Length - 1
                    Dim rowData = lines(row).Split("-"c).Select(Function(c) c.Trim()).ToArray()
                    For col = 0 To headers.Length - 1
                        If col < rowData.Length Then
                            ws.Cell(row + 1, col + 1).Value = rowData(col)
                        End If
                    Next
                Next
                ws.Columns().AdjustToContents()
                wb.SaveAs(sfd.FileName)
            End Using
            Label3.Text = "✅ Đã xuất Excel thành công!"
            Btn_xuatxlsx.Text = "✔ Thành công"
            Btn_xuatxlsx.BackColor = Color.Green
            Await Task.Delay(3000)
            Label3.Text = ""
        Catch ex As Exception
            Label3.Text = "❌ Lỗi khi xuất Excel"
            Btn_xuatxlsx.Text = "❌ Lỗi"
            Btn_xuatxlsx.BackColor = Color.Red
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            With Btn_xuatxlsx
                .Text = "Xuất Excel"
                .BackColor = SystemColors.Control
                .Enabled = True
            End With

        End Try
    End Sub
    ' Biến toàn cục
    Private originalData As New List(Of String()) ' Lưu dữ liệu gốc từ tệp
    Private headerNames() As String               ' Lưu tên các cột để xác định vị trí
    Private WithEvents DebounceTimer As New Timer() ' Timer để trì hoãn hành động tìm kiếm
    ' Khi người dùng chọn tệp danh sách
    Private Sub Com_lietke_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_lietke.SelectedIndexChanged
        Try
            Dim selectedFile = Com_lietke.SelectedItem?.ToString()
            If String.IsNullOrEmpty(selectedFile) Then Return

            Dim filePath = Path.Combine(Application.StartupPath, "Statistics", selectedFile)
            If Not File.Exists(filePath) Then
                MessageBox.Show("Tệp không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim lines = File.ReadAllLines(filePath)
            If lines.Length = 0 Then Return
            headerNames = lines(0).Split("-"c).Select(Function(h) h.Trim()).ToArray()
            With DataGridView1
                .SuspendLayout()
                .Columns.Clear()
                .Rows.Clear()
            End With
            originalData.Clear()
            For Each header In headerNames
                DataGridView1.Columns.Add(header, header)
            Next
            ' Tạo danh sách dòng để thêm một lần
            Dim rowsToAdd As New List(Of String())

            For i = 1 To lines.Length - 1
                Dim rowData = lines(i).Split("-"c).Select(Function(c) c.Trim()).ToArray()
                If rowData.Length = headerNames.Length Then
                    rowData(FindColumnIndex("SOHIEU")) = "'" & rowData(FindColumnIndex("SOHIEU"))
                    rowData(FindColumnIndex("VAOCAND")) = "'" & rowData(FindColumnIndex("VAOCAND"))
                    originalData.Add(rowData)
                    Dim displayRow As String() = rowData.Select(Function(c) c.Replace("'", "")).ToArray()
                    rowsToAdd.Add(displayRow)
                End If
            Next
            For Each row In rowsToAdd
                DataGridView1.Rows.Add(row)
            Next
            DataGridView1.ResumeLayout()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi đọc dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        CapNhatSoDong()
    End Sub
    ' Hàm tìm chỉ số cột theo tên
    Private Function FindColumnIndex(columnName As String) As Integer
        Return Array.FindIndex(headerNames, Function(h) String.Equals(h, columnName, StringComparison.OrdinalIgnoreCase))
    End Function


    Private Sub Txt_hovatentk_TextChanged(sender As Object, e As EventArgs) Handles Txt_hovatentk.TextChanged
        DebounceTimer.Stop()
        DebounceTimer.Interval = 400 ' trì hoãn 400ms sau khi người dùng ngừng gõ
        DebounceTimer.Start()
        CapNhatSoDong()
    End Sub
    Private Sub DebounceTimer_Tick(sender As Object, e As EventArgs) Handles DebounceTimer.Tick
        DebounceTimer.Stop()
        FilterDataGridViewByName(Txt_hovatentk.Text.Trim())
    End Sub
    Private Sub FilterDataGridViewByName(keyword As String)
        DataGridView1.Rows.Clear()
        If String.IsNullOrWhiteSpace(keyword) Then
            ' Hiển thị lại toàn bộ dữ liệu nếu không có từ khóa
            For Each row In originalData
                Dim displayRow As New List(Of String)
                For Each cell In row
                    displayRow.Add(cell.Replace("'", ""))
                Next
                DataGridView1.Rows.Add(displayRow.ToArray())
            Next
        Else
            Dim hotenIndex = FindColumnIndex("HOVATEN") ' hoặc "HỌ TÊN" tùy theo tên cột
            If hotenIndex = -1 Then Exit Sub

            For Each row In originalData
                If row(hotenIndex).Replace("'", "").Contains(keyword, StringComparison.OrdinalIgnoreCase) Then
                    Dim displayRow As New List(Of String)
                    For Each cell In row
                        displayRow.Add(cell.Replace("'", ""))
                    Next
                    DataGridView1.Rows.Add(displayRow.ToArray())
                End If
            Next


        End If
        CapNhatSoDong()
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                Dim tenCot As String = DataGridView1.Columns(e.ColumnIndex).Name
                ' Sử dụng String.Equals để so sánh không phân biệt chữ hoa chữ thường
                If String.Equals(tenCot, "HOVATEN", StringComparison.OrdinalIgnoreCase) Then
                    Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

                    Dim thongTin As String = ""
                    thongTin &= "🔹 Họ và tên: " & row.Cells("HOVATEN").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 Đơn vị: " & row.Cells("DONVI").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 Xếp loại CB: " & row.Cells("XEP_LOAI_CB").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 Danh hiệu TĐ: " & row.Cells("DANH_HIEU_TD").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 Tình trạng: " & row.Cells("TINH_TRANG").Value?.ToString() & vbCrLf
                    thongTin &= "KẾT QUẢ THI ĐUA -----------------------------" & vbCrLf

                    ' Duyệt các tháng
                    Dim thang() As String = {
                    "THANG_12", "THANG_1", "THANG_2", "THANG_3", "THANG_4", "THANG_5",
                    "THANG_6", "THANG_7", "THANG_8", "THANG_9", "THANG_10", "THANG_11"
                }

                    For Each t In thang
                        If DataGridView1.Columns.Contains(t) Then
                            Dim giaTri As String = If(row.Cells(t).Value IsNot Nothing, row.Cells(t).Value.ToString(), "")
                            thongTin &= "Tháng " & t.Split("_"c)(1) & ": " & giaTri & vbCrLf
                        End If
                    Next
                    ' Tạo FormThongBao và hiển thị
                    Dim frmThongBao As New Form17(thongTin)
                    frmThongBao.Show()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Async Sub Btn_xoatep_Click(sender As Object, e As EventArgs) Handles Btn_xoatep.Click
        Try
            ' --- Đổi trạng thái nút ---
            Btn_xoatep.Enabled = False
            Btn_xoatep.Text = "Đang xử lý..."
            Btn_xoatep.BackColor = Color.Green
            ' Đảm bảo giao diện cập nhật ngay
            Await Task.Delay(100) ' cho UI refresh
            Dim selectedFile = Com_lietke.SelectedItem?.ToString()
            If String.IsNullOrEmpty(selectedFile) Then
                MessageBox.Show("Vui lòng chọn một tệp để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim filePath = Path.Combine(Application.StartupPath, "Statistics", selectedFile)

            If Not File.Exists(filePath) Then
                MessageBox.Show("Tệp không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa tệp '{selectedFile}' không?",
                                                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If confirmResult <> DialogResult.Yes Then Return



            ' --- Thực hiện xóa file bất đồng bộ ---
            Await Task.Run(Sub()
                               File.Delete(filePath)
                           End Sub)

            MessageBox.Show("Xóa tệp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Cập nhật lại ComboBox và DataGridView trên UI thread
            Com_lietke.Items.Remove(selectedFile)
            Com_lietke.SelectedIndex = -1
            DataGridView1.Rows.Clear()
            DataGridView1.Columns.Clear()

            CapNhatSoDong()

        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa tệp: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Khôi phục trạng thái nút dù có lỗi hay không
            Btn_xoatep.Enabled = True
            Btn_xoatep.Text = "Xóa tệp"
            Btn_xoatep.BackColor = SystemColors.Control
        End Try
    End Sub

End Class