Public Class frmManagePilots
    Private Sub btnAddPilot_Click(sender As Object, e As EventArgs) Handles btnAddPilot.Click
        Dim frmAdd As New frmAddPilot
        frmAdd.ShowDialog()
    End Sub

    Private Sub btnAddPilotToFlight_Click(sender As Object, e As EventArgs) Handles btnAddPilotToFlight.Click
        Dim frmAssign As New frmAddPilotToFlight
        frmAssign.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class