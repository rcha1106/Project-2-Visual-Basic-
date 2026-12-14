Imports System.Data.SQLite

Public Class frmAddAttendant
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            conDatabase.Open()
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intAttendantID) FROM TAttendants", conDatabase).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TAttendants (intAttendantID, strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination) VALUES (" &
                                      intNextID & ", '" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" & txtEmployeeID.Text & "', '" &
                                      dtmDateOfHire.Value.ToString("yyyy-MM-dd") & "', '" & dtmDateOfTermination.Value.ToString("yyyy-MM-dd") & "')"
            Dim cmd As New SQLiteCommand(strInsert, conDatabase)
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Attendant added!")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class