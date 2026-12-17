Imports System.Data.SQLite

Public Class frmUpdatePilots

    Dim intPilotID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
    End Sub

    Private Sub frmUpdatePilots_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daRoles As New SQLiteDataAdapter("SELECT intPilotRoleID, strPilotRole FROM TPilotRoles", conn)
            Dim dtRoles As New DataTable

            daRoles.Fill(dtRoles)

            cboPilotRole.ValueMember = "intPilotRoleID"
            cboPilotRole.DisplayMember = "strPilotRole"
            cboPilotRole.DataSource = dtRoles

            Dim cmd As New SQLiteCommand("SELECT * FROM TPilots WHERE intPilotID = " & intPilotID, conn)
            Dim dr As SQLiteDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                txtFirstName.Text = dr("strFirstName").ToString()
                txtLastName.Text = dr("strLastName").ToString()
                txtEmployeeID.Text = dr("strEmployeeID").ToString()
                txtDateOfHire.Text = dr("dtmDateOfHire").ToString()
                txtDateOfTermination.Text = dr("dtmDateOfTermination").ToString()
                txtDateOfLicense.Text = dr("dtmDateOfLicense").ToString()
                cboPilotRole.SelectedValue = dr("intPilotRoleID")
            End If
            dr.Close()

            Dim cmdStaff As New SQLiteCommand("SELECT strEmployeeLoginID, strEmployeePassword FROM TStaff WHERE strEmployeeRole = 'Pilot' AND intEmployeeTableKey = " & intPilotID, conn)
            Dim drStaff As SQLiteDataReader = cmdStaff.ExecuteReader()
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
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Or txtDateOfHire.Text = "" Or txtDateOfTermination.Text = "" Or txtDateOfLicense.Text = "" Or cboPilotRole.SelectedIndex = -1 Or txtLoginID.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim strUpdatePilot As String = "UPDATE TPilots SET strFirstName = @FirstName, strLastName = @LastName, strEmployeeID = @EmployeeID, dtmDateOfHire = @HireDate, dtmDateOfTermination = @TermDate, dtmDateOfLicense = @LicenseDate, intPilotRoleID = @RoleID WHERE intPilotID = @ID"
            Using cmdPilot As New SQLiteCommand(strUpdatePilot, conn)
                cmdPilot.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@HireDate", txtDateOfHire.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@TermDate", txtDateOfTermination.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@LicenseDate", txtDateOfLicense.Text.Trim())
                cmdPilot.Parameters.AddWithValue("@RoleID", cboPilotRole.SelectedValue)
                cmdPilot.Parameters.AddWithValue("@ID", intPilotID)
                cmdPilot.ExecuteNonQuery()
            End Using

            Dim strUpdateStaff As String = "UPDATE TStaff SET strEmployeeLoginID = @LoginID, strEmployeePassword = @Password WHERE strEmployeeRole = 'Pilot' AND intEmployeeTableKey = @ID"
            Using cmdStaff As New SQLiteCommand(strUpdateStaff, conn)
                cmdStaff.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                cmdStaff.Parameters.AddWithValue("@ID", intPilotID)
                cmdStaff.ExecuteNonQuery()
            End Using

            MessageBox.Show("Pilot updated!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class