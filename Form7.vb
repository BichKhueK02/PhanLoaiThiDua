Public Class Form7

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual ' Cho phép tùy chỉnh vị trí form
        Dim screen As Screen = Screen.PrimaryScreen ' Lấy thông tin màn hình chính
        Me.Left = (screen.WorkingArea.Width - Me.Width) \ 2 ' Căn giữa theo chiều ngang
        Me.Top = (screen.WorkingArea.Height - Me.Height) \ 2 ' Căn giữa theo chiều dọc
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedSingle ' Ngăn chặn thay đổi kích thước form
        Text_taikhoan.ReadOnly = True
        Text_matkhaucu.UseSystemPasswordChar = True
        Text_matkhaumoi.UseSystemPasswordChar = True
        Text_nhaplaimatkhau.UseSystemPasswordChar = True
        Text_matkhaucu.Focus()
        Me.AcceptButton = Btn_doimatkhau
    End Sub
    Private Sub Pic_ShowPassword_Click(sender As Object, e As EventArgs)
        Text_matkhaucu.UseSystemPasswordChar = Not Text_matkhaucu.UseSystemPasswordChar
    End Sub
    Private Sub Pic_ShowPassMoi_Click(sender As Object, e As EventArgs)
        Text_matkhaumoi.UseSystemPasswordChar = Not Text_matkhaumoi.UseSystemPasswordChar
    End Sub

    Private Sub Pic_ShowNhapLai_Click_1(sender As Object, e As EventArgs)
        Text_nhaplaimatkhau.UseSystemPasswordChar = Not Text_nhaplaimatkhau.UseSystemPasswordChar
    End Sub

    Private Sub Btn_doimatkhau_Click(sender As Object, e As EventArgs) Handles Btn_doimatkhau.Click
        Dim taikhoan = Text_taikhoan.Text.Trim
        Dim matkhaucu = Text_matkhaucu.Text
        Dim matkhaumoi = Text_matkhaumoi.Text
        Dim nhaplaimatkhau = Text_nhaplaimatkhau.Text

        ' Kiểm tra nhập liệu
        If taikhoan = "" Or matkhaucu = "" Or matkhaumoi = "" Or nhaplaimatkhau = "" Then
            MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Kiểm tra mật khẩu mới nhập lại
        If matkhaumoi <> nhaplaimatkhau Then
            MessageBox.Show("Mật khẩu mới và xác nhận không khớp.", "Lỗi xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        ' Kiểm tra mật khẩu mới có trùng với mật khẩu cũ không
        If matkhaumoi = matkhaucu Then
            MessageBox.Show("Mật khẩu mới không được trùng với mật khẩu cũ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Text_matkhaucu.Clear()
            Text_matkhaumoi.Clear()
            Text_nhaplaimatkhau.Clear()
            Exit Sub
        End If

        ' Chuỗi kết nối tới CSDL phụ
        Dim connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu

        Using conn As New OleDb.OleDbConnection(connStr)
            conn.Open()

            ' Kiểm tra mật khẩu cũ có đúng không
            Dim sqlCheck = "SELECT COUNT(*) FROM ADMIN WHERE TENTAIKHOAN=? AND MATKHAU=?"
            Using cmdCheck As New OleDb.OleDbCommand(sqlCheck, conn)
                cmdCheck.Parameters.AddWithValue("?", taikhoan)
                cmdCheck.Parameters.AddWithValue("?", matkhaucu)

                Dim count As Integer = cmdCheck.ExecuteScalar()
                If count = 0 Then
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu cũ không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End Using

            ' Cập nhật mật khẩu mới
            Dim sqlUpdate = "UPDATE ADMIN SET MATKHAU = ?, TENTAIKHOAN = ? WHERE STT = 2"
            Using cmdUpdate As New OleDb.OleDbCommand(sqlUpdate, conn)
                cmdUpdate.Parameters.AddWithValue("?", matkhaumoi)
                cmdUpdate.Parameters.AddWithValue("?", taikhoan)
                cmdUpdate.ExecuteNonQuery()
            End Using
            MessageBox.Show("Mật khẩu đã được cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Xóa các ô nhập
            Text_matkhaucu.Clear()
            Text_matkhaumoi.Clear()
            Text_nhaplaimatkhau.Clear()
        End Using
    End Sub

    Private Sub Btn_khoiphucmatkhau_Click(sender As Object, e As EventArgs) Handles Btn_khoiphucmatkhau.Click
        Dim matkhaugoc As String = InputBox("Nhập mật khẩu gốc để xác nhận khôi phục:", "Xác thực mật khẩu gốc")

        If matkhaugoc = "" Then
            MessageBox.Show("Bạn chưa nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Kết nối CSDL
        Dim connStrp As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu

        Using conn As New OleDb.OleDbConnection(connStrp)
            conn.Open()

            ' Kiểm tra mật khẩu gốc (STT = 1)
            Dim sqlCheck As String = "SELECT COUNT(*) FROM ADMIN WHERE STT = 1 AND MATKHAU = ?"
            Using cmdCheck As New OleDb.OleDbCommand(sqlCheck, conn)
                cmdCheck.Parameters.AddWithValue("?", matkhaugoc)

                Dim count As Integer = CInt(cmdCheck.ExecuteScalar())
                If count = 0 Then
                    MessageBox.Show("Mật khẩu gốc không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End Using

            ' Lấy mật khẩu gốc từ STT = 1
            Dim matkhaugoc_chinhthuc As String = ""
            Dim sqlGet As String = "SELECT MATKHAU FROM ADMIN WHERE STT = 1"
            Using cmdGet As New OleDb.OleDbCommand(sqlGet, conn)
                matkhaugoc_chinhthuc = CStr(cmdGet.ExecuteScalar())
            End Using
            ' Cập nhật lại mật khẩu mới (STT = 2) và gán tên tài khoản là "Admin"
            Dim sqlUpdate As String = "UPDATE ADMIN SET MATKHAU = ?, TENTAIKHOAN = ? WHERE STT = 2"
            Using cmdUpdate As New OleDb.OleDbCommand(sqlUpdate, conn)
                cmdUpdate.Parameters.AddWithValue("?", matkhaugoc_chinhthuc)
                cmdUpdate.Parameters.AddWithValue("?", "Admin")
                cmdUpdate.ExecuteNonQuery()
            End Using
            ' Cập nhật mật khẩu mới và tên tài khoản (STT = 2)
            Dim sqlUpdatePass As String = "UPDATE ADMIN SET MATKHAU = ?, TENTAIKHOAN = ? WHERE STT = 2"
            Using cmdUpdatePass As New OleDb.OleDbCommand(sqlUpdatePass, conn)
                cmdUpdatePass.Parameters.AddWithValue("?", matkhaugoc_chinhthuc)
                cmdUpdatePass.Parameters.AddWithValue("?", "Admin")
                cmdUpdatePass.ExecuteNonQuery()
            End Using
            MessageBox.Show("Mật khẩu đã được khôi phục về mật khẩu gốc!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Using
        GhiNhatKy("Khoi phuc mat khau voi quyen Admin, dua CSDL ve cai dat goc!")
    End Sub
    Private Sub Btn_thoat_Click(sender As Object, e As EventArgs) Handles Btn_thoat.Click
        Me.Close()
        GhiNhatKy("Thoat chuong trinh doi mat khau nguoi dung")
    End Sub

End Class