Imports System.Data.SQLite

Public Class frmUpdatePilots
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")
    Dim intPilotID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
    End Sub

    Private Sub frmUpdatePilots_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daRoles As New SQLiteDataAdapter("SELECT intPilotRoleID, strPilotRole FROM TPilotRoles", conDatabase)
            Dim dtRoles As New DataTable
            conDatabase.Open()
            daRoles.Fill(dtRoles)

            cboPilotRole.ValueMember = "intPilotRoleID"
            cboPilotRole.DisplayMember = "strPilotRole"
            cboPilotRole.DataSource = dtRoles

            Dim cmd As New SQLiteCommand("SELECT * FROM TPilots WHERE intPilotID = " & intPilotID, conDatabase)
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
            conDatabase.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Or txtDateOfHire.Text = "" Or txtDateOfTermination.Text = "" Or txtDateOfLicense.Text = "" Or cboPilotRole.SelectedIndex = -1 Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim strUpdate As String = "UPDATE TPilots SET strFirstName = '" & txtFirstName.Text & "', strLastName = '" & txtLastName.Text & "', strEmployeeID = '" & txtEmployeeID.Text & "', dtmDateOfHire = '" & txtDateOfHire.Text & "', dtmDateOfTermination = '" & txtDateOfTermination.Text & "', dtmDateOfLicense = '" & txtDateOfLicense.Text & "', intPilotRoleID = " & cboPilotRole.SelectedValue & " WHERE intPilotID = " & intPilotID
            Dim cmd As New SQLiteCommand(strUpdate, conDatabase)
            conDatabase.Open()
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Pilot updated!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class