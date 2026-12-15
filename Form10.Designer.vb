<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form10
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form10))
        ListBox1 = New ListBox()
        Lab_sodong = New Label()
        Btn_XoaTep = New Button()
        Com_kiemtra = New ComboBox()
        Label5 = New Label()
        Label4 = New Label()
        Com_lietke = New ComboBox()
        Label3 = New Label()
        ComboBox1 = New ComboBox()
        Text_ngaythangnam = New TextBox()
        Label2 = New Label()
        Text_thu = New TextBox()
        Label1 = New Label()
        Btn_Thoat = New Button()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        Label6 = New Label()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' ListBox1
        ' 
        ListBox1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        ListBox1.Dock = DockStyle.Fill
        ListBox1.Font = New Font("Courier New", 10.9439993F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ListBox1.ForeColor = Color.Navy
        ListBox1.FormattingEnabled = True
        ListBox1.ItemHeight = 21
        ListBox1.Location = New Point(17, 108)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(1424, 603)
        ListBox1.TabIndex = 0
        ' 
        ' Lab_sodong
        ' 
        Lab_sodong.AutoSize = True
        Lab_sodong.Dock = DockStyle.Left
        Lab_sodong.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Lab_sodong.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Lab_sodong.Location = New Point(17, 714)
        Lab_sodong.Name = "Lab_sodong"
        Lab_sodong.Size = New Size(20, 26)
        Lab_sodong.TabIndex = 13
        Lab_sodong.Text = "*"
        ' 
        ' Btn_XoaTep
        ' 
        Btn_XoaTep.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Btn_XoaTep.Dock = DockStyle.Fill
        Btn_XoaTep.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btn_XoaTep.ForeColor = Color.Blue
        Btn_XoaTep.Location = New Point(800, 3)
        Btn_XoaTep.Name = "Btn_XoaTep"
        Btn_XoaTep.Size = New Size(291, 23)
        Btn_XoaTep.TabIndex = 12
        Btn_XoaTep.Text = "⚠️ Xóa nhật ký"
        Btn_XoaTep.UseVisualStyleBackColor = False
        ' 
        ' Com_kiemtra
        ' 
        Com_kiemtra.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Com_kiemtra.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Com_kiemtra.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Com_kiemtra.FormattingEnabled = True
        Com_kiemtra.Location = New Point(1227, 3)
        Com_kiemtra.Name = "Com_kiemtra"
        Com_kiemtra.Size = New Size(194, 30)
        Com_kiemtra.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Right
        Label5.AutoSize = True
        Label5.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Red
        Label5.Location = New Point(1121, 3)
        Label5.Name = "Label5"
        Label5.Size = New Size(100, 22)
        Label5.TabIndex = 10
        Label5.Text = "Tài khoản"
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Red
        Label4.Location = New Point(664, 3)
        Label4.Name = "Label4"
        Label4.Size = New Size(130, 22)
        Label4.TabIndex = 9
        Label4.Text = "Chọn nhật ký"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Com_lietke
        ' 
        Com_lietke.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Com_lietke.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Com_lietke.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Com_lietke.FormattingEnabled = True
        Com_lietke.Location = New Point(800, 3)
        Com_lietke.Name = "Com_lietke"
        Com_lietke.Size = New Size(290, 30)
        Com_lietke.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Red
        Label3.Location = New Point(25, 3)
        Label3.Name = "Label3"
        Label3.Size = New Size(170, 22)
        Label3.TabIndex = 7
        Label3.Text = "Ngôn ngữ ghi Log"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        ComboBox1.Dock = DockStyle.Fill
        ComboBox1.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(201, 3)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(263, 30)
        ComboBox1.TabIndex = 6
        ' 
        ' Text_ngaythangnam
        ' 
        Text_ngaythangnam.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Text_ngaythangnam.Dock = DockStyle.Fill
        Text_ngaythangnam.Font = New Font("Courier New", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        Text_ngaythangnam.Location = New Point(526, 3)
        Text_ngaythangnam.Name = "Text_ngaythangnam"
        Text_ngaythangnam.Size = New Size(173, 29)
        Text_ngaythangnam.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Red
        Label2.Location = New Point(470, 3)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 22)
        Label2.TabIndex = 4
        Label2.Text = "ngày"
        ' 
        ' Text_thu
        ' 
        Text_thu.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Text_thu.Dock = DockStyle.Fill
        Text_thu.Font = New Font("Courier New", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        Text_thu.Location = New Point(200, 3)
        Text_thu.Name = "Text_thu"
        Text_thu.Size = New Size(262, 29)
        Text_thu.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(154, 3)
        Label1.Name = "Label1"
        Label1.Size = New Size(40, 22)
        Label1.TabIndex = 2
        Label1.Text = "Thứ"
        ' 
        ' Btn_Thoat
        ' 
        Btn_Thoat.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Btn_Thoat.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Btn_Thoat.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btn_Thoat.ForeColor = Color.Blue
        Btn_Thoat.Location = New Point(1227, 3)
        Btn_Thoat.Name = "Btn_Thoat"
        Btn_Thoat.Size = New Size(194, 23)
        Btn_Thoat.TabIndex = 1
        Btn_Thoat.Text = ChrW(9211) & " Đóng"
        Btn_Thoat.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.BackColor = Color.LightSteelBlue
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 98F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel1.Controls.Add(ListBox1, 1, 3)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 1, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 1, 2)
        TableLayoutPanel1.Controls.Add(Label6, 1, 0)
        TableLayoutPanel1.Controls.Add(Lab_sodong, 1, 4)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 5
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.77852F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.77852F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.77852F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 82.36246F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 3.3019855F))
        TableLayoutPanel1.Size = New Size(1460, 740)
        TableLayoutPanel1.TabIndex = 2
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TableLayoutPanel2.ColumnCount = 6
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.3326149F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 57.6673851F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 330F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 296F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 131F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 199F))
        TableLayoutPanel2.Controls.Add(Label3, 0, 0)
        TableLayoutPanel2.Controls.Add(Com_lietke, 3, 0)
        TableLayoutPanel2.Controls.Add(Label5, 4, 0)
        TableLayoutPanel2.Controls.Add(Com_kiemtra, 5, 0)
        TableLayoutPanel2.Controls.Add(Label4, 2, 0)
        TableLayoutPanel2.Controls.Add(ComboBox1, 1, 0)
        TableLayoutPanel2.Location = New Point(17, 38)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.Size = New Size(1424, 29)
        TableLayoutPanel2.TabIndex = 1
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 8
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.365593F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 57.634407F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 58F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 179F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 95F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 297F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 199F))
        TableLayoutPanel3.Controls.Add(Label1, 0, 0)
        TableLayoutPanel3.Controls.Add(Btn_Thoat, 7, 0)
        TableLayoutPanel3.Controls.Add(Btn_XoaTep, 5, 0)
        TableLayoutPanel3.Controls.Add(Text_thu, 1, 0)
        TableLayoutPanel3.Controls.Add(Text_ngaythangnam, 3, 0)
        TableLayoutPanel3.Controls.Add(Label2, 2, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(17, 73)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel3.Size = New Size(1424, 29)
        TableLayoutPanel3.TabIndex = 2
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label6.Location = New Point(17, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(190, 31)
        Label6.TabIndex = 0
        Label6.Text = "Nhật ký hệ thống"
        ' 
        ' Form10
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1460, 740)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form10"
        Text = "Log_system"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Btn_Thoat As Button
    Friend WithEvents Text_thu As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Text_ngaythangnam As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Com_lietke As ComboBox
    Friend WithEvents Com_kiemtra As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Btn_XoaTep As Button
    Friend WithEvents Lab_sodong As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label6 As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
End Class
