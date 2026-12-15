<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form18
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form18))
        TableLayoutPanel1 = New TableLayoutPanel()
        LabelTQS = New Label()
        Label1 = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        GroupBox1 = New GroupBox()
        TableLayoutPanel3 = New TableLayoutPanel()
        Label4 = New Label()
        Com_tinhtrang = New ComboBox()
        Label5 = New Label()
        Label6 = New Label()
        BtnXoaTimKiem = New Button()
        Txt_hovatentk = New TextBox()
        Com_donvitk = New ComboBox()
        GroupBox2 = New GroupBox()
        TableLayoutPanel4 = New TableLayoutPanel()
        BtnScrollLeft = New Button()
        BtnScrollRight = New Button()
        Btn_luutru = New Button()
        Btn_XoaDoiTuong = New Button()
        Btn_DeleteAll = New Button()
        Btn_xuatfileexcel = New Button()
        DataGridView1 = New DataGridView()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        GroupBox1.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        GroupBox2.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(LabelTQS, 0, 4)
        TableLayoutPanel1.Controls.Add(Label1, 0, 0)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 1)
        TableLayoutPanel1.Controls.Add(DataGridView1, 0, 3)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 5
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 5.91609573F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 23.2166023F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 0.9852217F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 66.79637F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 3.00309443F))
        TableLayoutPanel1.Size = New Size(1432, 771)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' LabelTQS
        ' 
        LabelTQS.AutoSize = True
        LabelTQS.Dock = DockStyle.Fill
        LabelTQS.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LabelTQS.ForeColor = Color.Blue
        LabelTQS.Location = New Point(3, 746)
        LabelTQS.Name = "LabelTQS"
        LabelTQS.Size = New Size(1426, 25)
        LabelTQS.TabIndex = 6
        LabelTQS.Text = "*"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Label1.Dock = DockStyle.Fill
        Label1.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Blue
        Label1.Location = New Point(3, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(1426, 45)
        Label1.TabIndex = 1
        Label1.Text = "THỐNG KÊ CÔNG TÁC THI ĐUA THEO THÁNG"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 41.7251053F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 23.0014019F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35.2033653F))
        TableLayoutPanel2.Controls.Add(GroupBox1, 0, 0)
        TableLayoutPanel2.Controls.Add(GroupBox2, 2, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 48)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(1426, 173)
        TableLayoutPanel2.TabIndex = 3
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TableLayoutPanel3)
        GroupBox1.Dock = DockStyle.Fill
        GroupBox1.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        GroupBox1.ForeColor = Color.Red
        GroupBox1.Location = New Point(3, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(589, 167)
        GroupBox1.TabIndex = 4
        GroupBox1.TabStop = False
        GroupBox1.Text = "Tìm kiếm"
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 3
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20F))
        TableLayoutPanel3.Controls.Add(Label4, 0, 0)
        TableLayoutPanel3.Controls.Add(Com_tinhtrang, 1, 2)
        TableLayoutPanel3.Controls.Add(Label5, 0, 1)
        TableLayoutPanel3.Controls.Add(Label6, 0, 2)
        TableLayoutPanel3.Controls.Add(BtnXoaTimKiem, 2, 0)
        TableLayoutPanel3.Controls.Add(Txt_hovatentk, 1, 0)
        TableLayoutPanel3.Controls.Add(Com_donvitk, 1, 1)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 29)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 3
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel3.Size = New Size(583, 135)
        TableLayoutPanel3.TabIndex = 0
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label4.Location = New Point(79, 10)
        Label4.Name = "Label4"
        Label4.Size = New Size(151, 25)
        Label4.TabIndex = 4
        Label4.Text = "Họ tên tìm kiếm"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Com_tinhtrang
        ' 
        Com_tinhtrang.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_tinhtrang.FormattingEnabled = True
        Com_tinhtrang.Items.AddRange(New Object() {"Đang công tác", "Chuyển công tác"})
        Com_tinhtrang.Location = New Point(236, 98)
        Com_tinhtrang.Name = "Com_tinhtrang"
        Com_tinhtrang.Size = New Size(227, 33)
        Com_tinhtrang.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Right
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(80, 55)
        Label5.Name = "Label5"
        Label5.Size = New Size(150, 25)
        Label5.TabIndex = 5
        Label5.Text = "Đơn vị tìm kiếm"
        Label5.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.Right
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label6.Location = New Point(130, 100)
        Label6.Name = "Label6"
        Label6.Size = New Size(100, 25)
        Label6.TabIndex = 5
        Label6.Text = "Tình trạng"
        Label6.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' BtnXoaTimKiem
        ' 
        BtnXoaTimKiem.Anchor = AnchorStyles.Left
        BtnXoaTimKiem.BackColor = Color.White
        BtnXoaTimKiem.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnXoaTimKiem.ForeColor = Color.Red
        BtnXoaTimKiem.Location = New Point(469, 6)
        BtnXoaTimKiem.Name = "BtnXoaTimKiem"
        BtnXoaTimKiem.Size = New Size(58, 32)
        BtnXoaTimKiem.TabIndex = 5
        BtnXoaTimKiem.Text = "X"
        BtnXoaTimKiem.UseVisualStyleBackColor = False
        ' 
        ' Txt_hovatentk
        ' 
        Txt_hovatentk.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Txt_hovatentk.Location = New Point(236, 6)
        Txt_hovatentk.Name = "Txt_hovatentk"
        Txt_hovatentk.Size = New Size(227, 33)
        Txt_hovatentk.TabIndex = 2
        ' 
        ' Com_donvitk
        ' 
        Com_donvitk.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_donvitk.FormattingEnabled = True
        Com_donvitk.Items.AddRange(New Object() {"BCH", "TTM,D2", "TCT,D2", "THC,D2", "C1,D2", "C2,D2", "C3,D2", "CCG,D2"})
        Com_donvitk.Location = New Point(236, 53)
        Com_donvitk.Name = "Com_donvitk"
        Com_donvitk.Size = New Size(227, 33)
        Com_donvitk.TabIndex = 3
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TableLayoutPanel4)
        GroupBox2.Dock = DockStyle.Fill
        GroupBox2.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        GroupBox2.ForeColor = Color.Red
        GroupBox2.Location = New Point(926, 3)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(497, 167)
        GroupBox2.TabIndex = 5
        GroupBox2.TabStop = False
        GroupBox2.Text = "Nút chức năng"
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 2
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel4.Controls.Add(BtnScrollLeft, 0, 2)
        TableLayoutPanel4.Controls.Add(BtnScrollRight, 1, 2)
        TableLayoutPanel4.Controls.Add(Btn_luutru, 0, 1)
        TableLayoutPanel4.Controls.Add(Btn_XoaDoiTuong, 1, 1)
        TableLayoutPanel4.Controls.Add(Btn_DeleteAll, 1, 0)
        TableLayoutPanel4.Controls.Add(Btn_xuatfileexcel, 0, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(3, 29)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 3
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel4.Size = New Size(491, 135)
        TableLayoutPanel4.TabIndex = 0
        ' 
        ' BtnScrollLeft
        ' 
        BtnScrollLeft.Dock = DockStyle.Fill
        BtnScrollLeft.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnScrollLeft.ForeColor = Color.Green
        BtnScrollLeft.Location = New Point(3, 93)
        BtnScrollLeft.Name = "BtnScrollLeft"
        BtnScrollLeft.Size = New Size(239, 39)
        BtnScrollLeft.TabIndex = 5
        BtnScrollLeft.Text = "<<"
        BtnScrollLeft.UseVisualStyleBackColor = True
        ' 
        ' BtnScrollRight
        ' 
        BtnScrollRight.Dock = DockStyle.Fill
        BtnScrollRight.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnScrollRight.ForeColor = Color.Green
        BtnScrollRight.Location = New Point(248, 93)
        BtnScrollRight.Name = "BtnScrollRight"
        BtnScrollRight.Size = New Size(240, 39)
        BtnScrollRight.TabIndex = 6
        BtnScrollRight.Text = ">> "
        BtnScrollRight.UseVisualStyleBackColor = True
        ' 
        ' Btn_luutru
        ' 
        Btn_luutru.Dock = DockStyle.Fill
        Btn_luutru.Font = New Font("Segoe UI", 9.792F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_luutru.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_luutru.Location = New Point(3, 48)
        Btn_luutru.Name = "Btn_luutru"
        Btn_luutru.Size = New Size(239, 39)
        Btn_luutru.TabIndex = 0
        Btn_luutru.Text = "Lưu data năm"
        Btn_luutru.UseVisualStyleBackColor = True
        ' 
        ' Btn_XoaDoiTuong
        ' 
        Btn_XoaDoiTuong.Dock = DockStyle.Fill
        Btn_XoaDoiTuong.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_XoaDoiTuong.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_XoaDoiTuong.Location = New Point(248, 48)
        Btn_XoaDoiTuong.Name = "Btn_XoaDoiTuong"
        Btn_XoaDoiTuong.Size = New Size(240, 39)
        Btn_XoaDoiTuong.TabIndex = 4
        Btn_XoaDoiTuong.Text = "❌ Xóa"
        Btn_XoaDoiTuong.UseVisualStyleBackColor = True
        ' 
        ' Btn_DeleteAll
        ' 
        Btn_DeleteAll.Dock = DockStyle.Fill
        Btn_DeleteAll.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_DeleteAll.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_DeleteAll.Location = New Point(248, 3)
        Btn_DeleteAll.Name = "Btn_DeleteAll"
        Btn_DeleteAll.Size = New Size(240, 39)
        Btn_DeleteAll.TabIndex = 4
        Btn_DeleteAll.Text = "Xóa tất cả"
        Btn_DeleteAll.UseVisualStyleBackColor = True
        ' 
        ' Btn_xuatfileexcel
        ' 
        Btn_xuatfileexcel.Dock = DockStyle.Fill
        Btn_xuatfileexcel.Font = New Font("Segoe UI", 9.792F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_xuatfileexcel.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_xuatfileexcel.Location = New Point(3, 3)
        Btn_xuatfileexcel.Name = "Btn_xuatfileexcel"
        Btn_xuatfileexcel.Size = New Size(239, 39)
        Btn_xuatfileexcel.TabIndex = 6
        Btn_xuatfileexcel.Text = "Xuất tệp Excel"
        Btn_xuatfileexcel.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(3, 234)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 53
        DataGridView1.Size = New Size(1426, 509)
        DataGridView1.TabIndex = 0
        ' 
        ' Form18
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightCyan
        ClientSize = New Size(1432, 771)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form18"
        Text = "THỐNG KÊ THI ĐUA"
        WindowState = FormWindowState.Maximized
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        GroupBox2.ResumeLayout(False)
        TableLayoutPanel4.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Txt_hovatentk As TextBox
    Friend WithEvents Com_donvitk As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Com_tinhtrang As ComboBox
    Friend WithEvents BtnXoaTimKiem As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Btn_luutru As Button
    Friend WithEvents Btn_XoaDoiTuong As Button
    Friend WithEvents Btn_DeleteAll As Button
    Friend WithEvents Btn_xuatfileexcel As Button
    Friend WithEvents BtnScrollLeft As Button
    Friend WithEvents BtnScrollRight As Button
    'Friend WithEvents Label2 As Label
    Friend WithEvents LabelTQS As Label
End Class
