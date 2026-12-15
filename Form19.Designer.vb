<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form19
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form19))
        Label3 = New Label()
        DataGridView1 = New DataGridView()
        Lab_sodong = New Label()
        Label6 = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        Txt_hovatentk = New TextBox()
        Label5 = New Label()
        Com_lietke = New ComboBox()
        Label4 = New Label()
        Btn_xuatxlsx = New Button()
        Btn_xoatep = New Button()
        TableLayoutPanel1 = New TableLayoutPanel()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(16, 78)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 21)
        Label3.TabIndex = 15
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.GridColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        DataGridView1.Location = New Point(16, 102)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 53
        DataGridView1.Size = New Size(1348, 679)
        DataGridView1.TabIndex = 14
        ' 
        ' Lab_sodong
        ' 
        Lab_sodong.AutoSize = True
        Lab_sodong.Dock = DockStyle.Left
        Lab_sodong.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Lab_sodong.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Lab_sodong.Location = New Point(16, 784)
        Lab_sodong.Name = "Lab_sodong"
        Lab_sodong.Size = New Size(20, 41)
        Lab_sodong.TabIndex = 13
        Lab_sodong.Text = "*"
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label6.Location = New Point(16, 4)
        Label6.Name = "Label6"
        Label6.Size = New Size(1348, 30)
        Label6.TabIndex = 0
        Label6.Text = "KẾT QUẢ PHÂN LOẠI THI ĐUA (THỐNG KÊ THEO NĂM)"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 8
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.52788F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 23.5687733F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 7.732343F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.171004F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.5613365F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.9851627F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.816023767F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.833828F))
        TableLayoutPanel2.Controls.Add(Txt_hovatentk, 1, 0)
        TableLayoutPanel2.Controls.Add(Label5, 0, 0)
        TableLayoutPanel2.Controls.Add(Com_lietke, 4, 0)
        TableLayoutPanel2.Controls.Add(Label4, 3, 0)
        TableLayoutPanel2.Controls.Add(Btn_xuatxlsx, 5, 0)
        TableLayoutPanel2.Controls.Add(Btn_xoatep, 7, 0)
        TableLayoutPanel2.Dock = DockStyle.Right
        TableLayoutPanel2.Location = New Point(16, 42)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(1348, 33)
        TableLayoutPanel2.TabIndex = 1
        ' 
        ' Txt_hovatentk
        ' 
        Txt_hovatentk.Dock = DockStyle.Fill
        Txt_hovatentk.Location = New Point(171, 3)
        Txt_hovatentk.Name = "Txt_hovatentk"
        Txt_hovatentk.Size = New Size(311, 29)
        Txt_hovatentk.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.None
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(8, 4)
        Label5.Name = "Label5"
        Label5.Size = New Size(151, 25)
        Label5.TabIndex = 6
        Label5.Text = "Họ tên tìm kiếm"
        ' 
        ' Com_lietke
        ' 
        Com_lietke.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Com_lietke.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Com_lietke.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Com_lietke.FormattingEnabled = True
        Com_lietke.Location = New Point(675, 3)
        Com_lietke.Name = "Com_lietke"
        Com_lietke.Size = New Size(284, 30)
        Com_lietke.TabIndex = 8
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Navy
        Label4.Location = New Point(592, 5)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 22)
        Label4.TabIndex = 9
        Label4.Text = "Chọn"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Btn_xuatxlsx
        ' 
        Btn_xuatxlsx.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_xuatxlsx.Dock = DockStyle.Fill
        Btn_xuatxlsx.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btn_xuatxlsx.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_xuatxlsx.Location = New Point(965, 3)
        Btn_xuatxlsx.Name = "Btn_xuatxlsx"
        Btn_xuatxlsx.Size = New Size(195, 27)
        Btn_xuatxlsx.TabIndex = 10
        Btn_xuatxlsx.Text = "Xuất tệp Excel"
        Btn_xuatxlsx.UseVisualStyleBackColor = False
        ' 
        ' Btn_xoatep
        ' 
        Btn_xoatep.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_xoatep.Dock = DockStyle.Fill
        Btn_xoatep.Font = New Font("Consolas", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btn_xoatep.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_xoatep.Location = New Point(1176, 3)
        Btn_xoatep.Name = "Btn_xoatep"
        Btn_xoatep.Size = New Size(169, 27)
        Btn_xoatep.TabIndex = 11
        Btn_xoatep.Text = "Xóa tệp"
        Btn_xoatep.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.BackColor = Color.LightSteelBlue
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 98F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 1, 1)
        TableLayoutPanel1.Controls.Add(Label6, 1, 0)
        TableLayoutPanel1.Controls.Add(Lab_sodong, 1, 4)
        TableLayoutPanel1.Controls.Add(DataGridView1, 1, 3)
        TableLayoutPanel1.Controls.Add(Label3, 1, 2)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 5
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.77852F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.77852F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 2.5454545F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 83.030304F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.848485F))
        TableLayoutPanel1.Size = New Size(1382, 825)
        TableLayoutPanel1.TabIndex = 3
        ' 
        ' Form19
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1382, 825)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form19"
        Text = "THỐNG KÊ DỮ LIỆU THEO NĂM"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Lab_sodong As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Txt_hovatentk As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Com_lietke As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Btn_xuatxlsx As Button
    Friend WithEvents Btn_xoatep As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
End Class
