
Imports System.Data.OleDb
Imports System.Reflection.Emit
Imports DocumentFormat.OpenXml.ExtendedProperties
Public Class Form3
    'Chân trời sự kiện
    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
    Dim connString As String = connectionString
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Me.MaximizeBox = True
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterScreen
        Txt_hovatentk.Focus()
        AddHandler Com_donvitk.TextChanged, AddressOf TimKiem
        AddHandler Txt_hovatentk.TextChanged, AddressOf TimKiem
        Com_ChonThang.Items.Clear()
        Com_ChonThang.Items.Add("THANG_12")
        For i As Integer = 1 To 11
            Com_ChonThang.Items.Add("THANG_" & i.ToString())
        Next
        Dim thangHienTai As Integer = DateTime.Now.Month
        Dim giaTriThang As String = "THANG_" & thangHienTai.ToString()
        If Com_ChonThang.Items.Contains(giaTriThang) Then
            Com_ChonThang.SelectedItem = giaTriThang
        End If
        LoadDataAndRefresh()
        RefreshDataGridView()
    End Sub

    Public Sub RefreshDataGridView()
        Try
            Dim dt As New DataTable()
            Dim selectQuery As String = "SELECT * FROM DANH_SACH ORDER BY STT ASC"
            ' Kết nối tới CSDL Access và nạp lại dữ liệu vào DataGridView
            Using conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
                conn.Open()
                Using cmd As New OleDbCommand(selectQuery, conn)
                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(dt) ' Lấy dữ liệu và điền vào DataTable
                    End Using
                End Using
            End Using
            ' Cập nhật DataGridView1 bằng dữ liệu mới

            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi làm mới DataGridView: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Private Sub Form3_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim frmTrangChu = System.Windows.Forms.Application.OpenForms().OfType(Of TrangChu)().FirstOrDefault()
        If frmTrangChu IsNot Nothing Then
            frmTrangChu.Show()
        Else
            Dim frm2 As New TrangChu()
            frm2.Show()
        End If
        GhiNhatKy("Dong trang dieu chinh phan loai")
    End Sub

    Private Sub FormatDataGridView()
        Try
            ' Tạm ngưng vẽ để tăng tốc khi thiết lập hàng loạt
            DataGridView1.SuspendLayout()
            ' Bật DoubleBuffered để cuộn mượt và tránh nhấp nháy
            Dim dgvType As Type = GetType(DataGridView)
            Dim pi = dgvType.GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
            If pi IsNot Nothing Then pi.SetValue(DataGridView1, True, Nothing)
            ' Chuẩn bị font dùng chung
            Dim fontName = My.Settings.SysFontName
            Dim fontSize = My.Settings.SysFontSize
            Dim userFont As New Font(fontName, fontSize)
            Dim headerFont As New Font(fontName, fontSize, FontStyle.Bold)
            With DataGridView1
                ' Định dạng chung
                .DefaultCellStyle.Font = userFont
                .DefaultCellStyle.ForeColor = Color.Black
                .DefaultCellStyle.BackColor = Color.White
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                .ColumnHeadersDefaultCellStyle.Font = headerFont
                .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
                .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .CellBorderStyle = DataGridViewCellBorderStyle.Single
                .BorderStyle = BorderStyle.FixedSingle
                .ReadOnly = True
            End With
            ' Thiết lập căn lề riêng cho các cột cần thiết (theo tên cột nếu tồn tại)
            Dim canGiua() = {"SOHIEU", "NAMSINH", "CAPBAC", "CHUCVU", "DONVI", "PHANLOAI"}
            Dim canTrai() = {"HOVATEN", "QUEQUAN"}
            For Each col As DataGridViewColumn In DataGridView1.Columns
                If canGiua.Contains(col.Name) Then
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                ElseIf canTrai.Contains(col.Name) Then
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi định dạng bảng: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            ' Tiếp tục vẽ lại DataGridView
            DataGridView1.ResumeLayout()
        End Try
    End Sub

    Private Sub SetColumnWidths()
        Dim columnSettings As New Dictionary(Of String, (Header As String, WidthPercent As Single)) From {
        {"STT", ("Stt", 5)},
        {"HOVATEN", ("Họ tên", 15)},
        {"SOHIEU", ("Số hiệu", 8)},
        {"NAMSINH", ("Năm sinh", 8)},
        {"QUEQUAN", ("Quê quán", 24)},
        {"VAOCAND", ("Vào CAND", 8)},
        {"CAPBAC", ("Cấp bậc", 7)},
        {"CHUCVU", ("Chức vụ", 7)},
        {"DONVI", ("Đơn vị", 8)},
        {"PHANLOAI", ("Phân loại", 10)}
    }

        Dim totalWidth As Integer = DataGridView1.Width
        If DataGridView1.Controls.OfType(Of VScrollBar)().Any(Function(v) v.Visible) Then
            totalWidth -= SystemInformation.VerticalScrollBarWidth
        End If

        For Each col As DataGridViewColumn In DataGridView1.Columns
            If columnSettings.ContainsKey(col.Name) Then
                Dim setting = columnSettings(col.Name)
                Dim colWidth As Integer = CInt(totalWidth * setting.WidthPercent / 100)

                With col
                    .HeaderText = setting.Header
                    .MinimumWidth = CInt(colWidth * 0.7)
                    .Width = colWidth
                    .FillWeight = setting.WidthPercent
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    .SortMode = DataGridViewColumnSortMode.NotSortable
                End With
            End If
        Next

        With DataGridView1
            .SuspendLayout()
            Dim userFont As New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            Dim headerFont As New Font(My.Settings.SysFontName, My.Settings.SysFontSize + 1, FontStyle.Bold)
            ' Thiết lập cơ bản, quan trọng thôi
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .RowHeadersVisible = False
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.Single
            .GridColor = Color.Gainsboro
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.Gainsboro
            .ColumnHeadersDefaultCellStyle.Font = headerFont
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.Font = userFont
            .DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke
            ' Tắt resize để tránh lag khi load
            .AllowUserToResizeRows = False
            .AllowUserToResizeColumns = False
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            .ResumeLayout()
        End With
    End Sub



    Private Sub UpdateRowCount()
        Dim count As Integer = DataGridView1.Rows.Cast(Of DataGridViewRow)().
                           Count(Function(row) Not String.IsNullOrEmpty(row.Cells("HOVATEN").Value?.ToString()))
        Tongso.Text = "Tổng cộng: " & count.ToString() & " đồng chí"
    End Sub
    Private Sub TimKiem()
        Try
            ' Lấy giá trị từ các trường tìm kiếm
            Dim hoTen As String = Txt_hovatentk.Text.Trim()
            Dim donVi As String = Com_donvitk.Text.Trim()
            Dim phanLoai As String = Com_phanloaitk.Text.Trim()
            Using conn As New OleDbConnection(connString)
                conn.Open()
                ' Truy vấn cơ sở dữ liệu
                Dim query As String = "SELECT * FROM [DANH_SACH] ORDER BY STT"
                Dim adapter As New OleDbDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                ' Nếu không có giá trị tìm kiếm nào, hiển thị tất cả dữ liệu
                If String.IsNullOrEmpty(hoTen) AndAlso String.IsNullOrEmpty(donVi) AndAlso String.IsNullOrEmpty(phanLoai) Then
                    DataGridView1.DataSource = table
                    Exit Sub
                End If
                ' Lọc dữ liệu theo các điều kiện tìm kiếm
                Dim filteredData = table.AsEnumerable().Where(Function(row) _
                (String.IsNullOrEmpty(hoTen) OrElse row.Field(Of String)("HOVATEN").Contains(hoTen, StringComparison.OrdinalIgnoreCase)) AndAlso
                (String.IsNullOrEmpty(donVi) OrElse row.Field(Of String)("DONVI").Contains(donVi, StringComparison.OrdinalIgnoreCase)) AndAlso
                (String.IsNullOrEmpty(phanLoai) OrElse row.Field(Of String)("PHANLOAI").Contains(phanLoai, StringComparison.OrdinalIgnoreCase))
            )
                ' Nếu có dữ liệu lọc, hiển thị, nếu không hiển thị tất cả
                If filteredData.Any() Then
                    DataGridView1.DataSource = filteredData.CopyToDataTable()
                Else
                    DataGridView1.DataSource = table
                End If

                ' Cập nhật số dòng hiển thị
                UpdateRowCount()

                ' Kiểm tra nếu có ít nhất 1 dòng, chọn dòng đầu tiên và cập nhật con trỏ
                If DataGridView1.Rows.Count > 0 Then
                    DataGridView1.ClearSelection()
                    DataGridView1.Rows(0).Selected = True

                    ' Tìm cột đầu tiên không bị ẩn và đặt CurrentCell
                    For Each column As DataGridViewColumn In DataGridView1.Columns
                        If column.Visible Then
                            DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(column.Index)
                            Exit For
                        End If
                    Next
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lọc dữ liệu: " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles DataGridView1.DataBindingComplete
        UpdateRowCount() ' Cập nhật khi dữ liệu trong DataGridView đã hoàn tất
    End Sub
    Private Sub Txt_hovatentk_TextChanged(sender As Object, e As EventArgs) Handles Txt_hovatentk.TextChanged
        TimKiem()
    End Sub
    Private Sub Com_donvitk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_donvitk.SelectedIndexChanged
        TimKiem()
    End Sub
    Private Sub Com_phanloaitk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_phanloaitk.SelectedIndexChanged
        TimKiem()
    End Sub
    Private Sub Com_phanloaitk_TextChanged(sender As Object, e As EventArgs) Handles Com_phanloaitk.TextChanged
        TimKiem()
    End Sub
    Private Sub RefreshData()
        DataGridView1.DataSource = Nothing
        LoadData()
        DataGridView1.Columns("STT").ReadOnly = True
    End Sub

    Private Sub DataGridView1_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.ColumnHeaderMouseClick
        If DataGridView1.Columns(e.ColumnIndex).Name = "STT" Then
            If DataGridView1.SortOrder = SortOrder.Ascending Then
                DataGridView1.Sort(DataGridView1.Columns("STT"), System.ComponentModel.ListSortDirection.Descending)
            Else
                DataGridView1.Sort(DataGridView1.Columns("STT"), System.ComponentModel.ListSortDirection.Ascending)
            End If
        End If
    End Sub
    Private Sub DataGridView1_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataGridView1.RowsAdded
        If DataGridView1.Rows.Count > 1 Then
            DataGridView1.Rows(DataGridView1.Rows.Count - 2).Cells("STT").Value = DataGridView1.Rows.Count - 1
        End If
    End Sub
    Private Sub Btn_xoa_loc_Click_1(sender As Object, e As EventArgs) Handles Btn_xoa_loc.Click
        If String.IsNullOrEmpty(Txt_hovatentk.Text) AndAlso
           String.IsNullOrEmpty(Com_donvitk.Text) AndAlso
           String.IsNullOrEmpty(Com_phanloaitk.Text) Then
            Exit Sub
        End If
        Txt_hovatentk.Clear()
        Com_donvitk.SelectedIndex = -1
        Com_phanloaitk.SelectedIndex = -1
        TimKiem()
        GhiNhatKy("Xoa tim kiem data cua CSDL")
    End Sub
    Private Sub LoadDataWithSTT()
        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()
                Dim query As String = "SELECT * FROM [DANH_SACH]"
                Dim adapter As New OleDbDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                If Not table.Columns.Contains("STT") Then
                    table.Columns.Add("STT", GetType(Integer))
                End If
                For i As Integer = 0 To table.Rows.Count - 1
                    table.Rows(i)("STT") = i + 1
                Next
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load dữ liệu: " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellClick_tk(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Dim soHieuValue As String = row.Cells("SOHIEU").Value.ToString()
            Try
                Using conn As New OleDbConnection(connectionString)
                    conn.Open()
                    Dim query As String = "SELECT STT FROM DANH_SACH WHERE SOHIEU = ?"
                    Using cmd As New OleDbCommand(query, conn)
                        cmd.Parameters.AddWithValue("?", soHieuValue)
                        ' Lấy STT từ CSDL
                        Dim sttValue As Object = cmd.ExecuteScalar()
                        If sttValue IsNot Nothing Then
                            Txt_stt.Text = sttValue.ToString()
                        Else
                            MessageBox.Show("Không tìm thấy số thứ tự (STT) trong CSDL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Lỗi khi truy vấn CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Txt_hoten.Text = row.Cells("HOVATEN").Value.ToString()
            Txt_sohieu.Text = row.Cells("SOHIEU").Value.ToString()
            Txt_namsinh.Text = row.Cells("NAMSINH").Value.ToString()
            Txt_quequan.Text = row.Cells("QUEQUAN").Value.ToString()
            Txt_vaocand.Text = row.Cells("VAOCAND").Value.ToString()
            Txt_capbac.Text = row.Cells("CAPBAC").Value.ToString()
            Txt_chucvu.Text = row.Cells("CHUCVU").Value.ToString()
            Com_donvi.Text = row.Cells("DONVI").Value.ToString()
            Com_phanloai.Text = row.Cells("PHANLOAI").Value.ToString()
        End If
    End Sub
    Private Sub Btn_Xoa_Click(sender As Object, e As EventArgs) Handles Btn_Xoa.Click
        Dim connString As String = connectionString
        Using conn As New OleDbConnection(connString)
            conn.Open()
            Dim queryCheck As String = "SELECT COUNT(*) FROM DANH_SACH WHERE HOVATEN = ? AND NAMSINH = ? AND QUEQUAN = ? AND VAOCAND = ? AND CAPBAC = ? AND CHUCVU = ? AND DONVI = ? AND PHANLOAI = ?"
            Dim rowCount As Integer = 0
            Using cmdCheck As New OleDbCommand(queryCheck, conn)
                With cmdCheck.Parameters
                    .AddWithValue("?", Txt_hoten.Text)
                    .AddWithValue("?", Txt_namsinh.Text)
                    .AddWithValue("?", Txt_quequan.Text)
                    .AddWithValue("?", Txt_vaocand.Text)
                    .AddWithValue("?", Txt_capbac.Text)
                    .AddWithValue("?", Txt_chucvu.Text)
                    .AddWithValue("?", Com_donvi.Text)
                    .AddWithValue("?", Com_phanloai.Text)
                End With
                rowCount = Convert.ToInt32(cmdCheck.ExecuteScalar())
            End Using
            If rowCount = 0 Then
                MessageBox.Show("Không tìm thấy dữ liệu để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            Dim message As String = $"Đồng chí có muốn xóa thông tin của:" & vbCrLf &
                             $"Họ và tên: {Txt_hoten.Text}" & vbCrLf &
                             $"Năm sinh: {Txt_namsinh.Text}" & vbCrLf &
                             $"Đơn vị: {Com_donvi.Text}"

            Dim resultConfirm As DialogResult = MessageBox.Show(message, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If resultConfirm = DialogResult.Yes Then
                ' Xóa dòng dữ liệu
                Dim deleteQuery As String = "DELETE FROM DANH_SACH WHERE HOVATEN = ? AND NAMSINH = ? AND QUEQUAN = ? AND VAOCAND = ? AND CAPBAC = ? AND CHUCVU = ? AND DONVI = ? AND PHANLOAI = ?"
                Using deleteCmd As New OleDbCommand(deleteQuery, conn)
                    With deleteCmd.Parameters
                        .AddWithValue("?", Txt_hoten.Text)
                        .AddWithValue("?", Txt_namsinh.Text)
                        .AddWithValue("?", Txt_quequan.Text)
                        .AddWithValue("?", Txt_vaocand.Text)
                        .AddWithValue("?", Txt_capbac.Text)
                        .AddWithValue("?", Txt_chucvu.Text)
                        .AddWithValue("?", Com_donvi.Text)
                        .AddWithValue("?", Com_phanloai.Text)
                    End With
                    deleteCmd.ExecuteNonQuery()
                End Using
                If DataGridView1.Rows.Count > 0 Then
                    If DataGridView1.CurrentRow IsNot Nothing Then
                        ' Tìm cột đầu tiên không bị ẩn (tránh chọn cột ID nếu nó bị ẩn)
                        Dim currentIndex As Integer = Math.Max(0, DataGridView1.CurrentRow.Index - 1)
                        ' Kiểm tra xem cột đầu tiên có visible không và cột đó có phải là cột ID không
                        If DataGridView1.Columns(0).Visible Then
                            ' Đảm bảo dòng đã chọn không phải cột bị ẩn
                            If DataGridView1.Rows(currentIndex).Cells(0).Visible Then
                                DataGridView1.CurrentCell = DataGridView1.Rows(currentIndex).Cells(0)
                            Else
                                ' Nếu ô bị ẩn, chọn cột tiếp theo không bị ẩn
                                For Each column As DataGridViewColumn In DataGridView1.Columns
                                    If column.Visible AndAlso column.Index <> 0 Then
                                        ' Tìm cột đầu tiên không bị ẩn và chọn ô trong cột đó
                                        DataGridView1.CurrentCell = DataGridView1.Rows(currentIndex).Cells(column.Index)
                                        Exit For
                                    End If
                                Next
                            End If
                        Else
                        End If
                    Else
                        ' Nếu không có dòng hiện tại, chọn dòng đầu tiên
                        DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(0)
                    End If
                End If
            End If
        End Using
        LoadData()
        GhiNhatKy("Xoa data vao CSDL")
    End Sub
    Private Sub LoadData(Optional ByVal dieuKien As String = "")
        Me.Left = (Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2
        Me.Top = (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()
                Dim query As String = "SELECT ID, STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI FROM DANH_SACH"
                If dieuKien <> "" Then query &= " WHERE " & dieuKien
                query &= " ORDER BY STT"
                Dim adapter As New OleDbDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadDataAndRefresh()
        LoadData()
        FormatDataGridView()
        If DataGridView1.ColumnCount > 0 Then
            SetColumnWidths()
        End If
        TimKiem()
        LoadDataWithSTT()
        DemPhanLoai()

        ' Không cho phép thêm dòng trống mới
        DataGridView1.AllowUserToAddRows = False

        ' Chọn dòng đầu nếu có dữ liệu
        If DataGridView1.Rows.Count > 0 Then
            If DataGridView1.Columns(0).Visible Then
                DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(0)
            End If
            DataGridView1.Rows(0).Selected = True
        End If
    End Sub

    Private Sub LoadDataToDataGridView()
        Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=your_database.accdb;"
        Dim query As String = "SELECT * FROM DANH_SACH ORDER BY STT"

        Try
            Using conn As New OleDb.OleDbConnection(connString)
                Using cmd As New OleDb.OleDbCommand(query, conn)
                    Dim dt As New DataTable()
                    Dim adapter As New OleDb.OleDbDataAdapter(cmd)
                    adapter.Fill(dt)

                    DataGridView1.DataSource = dt

                    ' Thiết lập ẩn cột ID nếu muốn
                    DataGridView1.Columns("ID").Visible = False
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load dữ liệu: " & ex.Message)
        End Try
    End Sub
    Private Sub Btn_Luu_Click(sender As Object, e As EventArgs) Handles Btn_Luu.Click
        ' Kiểm tra dữ liệu nhập
        If String.IsNullOrWhiteSpace(Txt_hoten.Text) Then
            MessageBox.Show("Vui lòng nhập họ tên.")
            Exit Sub
        End If

        If DataGridView1.CurrentRow Is Nothing OrElse DataGridView1.CurrentRow.IsNewRow Then
            MessageBox.Show("Vui lòng chọn dòng dữ liệu để sửa.")
            Exit Sub
        End If

        Dim currentID As Integer
        If Not Integer.TryParse(DataGridView1.CurrentRow.Cells("ID").Value.ToString(), currentID) Then
            MessageBox.Show("Không lấy được ID dòng đang chọn.")
            Exit Sub
        End If

        Dim sttCu As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("STT").Value)
        Dim sttMoi As Integer
        If Not Integer.TryParse(Txt_stt.Text.Trim(), sttMoi) OrElse sttMoi < 1 Then
            MessageBox.Show("STT phải là số nguyên dương hợp lệ.")
            Exit Sub
        End If

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Using trans = conn.BeginTransaction()
                    If sttMoi <> sttCu Then
                        ' Nếu STT thay đổi, điều chỉnh các bản ghi khác tương ứng
                        If sttMoi < sttCu Then
                            Dim cmdShiftDown As New OleDbCommand("UPDATE DANH_SACH SET STT = STT + 1 WHERE STT >= ? AND STT < ? AND ID <> ?", conn, trans)
                            cmdShiftDown.Parameters.AddWithValue("?", sttMoi)
                            cmdShiftDown.Parameters.AddWithValue("?", sttCu)
                            cmdShiftDown.Parameters.AddWithValue("?", currentID)
                            cmdShiftDown.ExecuteNonQuery()
                        Else
                            Dim cmdShiftUp As New OleDbCommand("UPDATE DANH_SACH SET STT = STT - 1 WHERE STT <= ? AND STT > ? AND ID <> ?", conn, trans)
                            cmdShiftUp.Parameters.AddWithValue("?", sttMoi)
                            cmdShiftUp.Parameters.AddWithValue("?", sttCu)
                            cmdShiftUp.Parameters.AddWithValue("?", currentID)
                            cmdShiftUp.ExecuteNonQuery()
                        End If
                    End If

                    ' Cập nhật dữ liệu dòng đang sửa (cả trường STT, dù có thay đổi hay không)
                    Dim cmdUpdate As New OleDbCommand("UPDATE DANH_SACH SET STT=?, HOVATEN=?, SOHIEU=?, NAMSINH=?, QUEQUAN=?, VAOCAND=?, CAPBAC=?, CHUCVU=?, DONVI=?, PHANLOAI=? WHERE ID=?", conn, trans)
                    cmdUpdate.Parameters.AddWithValue("?", sttMoi)
                    cmdUpdate.Parameters.AddWithValue("?", Txt_hoten.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Txt_sohieu.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Txt_namsinh.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Txt_quequan.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Txt_vaocand.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Txt_capbac.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Txt_chucvu.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Com_donvi.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", Com_phanloai.Text.Trim())
                    cmdUpdate.Parameters.AddWithValue("?", currentID)
                    cmdUpdate.ExecuteNonQuery()

                    trans.Commit()
                End Using
            End Using

            ' Nếu STT thay đổi, gọi cập nhật lại STT để đảm bảo thứ tự liên tục
            If sttMoi <> sttCu Then
                CapNhatLaiSTT()
            Else
                RefreshDataGridView()
            End If

            ' Chọn lại dòng vừa sửa
            For Each row As DataGridViewRow In DataGridView1.Rows
                If row.Cells("ID").Value IsNot Nothing AndAlso Convert.ToInt32(row.Cells("ID").Value) = currentID Then
                    DataGridView1.ClearSelection()
                    row.Selected = True
                    DataGridView1.FirstDisplayedScrollingRowIndex = row.Index
                    Exit For
                End If
            Next

            MessageBox.Show("Lưu dữ liệu thành công!")

        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub CapNhatLaiSTT()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim idList As New List(Of String)
                Dim query = "SELECT ID FROM DANH_SACH ORDER BY STT ASC"

                Using cmd = New OleDbCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            idList.Add(reader("ID").ToString())
                        End While
                    End Using
                End Using

                Dim stt As Integer = 1
                Using cmdUpdate = New OleDbCommand("UPDATE DANH_SACH SET STT = ? WHERE ID = ?", conn)
                    For Each id As String In idList
                        cmdUpdate.Parameters.Clear()
                        cmdUpdate.Parameters.AddWithValue("?", stt)
                        cmdUpdate.Parameters.AddWithValue("?", id)
                        cmdUpdate.ExecuteNonQuery()
                        stt += 1
                    Next
                End Using
            End Using

            RefreshDataGridView()

        Catch ex As Exception
            MessageBox.Show("Lỗi cập nhật lại STT: " & ex.Message)
            GhiNhatKy("Lỗi cập nhật lại STT: " & ex.Message)
        End Try
    End Sub


    Private Sub Them_Click(sender As Object, e As EventArgs) Handles Them.Click
        Dim frm As New Form4 ' Tạo một instance của Form3
        frm.Show()
        GhiNhatKy("Them data vao CSDL")
    End Sub
    Private Sub Btn_datlaiphanloai_Click(sender As Object, e As EventArgs) Handles Btn_datlaiphanloai.Click
        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Lệnh cập nhật toàn bộ PHANLOAI = 'Loai 2'
                Dim query As String = "UPDATE DANH_SACH SET PHANLOAI = 'Loai 2' WHERE STT >= 1"
                Using cmd As New OleDbCommand(query, conn)
                    Dim rowsUpdated As Integer = cmd.ExecuteNonQuery()
                    LoadData()
                    GhiNhatKy("Dat lai du lieu phan loai thang truoc, chuyen ve loai 2")
                End Using
            End Using
            ' Làm mới dữ liệu trên DataGridView
            RefreshData()
            SetColumnWidths()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật phân loại: " & ex.Message)
        End Try
        GhiNhatKy("Dat lai phan loai 2, reset ve mac dinh")
    End Sub
    ' Biến toàn cục đã có:
    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
    Private Sub DemPhanLoai()
        Dim loai1, loai2, loai3, loai4, chuaPL As Integer
        LoadData()
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim cmd As New OleDbCommand("SELECT PHANLOAI FROM DANH_SACH", conn)
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim pl As String = reader("PHANLOAI").ToString().Trim()

                        Select Case pl
                            Case "Loai 1"
                                loai1 += 1
                            Case "Loai 2"
                                loai2 += 1
                            Case "Loai 3"
                                loai3 += 1
                            Case "Loai 4"
                                loai4 += 1
                            Case Else
                                chuaPL += 1
                        End Select
                    End While
                End Using
            End Using
            Text_demloai1.Text = loai1.ToString()
            Text_demloai2.Text = loai2.ToString()
            Text_demloai3.Text = loai3.ToString()
            Text_demloai4.Text = loai4.ToString()
            Text_demchuapl.Text = chuaPL.ToString()
            KhoaTextBoxChiChoCopy()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi đếm phân loại: " & ex.Message)
        End Try
    End Sub
    Private Sub KhoaTextBoxChiChoCopy()
        Dim textboxes() As TextBox = {
            Text_demloai1, Text_demloai2, Text_demloai3, Text_demloai4, Text_demchuapl
        }
        For Each tb In textboxes
            tb.ReadOnly = True
            tb.TabStop = False
            tb.BackColor = SystemColors.Window ' giữ màu trắng bình thường
        Next
    End Sub
    Private Sub PictureBox2_Click_1(sender As Object, e As EventArgs)
        Form6.Show() 'Goi may tinh
    End Sub
    Private Sub But_maytinh_Click(sender As Object, e As EventArgs) Handles But_maytinh.Click
        ' Lưu trạng thái gốc
        Dim originalBackColor = But_maytinh.BackColor
        Dim originalForeColor = But_maytinh.ForeColor
        Dim originalText = But_maytinh.Text
        ' Đổi giao diện khi đang xử lý
        With But_maytinh
            .BackColor = Color.LimeGreen
            .ForeColor = Color.White
            .Text = "Đang xử lý..."
            .Enabled = False
            .Refresh()
        End With

        Try
            ' Mở Form6
            Dim frm As New Form6
            ' Khi Form6 đóng thì khôi phục nút
            AddHandler frm.FormClosed, Sub()
                                           With But_maytinh
                                               .BackColor = originalBackColor
                                               .ForeColor = originalForeColor
                                               .Text = originalText
                                               .Enabled = True
                                           End With
                                       End Sub

            frm.Show()
            GhiNhatKy("Goi may tinh bo tui")

        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ' Khôi phục nút nếu có lỗi
            With But_maytinh
                .BackColor = originalBackColor
                .ForeColor = originalForeColor
                .Text = originalText
                .Enabled = True
            End With
        End Try
    End Sub

    Public Sub CapNhatThongKeTuDataGridView(TenThang As String)
        ' Đường dẫn CSDL Access
        Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=csdlaccesschinh.accdb"
        Using conn As New OleDbConnection(connString)
            conn.Open()

            ' Bắt đầu transaction để đảm bảo an toàn
            Using transaction As OleDbTransaction = conn.BeginTransaction()
                Try
                    ' Duyệt từng dòng trong DataGridView1
                    For Each row As DataGridViewRow In DataGridView1.Rows
                        If row.IsNewRow Then Continue For

                        Dim sohieu As String = If(row.Cells("SOHIEU").Value?.ToString().Trim(), "")
                        Dim phanLoai As String = If(row.Cells("PHANLOAI").Value?.ToString().Trim(), "")

                        If String.IsNullOrWhiteSpace(sohieu) Then Continue For

                        ' Kiểm tra xem SOHIEU có tồn tại trong THONG_KE không
                        Using cmdCheck As New OleDbCommand("SELECT COUNT(*) FROM THONG_KE WHERE SOHIEU = ?", conn, transaction)
                            cmdCheck.Parameters.AddWithValue("?", sohieu)
                            Dim count As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

                            If count = 0 Then
                                ' Nếu không có, ghi log hoặc xử lý tùy ý
                                Debug.WriteLine($"[❌] Không tìm thấy SOHIEU = '{sohieu}' trong bảng THONG_KE.")
                                Continue For
                            End If
                        End Using

                        ' Nếu có thì tiến hành cập nhật
                        Dim sqlUpdate As String = $"UPDATE THONG_KE SET [{TenThang}] = ? WHERE SOHIEU = ?"
                        Using cmdUpdate As New OleDbCommand(sqlUpdate, conn, transaction)
                            cmdUpdate.Parameters.AddWithValue("?", phanLoai)
                            cmdUpdate.Parameters.AddWithValue("?", sohieu)
                            Dim rowsAffected As Integer = cmdUpdate.ExecuteNonQuery()
                            Debug.WriteLine($"[✅] Đã cập nhật {rowsAffected} dòng với SOHIEU = {sohieu} cho cột {TenThang}")
                        End Using
                    Next

                    ' Xác nhận lưu thay đổi nếu mọi việc thành công
                    transaction.Commit()
                    MessageBox.Show("Cập nhật bảng THONG_KE thành công!", "THÀNH CÔNG", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch ex As Exception
                    ' Nếu lỗi thì rollback toàn bộ
                    transaction.Rollback()
                    MessageBox.Show("Lỗi cập nhật THONG_KE: " & ex.Message, "LỖI", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub
    Private Async Sub LoadDuLieuPhanLoai_Click(sender As Object, e As EventArgs) Handles LoadDuLieuPhanLoai.Click
        Dim originalText As String = LoadDuLieuPhanLoai.Text
        LoadDuLieuPhanLoai.Text = "Đang cập nhật..."
        LoadDuLieuPhanLoai.Enabled = False

        ' Kiểm tra người dùng đã chọn tháng chưa
        If Com_ChonThang.SelectedIndex = -1 Then
            MessageBox.Show("Vui lòng chọn tháng cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            LoadDuLieuPhanLoai.Text = originalText
            LoadDuLieuPhanLoai.Enabled = True
            Exit Sub
        End If

        ' Lấy tên tháng (dạng THANG_1 đến THANG_12) và số tháng cập nhật
        Dim TenThang As String = ""
        Dim thangDangCapNhat As Integer = -1
        Select Case Com_ChonThang.SelectedIndex
            Case 0 : TenThang = "THANG_12" : thangDangCapNhat = 12
            Case 1 : TenThang = "THANG_1" : thangDangCapNhat = 1
            Case 2 : TenThang = "THANG_2" : thangDangCapNhat = 2
            Case 3 : TenThang = "THANG_3" : thangDangCapNhat = 3
            Case 4 : TenThang = "THANG_4" : thangDangCapNhat = 4
            Case 5 : TenThang = "THANG_5" : thangDangCapNhat = 5
            Case 6 : TenThang = "THANG_6" : thangDangCapNhat = 6
            Case 7 : TenThang = "THANG_7" : thangDangCapNhat = 7
            Case 8 : TenThang = "THANG_8" : thangDangCapNhat = 8
            Case 9 : TenThang = "THANG_9" : thangDangCapNhat = 9
            Case 10 : TenThang = "THANG_10" : thangDangCapNhat = 10
            Case 11 : TenThang = "THANG_11" : thangDangCapNhat = 11
            Case Else
                MessageBox.Show("Tháng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                LoadDuLieuPhanLoai.Text = originalText
                LoadDuLieuPhanLoai.Enabled = True
                Exit Sub
        End Select

        ' Lấy tháng hiện tại từ cài đặt (My.Settings.KhaiBaoThongTinThang)
        Dim thangHienTai As Integer = -1
        If Not Integer.TryParse(My.Settings.KhaiBaoThongTinThang.Trim(), thangHienTai) Then
            MessageBox.Show("Không thể lấy thông tin tháng hiện tại từ cài đặt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            LoadDuLieuPhanLoai.Text = originalText
            LoadDuLieuPhanLoai.Enabled = True
            Exit Sub
        End If
        Dim isThangTruoc As Boolean = False

        ' Hiển thị cảnh báo nếu là tháng trước
        If isThangTruoc Then
            Dim result = MessageBox.Show(
        $"Đồng chí đang cập nhật dữ liệu vào tháng trước ({thangDangCapNhat}) so với tháng hiện tại ({thangHienTai})." & vbCrLf &
        "Bạn có chắc chắn muốn tiếp tục không?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If result = DialogResult.No Then
                LoadDuLieuPhanLoai.Text = originalText
                LoadDuLieuPhanLoai.Enabled = True
                Exit Sub
            End If
        End If
        ' Bắt đầu xử lý dữ liệu
        Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Using conn As New OleDb.OleDbConnection(connStr)
            Try
                conn.Open()

                ' Bước 1: Lấy dữ liệu DANH_SACH
                Dim dsDanhSach As New Dictionary(Of String, (String, String, String, String)) ' SOHIEU -> (HOVATEN, VAOCAND, DONVI, PHANLOAI)
                Using cmd As New OleDb.OleDbCommand("SELECT HOVATEN, SOHIEU, VAOCAND, DONVI, PHANLOAI FROM DANH_SACH", conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim sohieu As String = reader("SOHIEU").ToString().Trim()
                            If sohieu <> "" AndAlso Not dsDanhSach.ContainsKey(sohieu) Then
                                dsDanhSach(sohieu) = (
                                reader("HOVATEN").ToString().Trim(),
                                reader("VAOCAND").ToString().Trim(),
                                reader("DONVI").ToString().Trim(),
                                reader("PHANLOAI").ToString().Trim()
                            )
                            End If
                        End While
                    End Using
                End Using

                ' Bước 2: Lấy SOHIEU trong bảng THONG_KE
                Dim dsThongKe As New HashSet(Of String)
                Using cmd As New OleDb.OleDbCommand("SELECT SOHIEU FROM THONG_KE", conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim sohieu As String = reader("SOHIEU").ToString().Trim()
                            If sohieu <> "" Then dsThongKe.Add(sohieu)
                        End While
                    End Using
                End Using

                ' Bước 3: Cập nhật và thêm dữ liệu trong giao dịch
                Using transaction = conn.BeginTransaction()
                    Try
                        For Each pair In dsDanhSach
                            Dim sohieu = pair.Key
                            Dim hoten = pair.Value.Item1
                            Dim vaocand = pair.Value.Item2
                            Dim donvi = pair.Value.Item3
                            Dim phanloai = pair.Value.Item4

                            If dsThongKe.Contains(sohieu) Then
                                ' Cập nhật
                                Using cmdUpdate As New OleDb.OleDbCommand(
                                $"UPDATE THONG_KE SET [{TenThang}] = ? WHERE SOHIEU = ?", conn, transaction)
                                    With cmdUpdate
                                        .Parameters.AddWithValue("?", phanloai)
                                        .Parameters.AddWithValue("?", sohieu)
                                        .ExecuteNonQuery()
                                    End With
                                End Using
                            Else
                                ' Chèn mới
                                Dim newSTT As Integer = 1
                                Using cmdMaxSTT As New OleDb.OleDbCommand("SELECT MAX(STT) FROM THONG_KE", conn, transaction)
                                    Dim result = cmdMaxSTT.ExecuteScalar()
                                    If Not IsDBNull(result) AndAlso result IsNot Nothing Then
                                        newSTT = Convert.ToInt32(result) + 1
                                    End If
                                End Using

                                Using cmdInsert As New OleDb.OleDbCommand(
                                $"INSERT INTO THONG_KE (STT, HOVATEN, SOHIEU, VAOCAND, DONVI, [{TenThang}]) VALUES (?, ?, ?, ?, ?, ?)", conn, transaction)
                                    With cmdInsert
                                        .Parameters.AddWithValue("?", newSTT)
                                        .Parameters.AddWithValue("?", hoten)
                                        .Parameters.AddWithValue("?", sohieu)
                                        .Parameters.AddWithValue("?", vaocand)
                                        .Parameters.AddWithValue("?", donvi)
                                        .Parameters.AddWithValue("?", phanloai)
                                        .ExecuteNonQuery()
                                    End With
                                End Using
                                dsThongKe.Add(sohieu)
                            End If
                        Next
                        transaction.Commit()
                        LoadDuLieuPhanLoai.ForeColor = Color.Green
                        LoadDuLieuPhanLoai.Text = "✔️ Đã cập nhật"
                        Await Task.Delay(800)
                    Catch exTrans As Exception
                        transaction.Rollback()
                        MessageBox.Show("Lỗi khi cập nhật dữ liệu: " & exTrans.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using

            Catch ex As Exception
                MessageBox.Show("Lỗi kết nối CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using

        ' Ghi nhật ký & khôi phục trạng thái nút
        GhiNhatKy("Lưu dữ liệu phân loại thi đua của " & TenThang & " vào CSDL năm")
        With LoadDuLieuPhanLoai
            .ForeColor = SystemColors.ControlText
            .Text = originalText
            .Enabled = True
        End With
    End Sub

    Private Sub Btn_CopyData_Click(sender As Object, e As EventArgs)
        Dim connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                ' Bước 1: Xóa dữ liệu trong PHAN_LOAI trước khi sao chép mới
                Dim deleteCmd As New OleDbCommand("DELETE FROM PHAN_LOAI", conn)
                deleteCmd.ExecuteNonQuery()
                ' Bước 2: Lấy dữ liệu từ DANH_SACH theo STT tăng dần
                Dim selectCmd As New OleDbCommand("
                SELECT STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI
                FROM DANH_SACH
                ORDER BY STT ASC", conn)
                Using reader = selectCmd.ExecuteReader
                    While reader.Read
                        ' Đọc từng giá trị
                        Dim stt As Integer = reader("STT")
                        Dim hovaten = reader("HOVATEN").ToString
                        Dim sohieu = reader("SOHIEU").ToString
                        Dim namsinh = reader("NAMSINH").ToString
                        Dim quequan = reader("QUEQUAN").ToString
                        Dim vaocand = reader("VAOCAND").ToString
                        Dim capbac = reader("CAPBAC").ToString
                        Dim chucvu = reader("CHUCVU").ToString
                        Dim donvi = reader("DONVI").ToString
                        Dim phanloai = reader("PHANLOAI").ToString
                        ' Bước 3: Chèn dữ liệu vào bảng PHAN_LOAI
                        Dim insertCmd As New OleDbCommand("
                        INSERT INTO PHAN_LOAI (STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI)
                        VALUES (@STT, @HOVATEN, @SOHIEU, @NAMSINH, @QUEQUAN, @VAOCAND, @CAPBAC, @CHUCVU, @DONVI, @PHANLOAI)", conn)
                        ' Thêm các giá trị vào tham số
                        With insertCmd.Parameters
                            .AddWithValue("@STT", stt)
                            .AddWithValue("@HOVATEN", hovaten)
                            .AddWithValue("@SOHIEU", sohieu)
                            .AddWithValue("@NAMSINH", namsinh)
                            .AddWithValue("@QUEQUAN", quequan)
                            .AddWithValue("@VAOCAND", vaocand)
                            .AddWithValue("@CAPBAC", capbac)
                            .AddWithValue("@CHUCVU", chucvu)
                            .AddWithValue("@DONVI", donvi)
                            .AddWithValue("@PHANLOAI", phanloai)
                        End With
                        ' Thực thi câu lệnh INSERT
                        insertCmd.ExecuteNonQuery()
                    End While
                End Using
                ' Hiển thị thông báo thành công
                MessageBox.Show("Đã copy xong từ DANH_SACH sang PHAN_LOAI theo STT tăng dần.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            ' Hiển thị thông báo lỗi nếu có
            MessageBox.Show("Lỗi khi sao chép dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FormMain.Trogiup_huongdannapmoicsdl_Click(Nothing, EventArgs.Empty)
    End Sub

    Private Sub Txt_stt_TextChanged(sender As Object, e As EventArgs) Handles Txt_stt.TextChanged

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub
End Class
