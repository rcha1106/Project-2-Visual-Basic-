Imports System.Data.SQLite

Public Class frmAddAttendant
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Or txtLoginID.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intAttendantID) FROM TAttendants", conn).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsertAttendant As String = "INSERT INTO TAttendants (intAttendantID, strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination) VALUES (@ID, @FirstName, @LastName, @EmployeeID, @HireDate, @TermDate)"
            Using cmdAttendant As New SQLiteCommand(strInsertAttendant, conn)
                cmdAttendant.Parameters.AddWithValue("@ID", intNextID)
                cmdAttendant.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@HireDate", dtmDateOfHire.Value.ToString("yyyy-MM-dd"))
                cmdAttendant.Parameters.AddWithValue("@TermDate", dtmDateOfTermination.Value.ToString("yyyy-MM-dd"))
                cmdAttendant.ExecuteNonQuery()
            End Using

            Dim strInsertStaff As String = "INSERT INTO TStaff (strEmployeeLoginID, strEmployeePassword, strEmployeeRole, intEmployeeTableKey) VALUES (@LoginID, @Password, 'Attendant', @TableKey)"
            Using cmdStaff As New SQLiteCommand(strInsertStaff, conn)
                cmdStaff.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@TableKey", intNextID)
                cmdStaff.ExecuteNonQuery()
            End Using

            MessageBox.Show("Attendant added!")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class