Imports System.Data.SQLite

Public Class frmAddPilotToFlight
    Private Sub frmAddPilotToFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conDatabase.Open()

            Dim daPilots As New SQLiteDataAdapter("SELECT intPilotID, strFirstName || ' ' || strLastName AS FullName FROM TPilots", conDatabase)
            Dim dtPilots As New DataTable
            daPilots.Fill(dtPilots)
            cboPilots.ValueMember = "intPilotID"
            cboPilots.DisplayMember = "FullName"
            cboPilots.DataSource = dtPilots

            Dim daFlights As New SQLiteDataAdapter("SELECT intFlightID, strFlightNumber || ' - ' || dtmFlightDate AS FlightInfo FROM TFlights", conDatabase)
            Dim dtFlights As New DataTable
            daFlights.Fill(dtFlights)
            cboFlights.ValueMember = "intFlightID"
            cboFlights.DisplayMember = "FlightInfo"
            cboFlights.DataSource = dtFlights

            conDatabase.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboPilots.SelectedIndex = -1 Or cboFlights.SelectedIndex = -1 Then
            MessageBox.Show("Please select both a pilot and a flight.")
            Exit Sub
        End If

        Try
            conDatabase.Open()
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intPilotFlightID) FROM TPilotFlights", conDatabase).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TPilotFlights (intPilotFlightID, intPilotID, intFlightID) VALUES (" & intNextID & ", " & cboPilots.SelectedValue & ", " & cboFlights.SelectedValue & ")"
            Dim cmd As New SQLiteCommand(strInsert, conDatabase)
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Pilot assigned to flight!")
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