Imports System.IO
Imports System.Data.OleDb

Public Class Form1
    Private WithEvents ErrorTimer As New Timer()
    Private Const PlaceholderUsername As String = "Admin"
    Private Const PlaceholderPassword As String = "0000"
    Private soLanSai As Integer = 0 ' Đếm số lần nhập sai
    Private csdlaccessphu As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csdl_system_2", "csdlaccessphu.accdb")
    Private TenNguoiDungDangNhap As String = ""
    Private originalColors As New Dictionary(Of Control, Color)
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label4.Text = ("PHÂN LOẠI THI ĐUA VÌ 'ANTQ' " & Now.Year.ToString()).ToUpper()
        ' Kiểm tra và khởi động CSDL
        KiemTraVaKhoiDongCSDL()
        CauHinhGiaoDien()
        SetPlaceholder(TxtUsername, PlaceholderUsername)
        SetPlaceholder(TxtPassword, PlaceholderPassword)
        ErrorTimer.Interval = 400
        ErrorTimer.Enabled = False
        TxtPassword.UseSystemPasswordChar = Not ChkShowPassword.Checked
        Me.AcceptButton = BtnLogin
        ' TxtPassword.Focus()
        ' Cấu hình form
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterScreen
        ' Khởi tạo TableLayoutPanel và các TextBox
        KhoiTaoTableLayout()
        For Each ctrl As Control In {TxtUsername, TxtPassword}
            originalColors(ctrl) = ctrl.BackColor
            AddHandler ctrl.MouseEnter, AddressOf TextBox_MouseEnter
            AddHandler ctrl.MouseLeave, AddressOf TextBox_MouseLeave
        Next
    End Sub
    Private Sub TextBox_MouseEnter(sender As Object, e As EventArgs)
        Dim tb As TextBox = DirectCast(sender, TextBox)
        tb.BackColor = Color.FromArgb(150, 255, 150)  ' Xanh lá cây nhạt
    End Sub
    Private Sub TextBox_MouseLeave(sender As Object, e As EventArgs)
        Dim tb As TextBox = DirectCast(sender, TextBox)
        If originalColors.ContainsKey(tb) Then
            tb.BackColor = originalColors(tb)
        End If
    End Sub
    ' Hàm tạo gạch chân cho TextBox
    Private Sub TaoGachChan(txt As TextBox)
        ' Kiểm tra xem đã có gạch chân dưới TextBox này chưa
        For Each ctrl As Control In txt.Parent.Controls
            If TypeOf ctrl Is Panel Then
                ' Nếu có rồi, xóa đi để tạo lại
                txt.Parent.Controls.Remove(ctrl)
                Exit For
            End If
        Next
        ' Tạo Panel làm gạch chân
        Dim underline As New Panel With {
        .Height = 2, ' Chiều cao của gạch chân
        .Width = txt.Width, ' Chiều rộng của gạch chân
        .BackColor = Color.Black, ' Màu gạch chân
        .Left = txt.Left, ' Vị trí gạch chân tương ứng với TextBox
        .Top = txt.Bottom ' Vị trí gạch chân dưới TextBox
    }
        ' Thêm gạch chân vào container chứa TextBox
        txt.Parent.Controls.Add(underline)
        underline.BringToFront() ' Đảm bảo gạch chân luôn nằm phía trên TextBox
    End Sub

    ' Hàm ẩn nền TextBox
    Private Sub AnNenTextBox(txt As TextBox)
        txt.BackColor = Color.White ' Đặt màu nền trắng
        txt.BorderStyle = BorderStyle.None ' Loại bỏ viền của TextBox
    End Sub
    ' Tạo TextBox trong TableLayoutPanel
    Private Sub KhoiTaoTableLayout()
        ' Tạo và cấu hình TableLayoutPanel
        Dim table As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 1,
        .RowCount = 2,
        .Padding = New Padding(10)
    }

        ' Tạo TextBox cho Username
        Dim txtUsername As New TextBox With {
        .PlaceholderText = "Username",
        .Anchor = AnchorStyles.Left Or AnchorStyles.Right,
        .Height = 30
    }

        ' Tạo TextBox cho Password
        Dim txtPassword As New TextBox With {
        .PlaceholderText = "Password",
        .Anchor = AnchorStyles.Left Or AnchorStyles.Right,
        .Height = 30
    }

        ' Thêm các TextBox vào TableLayoutPanel
        table.Controls.Add(txtUsername, 0, 0)
        table.Controls.Add(txtPassword, 0, 1)

        ' Thêm TableLayoutPanel vào Form
        Me.Controls.Add(table)
    End Sub

    Private Sub CauHinhGiaoDien()
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2, (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
    End Sub
    Private Sub SetPlaceholder(txtBox As TextBox, placeholder As String)
        If String.IsNullOrWhiteSpace(txtBox.Text) Then
            txtBox.Text = placeholder
            txtBox.ForeColor = Color.Gray
            If txtBox Is TxtPassword Then txtBox.UseSystemPasswordChar = False
        End If
    End Sub
    Private Sub TxtBox_Enter(sender As Object, e As EventArgs) Handles TxtUsername.Enter, TxtPassword.Enter, TxtUsername.Enter, TxtPassword.Enter
        Dim txtBox = CType(sender, TextBox)
        If txtBox.Text = PlaceholderUsername OrElse txtBox.Text = PlaceholderPassword Then
            txtBox.Text = String.Empty
            txtBox.ForeColor = Color.Black
            If txtBox Is TxtPassword Then txtBox.UseSystemPasswordChar = True
        End If
    End Sub
    Private Sub TxtBox_Leave(sender As Object, e As EventArgs) Handles TxtUsername.Leave, TxtPassword.Leave, TxtUsername.Leave, TxtPassword.Leave
        Dim txtBox = CType(sender, TextBox)
        SetPlaceholder(txtBox, If(txtBox Is TxtUsername, PlaceholderUsername, PlaceholderPassword))
    End Sub
    Private Sub TxtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtPassword.KeyPress, TxtPassword.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            BtnLogin_Click(sender, e)
        End If
    End Sub

    Private Sub ErrorTimer_Tick(sender As Object, e As EventArgs) Handles ErrorTimer.Tick
        LblError.Text = ""
        ErrorTimer.Stop()
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        GhiNhatKy("Thoat he thong")
        Application.Exit()
    End Sub
    Private Sub ChkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles ChkShowPassword.CheckedChanged
        TxtPassword.UseSystemPasswordChar = Not ChkShowPassword.Checked
        ' Lưu trạng thái CheckBox
        My.Settings.ShowPassword = ChkShowPassword.Checked
        My.Settings.Save()
    End Sub

    Private Sub KiemTraVaPhucHoiCSDL()
        Dim appDir As String = Application.StartupPath
        Dim folder1 As String = Path.Combine(appDir, "csdl_system_1")
        Dim folder2 As String = Path.Combine(appDir, "csdl_system_2")
        Dim folderNguon As String = Path.Combine(appDir, "System.Data.Microsoft")
        Dim folderBackup As String = Path.Combine(appDir, "csdlbackup")

        Dim fileList As New Dictionary(Of String, String) From {
        {"csdlaccesschinh.accdb", "csdlacc1.dll"},
        {"csdlaccessphu.accdb", "csdlacc2.dll"},
        {"csdl_excel.xlsx", "csdl_exc.dll"}
    }
        Dim fileListBackup As New Dictionary(Of String, String) From {
        {"csdlaccesschinh.accdb", "csdlacc1.mdf"},
        {"csdlaccessphu.accdb", "csdlacc2.mdf"},
        {"csdl_excel.xlsx", "csdl_exc.mdf"}
    }

        Try
            ' Tạo thư mục nếu chưa có
            If Not Directory.Exists(folder1) Then Directory.CreateDirectory(folder1)
            If Not Directory.Exists(folder2) Then Directory.CreateDirectory(folder2)

            Dim thieuTep As Boolean = False

            ' Kiểm tra có thiếu file trong csdl_system_1 không
            For Each tenFileGoc In fileList.Keys
                Dim duongDan As String = Path.Combine(folder1, tenFileGoc)
                If Not File.Exists(duongDan) Then
                    thieuTep = True
                    Exit For
                End If
            Next

            If thieuTep Then
                ' Ưu tiên phục hồi từ csdlbackup nếu có
                If Directory.Exists(folderBackup) Then
                    Dim daKhoiPhuc As Boolean = True
                    For Each tenFileGoc In fileListBackup.Keys
                        Dim fileBackup As String = Path.Combine(folderBackup, fileListBackup(tenFileGoc))
                        Dim fileDich As String = Path.Combine(folder1, tenFileGoc)
                        If File.Exists(fileBackup) Then
                            File.Copy(fileBackup, fileDich, True)
                        Else
                            daKhoiPhuc = False
                        End If
                    Next
                    If daKhoiPhuc Then Exit Sub
                End If

                ' Nếu không có csdlbackup hoặc thiếu file thì phục hồi từ csdl_system_2
                Dim daKhoiPhuc2 As Boolean = True
                For Each tenFileGoc In fileList.Keys
                    Dim fileBackup As String = Path.Combine(folder2, tenFileGoc)
                    Dim fileDich As String = Path.Combine(folder1, tenFileGoc)
                    If File.Exists(fileBackup) Then
                        File.Copy(fileBackup, fileDich, True)
                    Else
                        daKhoiPhuc2 = False
                    End If
                Next
                ' Nếu csdl_system_2 cũng thiếu file → phục hồi từ System.Data.Microsoft
                If Not daKhoiPhuc2 Then
                    Dim matkhauTam As String = InputBox("Mật khẩu xác nhận truy cập tài khoản gốc:", "Xác nhận", "")
                    If String.IsNullOrWhiteSpace(matkhauTam) OrElse matkhauTam <> "DOI_MAT_KHAU_GOC" Then 'Bản công khai: mật khẩu thật đã được thay, hãy đặt mật khẩu riêng
                        If Not String.IsNullOrWhiteSpace(matkhauTam) Then
                            MsgBox("Sai mã xác nhận. Ứng dụng sẽ thoát.", MsgBoxStyle.Critical)
                        End If
                        Application.Exit()
                        Exit Sub
                    End If

                    If Not Directory.Exists(folderNguon) Then
                        MsgBox("Không tìm thấy thư mục 'System.Data.Microsoft'.", MsgBoxStyle.Critical)
                        Exit Sub
                    End If
                    For Each tenFileGoc In fileList.Keys
                        Dim fileNguon As String = Path.Combine(folderNguon, fileList(tenFileGoc))
                        Dim fileDich As String = Path.Combine(folder1, tenFileGoc)
                        Dim fileSaoLuu As String = Path.Combine(folder2, tenFileGoc)
                        If File.Exists(fileNguon) Then
                            File.Copy(fileNguon, fileDich, True)
                            File.Copy(fileNguon, fileSaoLuu, True)
                        Else
                            'MsgBox("Thiếu tệp nguồn: " & fileNguon, MsgBoxStyle.Critical)
                            LblError.Text = "Thiếu tệp nguồn: " & fileNguon
                        End If
                    Next
                End If
            End If
        Catch ex As Exception
            MsgBox("Lỗi khôi phục CSDL: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click
        Dim tenNhap = TxtUsername.Text.Trim
        Dim matKhau = TxtPassword.Text.Trim
        Dim daThuPhucHoi As Boolean = False
        Dim retryCount As Integer = 0

DangNhapLai:
        Try
            ' Kiểm tra nhanh nếu đã có đủ thư mục và file thì bỏ qua phục hồi
            Dim thuMucGoc As String = Application.StartupPath
            Dim folder1 As String = Path.Combine(thuMucGoc, "csdl_system_1")
            Dim folder2 As String = Path.Combine(thuMucGoc, "csdl_system_2")
            'Dim folderBackup As String = Path.Combine(thuMucGoc, "csdlbackup")
            Dim fileCheck1 = Path.Combine(folder1, "csdlaccesschinh.accdb")
            Dim fileCheck2 = Path.Combine(folder1, "csdlaccessphu.accdb")
            Dim fileCheck3 = Path.Combine(folder1, "csdl_excel.xlsx")

            ' Nếu thiếu thư mục hoặc file thì phục hồi CSDL
            If Not (Directory.Exists(folder1) AndAlso Directory.Exists(folder2) AndAlso
                    File.Exists(fileCheck1) AndAlso File.Exists(fileCheck2) AndAlso File.Exists(fileCheck3)) Then

                KiemTraVaPhucHoiCSDL()
            End If

            ' Kết nối đến CSDL
            Dim csdlaccessphu As String = Path.Combine(Application.StartupPath, "csdl_system_1\csdlaccessphu.accdb")
            If Not File.Exists(csdlaccessphu) Then
                Throw New Exception("Không tìm thấy file CSDL 'csdlaccessphu.accdb'")
            End If
            Dim ketNoi As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & csdlaccessphu)
            ketNoi.Open()
            'Dim lenh As New OleDbCommand("SELECT * FROM ADMIN WHERE STT IN (1,2)", ketNoi)
            Dim lenh As New OleDbCommand("SELECT * FROM ADMIN", ketNoi)

            Dim doc = lenh.ExecuteReader()
            Dim hopLe As Boolean = False
            Dim sttTaiKhoan As Integer = 0
            While doc.Read()
                Dim tenTrongCSDL = doc("TENTAIKHOAN").ToString.Trim()
                Dim mkTrongCSDL = doc("MATKHAU").ToString.Trim()
                Dim stt As Integer = CInt(doc("STT"))
                If tenNhap = tenTrongCSDL AndAlso matKhau = mkTrongCSDL Then
                    hopLe = True
                    sttTaiKhoan = stt
                    Exit While
                End If
            End While
            doc.Close()
            ketNoi.Close()

            If hopLe Then
                LblError.Text = ""
                ErrorTimer.Stop()
                soLanSai = 0
                GhiNhatKy("Đăng nhập phần mềm thành công")
                modulecsdl.KiemTraVaPhucHoiTephoTro()
                For Each frm As Form In Application.OpenForms
                    If TypeOf frm Is Form8 Then
                        frm.Close()
                        Exit For  ' Đóng 1 form đủ rồi, thoát vòng lặp
                    End If
                Next
                Hide()
                Dim frmTrangChua As New FormMain
                frmTrangChua.Show()
            Else
                soLanSai += 1
                If soLanSai >= 3 Then
                    LblError.Text = "Đồng chí thật nguy hiểm!"
                    Application.Exit()
                Else
                    LblError.Text = "Tên đăng nhập hoặc mật khẩu không đúng"
                    ErrorTimer.Stop()
                    ErrorTimer.Start()
                    TxtUsername.Text = ""
                    TxtPassword.Text = ""
                    TxtUsername.Focus()
                End If
            End If
        Catch ex As Exception
            GhiNhatKy("Lỗi đăng nhập: " & ex.Message)
            If Not daThuPhucHoi Then
                daThuPhucHoi = True
                ' Gọi lại chính nó sau khi phục hồi
                retryCount += 1
                If retryCount < 2 Then
                    GoTo DangNhapLai
                Else
                    MsgBox("Không thể phục hồi cơ sở dữ liệu. Liên hệ quản trị viên.", MsgBoxStyle.Critical)
                End If
            End If
        End Try
    End Sub

    Private Sub PictureBox1_DoubleClick(sender As Object, e As EventArgs) Handles PictureBox1.DoubleClick
        Try
            Dim frm As Form8 = Nothing

            ' Kiểm tra xem Form8 đã mở chưa
            For Each f As Form In Application.OpenForms
                If TypeOf f Is Form8 AndAlso Not f.IsDisposed Then
                    frm = CType(f, Form8)
                    Exit For
                End If
            Next

            If frm IsNot Nothing Then
                ' Nếu đã mở, đưa lên trước và active
                frm.BringToFront()
                frm.Activate()
            Else
                ' Nếu chưa mở thì tạo mới và show
                frm = New Form8()
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.Show()
            End If

        Catch ex As Exception
            MessageBox.Show("Lỗi khi mở form: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class
