<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddPilot
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.lblEmployeeID = New System.Windows.Forms.Label()
        Me.lblHireDate = New System.Windows.Forms.Label()
        Me.lblTermDate = New System.Windows.Forms.Label()
        Me.lblLicenseDate = New System.Windows.Forms.Label()
        Me.lblPilotRole = New System.Windows.Forms.Label()
        Me.lblLoginID = New System.Windows.Forms.Label()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtEmployeeID = New System.Windows.Forms.TextBox()
        Me.dtmDateOfHire = New System.Windows.Forms.DateTimePicker()
        Me.dtmDateOfTermination = New System.Windows.Forms.DateTimePicker()
        Me.dtmDateOfLicense = New System.Windows.Forms.DateTimePicker()
        Me.cboPilotRole = New System.Windows.Forms.ComboBox()
        Me.txtLoginID = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Location = New System.Drawing.Point(30, 25)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(66, 15)
        Me.lblFirstName.TabIndex = 0
        Me.lblFirstName.Text = "First Name:"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(160, 22)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(185, 23)
        Me.txtFirstName.TabIndex = 1
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Location = New System.Drawing.Point(30, 60)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(65, 15)
        Me.lblLastName.TabIndex = 2
        Me.lblLastName.Text = "Last Name:"
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(160, 57)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(185, 23)
        Me.txtLastName.TabIndex = 3
        '
        'lblEmployeeID
        '
        Me.lblEmployeeID.AutoSize = True
        Me.lblEmployeeID.Location = New System.Drawing.Point(30, 95)
        Me.lblEmployeeID.Name = "lblEmployeeID"
        Me.lblEmployeeID.Size = New System.Drawing.Size(76, 15)
        Me.lblEmployeeID.TabIndex = 4
        Me.lblEmployeeID.Text = "Employee ID:"
        '
        'txtEmployeeID
        '
        Me.txtEmployeeID.Location = New System.Drawing.Point(160, 92)
        Me.txtEmployeeID.Name = "txtEmployeeID"
        Me.txtEmployeeID.Size = New System.Drawing.Size(185, 23)
        Me.txtEmployeeID.TabIndex = 5
        '
        'lblHireDate
        '
        Me.lblHireDate.AutoSize = True
        Me.lblHireDate.Location = New System.Drawing.Point(30, 130)
        Me.lblHireDate.Name = "lblHireDate"
        Me.lblHireDate.Size = New System.Drawing.Size(76, 15)
        Me.lblHireDate.TabIndex = 6
        Me.lblHireDate.Text = "Date of Hire:"
        '
        'dtmDateOfHire
        '
        Me.dtmDateOfHire.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtmDateOfHire.Location = New System.Drawing.Point(160, 127)
        Me.dtmDateOfHire.Name = "dtmDateOfHire"
        Me.dtmDateOfHire.Size = New System.Drawing.Size(185, 23)
        Me.dtmDateOfHire.TabIndex = 7
        '
        'lblTermDate
        '
        Me.lblTermDate.AutoSize = True
        Me.lblTermDate.Location = New System.Drawing.Point(30, 165)
        Me.lblTermDate.Name = "lblTermDate"
        Me.lblTermDate.Size = New System.Drawing.Size(117, 15)
        Me.lblTermDate.TabIndex = 8
        Me.lblTermDate.Text = "Date of Termination:"
        '
        'dtmDateOfTermination
        '
        Me.dtmDateOfTermination.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtmDateOfTermination.Location = New System.Drawing.Point(160, 162)
        Me.dtmDateOfTermination.Name = "dtmDateOfTermination"
        Me.dtmDateOfTermination.Size = New System.Drawing.Size(185, 23)
        Me.dtmDateOfTermination.TabIndex = 9
        '
        'lblLicenseDate
        '
        Me.lblLicenseDate.AutoSize = True
        Me.lblLicenseDate.Location = New System.Drawing.Point(30, 200)
        Me.lblLicenseDate.Name = "lblLicenseDate"
        Me.lblLicenseDate.Size = New System.Drawing.Size(92, 15)
        Me.lblLicenseDate.TabIndex = 10
        Me.lblLicenseDate.Text = "Date of License:"
        '
        'dtmDateOfLicense
        '
        Me.dtmDateOfLicense.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtmDateOfLicense.Location = New System.Drawing.Point(160, 197)
        Me.dtmDateOfLicense.Name = "dtmDateOfLicense"
        Me.dtmDateOfLicense.Size = New System.Drawing.Size(185, 23)
        Me.dtmDateOfLicense.TabIndex = 11
        '
        'lblPilotRole
        '
        Me.lblPilotRole.AutoSize = True
        Me.lblPilotRole.Location = New System.Drawing.Point(30, 235)
        Me.lblPilotRole.Name = "lblPilotRole"
        Me.lblPilotRole.Size = New System.Drawing.Size(59, 15)
        Me.lblPilotRole.TabIndex = 12
        Me.lblPilotRole.Text = "Pilot Role:"
        '
        'cboPilotRole
        '
        Me.cboPilotRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPilotRole.FormattingEnabled = True
        Me.cboPilotRole.Location = New System.Drawing.Point(160, 232)
        Me.cboPilotRole.Name = "cboPilotRole"
        Me.cboPilotRole.Size = New System.Drawing.Size(185, 23)
        Me.cboPilotRole.TabIndex = 13
        '
        'lblLoginID
        '
        Me.lblLoginID.AutoSize = True
        Me.lblLoginID.Location = New System.Drawing.Point(30, 270)
        Me.lblLoginID.Name = "lblLoginID"
        Me.lblLoginID.Size = New System.Drawing.Size(50, 15)
        Me.lblLoginID.TabIndex = 14
        Me.lblLoginID.Text = "Login ID:"
        '
        'txtLoginID
        '
        Me.txtLoginID.Location = New System.Drawing.Point(160, 267)
        Me.txtLoginID.Name = "txtLoginID"
        Me.txtLoginID.Size = New System.Drawing.Size(185, 23)
        Me.txtLoginID.TabIndex = 15
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(30, 305)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(60, 15)
        Me.lblPassword.TabIndex = 16
        Me.lblPassword.Text = "Password:"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(160, 302)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(185, 23)
        Me.txtPassword.TabIndex = 17
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(65, 350)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(105, 32)
        Me.btnSubmit.TabIndex = 18
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(195, 350)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(105, 32)
        Me.btnExit.TabIndex = 19
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmAddPilot
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(380, 405)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtLoginID)
        Me.Controls.Add(Me.lblLoginID)
        Me.Controls.Add(Me.cboPilotRole)
        Me.Controls.Add(Me.lblPilotRole)
        Me.Controls.Add(Me.dtmDateOfLicense)
        Me.Controls.Add(Me.lblLicenseDate)
        Me.Controls.Add(Me.dtmDateOfTermination)
        Me.Controls.Add(Me.lblTermDate)
        Me.Controls.Add(Me.dtmDateOfHire)
        Me.Controls.Add(Me.lblHireDate)
        Me.Controls.Add(Me.txtEmployeeID)
        Me.Controls.Add(Me.lblEmployeeID)
        Me.Controls.Add(Me.txtLastName)
        Me.Controls.Add(Me.lblLastName)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.lblFirstName)
        Me.Name = "frmAddPilot"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Add Pilot"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblEmployeeID As Label
    Friend WithEvents lblHireDate As Label
    Friend WithEvents lblTermDate As Label
    Friend WithEvents lblLicenseDate As Label
    Friend WithEvents lblPilotRole As Label
    Friend WithEvents lblLoginID As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents dtmDateOfHire As DateTimePicker
    Friend WithEvents dtmDateOfTermination As DateTimePicker
    Friend WithEvents dtmDateOfLicense As DateTimePicker
    Friend WithEvents cboPilotRole As ComboBox
    Friend WithEvents txtLoginID As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
End Class