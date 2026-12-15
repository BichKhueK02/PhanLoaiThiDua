<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form14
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form14))
        Btn_dongthongbao = New Button()
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        Label2 = New Label()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Btn_dongthongbao
        ' 
        Btn_dongthongbao.BackColor = Color.FromArgb(192, 192, 255)
        Btn_dongthongbao.Cursor = Cursors.Hand
        Btn_dongthongbao.Dock = DockStyle.Fill
        Btn_dongthongbao.Font = New Font("Segoe UI", 12.096F, FontStyle.Regular, GraphicsUnit.Point, 0)
        Btn_dongthongbao.ForeColor = Color.Navy
        Btn_dongthongbao.Location = New Point(513, 3)
        Btn_dongthongbao.Name = "Btn_dongthongbao"
        Btn_dongthongbao.Size = New Size(189, 42)
        Btn_dongthongbao.TabIndex = 7
        Btn_dongthongbao.Text = "Đóng"
        Btn_dongthongbao.UseVisualStyleBackColor = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = Color.White
        RichTextBox1.Dock = DockStyle.Fill
        RichTextBox1.Font = New Font("Times New Roman", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, 0)
        RichTextBox1.ForeColor = Color.Blue
        RichTextBox1.Location = New Point(15, 43)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(1190, 477)
        RichTextBox1.TabIndex = 6
        RichTextBox1.Text = ""
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, 0)
        Label1.ForeColor = Color.MediumBlue
        Label1.Location = New Point(3, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(291, 23)
        Label1.TabIndex = 8
        Label1.Text = "Software written by Trung Kien"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 98F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 1, 2)
        TableLayoutPanel1.Controls.Add(RichTextBox1, 1, 1)
        TableLayoutPanel1.Controls.Add(Label2, 1, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 83.88215F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 9.185442F))
        TableLayoutPanel1.Size = New Size(1221, 577)
        TableLayoutPanel1.TabIndex = 9
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 4
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 17.9543781F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.482708F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.6916847F))
        TableLayoutPanel2.Controls.Add(Label1, 0, 0)
        TableLayoutPanel2.Controls.Add(Btn_dongthongbao, 2, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(15, 526)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(1190, 48)
        TableLayoutPanel2.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12.096F, FontStyle.Bold, GraphicsUnit.Point, 0)
        Label2.ForeColor = Color.Red
        Label2.Location = New Point(15, 5)
        Label2.Name = "Label2"
        Label2.Size = New Size(1190, 30)
        Label2.TabIndex = 9
        Label2.Text = "PHẦN MỀM PHÂN LOẠI THI ĐUA VÌ AN NINH TỔ QUỐC"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Form14
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(224, 224, 224)
        ClientSize = New Size(1221, 577)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form14"
        Text = "Thông tin"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Btn_dongthongbao As Button
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Label2 As Label
End Class
