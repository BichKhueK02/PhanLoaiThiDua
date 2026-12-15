Imports System.Net.NetworkInformation
Imports System.Text

Public Class Form13
    Private Sub Form13_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                            (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        Me.AcceptButton = Btn_DongFormCaiDat
        Me.DoubleBuffered = True ' Giúp giao diện mượt hơn

        Text_duongdanexe.Text = Application.ExecutablePath
        Text_duongdanexe.ReadOnly = True

        ' Gán trạng thái mặc định ban đầu
        Com_trangthai.Text = If(My.Settings.TrangThaiBeep <> "", My.Settings.TrangThaiBeep, "Off")

        ' Trì hoãn phần còn lại để form hiển thị mượt
        Me.BeginInvoke(Sub()
                           TaiThongSoCaiDat()
                       End Sub)
    End Sub
    Private Sub TaiThongSoCaiDat()
        Try
            ' Gọi cập nhật trạng thái beep (nếu có logic nặng, nên đưa vào Task.Run)
            CapNhatTrangThaiBeep()

            ' Load danh sách font – thao tác nặng nên dùng BeginUpdate
            Com_sysfont.BeginUpdate()
            Com_sysfont.Items.Clear()
            For Each f As FontFamily In FontFamily.Families
                Com_sysfont.Items.Add(f.Name)
            Next
            Com_sysfont.EndUpdate()

            ' Load kích cỡ font
            Com_syszide.Items.Clear()
            For i As Integer = 8 To 30
                Com_syszide.Items.Add(i)
            Next

            ' Gán lại font đã lưu (nếu có)
            If Not String.IsNullOrWhiteSpace(My.Settings.SysFontName) Then
                Com_sysfont.Text = My.Settings.SysFontName
            Else
                Com_sysfont.SelectedIndex = 0
            End If

            If My.Settings.SysFontSize > 0 Then
                Com_syszide.Text = My.Settings.SysFontSize.ToString()
            Else
                Com_syszide.Text = "12"
            End If

            ' Gán đơn vị ban hành
            Dim savedDonVi As String = My.Settings.DonViBanHanh
            If Not String.IsNullOrEmpty(savedDonVi) Then
                Dim index As Integer = Com_donvibanhanh.FindStringExact(savedDonVi)
                If index >= 0 Then
                    Com_donvibanhanh.SelectedIndex = index
                End If
            End If

            ' Đơn vị trực thuộc
            Text_donvitructhuoc.Text = My.Settings.DonViTrucThuoc

            ' Màu nền, màu chữ cho listbox
            Com_mauNen.Text = My.Settings.ComMauChuListbox
            ComMauNenListbox.Text = My.Settings.ComMauNenListbox

            ' Trạng thái checkbox lưu CSDL
            Chex_AutoSaveCSDL.Checked = My.Settings.Chex_AutoSaveCSDL

        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải cấu hình: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Com_sysfont_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_sysfont.SelectedIndexChanged
        My.Settings.SysFontName = Com_sysfont.Text
        My.Settings.Save()
    End Sub

    Private Sub Com_syszide_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_syszide.SelectedIndexChanged
        My.Settings.SysFontSize = Val(Com_syszide.Text)
        My.Settings.Save()
    End Sub
    Private Sub Com_trangthai_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_trangthai.SelectedIndexChanged
        My.Settings.TrangThaiBeep = Com_trangthai.Text.Trim
        My.Settings.Save()
        CapNhatTrangThaiBeep()
    End Sub
    Private Sub Btn_Capnhatbch_Click(sender As Object, e As EventArgs) Handles Btn_Capnhatbch.Click
        Dim f20 As New Form20
        f20.Show() '
    End Sub
    Private Function GetNetworkInfo() As String
        Dim sb As New StringBuilder()

        If Not NetworkInterface.GetIsNetworkAvailable() Then
            Return "Không có kết nối mạng."
        End If
        Dim interfaces As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
        Dim foundActive As Boolean = False

        For Each netInterface As NetworkInterface In interfaces
            If netInterface.OperationalStatus = OperationalStatus.Up Then
                foundActive = True
                Dim isWiFi As Boolean = (netInterface.NetworkInterfaceType = NetworkInterfaceType.Wireless80211)
                Dim isEthernet As Boolean = (netInterface.NetworkInterfaceType = NetworkInterfaceType.Ethernet)

                If isWiFi Then sb.AppendLine("→ Thông tin Card Wi-Fi")
                sb.AppendLine("Tên kết nối: " & netInterface.Name)
                sb.AppendLine("Mô tả: " & netInterface.Description)
                sb.AppendLine("Loại kết nối: " & netInterface.NetworkInterfaceType.ToString())
                sb.AppendLine("Tốc độ: " & (netInterface.Speed \ 1000000).ToString() & " Mbps")
                sb.AppendLine("Trạng thái: Kết nối")
                sb.AppendLine("Địa chỉ MAC của thiết bị: " & netInterface.GetPhysicalAddress().ToString())

                Try
                    Dim ipProperties As IPInterfaceProperties = netInterface.GetIPProperties()
                    ' Địa chỉ IP
                    For Each addr As UnicastIPAddressInformation In ipProperties.UnicastAddresses
                        If addr.Address.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
                            sb.AppendLine("Địa chỉ IP: " & addr.Address.ToString())
                        End If
                    Next

                    ' Gateway
                    For Each gateway As GatewayIPAddressInformation In ipProperties.GatewayAddresses
                        If gateway.Address.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
                            sb.AppendLine("Gateway: " & gateway.Address.ToString())
                        End If
                    Next

                    ' DNS
                    If ipProperties.DnsAddresses.Count > 0 Then
                        sb.AppendLine("DNS:")
                        For Each dns In ipProperties.DnsAddresses
                            If dns.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
                                sb.AppendLine(" - " & dns.ToString())
                            End If
                        Next
                    End If

                Catch ex As Exception
                    sb.AppendLine("Không thể lấy IP/Gateway/DNS: " & ex.Message)
                End Try

                If isWiFi Then
                    sb.AppendLine("*Bạn đang dùng kết nối Wi-Fi (có thể gửi tệp qua Internet)")
                ElseIf isEthernet Then
                    sb.AppendLine("*Bạn đang dùng kết nối có dây (có thể gửi tệp qua Internet)")
                End If

                sb.AppendLine("----------------------------------")
            End If
        Next
        If Not foundActive Then
            sb.AppendLine("Không có kết nối mạng đang hoạt động.")
            sb.AppendLine("*Bạn không thể gửi tệp qua Internet")
            sb.AppendLine("Mèo cam")
        End If
        Return sb.ToString()
    End Function
    Private Async Sub Btn_kiemtraNET_Click(sender As Object, e As EventArgs) Handles Btn_kiemtraNET.Click
        ' Lưu lại trạng thái ban đầu
        Dim originalText = Btn_kiemtraNET.Text
        Dim originalColor = Btn_kiemtraNET.BackColor
        ' Hiển thị trạng thái xử lý
        With Btn_kiemtraNET
            .Text = "Đang xử lý..."
            .BackColor = Color.Orange
            .Enabled = False
        End With
        ' Chạy GetNetworkInfo trong nền (nếu có thể)
        Dim networkInfo As String = Await Task.Run(Function() GetNetworkInfo())
        MessageBox.Show(networkInfo, "Thông tin kết nối mạng", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ' Khôi phục lại trạng thái ban đầu
        With Btn_kiemtraNET
            .Text = originalText
            .BackColor = originalColor
            .Enabled = True
        End With
    End Sub
    Private Sub Com_donvibanhanh_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_donvibanhanh.SelectedIndexChanged
        ' Lưu giá trị đã chọn vào My.Settings
        My.Settings.DonViBanHanh = Com_donvibanhanh.SelectedItem.ToString()
        My.Settings.Save()   ' Lưu lại thiết lập
    End Sub
    Private Sub Text_donvitructhuoc_TextChanged(sender As Object, e As EventArgs) Handles Text_donvitructhuoc.TextChanged
        My.Settings.DonViTrucThuoc = Text_donvitructhuoc.Text
        My.Settings.Save()
    End Sub
    Private Sub Com_mauNen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_mauNen.SelectedIndexChanged
        My.Settings.ComMauChuListbox = Com_mauNen.Text
        My.Settings.Save()
    End Sub

    Private Sub ComMauNenListbox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComMauNenListbox.SelectedIndexChanged
        My.Settings.ComMauNenListbox = ComMauNenListbox.Text
        My.Settings.Save()
    End Sub

    Private Sub Chex_AutoSaveCSDL_CheckedChanged(sender As Object, e As EventArgs) Handles Chex_AutoSaveCSDL.CheckedChanged
        My.Settings.Chex_AutoSaveCSDL = Chex_AutoSaveCSDL.Checked
        My.Settings.Save()
    End Sub

    Private Sub Form13_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            ' Tìm form TrangChu đang mở
            For Each frm As Form In Application.OpenForms
                If TypeOf frm Is TrangChu Then
                    Dim frmTrangChu As TrangChu = CType(frm, TrangChu)
                    With frmTrangChu
                        .HamCapNhatMauChuListBox()
                        .HamCapNhatMauNenListBox()
                        .HamCapNhatFontListBox()
                        .CapNhatListBox2()
                    End With
                    Exit For
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật Trang chủ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_DongFormCaiDat_Click(sender As Object, e As EventArgs) Handles Btn_DongFormCaiDat.Click
        ' Đóng Form hiện tại
        Try
            ' Tìm form TrangChu đang mở
            For Each frm As Form In Application.OpenForms
                If TypeOf frm Is TrangChu Then
                    Dim frmTrangChu As TrangChu = CType(frm, TrangChu)
                    With frmTrangChu
                        .HamCapNhatMauChuListBox()
                        .HamCapNhatMauNenListBox()
                        .HamCapNhatFontListBox()
                        .CapNhatListBox2()
                    End With
                    Exit For
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật Trang chủ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.Close()
    End Sub
End Class
