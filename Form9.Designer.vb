<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form9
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form9))
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        Label2 = New Label()
        BtnLogin = New Button()
        BtnExit = New Button()
        TxtUsername = New TextBox()
        TxtPassword = New TextBox()
        ChkShowPassword = New CheckBox()
        LblError = New Label()
        GroupBox1 = New GroupBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.kisspng_microsoft_excel_computer_icons_microsoft_office_cl_5b090928c9e940_473004721527318824827_removebg_preview__1_
        PictureBox1.Location = New Point(30, 19)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(193, 165)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 9
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(268, 65)
        Label1.Name = "Label1"
        Label1.Size = New Size(154, 27)
        Label1.TabIndex = 10
        Label1.Text = "Tên đăng nhập"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(318, 104)
        Label2.Name = "Label2"
        Label2.Size = New Size(104, 27)
        Label2.TabIndex = 11
        Label2.Text = "Mật khẩu"
        ' 
        ' BtnLogin
        ' 
        BtnLogin.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BtnLogin.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnLogin.ForeColor = Color.Navy
        BtnLogin.Location = New Point(398, 239)
        BtnLogin.Name = "BtnLogin"
        BtnLogin.Size = New Size(171, 42)
        BtnLogin.TabIndex = 12
        BtnLogin.Text = "Đăng nhập"
        BtnLogin.UseVisualStyleBackColor = False
        ' 
        ' BtnExit
        ' 
        BtnExit.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BtnExit.Font = New Font("Times New Roman", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnExit.ForeColor = Color.Navy
        BtnExit.ImageAlign = ContentAlignment.TopCenter
        BtnExit.Location = New Point(166, 239)
        BtnExit.Name = "BtnExit"
        BtnExit.Size = New Size(171, 42)
        BtnExit.TabIndex = 13
        BtnExit.Text = "Thoát"
        BtnExit.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnExit.UseVisualStyleBackColor = False
        ' 
        ' TxtUsername
        ' 
        TxtUsername.Location = New Point(439, 63)
        TxtUsername.Name = "TxtUsername"
        TxtUsername.Size = New Size(260, 29)
        TxtUsername.TabIndex = 14
        ' 
        ' TxtPassword
        ' 
        TxtPassword.Location = New Point(439, 105)
        TxtPassword.Name = "TxtPassword"
        TxtPassword.Size = New Size(260, 29)
        TxtPassword.TabIndex = 15
        ' 
        ' ChkShowPassword
        ' 
        ChkShowPassword.AutoSize = True
        ChkShowPassword.Font = New Font("Times New Roman", 9.792F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ChkShowPassword.ForeColor = Color.Blue
        ChkShowPassword.Location = New Point(435, 151)
        ChkShowPassword.Name = "ChkShowPassword"
        ChkShowPassword.Size = New Size(134, 23)
        ChkShowPassword.TabIndex = 16
        ChkShowPassword.Text = "Hiện mật khẩu"
        ChkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' LblError
        ' 
        LblError.AutoSize = True
        LblError.Font = New Font("Segoe UI", 12.096F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LblError.ForeColor = Color.Red
        LblError.Location = New Point(127, 199)
        LblError.Name = "LblError"
        LblError.Size = New Size(0, 30)
        LblError.TabIndex = 17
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
        GroupBox1.Location = New Point(11, 16)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(752, 299)
        GroupBox1.TabIndex = 17
        GroupBox1.TabStop = False
        ' 
        ' Form9
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(775, 327)
        Controls.Add(GroupBox1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form9"
        Text = "TRUY CẬP VÀO CƠ SỞ DỮ LIỆU 2 (EXCEL)"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnLogin As Button
    Friend WithEvents BtnExit As Button
    Friend WithEvents TxtUsername As TextBox
    Friend WithEvents TxtPassword As TextBox
    Friend WithEvents ChkShowPassword As CheckBox
    Friend WithEvents LblError As Label
    Friend WithEvents GroupBox1 As GroupBox
End Class
