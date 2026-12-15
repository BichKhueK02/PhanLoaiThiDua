Imports System.Data.OleDb
Imports Microsoft.Office.Interop
Imports System.IO

Public Class DanhSachNguoiCoGiayKhen
    Private Sub DanhSachNguoiCoGiayKhen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Me.MaximizeBox = True
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterScreen
        Dim fontName = My.Settings.SysFontName
        Dim fontSize = My.Settings.SysFontSize
        Dim userFont As New Font(fontName, fontSize)
        Dim headerFont As New Font(fontName, fontSize + 1, FontStyle.Bold)
        LoadDanhSachNguoi()
        DinhDangDataGridView(DataGridView1)
    End Sub

    Private Sub LoadDanhSachNguoi()
        Dim query As String = "SELECT ID, STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI FROM DANH_SACH ORDER BY STT"
        Try
            Using conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
                conn.Open()
                ' Lấy danh sách DANH_SACH
                Dim da As New OleDbDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                ' Thêm cột đếm số lượng giấy khen
                dt.Columns.Add("SO_LUONG_GIAY_KHEN", GetType(Integer))
                ' Đếm số giấy khen theo SOHIEU từ bảng GIAY_KHEN
                Dim cmd As New OleDbCommand("SELECT SOHIEU, COUNT(*) AS SL FROM DS_GIAY_KHEN GROUP BY SOHIEU", conn)
                Dim reader = cmd.ExecuteReader()
                Dim slDictionary As New Dictionary(Of String, Integer)

                While reader.Read()
                    Dim soHieu = reader("SOHIEU").ToString()
                    Dim sl = Convert.ToInt32(reader("SL"))
                    slDictionary(soHieu) = sl
                End While
                reader.Close()
                For Each row As DataRow In dt.Rows
                    Dim soHieu = row("SOHIEU").ToString()
                    Dim value As Integer
                    If slDictionary.TryGetValue(soHieu, value) Then
                        row("SO_LUONG_GIAY_KHEN") = value
                    Else
                        row("SO_LUONG_GIAY_KHEN") = 0
                    End If
                Next

                ' Gán vào DataGridView
                DataGridView1.DataSource = dt
                DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                ' Ẩn cột ID
                If DataGridView1.Columns.Contains("ID") Then
                    DataGridView1.Columns("ID").Visible = False
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        ' Kiểm tra chỉ xử lý khi người dùng click đúp vào cột HOVATEN
        If e.RowIndex >= 0 AndAlso DataGridView1.Columns(e.ColumnIndex).Name = "HOVATEN" Then
            Dim sohieu As String = DataGridView1.Rows(e.RowIndex).Cells("SOHIEU").Value.ToString()
            Dim frmGiayKhen As New DanhSachGiayKhen(sohieu)
            frmGiayKhen.ShowDialog()
        End If
    End Sub
    Private Sub DinhDangDataGridView(dgv As DataGridView)
        With dgv
            ' Thiết lập font từ My.Settings hoặc mặc định
            If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
                .Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            Else
                .Font = New Font("Arial", 12)
            End If

            ' Đặt border style chỉ kẻ ngang, giống Excel
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            ' Màu đường lưới nhạt, mờ nhạt
            .GridColor = Color.LightGray
            ' Tắt style mặc định header để áp dụng căn giữa tùy chỉnh
            .EnableHeadersVisualStyles = False

            ' Thiết lập kích thước cột và header text
            If .Columns.Count > 0 Then
                Dim colWidths As New Dictionary(Of String, Integer) From {
                {"STT", 40},
                {"HOVATEN", 150},
                {"SOHIEU", 80},
                {"NAMSINH", 80},
                {"QUEQUAN", 240},
                {"VAOCAND", 80},
                {"CAPBAC", 70},
                {"CHUCVU", 70},
                {"DONVI", 70}
            }
                For Each kvp In colWidths
                    If .Columns.Contains(kvp.Key) Then
                        .Columns(kvp.Key).Width = kvp.Value
                        Select Case kvp.Key
                            Case "HOVATEN"
                                .Columns(kvp.Key).HeaderText = "Họ và tên"
                            Case "SOHIEU"
                                .Columns(kvp.Key).HeaderText = "Số hiệu"
                            Case "NAMSINH"
                                .Columns(kvp.Key).HeaderText = "Năm sinh"
                            Case "QUEQUAN"
                                .Columns(kvp.Key).HeaderText = "Quê quán"
                            Case "VAOCAND"
                                .Columns(kvp.Key).HeaderText = "Vào CAND"
                            Case "CAPBAC"
                                .Columns(kvp.Key).HeaderText = "Cấp bậc"
                            Case "CHUCVU"
                                .Columns(kvp.Key).HeaderText = "Chức vụ"
                            Case "DONVI"
                                .Columns(kvp.Key).HeaderText = "Đơn vị"
                            Case Else
                                .Columns(kvp.Key).HeaderText = kvp.Key
                        End Select
                    End If
                Next
                ' Căn giữa các cột số
                Dim centerColumns = {"ID", "STT", "SOHIEU", "NAMSINH", "VAOCAND"}
                For Each colName In centerColumns
                    If .Columns.Contains(colName) Then
                        .Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                        .Columns(colName).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    End If
                Next
            End If
            ' Cột "Số lượng giấy khen"
            If .Columns.Contains("SO_LUONG_GIAY_KHEN") Then
                With .Columns("SO_LUONG_GIAY_KHEN")
                    .HeaderText = "Số lượng giấy khen"
                    .Width = 50
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                End With
            End If

            ' Chọn dòng đầu tiên nếu có dữ liệu
            If .Rows.Count > 0 Then
                .ClearSelection()
                .Rows(0).Selected = True
                For Each col As DataGridViewColumn In .Columns
                    If col.Visible Then
                        .CurrentCell = .Rows(0).Cells(col.Index)
                        Exit For
                    End If
                Next
            End If
        End With
    End Sub

    Private Sub TimKiem()
        Try
            ' Lấy giá trị từ các trường tìm kiếm
            Dim hoTen As String = Txt_hovatentk.Text.Trim()
            Dim donVi As String = Com_donvitk.Text.Trim()

            Using conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
                conn.Open()
                ' Truy vấn cơ sở dữ liệu
                Dim query As String = "SELECT ID, STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI FROM DANH_SACH ORDER BY STT"
                Dim adapter As New OleDbDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                ' Nếu không có giá trị tìm kiếm nào, hiển thị tất cả dữ liệu
                If String.IsNullOrEmpty(hoTen) AndAlso String.IsNullOrEmpty(donVi) Then
                    DataGridView1.DataSource = table
                    Exit Sub
                End If
                ' Lọc dữ liệu theo các điều kiện tìm kiếm
                Dim filteredData = table.AsEnumerable().Where(Function(row) _
                (String.IsNullOrEmpty(hoTen) OrElse row.Field(Of String)("HOVATEN").IndexOf(hoTen, StringComparison.OrdinalIgnoreCase) >= 0) AndAlso
                (String.IsNullOrEmpty(donVi) OrElse row.Field(Of String)("DONVI").Equals(donVi, StringComparison.OrdinalIgnoreCase))
            )
                ' Nếu có dữ liệu lọc, hiển thị, nếu không hiển thị tất cả
                If filteredData.Any() Then
                    DataGridView1.DataSource = filteredData.CopyToDataTable()
                Else
                    DataGridView1.DataSource = table
                End If
                ' Chọn dòng đầu tiên nếu có dữ liệu
                If DataGridView1.Rows.Count > 0 Then
                    DataGridView1.ClearSelection()
                    DataGridView1.Rows(0).Selected = True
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
    Private Sub BtnXoaTimKiem_Click(sender As Object, e As EventArgs) Handles BtnXoaTimKiem.Click
        Txt_hovatentk.Clear()
        Com_donvitk.Text = ""
        TimKiem()
    End Sub
    Private Sub Txt_hovatentk_TextChanged_1(sender As Object, e As EventArgs) Handles Txt_hovatentk.TextChanged
        TimKiem()
    End Sub
    Private Sub Com_donvitk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_donvitk.SelectedIndexChanged
        TimKiem()
    End Sub
    Private Sub Btn_chinhSuaGiayKhen_Click(sender As Object, e As EventArgs) Handles btn_chinhSuaGiayKhen.Click
        If DataGridView1.CurrentCell IsNot Nothing Then
            Dim rowIndex As Integer = DataGridView1.CurrentCell.RowIndex
            Dim sohieu As String = DataGridView1.Rows(rowIndex).Cells("SOHIEU").Value.ToString()
            ' Gọi form DanhSachGiayKhen với sohieu
            Dim frmGiayKhen As New DanhSachGiayKhen(sohieu)
            frmGiayKhen.ShowDialog()
        Else
            MessageBox.Show("Vui lòng chọn một ô bất kỳ trong bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class
