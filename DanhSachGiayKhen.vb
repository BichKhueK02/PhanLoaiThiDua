Imports System.Data.OleDb

Public Class DanhSachGiayKhen
    ' Chuỗi kết nối dùng chung
    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
    Private ReadOnly queryThongTin As String = "SELECT HOVATEN, DONVI FROM DANH_SACH WHERE SOHIEU = ?"
    Private ReadOnly queryGiayKhen As String = "SELECT * FROM DS_GIAY_KHEN WHERE SOHIEU = ? ORDER BY NGAY_CAP DESC"
    Private sohieuNguoi As String
    Private isEditing As Boolean = False
    Private currentEditingID As Integer = -1

    ' Constructor mặc định
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Constructor có tham số
    Public Sub New(ByVal sohieu As String)
        InitializeComponent()
        sohieuNguoi = sohieu
    End Sub

    Private Sub DanhSachGiayKhen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Normal
        Me.MaximizeBox = True
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        If String.IsNullOrEmpty(sohieuNguoi) Then
            MessageBox.Show("Không có mã SOHIEU được truyền vào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()

                ' --- Lấy thông tin cá nhân ---
                Using cmd1 As New OleDbCommand(queryThongTin, conn)
                    cmd1.Parameters.AddWithValue("?", sohieuNguoi)
                    Using reader As OleDbDataReader = cmd1.ExecuteReader()
                        If reader.Read() Then
                            txtSoHieu.Text = sohieuNguoi
                            txtHoTen.Text = reader("HOVATEN").ToString()
                            txtDonVi.Text = reader("DONVI").ToString()

                        End If
                    End Using
                End Using
            End Using
            ' Load danh sách giấy khen
            LoadGiayKhen()
            ' Cập nhật tiêu đề các cột
            With DataGridView1
                .Columns("SOHIEU").HeaderText = "Số hiệu"
                .Columns("HOVATEN").HeaderText = "Họ và tên"
                .Columns("DONVI").HeaderText = "Đơn vị"
                .Columns("LOAI_GIAY_KHEN").HeaderText = "Hình thức khen"
                .Columns("SO_QUYET_DINH").HeaderText = "Số Quyết định"
                .Columns("NGAY_CAP").HeaderText = "Ngày cấp"
                .Columns("DV_BAN_HANH").HeaderText = "Đơn vị tặng"
                .Columns("VE_VIEC").HeaderText = "Về việc"
                .Columns("GHI_CHU").HeaderText = "Ghi chú"
            End With
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadGiayKhen()
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using cmd As New OleDbCommand(queryGiayKhen, conn)
                    cmd.Parameters.AddWithValue("?", sohieuNguoi)
                    Dim dt As New DataTable()
                    Using da As New OleDbDataAdapter(cmd)
                        da.Fill(dt)
                    End Using

                    ' Thêm cột STT nếu chưa có
                    If Not dt.Columns.Contains("STT") Then
                        Dim sttColumn As New DataColumn("STT", GetType(Integer))
                        dt.Columns.Add(sttColumn)
                        sttColumn.SetOrdinal(0)
                    End If

                    ' Gán số thứ tự
                    For i As Integer = 0 To dt.Rows.Count - 1
                        dt.Rows(i)("STT") = i + 1
                    Next

                    DataGridView1.DataSource = dt

                    ' Ẩn cột ID nếu có
                    If DataGridView1.Columns.Contains("ID") Then
                        DataGridView1.Columns("ID").Visible = False
                    End If

                    ' Đặt font từ Settings, kiểm tra giá trị hợp lệ
                    Dim fontName As String = If(String.IsNullOrEmpty(My.Settings.SysFontName), "Arial", My.Settings.SysFontName)
                    Dim fontSize As Single = If(My.Settings.SysFontSize > 0, My.Settings.SysFontSize, 10)
                    Dim userFont As New Font(fontName, fontSize)
                    Dim headerFont As New Font(fontName, fontSize, FontStyle.Bold)
                    With DataGridView1
                        .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                        .DefaultCellStyle.Font = userFont
                        .ColumnHeadersDefaultCellStyle.Font = headerFont
                    End With
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải danh sách giấy khen: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub BtnThemGiayKhen_Click(sender As Object, e As EventArgs) Handles BtnThemGiayKhen.Click
        Dim loai = cboLoaiGiayKhen.Text.Trim()
        Dim soquyetdinh = txtSoQuyetDinh.Text.Trim()
        Dim ngay = txtNgayCap.Text.Trim()
        Dim cuadonvi = txtCuaDonVi.Text.Trim()
        Dim veviec = txtVeViec.Text.Trim()
        Dim ghichu = txtGhiChu.Text.Trim()

        If loai = "" Or soquyetdinh = "" Or ngay = "" Or cuadonvi = "" Or veviec = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ các thông tin giấy khen.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim insertQuery As String = "INSERT INTO DS_GIAY_KHEN (HOVATEN, SOHIEU, DONVI, LOAI_GIAY_KHEN, SO_QUYET_DINH, NGAY_CAP, DV_BAN_HANH, VE_VIEC, GHI_CHU) " &
                                        "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)"
            Using conn As New OleDbConnection(connStr)
                conn.Open()

                Using cmd As New OleDbCommand(insertQuery, conn)
                    With cmd.Parameters
                        .AddWithValue("?", txtHoTen.Text)
                        .AddWithValue("?", sohieuNguoi)
                        .AddWithValue("?", txtDonVi.Text)
                        .AddWithValue("?", loai)
                        .AddWithValue("?", soquyetdinh)
                        .AddWithValue("?", ngay)
                        .AddWithValue("?", cuadonvi)
                        .AddWithValue("?", veviec)
                        .AddWithValue("?", ghichu)
                    End With
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Đã thêm giấy khen thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadGiayKhen()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm giấy khen: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnXoaGiayKhen_Click(sender As Object, e As EventArgs) Handles BtnXoaGiayKhen.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim id As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("ID").Value)
        Dim hoten As String = DataGridView1.CurrentRow.Cells("HOVATEN").ToString()
        Dim result As DialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa giấy khen của: {hoten}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then Exit Sub

        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using cmd As New OleDbCommand("DELETE FROM DS_GIAY_KHEN WHERE ID = ?", conn)
                    cmd.Parameters.AddWithValue("?", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Đã xóa giấy khen thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadGiayKhen()

        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnDong_Click(sender As Object, e As EventArgs)
        Close()
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            ' Chỉ xử lý nếu click vào hàng hợp lệ (không phải header)
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name

                If String.Equals(colName, "HOVATEN", StringComparison.OrdinalIgnoreCase) Then
                    Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
                    Dim fields As New Dictionary(Of String, String) From {
                        {"🔹 Họ và tên", "HOVATEN"},
                        {"🔹 Số hiệu", "SOHIEU"},
                        {"🔹 Đơn vị", "DONVI"},
                        {"🔹 Loại giấy khen", "LOAI_GIAY_KHEN"},
                        {"🔹 Số quyết định", "SO_QUYET_DINH"},
                        {"🔹 Ngày cấp", "NGAY_CAP"},
                        {"🔹 Đơn vị ban hành", "DV_BAN_HANH"},
                        {"🔹 Về việc", "VE_VIEC"},
                        {"🔹 Ghi chú", "GHI_CHU"}
                    }
                    Dim sb As New Text.StringBuilder()
                    sb.AppendLine("Thông tin CBCS được khen thưởng -----------------------------")
                    For Each pair In fields
                        Dim value = row.Cells(pair.Value)?.Value?.ToString()
                        sb.AppendLine($"{pair.Key}: {value}")
                    Next
                    Dim frmThongBao As New Form17(sb.ToString())
                    frmThongBao.Show()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnSuaGiayKhen_Click(sender As Object, e As EventArgs) Handles BtnSuaGiayKhen.Click
        ' Nếu đang ở chế độ chỉnh sửa (ấn lần thứ 2)
        If isEditing Then
            ' Xác nhận đã chọn một dòng hợp lệ
            If currentEditingID = -1 Then
                MessageBox.Show("Không tìm thấy ID dòng cần cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            ' Lấy thông tin từ các trường nhập
            Dim loai = cboLoaiGiayKhen.Text.Trim()
            Dim soquyetdinh = txtSoQuyetDinh.Text.Trim()
            Dim ngay = txtNgayCap.Text.Trim()
            Dim cuadonvi = txtCuaDonVi.Text.Trim()
            Dim veviec = txtVeViec.Text.Trim()
            Dim ghichu = txtGhiChu.Text.Trim()

            ' Kiểm tra thông tin đầu vào
            If loai = "" Or soquyetdinh = "" Or ngay = "" Or cuadonvi = "" Or veviec = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ các thông tin giấy khen.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Cập nhật vào CSDL
            Try
                Try
                    Using conn As New OleDbConnection(connStr)
                        conn.Open()
                        Dim updateQuery As String = "UPDATE DS_GIAY_KHEN SET LOAI_GIAY_KHEN = ?, SO_QUYET_DINH = ?, NGAY_CAP = ?, DV_BAN_HANH = ?, VE_VIEC = ?, GHI_CHU = ? WHERE ID = ?"

                        Using cmd As New OleDbCommand(updateQuery, conn)
                            With cmd.Parameters
                                .AddWithValue("?", loai)
                                .AddWithValue("?", soquyetdinh)
                                .AddWithValue("?", ngay)
                                .AddWithValue("?", cuadonvi)
                                .AddWithValue("?", veviec)
                                .AddWithValue("?", ghichu)
                                .AddWithValue("?", currentEditingID)
                            End With
                        End Using
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Lỗi cập nhật dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
                MessageBox.Show("Cập nhật giấy khen thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadGiayKhen()

            Catch ex As Exception
                MessageBox.Show("Lỗi khi cập nhật: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            ' Reset trạng thái
            isEditing = False
            currentEditingID = -1
            BtnSuaGiayKhen.Text = "Sửa giấy khen"
            ClearFields()

        Else
            ' Chế độ chưa chỉnh sửa, bắt đầu sửa
            If DataGridView1.CurrentRow Is Nothing Then
                MessageBox.Show("Vui lòng chọn dòng cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Lấy ID dòng hiện tại
            currentEditingID = Convert.ToInt32(DataGridView1.CurrentRow.Cells("ID").Value)

            ' Load dữ liệu dòng được chọn lên các ô
            cboLoaiGiayKhen.Text = DataGridView1.CurrentRow.Cells("LOAI_GIAY_KHEN").Value?.ToString()
            txtSoQuyetDinh.Text = DataGridView1.CurrentRow.Cells("SO_QUYET_DINH").Value?.ToString()
            txtNgayCap.Text = DataGridView1.CurrentRow.Cells("NGAY_CAP").Value?.ToString()
            txtCuaDonVi.Text = DataGridView1.CurrentRow.Cells("DV_BAN_HANH").Value?.ToString()
            txtVeViec.Text = DataGridView1.CurrentRow.Cells("VE_VIEC").Value?.ToString()
            txtGhiChu.Text = DataGridView1.CurrentRow.Cells("GHI_CHU").Value?.ToString()
            ' Đổi nút thành Lưu
            BtnSuaGiayKhen.Text = "Lưu giấy khen"
            isEditing = True
        End If
    End Sub
    Private Sub ClearFields()
        cboLoaiGiayKhen.SelectedIndex = -1
        txtSoQuyetDinh.Clear()
        txtNgayCap.Clear()
        txtCuaDonVi.Clear()
        txtVeViec.Clear()
        txtGhiChu.Clear()
    End Sub

End Class
