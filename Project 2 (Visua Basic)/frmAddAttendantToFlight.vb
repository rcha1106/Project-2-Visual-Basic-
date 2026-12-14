Imports System.Data.SQLite

Public Class frmAddAttendantToFlight
    Private Sub frmAddAttendantToFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            

            Dim daAttendants As New SQLiteDataAdapter("SELECT intAttendantID, strFirstName || ' ' || strLastName AS FullName FROM TAttendants", conn)
            Dim dtAttendants As New DataTable
            daAttendants.Fill(dtAttendants)
            cboAttendants.ValueMember = "intAttendantID"
            cboAttendants.DisplayMember = "FullName"
            cboAttendants.DataSource = dtAttendants

            Dim daFlights As New SQLiteDataAdapter("SELECT intFlightID, strFlightNumber || ' - ' || dtmFlightDate AS FlightInfo FROM TFlights", conn)
            Dim dtFlights As New DataTable
            daFlights.Fill(dtFlights)
            cboFlights.ValueMember = "intFlightID"
            cboFlights.DisplayMember = "FlightInfo"
            cboFlights.DataSource = dtFlights

            
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboAttendants.SelectedIndex = -1 Or cboFlights.SelectedIndex = -1 Then
            MessageBox.Show("Please select both an attendant and a flight.")
            Exit Sub
        End If

        Try
            
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intAttendantFlightID) FROM TAttendantFlights", conn).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TAttendantFlights (intAttendantFlightID, intAttendantID, intFlightID) VALUES (" & intNextID & ", " & cboAttendants.SelectedValue & ", " & cboFlights.SelectedValue & ")"
            Dim cmd As New SQLiteCommand(strInsert, conn)
            cmd.ExecuteNonQuery()
            
            MessageBox.Show("Attendant assigned to flight!")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class