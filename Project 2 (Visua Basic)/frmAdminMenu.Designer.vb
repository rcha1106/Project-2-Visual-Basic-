<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdminMenu
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents btnManagePilots As Button
    Friend WithEvents btnManageAttendants As Button
    Friend WithEvents btnExit As Button

    Private Sub InitializeComponent()
        Me.btnManagePilots = New Button()
        Me.btnManageAttendants = New Button()
        Me.btnExit = New Button()
        Me.SuspendLayout()

        Me.btnManagePilots.Location = New System.Drawing.Point(80, 40)
        Me.btnManagePilots.Name = "btnManagePilots"
        Me.btnManagePilots.Size = New System.Drawing.Size(160, 35)
        Me.btnManagePilots.Text = "Manage Pilots"

        Me.btnManageAttendants.Location = New System.Drawing.Point(80, 95)
        Me.btnManageAttendants.Name = "btnManageAttendants"
        Me.btnManageAttendants.Size = New System.Drawing.Size(160, 35)
        Me.btnManageAttendants.Text = "Manage Attendants"

        Me.btnExit.Location = New System.Drawing.Point(80, 150)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(160, 35)
        Me.btnExit.Text = "Exit"

        Me.ClientSize = New System.Drawing.Size(320, 230)
        Me.Controls.Add(Me.btnManagePilots)
        Me.Controls.Add(Me.btnManageAttendants)
        Me.Controls.Add(Me.btnExit)
        Me.Name = "frmAdminMenu"
        Me.Text = "Admin Main Menu"
        Me.ResumeLayout(False)
    End Sub
End Class