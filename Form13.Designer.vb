<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form13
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form13))
        Com_trangthai = New ComboBox()
        Label1 = New Label()
        Label2 = New Label()
        Com_sysfont = New ComboBox()
        Com_syszide = New ComboBox()
        Label3 = New Label()
        Btn_Capnhatbch = New Button()
        Label4 = New Label()
        Btn_kiemtraNET = New Button()
        Label6 = New Label()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel9 = New TableLayoutPanel()
        Label12 = New Label()
        Btn_DongFormCaiDat = New Button()
        TableLayoutPanel2 = New TableLayoutPanel()
        Com_mauNen = New ComboBox()
        Label9 = New Label()
        TableLayoutPanel4 = New TableLayoutPanel()
        ComMauNenListbox = New ComboBox()
        Label11 = New Label()
        Label10 = New Label()
        Chex_AutoSaveCSDL = New CheckBox()
        TableLayoutPanel5 = New TableLayoutPanel()
        TableLayoutPanel6 = New TableLayoutPanel()
        Text_donvitructhuoc = New TextBox()
        TableLayoutPanel8 = New TableLayoutPanel()
        Label5 = New Label()
        TableLayoutPanel3 = New TableLayoutPanel()
        Label7 = New Label()
        Com_donvibanhanh = New ComboBox()
        TableLayoutPanel7 = New TableLayoutPanel()
        Text_duongdanexe = New TextBox()
        Label8 = New Label()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel9.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        TableLayoutPanel5.SuspendLayout()
        TableLayoutPanel6.SuspendLayout()
        TableLayoutPanel8.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel7.SuspendLayout()
        SuspendLayout()
        ' 
        ' Com_trangthai
        ' 
        Com_trangthai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_trangthai.DropDownStyle = ComboBoxStyle.DropDownList
        Com_trangthai.FormattingEnabled = True
        Com_trangthai.Items.AddRange(New Object() {"On", "Off"})
        Com_trangthai.Location = New Point(324, 8)
        Com_trangthai.Name = "Com_trangthai"
        Com_trangthai.Size = New Size(259, 29)
        Com_trangthai.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(35, 7)
        Label1.Name = "Label1"
        Label1.Size = New Size(283, 31)
        Label1.TabIndex = 1
        Label1.Text = "1. Âm thanh khi khởi động"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(100, 7)
        Label2.Name = "Label2"
        Label2.Size = New Size(214, 31)
        Label2.TabIndex = 11
        Label2.Text = "6. Đơn vị trực thuộc"
        ' 
        ' Com_sysfont
        ' 
        Com_sysfont.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_sysfont.DropDownStyle = ComboBoxStyle.DropDownList
        Com_sysfont.FormattingEnabled = True
        Com_sysfont.Items.AddRange(New Object() {"Segoe UI"})
        Com_sysfont.Location = New Point(321, 8)
        Com_sysfont.Name = "Com_sysfont"
        Com_sysfont.Size = New Size(265, 29)
        Com_sysfont.TabIndex = 3
        ' 
        ' Com_syszide
        ' 
        Com_syszide.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_syszide.DropDownStyle = ComboBoxStyle.DropDownList
        Com_syszide.FormattingEnabled = True
        Com_syszide.Location = New Point(322, 8)
        Com_syszide.Name = "Com_syszide"
        Com_syszide.Size = New Size(265, 29)
        Com_syszide.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(96, 7)
        Label3.Name = "Label3"
        Label3.Size = New Size(219, 31)
        Label3.TabIndex = 5
        Label3.Text = "3. ⚙️ Chọn font chữ"
        ' 
        ' Btn_Capnhatbch
        ' 
        Btn_Capnhatbch.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_Capnhatbch.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_Capnhatbch.ForeColor = Color.Blue
        Btn_Capnhatbch.Location = New Point(927, 4)
        Btn_Capnhatbch.Name = "Btn_Capnhatbch"
        Btn_Capnhatbch.Size = New Size(267, 36)
        Btn_Capnhatbch.TabIndex = 11
        Btn_Capnhatbch.Text = "&Danh sách chỉ huy"
        Btn_Capnhatbch.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label4.Location = New Point(151, 7)
        Label4.Name = "Label4"
        Label4.Size = New Size(165, 31)
        Label4.TabIndex = 7
        Label4.Text = "4. Chọn cỡ chữ"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Btn_kiemtraNET
        ' 
        Btn_kiemtraNET.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_kiemtraNET.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_kiemtraNET.ForeColor = Color.Blue
        Btn_kiemtraNET.Location = New Point(926, 4)
        Btn_kiemtraNET.Name = "Btn_kiemtraNET"
        Btn_kiemtraNET.Size = New Size(268, 36)
        Btn_kiemtraNET.TabIndex = 10
        Btn_kiemtraNET.Text = "&Internet"
        Btn_kiemtraNET.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.Right
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label6.Location = New Point(786, 7)
        Label6.Name = "Label6"
        Label6.Size = New Size(134, 31)
        Label6.TabIndex = 19
        Label6.Text = "10. Kiểm tra"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 99F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel9, 0, 7)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 0)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel4, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel5, 0, 2)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel6, 0, 5)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel8, 0, 3)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 0, 4)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel7, 0, 6)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 8
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.5F))
        TableLayoutPanel1.Size = New Size(1216, 411)
        TableLayoutPanel1.TabIndex = 46
        ' 
        ' TableLayoutPanel9
        ' 
        TableLayoutPanel9.ColumnCount = 3
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40F))
        TableLayoutPanel9.Controls.Add(Label12, 0, 0)
        TableLayoutPanel9.Controls.Add(Btn_DongFormCaiDat, 1, 0)
        TableLayoutPanel9.Dock = DockStyle.Fill
        TableLayoutPanel9.Location = New Point(3, 360)
        TableLayoutPanel9.Name = "TableLayoutPanel9"
        TableLayoutPanel9.RowCount = 1
        TableLayoutPanel9.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel9.Size = New Size(1197, 48)
        TableLayoutPanel9.TabIndex = 8
        ' 
        ' Label12
        ' 
        Label12.Anchor = AnchorStyles.Right
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label12.Location = New Point(475, 8)
        Label12.Name = "Label12"
        Label12.Size = New Size(0, 31)
        Label12.TabIndex = 37
        ' 
        ' Btn_DongFormCaiDat
        ' 
        Btn_DongFormCaiDat.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_DongFormCaiDat.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btn_DongFormCaiDat.ForeColor = Color.Blue
        Btn_DongFormCaiDat.Location = New Point(481, 3)
        Btn_DongFormCaiDat.Name = "Btn_DongFormCaiDat"
        Btn_DongFormCaiDat.Size = New Size(233, 42)
        Btn_DongFormCaiDat.TabIndex = 12
        Btn_DongFormCaiDat.Text = "Đóng"
        Btn_DongFormCaiDat.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 6
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.35933793F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.4530487F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22.13868F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 13.784461F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.6198826F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22.4876442F))
        TableLayoutPanel2.Controls.Add(Label1, 1, 0)
        TableLayoutPanel2.Controls.Add(Com_mauNen, 5, 0)
        TableLayoutPanel2.Controls.Add(Com_trangthai, 2, 0)
        TableLayoutPanel2.Controls.Add(Label9, 4, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 3)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(1197, 45)
        TableLayoutPanel2.TabIndex = 0
        ' 
        ' Com_mauNen
        ' 
        Com_mauNen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_mauNen.DropDownStyle = ComboBoxStyle.DropDownList
        Com_mauNen.FormattingEnabled = True
        Com_mauNen.Items.AddRange(New Object() {"Màu xanh", "Màu xanh đậm", "Màu đỏ", "Màu đen"})
        Com_mauNen.Location = New Point(929, 8)
        Com_mauNen.Name = "Com_mauNen"
        Com_mauNen.Size = New Size(265, 29)
        Com_mauNen.TabIndex = 8
        ' 
        ' Label9
        ' 
        Label9.Anchor = AnchorStyles.Right
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label9.Location = New Point(790, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(133, 45)
        Label9.TabIndex = 15
        Label9.Text = "8. Màu chữ hiển thị"
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 5
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 54.8717957F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.1282043F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 166F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 173F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 272F))
        TableLayoutPanel4.Controls.Add(ComMauNenListbox, 4, 0)
        TableLayoutPanel4.Controls.Add(Label11, 0, 0)
        TableLayoutPanel4.Controls.Add(Label10, 3, 0)
        TableLayoutPanel4.Controls.Add(Chex_AutoSaveCSDL, 1, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(3, 54)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel4.Size = New Size(1197, 45)
        TableLayoutPanel4.TabIndex = 2
        ' 
        ' ComMauNenListbox
        ' 
        ComMauNenListbox.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ComMauNenListbox.DropDownStyle = ComboBoxStyle.DropDownList
        ComMauNenListbox.FormattingEnabled = True
        ComMauNenListbox.Items.AddRange(New Object() {"Màu đen", "Màu xám", "Màu trắng"})
        ComMauNenListbox.Location = New Point(927, 8)
        ComMauNenListbox.Name = "ComMauNenListbox"
        ComMauNenListbox.Size = New Size(267, 29)
        ComMauNenListbox.TabIndex = 9
        ' 
        ' Label11
        ' 
        Label11.Anchor = AnchorStyles.Right
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label11.Location = New Point(32, 7)
        Label11.Name = "Label11"
        Label11.Size = New Size(286, 31)
        Label11.TabIndex = 3
        Label11.Text = "2. Sao lưu dữ liệu khi thoát"
        ' 
        ' Label10
        ' 
        Label10.Anchor = AnchorStyles.Right
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label10.Location = New Point(794, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(127, 45)
        Label10.TabIndex = 17
        Label10.Text = "9. Màu nền hiển thị"
        Label10.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Chex_AutoSaveCSDL
        ' 
        Chex_AutoSaveCSDL.Anchor = AnchorStyles.Left
        Chex_AutoSaveCSDL.AutoSize = True
        Chex_AutoSaveCSDL.Font = New Font("Segoe UI Semibold", 9.792F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Chex_AutoSaveCSDL.ForeColor = Color.Red
        Chex_AutoSaveCSDL.Location = New Point(324, 9)
        Chex_AutoSaveCSDL.Name = "Chex_AutoSaveCSDL"
        Chex_AutoSaveCSDL.Size = New Size(97, 27)
        Chex_AutoSaveCSDL.TabIndex = 2
        Chex_AutoSaveCSDL.Text = "Tự động"
        Chex_AutoSaveCSDL.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 5
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 53.9898148F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46.0101852F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 93F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 241F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 273F))
        TableLayoutPanel5.Controls.Add(Label3, 0, 0)
        TableLayoutPanel5.Controls.Add(Btn_kiemtraNET, 4, 0)
        TableLayoutPanel5.Controls.Add(Label6, 3, 0)
        TableLayoutPanel5.Controls.Add(Com_sysfont, 1, 0)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(3, 105)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 1
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel5.Size = New Size(1197, 45)
        TableLayoutPanel5.TabIndex = 3
        ' 
        ' TableLayoutPanel6
        ' 
        TableLayoutPanel6.ColumnCount = 2
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 880F))
        TableLayoutPanel6.Controls.Add(Text_donvitructhuoc, 1, 0)
        TableLayoutPanel6.Controls.Add(Label2, 0, 0)
        TableLayoutPanel6.Dock = DockStyle.Fill
        TableLayoutPanel6.Location = New Point(3, 258)
        TableLayoutPanel6.Name = "TableLayoutPanel6"
        TableLayoutPanel6.RowCount = 1
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel6.Size = New Size(1197, 45)
        TableLayoutPanel6.TabIndex = 6
        ' 
        ' Text_donvitructhuoc
        ' 
        Text_donvitructhuoc.Anchor = AnchorStyles.None
        Text_donvitructhuoc.Font = New Font("Segoe UI", 9.216F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Text_donvitructhuoc.Location = New Point(320, 8)
        Text_donvitructhuoc.Name = "Text_donvitructhuoc"
        Text_donvitructhuoc.Size = New Size(874, 29)
        Text_donvitructhuoc.TabIndex = 6
        ' 
        ' TableLayoutPanel8
        ' 
        TableLayoutPanel8.ColumnCount = 4
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 26.6499577F))
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22.6399326F))
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27.9030914F))
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22.727272F))
        TableLayoutPanel8.Controls.Add(Com_syszide, 1, 0)
        TableLayoutPanel8.Controls.Add(Label4, 0, 0)
        TableLayoutPanel8.Controls.Add(Btn_Capnhatbch, 3, 0)
        TableLayoutPanel8.Controls.Add(Label5, 2, 0)
        TableLayoutPanel8.Dock = DockStyle.Fill
        TableLayoutPanel8.Location = New Point(3, 156)
        TableLayoutPanel8.Name = "TableLayoutPanel8"
        TableLayoutPanel8.RowCount = 1
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel8.Size = New Size(1197, 45)
        TableLayoutPanel8.TabIndex = 4
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Right
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(780, 7)
        Label5.Name = "Label5"
        Label5.Size = New Size(141, 31)
        Label5.TabIndex = 21
        Label5.Text = "11. Cập nhật"
        Label5.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 5
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 272F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 93F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 239F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 275F))
        TableLayoutPanel3.Controls.Add(Label7, 0, 0)
        TableLayoutPanel3.Controls.Add(Com_donvibanhanh, 1, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 207)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel3.Size = New Size(1197, 45)
        TableLayoutPanel3.TabIndex = 5
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Right
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label7.Location = New Point(110, 7)
        Label7.Name = "Label7"
        Label7.Size = New Size(205, 31)
        Label7.TabIndex = 9
        Label7.Text = "5. Đơn vị ban hành"
        ' 
        ' Com_donvibanhanh
        ' 
        Com_donvibanhanh.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_donvibanhanh.FormattingEnabled = True
        Com_donvibanhanh.Items.AddRange(New Object() {"BAN THAM MƯU", "BAN CHÍNH TRỊ", "BAN HUẤN LUYỆN", "BAN HẬU CẦN", "TIỂU ĐOÀN 1", "TIỂU ĐOÀN 2", "TIỂU ĐOÀN 3", "TIỂU ĐOÀN 4", "ĐỘI ĐẶC NHIỆM", "TỔ THAM MƯU", "TỔ CHÍNH TRỊ", "TỔ THAM MƯU - CHÍNH TRỊ", "TỔ HẬU CẦN", "ĐẠI ĐỘI 1", "ĐẠI ĐỘI 2", "ĐẠI ĐỘI 3", "ĐẠI ĐỘI 4", "ĐẠI ĐỘI 5", "ĐẠI ĐỘI CƠ GIỚI"})
        Com_donvibanhanh.Location = New Point(321, 8)
        Com_donvibanhanh.Name = "Com_donvibanhanh"
        Com_donvibanhanh.Size = New Size(266, 29)
        Com_donvibanhanh.TabIndex = 5
        ' 
        ' TableLayoutPanel7
        ' 
        TableLayoutPanel7.ColumnCount = 2
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 26.4828739F))
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 73.51713F))
        TableLayoutPanel7.Controls.Add(Text_duongdanexe, 1, 0)
        TableLayoutPanel7.Controls.Add(Label8, 0, 0)
        TableLayoutPanel7.Dock = DockStyle.Fill
        TableLayoutPanel7.Location = New Point(3, 309)
        TableLayoutPanel7.Name = "TableLayoutPanel7"
        TableLayoutPanel7.RowCount = 1
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel7.Size = New Size(1197, 45)
        TableLayoutPanel7.TabIndex = 7
        ' 
        ' Text_duongdanexe
        ' 
        Text_duongdanexe.Anchor = AnchorStyles.None
        Text_duongdanexe.Font = New Font("Segoe UI", 9.216F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Text_duongdanexe.Location = New Point(322, 8)
        Text_duongdanexe.Name = "Text_duongdanexe"
        Text_duongdanexe.Size = New Size(870, 29)
        Text_duongdanexe.TabIndex = 7
        ' 
        ' Label8
        ' 
        Label8.Anchor = AnchorStyles.Right
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label8.Location = New Point(10, 7)
        Label8.Name = "Label8"
        Label8.Size = New Size(304, 31)
        Label8.TabIndex = 13
        Label8.Text = "7. Đường dẫn ứng dụng gốc"
        ' 
        ' Form13
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1216, 411)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form13"
        Text = "Cài đặt"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel9.ResumeLayout(False)
        TableLayoutPanel9.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel4.PerformLayout()
        TableLayoutPanel5.ResumeLayout(False)
        TableLayoutPanel5.PerformLayout()
        TableLayoutPanel6.ResumeLayout(False)
        TableLayoutPanel6.PerformLayout()
        TableLayoutPanel8.ResumeLayout(False)
        TableLayoutPanel8.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        TableLayoutPanel7.ResumeLayout(False)
        TableLayoutPanel7.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Com_trangthai As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Com_sysfont As ComboBox
    Friend WithEvents Com_syszide As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Btn_Capnhatbch As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Btn_kiemtraNET As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents Label7 As Label
    Friend WithEvents Com_donvibanhanh As ComboBox
    Friend WithEvents Text_donvitructhuoc As TextBox
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents Label8 As Label
    Friend WithEvents Text_duongdanexe As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents Com_mauNen As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents ComMauNenListbox As ComboBox
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents Label11 As Label
    Friend WithEvents Chex_AutoSaveCSDL As CheckBox
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents Label12 As Label
    Friend WithEvents Btn_DongFormCaiDat As Button
End Class
