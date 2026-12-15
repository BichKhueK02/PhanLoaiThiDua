Imports System.Data.OleDb
Imports System.Data.SqlClient

Public Class Form9


    Private WithEvents ErrorTimer As New Timer()
    Private Const PlaceholderUsername As String = "Admin"
    Private Const PlaceholderPassword As String = "0000"
    Private soLanSai As Integer = 0 ' Đếm số lần nhập sai
    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Kiểm tra và khởi động CSDL
        KiemTraVaKhoiDongCSDL()
        CauHinhGiaoDien()
        SetPlaceholder(TxtUsername, PlaceholderUsername)
        SetPlaceholder(TxtPassword, PlaceholderPassword)
        ErrorTimer.Interval = 400
        ErrorTimer.Enabled = False
        TxtPassword.UseSystemPasswordChar = Not ChkShowPassword.Checked
        ''TxtUsername.Focus()
        Me.AcceptButton = BtnLogin
    End Sub
    ' Hàm cấu hình giao diện
    Private Sub CauHinhGiaoDien()
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        CenterForm()
    End Sub
    Private Sub CenterForm()
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
    End Sub
    Private Sub SetPlaceholder(txtBox As TextBox, placeholder As String)
        If String.IsNullOrWhiteSpace(txtBox.Text) Then
            txtBox.Text = placeholder
            txtBox.ForeColor = Color.Gray
            If txtBox Is TxtPassword Then txtBox.UseSystemPasswordChar = False
        End If
    End Sub
    Private Sub TxtBox_Enter(sender As Object, e As EventArgs) Handles TxtUsername.Enter, TxtPassword.Enter
        Dim txtBox As TextBox = CType(sender, TextBox)
        If txtBox.Text = PlaceholderUsername OrElse txtBox.Text = PlaceholderPassword Then
            txtBox.Text = String.Empty
            txtBox.ForeColor = Color.Black
            If txtBox Is TxtPassword Then txtBox.UseSystemPasswordChar = True
        End If
    End Sub
    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click
        ' Kiểm tra thông tin đăng nhập
        Dim tenNhap As String = TxtUsername.Text.Trim()
        Dim matKhau As String = TxtPassword.Text.Trim()

        ' Kiểm tra nếu tên người dùng hoặc mật khẩu trống
        If String.IsNullOrEmpty(tenNhap) OrElse String.IsNullOrEmpty(matKhau) Then
            LblError.Text = "Tên đăng nhập hoặc mật khẩu không được để trống."
            Return
        End If
        ' Mở kết nối CSDL
        Dim ktketNoi As OleDbConnection = Nothing
        Try
            ' Cấu hình kết nối
            ktketNoi = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu)
            ktketNoi.Open()
            ' Câu lệnh SQL với tham số
            Dim lenh As New OleDbCommand("SELECT STT, TENTAIKHOAN, MATKHAU FROM ADMIN WHERE STT IN (1, 2) AND TENTAIKHOAN = ? AND MATKHAU = ?", ktketNoi)
            ' Thêm tham số vào câu lệnh SQL
            lenh.Parameters.AddWithValue("?", tenNhap)
            lenh.Parameters.AddWithValue("?", matKhau)

            ' Thực thi câu lệnh và đọc dữ liệu
            Dim doc As OleDbDataReader = lenh.ExecuteReader()
            Dim hopLe As Boolean = False
            ' Duyệt qua các bản ghi trả về
            While doc.Read()
                Dim tenTrongCSDL As String = doc("TENTAIKHOAN").ToString()
                Dim mkTrongCSDL As String = doc("MATKHAU").ToString()
                Dim stt As Integer = CInt(doc("STT"))

                ' Kiểm tra nếu thông tin đăng nhập hợp lệ
                If tenNhap = tenTrongCSDL AndAlso matKhau = mkTrongCSDL Then
                    hopLe = True
                    Exit While
                End If
            End While

            doc.Close()

            ' Đóng kết nối sau khi thao tác xong
            ktketNoi.Close()

            ' Kiểm tra kết quả đăng nhập
            If hopLe Then
                ' Nếu đăng nhập thành công
                LblError.Text = ""
                ErrorTimer.Stop()
                soLanSai = 0
                Me.Hide()
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                ' Nếu đăng nhập không thành công
                soLanSai += 1
                If soLanSai >= 5 Then
                    LblError.Text = "Đồng chí thật nguy hiểm!"
                    Me.Close()
                Else
                    LblError.Text = "Tên đăng nhập hoặc mật khẩu không đúng."
                    Console.Beep(1200, 200)
                    ErrorTimer.Stop()
                    ErrorTimer.Start()
                    TxtUsername.Text = ""
                    TxtPassword.Text = ""
                    TxtUsername.Focus()
                End If
            End If

        Catch ex As OleDbException
            ' Bắt lỗi kết nối CSDL và thông báo cho người dùng
            MsgBox("Lỗi kết nối CSDL: " & ex.Message, MsgBoxStyle.Critical, "Lỗi CSDL")
        Catch ex As Exception
            ' Bắt lỗi chung nếu có và thông báo cho người dùng
            MsgBox("Đã xảy ra lỗi: " & ex.Message, MsgBoxStyle.Critical, "Lỗi")
        Finally
            ' Đảm bảo kết nối được đóng nếu có mở
            If ktketNoi IsNot Nothing AndAlso ktketNoi.State = ConnectionState.Open Then
                ktketNoi.Close()
            End If
        End Try
        ' Phát ra âm thanh nếu có lỗi
        Console.Beep(1200, 200)
        GhiNhatKy("Dang nhap thanh cong vao CSDL EXCEL")
    End Sub

    Private Sub ErrorTimer_Tick(sender As Object, e As EventArgs) Handles ErrorTimer.Tick
        LblError.Text = ""
        ErrorTimer.Stop()
    End Sub
    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        Me.Close()
        GhiNhatKy("Thoat chuong trinh dang nhap vao CSDL EX")
    End Sub
    Private Sub ChkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles ChkShowPassword.CheckedChanged
        TxtPassword.UseSystemPasswordChar = Not ChkShowPassword.Checked
        My.Settings.ShowPassword = ChkShowPassword.Checked
        My.Settings.Save()
    End Sub
End Class
