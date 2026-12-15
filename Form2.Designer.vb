<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TrangChu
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TrangChu))
        Btn_xemvanban = New Button()
        Com_xembanin = New ComboBox()
        TableLayoutPanel5 = New TableLayoutPanel()
        TableLayoutPanel1 = New TableLayoutPanel()
        GroupBox4 = New GroupBox()
        TableLayoutPanel20 = New TableLayoutPanel()
        Btn_xuattep = New Button()
        But_maytinh = New Button()
        Btn_kiemtra = New Button()
        Btn_Refresh = New Button()
        GroupBox3 = New GroupBox()
        TableLayoutPanel8 = New TableLayoutPanel()
        Btn_luuthongtin = New Button()
        TableLayoutPanel18 = New TableLayoutPanel()
        Label18 = New Label()
        Text_loai1 = New TextBox()
        Label12 = New Label()
        TableLayoutPanel7 = New TableLayoutPanel()
        Label17 = New Label()
        Label11 = New Label()
        Text_loai2 = New TextBox()
        TableLayoutPanel17 = New TableLayoutPanel()
        Label10 = New Label()
        Label14 = New Label()
        Text_loai3 = New TextBox()
        GroupBox1 = New GroupBox()
        TableLayoutPanel2 = New TableLayoutPanel()
        Com_ambao = New ComboBox()
        TableLayoutPanel11 = New TableLayoutPanel()
        CheckBox_1 = New CheckBox()
        Com_ngay = New ComboBox()
        Label22 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        TableLayoutPanel9 = New TableLayoutPanel()
        Com_thang = New ComboBox()
        Com_nam = New ComboBox()
        Label3 = New Label()
        Com_KhaiBaoDiaDiem = New ComboBox()
        GroupBox2 = New GroupBox()
        TableLayoutPanel3 = New TableLayoutPanel()
        Com_phanloaid2 = New ComboBox()
        Label8 = New Label()
        Label6 = New Label()
        Com_chucvu = New ComboBox()
        Com_chihuyd = New ComboBox()
        Label7 = New Label()
        Com_quytac = New ComboBox()
        Label5 = New Label()
        GroupBox5 = New GroupBox()
        TableLayoutPanel4 = New TableLayoutPanel()
        Btn_BCtonghop = New Button()
        TableLayoutPanel14 = New TableLayoutPanel()
        Com_CachXL = New ComboBox()
        Btn_trinhky = New Button()
        TableLayoutPanel15 = New TableLayoutPanel()
        Com_LoaiXuat = New ComboBox()
        Btn_Xuat_Phan_Loai = New Button()
        TableLayoutPanel16 = New TableLayoutPanel()
        TableLayoutPanel10 = New TableLayoutPanel()
        TableLayoutPanel19 = New TableLayoutPanel()
        ListBox1 = New ListBox()
        ListBox2 = New ListBox()
        Label13 = New Label()
        Label9 = New Label()
        TableLayoutPanel12 = New TableLayoutPanel()
        Label33 = New Label()
        Label16 = New Label()
        Text_trangthaics1 = New TextBox()
        Label34 = New Label()
        Text_trangthaics3 = New TextBox()
        Text_trangthaics2 = New TextBox()
        Label4 = New Label()
        TableLayoutPanel13 = New TableLayoutPanel()
        ProgressBar1 = New ProgressBar()
        TableLayoutPanel6 = New TableLayoutPanel()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        ToolTip1 = New ToolTip(components)
        TableLayoutPanel5.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        GroupBox4.SuspendLayout()
        TableLayoutPanel20.SuspendLayout()
        GroupBox3.SuspendLayout()
        TableLayoutPanel8.SuspendLayout()
        TableLayoutPanel18.SuspendLayout()
        TableLayoutPanel7.SuspendLayout()
        TableLayoutPanel17.SuspendLayout()
        GroupBox1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel11.SuspendLayout()
        TableLayoutPanel9.SuspendLayout()
        GroupBox2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        GroupBox5.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        TableLayoutPanel14.SuspendLayout()
        TableLayoutPanel15.SuspendLayout()
        TableLayoutPanel16.SuspendLayout()
        TableLayoutPanel10.SuspendLayout()
        TableLayoutPanel19.SuspendLayout()
        TableLayoutPanel12.SuspendLayout()
        TableLayoutPanel13.SuspendLayout()
        TableLayoutPanel6.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Btn_xemvanban
        ' 
        Btn_xemvanban.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_xemvanban.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_xemvanban.Cursor = Cursors.Hand
        Btn_xemvanban.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_xemvanban.ForeColor = Color.Blue
        Btn_xemvanban.ImageAlign = ContentAlignment.MiddleLeft
        Btn_xemvanban.Location = New Point(181, 7)
        Btn_xemvanban.Name = "Btn_xemvanban"
        Btn_xemvanban.Padding = New Padding(50, 0, 50, 0)
        Btn_xemvanban.Size = New Size(167, 36)
        Btn_xemvanban.TabIndex = 25
        Btn_xemvanban.Text = "Xem"
        ToolTip1.SetToolTip(Btn_xemvanban, "Xem va in file pdf")
        Btn_xemvanban.UseVisualStyleBackColor = False
        ' 
        ' Com_xembanin
        ' 
        Com_xembanin.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_xembanin.DropDownStyle = ComboBoxStyle.DropDownList
        Com_xembanin.Font = New Font("Segoe UI", 10.9439993F)
        Com_xembanin.FormattingEnabled = True
        Com_xembanin.Items.AddRange(New Object() {"LOAI_1", "LOAI_2", "LOAI_3", "LOAI_4", "CHUA_PL", "TRINH_KY", "BAO CAO TONG HOP"})
        Com_xembanin.Location = New Point(3, 9)
        Com_xembanin.Name = "Com_xembanin"
        Com_xembanin.Size = New Size(165, 33)
        Com_xembanin.TabIndex = 24
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 1
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel5.Controls.Add(TableLayoutPanel1, 0, 0)
        TableLayoutPanel5.Controls.Add(TableLayoutPanel10, 0, 2)
        TableLayoutPanel5.Controls.Add(TableLayoutPanel12, 0, 4)
        TableLayoutPanel5.Controls.Add(TableLayoutPanel13, 0, 3)
        TableLayoutPanel5.Controls.Add(TableLayoutPanel6, 0, 1)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(0, 0)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 5
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 31.8080349F))
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 6.138393F))
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 53.45982F))
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 3.45982146F))
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 5.000061F))
        TableLayoutPanel5.Size = New Size(1418, 896)
        TableLayoutPanel5.TabIndex = 56
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 5
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22.23796F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.5297451F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.8725214F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.2266293F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 26.0623226F))
        TableLayoutPanel1.Controls.Add(GroupBox4, 3, 0)
        TableLayoutPanel1.Controls.Add(GroupBox3, 2, 0)
        TableLayoutPanel1.Controls.Add(GroupBox1, 0, 0)
        TableLayoutPanel1.Controls.Add(GroupBox2, 1, 0)
        TableLayoutPanel1.Controls.Add(GroupBox5, 4, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(3, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle())
        TableLayoutPanel1.Size = New Size(1412, 279)
        TableLayoutPanel1.TabIndex = 58
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(TableLayoutPanel20)
        GroupBox4.Cursor = Cursors.Hand
        GroupBox4.Dock = DockStyle.Fill
        GroupBox4.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold)
        GroupBox4.ForeColor = Color.Red
        GroupBox4.Location = New Point(831, 3)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(209, 273)
        GroupBox4.TabIndex = 4
        GroupBox4.TabStop = False
        GroupBox4.Text = "4. Lệnh điều khiển"
        ' 
        ' TableLayoutPanel20
        ' 
        TableLayoutPanel20.ColumnCount = 1
        TableLayoutPanel20.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel20.Controls.Add(Btn_xuattep, 0, 3)
        TableLayoutPanel20.Controls.Add(But_maytinh, 0, 2)
        TableLayoutPanel20.Controls.Add(Btn_kiemtra, 0, 1)
        TableLayoutPanel20.Controls.Add(Btn_Refresh, 0, 0)
        TableLayoutPanel20.Dock = DockStyle.Fill
        TableLayoutPanel20.Location = New Point(3, 31)
        TableLayoutPanel20.Name = "TableLayoutPanel20"
        TableLayoutPanel20.RowCount = 5
        TableLayoutPanel20.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel20.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel20.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel20.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel20.RowStyles.Add(New RowStyle(SizeType.Percent, 4F))
        TableLayoutPanel20.Size = New Size(203, 239)
        TableLayoutPanel20.TabIndex = 14
        ' 
        ' Btn_xuattep
        ' 
        Btn_xuattep.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_xuattep.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_xuattep.Cursor = Cursors.Hand
        Btn_xuattep.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_xuattep.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_xuattep.Location = New Point(3, 178)
        Btn_xuattep.Name = "Btn_xuattep"
        Btn_xuattep.Size = New Size(197, 42)
        Btn_xuattep.TabIndex = 17
        Btn_xuattep.Text = "✔️ Xuất file"
        ToolTip1.SetToolTip(Btn_xuattep, "Tao file pdf va excel")
        Btn_xuattep.UseVisualStyleBackColor = False
        ' 
        ' But_maytinh
        ' 
        But_maytinh.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        But_maytinh.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        But_maytinh.Cursor = Cursors.Hand
        But_maytinh.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        But_maytinh.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        But_maytinh.Location = New Point(3, 121)
        But_maytinh.Name = "But_maytinh"
        But_maytinh.Size = New Size(197, 42)
        But_maytinh.TabIndex = 16
        But_maytinh.Text = "🖥️ Máy tính"
        ToolTip1.SetToolTip(But_maytinh, "May tinh CASIO bo tui")
        But_maytinh.UseVisualStyleBackColor = False
        ' 
        ' Btn_kiemtra
        ' 
        Btn_kiemtra.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_kiemtra.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_kiemtra.Cursor = Cursors.Hand
        Btn_kiemtra.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_kiemtra.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_kiemtra.Location = New Point(3, 64)
        Btn_kiemtra.Name = "Btn_kiemtra"
        Btn_kiemtra.Size = New Size(197, 42)
        Btn_kiemtra.TabIndex = 15
        Btn_kiemtra.Text = "⚙️ &Kiểm tra"
        ToolTip1.SetToolTip(Btn_kiemtra, "Kiem tra ty le phan tram")
        Btn_kiemtra.UseVisualStyleBackColor = False
        ' 
        ' Btn_Refresh
        ' 
        Btn_Refresh.AccessibleRole = AccessibleRole.None
        Btn_Refresh.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_Refresh.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_Refresh.Cursor = Cursors.Hand
        Btn_Refresh.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_Refresh.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_Refresh.Location = New Point(3, 7)
        Btn_Refresh.Name = "Btn_Refresh"
        Btn_Refresh.Size = New Size(197, 42)
        Btn_Refresh.TabIndex = 14
        Btn_Refresh.Text = "♻️ Refresh"
        ToolTip1.SetToolTip(Btn_Refresh, "Lam moi he thong, xu ly loi")
        Btn_Refresh.UseVisualStyleBackColor = False
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(TableLayoutPanel8)
        GroupBox3.Cursor = Cursors.Hand
        GroupBox3.Dock = DockStyle.Fill
        GroupBox3.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold)
        GroupBox3.ForeColor = Color.Red
        GroupBox3.Location = New Point(621, 3)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(204, 273)
        GroupBox3.TabIndex = 3
        GroupBox3.TabStop = False
        GroupBox3.Text = "3. Cài đặt tỷ lệ %"
        ' 
        ' TableLayoutPanel8
        ' 
        TableLayoutPanel8.ColumnCount = 2
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 96.0396042F))
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 3.960396F))
        TableLayoutPanel8.Controls.Add(Btn_luuthongtin, 0, 3)
        TableLayoutPanel8.Controls.Add(TableLayoutPanel18, 0, 0)
        TableLayoutPanel8.Controls.Add(TableLayoutPanel7, 0, 1)
        TableLayoutPanel8.Controls.Add(TableLayoutPanel17, 0, 2)
        TableLayoutPanel8.Dock = DockStyle.Fill
        TableLayoutPanel8.Location = New Point(3, 31)
        TableLayoutPanel8.Name = "TableLayoutPanel8"
        TableLayoutPanel8.RowCount = 5
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 4F))
        TableLayoutPanel8.Size = New Size(198, 239)
        TableLayoutPanel8.TabIndex = 13
        ' 
        ' Btn_luuthongtin
        ' 
        Btn_luuthongtin.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_luuthongtin.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_luuthongtin.Cursor = Cursors.Hand
        Btn_luuthongtin.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_luuthongtin.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_luuthongtin.ImageAlign = ContentAlignment.TopLeft
        Btn_luuthongtin.Location = New Point(3, 178)
        Btn_luuthongtin.Name = "Btn_luuthongtin"
        Btn_luuthongtin.Size = New Size(184, 42)
        Btn_luuthongtin.TabIndex = 13
        Btn_luuthongtin.Text = "💾  &Lưu"
        Btn_luuthongtin.TextImageRelation = TextImageRelation.TextAboveImage
        Btn_luuthongtin.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel18
        ' 
        TableLayoutPanel18.ColumnCount = 3
        TableLayoutPanel18.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.98361F))
        TableLayoutPanel18.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.63687F))
        TableLayoutPanel18.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 24.5810051F))
        TableLayoutPanel18.Controls.Add(Label18, 2, 0)
        TableLayoutPanel18.Controls.Add(Text_loai1, 1, 0)
        TableLayoutPanel18.Controls.Add(Label12, 0, 0)
        TableLayoutPanel18.Dock = DockStyle.Fill
        TableLayoutPanel18.Location = New Point(3, 3)
        TableLayoutPanel18.Name = "TableLayoutPanel18"
        TableLayoutPanel18.RowCount = 1
        TableLayoutPanel18.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel18.Size = New Size(184, 51)
        TableLayoutPanel18.TabIndex = 63
        ' 
        ' Label18
        ' 
        Label18.Anchor = AnchorStyles.None
        Label18.AutoSize = True
        Label18.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label18.Location = New Point(145, 10)
        Label18.Name = "Label18"
        Label18.Size = New Size(31, 30)
        Label18.TabIndex = 9
        Label18.Text = "%"
        ' 
        ' Text_loai1
        ' 
        Text_loai1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_loai1.Font = New Font("Segoe UI", 10.9439993F)
        Text_loai1.Location = New Point(78, 9)
        Text_loai1.Name = "Text_loai1"
        Text_loai1.Size = New Size(57, 33)
        Text_loai1.TabIndex = 10
        Text_loai1.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label12
        ' 
        Label12.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label12.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label12.Location = New Point(3, 13)
        Label12.Name = "Label12"
        Label12.Size = New Size(69, 25)
        Label12.TabIndex = 1
        Label12.Text = "Loại 1"
        Label12.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TableLayoutPanel7
        ' 
        TableLayoutPanel7.ColumnCount = 3
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.98361F))
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.63687F))
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 24.5810051F))
        TableLayoutPanel7.Controls.Add(Label17, 2, 0)
        TableLayoutPanel7.Controls.Add(Label11, 0, 0)
        TableLayoutPanel7.Controls.Add(Text_loai2, 1, 0)
        TableLayoutPanel7.Dock = DockStyle.Fill
        TableLayoutPanel7.Location = New Point(3, 60)
        TableLayoutPanel7.Name = "TableLayoutPanel7"
        TableLayoutPanel7.RowCount = 1
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel7.Size = New Size(184, 51)
        TableLayoutPanel7.TabIndex = 62
        ' 
        ' Label17
        ' 
        Label17.Anchor = AnchorStyles.None
        Label17.AutoSize = True
        Label17.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label17.Location = New Point(145, 10)
        Label17.Name = "Label17"
        Label17.Size = New Size(31, 30)
        Label17.TabIndex = 9
        Label17.Text = "%"
        ' 
        ' Label11
        ' 
        Label11.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label11.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label11.Location = New Point(3, 13)
        Label11.Name = "Label11"
        Label11.Size = New Size(69, 25)
        Label11.TabIndex = 8
        Label11.Text = "Loại 2"
        Label11.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Text_loai2
        ' 
        Text_loai2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_loai2.Font = New Font("Segoe UI", 10.9439993F)
        Text_loai2.Location = New Point(78, 9)
        Text_loai2.Name = "Text_loai2"
        Text_loai2.Size = New Size(57, 33)
        Text_loai2.TabIndex = 11
        Text_loai2.TextAlign = HorizontalAlignment.Center
        ' 
        ' TableLayoutPanel17
        ' 
        TableLayoutPanel17.ColumnCount = 3
        TableLayoutPanel17.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.98361F))
        TableLayoutPanel17.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.63687F))
        TableLayoutPanel17.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 24.5810051F))
        TableLayoutPanel17.Controls.Add(Label10, 2, 0)
        TableLayoutPanel17.Controls.Add(Label14, 0, 0)
        TableLayoutPanel17.Controls.Add(Text_loai3, 1, 0)
        TableLayoutPanel17.Dock = DockStyle.Fill
        TableLayoutPanel17.Location = New Point(3, 117)
        TableLayoutPanel17.Name = "TableLayoutPanel17"
        TableLayoutPanel17.RowCount = 1
        TableLayoutPanel17.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel17.Size = New Size(184, 51)
        TableLayoutPanel17.TabIndex = 13
        ' 
        ' Label10
        ' 
        Label10.Anchor = AnchorStyles.None
        Label10.AutoSize = True
        Label10.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label10.Location = New Point(145, 10)
        Label10.Name = "Label10"
        Label10.Size = New Size(31, 30)
        Label10.TabIndex = 9
        Label10.Text = "%"
        ' 
        ' Label14
        ' 
        Label14.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label14.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label14.Location = New Point(3, 13)
        Label14.Name = "Label14"
        Label14.Size = New Size(69, 25)
        Label14.TabIndex = 11
        Label14.Text = "Loại 3"
        Label14.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Text_loai3
        ' 
        Text_loai3.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_loai3.Font = New Font("Segoe UI", 10.9439993F)
        Text_loai3.Location = New Point(78, 9)
        Text_loai3.Name = "Text_loai3"
        Text_loai3.Size = New Size(57, 33)
        Text_loai3.TabIndex = 12
        Text_loai3.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TableLayoutPanel2)
        GroupBox1.Dock = DockStyle.Fill
        GroupBox1.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold)
        GroupBox1.ForeColor = Color.Red
        GroupBox1.Location = New Point(3, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(308, 273)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "1. Khai báo thông tin"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0597F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 61.9403F))
        TableLayoutPanel2.Controls.Add(Com_ambao, 1, 3)
        TableLayoutPanel2.Controls.Add(TableLayoutPanel11, 1, 1)
        TableLayoutPanel2.Controls.Add(Label22, 0, 3)
        TableLayoutPanel2.Controls.Add(Label1, 0, 0)
        TableLayoutPanel2.Controls.Add(Label2, 0, 1)
        TableLayoutPanel2.Controls.Add(TableLayoutPanel9, 1, 2)
        TableLayoutPanel2.Controls.Add(Label3, 0, 2)
        TableLayoutPanel2.Controls.Add(Com_KhaiBaoDiaDiem, 1, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 31)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 5
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 4F))
        TableLayoutPanel2.Size = New Size(302, 239)
        TableLayoutPanel2.TabIndex = 62
        ' 
        ' Com_ambao
        ' 
        Com_ambao.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_ambao.Cursor = Cursors.Hand
        Com_ambao.DropDownStyle = ComboBoxStyle.DropDownList
        Com_ambao.Font = New Font("Segoe UI", 10.9439993F)
        Com_ambao.ForeColor = SystemColors.WindowText
        Com_ambao.FormattingEnabled = True
        Com_ambao.Items.AddRange(New Object() {"On", "Off"})
        Com_ambao.Location = New Point(117, 183)
        Com_ambao.Name = "Com_ambao"
        Com_ambao.Size = New Size(182, 33)
        Com_ambao.TabIndex = 5
        ToolTip1.SetToolTip(Com_ambao, "Am thanh Beep khi chuong trinh xu ly...")
        ' 
        ' TableLayoutPanel11
        ' 
        TableLayoutPanel11.ColumnCount = 3
        TableLayoutPanel11.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38F))
        TableLayoutPanel11.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 2F))
        TableLayoutPanel11.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60F))
        TableLayoutPanel11.Controls.Add(CheckBox_1, 2, 0)
        TableLayoutPanel11.Controls.Add(Com_ngay, 0, 0)
        TableLayoutPanel11.Dock = DockStyle.Fill
        TableLayoutPanel11.Location = New Point(117, 60)
        TableLayoutPanel11.Name = "TableLayoutPanel11"
        TableLayoutPanel11.RowCount = 1
        TableLayoutPanel11.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel11.Size = New Size(182, 51)
        TableLayoutPanel11.TabIndex = 12
        ' 
        ' CheckBox_1
        ' 
        CheckBox_1.Anchor = AnchorStyles.None
        CheckBox_1.AutoSize = True
        CheckBox_1.Font = New Font("Segoe UI Semibold", 9.792F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox_1.Location = New Point(78, 12)
        CheckBox_1.Name = "CheckBox_1"
        CheckBox_1.Size = New Size(97, 27)
        CheckBox_1.TabIndex = 2
        CheckBox_1.Text = "Tự động"
        ToolTip1.SetToolTip(CheckBox_1, "Lay gia tri ngay tu dong theo dong ho may tinh")
        CheckBox_1.UseVisualStyleBackColor = True
        ' 
        ' Com_ngay
        ' 
        Com_ngay.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_ngay.DropDownStyle = ComboBoxStyle.DropDownList
        Com_ngay.Font = New Font("Segoe UI", 10.9439993F)
        Com_ngay.FormattingEnabled = True
        Com_ngay.Location = New Point(3, 9)
        Com_ngay.Name = "Com_ngay"
        Com_ngay.Size = New Size(63, 33)
        Com_ngay.TabIndex = 1
        ' 
        ' Label22
        ' 
        Label22.Anchor = AnchorStyles.Left
        Label22.AutoSize = True
        Label22.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label22.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label22.Location = New Point(3, 187)
        Label22.Name = "Label22"
        Label22.Size = New Size(79, 25)
        Label22.TabIndex = 11
        Label22.Text = "Âm báo"
        Label22.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9.216F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(3, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(79, 21)
        Label1.TabIndex = 1
        Label1.Text = "Địa điểm"
        Label1.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(3, 73)
        Label2.Name = "Label2"
        Label2.Size = New Size(58, 25)
        Label2.TabIndex = 4
        Label2.Text = "Ngày"
        Label2.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TableLayoutPanel9
        ' 
        TableLayoutPanel9.ColumnCount = 3
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 37.7622375F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 2.07456851F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60.83916F))
        TableLayoutPanel9.Controls.Add(Com_thang, 0, 0)
        TableLayoutPanel9.Controls.Add(Com_nam, 2, 0)
        TableLayoutPanel9.Dock = DockStyle.Fill
        TableLayoutPanel9.Location = New Point(117, 117)
        TableLayoutPanel9.Name = "TableLayoutPanel9"
        TableLayoutPanel9.RowCount = 1
        TableLayoutPanel9.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel9.Size = New Size(182, 51)
        TableLayoutPanel9.TabIndex = 13
        ' 
        ' Com_thang
        ' 
        Com_thang.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_thang.DropDownStyle = ComboBoxStyle.DropDownList
        Com_thang.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_thang.FormattingEnabled = True
        Com_thang.Location = New Point(3, 9)
        Com_thang.Name = "Com_thang"
        Com_thang.Size = New Size(62, 33)
        Com_thang.TabIndex = 3
        ' 
        ' Com_nam
        ' 
        Com_nam.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_nam.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_nam.FormattingEnabled = True
        Com_nam.Items.AddRange(New Object() {"2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045", "2046", "2047", "2048", "2049", "2050", "2051", "2052", "2053", "2054", "2055"})
        Com_nam.Location = New Point(74, 9)
        Com_nam.Name = "Com_nam"
        Com_nam.Size = New Size(105, 33)
        Com_nam.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Left
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(3, 130)
        Label3.Name = "Label3"
        Label3.Size = New Size(65, 25)
        Label3.TabIndex = 6
        Label3.Text = "Tháng"
        Label3.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Com_KhaiBaoDiaDiem
        ' 
        Com_KhaiBaoDiaDiem.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_KhaiBaoDiaDiem.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_KhaiBaoDiaDiem.FormattingEnabled = True
        Com_KhaiBaoDiaDiem.Items.AddRange(New Object() {"Tây Ninh", "Tp. Hồ Chí Minh"})
        Com_KhaiBaoDiaDiem.Location = New Point(117, 13)
        Com_KhaiBaoDiaDiem.Name = "Com_KhaiBaoDiaDiem"
        Com_KhaiBaoDiaDiem.Size = New Size(182, 31)
        Com_KhaiBaoDiaDiem.TabIndex = 0
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TableLayoutPanel3)
        GroupBox2.Dock = DockStyle.Fill
        GroupBox2.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold)
        GroupBox2.ForeColor = Color.Red
        GroupBox2.Location = New Point(317, 3)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(298, 273)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = "2. Thông tin phê duyệt"
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 2
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30.79096F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 69.20904F))
        TableLayoutPanel3.Controls.Add(Com_phanloaid2, 1, 3)
        TableLayoutPanel3.Controls.Add(Label8, 0, 0)
        TableLayoutPanel3.Controls.Add(Label6, 0, 3)
        TableLayoutPanel3.Controls.Add(Com_chucvu, 1, 1)
        TableLayoutPanel3.Controls.Add(Com_chihuyd, 1, 0)
        TableLayoutPanel3.Controls.Add(Label7, 0, 1)
        TableLayoutPanel3.Controls.Add(Com_quytac, 1, 2)
        TableLayoutPanel3.Controls.Add(Label5, 0, 2)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 31)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 5
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 4F))
        TableLayoutPanel3.Size = New Size(292, 239)
        TableLayoutPanel3.TabIndex = 60
        ' 
        ' Com_phanloaid2
        ' 
        Com_phanloaid2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_phanloaid2.DropDownStyle = ComboBoxStyle.DropDownList
        Com_phanloaid2.Font = New Font("Segoe UI", 10.9439993F)
        Com_phanloaid2.FormattingEnabled = True
        Com_phanloaid2.Location = New Point(92, 183)
        Com_phanloaid2.Name = "Com_phanloaid2"
        Com_phanloaid2.Size = New Size(197, 33)
        Com_phanloaid2.TabIndex = 9
        ToolTip1.SetToolTip(Com_phanloaid2, "Ket qua phan loai tap the cua Cum thi dua")
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Dock = DockStyle.Fill
        Label8.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label8.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label8.Location = New Point(3, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(83, 57)
        Label8.TabIndex = 1
        Label8.Text = "&Chỉ huy"
        Label8.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label6.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label6.Location = New Point(3, 174)
        Label6.Name = "Label6"
        Label6.Size = New Size(83, 50)
        Label6.TabIndex = 5
        Label6.Text = "Phân loại"
        Label6.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Com_chucvu
        ' 
        Com_chucvu.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_chucvu.DropDownStyle = ComboBoxStyle.DropDownList
        Com_chucvu.Font = New Font("Segoe UI", 10.9439993F)
        Com_chucvu.FormattingEnabled = True
        Com_chucvu.Location = New Point(92, 69)
        Com_chucvu.Name = "Com_chucvu"
        Com_chucvu.Size = New Size(197, 33)
        Com_chucvu.TabIndex = 7
        ' 
        ' Com_chihuyd
        ' 
        Com_chihuyd.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_chihuyd.DropDownStyle = ComboBoxStyle.DropDownList
        Com_chihuyd.Font = New Font("Segoe UI", 10.9439993F)
        Com_chihuyd.FormattingEnabled = True
        Com_chihuyd.Location = New Point(92, 12)
        Com_chihuyd.Name = "Com_chihuyd"
        Com_chihuyd.Size = New Size(197, 33)
        Com_chihuyd.TabIndex = 6
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Dock = DockStyle.Fill
        Label7.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label7.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label7.Location = New Point(3, 57)
        Label7.Name = "Label7"
        Label7.Size = New Size(83, 57)
        Label7.TabIndex = 3
        Label7.Text = "Chức vụ"
        Label7.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Com_quytac
        ' 
        Com_quytac.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_quytac.DropDownStyle = ComboBoxStyle.DropDownList
        Com_quytac.Font = New Font("Segoe UI", 10.9439993F)
        Com_quytac.FormattingEnabled = True
        Com_quytac.Items.AddRange(New Object() {"TRUE", "FALSE"})
        Com_quytac.Location = New Point(92, 126)
        Com_quytac.Name = "Com_quytac"
        Com_quytac.Size = New Size(197, 33)
        Com_quytac.TabIndex = 8
        ToolTip1.SetToolTip(Com_quytac, "Gia tri True <Chi xuat file khi ty le dam bao; Gia trị False luon xuat duoc tep du khong dam bao ty le %>")
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Dock = DockStyle.Fill
        Label5.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(3, 114)
        Label5.Name = "Label5"
        Label5.Size = New Size(83, 57)
        Label5.TabIndex = 7
        Label5.Text = "Quy tắc"
        Label5.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' GroupBox5
        ' 
        GroupBox5.Controls.Add(TableLayoutPanel4)
        GroupBox5.Dock = DockStyle.Fill
        GroupBox5.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold)
        GroupBox5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        GroupBox5.Location = New Point(1046, 3)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Size = New Size(363, 273)
        GroupBox5.TabIndex = 5
        GroupBox5.TabStop = False
        GroupBox5.Text = "5. Lệnh xử lý"
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TableLayoutPanel4.ColumnCount = 1
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel4.Controls.Add(Btn_BCtonghop, 0, 0)
        TableLayoutPanel4.Controls.Add(TableLayoutPanel14, 0, 1)
        TableLayoutPanel4.Controls.Add(TableLayoutPanel15, 0, 2)
        TableLayoutPanel4.Controls.Add(TableLayoutPanel16, 0, 3)
        TableLayoutPanel4.Location = New Point(3, 31)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 5
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 24F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 4F))
        TableLayoutPanel4.Size = New Size(357, 239)
        TableLayoutPanel4.TabIndex = 56
        ' 
        ' Btn_BCtonghop
        ' 
        Btn_BCtonghop.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_BCtonghop.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_BCtonghop.Cursor = Cursors.Hand
        Btn_BCtonghop.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_BCtonghop.ForeColor = Color.Blue
        Btn_BCtonghop.Location = New Point(3, 7)
        Btn_BCtonghop.Name = "Btn_BCtonghop"
        Btn_BCtonghop.Size = New Size(351, 42)
        Btn_BCtonghop.TabIndex = 19
        Btn_BCtonghop.Text = "Báo cáo tổng hợp"
        Btn_BCtonghop.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel14
        ' 
        TableLayoutPanel14.ColumnCount = 3
        TableLayoutPanel14.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel14.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 2.04081631F))
        TableLayoutPanel14.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel14.Controls.Add(Com_CachXL, 0, 0)
        TableLayoutPanel14.Controls.Add(Btn_trinhky, 2, 0)
        TableLayoutPanel14.Dock = DockStyle.Fill
        TableLayoutPanel14.Location = New Point(3, 60)
        TableLayoutPanel14.Name = "TableLayoutPanel14"
        TableLayoutPanel14.RowCount = 1
        TableLayoutPanel14.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel14.Size = New Size(351, 51)
        TableLayoutPanel14.TabIndex = 59
        ' 
        ' Com_CachXL
        ' 
        Com_CachXL.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_CachXL.DropDownStyle = ComboBoxStyle.DropDownList
        Com_CachXL.Font = New Font("Segoe UI", 10.9439993F)
        Com_CachXL.FormattingEnabled = True
        Com_CachXL.ItemHeight = 25
        Com_CachXL.Items.AddRange(New Object() {"Phương thức 1", "Phương thức 2"})
        Com_CachXL.Location = New Point(3, 9)
        Com_CachXL.Name = "Com_CachXL"
        Com_CachXL.Size = New Size(165, 33)
        Com_CachXL.TabIndex = 20
        ToolTip1.SetToolTip(Com_CachXL, "Phuong thuc 1 dung de xuat tep Trinh ky theo danh sach Loai 1, 2 3, 4; Phuong thuc 2 dung de xuat tep Trinh ky theo ty le %")
        ' 
        ' Btn_trinhky
        ' 
        Btn_trinhky.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_trinhky.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_trinhky.Cursor = Cursors.Hand
        Btn_trinhky.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_trinhky.ForeColor = Color.Blue
        Btn_trinhky.Location = New Point(181, 7)
        Btn_trinhky.Name = "Btn_trinhky"
        Btn_trinhky.Size = New Size(167, 36)
        Btn_trinhky.TabIndex = 21
        Btn_trinhky.Text = "Trình ký"
        Btn_trinhky.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel15
        ' 
        TableLayoutPanel15.ColumnCount = 3
        TableLayoutPanel15.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel15.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 2.04081631F))
        TableLayoutPanel15.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel15.Controls.Add(Com_LoaiXuat, 0, 0)
        TableLayoutPanel15.Controls.Add(Btn_Xuat_Phan_Loai, 2, 0)
        TableLayoutPanel15.Dock = DockStyle.Fill
        TableLayoutPanel15.Location = New Point(3, 117)
        TableLayoutPanel15.Name = "TableLayoutPanel15"
        TableLayoutPanel15.RowCount = 1
        TableLayoutPanel15.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel15.Size = New Size(351, 51)
        TableLayoutPanel15.TabIndex = 60
        ' 
        ' Com_LoaiXuat
        ' 
        Com_LoaiXuat.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_LoaiXuat.DropDownStyle = ComboBoxStyle.DropDownList
        Com_LoaiXuat.Font = New Font("Segoe UI", 10.9439993F)
        Com_LoaiXuat.FormattingEnabled = True
        Com_LoaiXuat.Items.AddRange(New Object() {"Loai 1", "Loai 2", "Loai 3", "Loai 4", "Chua PL"})
        Com_LoaiXuat.Location = New Point(3, 9)
        Com_LoaiXuat.Name = "Com_LoaiXuat"
        Com_LoaiXuat.Size = New Size(165, 33)
        Com_LoaiXuat.TabIndex = 22
        ' 
        ' Btn_Xuat_Phan_Loai
        ' 
        Btn_Xuat_Phan_Loai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Btn_Xuat_Phan_Loai.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_Xuat_Phan_Loai.Cursor = Cursors.Hand
        Btn_Xuat_Phan_Loai.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Btn_Xuat_Phan_Loai.ForeColor = Color.Blue
        Btn_Xuat_Phan_Loai.Location = New Point(181, 7)
        Btn_Xuat_Phan_Loai.Name = "Btn_Xuat_Phan_Loai"
        Btn_Xuat_Phan_Loai.Size = New Size(167, 36)
        Btn_Xuat_Phan_Loai.TabIndex = 23
        Btn_Xuat_Phan_Loai.Text = "Xuất phân loại"
        Btn_Xuat_Phan_Loai.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel16
        ' 
        TableLayoutPanel16.ColumnCount = 3
        TableLayoutPanel16.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel16.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 2.04081631F))
        TableLayoutPanel16.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel16.Controls.Add(Com_xembanin, 0, 0)
        TableLayoutPanel16.Controls.Add(Btn_xemvanban, 2, 0)
        TableLayoutPanel16.Dock = DockStyle.Fill
        TableLayoutPanel16.Location = New Point(3, 174)
        TableLayoutPanel16.Name = "TableLayoutPanel16"
        TableLayoutPanel16.RowCount = 1
        TableLayoutPanel16.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel16.Size = New Size(351, 51)
        TableLayoutPanel16.TabIndex = 61
        ' 
        ' TableLayoutPanel10
        ' 
        TableLayoutPanel10.ColumnCount = 3
        TableLayoutPanel10.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel10.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 98F))
        TableLayoutPanel10.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel10.Controls.Add(TableLayoutPanel19, 1, 0)
        TableLayoutPanel10.Dock = DockStyle.Fill
        TableLayoutPanel10.Location = New Point(3, 343)
        TableLayoutPanel10.Name = "TableLayoutPanel10"
        TableLayoutPanel10.RowCount = 1
        TableLayoutPanel10.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel10.Size = New Size(1412, 473)
        TableLayoutPanel10.TabIndex = 59
        ' 
        ' TableLayoutPanel19
        ' 
        TableLayoutPanel19.ColumnCount = 3
        TableLayoutPanel19.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 49F))
        TableLayoutPanel19.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel19.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel19.Controls.Add(ListBox1, 0, 1)
        TableLayoutPanel19.Controls.Add(ListBox2, 2, 1)
        TableLayoutPanel19.Controls.Add(Label13, 2, 0)
        TableLayoutPanel19.Controls.Add(Label9, 0, 0)
        TableLayoutPanel19.Dock = DockStyle.Fill
        TableLayoutPanel19.Location = New Point(17, 3)
        TableLayoutPanel19.Name = "TableLayoutPanel19"
        TableLayoutPanel19.RowCount = 2
        TableLayoutPanel19.RowStyles.Add(New RowStyle(SizeType.Percent, 6.57894754F))
        TableLayoutPanel19.RowStyles.Add(New RowStyle(SizeType.Percent, 93.42105F))
        TableLayoutPanel19.Size = New Size(1377, 467)
        TableLayoutPanel19.TabIndex = 0
        ' 
        ' ListBox1
        ' 
        ListBox1.Dock = DockStyle.Fill
        ListBox1.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ListBox1.ForeColor = Color.Blue
        ListBox1.FormattingEnabled = True
        ListBox1.ItemHeight = 25
        ListBox1.Location = New Point(3, 33)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(668, 431)
        ListBox1.TabIndex = 46
        ' 
        ' ListBox2
        ' 
        ListBox2.Dock = DockStyle.Fill
        ListBox2.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ListBox2.ForeColor = Color.Blue
        ListBox2.FormattingEnabled = True
        ListBox2.ItemHeight = 25
        ListBox2.Location = New Point(690, 33)
        ListBox2.Name = "ListBox2"
        ListBox2.Size = New Size(684, 431)
        ListBox2.TabIndex = 47
        ' 
        ' Label13
        ' 
        Label13.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold)
        Label13.ForeColor = Color.Red
        Label13.Location = New Point(690, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(684, 30)
        Label13.TabIndex = 48
        Label13.Text = "7. Thông số thiết lập"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label9
        ' 
        Label9.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold)
        Label9.ForeColor = Color.Red
        Label9.Location = New Point(3, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(668, 30)
        Label9.TabIndex = 8
        Label9.Text = "6. Trạng thái hệ thống"
        Label9.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' TableLayoutPanel12
        ' 
        TableLayoutPanel12.ColumnCount = 11
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 5.134881F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.6090984F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.908151F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.990815043F))
        TableLayoutPanel12.Controls.Add(Label33, 8, 0)
        TableLayoutPanel12.Controls.Add(Label16, 6, 0)
        TableLayoutPanel12.Controls.Add(Text_trangthaics1, 5, 0)
        TableLayoutPanel12.Controls.Add(Label34, 4, 0)
        TableLayoutPanel12.Controls.Add(Text_trangthaics3, 7, 0)
        TableLayoutPanel12.Controls.Add(Text_trangthaics2, 9, 0)
        TableLayoutPanel12.Controls.Add(Label4, 3, 0)
        TableLayoutPanel12.Dock = DockStyle.Fill
        TableLayoutPanel12.Location = New Point(3, 853)
        TableLayoutPanel12.Name = "TableLayoutPanel12"
        TableLayoutPanel12.RowCount = 1
        TableLayoutPanel12.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel12.Size = New Size(1412, 40)
        TableLayoutPanel12.TabIndex = 60
        ' 
        ' Label33
        ' 
        Label33.Anchor = AnchorStyles.None
        Label33.AutoSize = True
        Label33.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label33.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label33.Location = New Point(1145, 7)
        Label33.Name = "Label33"
        Label33.Size = New Size(73, 25)
        Label33.TabIndex = 36
        Label33.Text = "CSDL 3"
        Label33.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label16
        ' 
        Label16.Anchor = AnchorStyles.None
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label16.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label16.Location = New Point(867, 7)
        Label16.Name = "Label16"
        Label16.Size = New Size(73, 25)
        Label16.TabIndex = 39
        Label16.Text = "CSDL 2"
        Label16.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Text_trangthaics1
        ' 
        Text_trangthaics1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_trangthaics1.Cursor = Cursors.Hand
        Text_trangthaics1.Font = New Font("Segoe UI", 10.9439993F)
        Text_trangthaics1.Location = New Point(698, 3)
        Text_trangthaics1.Name = "Text_trangthaics1"
        Text_trangthaics1.Size = New Size(133, 33)
        Text_trangthaics1.TabIndex = 37
        Text_trangthaics1.TextAlign = HorizontalAlignment.Center
        ToolTip1.SetToolTip(Text_trangthaics1, "Co so du lieu access chinh")
        ' 
        ' Label34
        ' 
        Label34.Anchor = AnchorStyles.None
        Label34.AutoSize = True
        Label34.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label34.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label34.Location = New Point(590, 7)
        Label34.Name = "Label34"
        Label34.Size = New Size(70, 25)
        Label34.TabIndex = 35
        Label34.Text = "CSDL 1"
        Label34.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Text_trangthaics3
        ' 
        Text_trangthaics3.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_trangthaics3.Cursor = Cursors.Hand
        Text_trangthaics3.Font = New Font("Segoe UI", 10.9439993F)
        Text_trangthaics3.Location = New Point(976, 3)
        Text_trangthaics3.Name = "Text_trangthaics3"
        Text_trangthaics3.Size = New Size(133, 33)
        Text_trangthaics3.TabIndex = 40
        Text_trangthaics3.TextAlign = HorizontalAlignment.Center
        ToolTip1.SetToolTip(Text_trangthaics3, "Co so du lieu access phu")
        ' 
        ' Text_trangthaics2
        ' 
        Text_trangthaics2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_trangthaics2.Cursor = Cursors.Hand
        Text_trangthaics2.Font = New Font("Segoe UI", 10.9439993F)
        Text_trangthaics2.Location = New Point(1254, 3)
        Text_trangthaics2.Name = "Text_trangthaics2"
        Text_trangthaics2.Size = New Size(133, 33)
        Text_trangthaics2.TabIndex = 38
        Text_trangthaics2.TextAlign = HorizontalAlignment.Center
        ToolTip1.SetToolTip(Text_trangthaics2, "Co so du lieu excel, Chu y gia tri False, ban phai dong Excel truoc khi he thong xu ly lenh khac")
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.None
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label4.Location = New Point(365, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(176, 40)
        Label4.TabIndex = 41
        Label4.Text = "Trạng thái cơ sở dữ liệu"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TableLayoutPanel13
        ' 
        TableLayoutPanel13.ColumnCount = 3
        TableLayoutPanel13.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel13.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 98F))
        TableLayoutPanel13.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel13.Controls.Add(ProgressBar1, 1, 0)
        TableLayoutPanel13.Dock = DockStyle.Fill
        TableLayoutPanel13.Location = New Point(3, 822)
        TableLayoutPanel13.Name = "TableLayoutPanel13"
        TableLayoutPanel13.RowCount = 1
        TableLayoutPanel13.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel13.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel13.Size = New Size(1412, 25)
        TableLayoutPanel13.TabIndex = 61
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Dock = DockStyle.Fill
        ProgressBar1.Location = New Point(17, 3)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(1377, 19)
        ProgressBar1.TabIndex = 45
        ' 
        ' TableLayoutPanel6
        ' 
        TableLayoutPanel6.ColumnCount = 5
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.918119967F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 4.390935F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 44.75921F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 3.68271947F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46.1756363F))
        TableLayoutPanel6.Controls.Add(PictureBox1, 1, 0)
        TableLayoutPanel6.Controls.Add(PictureBox2, 3, 0)
        TableLayoutPanel6.Dock = DockStyle.Fill
        TableLayoutPanel6.Location = New Point(3, 288)
        TableLayoutPanel6.Name = "TableLayoutPanel6"
        TableLayoutPanel6.RowCount = 1
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel6.Size = New Size(1412, 49)
        TableLayoutPanel6.TabIndex = 62
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Cursor = Cursors.Hand
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.Image = My.Resources.Resources.PC_removebg_preview1
        PictureBox1.Location = New Point(15, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(56, 43)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 62
        PictureBox1.TabStop = False
        ToolTip1.SetToolTip(PictureBox1, "Phan mem phan loai thi dua Vi ANTQ, viet boi TrungKien, hoan thanh thang 5/2025")
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Cursor = Cursors.Hand
        PictureBox2.Dock = DockStyle.Fill
        PictureBox2.Image = My.Resources.Resources.kisspng_microsoft_excel_computer_icons_microsoft_office_cl_5b090928c9e9401
        PictureBox2.Location = New Point(709, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(46, 43)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 63
        PictureBox2.TabStop = False
        ToolTip1.SetToolTip(PictureBox2, "Truy cap vao tep excel cua he thong")
        ' 
        ' TrangChu
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        ClientSize = New Size(1418, 896)
        Controls.Add(TableLayoutPanel5)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "TrangChu"
        Text = "PHẦN MỀM PHÂN LOẠI THI ĐUA VÌ ANTQ"
        TableLayoutPanel5.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
        TableLayoutPanel20.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        TableLayoutPanel8.ResumeLayout(False)
        TableLayoutPanel18.ResumeLayout(False)
        TableLayoutPanel18.PerformLayout()
        TableLayoutPanel7.ResumeLayout(False)
        TableLayoutPanel7.PerformLayout()
        TableLayoutPanel17.ResumeLayout(False)
        TableLayoutPanel17.PerformLayout()
        GroupBox1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel11.ResumeLayout(False)
        TableLayoutPanel11.PerformLayout()
        TableLayoutPanel9.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        GroupBox5.ResumeLayout(False)
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel14.ResumeLayout(False)
        TableLayoutPanel15.ResumeLayout(False)
        TableLayoutPanel16.ResumeLayout(False)
        TableLayoutPanel10.ResumeLayout(False)
        TableLayoutPanel19.ResumeLayout(False)
        TableLayoutPanel19.PerformLayout()
        TableLayoutPanel12.ResumeLayout(False)
        TableLayoutPanel12.PerformLayout()
        TableLayoutPanel13.ResumeLayout(False)
        TableLayoutPanel6.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Btn_xemvanban As Button
    Friend WithEvents Com_xembanin As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label22 As Label
    Friend WithEvents Com_ambao As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Com_quytac As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Com_phanloaid2 As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Com_chucvu As ComboBox
    Friend WithEvents Com_chihuyd As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents Text_trangthaics2 As TextBox
    Friend WithEvents Text_trangthaics1 As TextBox
    Friend WithEvents Label33 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel10 As TableLayoutPanel
    Friend WithEvents Label16 As Label
    Friend WithEvents Text_trangthaics3 As TextBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Btn_luuthongtin As Button
    Friend WithEvents Btn_trinhky As Button
    Friend WithEvents Btn_BCtonghop As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents Label12 As Label
    Friend WithEvents Text_loai1 As TextBox
    Friend WithEvents Text_loai3 As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Text_loai2 As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel11 As TableLayoutPanel
    Friend WithEvents CheckBox_1 As CheckBox
    Friend WithEvents Com_ngay As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Com_chucvuCom_diadiem As ComboBox
    Friend WithEvents Com_nam As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Com_KhaiBaoDiaDiem As ComboBox
    Friend WithEvents Com_LoaiXuat As ComboBox
    Friend WithEvents Btn_Xuat_Phan_Loai As Button
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents Btn_Refresh As Button
    Friend WithEvents Btn_kiemtra As Button
    Friend WithEvents But_maytinh As Button
    Friend WithEvents Btn_xuattep As Button
    Friend WithEvents Com_CachXL As ComboBox
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents Com_thang As ComboBox
    Friend WithEvents TableLayoutPanel12 As TableLayoutPanel
    Friend WithEvents Label4 As Label
    Friend WithEvents TableLayoutPanel13 As TableLayoutPanel
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents TableLayoutPanel14 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel15 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel16 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel17 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel18 As TableLayoutPanel
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents TableLayoutPanel19 As TableLayoutPanel
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents ListBox2 As ListBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents TableLayoutPanel20 As TableLayoutPanel
    Friend WithEvents PictureBox2 As PictureBox
End Class
