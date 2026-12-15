<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form22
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form22))
        TableLayoutPanel1 = New TableLayoutPanel()
        DataGridView1 = New DataGridView()
        TableLayoutPanel3 = New TableLayoutPanel()
        Label5 = New Label()
        Btn_xuatfileexcel = New Button()
        Btn_XoaDoiTuong = New Button()
        Btn_addnam = New Button()
        Com_namtk = New ComboBox()
        TableLayoutPanel2 = New TableLayoutPanel()
        Label3 = New Label()
        Label2 = New Label()
        TableLayoutPanel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(DataGridView1, 0, 2)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 3)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 5
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 1.99854445F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 6.120544F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 85.81251F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.21193171F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 1.8564707F))
        TableLayoutPanel1.Size = New Size(1386, 786)
        TableLayoutPanel1.TabIndex = 1
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(3, 66)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 53
        DataGridView1.Size = New Size(1380, 668)
        DataGridView1.TabIndex = 0
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 7
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 13.9194145F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.6520147F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.2857141F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.2857141F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.2857141F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.2857141F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.2857141F))
        TableLayoutPanel3.Controls.Add(Label5, 0, 0)
        TableLayoutPanel3.Controls.Add(Btn_xuatfileexcel, 6, 0)
        TableLayoutPanel3.Controls.Add(Btn_XoaDoiTuong, 5, 0)
        TableLayoutPanel3.Controls.Add(Btn_addnam, 4, 0)
        TableLayoutPanel3.Controls.Add(Com_namtk, 1, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 18)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.Size = New Size(1380, 42)
        TableLayoutPanel3.TabIndex = 4
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.None
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(21, 8)
        Label5.Name = "Label5"
        Label5.Size = New Size(150, 25)
        Label5.TabIndex = 5
        Label5.Text = "Đơn vị tìm kiếm"
        ' 
        ' Btn_xuatfileexcel
        ' 
        Btn_xuatfileexcel.Dock = DockStyle.Fill
        Btn_xuatfileexcel.Font = New Font("Segoe UI", 9.792F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_xuatfileexcel.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_xuatfileexcel.Location = New Point(1185, 3)
        Btn_xuatfileexcel.Name = "Btn_xuatfileexcel"
        Btn_xuatfileexcel.Size = New Size(192, 36)
        Btn_xuatfileexcel.TabIndex = 6
        Btn_xuatfileexcel.Text = "Xuất file Excel"
        Btn_xuatfileexcel.UseVisualStyleBackColor = True
        ' 
        ' Btn_XoaDoiTuong
        ' 
        Btn_XoaDoiTuong.Dock = DockStyle.Fill
        Btn_XoaDoiTuong.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_XoaDoiTuong.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_XoaDoiTuong.Location = New Point(988, 3)
        Btn_XoaDoiTuong.Name = "Btn_XoaDoiTuong"
        Btn_XoaDoiTuong.Size = New Size(191, 36)
        Btn_XoaDoiTuong.TabIndex = 4
        Btn_XoaDoiTuong.Text = "❌ &Xóa"
        Btn_XoaDoiTuong.UseVisualStyleBackColor = True
        ' 
        ' Btn_addnam
        ' 
        Btn_addnam.Dock = DockStyle.Fill
        Btn_addnam.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_addnam.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_addnam.Location = New Point(791, 3)
        Btn_addnam.Name = "Btn_addnam"
        Btn_addnam.Size = New Size(191, 36)
        Btn_addnam.TabIndex = 5
        Btn_addnam.Text = "&Thêm"
        Btn_addnam.UseVisualStyleBackColor = True
        ' 
        ' Com_namtk
        ' 
        Com_namtk.Anchor = AnchorStyles.None
        Com_namtk.DropDownStyle = ComboBoxStyle.DropDownList
        Com_namtk.FormattingEnabled = True
        Com_namtk.Location = New Point(195, 6)
        Com_namtk.Name = "Com_namtk"
        Com_namtk.Size = New Size(196, 29)
        Com_namtk.TabIndex = 7
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel2.Controls.Add(Label3, 1, 0)
        TableLayoutPanel2.Controls.Add(Label2, 0, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 740)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.Size = New Size(1380, 27)
        TableLayoutPanel2.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.None
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(1035, 2)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 23)
        Label3.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.None
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(345, 2)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 23)
        Label2.TabIndex = 0
        ' 
        ' Form22
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1386, 786)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form22"
        Text = "THỐNG KÊ KẾT QUẢ THI ĐUA CÁC ĐƠN VỊ TRỰC THUỘC"
        TableLayoutPanel1.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Btn_xoanam As Button
    Friend WithEvents Btn_adddonvi As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Com_donvitk As ComboBox
    Friend WithEvents Btn_xuatfileexcel As Button
    Friend WithEvents Btn_XoaDoiTuong As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Btn_addnam As Button
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Com_namtk As ComboBox
End Class
