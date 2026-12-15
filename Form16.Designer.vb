<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form16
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form16))
        Label1 = New Label()
        Label2 = New Label()
        Btn_chonduongdan = New Button()
        But_Chonduongdanexcel = New Button()
        Text_duongdanpdf = New TextBox()
        CheckBox2_taoexcel = New CheckBox()
        Check_mopdf = New CheckBox()
        Text_duongdanexcel = New TextBox()
        Btn_taopdf = New Button()
        Btn_taofilexcel = New Button()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 12.096F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(65, 141)
        Label1.Name = "Label1"
        Label1.Size = New Size(282, 30)
        Label1.TabIndex = 0
        Label1.Text = "2. Xuất tệp .xlsx (Danh sách)"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12.096F, FontStyle.Bold Or FontStyle.Italic)
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(65, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(253, 30)
        Label2.TabIndex = 1
        Label2.Text = "1. Xuất tệp .pdf (Trình ký)"
        ' 
        ' Btn_chonduongdan
        ' 
        Btn_chonduongdan.Anchor = AnchorStyles.None
        Btn_chonduongdan.Location = New Point(17, 57)
        Btn_chonduongdan.Name = "Btn_chonduongdan"
        Btn_chonduongdan.Size = New Size(40, 27)
        Btn_chonduongdan.TabIndex = 2
        Btn_chonduongdan.Text = "..."
        Btn_chonduongdan.UseVisualStyleBackColor = True
        ' 
        ' But_Chonduongdanexcel
        ' 
        But_Chonduongdanexcel.Anchor = AnchorStyles.None
        But_Chonduongdanexcel.Location = New Point(17, 190)
        But_Chonduongdanexcel.Name = "But_Chonduongdanexcel"
        But_Chonduongdanexcel.Size = New Size(40, 27)
        But_Chonduongdanexcel.TabIndex = 3
        But_Chonduongdanexcel.Text = "..."
        But_Chonduongdanexcel.UseVisualStyleBackColor = True
        ' 
        ' Text_duongdanpdf
        ' 
        Text_duongdanpdf.Anchor = AnchorStyles.None
        Text_duongdanpdf.Location = New Point(65, 56)
        Text_duongdanpdf.Name = "Text_duongdanpdf"
        Text_duongdanpdf.Size = New Size(1079, 29)
        Text_duongdanpdf.TabIndex = 4
        ' 
        ' CheckBox2_taoexcel
        ' 
        CheckBox2_taoexcel.AutoSize = True
        CheckBox2_taoexcel.ForeColor = Color.Red
        CheckBox2_taoexcel.Location = New Point(1170, 186)
        CheckBox2_taoexcel.Name = "CheckBox2_taoexcel"
        CheckBox2_taoexcel.Size = New Size(81, 25)
        CheckBox2_taoexcel.TabIndex = 5
        CheckBox2_taoexcel.Text = "Mở file"
        CheckBox2_taoexcel.UseVisualStyleBackColor = True
        ' 
        ' Check_mopdf
        ' 
        Check_mopdf.AutoSize = True
        Check_mopdf.ForeColor = Color.Red
        Check_mopdf.Location = New Point(1170, 50)
        Check_mopdf.Name = "Check_mopdf"
        Check_mopdf.Size = New Size(81, 25)
        Check_mopdf.TabIndex = 7
        Check_mopdf.Text = "Mở file"
        Check_mopdf.UseVisualStyleBackColor = True
        ' 
        ' Text_duongdanexcel
        ' 
        Text_duongdanexcel.Anchor = AnchorStyles.None
        Text_duongdanexcel.Location = New Point(65, 189)
        Text_duongdanexcel.Name = "Text_duongdanexcel"
        Text_duongdanexcel.Size = New Size(1079, 29)
        Text_duongdanexcel.TabIndex = 6
        ' 
        ' Btn_taopdf
        ' 
        Btn_taopdf.Dock = DockStyle.Right
        Btn_taopdf.Font = New Font("Segoe UI", 12.096F)
        Btn_taopdf.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_taopdf.Location = New Point(931, 97)
        Btn_taopdf.Name = "Btn_taopdf"
        Btn_taopdf.Size = New Size(213, 41)
        Btn_taopdf.TabIndex = 8
        Btn_taopdf.Text = "&Xuất tệp"
        Btn_taopdf.UseVisualStyleBackColor = True
        ' 
        ' Btn_taofilexcel
        ' 
        Btn_taofilexcel.Dock = DockStyle.Right
        Btn_taofilexcel.Font = New Font("Segoe UI", 12.096F)
        Btn_taofilexcel.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Btn_taofilexcel.Location = New Point(931, 228)
        Btn_taofilexcel.Name = "Btn_taofilexcel"
        Btn_taofilexcel.Size = New Size(213, 38)
        Btn_taofilexcel.TabIndex = 9
        Btn_taofilexcel.Text = "&Xuất tệp"
        Btn_taofilexcel.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 6
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.0526314F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 78.94737F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 1085F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 87F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 25F))
        TableLayoutPanel1.Controls.Add(Btn_chonduongdan, 1, 1)
        TableLayoutPanel1.Controls.Add(CheckBox2_taoexcel, 4, 4)
        TableLayoutPanel1.Controls.Add(Text_duongdanpdf, 2, 1)
        TableLayoutPanel1.Controls.Add(Text_duongdanexcel, 2, 4)
        TableLayoutPanel1.Controls.Add(Check_mopdf, 4, 1)
        TableLayoutPanel1.Controls.Add(Btn_taopdf, 2, 2)
        TableLayoutPanel1.Controls.Add(But_Chonduongdanexcel, 1, 4)
        TableLayoutPanel1.Controls.Add(Label2, 2, 0)
        TableLayoutPanel1.Controls.Add(Label1, 2, 3)
        TableLayoutPanel1.Controls.Add(Btn_taofilexcel, 2, 5)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 7
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 16.5498066F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 16.5498028F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 16.5498028F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.7368422F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.7368422F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 15.6787577F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.964941F))
        TableLayoutPanel1.Size = New Size(1280, 285)
        TableLayoutPanel1.TabIndex = 10
        ' 
        ' Form16
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1280, 285)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form16"
        Text = "TRÌNH XUẤT TỆP"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Btn_chonduongdan As Button
    Friend WithEvents But_Chonduongdanexcel As Button
    Friend WithEvents Text_duongdanpdf As TextBox
    Friend WithEvents CheckBox2_taoexcel As CheckBox
    Friend WithEvents Check_mopdf As CheckBox
    Friend WithEvents Text_duongdanexcel As TextBox
    Friend WithEvents Btn_taopdf As Button
    Friend WithEvents Btn_taofilexcel As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
End Class
