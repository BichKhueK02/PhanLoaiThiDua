<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMain))
        MenuStrip1 = New MenuStrip()
        TrangChu = New ToolStripMenuItem()
        SystemToolStripMenuItem = New ToolStripMenuItem()
        Thidua_phanloai = New ToolStripMenuItem()
        Thidua_tyle = New ToolStripMenuItem()
        ToolStripMenuItem1 = New ToolStripMenuItem()
        Thongke_thiduacanhanthang = New ToolStripMenuItem()
        Thongke_thiduacanhannam = New ToolStripMenuItem()
        Thongke_thiduatapthehangnam = New ToolStripMenuItem()
        Btn_thongkebangkhen = New ToolStripMenuItem()
        DatabaseToolStripMenuItem = New ToolStripMenuItem()
        CSDL_kiemtraketnoiac = New ToolStripMenuItem()
        CSDL_kiemtraketnoiex = New ToolStripMenuItem()
        TruyCấpCSDL1ToolStripMenuItem = New ToolStripMenuItem()
        CSDL_truycap_csdl1 = New ToolStripMenuItem()
        CSDL_truycap_csdl2 = New ToolStripMenuItem()
        CSDL_truycapcsdlexcel = New ToolStripMenuItem()
        CSDL_napdata = New ToolStripMenuItem()
        CSDL_xuatdata = New ToolStripMenuItem()
        Congcu_ = New ToolStripMenuItem()
        Congcu_kiemtracauhinh = New ToolStripMenuItem()
        Congcu_doimatkhau = New ToolStripMenuItem()
        Congcu_saoluuhethong = New ToolStripMenuItem()
        Congcu_khoiphuchethong = New ToolStripMenuItem()
        Congcu_khoiphucquyenadmin = New ToolStripMenuItem()
        Congcu_caidat = New ToolStripMenuItem()
        HỗTrợToolStripMenuItem = New ToolStripMenuItem()
        Trogiup_thongtinveungdung = New ToolStripMenuItem()
        Trogiup_thongtinoffice = New ToolStripMenuItem()
        Trogiup_thongtinnhaphattrien = New ToolStripMenuItem()
        Trogiup_nhatky = New ToolStripMenuItem()
        Trogiup_huongdannapmoicsdl = New ToolStripMenuItem()
        Thoat_he_thong = New ToolStripMenuItem()
        Timer1 = New Timer(components)
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        MenuStrip1.Font = New Font("Segoe UI", 12.096F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MenuStrip1.GripStyle = ToolStripGripStyle.Visible
        MenuStrip1.ImageScalingSize = New Size(21, 21)
        MenuStrip1.Items.AddRange(New ToolStripItem() {TrangChu, SystemToolStripMenuItem, ToolStripMenuItem1, DatabaseToolStripMenuItem, Congcu_, HỗTrợToolStripMenuItem, Thoat_he_thong})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1453, 38)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' TrangChu
        ' 
        TrangChu.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        TrangChu.Image = My.Resources.Resources.nhaphathanh_removebg_preview1
        TrangChu.Name = "TrangChu"
        TrangChu.Size = New Size(151, 34)
        TrangChu.Text = "Trang chủ  "
        ' 
        ' SystemToolStripMenuItem
        ' 
        SystemToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {Thidua_phanloai, Thidua_tyle})
        SystemToolStripMenuItem.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        SystemToolStripMenuItem.Image = My.Resources.Resources.logo_la_co_03_removebg_preview
        SystemToolStripMenuItem.Name = "SystemToolStripMenuItem"
        SystemToolStripMenuItem.Size = New Size(141, 34)
        SystemToolStripMenuItem.Text = "Thi đua    "
        ' 
        ' Thidua_phanloai
        ' 
        Thidua_phanloai.ForeColor = Color.Navy
        Thidua_phanloai.Image = My.Resources.Resources.Logo_Ban_TĐ_KT_TW_removebg_preview1
        Thidua_phanloai.ImageTransparentColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Thidua_phanloai.Name = "Thidua_phanloai"
        Thidua_phanloai.Size = New Size(383, 34)
        Thidua_phanloai.Text = "1. &Phân loại thi đua"
        ' 
        ' Thidua_tyle
        ' 
        Thidua_tyle.ForeColor = Color.Navy
        Thidua_tyle.Image = My.Resources.Resources.LaCo
        Thidua_tyle.ImageTransparentColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Thidua_tyle.Name = "Thidua_tyle"
        Thidua_tyle.Size = New Size(383, 34)
        Thidua_tyle.Text = "2. Tỷ lệ phần trăm từng đơn vị"
        ' 
        ' ToolStripMenuItem1
        ' 
        ToolStripMenuItem1.DropDownItems.AddRange(New ToolStripItem() {Thongke_thiduacanhanthang, Thongke_thiduacanhannam, Thongke_thiduatapthehangnam, Btn_thongkebangkhen})
        ToolStripMenuItem1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        ToolStripMenuItem1.Image = My.Resources.Resources.z6538321939829_df8bbfb8d15f4dce3b04148562a9bad1_removebg_preview
        ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        ToolStripMenuItem1.Size = New Size(146, 34)
        ToolStripMenuItem1.Text = "Thống kê  "
        ' 
        ' Thongke_thiduacanhanthang
        ' 
        Thongke_thiduacanhanthang.Image = My.Resources.Resources.Microsoft_Access_2013_2019_logo3
        Thongke_thiduacanhanthang.Name = "Thongke_thiduacanhanthang"
        Thongke_thiduacanhanthang.Size = New Size(366, 34)
        Thongke_thiduacanhanthang.Text = "1. Thi đua cá nhân tháng"
        ' 
        ' Thongke_thiduacanhannam
        ' 
        Thongke_thiduacanhannam.Image = My.Resources.Resources.check1
        Thongke_thiduacanhannam.Name = "Thongke_thiduacanhannam"
        Thongke_thiduacanhannam.Size = New Size(366, 34)
        Thongke_thiduacanhannam.Text = "2. Thi đua cá nhân năm"
        ' 
        ' Thongke_thiduatapthehangnam
        ' 
        Thongke_thiduatapthehangnam.Image = My.Resources.Resources.z6516082633128_ebbf5bff6b763800d8daf29bc507a32a_removebg_preview1
        Thongke_thiduatapthehangnam.Name = "Thongke_thiduatapthehangnam"
        Thongke_thiduatapthehangnam.Size = New Size(366, 34)
        Thongke_thiduatapthehangnam.Text = "3. Thi đua tập thể hằng năm"
        ' 
        ' Btn_thongkebangkhen
        ' 
        Btn_thongkebangkhen.Image = My.Resources.Resources.correct3
        Btn_thongkebangkhen.Name = "Btn_thongkebangkhen"
        Btn_thongkebangkhen.Size = New Size(366, 34)
        Btn_thongkebangkhen.Text = "4. Hình thức khen thưởng"
        ' 
        ' DatabaseToolStripMenuItem
        ' 
        DatabaseToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {CSDL_kiemtraketnoiac, CSDL_kiemtraketnoiex, TruyCấpCSDL1ToolStripMenuItem, CSDL_truycapcsdlexcel, CSDL_napdata, CSDL_xuatdata})
        DatabaseToolStripMenuItem.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        DatabaseToolStripMenuItem.Image = My.Resources.Resources.z6519281226560_46918a10657f6c8cfc1e4fb6f90d66a0_removebg_preview1
        DatabaseToolStripMenuItem.Name = "DatabaseToolStripMenuItem"
        DatabaseToolStripMenuItem.Size = New Size(183, 34)
        DatabaseToolStripMenuItem.Text = "Cơ sở dữ liệu  "
        ' 
        ' CSDL_kiemtraketnoiac
        ' 
        CSDL_kiemtraketnoiac.ForeColor = Color.Navy
        CSDL_kiemtraketnoiac.Image = My.Resources.Resources.z6519289328679_932f16cc34d8df9584c0652b27e7d5da
        CSDL_kiemtraketnoiac.Name = "CSDL_kiemtraketnoiac"
        CSDL_kiemtraketnoiac.Size = New Size(389, 34)
        CSDL_kiemtraketnoiac.Text = "1. &Kiểm tra kết nối CSDL AC"
        ' 
        ' CSDL_kiemtraketnoiex
        ' 
        CSDL_kiemtraketnoiex.ForeColor = Color.Navy
        CSDL_kiemtraketnoiex.Image = My.Resources.Resources.z6519028082240_754970953bacff9d217c53a1d5ac853e
        CSDL_kiemtraketnoiex.Name = "CSDL_kiemtraketnoiex"
        CSDL_kiemtraketnoiex.Size = New Size(389, 34)
        CSDL_kiemtraketnoiex.Text = "2. &Kiểm tra kết nối với CSDL EX"
        ' 
        ' TruyCấpCSDL1ToolStripMenuItem
        ' 
        TruyCấpCSDL1ToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {CSDL_truycap_csdl1, CSDL_truycap_csdl2})
        TruyCấpCSDL1ToolStripMenuItem.ForeColor = Color.Navy
        TruyCấpCSDL1ToolStripMenuItem.Image = My.Resources.Resources.Microsoft_Access_2013_2019_logo1
        TruyCấpCSDL1ToolStripMenuItem.Name = "TruyCấpCSDL1ToolStripMenuItem"
        TruyCấpCSDL1ToolStripMenuItem.Size = New Size(389, 34)
        TruyCấpCSDL1ToolStripMenuItem.Text = "3. Truy cấp CSDL"
        ' 
        ' CSDL_truycap_csdl1
        ' 
        CSDL_truycap_csdl1.Name = "CSDL_truycap_csdl1"
        CSDL_truycap_csdl1.Size = New Size(169, 34)
        CSDL_truycap_csdl1.Text = "CSDL 1"
        ' 
        ' CSDL_truycap_csdl2
        ' 
        CSDL_truycap_csdl2.Name = "CSDL_truycap_csdl2"
        CSDL_truycap_csdl2.Size = New Size(169, 34)
        CSDL_truycap_csdl2.Text = "CSDL 2"
        ' 
        ' CSDL_truycapcsdlexcel
        ' 
        CSDL_truycapcsdlexcel.ForeColor = Color.Navy
        CSDL_truycapcsdlexcel.Image = My.Resources.Resources.excel
        CSDL_truycapcsdlexcel.Name = "CSDL_truycapcsdlexcel"
        CSDL_truycapcsdlexcel.Size = New Size(389, 34)
        CSDL_truycapcsdlexcel.Text = "4. &Truy cập CSDL 2"
        ' 
        ' CSDL_napdata
        ' 
        CSDL_napdata.ForeColor = Color.Navy
        CSDL_napdata.Image = My.Resources.Resources.excel2
        CSDL_napdata.Name = "CSDL_napdata"
        CSDL_napdata.Size = New Size(389, 34)
        CSDL_napdata.Text = "5. Nạp Data vào CSDL"
        ' 
        ' CSDL_xuatdata
        ' 
        CSDL_xuatdata.ForeColor = Color.Navy
        CSDL_xuatdata.Image = My.Resources.Resources.excel3
        CSDL_xuatdata.Name = "CSDL_xuatdata"
        CSDL_xuatdata.Size = New Size(389, 34)
        CSDL_xuatdata.Text = "6. Xuất Data từ CSDL"
        ' 
        ' Congcu_
        ' 
        Congcu_.DropDownItems.AddRange(New ToolStripItem() {Congcu_kiemtracauhinh, Congcu_doimatkhau, Congcu_saoluuhethong, Congcu_khoiphuchethong, Congcu_khoiphucquyenadmin, Congcu_caidat})
        Congcu_.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Congcu_.Image = My.Resources.Resources.desktop1
        Congcu_.Name = "Congcu_"
        Congcu_.Size = New Size(137, 34)
        Congcu_.Text = "Công cụ  "
        ' 
        ' Congcu_kiemtracauhinh
        ' 
        Congcu_kiemtracauhinh.ForeColor = Color.Navy
        Congcu_kiemtracauhinh.Image = My.Resources.Resources.z6519058990955_3556a22075c0ca2a261db7efdccb8e611
        Congcu_kiemtracauhinh.Name = "Congcu_kiemtracauhinh"
        Congcu_kiemtracauhinh.Size = New Size(345, 34)
        Congcu_kiemtracauhinh.Text = "1. &Kiểm tra cấu hình"
        ' 
        ' Congcu_doimatkhau
        ' 
        Congcu_doimatkhau.ForeColor = Color.Navy
        Congcu_doimatkhau.Image = My.Resources.Resources.z6519072813045_b5d3b5bfe7ae945d7234f07df479db72
        Congcu_doimatkhau.Name = "Congcu_doimatkhau"
        Congcu_doimatkhau.Size = New Size(345, 34)
        Congcu_doimatkhau.Text = "2. Đổi mật khẩu"
        ' 
        ' Congcu_saoluuhethong
        ' 
        Congcu_saoluuhethong.ForeColor = Color.Navy
        Congcu_saoluuhethong.Image = My.Resources.Resources.telegram
        Congcu_saoluuhethong.Name = "Congcu_saoluuhethong"
        Congcu_saoluuhethong.Size = New Size(345, 34)
        Congcu_saoluuhethong.Text = "3. &Sao lưu hệ thống"
        ' 
        ' Congcu_khoiphuchethong
        ' 
        Congcu_khoiphuchethong.ForeColor = Color.Navy
        Congcu_khoiphuchethong.Image = My.Resources.Resources.z6519077433746_463da344cc2c20336ecca504e96ff6d61
        Congcu_khoiphuchethong.Name = "Congcu_khoiphuchethong"
        Congcu_khoiphuchethong.Size = New Size(345, 34)
        Congcu_khoiphuchethong.Text = "4. &Khôi phục hệ thống"
        ' 
        ' Congcu_khoiphucquyenadmin
        ' 
        Congcu_khoiphucquyenadmin.ForeColor = Color.Navy
        Congcu_khoiphucquyenadmin.Image = My.Resources.Resources.KHOI_PHUC
        Congcu_khoiphucquyenadmin.Name = "Congcu_khoiphucquyenadmin"
        Congcu_khoiphucquyenadmin.Size = New Size(345, 34)
        Congcu_khoiphucquyenadmin.Text = "5. &Khôi phục quyền admin"
        ' 
        ' Congcu_caidat
        ' 
        Congcu_caidat.ForeColor = Color.Navy
        Congcu_caidat.Image = My.Resources.Resources.z6519058990955_3556a22075c0ca2a261db7efdccb8e613
        Congcu_caidat.Name = "Congcu_caidat"
        Congcu_caidat.Size = New Size(345, 34)
        Congcu_caidat.Text = "6. Cài đặt"
        ' 
        ' HỗTrợToolStripMenuItem
        ' 
        HỗTrợToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {Trogiup_thongtinveungdung, Trogiup_thongtinoffice, Trogiup_thongtinnhaphattrien, Trogiup_nhatky, Trogiup_huongdannapmoicsdl})
        HỗTrợToolStripMenuItem.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        HỗTrợToolStripMenuItem.Image = My.Resources.Resources.ICON_ADMIN_removebg_preview4
        HỗTrợToolStripMenuItem.Name = "HỗTrợToolStripMenuItem"
        HỗTrợToolStripMenuItem.Size = New Size(136, 34)
        HỗTrợToolStripMenuItem.Text = "Trợ giúp  "
        ' 
        ' Trogiup_thongtinveungdung
        ' 
        Trogiup_thongtinveungdung.ForeColor = Color.Navy
        Trogiup_thongtinveungdung.Image = CType(resources.GetObject("Trogiup_thongtinveungdung.Image"), Image)
        Trogiup_thongtinveungdung.Name = "Trogiup_thongtinveungdung"
        Trogiup_thongtinveungdung.Size = New Size(484, 34)
        Trogiup_thongtinveungdung.Text = "1. &Thông tin về ứng dụng"
        ' 
        ' Trogiup_thongtinoffice
        ' 
        Trogiup_thongtinoffice.ForeColor = Color.Navy
        Trogiup_thongtinoffice.Image = My.Resources.Resources.z6519286281992_d120d73ee921d020fa48b3f81068f3c7
        Trogiup_thongtinoffice.Name = "Trogiup_thongtinoffice"
        Trogiup_thongtinoffice.Size = New Size(484, 34)
        Trogiup_thongtinoffice.Text = "2. &Thông tin về office"
        ' 
        ' Trogiup_thongtinnhaphattrien
        ' 
        Trogiup_thongtinnhaphattrien.ForeColor = Color.Navy
        Trogiup_thongtinnhaphattrien.Image = My.Resources.Resources.profile
        Trogiup_thongtinnhaphattrien.Name = "Trogiup_thongtinnhaphattrien"
        Trogiup_thongtinnhaphattrien.Size = New Size(484, 34)
        Trogiup_thongtinnhaphattrien.Text = "3. Thông tin về nhà phát triển"
        ' 
        ' Trogiup_nhatky
        ' 
        Trogiup_nhatky.ForeColor = Color.Navy
        Trogiup_nhatky.Image = My.Resources.Resources.check__1_2
        Trogiup_nhatky.Name = "Trogiup_nhatky"
        Trogiup_nhatky.Size = New Size(484, 34)
        Trogiup_nhatky.Text = "4. Nhật ký người dùng"
        ' 
        ' Trogiup_huongdannapmoicsdl
        ' 
        Trogiup_huongdannapmoicsdl.ForeColor = Color.Navy
        Trogiup_huongdannapmoicsdl.Image = My.Resources.Resources.word2
        Trogiup_huongdannapmoicsdl.Name = "Trogiup_huongdannapmoicsdl"
        Trogiup_huongdannapmoicsdl.Size = New Size(484, 34)
        Trogiup_huongdannapmoicsdl.Text = "5. Hướng dẫn nạp mới và sửa chửa CSDL"
        ' 
        ' Thoat_he_thong
        ' 
        Thoat_he_thong.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Thoat_he_thong.Image = My.Resources.Resources.z6565592174057_349646106c2757dca415144b116f80a3_removebg_preview
        Thoat_he_thong.Name = "Thoat_he_thong"
        Thoat_he_thong.Size = New Size(178, 34)
        Thoat_he_thong.Text = "Thoát an toàn"
        ' 
        ' Timer1
        ' 
        ' 
        ' FormMain
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1453, 712)
        Controls.Add(MenuStrip1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FormMain"
        Text = "PHẦN MỀM PHÂN LOẠI THI ĐUA VÌ ANTQ"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents SystemToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Thidua_phanloai As ToolStripMenuItem
    Friend WithEvents Thidua_tyle As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents Thongke_thiduacanhanthang As ToolStripMenuItem
    Friend WithEvents Thongke_thiduacanhannam As ToolStripMenuItem
    Friend WithEvents Thongke_thiduatapthehangnam As ToolStripMenuItem
    Friend WithEvents DatabaseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CSDL_kiemtraketnoiac As ToolStripMenuItem
    Friend WithEvents CSDL_kiemtraketnoiex As ToolStripMenuItem
    Friend WithEvents TruyCấpCSDL1ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CSDL_truycap_csdl1 As ToolStripMenuItem
    Friend WithEvents CSDL_truycap_csdl2 As ToolStripMenuItem
    Friend WithEvents CSDL_truycapcsdlexcel As ToolStripMenuItem
    Friend WithEvents CSDL_napdata As ToolStripMenuItem
    Friend WithEvents CSDL_xuatdata As ToolStripMenuItem
    Friend WithEvents Congcu_ As ToolStripMenuItem
    Friend WithEvents Congcu_kiemtracauhinh As ToolStripMenuItem
    Friend WithEvents Congcu_doimatkhau As ToolStripMenuItem
    Friend WithEvents Congcu_saoluuhethong As ToolStripMenuItem
    Friend WithEvents Congcu_khoiphuchethong As ToolStripMenuItem
    Friend WithEvents Congcu_khoiphucquyenadmin As ToolStripMenuItem
    Friend WithEvents Congcu_caidat As ToolStripMenuItem
    Friend WithEvents HỗTrợToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Trogiup_thongtinveungdung As ToolStripMenuItem
    Friend WithEvents Trogiup_thongtinoffice As ToolStripMenuItem
    Friend WithEvents Trogiup_thongtinnhaphattrien As ToolStripMenuItem
    Friend WithEvents Trogiup_nhatky As ToolStripMenuItem
    Friend WithEvents Trogiup_huongdannapmoicsdl As ToolStripMenuItem
    Friend WithEvents Thoat_he_thong As ToolStripMenuItem
    Friend WithEvents TrangChu As ToolStripMenuItem
    Friend WithEvents Btn_thongkebangkhen As ToolStripMenuItem
    Friend WithEvents Timer1 As Timer
End Class
