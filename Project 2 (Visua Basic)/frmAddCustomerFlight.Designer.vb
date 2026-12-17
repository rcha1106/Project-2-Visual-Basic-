<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddCustomerFlight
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
        Me.lblFlight = New System.Windows.Forms.Label()
        Me.cboFlights = New System.Windows.Forms.ComboBox()
        Me.lblSeat = New System.Windows.Forms.Label()
        Me.txtSeat = New System.Windows.Forms.TextBox()
        Me.lblAge = New System.Windows.Forms.Label()
        Me.nudAge = New System.Windows.Forms.NumericUpDown()
        Me.radReservedSeat = New System.Windows.Forms.RadioButton()
        Me.radCheckInSeat = New System.Windows.Forms.RadioButton()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        CType(Me.nudAge, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblFlight
        '
        Me.lblFlight.AutoSize = True
        Me.lblFlight.Location = New System.Drawing.Point(30, 25)
        Me.lblFlight.Name = "lblFlight"
        Me.lblFlight.Size = New System.Drawing.Size(75, 15)
        Me.lblFlight.TabIndex = 0
        Me.lblFlight.Text = "Select Flight:"
        '
        'cboFlights
        '
        Me.cboFlights.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFlights.FormattingEnabled = True
        Me.cboFlights.Location = New System.Drawing.Point(130, 22)
        Me.cboFlights.Name = "cboFlights"
        Me.cboFlights.Size = New System.Drawing.Size(220, 23)
        Me.cboFlights.TabIndex = 1
        '
        'lblSeat
        '
        Me.lblSeat.AutoSize = True
        Me.lblSeat.Location = New System.Drawing.Point(30, 62)
        Me.lblSeat.Name = "lblSeat"
        Me.lblSeat.Size = New System.Drawing.Size(32, 15)
        Me.lblSeat.TabIndex = 2
        Me.lblSeat.Text = "Seat:"
        '
        'txtSeat
        '
        Me.txtSeat.Location = New System.Drawing.Point(130, 59)
        Me.txtSeat.Name = "txtSeat"
        Me.txtSeat.Size = New System.Drawing.Size(120, 23)
        Me.txtSeat.TabIndex = 3
        '
        'lblAge
        '
        Me.lblAge.AutoSize = True
        Me.lblAge.Location = New System.Drawing.Point(30, 99)
        Me.lblAge.Name = "lblAge"
        Me.lblAge.Size = New System.Drawing.Size(84, 15)
        Me.lblAge.TabIndex = 4
        Me.lblAge.Text = "Passenger Age:"
        '
        'nudAge
        '
        Me.nudAge.Location = New System.Drawing.Point(130, 97)
        Me.nudAge.Maximum = New Decimal(New Integer() {120, 0, 0, 0})
        Me.nudAge.Name = "nudAge"
        Me.nudAge.Size = New System.Drawing.Size(80, 23)
        Me.nudAge.TabIndex = 5
        Me.nudAge.Value = New Decimal(New Integer() {30, 0, 0, 0})
        '
        'radReservedSeat
        '
        Me.radReservedSeat.AutoSize = True
        Me.radReservedSeat.Location = New System.Drawing.Point(35, 140)
        Me.radReservedSeat.Name = "radReservedSeat"
        Me.radReservedSeat.Size = New System.Drawing.Size(150, 19)
        Me.radReservedSeat.TabIndex = 6
        Me.radReservedSeat.Text = "Reserved Seat ($0.00)"
        Me.radReservedSeat.UseVisualStyleBackColor = True
        '
        'radCheckInSeat
        '
        Me.radCheckInSeat.AutoSize = True
        Me.radCheckInSeat.Location = New System.Drawing.Point(35, 170)
        Me.radCheckInSeat.Name = "radCheckInSeat"
        Me.radCheckInSeat.Size = New System.Drawing.Size(220, 19)
        Me.radCheckInSeat.TabIndex = 7
        Me.radCheckInSeat.Text = "Designated Seat at Check In ($0.00)"
        Me.radCheckInSeat.UseVisualStyleBackColor = True
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(65, 215)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(110, 32)
        Me.btnSubmit.TabIndex = 8
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(205, 215)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(110, 32)
        Me.btnExit.TabIndex = 9
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmAddCustomerFlight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(385, 275)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.radCheckInSeat)
        Me.Controls.Add(Me.radReservedSeat)
        Me.Controls.Add(Me.nudAge)
        Me.Controls.Add(Me.lblAge)
        Me.Controls.Add(Me.txtSeat)
        Me.Controls.Add(Me.lblSeat)
        Me.Controls.Add(Me.cboFlights)
        Me.Controls.Add(Me.lblFlight)
        Me.Name = "frmAddCustomerFlight"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Book Flight"
        CType(Me.nudAge, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblFlight As Label
    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents lblSeat As Label
    Friend WithEvents txtSeat As TextBox
    Friend WithEvents lblAge As Label
    Friend WithEvents nudAge As NumericUpDown
    Friend WithEvents radReservedSeat As RadioButton
    Friend WithEvents radCheckInSeat As RadioButton
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
End Class