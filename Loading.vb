Public Class Loading

    Private Sub Loading_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ControlBox = False
        Me.FormBorderStyle = FormBorderStyle.None
        Me.WindowState = FormWindowState.Maximized
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.White

        Me.SuspendLayout()

        With Label2
            .Text = "ĐANG TẢI DỮ LIỆU..."
            .AutoSize = True
            Try
                If Not String.IsNullOrEmpty(My.Settings.SysFontName) AndAlso My.Settings.SysFontSize > 0 Then
                    .Font = New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
                Else
                    .Font = New Font("Arial", 12)
                End If
            Catch ex As Exception
                .Font = New Font("Arial", 12)
            End Try
            .Location = New Point((Me.ClientSize.Width - .Width) \ 2, Me.ClientSize.Height \ 2 - 80)
        End With

        With ProgressBar1
            .Style = ProgressBarStyle.Marquee
            .MarqueeAnimationSpeed = 30
            .Width = 400
            .Height = 30
            .Location = New Point((Me.ClientSize.Width - .Width) \ 2, Me.ClientSize.Height \ 2)
        End With

        Me.ResumeLayout()
    End Sub

    Private Async Sub Loading_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await Task.Delay(1500)
        Me.Close()
    End Sub

End Class

