Imports System.Data.SQLite

Public Class frmAddFlight
    Private Sub frmAddFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daFrom As New SQLiteDataAdapter("SELECT intAirportID, strAirportCity FROM TAirports", conn)
            Dim dtFrom As New DataTable
            daFrom.Fill(dtFrom)
            cboFromAirport.ValueMember = "intAirportID"
            cboFromAirport.DisplayMember = "strAirportCity"
            cboFromAirport.DataSource = dtFrom

            Dim daTo As New SQLiteDataAdapter("SELECT intAirportID, strAirportCity FROM TAirports", conn)
            Dim dtTo As New DataTable
            daTo.Fill(dtTo)
            cboToAirport.ValueMember = "intAirportID"
            cboToAirport.DisplayMember = "strAirportCity"
            cboToAirport.DataSource = dtTo

            Dim daPlanes As New SQLiteDataAdapter("SELECT intPlaneID, strPlaneNumber FROM TPlanes", conn)
            Dim dtPlanes As New DataTable
            daPlanes.Fill(dtPlanes)
            cboPlane.ValueMember = "intPlaneID"
            cboPlane.DisplayMember = "strPlaneNumber"
            cboPlane.DataSource = dtPlanes
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFlightNumber.Text.Trim() = "" Or cboFromAirport.SelectedIndex = -1 Or cboToAirport.SelectedIndex = -1 Or cboPlane.SelectedIndex = -1 Or txtMilesFlown.Text.Trim() = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Dim intMiles As Integer
        If Not Integer.TryParse(txtMilesFlown.Text.Trim(), intMiles) OrElse intMiles <= 0 Then
            MessageBox.Show("Miles Flown must be a positive whole number.")
            Exit Sub
        End If

        If CInt(cboFromAirport.SelectedValue) = CInt(cboToAirport.SelectedValue) Then
            MessageBox.Show("Departure and Destination airports must be different.")
            Exit Sub
        End If

        Try
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intFlightID) FROM TFlights", conn).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TFlights (intFlightID, strFlightNumber, dtmFlightDate, dtmTimeOfDeparture, dtmTimeOfLanding, intFromAirportID, intToAirportID, intMilesFlown, intPlaneID) VALUES (@ID, @Num, @Date, @Dep, @Land, @FromID, @ToID, @Miles, @PlaneID)"
            Using cmd As New SQLiteCommand(strInsert, conn)
                cmd.Parameters.AddWithValue("@ID", intNextID)
                cmd.Parameters.AddWithValue("@Num", txtFlightNumber.Text.Trim())
                cmd.Parameters.AddWithValue("@Date", dtmFlightDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@Dep", dtmDepartureTime.Value.ToString("HH:mm"))
                cmd.Parameters.AddWithValue("@Land", dtmLandingTime.Value.ToString("HH:mm"))
                cmd.Parameters.AddWithValue("@FromID", cboFromAirport.SelectedValue)
                cmd.Parameters.AddWithValue("@ToID", cboToAirport.SelectedValue)
                cmd.Parameters.AddWithValue("@Miles", intMiles)
                cmd.Parameters.AddWithValue("@PlaneID", cboPlane.SelectedValue)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Flight created!")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class