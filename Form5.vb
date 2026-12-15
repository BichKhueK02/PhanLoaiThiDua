Imports System.Data.OleDb

Public Class Form5
    Private connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
    Private Shared ReadOnly DanhSachPhanLoai As String() = {"Loại 1", "Loại 2", "Loại 3", "Loại 4", "Chưa PL"}
    Private isLoaded As Boolean = False

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isLoaded = True

        ' Cấu hình giao diện cơ bản
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.WindowState = FormWindowState.Maximized
        Me.MaximizeBox = False
        Me.DoubleBuffered = True ' Giảm flicker khi render

        ' Combo phân loại (dữ liệu nhẹ)
        Com_phanloaid2.Items.AddRange(DanhSachPhanLoai)
        Com_phanloaid2.SelectedItem = My.Settings.PhanLoaiTapTheD2

        ' Font cho DataGridView
        Dim tenFont = If(My.Settings.SysFontName, "Arial")
        Dim kichCoFont = If(My.Settings.SysFontSize > 0, My.Settings.SysFontSize, 12)
        DataGridView1.Font = New Font(tenFont, kichCoFont)

        Me.AcceptButton = Btn_LamMoi

        ' Bắt đầu timer hiển thị
        Timer1.Start()

        ' Trì hoãn phần còn lại đến khi giao diện đã render xong
        Me.BeginInvoke(Sub()
                           LoadVaXuLyCSDL()
                       End Sub)
    End Sub
    Private Sub LoadVaXuLyCSDL()
        Try
            ' Tính toán + xử lý thống kê (nội bộ)
            DemVaCapNhatDonVi()
            TinhPhanTram()
            UpdateTextBoxValues()
            KiemTraPhanTram()
            TinhVaCapNhatTyLeLoai4()
            DemVaCapNhatPhanLoaiTQS()
            TinhVaCapNhatTyLeLoai4VaChiaLaiLoai2Loai3()

            ' Mở kết nối truy vấn Access
            Using conn As New OleDb.OleDbConnection(connectionString)
                conn.Open()
                TinhVaCapNhat_KQ_GUIE29(conn)
                GhichuKQ(conn)
            End Using

            ' Cuối cùng mới load DataGridView (đỡ bị lag giao diện)
            LoadDataGridView()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xử lý dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub




    Private Sub UpdateTextBoxValues()
        ' Cập nhật câu lệnh SQL với IIf thay vì CASE WHEN
        Dim sqlTotal As String = "SELECT COUNT(HOVATEN) AS TongSoLuong, " &
                             "SUM(IIf(PHANLOAI = 'Chua PL', 1, 0)) AS ChuaPL FROM DANH_SACH"
        Try
            Using connection As New OleDb.OleDbConnection(connectionString)
                connection.Open()

                Using cmdTotal As New OleDb.OleDbCommand(sqlTotal, connection)
                    Using adapter As New OleDb.OleDbDataAdapter(cmdTotal)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        ' Lấy kết quả tổng số lượng và số lượng "Chua PL"
                        Dim tongSoLuong As Integer = Convert.ToInt32(dataTable.Rows(0)("TongSoLuong"))
                        Dim chuaPL As Integer = Convert.ToInt32(dataTable.Rows(0)("ChuaPL"))
                        ' Tính toán số lượng đủ và không đủ điều kiện
                        Dim duDKPL As Integer = tongSoLuong - chuaPL
                        Dim khongDuDKPL As Integer = chuaPL ' Đúng logic tính toán
                        ' Cập nhật giá trị vào các TextBox
                        Text_tongquanso.Text = tongSoLuong.ToString()
                        Text_khongdudkpl.Text = khongDuDKPL.ToString()
                        Text_dudkpl.Text = duDKPL.ToString()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tính toán và cập nhật TextBox: " & ex.Message)
        End Try
    End Sub

    Private conn As OleDbConnection
    Private Sub Btn_LamMoi_Click_1(sender As Object, e As EventArgs) Handles Btn_LamMoi.Click
        ' Lưu trạng thái nút ban đầu
        Dim oldText As String = Btn_LamMoi.Text
        Dim oldBackColor As Color = Btn_LamMoi.BackColor

        Try
            ' Đổi trạng thái nút khi xử lý
            With Btn_LamMoi
                .Text = "Đang xử lý ..."
                .BackColor = Color.LightGreen
                .Enabled = False ' Khóa nút tránh bấm tiếp
            End With

            ' Ngắt kết nối CSDL nếu có
            If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            ' Kết nối lại với CSDL
            Dim connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
            conn = New OleDbConnection(connStr)
            conn.Open()

            ' Tải lại dữ liệu từ bảng TY_LE_PHAN_TRAM vào DataGridView
            Dim da As New OleDbDataAdapter("SELECT * FROM TY_LE_PHAN_TRAM ORDER BY STT", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Lỗi khi làm mới dữ liệu: " & ex.Message, "Thông báo")
        Finally
            ' Trả lại trạng thái nút ban đầu dù có lỗi hay không
            With Btn_LamMoi
                .Text = oldText
                .BackColor = oldBackColor
                .Enabled = True
            End With
        End Try
        GhiNhatKy("Lam moi trang ty le tinh toan tu dong")
    End Sub

    Private Sub DemVaCapNhatDonVi()
        Dim conn As New OleDbConnection(connectionString)
        conn.Open()
        ' BƯỚC 1: Reset toàn bộ các cột đếm trong TL_DON_VI
        Dim resetCmd As New OleDbCommand("
        UPDATE TL_DON_VI 
        SET TQS = 0, 
            LOAI_1 = 0, 
            LOAI_2 = 0, 
            LOAI_3 = 0, 
            LOAI_4 = 0, 
            CHUA_PL = 0", conn)
        resetCmd.ExecuteNonQuery()

        ' BƯỚC 2: Đếm TQS (Tổng quân số)
        Dim cmdDemTQS As New OleDbCommand("
        SELECT DONVI, COUNT(*) AS SoLuong 
        FROM DANH_SACH 
        GROUP BY DONVI", conn)
        Using reader As OleDbDataReader = cmdDemTQS.ExecuteReader()
            While reader.Read()
                Dim donvi As String = reader("DONVI").ToString()
                Dim soLuong As Integer = Convert.ToInt32(reader("SoLuong"))

                ' Cập nhật TQS vào TL_DON_VI
                Dim updateCmd As New OleDbCommand("
                UPDATE TL_DON_VI 
                SET TQS = @SoLuong 
                WHERE DON_VI = @DonVi", conn)
                updateCmd.Parameters.AddWithValue("@SoLuong", soLuong)
                updateCmd.Parameters.AddWithValue("@DonVi", donvi)
                updateCmd.ExecuteNonQuery()
            End While
        End Using

        Dim cmdDemLoai As New OleDbCommand("
    SELECT DONVI, PHANLOAI, COUNT(*) AS SoLuong 
    FROM DANH_SACH 
    GROUP BY DONVI, PHANLOAI", conn)

        Using reader As OleDbDataReader = cmdDemLoai.ExecuteReader()
            While reader.Read()
                Dim donvi As String = reader("DONVI").ToString()
                Dim phanloai As String = reader("PHANLOAI").ToString()
                Dim soLuong As Integer = Convert.ToInt32(reader("SoLuong"))

                Dim mapping As New Dictionary(Of String, String) From {
            {"LOAI 1", "LOAI_1"},
            {"LOAI 2", "LOAI_2"},
            {"LOAI 3", "LOAI_3"},
            {"LOAI 4", "LOAI_4"}
        }

                Dim key = phanloai.Trim().ToUpper()
                Dim tenCot As String = Nothing

                If Not mapping.TryGetValue(key, tenCot) Then
                    tenCot = "CHUA_PL"
                End If

                Dim sqlUpdate As String = $"UPDATE TL_DON_VI SET {tenCot} = @SoLuong WHERE DON_VI = @DonVi"
                Dim updateCmd As New OleDbCommand(sqlUpdate, conn)
                updateCmd.Parameters.AddWithValue("@SoLuong", soLuong)
                updateCmd.Parameters.AddWithValue("@DonVi", donvi)
                updateCmd.ExecuteNonQuery()
            End While
        End Using

        ' BƯỚC 4: Xóa dữ liệu trong cột KET_QUA
        Dim clearKetQuaCmd As New OleDbCommand("
        UPDATE TL_DON_VI 
        SET KET_QUA = ''", conn)
        clearKetQuaCmd.ExecuteNonQuery()
        conn.Close()
    End Sub

    Private Sub LoadDataGridView()
        Try
            DataGridView2.SuspendLayout()

            ' Lấy dữ liệu chỉ các cột cần thiết thay vì SELECT *
            Dim sqlTL_DON_VI = "SELECT DON_VI, TQS, LOAI_1, LOAI_2, LOAI_3, LOAI_4, CHUA_PL, TL_LOAI_1, TL_LOAI_2, TL_LOAI_3, TL_LOAI_4, KET_QUA FROM TL_DON_VI"
            DataGridView2.DataSource = LoadDataToTable(sqlTL_DON_VI)

            With DataGridView2
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .ReadOnly = True
                .RowHeadersVisible = False
                .AllowUserToAddRows = False

                For Each col As DataGridViewColumn In .Columns
                    col.SortMode = DataGridViewColumnSortMode.NotSortable
                Next

                Dim headers = New Dictionary(Of String, String) From {
                {"DON_VI", "Đơn vị"},
                {"TQS", "Tổng quân số"},
                {"LOAI_1", "SL Loại 1"},
                {"LOAI_2", "SL Loại 2"},
                {"LOAI_3", "SL Loại 3"},
                {"LOAI_4", "SL Loại 4"},
                {"CHUA_PL", "Chưa PL"},
                {"TL_LOAI_1", "% Loại 1"},
                {"TL_LOAI_2", "% Loại 2"},
                {"TL_LOAI_3", "% Loại 3"},
                {"TL_LOAI_4", "% Loại 4"},
                {"KET_QUA", "Kết quả"}
            }

                For Each col In headers
                    If .Columns.Contains(col.Key) Then
                        .Columns(col.Key).HeaderText = col.Value
                    End If
                Next
            End With

        Catch ex As Exception
            ' Thay MessageBox bằng log hoặc label
            Debug.WriteLine("Lỗi load TL_DON_VI: " & ex.Message)
        Finally
            DataGridView2.ResumeLayout()
        End Try

        Try
            DataGridView1.SuspendLayout()

            Dim sqlTY_LE = "SELECT STT, PHAN_LOAI, TY_LE, KQ_HIENTAI, KQ_THUCTE, KQ_GUIE29, GHI_CHU FROM TY_LE_PHAN_TRAM"
            DataGridView1.DataSource = LoadDataToTable(sqlTY_LE)

            With DataGridView1
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                .RowHeadersVisible = False
                .ReadOnly = True
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AllowUserToOrderColumns = False
                .AllowUserToResizeRows = False

                If .Columns.Contains("TY_LE") Then
                    .Columns("TY_LE").DefaultCellStyle.Format = "N1"
                End If

                If .Columns.Contains("GHI_CHU") Then
                    .Columns("GHI_CHU").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                End If

                For Each col As DataGridViewColumn In .Columns
                    col.SortMode = DataGridViewColumnSortMode.NotSortable
                Next

                Dim headers = New Dictionary(Of String, String) From {
                {"STT", "STT"},
                {"PHAN_LOAI", "Phân loại"},
                {"TY_LE", "Tỷ lệ"},
                {"KQ_HIENTAI", "KQ hiện tại"},
                {"KQ_THUCTE", "KQ thực tế"},
                {"KQ_GUIE29", "KQ gửi E29"},
                {"GHI_CHU", "Ghi chú"}
            }

                For Each col In headers
                    If .Columns.Contains(col.Key) Then
                        .Columns(col.Key).HeaderText = col.Value
                    End If
                Next

                ' Nên hạn chế gọi AutoResizeColumns với nhiều dòng
                ' Có thể dùng AutoSizeColumnsMode.Fill cho các cột quan trọng thay vì AllCells
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End With

        Catch ex As Exception
            Debug.WriteLine("Lỗi load TY_LE_PHAN_TRAM: " & ex.Message)
        Finally
            DataGridView1.ResumeLayout()
        End Try

        ' Gọi các hàm xử lý sau khi load xong
        DemVaCapNhatPhanLoaiTQS()
        TinhVaCapNhatTyLeLoai4()
    End Sub

    Private Function LoadDataToTable(sql As String) As DataTable
        Dim dt As New DataTable()
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Using cmd As New OleDbCommand(sql, conn)
                Using adapter As New OleDbDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function
    Private Sub TinhPhanTram()
        Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            ' 👉 Xóa dữ liệu cũ
            Dim cmdReset As New OleDbCommand("UPDATE TL_DON_VI SET TL_LOAI_1 = NULL, TL_LOAI_2 = NULL, TL_LOAI_3 = NULL, TL_LOAI_4 = NULL", conn)
            cmdReset.ExecuteNonQuery()
            ' 👉 Đọc dữ liệu
            Dim cmdSelect As New OleDbCommand("SELECT ID, TQS, LOAI_1, LOAI_2, LOAI_3, LOAI_4 FROM TL_DON_VI", conn)
            Dim reader As OleDbDataReader = cmdSelect.ExecuteReader()
            While reader.Read()
                Dim id As Integer = reader("ID")
                Dim tqs As Double = If(IsDBNull(reader("TQS")), 0, Convert.ToDouble(reader("TQS")))
                Dim loai1 As Double = If(IsDBNull(reader("LOAI_1")), 0, Convert.ToDouble(reader("LOAI_1")))
                Dim loai2 As Double = If(IsDBNull(reader("LOAI_2")), 0, Convert.ToDouble(reader("LOAI_2")))
                Dim loai3 As Double = If(IsDBNull(reader("LOAI_3")), 0, Convert.ToDouble(reader("LOAI_3")))
                Dim loai4 As Double = If(IsDBNull(reader("LOAI_4")), 0, Convert.ToDouble(reader("LOAI_4")))
                ' 👉 Tính tỷ lệ phần trăm
                Dim tl_loai1 As Double = If(loai2 <> 0, (loai1 / loai2) * 100, 0)
                Dim tl_loai2 As Double = If(tqs <> 0, ((loai1 + loai2) / tqs) * 100, 0)
                Dim tl_loai3 As Double = If(tqs <> 0, (loai3 / tqs) * 100, 0)
                Dim tl_loai4 As Double = If(tqs <> 0, (loai4 / tqs) * 100, 0)
                ' 👉 Cập nhật lại vào bảng
                Dim sqlUpdate As String = "UPDATE TL_DON_VI SET TL_LOAI_1 = ?, TL_LOAI_2 = ?, TL_LOAI_3 = ?, TL_LOAI_4 = ? WHERE ID = ?"
                Try
                    Using cmdUpdate As New OleDbCommand(sqlUpdate, conn)
                        With cmdUpdate.Parameters
                            .Add("?", OleDbType.Double).Value = Math.Round(tl_loai1, 2)
                            .Add("?", OleDbType.Double).Value = Math.Round(tl_loai2, 2)
                            .Add("?", OleDbType.Double).Value = Math.Round(tl_loai3, 2)
                            .Add("?", OleDbType.Double).Value = Math.Round(tl_loai4, 2)
                            .Add("?", OleDbType.Integer).Value = id
                        End With
                        cmdUpdate.ExecuteNonQuery()
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Lỗi cập nhật dữ liệu: " & ex.Message)
                End Try

            End While
            reader.Close()
        End Using
    End Sub

    Private Sub CapNhatGiaTri()
        Dim textloai1 As Double = 0
        Dim textloai2 As Double = 0
        Dim textloai3 As Double = 0
        Dim textloai4 As Double = 0
        Select Case Com_phanloaid2.Text
            Case "Loại 1"
                textloai1 = 20 : textloai2 = 80 : textloai3 = 20 : textloai4 = 0
            Case "Loại 2"
                textloai1 = 18 : textloai2 = 75 : textloai3 = 25 : textloai4 = 0
            Case "Loại 3"
                textloai1 = 16 : textloai2 = 70 : textloai3 = 30 : textloai4 = 0
            Case "Loại 4"
                textloai1 = 16 : textloai2 = 70 : textloai3 = 30 : textloai4 = 0
        End Select
        Text_textloai1.Text = textloai1.ToString()
        Text_textloai2.Text = textloai2.ToString()
        Text_textloai3.Text = textloai3.ToString()
        Text_textloai4.Text = textloai4.ToString()
    End Sub
    Public Sub KiemTraPhanTram(val1 As Double, val2 As Double, val3 As Double, val4 As Double)
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sqlSelect As String = "SELECT * FROM TL_DON_VI"
                Using cmdSelect As New OleDbCommand(sqlSelect, conn)
                    Using reader As OleDbDataReader = cmdSelect.ExecuteReader()
                        Dim eps As Double = 0.01 ' Sai số cho phép 1%

                        While reader.Read()
                            Dim id As Integer = Convert.ToInt32(reader("ID"))
                            Dim db_loai1 As Double = Convert.ToDouble(reader("TL_LOAI_1"))
                            Dim db_loai2 As Double = Convert.ToDouble(reader("TL_LOAI_2"))
                            Dim db_loai3 As Double = Convert.ToDouble(reader("TL_LOAI_3"))
                            Dim db_loai4 As Double = Convert.ToDouble(reader("TL_LOAI_4"))
                            Dim ketqua As String = ""
                            ' Nếu tất cả bằng 0 thì để trống kết quả
                            If db_loai1 = 0 AndAlso db_loai2 = 0 AndAlso db_loai3 = 0 AndAlso db_loai4 = 0 Then
                                ketqua = ""
                            Else
                                Dim isMatch As Boolean = Math.Abs(val1 - db_loai1) <= eps AndAlso
                                                     Math.Abs(val2 - db_loai2) <= eps AndAlso
                                                     Math.Abs(val3 - db_loai3) <= eps AndAlso
                                                     Math.Abs(val4 - db_loai4) <= eps

                                ketqua = If(isMatch, "Đạt", "Không đạt")
                            End If

                            ' Cập nhật kết quả vào CSDL
                            Dim sqlUpdate As String = "UPDATE TL_DON_VI SET KET_QUA = ? WHERE ID = ?"
                            Try
                                Using cmdUpdate As New OleDbCommand(sqlUpdate, conn)
                                    ' Khai báo kiểu tham số rõ ràng thay vì AddWithValue
                                    cmdUpdate.Parameters.Add("@KET_QUA", OleDbType.VarWChar).Value = ketqua
                                    cmdUpdate.Parameters.Add("@ID", OleDbType.Integer).Value = id
                                    cmdUpdate.ExecuteNonQuery()
                                End Using
                            Catch ex As Exception
                                MessageBox.Show("Lỗi khi cập nhật: " & ex.Message)
                            End Try

                        End While
                    End Using
                End Using
            End Using
            ' Gọi hàm load lại DataGridView sau khi cập nhật
            LoadDataGridView()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub KiemTraPhanTram()
        ' Lấy dữ liệu từ TextBox
        Dim val1 As Double, val2 As Double, val3 As Double, val4 As Double
        If Not Double.TryParse(Text_textloai1.Text, val1) OrElse
       Not Double.TryParse(Text_textloai2.Text, val2) OrElse
       Not Double.TryParse(Text_textloai3.Text, val3) OrElse
       Not Double.TryParse(Text_textloai4.Text, val4) Then
            MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sqlSelect As String = "SELECT * FROM TL_DON_VI"
                Dim cmdSelect As New OleDbCommand(sqlSelect, conn)
                Dim reader As OleDbDataReader = cmdSelect.ExecuteReader()

                While reader.Read()
                    Dim id As Integer = Convert.ToInt32(reader("ID"))
                    Dim db_loai1 As Double = Convert.ToDouble(reader("TL_LOAI_1"))
                    Dim db_loai2 As Double = Convert.ToDouble(reader("TL_LOAI_2"))
                    Dim db_loai3 As Double = Convert.ToDouble(reader("TL_LOAI_3"))
                    Dim db_loai4 As Double = Convert.ToDouble(reader("TL_LOAI_4"))

                    Dim ketqua As String = If(val1 = db_loai1 AndAlso val2 = db_loai2 AndAlso val3 = db_loai3 AndAlso val4 = db_loai4, "Đạt", "Không đạt")

                    Dim sqlUpdate As String = "UPDATE TL_DON_VI SET KET_QUA = ? WHERE ID = ?"
                    Using cmdUpdate As New OleDbCommand(sqlUpdate, conn)
                        cmdUpdate.Parameters.AddWithValue("@KET_QUA", ketqua)
                        cmdUpdate.Parameters.AddWithValue("@ID", id)
                        cmdUpdate.ExecuteNonQuery()
                    End Using
                End While
                reader.Close()
            End Using

            LoadDataGridView()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DemVaCapNhatPhanLoaiTQS()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                ' BƯỚC 1: Xóa dữ liệu cũ trong cột KQ_HIENTAI
                Using clearCmd As New OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET KQ_HIENTAI = 0", conn)
                    clearCmd.ExecuteNonQuery()
                End Using
                ' BƯỚC 2: Đếm số lượng theo PHANLOAI
                Dim DiemSoLoai As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
                Using cmdDem As New OleDbCommand("
                SELECT PHANLOAI, COUNT(*) AS SoLuong 
                FROM DANH_SACH 
                GROUP BY PHANLOAI", conn)

                    Using reader As OleDbDataReader = cmdDem.ExecuteReader()
                        While reader.Read()
                            Dim loai As String = reader("PHANLOAI").ToString().Trim().ToUpper()
                            Dim soLuong As Integer = Convert.ToInt32(reader("SoLuong"))
                            DiemSoLoai(loai) = soLuong
                        End While
                    End Using
                End Using
                ' Danh sách loại cố định cần cập nhật
                Dim cacLoai As String() = {"LOAI 1", "LOAI 2", "LOAI 3", "LOAI 4", "CHUA PL"}
                ' BƯỚC 3: Cập nhật dữ liệu vào TY_LE_PHAN_TRAM
                Using updateCmd As New OleDbCommand("
                UPDATE TY_LE_PHAN_TRAM 
                SET KQ_HIENTAI = @SoLuong 
                WHERE PHAN_LOAI = @PhanLoai", conn)
                    For Each loai In cacLoai
                        updateCmd.Parameters.Clear()
                        updateCmd.Parameters.AddWithValue("@SoLuong", If(DiemSoLoai.ContainsKey(loai), DiemSoLoai(loai), 0))
                        updateCmd.Parameters.AddWithValue("@PhanLoai", loai)
                        updateCmd.ExecuteNonQuery()
                    Next
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật phân loại: " & ex.Message,
                        "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TinhVaCapNhatTyLeLoai4()
        Try
            Dim tongSoLuong As Integer = 0
            Dim sl_loai_4 As Integer = 0
            ' Bước 1: Lấy tổng số quân từ bảng DANH_SACH
            Dim sqlTotal As String = "SELECT COUNT(*) FROM DANH_SACH"

            Using conn As New OleDb.OleDbConnection(connectionString)
                conn.Open()
                ' Lấy tổng số lượng
                Using cmd As New OleDb.OleDbCommand(sqlTotal, conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        tongSoLuong = Convert.ToInt32(result)
                    End If
                End Using
                ' Bước 2: Lấy số lượng Loai 4 từ bảng DANH_SACH trực tiếp
                Dim sqlCountLoai4 As String = "SELECT COUNT(*) FROM DANH_SACH WHERE PHANLOAI = 'Loai 4'"
                Using cmdLoai4 As New OleDb.OleDbCommand(sqlCountLoai4, conn)
                    Dim result = cmdLoai4.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        sl_loai_4 = Convert.ToInt32(result)
                    End If
                End Using
                ' Bước 3: Tính tỷ lệ (giữ nguyên số thập phân)
                Dim tyLeLoai4 As Double = 0
                If tongSoLuong > 0 Then
                    tyLeLoai4 = (CDbl(sl_loai_4) / CDbl(tongSoLuong)) * 100
                End If
                ' Bước 4: Cập nhật KQ_HIENTAI và TY_LE cho Loai 4
                Dim sqlUpdate As String = "UPDATE TY_LE_PHAN_TRAM SET KQ_HIENTAI = ?, TY_LE = ? WHERE PHAN_LOAI = 'Loai 4'"
                Using cmdUpdate As New OleDb.OleDbCommand(sqlUpdate, conn)
                    cmdUpdate.Parameters.Add("?", OleDb.OleDbType.Integer).Value = sl_loai_4
                    cmdUpdate.Parameters.Add("?", OleDb.OleDbType.Double).Value = tyLeLoai4
                    cmdUpdate.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using
        Catch ex As Exception
            ' Không hiện MessageBox theo yêu cầu
        End Try

    End Sub
    Private Sub TinhVaCapNhatTyLeLoai4VaChiaLaiLoai2Loai3()
        Try
            Dim tongSoLuong As Integer = 0
            Dim soLuongLoai4 As Integer = 0
            Dim tyLeLoai1 As Double = 0
            Dim tyLeLoai2 As Double = 0
            Dim tyLeLoai3 As Double = 0
            Dim tyLeLoai4 As Double = 0
            Dim giatriPhanLoai As String = My.Settings.PhanLoaiTapTheD2
            Using conn As New OleDb.OleDbConnection(connectionString)
                conn.Open()
                ' B1: Tổng số người
                Using cmd As New OleDb.OleDbCommand("SELECT COUNT(*) FROM DANH_SACH", conn)
                    tongSoLuong = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
                ' B2: Số lượng Loại 4
                Using cmd As New OleDb.OleDbCommand("SELECT COUNT(*) FROM DANH_SACH WHERE PHANLOAI = 'Loai 4'", conn)
                    soLuongLoai4 = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
                ' B3: Tính tỷ lệ loại 4
                If tongSoLuong > 0 Then
                    tyLeLoai4 = (CDbl(soLuongLoai4) / CDbl(tongSoLuong)) * 100
                End If
                ' B4: Cập nhật Loại 4
                Using cmd As New OleDb.OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET KQ_HIENTAI = ?, TY_LE = ? WHERE PHAN_LOAI = 'Loai 4'", conn)
                    cmd.Parameters.AddWithValue("?", soLuongLoai4)
                    cmd.Parameters.AddWithValue("?", tyLeLoai4)
                    cmd.ExecuteNonQuery()
                End Using
                ' B5: Tính phần trăm còn lại
                Dim phanTramConLai As Double = 100 - tyLeLoai4

                ' B6: Tính tỷ lệ các loại khác theo cấu hình
                Select Case giatriPhanLoai
                    Case "Loại 1"
                        tyLeLoai1 = 20
                        tyLeLoai2 = phanTramConLai * 0.8
                        tyLeLoai3 = phanTramConLai * 0.2
                    Case "Loại 2"
                        tyLeLoai1 = 18
                        tyLeLoai2 = phanTramConLai * 0.75
                        tyLeLoai3 = phanTramConLai * 0.25
                    Case "Loại 3"
                        tyLeLoai1 = 16
                        tyLeLoai2 = phanTramConLai * 0.7
                        tyLeLoai3 = phanTramConLai * 0.3
                    Case Else
                        tyLeLoai1 = 16
                        tyLeLoai2 = phanTramConLai * 0.8
                        tyLeLoai3 = phanTramConLai * 0.2
                End Select

                ' B7: Cập nhật từng loại
                Using cmd1 As New OleDb.OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET TY_LE = ? WHERE PHAN_LOAI = 'Loai 1'", conn)
                    cmd1.Parameters.AddWithValue("?", tyLeLoai1)
                    cmd1.ExecuteNonQuery()
                End Using

                Using cmd2 As New OleDb.OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET TY_LE = ? WHERE PHAN_LOAI = 'Loai 2'", conn)
                    cmd2.Parameters.AddWithValue("?", tyLeLoai2)
                    cmd2.ExecuteNonQuery()
                End Using

                Using cmd3 As New OleDb.OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET TY_LE = ? WHERE PHAN_LOAI = 'Loai 3'", conn)
                    cmd3.Parameters.AddWithValue("?", tyLeLoai3)
                    cmd3.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            GhiNhatKy("Thuat toan tinh toan ty le phan tram tu dong")
        End Try
    End Sub
    Private Sub TinhVaCapNhat_KQ_GUIE29(conn As OleDbConnection)
        Try
            ' Bước 1: Đếm tổng số người từ Loai 1 đến Loai 4
            Dim tongQS As Integer = 0
            Dim cmdDem As New OleDbCommand("SELECT COUNT(*) FROM DANH_SACH WHERE PHANLOAI IN ('Loai 1','Loai 2','Loai 3','Loai 4')", conn)
            tongQS = CInt(cmdDem.ExecuteScalar())

            ' Bước 2: Lấy TY_LE từ bảng
            Dim tyleDict As New Dictionary(Of Integer, Double)
            Dim cmdTyLe As New OleDbCommand("SELECT STT, TY_LE FROM TY_LE_PHAN_TRAM WHERE STT IN (1,2,3,4)", conn)
            Dim reader As OleDbDataReader = cmdTyLe.ExecuteReader()
            While reader.Read()
                Dim stt As Integer = reader("STT")
                Dim tyLe As Double = 0
                If Double.TryParse(reader("TY_LE").ToString(), tyLe) Then
                    tyleDict(stt) = tyLe
                End If
            End While
            reader.Close()
            ' Bước 3: Tính các kết quả gốc (chưa làm tròn) dùng TryGetValue
            Dim tyLe2 As Double = 0
            Dim tyLe3 As Double = 0
            Dim tyLe1 As Double = 0
            tyleDict.TryGetValue(2, tyLe2)
            tyleDict.TryGetValue(3, tyLe3)
            tyleDict.TryGetValue(1, tyLe1)
            Dim kqLoai2 As Double = (tongQS * tyLe2) / 100
            Dim kqLoai3 As Double = (tongQS * tyLe3) / 100
            Dim kqLoai1 As Double = (kqLoai2 * tyLe1) / 100
            Dim kqLoai2_ThucTe As Double = kqLoai2 - kqLoai1
            ' Bước 4: Làm tròn kết quả
            Dim rLoai1 As Integer = CInt(Math.Round(kqLoai1))
            Dim rLoai2 As Integer = CInt(Math.Round(kqLoai2_ThucTe))
            Dim rLoai3 As Integer = CInt(Math.Round(kqLoai3))
            ' Bước 5: Tính tổng sau làm tròn
            Dim tongLoai123 As Integer = rLoai1 + rLoai2 + rLoai3
            Dim rLoai4 As Integer = 0
            If tongLoai123 = tongQS Then
                rLoai4 = 0
            ElseIf tongLoai123 < tongQS Then
                Dim thieu As Integer = tongQS - tongLoai123

                ' Ưu tiên cộng thiếu cho loại 2
                rLoai2 += thieu
                ' Không gán rLoai4 vì tỷ lệ là 0 hoặc không cần
            Else
                ' Nếu bị dư → xử lý như cũ (giảm từ loại dư nhất)
                Dim duThua As Integer = tongLoai123 - tongQS
                If duThua > 0 Then
                    If rLoai3 >= duThua Then
                        rLoai3 -= duThua
                    ElseIf rLoai2 >= duThua Then
                        rLoai2 -= duThua
                    Else
                        rLoai1 -= duThua
                    End If
                End If
                rLoai4 = 0
            End If
            ' Bước 6: Ghi lại kết quả vào CSDL
            Dim cmdUpdate As New OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET KQ_THUCTE = ?, KQ_GUIE29 = ? WHERE STT = ?", conn)
            Dim values = New Dictionary(Of Integer, Double) From {
    {1, rLoai1},
    {2, rLoai2},
    {3, rLoai3},
    {4, rLoai4}
}

            For Each key In values.Keys
                cmdUpdate.Parameters.Clear()
                With cmdUpdate.Parameters
                    .AddWithValue("?", values(key))

                    Dim textValue As String
                    If key = 2 Then
                        textValue = (rLoai1 + rLoai2).ToString() & "/" & tongQS.ToString()
                    Else
                        textValue = values(key).ToString() & "/" & tongQS.ToString()
                    End If

                    .AddWithValue("?", textValue)
                    .AddWithValue("?", key)
                End With
                cmdUpdate.ExecuteNonQuery()
            Next

            '' Loại 1
            'cmdUpdate.Parameters.Clear()
            'cmdUpdate.Parameters.AddWithValue("?", rLoai1)
            'cmdUpdate.Parameters.AddWithValue("?", rLoai1.ToString() & "/" & tongQS.ToString())
            'cmdUpdate.Parameters.AddWithValue("?", 1)
            'cmdUpdate.ExecuteNonQuery()

            '' Loại 2
            'cmdUpdate.Parameters.Clear()
            'cmdUpdate.Parameters.AddWithValue("?", rLoai2)
            'cmdUpdate.Parameters.AddWithValue("?", (rLoai1 + rLoai2).ToString() & "/" & tongQS.ToString()) ' Gộp như cũ
            'cmdUpdate.Parameters.AddWithValue("?", 2)
            'cmdUpdate.ExecuteNonQuery()

            '' Loại 3
            'cmdUpdate.Parameters.Clear()
            'cmdUpdate.Parameters.AddWithValue("?", rLoai3)
            'cmdUpdate.Parameters.AddWithValue("?", rLoai3.ToString() & "/" & tongQS.ToString())
            'cmdUpdate.Parameters.AddWithValue("?", 3)
            'cmdUpdate.ExecuteNonQuery()

            '' Loại 4
            'cmdUpdate.Parameters.Clear()
            'cmdUpdate.Parameters.AddWithValue("?", rLoai4)
            'cmdUpdate.Parameters.AddWithValue("?", rLoai4.ToString() & "/" & tongQS.ToString())
            'cmdUpdate.Parameters.AddWithValue("?", 4)
            'cmdUpdate.ExecuteNonQuery()

        Catch ex As Exception
            MessageBox.Show("Lỗi khi tính và cập nhật KQ_GUIE29: " & ex.Message)
        End Try
    End Sub

    Public Sub GhichuKQ(conn As OleDbConnection)
        Try
            Dim tatCaDeuBang As Boolean = True ' Giả định ban đầu là không có chênh lệch
            ' Lặp qua 3 dòng đầu (STT 1 đến 3 tương ứng Loại 1 đến Loại 3)
            For stt As Integer = 1 To 4
                Dim kqThucTe As Double = 0
                Dim kqHienTai As Double = 0

                Using cmdSelect As New OleDbCommand("SELECT KQ_HIENTAI, KQ_THUCTE FROM TY_LE_PHAN_TRAM WHERE STT = ?", conn)
                    cmdSelect.Parameters.AddWithValue("?", stt)
                    Using reader = cmdSelect.ExecuteReader()
                        If reader.Read() Then
                            Dim temp As Double
                            If Double.TryParse(reader("KQ_HIENTAI").ToString(), temp) Then
                                kqHienTai = temp
                            Else
                                ' Xử lý khi chuyển đổi không thành công (nếu cần)
                                kqHienTai = 0 ' Hoặc giá trị mặc định bạn muốn
                            End If

                            If Double.TryParse(reader("KQ_THUCTE").ToString(), temp) Then
                                kqThucTe = temp
                            Else
                                ' Xử lý khi chuyển đổi không thành công (nếu cần)
                                kqThucTe = 0 ' Hoặc giá trị mặc định bạn muốn
                            End If
                        End If
                    End Using
                End Using

                ' So sánh và tạo chuỗi ghi chú
                Dim chenhLech As Integer = CInt(kqThucTe - kqHienTai)
                Dim ghiChu As String = ""

                If chenhLech < 0 Then
                    ghiChu = $"Loại {stt}: Đang thừa {Math.Abs(chenhLech)} đồng chí"
                    tatCaDeuBang = False
                ElseIf chenhLech > 0 Then
                    ghiChu = $"Loại {stt}: Đang thiếu {Math.Abs(chenhLech)} đồng chí"
                    tatCaDeuBang = False
                Else
                    ghiChu = "" ' Trống nếu không chênh lệch
                End If

                ' Cập nhật lại cột GHI_CHU
                Using cmdUpdate As New OleDbCommand("UPDATE TY_LE_PHAN_TRAM SET GHI_CHU = ? WHERE STT = ?", conn)
                    cmdUpdate.Parameters.AddWithValue("?", ghiChu)
                    cmdUpdate.Parameters.AddWithValue("?", stt)
                    cmdUpdate.ExecuteNonQuery()
                End Using
            Next

            ' Gán giá trị vào ComboBox sau khi duyệt xong
            If tatCaDeuBang Then
                TextDieuKienXuat.Text = "TRUE"
            Else
                TextDieuKienXuat.Text = "FALSE"
            End If
            ' Ghi ngay vào My.Settings
            My.Settings.DieuKienXuatDuLieu = TextDieuKienXuat.Text
            My.Settings.Save()

        Catch ex As Exception
            MessageBox.Show("Lỗi khi so sánh KQ_HIENTAI và KQ_THUCTE: " & ex.Message)
        End Try
    End Sub

    Public Sub XuLyTatCa()
        TinhVaCapNhatTyLeLoai4()
        DemVaCapNhatPhanLoaiTQS()
        TinhVaCapNhatTyLeLoai4VaChiaLaiLoai2Loai3()
        Try
            ' Mở kết nối để truyền vào các hàm
            Using conn As New OleDb.OleDbConnection(connectionString)
                conn.Open()

                ' Gọi các hàm cần dùng conn
                TinhVaCapNhat_KQ_GUIE29(conn)
                GhichuKQ(conn)

            End Using ' tự động đóng kết nối ở đây
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub Com_phanloaid2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_phanloaid2.SelectedIndexChanged
        If Not isLoaded Then Exit Sub ' Đảm bảo form đã load
        Dim val1, val2, val3, val4 As Double

        CapNhatGiaTri()

        ' Lưu lại lựa chọn hiện tại vào My.Settings
        My.Settings.PhanLoaiTapTheD2 = Com_phanloaid2.Text
        My.Settings.Save()

        ' Gọi hàm xử lý loại 4 và chia lại loại 2, 3
        TinhVaCapNhatTyLeLoai4VaChiaLaiLoai2Loai3()

        Try
            ' Mở kết nối để truyền vào các hàm
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' Gọi các hàm cần dùng conn
                TinhVaCapNhat_KQ_GUIE29(conn)
                GhichuKQ(conn)
                ' Hiển thị TRUE hoặc FALSE vào TextBox
                TextDieuKienXuat.Text = If(My.Settings.DieuKienXuatDuLieu = "TRUE", "TRUE", "FALSE")

            End Using ' tự động đóng kết nối ở đây
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật dữ liệu: " & ex.Message)
        End Try
        ' Tiếp tục các thao tác còn lại
        KiemTraPhanTram(val1, val2, val3, val4)
        LoadDataGridView()
    End Sub
End Class
