Module Modulefont
    Public Sub ApDungFontChoForm(ByVal frm As Form)
        Try
            Dim fnt As New Font(My.Settings.SysFontName, My.Settings.SysFontSize)
            frm.Font = fnt
            For Each ctrl As Control In frm.Controls
                ctrl.Font = fnt
                If ctrl.HasChildren Then
                    ApDungFontChoControls(ctrl, fnt)
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Lỗi khi áp dụng font: " & ex.Message)
        End Try
    End Sub
    Private Sub ApDungFontChoControls(ByVal parent As Control, ByVal fnt As Font)
        For Each child As Control In parent.Controls
            child.Font = fnt
            If child.HasChildren Then
                ApDungFontChoControls(child, fnt)
            End If
        Next
    End Sub
End Module
