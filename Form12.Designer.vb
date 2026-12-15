<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form12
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form12))
        RichTextBox1 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        Label1 = New Label()
        Label2 = New Label()
        Btn_upload = New Button()
        Btn_napdulieubc = New Button()
        GroupBox1 = New GroupBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.Font = New Font("Times New Roman", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.Location = New Point(690, 53)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(549, 501)
        RichTextBox1.TabIndex = 0
        RichTextBox1.Text = ""
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.Font = New Font("Times New Roman", 13.2479992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.Location = New Point(24, 53)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(538, 501)
        RichTextBox2.TabIndex = 1
        RichTextBox2.Text = ""
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 12.096F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Navy
        Label1.Location = New Point(28, 20)
        Label1.Name = "Label1"
        Label1.Size = New Size(426, 30)
        Label1.TabIndex = 2
        Label1.Text = "Trích yếu nội dung tự nhận xét tháng trước"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12.096F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Navy
        Label2.Location = New Point(694, 20)
        Label2.Name = "Label2"
        Label2.Size = New Size(127, 30)
        Label2.TabIndex = 3
        Label2.Text = "Tự nhận xét"
        ' 
        ' Btn_upload
        ' 
        Btn_upload.BackColor = Color.Lime
        Btn_upload.Font = New Font("Segoe UI", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btn_upload.ForeColor = Color.Red
        Btn_upload.Location = New Point(588, 281)
        Btn_upload.Name = "Btn_upload"
        Btn_upload.Size = New Size(84, 43)
        Btn_upload.TabIndex = 4
        Btn_upload.UseVisualStyleBackColor = False
        ' 
        ' Btn_napdulieubc
        ' 
        Btn_napdulieubc.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        Btn_napdulieubc.Font = New Font("Segoe UI", 12.096F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btn_napdulieubc.ForeColor = Color.Navy
        Btn_napdulieubc.Location = New Point(897, 606)
        Btn_napdulieubc.Name = "Btn_napdulieubc"
        Btn_napdulieubc.Size = New Size(221, 46)
        Btn_napdulieubc.TabIndex = 5
        Btn_napdulieubc.Text = "🔄 Lưu"
        Btn_napdulieubc.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Btn_upload)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Btn_napdulieubc)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(RichTextBox2)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(RichTextBox1)
        GroupBox1.Location = New Point(15, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1252, 680)
        GroupBox1.TabIndex = 6
        GroupBox1.TabStop = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label7.Location = New Point(17, 606)
        Label7.Name = "Label7"
        Label7.Size = New Size(0, 23)
        Label7.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label6.Location = New Point(17, 568)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 23)
        Label6.TabIndex = 9
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(696, 564)
        Label5.Name = "Label5"
        Label5.Size = New Size(0, 23)
        Label5.TabIndex = 8
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(64), CByte(0))
        Label4.Location = New Point(945, 564)
        Label4.Name = "Label4"
        Label4.Size = New Size(0, 23)
        Label4.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Green
        Label3.Location = New Point(17, 646)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 23)
        Label3.TabIndex = 6
        ' 
        ' Form12
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1279, 699)
        Controls.Add(GroupBox1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form12"
        Text = "Tự nhận xét"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Btn_upload As Button
    Friend WithEvents Btn_napdulieubc As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
End Class
