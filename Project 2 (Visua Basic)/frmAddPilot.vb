Imports System.Data.SQLite

Public Class frmAddPilot
    Private Sub frmAddPilot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daRoles As New SQLiteDataAdapter("SELECT intPilotRoleID, strPilotRole FROM TPilotRoles", conn)
            Dim dtRoles As New DataTable

            daRoles.Fill(dtRoles)

            cboPilotRole.ValueMember = "intPilotRoleID"
            cboPilotRole.DisplayMember = "strPilotRole"
            cboPilotRole.DataSource = dtRoles
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Or cboPilotRole.SelectedIndex = -1 Or txtLoginID.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intPilotID) FROM TPilots", conn).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsertPilot As String = "INSERT INTO TPilots (intPilotID, strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination, dtmDateOfLicense, intPilotRoleID) VALUES (@ID, @FirstName, @LastName, @EmployeeID, @HireDate, @TermDate, @LicenseDate, @RoleID)"
            Using cmdPilot As New SQLiteCommand(strInsertPilot, conn)
                cmdPilot.Parameters.AddWithValue("@ID", intNextID)
                cmdPilot.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@HireDate", dtmDateOfHire.Value.ToString("yyyy-MM-dd"))
                cmdPilot.Parameters.AddWithValue("@TermDate", dtmDateOfTermination.Value.ToString("yyyy-MM-dd"))
                cmdPilot.Parameters.AddWithValue("@LicenseDate", dtmDateOfLicense.Value.ToString("yyyy-MM-dd"))
                cmdPilot.Parameters.AddWithValue("@RoleID", cboPilotRole.SelectedValue)
                cmdPilot.ExecuteNonQuery()
            End Using

            Dim strInsertStaff As String = "INSERT INTO TStaff (strEmployeeLoginID, strEmployeePassword, strEmployeeRole, intEmployeeTableKey) VALUES (@LoginID, @Password, 'Pilot', @TableKey)"
            Using cmdStaff As New SQLiteCommand(strInsertStaff, conn)
                cmdStaff.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@TableKey", intNextID)
                cmdStaff.ExecuteNonQuery()
            End Using

            MessageBox.Show("Pilot added!")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class