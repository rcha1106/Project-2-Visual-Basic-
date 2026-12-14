Imports System.Data.SQLite

Public Class frmAddPilot
    Private Sub frmAddPilot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daRoles As New SQLiteDataAdapter("SELECT intPilotRoleID, strPilotRole FROM TPilotRoles", conDatabase)
            Dim dtRoles As New DataTable
            conDatabase.Open()
            daRoles.Fill(dtRoles)
            conDatabase.Close()

            cboPilotRole.ValueMember = "intPilotRoleID"
            cboPilotRole.DisplayMember = "strPilotRole"
            cboPilotRole.DataSource = dtRoles
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Or cboPilotRole.SelectedIndex = -1 Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            conDatabase.Open()
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intPilotID) FROM TPilots", conDatabase).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TPilots (intPilotID, strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination, dtmDateOfLicense, intPilotRoleID) VALUES (" &
                                      intNextID & ", '" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" & txtEmployeeID.Text & "', '" &
                                      dtmDateOfHire.Value.ToString("yyyy-MM-dd") & "', '" & dtmDateOfTermination.Value.ToString("yyyy-MM-dd") & "', '" &
                                      dtmDateOfLicense.Value.ToString("yyyy-MM-dd") & "', " & cboPilotRole.SelectedValue & ")"
            Dim cmd As New SQLiteCommand(strInsert, conDatabase)
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Pilot added!")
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