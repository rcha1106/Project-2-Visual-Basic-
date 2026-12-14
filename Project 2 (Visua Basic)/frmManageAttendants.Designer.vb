<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmManageAttendants
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents btnAddAttendant As Button
    Friend WithEvents btnAddAttendantToFlight As Button
    Friend WithEvents btnExit As Button

    Private Sub InitializeComponent()
        Me.btnAddAttendant = New Button()
        Me.btnAddAttendantToFlight = New Button()
        Me.btnExit = New Button()
        Me.SuspendLayout()

        Me.btnAddAttendant.Location = New System.Drawing.Point(80, 40)
        Me.btnAddAttendant.Name = "btnAddAttendant"
        Me.btnAddAttendant.Size = New System.Drawing.Size(160, 35)
        Me.btnAddAttendant.Text = "Add Attendant"

        Me.btnAddAttendantToFlight.Location = New System.Drawing.Point(80, 95)
        Me.btnAddAttendantToFlight.Name = "btnAddAttendantToFlight"
        Me.btnAddAttendantToFlight.Size = New System.Drawing.Size(160, 35)
        Me.btnAddAttendantToFlight.Text = "Add Attendants to Flights"

        Me.btnExit.Location = New System.Drawing.Point(80, 150)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(160, 35)
        Me.btnExit.Text = "Exit"

        Me.ClientSize = New System.Drawing.Size(320, 230)
        Me.Controls.Add(Me.btnAddAttendant)
        Me.Controls.Add(Me.btnAddAttendantToFlight)
        Me.Controls.Add(Me.btnExit)
        Me.Name = "frmManageAttendants"
        Me.Text = "Manage Attendants"
        Me.ResumeLayout(False)
    End Sub
End Class