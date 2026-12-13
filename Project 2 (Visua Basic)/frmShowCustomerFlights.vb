Imports System.Data.SQLite

Public Class frmShowCustomerFlights
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")
    Dim intPassengerID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPassengerID = intReceivedValue
    End Sub

    Private Sub frmShowCustomerFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conDatabase.Open()
            Dim strSelect As String = "SELECT TFlights.strFlightNumber, TFlights.dtmFlightDate, TFlights.dtmTimeOfDeparture, TFlights.dtmTimeOfLanding, TFlights.intMilesFlown, TFlightPassengers.strSeat FROM TFlights INNER JOIN TFlightPassengers ON TFlights.intFlightID = TFlightPassengers.intFlightID WHERE TFlightPassengers.intPassengerID = " & intPassengerID
            Dim dr As SQLiteDataReader = New SQLiteCommand(strSelect, conDatabase).ExecuteReader()

            lstFlights.Items.Clear()
            lstFlights.Items.Add("Flight #" & vbTab & "Date" & vbTab & vbTab & "Departure" & vbTab & "Landing" & vbTab & vbTab & "Miles" & vbTab & "Seat")
            While dr.Read()
                lstFlights.Items.Add(dr("strFlightNumber") & vbTab & dr("dtmFlightDate") & vbTab & dr("dtmTimeOfDeparture") & vbTab & dr("dtmTimeOfLanding") & vbTab & dr("intMilesFlown") & vbTab & dr("strSeat"))
            End While
            dr.Close()

            Dim objMiles As Object = New SQLiteCommand("SELECT SUM(TFlights.intMilesFlown) FROM TFlights INNER JOIN TFlightPassengers ON TFlights.intFlightID = TFlightPassengers.intFlightID WHERE TFlightPassengers.intPassengerID = " & intPassengerID, conDatabase).ExecuteScalar()
            lblTotalMiles.Text = If(IsDBNull(objMiles) OrElse objMiles Is Nothing, "0", objMiles.ToString())
            conDatabase.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class