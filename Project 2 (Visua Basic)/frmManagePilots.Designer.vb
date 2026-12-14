<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmManagePilots
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents btnAddPilot As Button
    Friend WithEvents btnAddPilotToFlight As Button
    Friend WithEvents btnExit As Button

    Private Sub InitializeComponent()
        Me.btnAddPilot = New Button()
        Me.btnAddPilotToFlight = New Button()
        Me.btnExit = New Button()
        Me.SuspendLayout()

        Me.btnAddPilot.Location = New System.Drawing.Point(80, 40)
        Me.btnAddPilot.Name = "btnAddPilot"
        Me.btnAddPilot.Size = New System.Drawing.Size(160, 35)
        Me.btnAddPilot.Text = "Add Pilot"

        Me.btnAddPilotToFlight.Location = New System.Drawing.Point(80, 95)
        Me.btnAddPilotToFlight.Name = "btnAddPilotToFlight"
        Me.btnAddPilotToFlight.Size = New System.Drawing.Size(160, 35)
        Me.btnAddPilotToFlight.Text = "Add Pilots to Flights"

        Me.btnExit.Location = New System.Drawing.Point(80, 150)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(160, 35)
        Me.btnExit.Text = "Exit"

        Me.ClientSize = New System.Drawing.Size(320, 230)
        Me.Controls.Add(Me.btnAddPilot)
        Me.Controls.Add(Me.btnAddPilotToFlight)
        Me.Controls.Add(Me.btnExit)
        Me.Name = "frmManagePilots"
        Me.Text = "Manage Pilots"
        Me.ResumeLayout(False)
    End Sub
End Class