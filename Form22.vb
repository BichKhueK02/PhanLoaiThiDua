'Form22.vb - Quản lý bảng TD_TAPTHE từ Access phụ
Imports System.Data.OleDb
Imports Microsoft.Office.Interop
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form22
    Dim bo_nguon As New DataTable
    Dim du_lieu As New OleDbDataAdapter
    Dim lenh_luu As New OleDbCommandBuilder
    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu
    Private dtTHONGKE As New DataTable
    Private Sub Form22_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Thiết lập form
        Me.WindowState = FormWindowState.Maximized
        Me.MaximizeBox = True
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)

        ' Load dữ liệu
        Using conn As New OleDbConnection(connStr)
            Try
                conn.Open()
                Dim sql As String = "SELECT * FROM TD_TAPTHE ORDER BY NAM"
                Dim da As New OleDbDataAdapter(sql, conn)
                dtTHONGKE.Clear()
                da.Fill(dtTHONGKE)
                DataGridView1.DataSource = dtTHONGKE
            Catch ex As Exception
                MessageBox.Show("Không thể kết nối CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End Using

        ' Ẩn cột ID nếu có
        If DataGridView1.Columns.Contains("ID") Then
            DataGridView1.Columns("ID").Visible = False
        End If

        ' Danh sách cột và tiêu đề
        Dim tenCot() As String = {"NAM", "D", "TTM", "TCT", "THC", "C1", "C2", "C3", "CCG", "GHI_CHU"}
        Dim tenHienThi As New Dictionary(Of String, String) From {
        {"NAM", "Năm"},
        {"D", "Tiểu đoàn 2"},
        {"TTM", "Tổ Tham mưu"},
        {"TCT", "Tổ Chính trị"},
        {"THC", "Tổ Hậu cần"},
        {"C1", "Đại đội 1"},
        {"C2", "Đại đội 2"},
        {"C3", "Đại đội 3"},
        {"CCG", "Đại đội Cơ giới"},
        {"GHI_CHU", "Ghi chú"}
    }
        ' Giá trị cho ComboBox
        Dim luaChon() As String = {"HXSNV", "HTTNV", "HTNV", "Không HTNV", "Không xét"}
        Try
            For Each cot As String In tenCot
                If DataGridView1.Columns.Contains(cot) Then
                    ' Gán tiêu đề tiếng Việt
                    DataGridView1.Columns(cot).HeaderText = tenHienThi(cot)

                    ' Với các cột đơn vị, thay thế bằng ComboBox
                    If {"D", "TTM", "TCT", "THC", "C1", "C2", "C3", "CCG"}.Contains(cot) Then
                        Dim chiSoGoc As Integer = DataGridView1.Columns(cot).Index
                        Dim colCombo As New DataGridViewComboBoxColumn With {
                        .Name = cot & "_COMBO",
                        .HeaderText = tenHienThi(cot),
                        .DataPropertyName = cot,
                        .DisplayIndex = chiSoGoc,
                        .FlatStyle = FlatStyle.Flat
                    }
                        colCombo.Items.AddRange(luaChon)
                        DataGridView1.Columns.Add(colCombo)
                        DataGridView1.Columns(cot).Visible = False
                    End If
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tạo ComboBox cho các cột: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Căn chỉnh lưới
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Hiển thị tổng số dòng
        Dim tongDong = DataGridView1.Rows.Cast(Of DataGridViewRow).Count(Function(r) Not r.IsNewRow AndAlso r.Visible)
        Label2.Text = "Tổng cộng: " & tongDong & " năm./."
        ' Gọi các hàm phụ nếu cần
        LoadDataGrid()
        LoadNamFromDatabase()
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
            Dim connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={csdlaccessphu}"
            Dim dt As New DataTable()
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim query = "SELECT * FROM TD_TAPTHE ORDER BY NAM"

                Using cmd As New OleDbCommand(query, conn)
                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
            DataGridView1.DataSource = dt
            With DataGridView1
                .Font = New Font(tenFont, coFont)
                .ColumnHeadersDefaultCellStyle.Font = New Font(tenFont, coFont, FontStyle.Bold)
                .RowTemplate.DefaultCellStyle.Font = New Font(tenFont, coFont)
            End With
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellValueChanged
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim columnName As String = DataGridView1.Columns(e.ColumnIndex).Name
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            ' Danh sách các cột combobox mới
            Dim comboColumns As String() = {
            "D_COMBO", "TTM_COMBO", "TCT_COMBO", "THC_COMBO",
            "C1_COMBO", "C2_COMBO", "C3_COMBO", "CCG_COMBO"
        }
            ' Nếu là cột ComboBox thì gọi hàm lưu
            If comboColumns.Contains(columnName) Then
                LuuComboMoi(row, columnName)
            ElseIf columnName = "GHI_CHU" Then
                Dim sttValue As Object = row.Cells("NAM").Value
                Dim ghiChuValue As Object = row.Cells("GHI_CHU").Value
                If IsNumeric(sttValue) Then
                    DataGridView1.EndEdit()
                    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu
                    Using conn As New OleDbConnection(connStr)
                        Try
                            conn.Open()
                            Dim sql As String = "UPDATE TD_TAPTHE SET GHI_CHU = ? WHERE NAM = ?"
                            Using cmd As New OleDbCommand(sql, conn)
                                cmd.Parameters.AddWithValue("?", ghiChuValue?.ToString())
                                cmd.Parameters.AddWithValue("?", Convert.ToInt32(sttValue))
                                cmd.ExecuteNonQuery()
                            End Using
                        Catch ex As Exception
                            MessageBox.Show("Lỗi khi lưu GHI_CHU: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End Using
                End If
            End If
        End If
    End Sub

    Private Sub LuuComboMoi(row As DataGridViewRow, columnName As String)
        Try
            Dim stt As Object = row.Cells("NAM").Value
            If Not IsNumeric(stt) Then Exit Sub
            ' Tên cột thực trong CSDL (loại bỏ "_COMBO" phía sau)
            Dim tenCot As String = columnName.Replace("_COMBO", "")
            Dim giaTri As Object = row.Cells(columnName).Value
            Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim sql As String = $"UPDATE TD_TAPTHE SET [{tenCot}] = ? WHERE NAM = ?"
                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.AddWithValue("?", giaTri?.ToString())
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(stt))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                Dim tenCot As String = DataGridView1.Columns(e.ColumnIndex).Name

                ' Kiểm tra nếu cột được click là "NAM"
                If String.Equals(tenCot, "NAM", StringComparison.OrdinalIgnoreCase) Then
                    Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

                    Dim thongTin As String = ""
                    thongTin &= "🔹 D: " & row.Cells("D").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 TTM: " & row.Cells("TTM").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 TCT: " & row.Cells("TCT").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 THC: " & row.Cells("THC").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 C1: " & row.Cells("C1").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 C2: " & row.Cells("C2").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 C3: " & row.Cells("C3").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 CCG: " & row.Cells("CCG").Value?.ToString() & vbCrLf
                    thongTin &= "🔹 Ghi chú: " & row.Cells("GHI_CHU").Value?.ToString()
                    ' Hiển thị form thông báo
                    Dim frmThongBao As New Form17(thongTin)
                    frmThongBao.Show()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub
    Private Sub Btn_addnam_Click(sender As Object, e As EventArgs) Handles Btn_addnam.Click
        Try
            ' Nhập năm từ người dùng
            Dim nhapNam As String = InputBox("Nhập năm cần thêm (VD: 2025):", "Thêm Năm")
            If String.IsNullOrWhiteSpace(nhapNam) Then
                MessageBox.Show("Bạn chưa nhập năm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Kiểm tra xem nhập có phải là số hay không
            If Not Integer.TryParse(nhapNam, Nothing) Then
                MessageBox.Show("Giá trị nhập không hợp lệ! Vui lòng nhập số năm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            ' Kiểm tra năm có đúng 4 chữ số và nằm trong khoảng hợp lệ
            Dim namValue As Integer = Convert.ToInt32(nhapNam)
            If nhapNam.Length <> 4 OrElse namValue < 1900 OrElse namValue > 2100 Then
                MessageBox.Show("Năm phải gồm 4 chữ số và nằm trong khoảng từ 1900 đến 2100!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            ' Chuỗi kết nối
            Dim sourceConnStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu
            Using conn As New OleDb.OleDbConnection(sourceConnStr)
                conn.Open()
                ' Kiểm tra năm đã tồn tại chưa
                Dim checkCmd As New OleDb.OleDbCommand("SELECT COUNT(*) FROM TD_TAPTHE WHERE NAM = ?", conn)
                checkCmd.Parameters.AddWithValue("?", nhapNam)
                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If count > 0 Then
                    MessageBox.Show("Năm " & nhapNam & " đã tồn tại trong dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                ' Thêm dòng mới
                Dim insertCmd As New OleDb.OleDbCommand("INSERT INTO TD_TAPTHE (NAM) VALUES (?)", conn)
                insertCmd.Parameters.AddWithValue("?", nhapNam)
                insertCmd.ExecuteNonQuery()
                ' --- Đánh lại STT sau khi thêm ---
                ' Lấy toàn bộ dữ liệu đã sắp xếp theo NAM tăng dần
                Dim selectCmd As New OleDb.OleDbCommand("SELECT ID FROM TD_TAPTHE ORDER BY NAM ASC", conn)
                Dim reader As OleDb.OleDbDataReader = selectCmd.ExecuteReader()
                Dim danhSachID As New List(Of Integer)
                While reader.Read()
                    danhSachID.Add(reader.GetInt32(0)) ' giả sử cột ID là khóa chính dạng số
                End While
                reader.Close()

                ' Cập nhật lại STT từng dòng
                Dim stt As Integer = 1
                For Each id In danhSachID
                    Dim updateCmd As New OleDb.OleDbCommand("UPDATE TD_TAPTHE SET STT = ? WHERE ID = ?", conn)
                    updateCmd.Parameters.AddWithValue("?", stt)
                    updateCmd.Parameters.AddWithValue("?", id)
                    updateCmd.ExecuteNonQuery()
                    stt += 1
                Next
                Label3.Text = "Đã thêm năm " & nhapNam & " và đánh lại số thứ tự!"
                conn.Close()
            End Using
            LoadDataGrid()
            LoadNamFromDatabase()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Btn_XoaDoiTuong_Click(sender As Object, e As EventArgs) Handles Btn_XoaDoiTuong.Click
        If DataGridView1.CurrentCell Is Nothing Then
            MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim rowIndex = DataGridView1.CurrentCell.RowIndex
        Dim nam = DataGridView1.Rows(rowIndex).Cells("NAM").Value.ToString()
        Dim confirmMessage = $"Đồng chí có chắc chắn muốn xóa kết quả thống kê năm {nam}"
        Dim confirm = MessageBox.Show(confirmMessage, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then Exit Sub
        Try
            ' Xóa dòng khỏi CSDL Access theo giá trị duy nhất NAM
            Dim connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={csdlaccessphu}"
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim deleteCmd = New OleDbCommand("DELETE FROM TD_TAPTHE WHERE NAM = ?", conn)
                deleteCmd.Parameters.AddWithValue("?", nam)
                deleteCmd.ExecuteNonQuery()
            End Using
            ' Ghi nhật ký
            GhiNhatKy($"Đã xóa dòng có NAM = {nam}")
            ' Đánh lại STT
            Danhlaicotstt()
            ' Tải lại dữ liệu
            LoadDataGrid()
            LoadNamFromDatabase()

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi xóa dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Danhlaicotstt()
        Try
            Dim connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={csdlaccessphu}"
            Using conn As New OleDbConnection(connStr)
                conn.Open()

                ' Lấy toàn bộ dữ liệu theo thứ tự NAM tăng dần
                Dim dt As New DataTable()
                Dim query = "SELECT NAM FROM TD_TAPTHE ORDER BY NAM ASC"
                Using cmd As New OleDbCommand(query, conn)
                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using

                ' Đánh lại STT từ 1
                Dim stt = 1
                For Each row As DataRow In dt.Rows
                    Dim namValue = row("NAM")
                    Using updateCmd As New OleDbCommand("UPDATE TD_TAPTHE SET STT = ? WHERE NAM = ?", conn)
                        updateCmd.Parameters.AddWithValue("?", stt)
                        updateCmd.Parameters.AddWithValue("?", namValue)
                        updateCmd.ExecuteNonQuery()
                    End Using
                    stt += 1
                Next

            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi đánh lại STT: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadNamFromDatabase()
        ' Kết nối tới cơ sở dữ liệu
        Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu ' csdlaccessphu là biến cục bộ chứa đường dẫn đến CSDL
        Using conn As New OleDb.OleDbConnection(connStr)
            Try
                conn.Open()

                ' Truy vấn lấy cột NAM trong bảng TD_TAPTHE
                Dim query As String = "SELECT NAM FROM TD_TAPTHE ORDER BY NAM"
                Using cmd As New OleDb.OleDbCommand(query, conn)
                    Using reader As OleDb.OleDbDataReader = cmd.ExecuteReader()
                        ' Xóa tất cả các mục hiện có trong ComboBox trước khi thêm mới
                        Com_namtk.Items.Clear()

                        ' Thêm "Tất cả" vào đầu ComboBox
                        Com_namtk.Items.Add("Tất cả")

                        ' Duyệt qua từng dòng và thêm giá trị NAM vào ComboBox
                        While reader.Read()
                            Com_namtk.Items.Add(reader("NAM").ToString())
                        End While
                    End Using
                End Using
            Catch ex As Exception
                ' Hiển thị lỗi nếu không thể kết nối hoặc thực thi truy vấn
                MessageBox.Show("Lỗi kết nối CSDL: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Com_namtk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_namtk.SelectedIndexChanged
        If dtTHONGKE Is Nothing OrElse dtTHONGKE.Rows.Count = 0 Then Exit Sub

        Dim selectedNam As String = Com_namtk.SelectedItem.ToString()

        If selectedNam = "Tất cả" Then
            DataGridView1.DataSource = dtTHONGKE
        Else
            ' Tạo bản sao đã lọc
            Dim filteredTable As DataTable = dtTHONGKE.Clone()
            For Each row As DataRow In dtTHONGKE.Select("NAM = '" & selectedNam & "'")
                filteredTable.ImportRow(row)
            Next
            DataGridView1.DataSource = filteredTable
        End If
    End Sub
    ' Giải phóng đối tượng COM
    Private Sub ReleaseComObject(ByVal obj As Object)
        Try
            If obj IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
                obj = Nothing
            End If
        Catch
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub
    Private Sub Btn_xuatfileexcel_Click(sender As Object, e As EventArgs) Handles Btn_xuatfileexcel.Click
        Dim excelSavePath As String = ""

        Try
            ' Hộp thoại chọn nơi lưu file Excel
            Dim sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files|*.xlsx"
            sfd.Title = "Chọn nơi lưu tệp Excel"
            sfd.FileName = "TD_TAPTHE.xlsx"
            If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub

            excelSavePath = sfd.FileName

            ' Lấy dữ liệu từ Access
            Dim dt As New DataTable()
            Dim connStr As String = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={csdlaccessphu}"
            Using conn As New OleDb.OleDbConnection(connStr)
                conn.Open()
                Dim cmd As New OleDb.OleDbCommand("SELECT * FROM TD_TAPTHE ORDER BY NAM", conn)
                Dim adapter As New OleDb.OleDbDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

            ' Bỏ cột ID nếu tồn tại
            If dt.Columns.Contains("ID") Then dt.Columns.Remove("ID")

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Tạo ứng dụng Excel
            Dim excelApp As New Microsoft.Office.Interop.Excel.Application
            Dim workbook = excelApp.Workbooks.Add()
            Dim sheet = CType(workbook.Sheets(1), Microsoft.Office.Interop.Excel.Worksheet)

            ' Ghi tiêu đề cột
            For col = 0 To dt.Columns.Count - 1
                sheet.Cells(1, col + 1).Value = dt.Columns(col).ColumnName
            Next

            ' Ghi dữ liệu bằng mảng 2 chiều
            Dim rowsCount As Integer = dt.Rows.Count
            Dim colsCount As Integer = dt.Columns.Count
            Dim data(rowsCount - 1, colsCount - 1) As Object
            For r = 0 To rowsCount - 1
                For c = 0 To colsCount - 1
                    data(r, c) = dt.Rows(r)(c).ToString()
                Next
            Next
            sheet.Range(sheet.Cells(2, 1), sheet.Cells(rowsCount + 1, colsCount)).Value = data
            sheet.Columns.AutoFit()

            ' Lưu file
            workbook.SaveAs(excelSavePath)
            workbook.Close(False)
            excelApp.Quit()

            ' Giải phóng tài nguyên
            ReleaseComObject(sheet)
            ReleaseComObject(workbook)
            ReleaseComObject(excelApp)

            ' Thông báo và hỏi có mở file không
            Dim result = MessageBox.Show("✅ Xuất thành công!" & vbCrLf & "Bạn có muốn mở tệp vừa xuất không?", "Hoàn tất", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
            If result = DialogResult.OK Then
                Dim openExcel As New ProcessStartInfo()
                openExcel.FileName = "explorer.exe"
                openExcel.Arguments = """" & excelSavePath & """"
                Process.Start(openExcel)
            End If

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi xuất Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class
