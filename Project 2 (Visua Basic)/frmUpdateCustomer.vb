Imports System.Data.SQLite

Public Class frmUpdateCustomer
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")
    Dim intPassengerID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPassengerID = intReceivedValue
    End Sub

    Private Sub frmUpdateCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daStates As New SQLiteDataAdapter("SELECT intStateID, strState FROM TStates", conDatabase)
            Dim dtStates As New DataTable
            conDatabase.Open()
            daStates.Fill(dtStates)

            cboState.ValueMember = "intStateID"
            cboState.DisplayMember = "strState"
            cboState.DataSource = dtStates

            Dim cmd As New SQLiteCommand("SELECT * FROM TPassengers WHERE intPassengerID = " & intPassengerID, conDatabase)
            Dim dr As SQLiteDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                txtFirstName.Text = dr("strFirstName").ToString()
                txtLastName.Text = dr("strLastName").ToString()
                txtAddress.Text = dr("strAddress").ToString()
                txtCity.Text = dr("strCity").ToString()
                cboState.SelectedValue = dr("intStateID")
                txtZip.Text = dr("strZip").ToString()
                txtPhoneNumber.Text = dr("strPhoneNumber").ToString()
                txtEmail.Text = dr("strEmail").ToString()
            End If
            dr.Close()
            conDatabase.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtAddress.Text = "" Or txtCity.Text = "" Or cboState.SelectedIndex = -1 Or txtZip.Text = "" Or txtPhoneNumber.Text = "" Or txtEmail.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim strUpdate As String = "UPDATE TPassengers SET strFirstName = '" & txtFirstName.Text & "', strLastName = '" & txtLastName.Text & "', strAddress = '" & txtAddress.Text & "', strCity = '" & txtCity.Text & "', intStateID = " & cboState.SelectedValue & ", strZip = '" & txtZip.Text & "', strPhoneNumber = '" & txtPhoneNumber.Text & "', strEmail = '" & txtEmail.Text & "' WHERE intPassengerID = " & intPassengerID
            Dim cmd As New SQLiteCommand(strUpdate, conDatabase)
            conDatabase.Open()
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Customer updated!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class