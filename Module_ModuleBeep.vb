Imports System.IO
Imports System.Media ' Thêm SoundPlayer để kiểm soát tốt hơn việc phát âm thanh
Module ModuleBeep
    Public TrangThaiBeep As Boolean = False
    Public DaPhatAmThanh As Boolean = False
    Public FileAmThanhPath As String = Path.Combine(Application.StartupPath, "csdl_ho_tro", "hotro2.wav")
    ' Hàm phát âm thanh nếu được phép
    Public Sub CapNhatTrangThaiBeep()
        Try
            ' Kiểm tra trạng thái từ Settings
            If My.Settings.TrangThaiBeep = "On" Then
                TrangThaiBeep = True
            Else
                TrangThaiBeep = False
            End If
            ' Nếu cho phép và chưa từng phát âm thanh
            If TrangThaiBeep AndAlso Not DaPhatAmThanh Then
                ' Đường dẫn đến tệp .dll gốc
                Dim fileNguon As String = Path.Combine(Application.StartupPath, "csdl_ho_tro", "hotro2.dll")

                ' Nếu chưa có file .wav, sao chép từ .dll
                If Not File.Exists(FileAmThanhPath) Then
                    If File.Exists(fileNguon) Then
                        Try
                            File.Copy(fileNguon, FileAmThanhPath, True)
                        Catch ex As Exception
                            MessageBox.Show("Lỗi khi sao chép file âm thanh: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    Else
                        MessageBox.Show("Không tìm thấy tệp hotro2.dll.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
                ' Phát âm thanh
                If File.Exists(FileAmThanhPath) Then
                    Try
                        'Sử dụng SoundPlayer để phát âm thanh với kiểm soát tốt hơn
                        Dim player As New SoundPlayer(FileAmThanhPath)
                        player.Play()
                        DaPhatAmThanh = True
                    Catch ex As Exception
                        MessageBox.Show("Không phát được âm thanh: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi CapNhatTrangThaiBeep: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub XoaTepAmThanhKhiDong()
        Try
            If File.Exists(FileAmThanhPath) Then
                Try
                    File.Delete(FileAmThanhPath)
                Catch ex As Exception
                    MessageBox.Show("Lỗi khi xóa tệp âm thanh: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi trong XoaTepAmThanhKhiDong: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module
