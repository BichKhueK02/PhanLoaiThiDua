

Imports System.Data.OleDb
    Imports System.Data.SqlClient

Public Class Form11
    Private WithEvents ErrorTimer As New Timer()
    Private Const PlaceholderUsername As String = "Admin"
    Private Const PlaceholderPassword As String = "0000"
    Private soLanSai As Integer = 0 ' Đếm số lần nhập sai
    Private Sub Form11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
    Private Sub TxtBox_Leave(sender As Object, e As EventArgs) Handles TxtUsername.Leave, TxtPassword.Leave
        Dim txtBox As TextBox = CType(sender, TextBox)
        SetPlaceholder(txtBox, If(txtBox Is TxtUsername, PlaceholderUsername, PlaceholderPassword))
    End Sub
    Private Sub TxtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtPassword.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            BtnLogin_Click(sender, e)
        End If
    End Sub

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click
        ' Lưu lại trạng thái ban đầu
        Dim mauNenGoc As Color = BtnLogin.BackColor
        Dim tenNutGoc As String = BtnLogin.Text
        With BtnLogin
            .Text = "Đang kiểm tra..."
            .BackColor = Color.Orange
            .Enabled = False
        End With
        Application.DoEvents() ' Cho giao diện cập nhật ngay lập tức
        Dim ketNoi As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu)
        Dim tenNhap As String = TxtUsername.Text.Trim()
        Dim matKhau As String = TxtPassword.Text.Trim()

        Try
            ketNoi.Open()
            Dim lenh As New OleDbCommand("SELECT * FROM ADMIN", ketNoi)
            Dim doc As OleDbDataReader = lenh.ExecuteReader()
            Dim hopLe As Boolean = False

            While doc.Read()
                Dim tenTrongCSDL As String = doc("TENTAIKHOAN").ToString()
                Dim mkTrongCSDL As String = doc("MATKHAU").ToString()
                Dim stt As Integer = CInt(doc("STT"))
                If tenNhap = tenTrongCSDL AndAlso matKhau = mkTrongCSDL Then
                    hopLe = True
                    Exit While
                End If
            End While
            doc.Close()
            ketNoi.Close()

            If hopLe Then
                LblError.Text = ""
                ErrorTimer.Stop()
                soLanSai = 0
                GhiNhatKy("Dang nhap thanh cong vao CSDL EX")
                ' Khôi phục trạng thái nút trước khi đóng
                BtnLogin.Text = tenNutGoc
                BtnLogin.BackColor = mauNenGoc
                BtnLogin.Enabled = True
                Me.Hide()
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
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

        Catch ex As Exception
            MsgBox("Lỗi kết nối CSDL: " & ex.Message)
        Finally
            ' Dù thành công hay lỗi cũng khôi phục nút
            With BtnLogin
                .Text = tenNutGoc
                .BackColor = mauNenGoc
                .Enabled = True
            End With
        End Try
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
        ' Lưu trạng thái CheckBox
        My.Settings.ShowPassword = ChkShowPassword.Checked
        My.Settings.Save()
    End Sub


End Class
