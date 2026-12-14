<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddPilot
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents lblFirst As Label, lblLast As Label, lblEmp As Label, lblHire As Label, lblTerm As Label, lblLic As Label, lblRole As Label
    Friend WithEvents txtFirstName As TextBox, txtLastName As TextBox, txtEmployeeID As TextBox
    Friend WithEvents dtmDateOfHire As DateTimePicker, dtmDateOfTermination As DateTimePicker, dtmDateOfLicense As DateTimePicker
    Friend WithEvents cboPilotRole As ComboBox
    Friend WithEvents btnSubmit As Button, btnExit As Button

    Private Sub InitializeComponent()
        Me.lblFirst = New Label() : Me.lblLast = New Label() : Me.lblEmp = New Label() : Me.lblHire = New Label() : Me.lblTerm = New Label() : Me.lblLic = New Label() : Me.lblRole = New Label()
        Me.txtFirstName = New TextBox() : Me.txtLastName = New TextBox() : Me.txtEmployeeID = New TextBox()
        Me.dtmDateOfHire = New DateTimePicker() : Me.dtmDateOfTermination = New DateTimePicker() : Me.dtmDateOfLicense = New DateTimePicker()
        Me.cboPilotRole = New ComboBox()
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

        Me.lblLic.Text = "Date of License:" : Me.lblLic.Location = New System.Drawing.Point(20, 198) : Me.lblLic.AutoSize = True
        Me.dtmDateOfLicense.Name = "dtmDateOfLicense" : Me.dtmDateOfLicense.Location = New System.Drawing.Point(150, 195) : Me.dtmDateOfLicense.Size = New System.Drawing.Size(180, 23)

        Me.lblRole.Text = "Pilot Role:" : Me.lblRole.Location = New System.Drawing.Point(20, 233) : Me.lblRole.AutoSize = True
        Me.cboPilotRole.Name = "cboPilotRole" : Me.cboPilotRole.Location = New System.Drawing.Point(150, 230) : Me.cboPilotRole.Size = New System.Drawing.Size(180, 23)

        Me.btnSubmit.Name = "btnSubmit" : Me.btnSubmit.Text = "Submit" : Me.btnSubmit.Location = New System.Drawing.Point(60, 280) : Me.btnSubmit.Size = New System.Drawing.Size(100, 30)
        Me.btnExit.Name = "btnExit" : Me.btnExit.Text = "Exit" : Me.btnExit.Location = New System.Drawing.Point(190, 280) : Me.btnExit.Size = New System.Drawing.Size(100, 30)

        Me.ClientSize = New System.Drawing.Size(360, 340)
        Me.Controls.AddRange(New Control() {Me.lblFirst, Me.txtFirstName, Me.lblLast, Me.txtLastName, Me.lblEmp, Me.txtEmployeeID, Me.lblHire, Me.dtmDateOfHire, Me.lblTerm, Me.dtmDateOfTermination, Me.lblLic, Me.dtmDateOfLicense, Me.lblRole, Me.cboPilotRole, Me.btnSubmit, Me.btnExit})
        Me.Name = "frmAddPilot"
        Me.Text = "Add Pilot"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class