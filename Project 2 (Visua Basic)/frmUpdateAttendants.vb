Imports System.Data.SQLite

Public Class frmUpdateAttendants
    Dim conDatabase As New SQLiteConnection("Data Source=flyme2themoon.db;Version=3;")
    Dim intAttendantID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub frmUpdateAttendants_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conDatabase.Open()
            Dim dr As SQLiteDataReader = New SQLiteCommand("SELECT * FROM TAttendants WHERE intAttendantID = " & intAttendantID, conDatabase).ExecuteReader()
            If dr.Read() Then
                txtFirstName.Text = dr("strFirstName").ToString()
                txtLastName.Text = dr("strLastName").ToString()
                txtEmployeeID.Text = dr("strEmployeeID").ToString()
                txtDateOfHire.Text = dr("dtmDateOfHire").ToString()
                txtDateOfTermination.Text = dr("dtmDateOfTermination").ToString()
            End If
            dr.Close()
            conDatabase.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmployeeID.Text = "" Or txtDateOfHire.Text = "" Or txtDateOfTermination.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim strUpdate As String = "UPDATE TAttendants SET strFirstName = '" & txtFirstName.Text & "', strLastName = '" & txtLastName.Text & "', strEmployeeID = '" & txtEmployeeID.Text & "', dtmDateOfHire = '" & txtDateOfHire.Text & "', dtmDateOfTermination = '" & txtDateOfTermination.Text & "' WHERE intAttendantID = " & intAttendantID
            conDatabase.Open()
            Dim cmd As New SQLiteCommand(strUpdate, conDatabase)
            cmd.ExecuteNonQuery()
            conDatabase.Close()
            MessageBox.Show("Attendant updated!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If conDatabase.State = ConnectionState.Open Then conDatabase.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class