Imports System.Data.SQLite

Public Class frmAddCustomer
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")

    Private Sub frmAddCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daStates As New SQLiteDataAdapter("SELECT intStateID, strState FROM TStates", conDatabase)
            Dim dtStates As New DataTable
            conDatabase.Open()
            daStates.Fill(dtStates)
            conDatabase.Close()

            cboState.ValueMember = "intStateID"
            cboState.DisplayMember = "strState"
            cboState.DataSource = dtStates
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
            conDatabase.Open()
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intPassengerID) FROM TPassengers", conDatabase).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TPassengers (intPassengerID, strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail) VALUES (" & intNextID & ", '" & txtFirstName.Text & "', '" & txtLastName.Text & "', '" & txtAddress.Text & "', '" & txtCity.Text & "', " & cboState.SelectedValue & ", '" & txtZip.Text & "', '" & txtPhoneNumber.Text & "', '" & txtEmail.Text & "')"
            Dim cmd As New SQLiteCommand(strInsert, conDatabase)
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Customer added!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class