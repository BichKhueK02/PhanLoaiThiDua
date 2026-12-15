Imports System.Data.OleDb
Imports Microsoft.Office.Interop
Imports System.IO

Public Class Form18
    Private dtTHONGKE As New DataTable
    Private Sub Form18_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Me.MaximizeBox = True
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterScreen
        ' Cài đặt TimerHighlight
        TimerHighlight.Interval = 200 ' 200ms, có thể điều chỉnh
        TimerHighlight.Enabled = False ' Ban đầu Timer không hoạt động
        Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Using conn As New OleDbConnection(connStr)
            Try
                conn.Open()
                Dim sql As String = "SELECT * FROM THONG_KE ORDER BY STT"
                Dim da As New OleDbDataAdapter(sql, conn)
                dtTHONGKE.Clear()
                da.Fill(dtTHONGKE)
                DataGridView1.DataSource = dtTHONGKE
            Catch ex As Exception
                MessageBox.Show("Không thể kết nối CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End Using
        If Not DataGridView1.Columns.Contains("STT") Then
            DataGridView1.Columns.Insert(0, New DataGridViewTextBoxColumn() With {
        .Name = "STT",
        .HeaderText = "STT",
        .DataPropertyName = "STT"
    })
        End If

        ' Ẩn cột ID
        If DataGridView1.Columns.Contains("ID") Then
            DataGridView1.Columns("ID").Visible = False
        End If
        Try
            ' Tạo ComboBoxColumn cho XẾP LOẠI CÁN BỘ
            Dim colXepLoai As New DataGridViewComboBoxColumn()
            With colXepLoai
                .Name = "XEP_LOAI_CB_COMBO"
                .HeaderText = "Xếp loại CB"
                .DataPropertyName = "XEP_LOAI_CB"
                .Items.AddRange("HTSXNV", "HTTNV", "HTNV", "KHTNV")
                .FlatStyle = FlatStyle.Flat
                .DisplayIndex = DataGridView1.Columns("XEP_LOAI_CB").Index
            End With
            DataGridView1.Columns.Add(colXepLoai)
            ' Ẩn cột gốc nếu có
            If DataGridView1.Columns.Contains("XEP_LOAI_CB") Then
                DataGridView1.Columns("XEP_LOAI_CB").Visible = False
            End If

            ' Tạo ComboBoxColumn cho DANH HIỆU THI ĐUA
            Dim colDanhHieu As New DataGridViewComboBoxColumn()
            With colDanhHieu
                .Name = "DANH_HIEU_TD_COMBO"
                .HeaderText = "Danh hiệu TĐ"
                .DataPropertyName = "DANH_HIEU_TD"
                .Items.AddRange("CSTĐ", "CSTT", "HTNV", "KHTNV")
                .FlatStyle = FlatStyle.Flat
                .DisplayIndex = DataGridView1.Columns("DANH_HIEU_TD").Index
            End With
            DataGridView1.Columns.Add(colDanhHieu)
            ' Ẩn cột gốc nếu có
            If DataGridView1.Columns.Contains("DANH_HIEU_TD") Then
                DataGridView1.Columns("DANH_HIEU_TD").Visible = False
            End If

            ' Tạo ComboBoxColumn cho TINH TRẠNG
            Dim colTinhTrang As New DataGridViewComboBoxColumn()
            With colTinhTrang
                .Name = "TINH_TRANG_COMBO"
                .HeaderText = "Tình trạng"
                .DataPropertyName = "TINH_TRANG"
                .Items.AddRange("Đang công tác", "Chuyển công tác", " ")
                .FlatStyle = FlatStyle.Flat
                .DisplayIndex = DataGridView1.Columns("TINH_TRANG").Index
            End With
            DataGridView1.Columns.Add(colTinhTrang)
            ' Ẩn cột gốc nếu có
            If DataGridView1.Columns.Contains("TINH_TRANG") Then
                DataGridView1.Columns("TINH_TRANG").Visible = False
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tạo các cột ComboBox: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Hiệu chỉnh cột HỌ VÀ TÊN
        If DataGridView1.Columns.Contains("HOVATEN") Then
            With DataGridView1.Columns("HOVATEN")
                .Width = 300
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            End With
        End If
        Dim tongDong = DataGridView1.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow AndAlso r.Visible)
        LabelTQS.Text = "Tổng cộng: " & tongDong & " đồng chí./."
        AddHandler Txt_hovatentk.TextChanged, AddressOf Input_TextChanged
        AddHandler Com_donvitk.TextChanged, AddressOf Input_TextChanged
        AddHandler Com_tinhtrang.TextChanged, AddressOf Input_TextChanged
        searchTimer.Interval = 400 ' Khoảng trễ 400ms sau khi ngưng gõ
        searchTimer.Stop()
        Com_tinhtrang.DropDownStyle = ComboBoxStyle.DropDownList
        LoadDataGrid()
    End Sub
    ''============== LUU GHI CHU VAO DATA GRID
    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellValueChanged
        ' Kiểm tra nếu dòng và cột hợp lệ
        If e.RowIndex >= 0 Then
            Dim columnName = DataGridView1.Columns(e.ColumnIndex).Name

            ' Kiểm tra cột có phải là một trong những cột ComboBox
            If columnName = "XEP_LOAI_CB_COMBO" Or columnName = "DANH_HIEU_TD_COMBO" Or columnName = "TINH_TRANG_COMBO" Then
                ' Lưu giá trị khi thay đổi trong ComboBox
                Luucombovaocsdl(e.RowIndex)
            ElseIf columnName = "GHI_CHU" Then
                ' Lấy dòng đã thay đổi
                Dim row = DataGridView1.Rows(e.RowIndex)
                Dim sttValue = row.Cells("STT").Value
                Dim ghiChuValue = row.Cells("GHI_CHU").Value

                ' Đảm bảo STT là số (khóa chính) trước khi lưu
                If IsNumeric(sttValue) Then
                    ' Sử dụng EndEdit để đảm bảo thay đổi trong DataGridView được ghi nhận
                    DataGridView1.EndEdit
                    ' Kết nối tới CSDL và thực hiện cập nhật
                    Dim connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
                    Using conn As New OleDbConnection(connStr)
                        Try
                            ' Mở kết nối đến CSDL
                            conn.Open
                            ' Lệnh SQL để cập nhật cột GHI_CHU
                            Dim sql = "UPDATE THONG_KE SET GHI_CHU = ? WHERE STT = ?"
                            Using cmd As New OleDbCommand(sql, conn)
                                ' Thêm tham số vào câu truy vấn
                                cmd.Parameters.AddWithValue("?", ghiChuValue?.ToString)
                                cmd.Parameters.AddWithValue("?", Convert.ToInt32(sttValue))

                                ' Thực thi lệnh SQL
                                cmd.ExecuteNonQuery
                            End Using
                        Catch ex As Exception
                            ' Xử lý lỗi nếu có
                            MessageBox.Show("Lỗi khi lưu GHI_CHU: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End Using
                End If
            End If
        End If
    End Sub
    Private Sub LuuGhiChuVaoCsdl(rowIndex As Integer)
        Try
            ' Lấy STT và GHI_CHU từ dòng hiện tại
            Dim stt As Integer = Convert.ToInt32(DataGridView1.Rows(rowIndex).Cells("STT").Value)
            Dim ghichu As String = Convert.ToString(DataGridView1.Rows(rowIndex).Cells("GHI_CHU").Value)

            Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim sql As String = "UPDATE THONG_KE SET GHI_CHU = ? WHERE STT = ?"
                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.AddWithValue("?", ghichu)
                    cmd.Parameters.AddWithValue("?", stt)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu GHI_CHU: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                Dim tenCot = DataGridView1.Columns(e.ColumnIndex).Name

                ' Sử dụng String.Equals để so sánh không phân biệt chữ hoa chữ thường
                If String.Equals(tenCot, "HOVATEN", StringComparison.OrdinalIgnoreCase) Then
                    Dim row = DataGridView1.Rows(e.RowIndex)

                    Dim thongTin = ""
                    thongTin &= "🔹 Họ và tên: " & row.Cells("HOVATEN").Value?.ToString & vbCrLf
                    thongTin &= "🔹 Đơn vị: " & row.Cells("DONVI").Value?.ToString & vbCrLf
                    thongTin &= "🔹 Xếp loại CB: " & row.Cells("XEP_LOAI_CB").Value?.ToString & vbCrLf
                    thongTin &= "🔹 Danh hiệu TĐ: " & row.Cells("DANH_HIEU_TD").Value?.ToString & vbCrLf
                    thongTin &= "🔹 Tình trạng: " & row.Cells("TINH_TRANG").Value?.ToString & vbCrLf
                    thongTin &= "KẾT QUẢ THI ĐUA -----------------------------" & vbCrLf

                    ' Duyệt các tháng
                    Dim thang = {
                    "THANG_12", "THANG_1", "THANG_2", "THANG_3", "THANG_4", "THANG_5",
                    "THANG_6", "THANG_7", "THANG_8", "THANG_9", "THANG_10", "THANG_11"
                }

                    For Each t In thang
                        If DataGridView1.Columns.Contains(t) Then
                            Dim giaTri = If(row.Cells(t).Value IsNot Nothing, row.Cells(t).Value.ToString, "")
                            thongTin &= "Tháng " & t.Split("_"c)(1) & ": " & giaTri & vbCrLf
                        End If
                    Next
                    ' Tạo FormThongBao và hiển thị
                    Dim frmThongBao As New Form17(thongTin)
                    frmThongBao.Show
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub
    Private Sub Luucombovaocsdl(rowIndex As Integer)
        Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Using conn As New OleDbConnection(connStr)
            Try
                conn.Open()
                Dim row As DataGridViewRow = DataGridView1.Rows(rowIndex)
                If Not row.IsNewRow Then
                    Dim stt As Integer = Convert.ToInt32(row.Cells("STT").Value) ' Sử dụng cột STT
                    Dim xepLoai As String = If(row.Cells("XEP_LOAI_CB_COMBO").Value IsNot Nothing, row.Cells("XEP_LOAI_CB_COMBO").Value.ToString(), "")
                    Dim danhHieu As String = If(row.Cells("DANH_HIEU_TD_COMBO").Value IsNot Nothing, row.Cells("DANH_HIEU_TD_COMBO").Value.ToString(), "")
                    Dim tinhTrang As String = If(row.Cells("TINH_TRANG_COMBO").Value IsNot Nothing, row.Cells("TINH_TRANG_COMBO").Value.ToString(), "")
                    ' Cập nhật giá trị vào bảng trong CSDL
                    Dim sql As String = "UPDATE THONG_KE SET " &
                                     "XEP_LOAI_CB = @XepLoai, " &
                                     "DANH_HIEU_TD = @DanhHieu, " &
                                     "TINH_TRANG = @TinhTrang " &
                                     "WHERE STT = @STT"
                    Using cmd As New OleDbCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@XepLoai", xepLoai)
                        cmd.Parameters.AddWithValue("@DanhHieu", danhHieu)
                        cmd.Parameters.AddWithValue("@TinhTrang", tinhTrang)
                        cmd.Parameters.AddWithValue("@STT", stt) ' Dùng STT để cập nhật
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            Catch ex As Exception
                MessageBox.Show("Có lỗi khi lưu dữ liệu vào CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
    Private Sub Btn_xuatfileexcel_Click(sender As Object, e As EventArgs) Handles Btn_xuatfileexcel.Click
        Btn_xuatfileexcel.Enabled = False
        Btn_xuatfileexcel.Text = "Đang xử lý..."
        Btn_xuatfileexcel.BackColor = Color.LightGreen

        Dim saveDlg As New SaveFileDialog()
        With saveDlg
            .Filter = "Excel Workbook|*.xlsx"
            .Title = "Chọn nơi lưu tệp Excel"
            .FileName = "THONG_KE_NAM_" & DateTime.Now.Year & "_EXPORT_THANG_" & DateTime.Now.Month.ToString("D2") & ".xlsx"
        End With

        If saveDlg.ShowDialog() <> DialogResult.OK Then
            With Btn_xuatfileexcel
                .Text = "Xuất tệp Excel"
                .Enabled = True
                .BackColor = SystemColors.Control
            End With
            Exit Sub
        End If

        Dim filePath As String = saveDlg.FileName

        If File.Exists(filePath) Then
            Try
                File.Delete(filePath)
            Catch ex As Exception
                MessageBox.Show("Không thể xóa file cũ: " & ex.Message)
                With Btn_xuatfileexcel
                    .Text = "Export Excel"
                    .Enabled = True
                    .BackColor = SystemColors.Control
                End With
                Exit Sub
            End Try
        End If

        Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Dim dt As New DataTable()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()
                Using da As New OleDbDataAdapter("SELECT * FROM [THONG_KE] ORDER BY STT ASC", conn)
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            LabelTQS.Text = "❌ Lỗi khi lấy dữ liệu: " & ex.Message
            With Btn_xuatfileexcel
                .Text = "Export Excel"
                .Enabled = True
                .BackColor = SystemColors.Control
            End With
            Exit Sub
        End Try

        Dim excelApp As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing
        Dim worksheet As Excel.Worksheet = Nothing
        Dim writeRange As Excel.Range = Nothing

        Try
            excelApp = New Excel.Application With {.Visible = False}
            workbook = excelApp.Workbooks.Add()
            worksheet = CType(workbook.Sheets(1), Excel.Worksheet)

            ' Ghi tiêu đề
            For colIndex As Integer = 0 To dt.Columns.Count - 1
                worksheet.Cells(1, colIndex + 1) = dt.Columns(colIndex).ColumnName
            Next

            Dim totalRows As Integer = dt.Rows.Count
            Dim totalCols As Integer = dt.Columns.Count
            Dim dataArray(totalRows - 1, totalCols - 1) As Object

            For rowIndex As Integer = 0 To totalRows - 1
                For colIndex As Integer = 0 To totalCols - 1
                    Dim colName As String = dt.Columns(colIndex).ColumnName.ToUpper()
                    Dim cellValue As String = dt.Rows(rowIndex)(colIndex).ToString()
                    dataArray(rowIndex, colIndex) = If(colName = "SOHIEU" Or colName = "VAOCAND", "'" & cellValue, cellValue)
                Next

                ' Cập nhật tiến trình trên nút
                With Btn_xuatfileexcel
                    .Text = "Export " & CInt((rowIndex + 1) * 100 / totalRows) & "%"
                End With
                Application.DoEvents()
            Next

            writeRange = worksheet.Range(worksheet.Cells(2, 1), worksheet.Cells(1 + totalRows, totalCols))
            writeRange.Value = dataArray

            workbook.SaveAs(filePath)
            workbook.Close(False)
            excelApp.Quit()

            LabelTQS.Text = "✅ Xuất Excel thành công!"

            If MessageBox.Show("✅ Xuất Excel thành công! Mở tệp luôn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Process.Start(New ProcessStartInfo() With {.FileName = filePath, .UseShellExecute = True})
            End If

        Catch ex As Exception
            LabelTQS.Text = "❌ Lỗi khi xuất Excel: " & ex.Message

        Finally
            GiaphongcomEx(writeRange)
            GiaphongcomEx(worksheet)
            GiaphongcomEx(workbook)
            GiaphongcomEx(excelApp)

            With Btn_xuatfileexcel
                .Text = "Xuất tệp Excel"
                .Enabled = True
                .BackColor = SystemColors.Control
            End With
        End Try
    End Sub


    Private Sub GiaphongcomEx(ByVal obj As Object)
        Try
            If obj IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            End If
        Catch
        Finally
            ' Thực hiện thu hồi bộ nhớ nếu cần
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try

    End Sub
    Public Sub Btn_luutru_Click(sender As Object, e As EventArgs) Handles Btn_luutru.Click
        Btn_luutru.Text = "🔄 Đang xử lý..."
        Btn_luutru.Enabled = False
        Application.DoEvents()

        Dim currentYear As String = DateTime.Now.Year.ToString()
        Dim sourceConnStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Dim folderPath As String = Path.Combine(Application.StartupPath, "Statistics")
        Dim filePath As String = Path.Combine(folderPath, currentYear & ".txt")

        ' Tạo thư mục nếu chưa có
        If Not Directory.Exists(folderPath) Then Directory.CreateDirectory(folderPath)

        ' Xóa tệp nếu đã tồn tại
        If File.Exists(filePath) Then File.Delete(filePath)

        Try
            ' Lấy dữ liệu từ cơ sở dữ liệu
            Dim dataList As List(Of Object()) = GetDataFromDatabase(sourceConnStr)

            ' Cập nhật trạng thái
            Btn_luutru.Text = "📝 Đang ghi vào TXT"
            Application.DoEvents()

            ' Ghi dữ liệu vào tệp TXT
            WriteDataToFile(dataList, filePath)

            ' Cập nhật trạng thái thành công
            Btn_luutru.Text = "✅ Lưu thành công " & currentYear
            GhiNhatKy("Xuất file THONG_KE lưu trữ theo năm thành công")

        Catch ex As Exception
            ' Cập nhật trạng thái lỗi
            Btn_luutru.Text = "❌ Lỗi khi lưu"
            GhiNhatKy("Xuất file THONG_KE lưu trữ theo năm thất bại")
            MessageBox.Show("Lỗi khi xuất dữ liệu: " & ex.Message)
        Finally
            Btn_luutru.Text = "Lưu theo năm"
            Btn_luutru.Enabled = True
        End Try
    End Sub

    ' Phương thức lấy dữ liệu từ cơ sở dữ liệu
    Private Function GetDataFromDatabase(connectionString As String) As List(Of Object())
        Dim dataList As New List(Of Object())

        Using sourceConn As New OleDbConnection(connectionString)
            sourceConn.Open()
            Dim query As String = "SELECT * FROM [THONG_KE] ORDER BY STT"
            Dim cmd As New OleDbCommand(query, sourceConn)
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            ' Đọc tiêu đề cột
            Dim headers(reader.FieldCount - 1) As Object
            For i As Integer = 0 To reader.FieldCount - 1
                headers(i) = reader.GetName(i)
            Next
            dataList.Add(headers) ' Thêm tiêu đề vào danh sách

            ' Đọc dữ liệu từ cơ sở dữ liệu và xử lý các giá trị đặc biệt
            While reader.Read()
                Dim rowData(reader.FieldCount - 1) As Object
                For i As Integer = 0 To reader.FieldCount - 1
                    Dim fieldName As String = reader.GetName(i)
                    Dim value = reader(i)

                    ' Định dạng các giá trị đặc biệt
                    If String.Equals(fieldName, "SOHIEU", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(fieldName, "NAMSINH", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(fieldName, "VAOCAND", StringComparison.OrdinalIgnoreCase) Then
                        rowData(i) = If(value IsNot DBNull.Value, "'" & value.ToString(), "")
                    Else
                        rowData(i) = value
                    End If
                Next
                dataList.Add(rowData)
            End While
        End Using

        Return dataList
    End Function

    ' Phương thức ghi dữ liệu vào tệp TXT
    Private Sub WriteDataToFile(dataList As List(Of Object()), filePath As String)
        Using writer As New StreamWriter(filePath)
            ' Ghi tiêu đề cột vào tệp
            writer.WriteLine(String.Join("-", dataList(0))) ' Dùng dấu "_" để phân tách cột

            ' Ghi từng dòng dữ liệu vào tệp
            For i As Integer = 1 To dataList.Count - 1 ' Bắt đầu từ dòng dữ liệu (không phải tiêu đề)
                writer.WriteLine(String.Join("-", dataList(i).Select(Function(value) If(value IsNot Nothing, value.ToString(), ""))))
            Next
        End Using
    End Sub

    '==== Khai báo biến Timer tìm kiếm =====
    Private WithEvents searchTimer As New Timer()
    ' Khi gõ hoặc chọn → reset timer
    Private Sub Input_TextChanged(sender As Object, e As EventArgs)
        searchTimer.Stop()
        searchTimer.Start()
    End Sub
    ' Khi hết thời gian chờ → gọi tìm kiếm
    Private Sub searchTimer_Tick(sender As Object, e As EventArgs) Handles searchTimer.Tick
        searchTimer.Stop()
        TimKiem()
    End Sub
    Private Sub TimKiem()
        Try
            ' Lấy giá trị tìm kiếm, chuyển về chữ thường để so sánh
            Dim hoTen As String = If(Txt_hovatentk?.Text, "").Trim().ToLower()
            Dim donVi As String = If(Com_donvitk?.Text, "").Trim().ToLower()
            Dim tinhTrang As String = If(Com_tinhtrang?.Text, "").Trim().ToLower()
            ' Chuỗi kết nối Access
            Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
            Using conn As New OleDbConnection(connString)
                conn.Open()

                Dim query As String = "SELECT * FROM [THONG_KE]"
                Dim adapter As New OleDbDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                ' Bảng kết quả
                Dim resultTable As DataTable
                If String.IsNullOrEmpty(hoTen) AndAlso String.IsNullOrEmpty(donVi) AndAlso String.IsNullOrEmpty(tinhTrang) Then
                    resultTable = table
                Else
                    ' Đảm bảo tồn tại cột trước khi lọc
                    EnsureColumn(table, "HOVATEN")
                    EnsureColumn(table, "DONVI")
                    EnsureColumn(table, "TINH_TRANG")

                    Dim filteredRows = table.AsEnumerable().Where(Function(row) _
                    (String.IsNullOrEmpty(hoTen) OrElse SafeContains(row("HOVATEN"), hoTen)) AndAlso
                    (String.IsNullOrEmpty(donVi) OrElse SafeContains(row("DONVI"), donVi)) AndAlso
                    (String.IsNullOrEmpty(tinhTrang) OrElse SafeEquals(row("TINH_TRANG"), tinhTrang))
                )
                    If filteredRows.Any() Then
                        resultTable = filteredRows.CopyToDataTable()
                    Else
                        resultTable = table.Clone()
                    End If
                End If
                ' Gán dữ liệu lên DataGridView
                DataGridView1.DataSource = resultTable
                ' Chọn dòng đầu tiên nếu có
                If DataGridView1.Rows.Count > 0 Then
                    DataGridView1.ClearSelection()
                    DataGridView1.Rows(0).Selected = True
                    DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(0)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & vbCrLf & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Cập nhật tổng số dòng hiển thị
        Try
            Dim soDongHienThi As Integer = DataGridView1.Rows.Cast(Of DataGridViewRow)().
            Count(Function(row) Not row.IsNewRow AndAlso row.Visible)
            LabelTQS.Text = "Tổng cộng: " & soDongHienThi & " đồng chí./."
        Catch
            LabelTQS.Text = "Tổng cộng: 0 đồng chí./."
        End Try
    End Sub
    '=== HÀM HỖ TRỢ AN TOÀN CHO MỌI DỮ LIỆU ===
    Private Function SafeContains(value As Object, keyword As String) As Boolean
        If value Is Nothing OrElse IsDBNull(value) Then Return False
        Return value.ToString().ToLower().Contains(keyword.ToLower())
    End Function

    Private Function SafeEquals(value As Object, keyword As String) As Boolean
        If value Is Nothing OrElse IsDBNull(value) Then Return False
        Return value.ToString().Trim().ToLower().Equals(keyword.ToLower())
    End Function

    Private Sub EnsureColumn(table As DataTable, columnName As String)
        If Not table.Columns.Contains(columnName) Then
            table.Columns.Add(columnName, GetType(String))
        End If
    End Sub

    Private Sub BtnXoaTimKiem_Click(sender As Object, e As EventArgs) Handles BtnXoaTimKiem.Click
        Txt_hovatentk.Clear()
        Com_donvitk.Text = ""
        Com_tinhtrang.SelectedIndex = -1 ' Chưa chọn gì (rỗng)
        TimKiem()
    End Sub
    ' Biến Timer cấp Form (đặt ở đầu Form nếu cần sử dụng nhiều lần)
    Private Timer_ThongBao As New Timer()
    Private Sub Btn_DeleteAll_Click(sender As Object, e As EventArgs) Handles Btn_DeleteAll.Click
        ' Hỏi xác nhận trước
        Dim result = MessageBox.Show("Bạn có chắc muốn xóa toàn bộ dữ liệu trong CSDL?", "CẢNH BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        ' Nếu bấm Không thì thoát ngay, không làm gì
        If result <> DialogResult.Yes Then Exit Sub

        ' Chỉ khi người dùng chọn "Yes" mới khóa nút
        With Btn_DeleteAll
            .Enabled = False
            .Text = "Đang xử lý..."
            .BackColor = Color.LightGreen
        End With

        Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Danh sách các bảng cần xóa dữ liệu
                Dim tables As String() = {"THONG_KE"} ' Có thể thêm các bảng khác nếu cần

                For Each tableName In tables
                    Using deleteCmd As New OleDbCommand("DELETE FROM [" & tableName & "]", conn)
                        deleteCmd.ExecuteNonQuery()
                    End Using
                Next

                With LabelTQS
                    .Text = "✅ Đã xóa toàn bộ dữ liệu trong CSDL."
                    .Visible = True
                End With
            End Using

        Catch ex As Exception
            With LabelTQS
                .Text = "❌ Lỗi khi xóa CSDL: " & ex.Message
                .Visible = True
            End With

        Finally
            ' Mở lại nút và reset trạng thái
            With Btn_DeleteAll
                .Enabled = True
                .Text = "Xóa tất cả"
                .BackColor = SystemColors.Control
            End With

            LoadDataGrid()
        End Try
    End Sub


    Private Sub Btn_XoaDoiTuong_Click(sender As Object, e As EventArgs) Handles Btn_XoaDoiTuong.Click
        If DataGridView1.CurrentCell Is Nothing Then
            MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim rowIndex = DataGridView1.CurrentCell.RowIndex
        Dim stt = Convert.ToInt32(DataGridView1.Rows(rowIndex).Cells("STT").Value)
        Dim hoTen = DataGridView1.Rows(rowIndex).Cells("HOVATEN").Value.ToString
        Dim soHieu = DataGridView1.Rows(rowIndex).Cells("SOHIEU").Value.ToString
        Dim vaoCand = DataGridView1.Rows(rowIndex).Cells("VAOCAND").Value.ToString
        Dim donVi = DataGridView1.Rows(rowIndex).Cells("DONVI").Value.ToString

        Dim confirmMessage = $"Bạn có chắc chắn muốn xóa dòng dữ liệu này?{vbCrLf}" &
                         $"Họ tên:   {hoTen}{vbCrLf}" &
                         $"Số hiệu:  {soHieu}{vbCrLf}" &
                         $"Vào CAND: {vaoCand}{vbCrLf}" &
                         $"Đơn vị:   {donVi}"

        Dim confirm = MessageBox.Show(confirmMessage, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then Exit Sub

        Try
            ' Xóa dòng khỏi CSDL Access
            Dim connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={csdlaccesschinh}"
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim deleteCmd = New OleDbCommand("DELETE FROM THONG_KE WHERE STT = ?", conn)
                deleteCmd.Parameters.AddWithValue("?", stt)
                deleteCmd.ExecuteNonQuery()
            End Using
            ' Ghi nhật ký
            GhiNhatKy($"Đã xóa dòng có STT = {stt}, Họ tên = {hoTen}")

            ' Đánh lại STT trong bảng
            ReorderSTT()

            ' Làm mới dữ liệu trong DataGridView để tránh dữ liệu trùng lặp
            LoadDataGrid()
            ' Thông báo đã xóa thành công
            MessageBox.Show("Dữ liệu đã được xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi xóa dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ReorderSTT()
        ' Đảm bảo rằng STT trong bảng THONG_KE được đánh lại chính xác sau khi xóa
        Try
            Dim connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={csdlaccesschinh}"
            Using conn As New OleDbConnection(connStr)
                conn.Open()

                ' Tạo câu lệnh để lấy tất cả các dòng trong bảng THONG_KE, sắp xếp theo STT
                Dim selectCmd As New OleDbCommand("SELECT STT FROM THONG_KE ORDER BY STT", conn)
                Dim reader As OleDbDataReader = selectCmd.ExecuteReader()

                ' Đọc từng dòng và cập nhật lại STT
                Dim newSTT As Integer = 1
                While reader.Read()
                    Dim updateCmd As New OleDbCommand("UPDATE THONG_KE SET STT = ? WHERE STT = ?", conn)
                    updateCmd.Parameters.AddWithValue("?", newSTT)
                    updateCmd.Parameters.AddWithValue("?", reader("STT"))
                    updateCmd.ExecuteNonQuery()

                    newSTT += 1
                End While
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi đánh lại STT: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadDataGrid()
        Try
            Dim tenFont As String = My.Settings.SysFontName
            Dim coFont As Single = My.Settings.SysFontSize
            ' Kiểm tra nếu font không hợp lệ (chuỗi trống hoặc font không tồn tại)
            If String.IsNullOrEmpty(tenFont) OrElse Not FontFamily.Families.Any(Function(f) f.Name.Equals(tenFont, StringComparison.OrdinalIgnoreCase)) Then
                tenFont = "Arial" ' Thay thế bằng font mặc định nếu font không hợp lệ
            End If

            ' Kiểm tra cỡ chữ hợp lệ (phải lớn hơn 0)
            If coFont <= 0 Then
                coFont = 10 ' Thay thế bằng cỡ chữ mặc định nếu cỡ chữ không hợp lệ
            End If

            ' Định nghĩa chuỗi kết nối
            Dim connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={csdlaccesschinh}"
            Dim dt As New DataTable()

            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim query = "SELECT * FROM THONG_KE ORDER BY STT ASC"

                Using cmd As New OleDbCommand(query, conn)
                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            ' Đặt DataSource cho DataGridView
            DataGridView1.DataSource = dt

            ' Áp dụng font và cỡ chữ từ My.Settings vào DataGridView
            With DataGridView1
                .Font = New Font(tenFont, coFont)
                .ColumnHeadersDefaultCellStyle.Font = New Font(tenFont, coFont, FontStyle.Bold)
                .RowTemplate.DefaultCellStyle.Font = New Font(tenFont, coFont)
            End With
            Dim columnHeaders As New Dictionary(Of String, String) From {
    {"STT", "Số TT"},
    {"HOVATEN", "Họ và tên"},
    {"SOHIEU", "Số hiệu"},
    {"VAOCAND", "Vào CAND"},
    {"DONVI", "Đơn vị"},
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

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    ' Khai báo TimerHighlight trong phần khai báo của Form (có WithEvents)
    Private WithEvents TimerHighlight As New Timer()

    Private Sub ScrollLeftAndHighlight(sender As Object, e As EventArgs) Handles BtnScrollLeft.Click
        Try
            ' Đổi màu nền của nút sang cam khi nhấn
            Dim btn As Button = CType(sender, Button)
            btn.BackColor = Color.Orange

            ' Cuộn sang trái
            Dim newValue = Math.Max(0, DataGridView1.HorizontalScrollingOffset - 300)
            DataGridView1.HorizontalScrollingOffset = newValue

            ' Bắt đầu Timer để khôi phục màu nền sau khi cuộn
            TimerHighlight.Start()
        Catch ex As Exception
            ' Hiển thị thông báo lỗi nếu cuộn không thành công
            MessageBox.Show("Không thể cuộn trái: " & ex.Message)
        End Try
    End Sub

    ' Hàm cuộn sang phải và đổi màu nền của nút sang cam
    Private Sub ScrollRightAndHighlight(sender As Object, e As EventArgs) Handles BtnScrollRight.Click
        Try
            ' Đổi màu nền của nút sang cam khi nhấn
            Dim btn As Button = CType(sender, Button)
            btn.BackColor = Color.Orange

            ' Cuộn sang phải
            Dim newValue = DataGridView1.HorizontalScrollingOffset + 300
            DataGridView1.HorizontalScrollingOffset = newValue

            ' Bắt đầu Timer để khôi phục màu nền sau khi cuộn
            TimerHighlight.Start()
        Catch ex As Exception
            ' Hiển thị thông báo lỗi nếu cuộn không thành công
            MessageBox.Show("Không thể cuộn phải: " & ex.Message)
        End Try
    End Sub

    ' Sự kiện Timer để khôi phục màu nền về trạng thái ban đầu sau khi nhấn nút
    Private Sub TimerHighlight_Tick(sender As Object, e As EventArgs) Handles TimerHighlight.Tick
        ' Dừng Timer sau khi thực hiện một lần
        TimerHighlight.Stop()

        ' Khôi phục lại màu nền của các nút cuộn về mặc định
        BtnScrollLeft.BackColor = SystemColors.Control
        BtnScrollRight.BackColor = SystemColors.Control
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class


