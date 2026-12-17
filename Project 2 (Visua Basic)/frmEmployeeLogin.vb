Imports System.Data.SQLite

Public Class frmEmployeeLogin
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtLoginID.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then
            MessageBox.Show("ID and/or Password are not Valid")
            Exit Sub
        End If

        Try
            Dim strSQL As String = "SELECT strEmployeeRole, intEmployeeTableKey FROM TStaff WHERE strEmployeeLoginID = @LoginID AND strEmployeePassword = @Password"
            Using cmd As New SQLiteCommand(strSQL, conn)
                cmd.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())

                Using dr As SQLiteDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim strRole As String = dr("strEmployeeRole").ToString()
                        Dim intKey As Integer = If(IsDBNull(dr("intEmployeeTableKey")), 0, CInt(dr("intEmployeeTableKey")))
                        dr.Close()

                        Me.Hide()
                        If strRole = "Admin" Then
                            Dim frmAdmin As New frmAdminMenu()
                            frmAdmin.ShowDialog()
                        ElseIf strRole = "Pilot" Then
                            Dim frmPilot As New frmPilotMenu(intKey)
                            frmPilot.ShowDialog()
                        ElseIf strRole = "Attendant" Then
                            Dim frmAttendant As New frmAttendantMenu(intKey)
                            frmAttendant.ShowDialog()
                        End If
                        Me.Close()
                    Else
                        MessageBox.Show("ID and/or Password are not Valid")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class