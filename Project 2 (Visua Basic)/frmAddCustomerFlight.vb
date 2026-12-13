Imports System.Data.SQLite

Public Class frmAddCustomerFlight
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")
    Dim intPassengerID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPassengerID = intReceivedValue
    End Sub

    Private Sub frmAddCustomerFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = "SELECT intFlightID, strFlightNumber || ' - ' || dtmFlightDate AS FlightInfo FROM TFlights"
            Dim da As New SQLiteDataAdapter(strSelect, conDatabase)
            Dim dt As New DataTable
            conDatabase.Open()
            da.Fill(dt)
            conDatabase.Close()

            cboFlights.ValueMember = "intFlightID"
            cboFlights.DisplayMember = "FlightInfo"
            cboFlights.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboFlights.SelectedIndex = -1 Or txtSeat.Text = "" Then
            MessageBox.Show("Please select a flight and enter a seat.")
            Exit Sub
        End If

        Try
            conDatabase.Open()
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intFlightPassengerID) FROM TFlightPassengers", conDatabase).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TFlightPassengers (intFlightPassengerID, intFlightID, intPassengerID, strSeat) VALUES (" & intNextID & ", " & cboFlights.SelectedValue & ", " & intPassengerID & ", '" & txtSeat.Text & "')"
            Dim cmd As New SQLiteCommand(strInsert, conDatabase)
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Flight booked!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class