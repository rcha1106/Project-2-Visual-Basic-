Imports System.Data.SQLite

Public Class frmStatistics
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")

    Private Sub frmStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conDatabase.Open()

            Dim objCust As Object = New SQLiteCommand("SELECT COUNT(*) FROM TPassengers", conDatabase).ExecuteScalar()
            lblTotalCustomers.Text = If(IsDBNull(objCust), "0", objCust.ToString())

            Dim objFlights As Object = New SQLiteCommand("SELECT COUNT(*) FROM TFlightPassengers", conDatabase).ExecuteScalar()
            lblTotalFlights.Text = If(IsDBNull(objFlights), "0", objFlights.ToString())

            Dim objAvg As Object = New SQLiteCommand("SELECT AVG(TFlights.intMilesFlown) FROM TFlights INNER JOIN TFlightPassengers ON TFlights.intFlightID = TFlightPassengers.intFlightID", conDatabase).ExecuteScalar()
            lblAvgMiles.Text = If(IsDBNull(objAvg) OrElse objAvg Is Nothing, "0", Math.Round(CDbl(objAvg), 2).ToString())

            Dim strPilots As String = "SELECT TPilots.strFirstName, TPilots.strLastName, SUM(TFlights.intMilesFlown) AS TotalMiles " &
                                      "FROM TPilots LEFT JOIN TPilotFlights ON TPilots.intPilotID = TPilotFlights.intPilotID " &
                                      "LEFT JOIN TFlights ON TPilotFlights.intFlightID = TFlights.intFlightID " &
                                      "GROUP BY TPilots.intPilotID, TPilots.strFirstName, TPilots.strLastName"
            Dim drPilots As SQLiteDataReader = New SQLiteCommand(strPilots, conDatabase).ExecuteReader()
            lstPilots.Items.Clear()
            While drPilots.Read()
                Dim intMiles As Integer = If(drPilots.IsDBNull(2), 0, drPilots.GetInt32(2))
                lstPilots.Items.Add(drPilots("strFirstName").ToString() & " " & drPilots("strLastName").ToString() & " - " & intMiles & " miles")
            End While
            drPilots.Close()

            Dim strAtt As String = "SELECT TAttendants.strFirstName, TAttendants.strLastName, SUM(TFlights.intMilesFlown) AS TotalMiles " &
                                   "FROM TAttendants LEFT JOIN TAttendantFlights ON TAttendants.intAttendantID = TAttendantFlights.intAttendantID " &
                                   "LEFT JOIN TFlights ON TAttendantFlights.intFlightID = TFlights.intFlightID " &
                                   "GROUP BY TAttendants.intAttendantID, TAttendants.strFirstName, TAttendants.strLastName"
            Dim drAtt As SQLiteDataReader = New SQLiteCommand(strAtt, conDatabase).ExecuteReader()
            lstAttendants.Items.Clear()
            While drAtt.Read()
                Dim intMiles As Integer = If(drAtt.IsDBNull(2), 0, drAtt.GetInt32(2))
                lstAttendants.Items.Add(drAtt("strFirstName").ToString() & " " & drAtt("strLastName").ToString() & " - " & intMiles & " miles")
            End While
            drAtt.Close()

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