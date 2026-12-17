Imports System.Data.SQLite

Public Class frmAddCustomerFlight

    Dim intPassengerID As Integer
    Dim decReservedCost As Decimal = 0
    Dim decCheckInCost As Decimal = 0

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPassengerID = intReceivedValue
    End Sub

    Private Sub frmAddCustomerFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = "SELECT intFlightID, strFlightNumber || ' - ' || dtmFlightDate AS FlightInfo FROM TFlights"
            Dim da As New SQLiteDataAdapter(strSelect, conn)
            Dim dt As New DataTable

            da.Fill(dt)

            cboFlights.ValueMember = "intFlightID"
            cboFlights.DisplayMember = "FlightInfo"
            cboFlights.DataSource = dt

            ComputePrice()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub cboFlights_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFlights.SelectedIndexChanged
        ComputePrice()
    End Sub

    Private Sub nudAge_ValueChanged(sender As Object, e As EventArgs) Handles nudAge.ValueChanged
        ComputePrice()
    End Sub

    Private Sub ComputePrice()
        If cboFlights.SelectedValue Is Nothing OrElse Not IsNumeric(cboFlights.SelectedValue) Then
            Exit Sub
        End If

        Dim intFlightID As Integer = CInt(cboFlights.SelectedValue)
        Dim intAge As Integer = CInt(nudAge.Value)
        Dim decCost As Decimal = 250D

        ' 1. Total Miles > 750: Add $50.00
        If IsFlightOver750Miles(intFlightID) Then
            decCost += 50D
        End If

        ' 2. Passenger count on flight: > 8 adds $100.00, < 4 deducts $50.00
        If HasMoreThan8Passengers(intFlightID) Then
            decCost += 100D
        End If
        If HasLessThan4Passengers(intFlightID) Then
            decCost -= 50D
        End If

        ' 3. Plane type adjustments
        If IsAirbusA350(intFlightID) Then
            decCost += 35D
        End If
        If IsBoeing747_8(intFlightID) Then
            decCost -= 25D
        End If

        ' 4. Landing in MIA: Add $15.00
        If IsLandingInMIA(intFlightID) Then
            decCost += 15D
        End If

        ' Branch into Reserved Seat (+$125) vs Check-In Seat
        decReservedCost = decCost + 125D
        decCheckInCost = decCost

        ' 5. Age discounts
        If intAge >= 65 Then
            decReservedCost *= 0.8D
            decCheckInCost *= 0.8D
        ElseIf intAge <= 5 Then
            decReservedCost *= 0.35D
            decCheckInCost *= 0.35D
        End If

        ' 6. Previous flights discount
        If HasAtLeast10PreviousFlights(intPassengerID) Then
            decReservedCost *= 0.8D
            decCheckInCost *= 0.8D
        ElseIf HasAtLeast5PreviousFlights(intPassengerID) Then
            decReservedCost *= 0.9D
            decCheckInCost *= 0.9D
        End If

        radReservedSeat.Text = "Reserved Seat (" & decReservedCost.ToString("C2") & ")"
        radCheckInSeat.Text = "Designated Seat at Check In (" & decCheckInCost.ToString("C2") & ")"
    End Sub

    Private Function IsFlightOver750Miles(intFlightID As Integer) As Boolean
        Dim cmd As New SQLiteCommand("SELECT intMilesFlown FROM TFlights WHERE intFlightID = " & intFlightID, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Return CInt(objResult) > 750
        End If
        Return False
    End Function

    Private Function HasMoreThan8Passengers(intFlightID As Integer) As Boolean
        Dim cmd As New SQLiteCommand("SELECT COUNT(*) FROM TFlightPassengers WHERE intFlightID = " & intFlightID, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Return CInt(objResult) > 8
        End If
        Return False
    End Function

    Private Function HasLessThan4Passengers(intFlightID As Integer) As Boolean
        Dim cmd As New SQLiteCommand("SELECT COUNT(*) FROM TFlightPassengers WHERE intFlightID = " & intFlightID, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Return CInt(objResult) < 4
        End If
        Return False
    End Function

    Private Function IsAirbusA350(intFlightID As Integer) As Boolean
        Dim strSQL As String = "SELECT TP.strPlaneType FROM TFlights TF JOIN TPlanes TPl ON TF.intPlaneID = TPl.intPlaneID JOIN TPlaneTypes TP ON TPl.intPlaneTypeID = TP.intPlaneTypeID WHERE TF.intFlightID = " & intFlightID
        Dim cmd As New SQLiteCommand(strSQL, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Return objResult.ToString() = "Airbus A350"
        End If
        Return False
    End Function

    Private Function IsBoeing747_8(intFlightID As Integer) As Boolean
        Dim strSQL As String = "SELECT TP.strPlaneType FROM TFlights TF JOIN TPlanes TPl ON TF.intPlaneID = TPl.intPlaneID JOIN TPlaneTypes TP ON TPl.intPlaneTypeID = TP.intPlaneTypeID WHERE TF.intFlightID = " & intFlightID
        Dim cmd As New SQLiteCommand(strSQL, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Return objResult.ToString() = "Boeing 747-8"
        End If
        Return False
    End Function

    Private Function IsLandingInMIA(intFlightID As Integer) As Boolean
        Dim strSQL As String = "SELECT TA.strAirportCity FROM TFlights TF JOIN TAirports TA ON TF.intToAirportID = TA.intAirportID WHERE TF.intFlightID = " & intFlightID
        Dim cmd As New SQLiteCommand(strSQL, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Return objResult.ToString().ToUpper().Contains("MIA")
        End If
        Return False
    End Function

    Private Function HasAtLeast10PreviousFlights(intPassID As Integer) As Boolean
        Dim cmd As New SQLiteCommand("SELECT COUNT(*) FROM TFlightPassengers WHERE intPassengerID = " & intPassID, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Return CInt(objResult) >= 10
        End If
        Return False
    End Function

    Private Function HasAtLeast5PreviousFlights(intPassID As Integer) As Boolean
        Dim cmd As New SQLiteCommand("SELECT COUNT(*) FROM TFlightPassengers WHERE intPassengerID = " & intPassID, conn)
        Dim objResult As Object = cmd.ExecuteScalar()
        If objResult IsNot Nothing AndAlso Not IsDBNull(objResult) Then
            Dim intCount As Integer = CInt(objResult)
            Return intCount >= 5 AndAlso intCount < 10
        End If
        Return False
    End Function

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboFlights.SelectedIndex = -1 Or txtSeat.Text = "" Then
            MessageBox.Show("Please select a flight and enter a seat.")
            Exit Sub
        End If

        If Not radReservedSeat.Checked AndAlso Not radCheckInSeat.Checked Then
            MessageBox.Show("Please select a seating option (Reserved Seat or Designated Seat at Check In).")
            Exit Sub
        End If

        Dim decFinalCost As Decimal = If(radReservedSeat.Checked, decReservedCost, decCheckInCost)

        Try
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intFlightPassengerID) FROM TFlightPassengers", conn).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TFlightPassengers (intFlightPassengerID, intFlightID, intPassengerID, strSeat, FlightCost) VALUES (@ID, @FlightID, @PassengerID, @Seat, @Cost)"
            Using cmd As New SQLiteCommand(strInsert, conn)
                cmd.Parameters.AddWithValue("@ID", intNextID)
                cmd.Parameters.AddWithValue("@FlightID", cboFlights.SelectedValue)
                cmd.Parameters.AddWithValue("@PassengerID", intPassengerID)
                cmd.Parameters.AddWithValue("@Seat", txtSeat.Text.Trim())
                cmd.Parameters.AddWithValue("@Cost", Math.Round(decFinalCost, 2))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Flight booked! Total Cost: " & decFinalCost.ToString("C2"))
            ComputePrice()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class