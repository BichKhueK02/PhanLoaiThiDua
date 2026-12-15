Imports System.Data.OleDb
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Microsoft.Office.Interop

Public Class Form4
    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
    Dim connString As String = connectionString
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Me.MaximizeBox = True
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.StartPosition = FormStartPosition.Manual
        Dim screen As Screen = Screen.PrimaryScreen
        Me.Left = (screen.WorkingArea.Width - Me.Width) \ 2
        Me.Top = (screen.WorkingArea.Height - Me.Height) \ 2
        CapNhatDataGridView()
        LoadData()
        CheckBox1.Checked = My.Settings.CheckBox1State
        Text_uphoten.Focus()
        Tongcongdongchi()
        Me.AcceptButton = Btn_luudatamoi
    End Sub

    Private Sub Form4_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        TryCast(Application.OpenForms("Form3"), Form3)?.RefreshDataGridView()
    End Sub

    Private Sub Tongcongdongchi()
        Dim soDongHienTai As Integer = 0
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then ' Bỏ qua dòng mới (dòng trắng)
                soDongHienTai += 1
            End If
        Next
        Label2.Text = "Tổng cộng: " & soDongHienTai.ToString() & " đồng chí./."
    End Sub
    Private Sub Text_upstt_Leave(sender As Object, e As EventArgs)
        Try
            ' KẾT NỐI CSDL ACCESS
            Using conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
                conn.Open()
                Dim maxSTT = 0
                Dim cmdMaxSTT As New OleDbCommand("SELECT MAX(STT) FROM DANH_SACH", conn)
                Dim result = cmdMaxSTT.ExecuteScalar
                If Not IsDBNull(result) Then maxSTT = Convert.ToInt32(result)
                ' XỬ LÝ STT NHẬP VÀO
                Dim nhapSTT As Integer
                If Not Integer.TryParse(Text_upstt.Text, nhapSTT) OrElse nhapSTT < 1 Then
                    nhapSTT = maxSTT + 1 ' Nếu nhập sai, lấy STT lớn nhất +1
                ElseIf nhapSTT > maxSTT + 1 Then
                    nhapSTT = maxSTT + 1 ' Nếu vượt quá, tự động lấy giá trị max + 1
                End If
                ' CẬP NHẬT LẠI GIÁ TRỊ TRONG TEXTBOX
                Text_upstt.Text = nhapSTT.ToString
            End Using
        Catch ex As Exception
            Label1.Text = "❌ Lỗi khi kiểm tra STT: " & ex.Message
        End Try
    End Sub

    Private Sub CapNhatDataGridView()
        Try
            ' Tạm dừng vẽ lại lưới để tăng tốc
            DataGridView1.SuspendLayout()

            ' Tải dữ liệu (nếu LoadData() nặng, cần tối ưu bên trong)
            DataGridView1.DataSource = Nothing
            LoadData()

            ' Bật DoubleBuffered để tránh nhấp nháy
            Dim dgvType As Type = GetType(DataGridView)
            Dim pi As Reflection.PropertyInfo = dgvType.GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
            If pi IsNot Nothing Then pi.SetValue(DataGridView1, True, Nothing)

            ' Cài đặt font hệ thống
            Dim fontChung As New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            Dim fontTieuDe As New Font(My.Settings.SysFontName, My.Settings.SysFontSize, FontStyle.Bold)

            With DataGridView1
                ' Tùy chọn hiển thị mượt và giống Excel
                .EnableHeadersVisualStyles = False
                .GridColor = Color.Gainsboro
                .CellBorderStyle = DataGridViewCellBorderStyle.Single
                .DefaultCellStyle.Font = fontChung
                .RowHeadersVisible = False
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells ' nhanh hơn AllCells
                .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AllowUserToResizeRows = False
                .ReadOnly = True
            End With

            ' Căn giữa một số cột số
            Dim canGiua As DataGridViewContentAlignment = DataGridViewContentAlignment.MiddleCenter
            Dim cotCanGiua As String() = {"STT", "SOHIEU", "NAMSINH", "VAOCAND"}
            For Each cot As String In cotCanGiua
                Dim col = DataGridView1.Columns.Cast(Of DataGridViewColumn)().FirstOrDefault(Function(c) c.Name = cot)
                If col IsNot Nothing Then col.DefaultCellStyle.Alignment = canGiua
            Next

            ' Định dạng tiêu đề cột
            For Each column As DataGridViewColumn In DataGridView1.Columns
                With column.HeaderCell.Style
                    .Alignment = canGiua
                    .Font = fontTieuDe
                End With
            Next

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi cập nhật dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            ' Kích hoạt lại vẽ giao diện
            DataGridView1.ResumeLayout()
        End Try
    End Sub


    Private Sub LoadData()
        Try
            Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT * FROM DANH_SACH ORDER BY STT"
                ' Sử dụng DataTable để load nhanh hơn
                Dim dt As New DataTable()
                Using adapter As New OleDbDataAdapter(query, conn)
                    adapter.Fill(dt)
                End Using
                DataGridView1.DataSource = dt
                ' Đưa cột STT vào đầu tiên
                If DataGridView1.Columns.Contains("STT") Then
                    DataGridView1.Columns("STT").DisplayIndex = 0
                End If
                ' Ẩn cột ID (nếu có)
                If DataGridView1.Columns.Contains("ID") Then
                    DataGridView1.Columns("ID").Visible = False
                End If
                Dim columnHeaders As New Dictionary(Of String, String) From {
    {"STT", "Số TT"},
    {"HOVATEN", "Họ và tên"},
    {"SOHIEU", "Số hiệu"},
    {"NAMSINH", "Năm sinh"},
    {"QUEQUAN", "Quê quán"},
    {"VAOCAND", "Vào CAND"},
    {"CAPBAC", "Cấp bậc"},
    {"CHUCVU", "Chức vụ"},
    {"DONVI", "Đơn vị"},
    {"PHANLOAI", "Phân loại"}
}

                For Each col In columnHeaders
                    If DataGridView1.Columns.Contains(col.Key) Then
                        DataGridView1.Columns(col.Key).HeaderText = col.Value
                    End If
                Next

                ' Tùy chỉnh giao diện
                With DataGridView1
                    ' Tùy chỉnh giao diện cho Header
                    .ColumnHeadersDefaultCellStyle.Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize, FontStyle.Bold)
                    .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                    .DefaultCellStyle.Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
                End With
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Text_uphoten_TextChanged(sender As Object, e As EventArgs) Handles Text_uphoten.TextChanged
        Dim cursorPosition As Integer = Text_uphoten.SelectionStart
        If Not String.IsNullOrWhiteSpace(Text_uphoten.Text) Then
            Dim words As String() = Text_uphoten.Text.Split(" "c)
            For i As Integer = 0 To words.Length - 1
                If words(i).Length > 0 Then
                    words(i) = Char.ToUpper(words(i)(0)) & words(i).Substring(1).ToLower()
                End If
            Next
            Text_uphoten.Text = String.Join(" ", words)
        End If
        Text_uphoten.SelectionStart = cursorPosition
    End Sub
    Private Sub Text_upquequan_TextChanged(sender As Object, e As EventArgs) Handles Text_upquequan.TextChanged
        Dim cursorPosition As Integer = Text_upquequan.SelectionStart
        If Not String.IsNullOrWhiteSpace(Text_upquequan.Text) Then
            Dim words As String() = Text_upquequan.Text.Split(" "c)
            For i As Integer = 0 To words.Length - 1
                If words(i).Length > 0 Then
                    words(i) = Char.ToUpper(words(i)(0)) & words(i).Substring(1).ToLower()
                End If
            Next
            Text_upquequan.Text = String.Join(" ", words)
        End If
        Text_upquequan.SelectionStart = cursorPosition
    End Sub

    Private Sub Btn_luudatamoi_Click(sender As Object, e As EventArgs) Handles Btn_luudatamoi.Click
        Try
            ' Kiểm tra xem người dùng đã nhập đầy đủ thông tin chưa
            If String.IsNullOrWhiteSpace(Text_uphoten.Text) OrElse
           String.IsNullOrWhiteSpace(Text_upnamsinh.Text) OrElse
           String.IsNullOrWhiteSpace(Text_upquequan.Text) OrElse
           String.IsNullOrWhiteSpace(Text_upvaocand.Text) OrElse
           String.IsNullOrWhiteSpace(Text_upcapbac.Text) OrElse
           String.IsNullOrWhiteSpace(Text_upchucvu.Text) OrElse
           String.IsNullOrWhiteSpace(Com_updonvi.Text) OrElse
           String.IsNullOrWhiteSpace(Com_upphanloai.Text) Then
                Label1.Text = "❌ Vui lòng nhập đầy đủ thông tin!"
                Exit Sub
            End If
            ' Kiểm tra nếu STT đã tồn tại trong CSDL Access
            Dim stt = Convert.ToInt32(Text_upstt.Text)
            Dim found = False
            ' Kiểm tra nếu STT đã tồn tại trong bảng DANH_SACH
            Dim sql = "SELECT * FROM DANH_SACH WHERE STT = @stt"
            Dim connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@stt", stt)
                    Using reader = cmd.ExecuteReader
                        If reader.HasRows Then
                            ' Nếu STT đã tồn tại
                            found = True
                        End If
                    End Using
                End Using
            End Using

            ' Nếu STT đã tồn tại, thực hiện việc chèn vào trước STT đã nhập
            If found Then
                ' Bước 1: Cập nhật lại STT của các dòng sau STT đã nhập
                Dim updateQuery = "UPDATE DANH_SACH SET STT = STT + 1 WHERE STT >= @stt"
                Using conn As New OleDbConnection(connectionString)
                    conn.Open()

                    Using cmd As New OleDbCommand(updateQuery, conn)
                        cmd.Parameters.AddWithValue("@stt", stt)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                ' Bước 2: Thực hiện chèn dòng mới vào vị trí STT đã nhập
                Dim insertQuery = "INSERT INTO DANH_SACH (STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI) " &
                                        "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
                Using conn As New OleDbConnection(connectionString)
                    conn.Open()

                    Using cmd As New OleDbCommand(insertQuery, conn)
                        With cmd.Parameters
                            .AddWithValue("?", stt)  ' STT
                            .AddWithValue("?", Text_uphoten.Text.Trim())  ' HOVATEN
                            .AddWithValue("?", Text_upsohieu.Text.Trim())  ' SOHIEU
                            .AddWithValue("?", Text_upnamsinh.Text.Trim())  ' NAMSINH
                            .AddWithValue("?", Text_upquequan.Text.Trim())  ' QUEQUAN
                            .AddWithValue("?", Text_upvaocand.Text.Trim())  ' VAOCAND
                            .AddWithValue("?", Text_upcapbac.Text.Trim())  ' CAPBAC
                            .AddWithValue("?", Text_upchucvu.Text.Trim())  ' CHUCVU
                            .AddWithValue("?", Com_updonvi.Text.Trim())  ' DONVI
                            .AddWithValue("?", Com_upphanloai.Text.Trim())  ' PHANLOAI
                        End With
                        ' Thực thi câu lệnh
                        cmd.ExecuteNonQuery()
                    End Using

                End Using

            Else
                ' Nếu STT chưa tồn tại, thực hiện việc thêm mới vào CSDL
                Dim insertQuery = "INSERT INTO DANH_SACH (STT, HOVATEN, SOHIEU, NAMSINH, QUEQUAN, VAOCAND, CAPBAC, CHUCVU, DONVI, PHANLOAI) " &
                                        "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
                Using conn As New OleDbConnection(connectionString)
                    conn.Open()
                    Using cmd As New OleDbCommand(insertQuery, conn)
                        With cmd.Parameters
                            .AddWithValue("?", stt)  ' STT
                            .AddWithValue("?", Text_uphoten.Text.Trim())  ' HOVATEN
                            .AddWithValue("?", Text_upsohieu.Text.Trim())  ' SOHIEU
                            .AddWithValue("?", Text_upnamsinh.Text.Trim())  ' NAMSINH
                            .AddWithValue("?", Text_upquequan.Text.Trim())  ' QUEQUAN
                            .AddWithValue("?", Text_upvaocand.Text.Trim())  ' VAOCAND
                            .AddWithValue("?", Text_upcapbac.Text.Trim())  ' CAPBAC
                            .AddWithValue("?", Text_upchucvu.Text.Trim())  ' CHUCVU
                            .AddWithValue("?", Com_updonvi.Text.Trim())  ' DONVI
                            .AddWithValue("?", Com_upphanloai.Text.Trim())  ' PHANLOAI
                        End With
                        ' Thực thi câu lệnh
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
            End If
            ' Sau khi thực hiện thay đổi, làm mới lại DataGridView
            LoadDataToDataGridView()

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi thực hiện thao tác: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' ======= Đánh lại STT cho các dòng sau dòng vừa chèn =======
        Try
            Dim baseSTT = Convert.ToInt32(Text_upstt.Text) + 1
            Dim dt As New DataTable()
            Dim selectQuery = "SELECT ID, STT FROM DANH_SACH WHERE STT > @stt ORDER BY STT ASC"

            Using conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh)
                conn.Open()
                Using cmd As New OleDbCommand(selectQuery, conn)
                    cmd.Parameters.AddWithValue("@stt", Convert.ToInt32(Text_upstt.Text))
                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
                ' Đánh lại STT lần lượt từ baseSTT
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim newSTT = baseSTT + i
                    Dim id = dt.Rows(i)("ID") ' Giả sử bảng có cột ID làm khóa chính
                    Using updateCmd As New OleDbCommand("UPDATE DANH_SACH SET STT = @newstt WHERE ID = @id", conn)
                        updateCmd.Parameters.AddWithValue("@newstt", newSTT)
                        updateCmd.Parameters.AddWithValue("@id", id)
                        updateCmd.ExecuteNonQuery()
                    End Using
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi đánh lại STT: " & ex.Message, "Lỗi STT", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
        If CheckBox1.Checked Then
            LamRong()  ' Gọi hàm LamRong để xóa các TextBox và ComboBox
        End If
    End Sub
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        My.Settings.CheckBox1State = CheckBox1.Checked
        My.Settings.Save()
    End Sub
    Private Sub LamRong()
        Text_upstt.Clear()
        Text_upsohieu.Clear()
        Text_uphoten.Clear()
        Text_upnamsinh.Clear()
        Text_upquequan.Clear()
        Text_upvaocand.Clear()
        Text_upcapbac.SelectedIndex = -1
        Text_upchucvu.SelectedIndex = -1
        Com_updonvi.SelectedIndex = -1
        Com_upphanloai.SelectedIndex = -1
    End Sub
    Private Sub LoadDataToDataGridView()
        ' Lấy lại dữ liệu từ CSDL và đổ vào DataGridView
        Dim sql As String = "SELECT * FROM DANH_SACH ORDER BY STT"
        Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccesschinh
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Using cmd As New OleDbCommand(sql, conn)
                Using da As New OleDbDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DataGridView1.DataSource = dt
                End Using
            End Using
        End Using
    End Sub
End Class

