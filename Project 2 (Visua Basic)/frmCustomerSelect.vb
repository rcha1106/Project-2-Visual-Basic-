Imports System.Data.SQLite

Public Class frmCustomerSelect
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")

    Private Sub frmCustomerSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomers()
    End Sub

    Private Sub LoadCustomers()
        Try
            Dim strSelect As String = "SELECT intPassengerID, strFirstName || ' ' || strLastName AS FullName FROM TPassengers"
            Dim da As New SQLiteDataAdapter(strSelect, conDatabase)
            Dim dt As New DataTable
            conDatabase.Open()
            da.Fill(dt)
            conDatabase.Close()

            cboCustomers.ValueMember = "intPassengerID"
            cboCustomers.DisplayMember = "FullName"
            cboCustomers.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboCustomers.SelectedIndex = -1 Then
            MessageBox.Show("Please select a customer.")
            Exit Sub
        End If
        Dim frmMenu As New frmCustomerMenu(CInt(cboCustomers.SelectedValue))
        frmMenu.ShowDialog()
    End Sub

    Private Sub btnAddCustomer_Click(sender As Object, e As EventArgs) Handles btnAddCustomer.Click
        Dim frmAdd As New frmAddCustomer
        frmAdd.ShowDialog()
        LoadCustomers()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class