Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form15
    Private Shared ReadOnly Goiycomtextphanloai As String() = {"Loại 1", "Loại 2", "Loại 3", "Loại 4"}
    Private Sub Form15_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Không cho phóng to, cố định kích thước, canh giữa thủ công
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        ' Gợi ý cho ComboBox phân loại
        With Com_textphanloai.Items
            .Clear()
            .AddRange(Goiycomtextphanloai)
        End With
        ' Không cho sửa 3 TextBox loại
        Text_textloai1.ReadOnly = True
        Text_textloai2.ReadOnly = True
        Text_textloai3.ReadOnly = True
        ' Chọn mục gợi ý mặc định nếu có ít nhất 2 mục
        If Com_textphanloai.Items.Count > 1 Then
            Com_textphanloai.SelectedIndex = 1
        End If
        CapNhatGiaTri()
        ''hàm cập nhật font chữ, màu nền, màu chữ cho listbox2
        HamCapNhatFontListBox()
        HamCapNhatMauNenListBox()
        HamCapNhatMauChuListBox()
        ' Nhắc người dùng nếu chưa nhập tổng quân số
        If String.IsNullOrEmpty(Text_texttongquanso.Text) Then
            With ListBox2.Items
                .Add("⚠️ Đồng chí hãy nhập Tổng quân số!")
                .Add("Để thực hiện phép tính số lượng để đạt tỷ lệ %")
            End With
        End If
        ' Đặt focus và gán phím Enter cho nút tính
        Text_texttongquanso.Focus()
        Me.AcceptButton = Btn_texttinh
    End Sub
    Public Sub HamCapNhatFontListBox()
        With ListBox2
            If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
                .Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            Else
                .Font = New Font("Arial", 12)
            End If
            .BorderStyle = BorderStyle.None
            .ItemHeight = 22
        End With
    End Sub

    Public Sub HamCapNhatMauNenListBox()
        Dim mauList = New Dictionary(Of String, Color) From {
        {"Màu trắng", Color.White},
        {"Màu đen", Color.Black},
        {"Màu xám", Color.Silver}
    }

        Dim mauChon = My.Settings.ComMauNenListbox
        Dim mau As Color
        If mauList.TryGetValue(mauChon, mau) Then
            ListBox2.BackColor = mau
        Else
            ListBox2.BackColor = SystemColors.Window
        End If
    End Sub

    Public Sub HamCapNhatMauChuListBox()
        Select Case My.Settings.ComMauChuListbox
            Case "Màu xanh"
                ListBox2.ForeColor = Color.Green
            Case "Màu xanh đậm"
                ListBox2.ForeColor = Color.Blue
            Case "Màu đỏ"
                ListBox2.ForeColor = Color.Red
            Case "Màu đen"
                ' Nếu nền cũng là màu đen thì đổi chữ thành trắng
                If My.Settings.ComMauNenListbox = "Màu đen" Then
                    ListBox2.ForeColor = Color.White
                Else
                    ListBox2.ForeColor = Color.Black
                End If
            Case Else
                ListBox2.ForeColor = SystemColors.WindowText
        End Select
    End Sub
    Private Sub Com_textphanloai_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_textphanloai.SelectedIndexChanged
        CapNhatGiaTri()
    End Sub
    ' Hàm cập nhật giá trị cho TextBox
    Private Sub CapNhatGiaTri()
        Dim textloai1 As Double = 0
        Dim textloai2 As Double = 0
        Dim textloai3 As Double = 0

        Select Case Com_textphanloai.Text
            Case "Loại 1"
                textloai1 = 20 : textloai2 = 80 : textloai3 = 20
            Case "Loại 2"
                textloai1 = 18 : textloai2 = 75 : textloai3 = 25
            Case "Loại 3"
                textloai1 = 16 : textloai2 = 70 : textloai3 = 30
            Case "Loại 4"
                textloai1 = 16 : textloai2 = 70 : textloai3 = 30
        End Select
        Text_textloai1.Text = textloai1.ToString()
        Text_textloai2.Text = textloai2.ToString()
        Text_textloai3.Text = textloai3.ToString()
    End Sub
    Private Sub TinhPhanTramVaHienThi()
        ListBox2.Items.Clear()
        If Text_texttongquanso.Text = "" Or Not IsNumeric(Text_texttongquanso.Text) Or Val(Text_texttongquanso.Text) <= 0 Then
            Beep() ' Cảnh báo âm thanh
            ListBox2.Items.Add("⚠️ Đồng chí hãy nhập Tổng quân số vào để thực hiện phép tính!")
            Exit Sub
        End If
        Dim tongQuanso As Double = Val(Text_texttongquanso.Text)
        Dim tl1 As Double = Val(Text_textloai1.Text) / 100
        Dim tl2 As Double = Val(Text_textloai2.Text) / 100
        Dim tl3 As Double = Val(Text_textloai3.Text) / 100
        Dim loai2 As Double = tongQuanso * tl2
        Dim loai1 As Double = loai2 * tl1
        Dim loai3 As Double = tongQuanso - loai2
        loai1 = Math.Round(loai1) 'LÀM TRÒN
        loai2 = Math.Round(loai2)
        loai3 = Math.Round(loai3)

        With ListBox2.Items
            .Add("KẾT QUẢ")
            .Add("1. Thống kê chung")
            .Add("          Loại 1: " & Text_textloai1.Text & "% đạt " & loai1 & " đồng chí = " & loai1 & "/" & loai2 & "   {Loại 1/Loại 2} ")
            .Add("          Loại 2: " & Text_textloai2.Text & "% đạt " & loai2 & " đồng chí = " & loai2 & "/" & tongQuanso & " {Loại 2/Tổng quân số} ")
            .Add("          Loại 3: " & Text_textloai3.Text & "% đạt " & loai3 & " đồng chí = " & loai3 & "/" & tongQuanso & " {Loại 3/Tổng quân số} ")
        End With

        Dim tyLeLoai3TrongTong As Double = Math.Round((loai3 * 100) / tongQuanso, 2)
        Dim tyLeLoai2TrongTong As Double = 100 - tyLeLoai3TrongTong
        Dim tyLeLoai1TrongLoai2 As Double = If(loai2 = 0, 0, Math.Round((loai1 * 100) / loai2, 2))
        With ListBox2.Items
            .Add("2. Tập thể đạt: " & Com_textphanloai.Text & " thì chỉ tiêu cá nhân đạt")
            .Add("          Loại 1: " & loai1 & " đồng chí = " & tyLeLoai1TrongLoai2 & "%")
            .Add("          Loại 2: " & (loai2 - loai1) & " đồng chí = " & tyLeLoai2TrongTong & "%")
            .Add("          Loại 3: " & loai3 & " đồng chí = " & tyLeLoai3TrongTong & "%")
            .Add("3. Kết quả hiện lên báo cáo")
            .Add("          + Loại 1: " & loai1 & "/" & loai2 & " = " & tyLeLoai1TrongLoai2 & "%")
            .Add("          + Loại 2: " & loai2 & "/" & tongQuanso & " = " & tyLeLoai2TrongTong & "%")
            .Add("          + Loại 3: " & loai3 & "/" & tongQuanso & " = " & tyLeLoai3TrongTong & "%")
        End With
    End Sub
    Private Sub Btn_texttinh_Click_1(sender As Object, e As EventArgs) Handles Btn_texttinh.Click
        ' Đổi giao diện nút khi bắt đầu xử lý
        With Btn_texttinh
            .Text = "Đang xử lý..."
            .BackColor = Color.LightGreen
            .Enabled = False
            .Refresh() ' Cập nhật ngay giao diện
        End With
        ' Kiểm tra dữ liệu đầu vào
        If Text_texttongquanso.Text = "" Or Not IsNumeric(Text_texttongquanso.Text) Or Val(Text_texttongquanso.Text) <= 0 Then
            ListBox2.Items.Clear()
            ListBox2.Items.Add("⚠️ Bạn hãy nhập Tổng quân số hợp lệ để thực hiện phép tính!")
            ' Trả lại trạng thái ban đầu của nút
            With Btn_texttinh
                .Text = "Tính"
                .BackColor = SystemColors.Control
                .Enabled = True
            End With
            Exit Sub
        End If
        ' Gọi xử lý chính
        TinhPhanTramVaHienThi()
        Console.Beep(1122, 220)
        GhiNhatKy("Tinh ty le % cua tung don vi")

        ' Trả lại trạng thái ban đầu của nút
        With Btn_texttinh
            .Text = "Tính"
            .BackColor = SystemColors.Control
            .Enabled = True
        End With
    End Sub



    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Form6.Show()
    End Sub
End Class