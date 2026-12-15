<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label4 = New Label()
        Label3 = New Label()
        BtnLogin = New Button()
        BtnExit = New Button()
        LblError = New Label()
        ChkShowPassword = New CheckBox()
        PictureBox1 = New PictureBox()
        Label6 = New Label()
        Label5 = New Label()
        Label2 = New Label()
        TxtPassword = New TextBox()
        Label1 = New Label()
        TxtUsername = New TextBox()
        Panel1 = New Panel()
        TableLayoutPanel1 = New TableLayoutPanel()
        Panel2 = New Panel()
        TableLayoutPanel2 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        TableLayoutPanel4 = New TableLayoutPanel()
        TableLayoutPanel5 = New TableLayoutPanel()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        Panel2.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        TableLayoutPanel5.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Top
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 14.976F, FontStyle.Bold)
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label4.Location = New Point(103, 110)
        Label4.Name = "Label4"
        Label4.Size = New Size(379, 36)
        Label4.TabIndex = 11
        Label4.Text = "PHÂN LOẠI THI ĐUA VÌ ANTQ"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.None
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14.976F, FontStyle.Bold)
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(212, 64)
        Label3.Name = "Label3"
        Label3.Size = New Size(161, 36)
        Label3.TabIndex = 10
        Label3.Text = "PHẦN MỀM"
        ' 
        ' BtnLogin
        ' 
        BtnLogin.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BtnLogin.Dock = DockStyle.Fill
        BtnLogin.Font = New Font("Segoe UI", 12.096F)
        BtnLogin.ForeColor = Color.Navy
        BtnLogin.Location = New Point(302, 3)
        BtnLogin.Name = "BtnLogin"
        BtnLogin.Size = New Size(192, 45)
        BtnLogin.TabIndex = 3
        BtnLogin.Text = "Đăng nhập"
        BtnLogin.UseVisualStyleBackColor = False
        ' 
        ' BtnExit
        ' 
        BtnExit.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BtnExit.Dock = DockStyle.Fill
        BtnExit.Font = New Font("Segoe UI", 12.096F)
        BtnExit.ForeColor = Color.Navy
        BtnExit.Location = New Point(82, 3)
        BtnExit.Name = "BtnExit"
        BtnExit.Size = New Size(192, 45)
        BtnExit.TabIndex = 4
        BtnExit.Text = "Thoát"
        BtnExit.UseVisualStyleBackColor = False
        ' 
        ' LblError
        ' 
        LblError.Anchor = AnchorStyles.Left
        LblError.AutoSize = True
        LblError.Font = New Font("Times New Roman", 12.096F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LblError.ForeColor = Color.Red
        LblError.Location = New Point(3, 481)
        LblError.Name = "LblError"
        LblError.Size = New Size(0, 23)
        LblError.TabIndex = 7
        ' 
        ' ChkShowPassword
        ' 
        ChkShowPassword.Anchor = AnchorStyles.None
        ChkShowPassword.AutoSize = True
        ChkShowPassword.Font = New Font("Segoe UI", 12.096F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ChkShowPassword.ForeColor = Color.Blue
        ChkShowPassword.Location = New Point(207, 329)
        ChkShowPassword.Name = "ChkShowPassword"
        ChkShowPassword.Size = New Size(171, 34)
        ChkShowPassword.TabIndex = 8
        ChkShowPassword.Text = "Hiện mật khẩu"
        ChkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Cursor = Cursors.Hand
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(47, 56)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(191, 116)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.None
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9.792F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label6.Location = New Point(55, 473)
        Label6.Name = "Label6"
        Label6.Size = New Size(175, 23)
        Label6.TabIndex = 13
        Label6.Text = "© LeTrungKien 2025"
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.None
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.792F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(65, 514)
        Label5.Name = "Label5"
        Label5.Size = New Size(154, 23)
        Label5.TabIndex = 12
        Label5.Text = "All rights reserved"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.2479992F)
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(103, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(110, 31)
        Label2.TabIndex = 2
        Label2.Text = "Mật khẩu"
        ' 
        ' TxtPassword
        ' 
        TxtPassword.BackColor = Color.White
        TxtPassword.Dock = DockStyle.Fill
        TxtPassword.Location = New Point(219, 3)
        TxtPassword.Name = "TxtPassword"
        TxtPassword.Size = New Size(289, 29)
        TxtPassword.TabIndex = 6
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.2479992F)
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(47, 3)
        Label1.Name = "Label1"
        Label1.Size = New Size(166, 31)
        Label1.TabIndex = 1
        Label1.Text = "Tên đăng nhập"
        Label1.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TxtUsername
        ' 
        TxtUsername.BackColor = Color.White
        TxtUsername.Dock = DockStyle.Fill
        TxtUsername.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        TxtUsername.Location = New Point(219, 3)
        TxtUsername.Name = "TxtUsername"
        TxtUsername.Size = New Size(287, 29)
        TxtUsername.TabIndex = 5
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MediumSlateBlue
        Panel1.Controls.Add(TableLayoutPanel1)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(297, 551)
        Panel1.TabIndex = 14
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.9194183F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.58481F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 18.49578F))
        TableLayoutPanel1.Controls.Add(Label5, 1, 4)
        TableLayoutPanel1.Controls.Add(PictureBox1, 1, 1)
        TableLayoutPanel1.Controls.Add(Label6, 1, 3)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 6
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 29.0574818F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 67.09637F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 286F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 48F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 34F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 3.84615374F))
        TableLayoutPanel1.Size = New Size(297, 551)
        TableLayoutPanel1.TabIndex = 15
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(TableLayoutPanel2)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(297, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(585, 551)
        Panel2.TabIndex = 15
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.BackColor = Color.Transparent
        TableLayoutPanel2.ColumnCount = 1
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Controls.Add(Label3, 0, 1)
        TableLayoutPanel2.Controls.Add(TableLayoutPanel3, 0, 3)
        TableLayoutPanel2.Controls.Add(TableLayoutPanel4, 0, 4)
        TableLayoutPanel2.Controls.Add(TableLayoutPanel5, 0, 6)
        TableLayoutPanel2.Controls.Add(Label4, 0, 2)
        TableLayoutPanel2.Controls.Add(LblError, 0, 7)
        TableLayoutPanel2.Controls.Add(ChkShowPassword, 0, 5)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(0, 0)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 8
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 10F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 10F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 21.23412F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.80399275F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.985481F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 11.6152449F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 10.3448277F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 20.8711433F))
        TableLayoutPanel2.Size = New Size(585, 551)
        TableLayoutPanel2.TabIndex = 0
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        TableLayoutPanel3.ColumnCount = 3
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.40363F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 57.59637F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 69F))
        TableLayoutPanel3.Controls.Add(TxtUsername, 1, 0)
        TableLayoutPanel3.Controls.Add(Label1, 0, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 230)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel3.Size = New Size(579, 37)
        TableLayoutPanel3.TabIndex = 12
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 3
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.21219F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 57.78781F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 67F))
        TableLayoutPanel4.Controls.Add(TxtPassword, 1, 0)
        TableLayoutPanel4.Controls.Add(Label2, 0, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(3, 273)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel4.Size = New Size(579, 38)
        TableLayoutPanel4.TabIndex = 13
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 5
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 13.7254906F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.3137245F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 3.92156863F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.3137245F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 13.7254906F))
        TableLayoutPanel5.Controls.Add(BtnExit, 1, 0)
        TableLayoutPanel5.Controls.Add(BtnLogin, 3, 0)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(3, 381)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 1
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel5.Size = New Size(579, 51)
        TableLayoutPanel5.TabIndex = 14
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        ClientSize = New Size(882, 551)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form1"
        Text = "Đăng nhập hệ thống"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        Panel2.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel4.PerformLayout()
        TableLayoutPanel5.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnLogin As Button
    Friend WithEvents BtnExit As Button
    Friend WithEvents LblError As Label
    Friend WithEvents ChkShowPassword As CheckBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtUsername As TextBox
    Friend WithEvents TxtPassword As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
End Class
