Imports System.Data.OleDb

Public Class Form20
    Private Sub Form20_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Location = New Point(
            (Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2
        )
        LoadDuLieu()
        If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
            Dim sysFont As New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            DataGridView1.DefaultCellStyle.Font = sysFont
            DataGridView1.ColumnHeadersDefaultCellStyle.Font = sysFont
        End If
        With DataGridView1
            .Dock = DockStyle.Fill  ' Đảm bảo DataGridView lấp đầy Form
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill ' Tự động điều chỉnh cột sao cho vừa với chiều rộng
            .ReadOnly = True ' Đảm bảo không thể chỉnh sửa dữ liệu trong DataGridView
        End With
        Dim dsChucvu = {Text_chucvu1, Text_chucvu2, Text_chucvu3, Text_chucvu4, Text_chucvu5, Text_chucvu6}
        For Each txt In dsChucvu
            AddHandler txt.TextChanged, AddressOf XuLyInHoa
        Next
        LoadDuLieuLenTextBox()
        KhoaChucVuNeuTrong()
        Me.AcceptButton = Btn_Capnhat
    End Sub

    Private Sub XuLyInHoa(sender As Object, e As EventArgs)
        Dim tb As TextBox = CType(sender, TextBox)
        Dim cursorPos As Integer = tb.SelectionStart ' Lấy vị trí con trỏ hiện tại
        Dim textLength As Integer = tb.SelectionLength ' Lấy độ dài phần đang chọn
        tb.Text = tb.Text.ToUpper() ' Chuyển in hoa
        tb.SelectionStart = cursorPos
        tb.SelectionLength = textLength
    End Sub

    Private Sub LoadDuLieu()
        Try
            Dim ketNoi As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu)
            ketNoi.Open()
            Dim lenh As New OleDbCommand("SELECT * FROM CHI_HUY_D2 ORDER BY STT", ketNoi)
            Dim boDoc As OleDbDataReader = lenh.ExecuteReader()
            Dim dt As New DataTable()
            dt.Load(boDoc)
            DataGridView1.DataSource = dt

            ketNoi.Close()

        Catch ex As Exception
            MessageBox.Show("Lỗi load bảng CHI_HUY_D2: " & ex.Message)
        End Try
    End Sub
    Private Sub LoadDuLieuLenTextBox()
        Try
            ' Xóa nội dung các ô TextBox
            Dim hovatenTextBoxes() As TextBox = {Text_hovaten1, Text_hovaten2, Text_hovaten3, Text_hovaten4, Text_hovaten5, Text_hovaten6}
            Dim chucvuTextBoxes() As TextBox = {Text_chucvu1, Text_chucvu2, Text_chucvu3, Text_chucvu4, Text_chucvu5, Text_chucvu6}
            For j As Integer = 0 To 5
                hovatenTextBoxes(j).Text = ""
                chucvuTextBoxes(j).Text = ""
            Next

            ' Kết nối CSDL
            Using ketNoi As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu)
                ketNoi.Open()

                ' Load dữ liệu vào TextBox
                Dim lenh As New OleDbCommand("SELECT * FROM CHI_HUY_D2 ORDER BY STT", ketNoi)
                Dim boDoc As OleDbDataReader = lenh.ExecuteReader()
                Dim i As Integer = 0
                While boDoc.Read() AndAlso i < 6
                    hovatenTextBoxes(i).Text = boDoc("CAP_BAC_HO_TEN").ToString()
                    chucvuTextBoxes(i).Text = boDoc("CHUC_VU").ToString()
                    i += 1
                End While
                boDoc.Close()

                ' Load vào DataGridView
                Dim boDuLieu As New DataTable()
                Dim boThichUng As New OleDbDataAdapter("SELECT * FROM CHI_HUY_D2 ORDER BY STT", ketNoi)
                boThichUng.Fill(boDuLieu)
                DataGridView1.DataSource = boDuLieu

                ' Ẩn cột ID nếu có
                If DataGridView1.Columns.Contains("ID") Then
                    DataGridView1.Columns("ID").Visible = False
                End If
                ' Đổi tên cột hiển thị
                If DataGridView1.Columns.Contains("CAP_BAC_HO_TEN") Then
                    DataGridView1.Columns("CAP_BAC_HO_TEN").HeaderText = "Cấp bậc họ tên"
                End If
                If DataGridView1.Columns.Contains("CHUC_VU") Then
                    DataGridView1.Columns("CHUC_VU").HeaderText = "Chức vụ"
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LamRongTextBoxTu(startIndex As Integer)
        Dim dsHovaten = {Text_hovaten1, Text_hovaten2, Text_hovaten3, Text_hovaten4, Text_hovaten5, Text_hovaten6}
        Dim dsChucvu = {Text_chucvu1, Text_chucvu2, Text_chucvu3, Text_chucvu4, Text_chucvu5, Text_chucvu6}
        For i As Integer = startIndex To dsHovaten.Length - 1
            dsHovaten(i).Text = ""
            dsChucvu(i).Text = ""
        Next
    End Sub
    Private Sub Btn_Capnhat_Click(sender As Object, e As EventArgs) Handles Btn_Capnhat.Click
        If Not KiemTraHovatenChucvu() Then
            Exit Sub
        End If
        Try
            Using ketNoi As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu)
                ketNoi.Open()

                Dim dsHovaten = {Text_hovaten1, Text_hovaten2, Text_hovaten3, Text_hovaten4, Text_hovaten5, Text_hovaten6}
                Dim dsChucvu = {Text_chucvu1, Text_chucvu2, Text_chucvu3, Text_chucvu4, Text_chucvu5, Text_chucvu6}

                ' Đếm số dòng nhập hợp lệ
                Dim soDongNhap As Integer = 0
                For i As Integer = 0 To dsHovaten.Length - 1
                    If dsHovaten(i).Text.Trim <> "" Then
                        soDongNhap += 1
                    Else
                        Exit For
                    End If
                Next
                Dim lenhXoa As New OleDbCommand("DELETE FROM CHI_HUY_D2", ketNoi)
                lenhXoa.ExecuteNonQuery()
                For i As Integer = 0 To soDongNhap - 1
                    Dim hoten As String = dsHovaten(i).Text.Trim()
                    Dim chucvu As String = dsChucvu(i).Text.Trim()
                    If hoten <> "" Then
                        Dim lenhInsert As New OleDbCommand("INSERT INTO CHI_HUY_D2 (CAP_BAC_HO_TEN, CHUC_VU) VALUES (?, ?)", ketNoi)
                        lenhInsert.Parameters.AddWithValue("?", hoten)
                        lenhInsert.Parameters.AddWithValue("?", chucvu)
                        lenhInsert.ExecuteNonQuery()
                    End If
                Next
            End Using
            Label13.Text = "Cập nhật dữ liệu thành công."
            Label13.Visible = True
            KhoaChucVuNeuTrong()
            DanhLaiSoThuTu()
            LoadDuLieu()
            GhiNhatKy("Cap nhat danh sach BCH")
        Catch ex As Exception
            MessageBox.Show("Lỗi cập nhật: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub KhoaChucVuNeuTrong()
        Dim dsHovaten = {Text_hovaten1, Text_hovaten2, Text_hovaten3, Text_hovaten4, Text_hovaten5, Text_hovaten6}
        Dim dsChucvu = {Text_chucvu1, Text_chucvu2, Text_chucvu3, Text_chucvu4, Text_chucvu5, Text_chucvu6}
        ' Duyệt từ dòng đầu tiên
        For i As Integer = 0 To dsHovaten.Length - 1
            If i = 0 OrElse Not String.IsNullOrWhiteSpace(dsHovaten(i - 1).Text) Then
                ' Cho phép nhập nếu là dòng đầu tiên hoặc dòng trước có dữ liệu
                dsHovaten(i).Enabled = True
                If String.IsNullOrWhiteSpace(dsHovaten(i).Text) Then
                    dsChucvu(i).Enabled = False
                Else
                    dsChucvu(i).Enabled = True
                End If
            Else
                For j As Integer = i To dsHovaten.Length - 1
                    dsHovaten(j).Text = ""
                    dsHovaten(j).Enabled = False
                    dsChucvu(j).Text = ""
                    dsChucvu(j).Enabled = False
                Next
                Exit For
            End If
        Next
    End Sub
    Private Sub DanhLaiSoThuTu()
        Dim ketNoiChuoi As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu
        Dim dsDuLieu As New DataTable()
        Using ketNoi As New OleDbConnection(ketNoiChuoi)
            ketNoi.Open()
            ' Lấy dữ liệu gồm cả ID, sắp xếp theo ID tăng dần
            Dim boDoc As New OleDbDataAdapter("SELECT ID FROM CHI_HUY_D2 ORDER BY ID", ketNoi)
            boDoc.Fill(dsDuLieu)
            For i As Integer = 0 To dsDuLieu.Rows.Count - 1
                Dim id As Integer = Convert.ToInt32(dsDuLieu.Rows(i)("ID"))
                Dim lenhUpdate As New OleDbCommand("UPDATE CHI_HUY_D2 SET STT = ? WHERE ID = ?", ketNoi)
                lenhUpdate.Parameters.AddWithValue("?", i + 1) ' Gán lại STT mới
                lenhUpdate.Parameters.AddWithValue("?", id)    ' Cập nhật theo ID duy nhất
                lenhUpdate.ExecuteNonQuery()
            Next
            ketNoi.Close()
        End Using
    End Sub
    Private Function KiemTraHovatenChucvu() As Boolean
        Dim dsHovaten = {Text_hovaten1, Text_hovaten2, Text_hovaten3, Text_hovaten4, Text_hovaten5, Text_hovaten6}
        Dim dsChucvu = {Text_chucvu1, Text_chucvu2, Text_chucvu3, Text_chucvu4, Text_chucvu5, Text_chucvu6}
        For i As Integer = 0 To dsHovaten.Length - 1
            If Not String.IsNullOrWhiteSpace(dsHovaten(i).Text) AndAlso String.IsNullOrWhiteSpace(dsChucvu(i).Text) Then
                MessageBox.Show("Chức vụ của đồng chí " & dsHovaten(i).Text & " không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False ' Không cho phép lưu
            End If
        Next
        Return True ' Nếu tất cả đều hợp lệ
    End Function
    Private Sub KhoaChucVuNeuTrong(dsHovaten As TextBox())
        Dim dsChucvu = {Text_chucvu1, Text_chucvu2, Text_chucvu3, Text_chucvu4, Text_chucvu5, Text_chucvu6}
        For i As Integer = 0 To dsHovaten.Length - 1
            If String.IsNullOrWhiteSpace(dsHovaten(i).Text) Then
                dsChucvu(i).Enabled = False ' Nếu TextBox họ tên trống, khóa TextBox chức vụ
            Else
                dsChucvu(i).Enabled = True ' Nếu có tên, mở khóa TextBox chức vụ
            End If
        Next
    End Sub
    Private Sub KhoaTextBoxTheoHovaten(dsHovaten As TextBox())
        ' Tự động khóa TextBox chức vụ tiếp theo nếu TextBox họ tên trước đó trống
        For i As Integer = 0 To dsHovaten.Length - 1
            If String.IsNullOrWhiteSpace(dsHovaten(i).Text) Then
                ' Nếu TextBox họ tên trống, khóa tất cả TextBox chức vụ sau nó
                If i + 1 < dsHovaten.Length Then
                    dsHovaten(i + 1).Enabled = False
                End If
            Else
                ' Nếu TextBox họ tên không trống, mở khóa tất cả TextBox chức vụ sau nó
                If i + 1 < dsHovaten.Length Then
                    dsHovaten(i + 1).Enabled = True
                End If
            End If
        Next
    End Sub
    Private Sub Text_hovaten_TextChanged(sender As Object, e As EventArgs) Handles _
    Text_hovaten1.TextChanged, Text_hovaten2.TextChanged, Text_hovaten3.TextChanged,
    Text_hovaten4.TextChanged, Text_hovaten5.TextChanged, Text_hovaten6.TextChanged
        ' Kiểm tra và khóa các TextBox chức vụ tương ứng nếu TextBox họ tên trống
        KhoaChucVuNeuTrong()
    End Sub
    Private Sub Form20_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Try
            Dim frmTrangChu As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(f) f.Name = "TrangChu")
            If frmTrangChu IsNot Nothing Then
                Dim tc As TrangChu = DirectCast(frmTrangChu, TrangChu)
                tc.LoadcomboboxChiHuy()
                tc.LoadChucVu()
            Else
                ' Có thể bỏ dòng này nếu bạn không muốn hiện thông báo
                'MessageBox.Show("Form TrangChu chưa mở nên không thể cập nhật dữ liệu.")
                Console.Beep(2100, 200)
            End If
        Catch ex As Exception
        End Try
    End Sub


End Class
