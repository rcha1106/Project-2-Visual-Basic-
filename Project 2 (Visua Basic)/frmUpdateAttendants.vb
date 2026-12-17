Imports System.Data.SQLite

Public Class frmUpdateAttendants

    Dim intAttendantID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub frmUpdateAttendants_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim dr As SQLiteDataReader = New SQLiteCommand("SELECT * FROM TAttendants WHERE intAttendantID = " & intAttendantID, conn).ExecuteReader()
            If dr.Read() Then
                txtFirstName.Text = dr("strFirstName").ToString()
                txtLastName.Text = dr("strLastName").ToString()
                txtEmployeeID.Text = dr("strEmployeeID").ToString()
                txtDateOfHire.Text = dr("dtmDateOfHire").ToString()
                txtDateOfTermination.Text = dr("dtmDateOfTermination").ToString()
            End If
            dr.Close()

            Dim drStaff As SQLiteDataReader = New SQLiteCommand("SELECT strEmployeeLoginID, strEmployeePassword FROM TStaff WHERE strEmployeeRole = 'Attendant' AND intEmployeeTableKey = " & intAttendantID, conn).ExecuteReader()
            If drStaff.Read() Then
                txtLoginID.Text = drStaff("strEmployeeLoginID").ToString()
                txtPassword.Text = drStaff("strEmployeePassword").ToString()
            End If
            drStaff.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Or txtDateOfHire.Text = "" Or txtDateOfTermination.Text = "" Or txtLoginID.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim strUpdateAttendant As String = "UPDATE TAttendants SET strFirstName = @FirstName, strLastName = @LastName, strEmployeeID = @EmployeeID, dtmDateOfHire = @HireDate, dtmDateOfTermination = @TermDate WHERE intAttendantID = @ID"
            Using cmdAttendant As New SQLiteCommand(strUpdateAttendant, conn)
                cmdAttendant.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@HireDate", txtDateOfHire.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@TermDate", txtDateOfTermination.Text.Trim())
                cmdAttendant.Parameters.AddWithValue("@ID", intAttendantID)
                cmdAttendant.ExecuteNonQuery()
            End Using

            Dim strUpdateStaff As String = "UPDATE TStaff SET strEmployeeLoginID = @LoginID, strEmployeePassword = @Password WHERE strEmployeeRole = 'Attendant' AND intEmployeeTableKey = @ID"
            Using cmdStaff As New SQLiteCommand(strUpdateStaff, conn)
                cmdStaff.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@ID", intAttendantID)
                cmdStaff.ExecuteNonQuery()
            End Using

            MessageBox.Show("Attendant updated!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class