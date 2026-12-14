Public Class frmManageAttendants
    Private Sub btnAddAttendant_Click(sender As Object, e As EventArgs) Handles btnAddAttendant.Click
        Dim frmAdd As New frmAddAttendant
        frmAdd.ShowDialog()
    End Sub

    Private Sub btnAddAttendantToFlight_Click(sender As Object, e As EventArgs) Handles btnAddAttendantToFlight.Click
        Dim frmAssign As New frmAddAttendantToFlight
        frmAssign.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class