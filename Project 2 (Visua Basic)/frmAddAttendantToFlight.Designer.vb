<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddAttendantToFlight
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents lblAttendant As Label, lblFlight As Label
    Friend WithEvents cboAttendants As ComboBox, cboFlights As ComboBox
    Friend WithEvents btnSubmit As Button, btnExit As Button

    Private Sub InitializeComponent()
        Me.lblAttendant = New Label() : Me.lblFlight = New Label()
        Me.cboAttendants = New ComboBox() : Me.cboFlights = New ComboBox()
        Me.btnSubmit = New Button() : Me.btnExit = New Button()
        Me.SuspendLayout()

        Me.lblAttendant.Text = "Select Attendant:" : Me.lblAttendant.Location = New System.Drawing.Point(25, 33) : Me.lblAttendant.AutoSize = True
        Me.cboAttendants.Name = "cboAttendants" : Me.cboAttendants.Location = New System.Drawing.Point(135, 30) : Me.cboAttendants.Size = New System.Drawing.Size(200, 23)

        Me.lblFlight.Text = "Select Flight:" : Me.lblFlight.Location = New System.Drawing.Point(25, 78) : Me.lblFlight.AutoSize = True
        Me.cboFlights.Name = "cboFlights" : Me.cboFlights.Location = New System.Drawing.Point(135, 75) : Me.cboFlights.Size = New System.Drawing.Size(200, 23)

        Me.btnSubmit.Name = "btnSubmit" : Me.btnSubmit.Text = "Submit" : Me.btnSubmit.Location = New System.Drawing.Point(60, 135) : Me.btnSubmit.Size = New System.Drawing.Size(100, 30)
        Me.btnExit.Name = "btnExit" : Me.btnExit.Text = "Exit" : Me.btnExit.Location = New System.Drawing.Point(200, 135) : Me.btnExit.Size = New System.Drawing.Size(100, 30)

        Me.ClientSize = New System.Drawing.Size(365, 200)
        Me.Controls.AddRange(New Control() {Me.lblAttendant, Me.cboAttendants, Me.lblFlight, Me.cboFlights, Me.btnSubmit, Me.btnExit})
        Me.Name = "frmAddAttendantToFlight"
        Me.Text = "Add Attendant to Flight"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class