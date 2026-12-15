<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form11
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form11))
        GroupBox1 = New GroupBox()
        LblError = New Label()
        ChkShowPassword = New CheckBox()
        TxtPassword = New TextBox()
        TxtUsername = New TextBox()
        BtnExit = New Button()
        BtnLogin = New Button()
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        ImageList1 = New ImageList(components)
        ImageList2 = New ImageList(components)
        GroupBox1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(LblError)
        GroupBox1.Controls.Add(ChkShowPassword)
        GroupBox1.Controls.Add(TxtPassword)
        GroupBox1.Controls.Add(TxtUsername)
        GroupBox1.Controls.Add(BtnExit)
        GroupBox1.Controls.Add(BtnLogin)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(PictureBox1)
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(752, 299)
        GroupBox1.TabIndex = 18
        GroupBox1.TabStop = False
        ' 
        ' LblError
        ' 
        LblError.AutoSize = True
        LblError.Font = New Font("Segoe UI", 12.096F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LblError.ForeColor = Color.Red
        LblError.Location = New Point(19, 200)
        LblError.Name = "LblError"
        LblError.Size = New Size(0, 30)
        LblError.TabIndex = 17
        ' 
        ' ChkShowPassword
        ' 
        ChkShowPassword.AutoSize = True
        ChkShowPassword.Font = New Font("Times New Roman", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ChkShowPassword.ForeColor = Color.Blue
        ChkShowPassword.Location = New Point(450, 152)
        ChkShowPassword.Name = "ChkShowPassword"
        ChkShowPassword.Size = New Size(134, 23)
        ChkShowPassword.TabIndex = 16
        ChkShowPassword.Text = "Hiện mật khẩu"
        ChkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' TxtPassword
        ' 
        TxtPassword.Location = New Point(435, 103)
        TxtPassword.Name = "TxtPassword"
        TxtPassword.Size = New Size(260, 29)
        TxtPassword.TabIndex = 15
        ' 
        ' TxtUsername
        ' 
        TxtUsername.Location = New Point(435, 61)
        TxtUsername.Name = "TxtUsername"
        TxtUsername.Size = New Size(260, 29)
        TxtUsername.TabIndex = 14
        ' 
        ' BtnExit
        ' 
        BtnExit.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BtnExit.BackgroundImageLayout = ImageLayout.Zoom
        BtnExit.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnExit.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        BtnExit.ImageAlign = ContentAlignment.MiddleLeft
        BtnExit.Location = New Point(169, 242)
        BtnExit.Name = "BtnExit"
        BtnExit.Size = New Size(177, 42)
        BtnExit.TabIndex = 13
        BtnExit.Text = "❌ Thoát"
        BtnExit.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnExit.UseVisualStyleBackColor = False
        ' 
        ' BtnLogin
        ' 
        BtnLogin.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BtnLogin.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnLogin.ForeColor = Color.Navy
        BtnLogin.Location = New Point(435, 242)
        BtnLogin.Name = "BtnLogin"
        BtnLogin.Size = New Size(171, 42)
        BtnLogin.TabIndex = 12
        BtnLogin.Text = "🛡️Đăng nhập"
        BtnLogin.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(314, 102)
        Label2.Name = "Label2"
        Label2.Size = New Size(104, 27)
        Label2.TabIndex = 11
        Label2.Text = "Mật khẩu"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(264, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(154, 27)
        Label1.TabIndex = 10
        Label1.Text = "Tên đăng nhập"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.PC_removebg_preview1
        PictureBox1.Location = New Point(19, 28)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(239, 157)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 9
        PictureBox1.TabStop = False
        ' 
        ' ImageList1
        ' 
        ImageList1.ColorDepth = ColorDepth.Depth32Bit
        ImageList1.ImageSize = New Size(16, 16)
        ImageList1.TransparentColor = Color.Transparent
        ' 
        ' ImageList2
        ' 
        ImageList2.ColorDepth = ColorDepth.Depth32Bit
        ImageList2.ImageSize = New Size(16, 16)
        ImageList2.TransparentColor = Color.Transparent
        ' 
        ' Form11
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(775, 319)
        Controls.Add(GroupBox1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form11"
        Text = "KHÔI PHỤC CƠ SỞ DỮ LIỆU GỐC"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents LblError As Label
    Friend WithEvents ChkShowPassword As CheckBox
    Friend WithEvents TxtPassword As TextBox
    Friend WithEvents TxtUsername As TextBox
    Friend WithEvents BtnExit As Button
    Friend WithEvents BtnLogin As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents ImageList2 As ImageList
End Class
