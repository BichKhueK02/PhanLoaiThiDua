<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DanhSachGiayKhen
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DanhSachGiayKhen))
        DataGridView1 = New DataGridView()
        TableLayoutPanel1 = New TableLayoutPanel()
        GroupBox1 = New GroupBox()
        TableLayoutPanel3 = New TableLayoutPanel()
        BtnSuaGiayKhen = New Button()
        GroupBox9 = New GroupBox()
        txtNgayCap = New TextBox()
        GroupBox5 = New GroupBox()
        txtSoQuyetDinh = New TextBox()
        GroupBox10 = New GroupBox()
        txtCuaDonVi = New TextBox()
        GroupBox7 = New GroupBox()
        cboLoaiGiayKhen = New ComboBox()
        GroupBox8 = New GroupBox()
        txtDonVi = New TextBox()
        BtnThemGiayKhen = New Button()
        BtnXoaGiayKhen = New Button()
        GroupBox2 = New GroupBox()
        txtHoTen = New TextBox()
        GroupBox3 = New GroupBox()
        txtSoHieu = New TextBox()
        GroupBox4 = New GroupBox()
        txtGhiChu = New TextBox()
        GroupBox11 = New GroupBox()
        txtVeViec = New TextBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        GroupBox9.SuspendLayout()
        GroupBox5.SuspendLayout()
        GroupBox10.SuspendLayout()
        GroupBox7.SuspendLayout()
        GroupBox8.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox11.SuspendLayout()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(3, 312)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 53
        DataGridView1.Size = New Size(1413, 291)
        DataGridView1.TabIndex = 0
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(GroupBox1, 0, 0)
        TableLayoutPanel1.Controls.Add(DataGridView1, 0, 1)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 48F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 2F))
        TableLayoutPanel1.Size = New Size(1419, 619)
        TableLayoutPanel1.TabIndex = 1
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TableLayoutPanel3)
        GroupBox1.Dock = DockStyle.Fill
        GroupBox1.Font = New Font("Segoe UI", 9.792F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.Blue
        GroupBox1.Location = New Point(3, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1413, 303)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        GroupBox1.Text = "Thêm mới hình thức khen thưởng"
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 4
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel3.Controls.Add(BtnSuaGiayKhen, 1, 2)
        TableLayoutPanel3.Controls.Add(GroupBox9, 1, 1)
        TableLayoutPanel3.Controls.Add(GroupBox5, 0, 1)
        TableLayoutPanel3.Controls.Add(GroupBox10, 2, 1)
        TableLayoutPanel3.Controls.Add(GroupBox7, 3, 0)
        TableLayoutPanel3.Controls.Add(GroupBox8, 2, 0)
        TableLayoutPanel3.Controls.Add(BtnThemGiayKhen, 2, 2)
        TableLayoutPanel3.Controls.Add(BtnXoaGiayKhen, 3, 2)
        TableLayoutPanel3.Controls.Add(GroupBox2, 0, 0)
        TableLayoutPanel3.Controls.Add(GroupBox3, 1, 0)
        TableLayoutPanel3.Controls.Add(GroupBox4, 0, 2)
        TableLayoutPanel3.Controls.Add(GroupBox11, 3, 1)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TableLayoutPanel3.Location = New Point(3, 26)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 4
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 30F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 30F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 30F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 10F))
        TableLayoutPanel3.Size = New Size(1407, 274)
        TableLayoutPanel3.TabIndex = 0
        ' 
        ' BtnSuaGiayKhen
        ' 
        BtnSuaGiayKhen.Anchor = AnchorStyles.None
        BtnSuaGiayKhen.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        BtnSuaGiayKhen.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        BtnSuaGiayKhen.Location = New Point(394, 188)
        BtnSuaGiayKhen.Name = "BtnSuaGiayKhen"
        BtnSuaGiayKhen.Size = New Size(264, 33)
        BtnSuaGiayKhen.TabIndex = 23
        BtnSuaGiayKhen.Text = "Sửa giấy khen"
        BtnSuaGiayKhen.UseVisualStyleBackColor = True
        ' 
        ' GroupBox9
        ' 
        GroupBox9.Controls.Add(txtNgayCap)
        GroupBox9.Dock = DockStyle.Fill
        GroupBox9.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox9.ForeColor = Color.Red
        GroupBox9.Location = New Point(354, 85)
        GroupBox9.Name = "GroupBox9"
        GroupBox9.Size = New Size(345, 76)
        GroupBox9.TabIndex = 18
        GroupBox9.TabStop = False
        GroupBox9.Text = "Ngày cấp"
        ' 
        ' txtNgayCap
        ' 
        txtNgayCap.Dock = DockStyle.Fill
        txtNgayCap.Location = New Point(3, 29)
        txtNgayCap.Name = "txtNgayCap"
        txtNgayCap.Size = New Size(339, 33)
        txtNgayCap.TabIndex = 11
        ' 
        ' GroupBox5
        ' 
        GroupBox5.Controls.Add(txtSoQuyetDinh)
        GroupBox5.Dock = DockStyle.Fill
        GroupBox5.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox5.ForeColor = Color.Red
        GroupBox5.Location = New Point(3, 85)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Size = New Size(345, 76)
        GroupBox5.TabIndex = 18
        GroupBox5.TabStop = False
        GroupBox5.Text = "Số quyết định"
        ' 
        ' txtSoQuyetDinh
        ' 
        txtSoQuyetDinh.Dock = DockStyle.Fill
        txtSoQuyetDinh.Location = New Point(3, 29)
        txtSoQuyetDinh.Name = "txtSoQuyetDinh"
        txtSoQuyetDinh.Size = New Size(339, 33)
        txtSoQuyetDinh.TabIndex = 13
        ' 
        ' GroupBox10
        ' 
        GroupBox10.Controls.Add(txtCuaDonVi)
        GroupBox10.Dock = DockStyle.Fill
        GroupBox10.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox10.ForeColor = Color.Red
        GroupBox10.Location = New Point(705, 85)
        GroupBox10.Name = "GroupBox10"
        GroupBox10.Size = New Size(345, 76)
        GroupBox10.TabIndex = 18
        GroupBox10.TabStop = False
        GroupBox10.Text = "Của đơn vị"
        ' 
        ' txtCuaDonVi
        ' 
        txtCuaDonVi.Dock = DockStyle.Fill
        txtCuaDonVi.Location = New Point(3, 29)
        txtCuaDonVi.Name = "txtCuaDonVi"
        txtCuaDonVi.Size = New Size(339, 33)
        txtCuaDonVi.TabIndex = 6
        ' 
        ' GroupBox7
        ' 
        GroupBox7.Controls.Add(cboLoaiGiayKhen)
        GroupBox7.Dock = DockStyle.Fill
        GroupBox7.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox7.ForeColor = Color.Red
        GroupBox7.Location = New Point(1056, 3)
        GroupBox7.Name = "GroupBox7"
        GroupBox7.Size = New Size(348, 76)
        GroupBox7.TabIndex = 20
        GroupBox7.TabStop = False
        GroupBox7.Text = "Loại giấy khen"
        ' 
        ' cboLoaiGiayKhen
        ' 
        cboLoaiGiayKhen.Dock = DockStyle.Fill
        cboLoaiGiayKhen.FormattingEnabled = True
        cboLoaiGiayKhen.Items.AddRange(New Object() {"Bằng khen", "Giấy khen", "Huân chương", "Kỷ niệm chương"})
        cboLoaiGiayKhen.Location = New Point(3, 29)
        cboLoaiGiayKhen.Name = "cboLoaiGiayKhen"
        cboLoaiGiayKhen.Size = New Size(342, 33)
        cboLoaiGiayKhen.TabIndex = 12
        cboLoaiGiayKhen.Text = "Giấy khen"
        ' 
        ' GroupBox8
        ' 
        GroupBox8.Controls.Add(txtDonVi)
        GroupBox8.Dock = DockStyle.Fill
        GroupBox8.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox8.ForeColor = Color.Red
        GroupBox8.Location = New Point(705, 3)
        GroupBox8.Name = "GroupBox8"
        GroupBox8.Size = New Size(345, 76)
        GroupBox8.TabIndex = 21
        GroupBox8.TabStop = False
        GroupBox8.Text = "Đơn vị"
        ' 
        ' txtDonVi
        ' 
        txtDonVi.Dock = DockStyle.Fill
        txtDonVi.Enabled = False
        txtDonVi.ForeColor = Color.Blue
        txtDonVi.Location = New Point(3, 29)
        txtDonVi.Name = "txtDonVi"
        txtDonVi.Size = New Size(339, 33)
        txtDonVi.TabIndex = 3
        ' 
        ' BtnThemGiayKhen
        ' 
        BtnThemGiayKhen.Anchor = AnchorStyles.None
        BtnThemGiayKhen.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        BtnThemGiayKhen.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        BtnThemGiayKhen.Location = New Point(745, 188)
        BtnThemGiayKhen.Name = "BtnThemGiayKhen"
        BtnThemGiayKhen.Size = New Size(264, 33)
        BtnThemGiayKhen.TabIndex = 3
        BtnThemGiayKhen.Text = "Thêm giấy khen"
        BtnThemGiayKhen.UseVisualStyleBackColor = True
        ' 
        ' BtnXoaGiayKhen
        ' 
        BtnXoaGiayKhen.Anchor = AnchorStyles.None
        BtnXoaGiayKhen.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold)
        BtnXoaGiayKhen.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        BtnXoaGiayKhen.Location = New Point(1098, 188)
        BtnXoaGiayKhen.Name = "BtnXoaGiayKhen"
        BtnXoaGiayKhen.Size = New Size(264, 33)
        BtnXoaGiayKhen.TabIndex = 14
        BtnXoaGiayKhen.Text = "Xóa giấy khen"
        BtnXoaGiayKhen.UseVisualStyleBackColor = True
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(txtHoTen)
        GroupBox2.Dock = DockStyle.Fill
        GroupBox2.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox2.ForeColor = Color.Red
        GroupBox2.Location = New Point(3, 3)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(345, 76)
        GroupBox2.TabIndex = 15
        GroupBox2.TabStop = False
        GroupBox2.Text = "Họ và tên"
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Dock = DockStyle.Fill
        txtHoTen.Enabled = False
        txtHoTen.ForeColor = Color.Blue
        txtHoTen.Location = New Point(3, 29)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(339, 33)
        txtHoTen.TabIndex = 0
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(txtSoHieu)
        GroupBox3.Dock = DockStyle.Fill
        GroupBox3.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox3.ForeColor = Color.Red
        GroupBox3.Location = New Point(354, 3)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(345, 76)
        GroupBox3.TabIndex = 16
        GroupBox3.TabStop = False
        GroupBox3.Text = "Số hiệu"
        ' 
        ' txtSoHieu
        ' 
        txtSoHieu.Dock = DockStyle.Fill
        txtSoHieu.Enabled = False
        txtSoHieu.ForeColor = Color.Blue
        txtSoHieu.Location = New Point(3, 29)
        txtSoHieu.Name = "txtSoHieu"
        txtSoHieu.Size = New Size(339, 33)
        txtSoHieu.TabIndex = 10
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(txtGhiChu)
        GroupBox4.Dock = DockStyle.Fill
        GroupBox4.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox4.ForeColor = Color.Red
        GroupBox4.Location = New Point(3, 167)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(345, 76)
        GroupBox4.TabIndex = 17
        GroupBox4.TabStop = False
        GroupBox4.Text = "Ghi chú"
        ' 
        ' txtGhiChu
        ' 
        txtGhiChu.Dock = DockStyle.Fill
        txtGhiChu.Location = New Point(3, 29)
        txtGhiChu.Name = "txtGhiChu"
        txtGhiChu.Size = New Size(339, 33)
        txtGhiChu.TabIndex = 7
        ' 
        ' GroupBox11
        ' 
        GroupBox11.Controls.Add(txtVeViec)
        GroupBox11.Dock = DockStyle.Fill
        GroupBox11.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox11.ForeColor = Color.Red
        GroupBox11.Location = New Point(1056, 85)
        GroupBox11.Name = "GroupBox11"
        GroupBox11.Size = New Size(348, 76)
        GroupBox11.TabIndex = 22
        GroupBox11.TabStop = False
        GroupBox11.Text = "Về việc"
        ' 
        ' txtVeViec
        ' 
        txtVeViec.Dock = DockStyle.Fill
        txtVeViec.Location = New Point(3, 29)
        txtVeViec.Name = "txtVeViec"
        txtVeViec.Size = New Size(342, 33)
        txtVeViec.TabIndex = 6
        ' 
        ' DanhSachGiayKhen
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1419, 619)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "DanhSachGiayKhen"
        Text = "THÔNG TIN CHI TIẾT"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        TableLayoutPanel3.ResumeLayout(False)
        GroupBox9.ResumeLayout(False)
        GroupBox9.PerformLayout()
        GroupBox5.ResumeLayout(False)
        GroupBox5.PerformLayout()
        GroupBox10.ResumeLayout(False)
        GroupBox10.PerformLayout()
        GroupBox7.ResumeLayout(False)
        GroupBox8.ResumeLayout(False)
        GroupBox8.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox11.ResumeLayout(False)
        GroupBox11.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents txtGhiChu As TextBox
    Friend WithEvents txtCuaDonVi As TextBox
    Friend WithEvents txtDonVi As TextBox
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtSoHieu As TextBox
    Friend WithEvents txtNgayCap As TextBox
    Friend WithEvents cboLoaiGiayKhen As ComboBox
    Friend WithEvents txtSoQuyetDinh As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents GroupBox10 As GroupBox
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents GroupBox11 As GroupBox
    Friend WithEvents txtVeViec As TextBox
    Friend WithEvents BtnThemGiayKhen As Button
    Friend WithEvents BtnXoaGiayKhen As Button
    Friend WithEvents BtnSuaGiayKhen As Button
End Class
