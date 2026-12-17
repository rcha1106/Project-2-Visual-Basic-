Imports System.Data.SQLite

Public Class frmPassengerLogin
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtLoginID.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then
            MessageBox.Show("ID and/or Password are not Valid")
            Exit Sub
        End If

        Try
            Dim strSQL As String = "SELECT intPassengerID FROM TPassengers WHERE strPassengerLoginID = @LoginID AND strPassengerPassword = @Password"
            Using cmd As New SQLiteCommand(strSQL, conn)
                cmd.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())

                Dim objResult As Object = cmd.ExecuteScalar()

                If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
                    Dim intPassengerID As Integer = CInt(objResult)
                    Dim frmMain As New frmCustomerMenu(intPassengerID)
                    Me.Hide()
                    frmMain.ShowDialog()
                    Me.Close()
                Else
                    MessageBox.Show("ID and/or Password are not Valid")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnNewPassenger_Click(sender As Object, e As EventArgs) Handles btnNewPassenger.Click
        Dim frmAdd As New frmAddCustomer()
        frmAdd.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class