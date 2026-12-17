<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddFlight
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
        Me.lblFlightNumber = New System.Windows.Forms.Label()
        Me.lblFlightDate = New System.Windows.Forms.Label()
        Me.lblDepTime = New System.Windows.Forms.Label()
        Me.lblLandTime = New System.Windows.Forms.Label()
        Me.lblFromAirport = New System.Windows.Forms.Label()
        Me.lblToAirport = New System.Windows.Forms.Label()
        Me.lblMilesFlown = New System.Windows.Forms.Label()
        Me.lblPlane = New System.Windows.Forms.Label()
        Me.txtFlightNumber = New System.Windows.Forms.TextBox()
        Me.dtmFlightDate = New System.Windows.Forms.DateTimePicker()
        Me.dtmDepartureTime = New System.Windows.Forms.DateTimePicker()
        Me.dtmLandingTime = New System.Windows.Forms.DateTimePicker()
        Me.cboFromAirport = New System.Windows.Forms.ComboBox()
        Me.cboToAirport = New System.Windows.Forms.ComboBox()
        Me.txtMilesFlown = New System.Windows.Forms.TextBox()
        Me.cboPlane = New System.Windows.Forms.ComboBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblFlightNumber
        '
        Me.lblFlightNumber.AutoSize = True
        Me.lblFlightNumber.Location = New System.Drawing.Point(30, 25)
        Me.lblFlightNumber.Name = "lblFlightNumber"
        Me.lblFlightNumber.Size = New System.Drawing.Size(85, 15)
        Me.lblFlightNumber.TabIndex = 0
        Me.lblFlightNumber.Text = "Flight Number:"
        '
        'txtFlightNumber
        '
        Me.txtFlightNumber.Location = New System.Drawing.Point(160, 22)
        Me.txtFlightNumber.Name = "txtFlightNumber"
        Me.txtFlightNumber.Size = New System.Drawing.Size(185, 23)
        Me.txtFlightNumber.TabIndex = 1
        '
        'lblFlightDate
        '
        Me.lblFlightDate.AutoSize = True
        Me.lblFlightDate.Location = New System.Drawing.Point(30, 60)
        Me.lblFlightDate.Name = "lblFlightDate"
        Me.lblFlightDate.Size = New System.Drawing.Size(67, 15)
        Me.lblFlightDate.TabIndex = 2
        Me.lblFlightDate.Text = "Flight Date:"
        '
        'dtmFlightDate
        '
        Me.dtmFlightDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtmFlightDate.Location = New System.Drawing.Point(160, 57)
        Me.dtmFlightDate.Name = "dtmFlightDate"
        Me.dtmFlightDate.Size = New System.Drawing.Size(185, 23)
        Me.dtmFlightDate.TabIndex = 3
        '
        'lblDepTime
        '
        Me.lblDepTime.AutoSize = True
        Me.lblDepTime.Location = New System.Drawing.Point(30, 95)
        Me.lblDepTime.Name = "lblDepTime"
        Me.lblDepTime.Size = New System.Drawing.Size(92, 15)
        Me.lblDepTime.TabIndex = 4
        Me.lblDepTime.Text = "Departure Time:"
        '
        'dtmDepartureTime
        '
        Me.dtmDepartureTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtmDepartureTime.Location = New System.Drawing.Point(160, 92)
        Me.dtmDepartureTime.Name = "dtmDepartureTime"
        Me.dtmDepartureTime.ShowUpDown = True
        Me.dtmDepartureTime.Size = New System.Drawing.Size(185, 23)
        Me.dtmDepartureTime.TabIndex = 5
        '
        'lblLandTime
        '
        Me.lblLandTime.AutoSize = True
        Me.lblLandTime.Location = New System.Drawing.Point(30, 130)
        Me.lblLandTime.Name = "lblLandTime"
        Me.lblLandTime.Size = New System.Drawing.Size(82, 15)
        Me.lblLandTime.TabIndex = 6
        Me.lblLandTime.Text = "Landing Time:"
        '
        'dtmLandingTime
        '
        Me.dtmLandingTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtmLandingTime.Location = New System.Drawing.Point(160, 127)
        Me.dtmLandingTime.Name = "dtmLandingTime"
        Me.dtmLandingTime.ShowUpDown = True
        Me.dtmLandingTime.Size = New System.Drawing.Size(185, 23)
        Me.dtmLandingTime.TabIndex = 7
        '
        'lblFromAirport
        '
        Me.lblFromAirport.AutoSize = True
        Me.lblFromAirport.Location = New System.Drawing.Point(30, 165)
        Me.lblFromAirport.Name = "lblFromAirport"
        Me.lblFromAirport.Size = New System.Drawing.Size(76, 15)
        Me.lblFromAirport.TabIndex = 8
        Me.lblFromAirport.Text = "From Airport:"
        '
        'cboFromAirport
        '
        Me.cboFromAirport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFromAirport.FormattingEnabled = True
        Me.cboFromAirport.Location = New System.Drawing.Point(160, 162)
        Me.cboFromAirport.Name = "cboFromAirport"
        Me.cboFromAirport.Size = New System.Drawing.Size(185, 23)
        Me.cboFromAirport.TabIndex = 9
        '
        'lblToAirport
        '
        Me.lblToAirport.AutoSize = True
        Me.lblToAirport.Location = New System.Drawing.Point(30, 200)
        Me.lblToAirport.Name = "lblToAirport"
        Me.lblToAirport.Size = New System.Drawing.Size(61, 15)
        Me.lblToAirport.TabIndex = 10
        Me.lblToAirport.Text = "To Airport:"
        '
        'cboToAirport
        '
        Me.cboToAirport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboToAirport.FormattingEnabled = True
        Me.cboToAirport.Location = New System.Drawing.Point(160, 197)
        Me.cboToAirport.Name = "cboToAirport"
        Me.cboToAirport.Size = New System.Drawing.Size(185, 23)
        Me.cboToAirport.TabIndex = 11
        '
        'lblMilesFlown
        '
        Me.lblMilesFlown.AutoSize = True
        Me.lblMilesFlown.Location = New System.Drawing.Point(30, 235)
        Me.lblMilesFlown.Name = "lblMilesFlown"
        Me.lblMilesFlown.Size = New System.Drawing.Size(72, 15)
        Me.lblMilesFlown.TabIndex = 12
        Me.lblMilesFlown.Text = "Miles Flown:"
        '
        'txtMilesFlown
        '
        Me.txtMilesFlown.Location = New System.Drawing.Point(160, 232)
        Me.txtMilesFlown.Name = "txtMilesFlown"
        Me.txtMilesFlown.Size = New System.Drawing.Size(185, 23)
        Me.txtMilesFlown.TabIndex = 13
        '
        'lblPlane
        '
        Me.lblPlane.AutoSize = True
        Me.lblPlane.Location = New System.Drawing.Point(30, 270)
        Me.lblPlane.Name = "lblPlane"
        Me.lblPlane.Size = New System.Drawing.Size(39, 15)
        Me.lblPlane.TabIndex = 14
        Me.lblPlane.Text = "Plane:"
        '
        'cboPlane
        '
        Me.cboPlane.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPlane.FormattingEnabled = True
        Me.cboPlane.Location = New System.Drawing.Point(160, 267)
        Me.cboPlane.Name = "cboPlane"
        Me.cboPlane.Size = New System.Drawing.Size(185, 23)
        Me.cboPlane.TabIndex = 15
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(65, 315)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(105, 32)
        Me.btnSubmit.TabIndex = 16
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(195, 315)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(105, 32)
        Me.btnExit.TabIndex = 17
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmAddFlight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(380, 370)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.cboPlane)
        Me.Controls.Add(Me.lblPlane)
        Me.Controls.Add(Me.txtMilesFlown)
        Me.Controls.Add(Me.lblMilesFlown)
        Me.Controls.Add(Me.cboToAirport)
        Me.Controls.Add(Me.lblToAirport)
        Me.Controls.Add(Me.cboFromAirport)
        Me.Controls.Add(Me.lblFromAirport)
        Me.Controls.Add(Me.dtmLandingTime)
        Me.Controls.Add(Me.lblLandTime)
        Me.Controls.Add(Me.dtmDepartureTime)
        Me.Controls.Add(Me.lblDepTime)
        Me.Controls.Add(Me.dtmFlightDate)
        Me.Controls.Add(Me.lblFlightDate)
        Me.Controls.Add(Me.txtFlightNumber)
        Me.Controls.Add(Me.lblFlightNumber)
        Me.Name = "frmAddFlight"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create New Flight"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblFlightNumber As Label
    Friend WithEvents lblFlightDate As Label
    Friend WithEvents lblDepTime As Label
    Friend WithEvents lblLandTime As Label
    Friend WithEvents lblFromAirport As Label
    Friend WithEvents lblToAirport As Label
    Friend WithEvents lblMilesFlown As Label
    Friend WithEvents lblPlane As Label
    Friend WithEvents txtFlightNumber As TextBox
    Friend WithEvents dtmFlightDate As DateTimePicker
    Friend WithEvents dtmDepartureTime As DateTimePicker
    Friend WithEvents dtmLandingTime As DateTimePicker
    Friend WithEvents cboFromAirport As ComboBox
    Friend WithEvents cboToAirport As ComboBox
    Friend WithEvents txtMilesFlown As TextBox
    Friend WithEvents cboPlane As ComboBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
End Class