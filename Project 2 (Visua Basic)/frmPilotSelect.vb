Imports System.Data.SQLite

Public Class frmPilotSelect
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")

    Private Sub frmPilotSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = "SELECT intPilotID, strFirstName || ' ' || strLastName AS FullName FROM TPilots"
            Dim da As New SQLiteDataAdapter(strSelect, conDatabase)
            Dim dt As New DataTable
            conDatabase.Open()
            da.Fill(dt)
            conDatabase.Close()

            cboPilots.ValueMember = "intPilotID"
            cboPilots.DisplayMember = "FullName"
            cboPilots.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboPilots.SelectedIndex = -1 Then
            MessageBox.Show("Please select a pilot.")
            Exit Sub
        End If
        Dim frmMenu As New frmPilotMenu(CInt(cboPilots.SelectedValue))
        frmMenu.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class