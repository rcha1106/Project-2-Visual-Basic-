Imports System.Data.SQLite

Public Class frmAttendantSelect
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")

    Private Sub frmAttendantSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim da As New SQLiteDataAdapter("SELECT intAttendantID, strFirstName || ' ' || strLastName AS FullName FROM TAttendants", conDatabase)
            Dim dt As New DataTable
            conDatabase.Open()
            da.Fill(dt)
            conDatabase.Close()

            cboAttendants.ValueMember = "intAttendantID"
            cboAttendants.DisplayMember = "FullName"
            cboAttendants.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboAttendants.SelectedIndex = -1 Then
            MessageBox.Show("Please select an attendant.")
            Exit Sub
        End If
        Dim frmMenu As New frmAttendantMenu(CInt(cboAttendants.SelectedValue))
        frmMenu.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class