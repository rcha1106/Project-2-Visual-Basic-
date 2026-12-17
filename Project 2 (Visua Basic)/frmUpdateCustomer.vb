Imports System.Data.SQLite

Public Class frmUpdateCustomer

    Dim intPassengerID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPassengerID = intReceivedValue
    End Sub

    Private Sub frmUpdateCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daStates As New SQLiteDataAdapter("SELECT intStateID, strState FROM TStates", conn)
            Dim dtStates As New DataTable

            daStates.Fill(dtStates)

            cboState.ValueMember = "intStateID"
            cboState.DisplayMember = "strState"
            cboState.DataSource = dtStates

            Dim cmd As New SQLiteCommand("SELECT * FROM TPassengers WHERE intPassengerID = " & intPassengerID, conn)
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
                txtLoginID.Text = dr("strPassengerLoginID").ToString()
                txtPassword.Text = dr("strPassengerPassword").ToString()
            End If
            dr.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text = "" Or txtLastName.Text = "" Or txtAddress.Text = "" Or txtCity.Text = "" Or cboState.SelectedIndex = -1 Or txtZip.Text = "" Or txtPhoneNumber.Text = "" Or txtEmail.Text = "" Or txtLoginID.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Dim strUpdate As String = "UPDATE TPassengers SET strFirstName = @FirstName, strLastName = @LastName, strAddress = @Address, strCity = @City, intStateID = @StateID, strZip = @Zip, strPhoneNumber = @Phone, strEmail = @Email, strPassengerLoginID = @LoginID, strPassengerPassword = @Password WHERE intPassengerID = @ID"
            Using cmd As New SQLiteCommand(strUpdate, conn)
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim())
                cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim())
                cmd.Parameters.AddWithValue("@StateID", cboState.SelectedValue)
                cmd.Parameters.AddWithValue("@Zip", txtZip.Text.Trim())
                cmd.Parameters.AddWithValue("@Phone", txtPhoneNumber.Text.Trim())
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())
                cmd.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                cmd.Parameters.AddWithValue("@ID", intPassengerID)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Customer updated!")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class