Imports System.Data.SQLite

Public Class frmAddCustomer

    Private Sub frmAddCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim daStates As New SQLiteDataAdapter("SELECT intStateID, strState FROM TStates", conn)
            Dim dtStates As New DataTable

            daStates.Fill(dtStates)

            cboState.ValueMember = "intStateID"
            cboState.DisplayMember = "strState"
            cboState.DataSource = dtStates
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
            Dim objMax As Object = New SQLiteCommand("SELECT MAX(intPassengerID) FROM TPassengers", conn).ExecuteScalar()
            Dim intNextID As Integer = If(IsDBNull(objMax) OrElse objMax Is Nothing, 1, CInt(objMax) + 1)

            Dim strInsert As String = "INSERT INTO TPassengers (intPassengerID, strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail, strPassengerLoginID, strPassengerPassword) VALUES (@ID, @FirstName, @LastName, @Address, @City, @StateID, @Zip, @Phone, @Email, @LoginID, @Password)"
            Using cmd As New SQLiteCommand(strInsert, conn)
                cmd.Parameters.AddWithValue("@ID", intNextID)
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
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Customer added! You can now log in with your Login ID and Password.")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class