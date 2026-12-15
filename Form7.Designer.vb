<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form7))
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Text_taikhoan = New TextBox()
        Text_matkhaucu = New TextBox()
        Text_matkhaumoi = New TextBox()
        Text_nhaplaimatkhau = New TextBox()
        Btn_doimatkhau = New Button()
        Btn_thoat = New Button()
        Btn_khoiphucmatkhau = New Button()
        GroupBox1 = New GroupBox()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8239994F)
        Label2.ForeColor = Color.Blue
        Label2.Location = New Point(149, 48)
        Label2.Name = "Label2"
        Label2.Size = New Size(115, 32)
        Label2.TabIndex = 1
        Label2.Text = "Tài khoản"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8239994F)
        Label3.ForeColor = Color.Blue
        Label3.Location = New Point(53, 97)
        Label3.Name = "Label3"
        Label3.Size = New Size(211, 32)
        Label3.TabIndex = 2
        Label3.Text = "Nhập mật khẩu cũ"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8239994F)
        Label4.ForeColor = Color.Blue
        Label4.Location = New Point(37, 153)
        Label4.Name = "Label4"
        Label4.Size = New Size(227, 32)
        Label4.TabIndex = 3
        Label4.Text = "Nhập mật khẩu mới"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8239994F)
        Label5.ForeColor = Color.Blue
        Label5.Location = New Point(54, 210)
        Label5.Name = "Label5"
        Label5.Size = New Size(210, 32)
        Label5.TabIndex = 4
        Label5.Text = "Nhập lại mật khẩu"
        ' 
        ' Text_taikhoan
        ' 
        Text_taikhoan.Font = New Font("Segoe UI", 13.8239994F)
        Text_taikhoan.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Text_taikhoan.Location = New Point(299, 41)
        Text_taikhoan.Name = "Text_taikhoan"
        Text_taikhoan.Size = New Size(393, 39)
        Text_taikhoan.TabIndex = 5
        Text_taikhoan.Text = "Admin"
        ' 
        ' Text_matkhaucu
        ' 
        Text_matkhaucu.Font = New Font("Segoe UI", 13.8239994F)
        Text_matkhaucu.ForeColor = Color.Navy
        Text_matkhaucu.Location = New Point(299, 97)
        Text_matkhaucu.Name = "Text_matkhaucu"
        Text_matkhaucu.Size = New Size(393, 39)
        Text_matkhaucu.TabIndex = 6
        ' 
        ' Text_matkhaumoi
        ' 
        Text_matkhaumoi.Font = New Font("Segoe UI", 13.8239994F)
        Text_matkhaumoi.ForeColor = Color.Navy
        Text_matkhaumoi.Location = New Point(299, 153)
        Text_matkhaumoi.Name = "Text_matkhaumoi"
        Text_matkhaumoi.Size = New Size(393, 39)
        Text_matkhaumoi.TabIndex = 7
        ' 
        ' Text_nhaplaimatkhau
        ' 
        Text_nhaplaimatkhau.Font = New Font("Segoe UI", 13.8239994F)
        Text_nhaplaimatkhau.ForeColor = Color.Navy
        Text_nhaplaimatkhau.Location = New Point(299, 210)
        Text_nhaplaimatkhau.Name = "Text_nhaplaimatkhau"
        Text_nhaplaimatkhau.Size = New Size(393, 39)
        Text_nhaplaimatkhau.TabIndex = 8
        ' 
        ' Btn_doimatkhau
        ' 
        Btn_doimatkhau.Font = New Font("Segoe UI", 13.8239994F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_doimatkhau.ForeColor = Color.Navy
        Btn_doimatkhau.Location = New Point(571, 280)
        Btn_doimatkhau.Name = "Btn_doimatkhau"
        Btn_doimatkhau.Size = New Size(175, 43)
        Btn_doimatkhau.TabIndex = 9
        Btn_doimatkhau.Text = "🛡️Lưu"
        Btn_doimatkhau.UseVisualStyleBackColor = True
        ' 
        ' Btn_thoat
        ' 
        Btn_thoat.Font = New Font("Segoe UI", 13.8239994F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_thoat.ForeColor = Color.Navy
        Btn_thoat.Location = New Point(52, 280)
        Btn_thoat.Name = "Btn_thoat"
        Btn_thoat.Size = New Size(175, 43)
        Btn_thoat.TabIndex = 10
        Btn_thoat.Text = "Thoát"
        Btn_thoat.UseVisualStyleBackColor = True
        ' 
        ' Btn_khoiphucmatkhau
        ' 
        Btn_khoiphucmatkhau.Font = New Font("Segoe UI", 13.8239994F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_khoiphucmatkhau.ForeColor = Color.Navy
        Btn_khoiphucmatkhau.Location = New Point(278, 280)
        Btn_khoiphucmatkhau.Name = "Btn_khoiphucmatkhau"
        Btn_khoiphucmatkhau.Size = New Size(236, 43)
        Btn_khoiphucmatkhau.TabIndex = 11
        Btn_khoiphucmatkhau.Text = "👤Khôi phục Pass"
        Btn_khoiphucmatkhau.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        GroupBox1.Controls.Add(Btn_khoiphucmatkhau)
        GroupBox1.Controls.Add(Btn_thoat)
        GroupBox1.Controls.Add(Btn_doimatkhau)
        GroupBox1.Controls.Add(Text_nhaplaimatkhau)
        GroupBox1.Controls.Add(Text_matkhaumoi)
        GroupBox1.Controls.Add(Text_matkhaucu)
        GroupBox1.Controls.Add(Text_taikhoan)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Font = New Font("Segoe UI Semibold", 13.8239994F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.Red
        GroupBox1.Location = New Point(6, 7)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(770, 349)
        GroupBox1.TabIndex = 15
        GroupBox1.TabStop = False
        GroupBox1.Text = "Khai báo thông tin"
        ' 
        ' Form7
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Silver
        ClientSize = New Size(781, 361)
        Controls.Add(GroupBox1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form7"
        Text = "Quyền đổi mật khẩu"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Text_taikhoan As TextBox
    Friend WithEvents Text_matkhaucu As TextBox
    Friend WithEvents Text_matkhaumoi As TextBox
    Friend WithEvents Text_nhaplaimatkhau As TextBox
    Friend WithEvents Btn_doimatkhau As Button
    Friend WithEvents Btn_thoat As Button
    Friend WithEvents Btn_khoiphucmatkhau As Button
    Friend WithEvents GroupBox1 As GroupBox
End Class
