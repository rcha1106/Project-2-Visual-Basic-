<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddAttendant
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents lblFirst As Label, lblLast As Label, lblEmp As Label, lblHire As Label, lblTerm As Label
    Friend WithEvents txtFirstName As TextBox, txtLastName As TextBox, txtEmployeeID As TextBox
    Friend WithEvents dtmDateOfHire As DateTimePicker, dtmDateOfTermination As DateTimePicker
    Friend WithEvents btnSubmit As Button, btnExit As Button

    Private Sub InitializeComponent()
        Me.lblFirst = New Label() : Me.lblLast = New Label() : Me.lblEmp = New Label() : Me.lblHire = New Label() : Me.lblTerm = New Label()
        Me.txtFirstName = New TextBox() : Me.txtLastName = New TextBox() : Me.txtEmployeeID = New TextBox()
        Me.dtmDateOfHire = New DateTimePicker() : Me.dtmDateOfTermination = New DateTimePicker()
        Me.btnSubmit = New Button() : Me.btnExit = New Button()
        Me.SuspendLayout()

        Me.lblFirst.Text = "First Name:" : Me.lblFirst.Location = New System.Drawing.Point(20, 23) : Me.lblFirst.AutoSize = True
        Me.txtFirstName.Name = "txtFirstName" : Me.txtFirstName.Location = New System.Drawing.Point(150, 20) : Me.txtFirstName.Size = New System.Drawing.Size(180, 23)

        Me.lblLast.Text = "Last Name:" : Me.lblLast.Location = New System.Drawing.Point(20, 58) : Me.lblLast.AutoSize = True
        Me.txtLastName.Name = "txtLastName" : Me.txtLastName.Location = New System.Drawing.Point(150, 55) : Me.txtLastName.Size = New System.Drawing.Size(180, 23)

        Me.lblEmp.Text = "Employee ID:" : Me.lblEmp.Location = New System.Drawing.Point(20, 93) : Me.lblEmp.AutoSize = True
        Me.txtEmployeeID.Name = "txtEmployeeID" : Me.txtEmployeeID.Location = New System.Drawing.Point(150, 90) : Me.txtEmployeeID.Size = New System.Drawing.Size(180, 23)

        Me.lblHire.Text = "Date of Hire:" : Me.lblHire.Location = New System.Drawing.Point(20, 128) : Me.lblHire.AutoSize = True
        Me.dtmDateOfHire.Name = "dtmDateOfHire" : Me.dtmDateOfHire.Location = New System.Drawing.Point(150, 125) : Me.dtmDateOfHire.Size = New System.Drawing.Size(180, 23)

        Me.lblTerm.Text = "Date of Termination:" : Me.lblTerm.Location = New System.Drawing.Point(20, 163) : Me.lblTerm.AutoSize = True
        Me.dtmDateOfTermination.Name = "dtmDateOfTermination" : Me.dtmDateOfTermination.Location = New System.Drawing.Point(150, 160) : Me.dtmDateOfTermination.Size = New System.Drawing.Size(180, 23)

        Me.btnSubmit.Name = "btnSubmit" : Me.btnSubmit.Text = "Submit" : Me.btnSubmit.Location = New System.Drawing.Point(60, 215) : Me.btnSubmit.Size = New System.Drawing.Size(100, 30)
        Me.btnExit.Name = "btnExit" : Me.btnExit.Text = "Exit" : Me.btnExit.Location = New System.Drawing.Point(190, 215) : Me.btnExit.Size = New System.Drawing.Size(100, 30)

        Me.ClientSize = New System.Drawing.Size(360, 275)
        Me.Controls.AddRange(New Control() {Me.lblFirst, Me.txtFirstName, Me.lblLast, Me.txtLastName, Me.lblEmp, Me.txtEmployeeID, Me.lblHire, Me.dtmDateOfHire, Me.lblTerm, Me.dtmDateOfTermination, Me.btnSubmit, Me.btnExit})
        Me.Name = "frmAddAttendant"
        Me.Text = "Add Attendant"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class