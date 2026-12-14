<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddPilotToFlight
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents lblPilot As Label, lblFlight As Label
    Friend WithEvents cboPilots As ComboBox, cboFlights As ComboBox
    Friend WithEvents btnSubmit As Button, btnExit As Button

    Private Sub InitializeComponent()
        Me.lblPilot = New Label() : Me.lblFlight = New Label()
        Me.cboPilots = New ComboBox() : Me.cboFlights = New ComboBox()
        Me.btnSubmit = New Button() : Me.btnExit = New Button()
        Me.SuspendLayout()

        Me.lblPilot.Text = "Select Pilot:" : Me.lblPilot.Location = New System.Drawing.Point(30, 33) : Me.lblPilot.AutoSize = True
        Me.cboPilots.Name = "cboPilots" : Me.cboPilots.Location = New System.Drawing.Point(130, 30) : Me.cboPilots.Size = New System.Drawing.Size(200, 23)

        Me.lblFlight.Text = "Select Flight:" : Me.lblFlight.Location = New System.Drawing.Point(30, 78) : Me.lblFlight.AutoSize = True
        Me.cboFlights.Name = "cboFlights" : Me.cboFlights.Location = New System.Drawing.Point(130, 75) : Me.cboFlights.Size = New System.Drawing.Size(200, 23)

        Me.btnSubmit.Name = "btnSubmit" : Me.btnSubmit.Text = "Submit" : Me.btnSubmit.Location = New System.Drawing.Point(60, 135) : Me.btnSubmit.Size = New System.Drawing.Size(100, 30)
        Me.btnExit.Name = "btnExit" : Me.btnExit.Text = "Exit" : Me.btnExit.Location = New System.Drawing.Point(200, 135) : Me.btnExit.Size = New System.Drawing.Size(100, 30)

        Me.ClientSize = New System.Drawing.Size(365, 200)
        Me.Controls.AddRange(New Control() {Me.lblPilot, Me.cboPilots, Me.lblFlight, Me.cboFlights, Me.btnSubmit, Me.btnExit})
        Me.Name = "frmAddPilotToFlight"
        Me.Text = "Add Pilot to Flight"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class