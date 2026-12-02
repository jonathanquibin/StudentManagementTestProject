<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmStudentDetails
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend lblHeading As System.Windows.Forms.Label
    Friend lblStudentNumber As System.Windows.Forms.Label
    Friend valStudentNumber As System.Windows.Forms.Label
    Friend lblFirstName As System.Windows.Forms.Label
    Friend valFirstName As System.Windows.Forms.Label
    Friend lblLastName As System.Windows.Forms.Label
    Friend valLastName As System.Windows.Forms.Label
    Friend lblCourse As System.Windows.Forms.Label
    Friend valCourse As System.Windows.Forms.Label
    Friend lblEmail As System.Windows.Forms.Label
    Friend valEmail As System.Windows.Forms.Label
    Friend lblPhone As System.Windows.Forms.Label
    Friend valPhone As System.Windows.Forms.Label
    Friend lblDateOfBirth As System.Windows.Forms.Label
    Friend valDateOfBirth As System.Windows.Forms.Label
    Friend lblDateEnrolled As System.Windows.Forms.Label
    Friend valDateEnrolled As System.Windows.Forms.Label
    Friend btnClose As System.Windows.Forms.Button

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        lblHeading = New System.Windows.Forms.Label()
        lblStudentNumber = New System.Windows.Forms.Label()
        valStudentNumber = New System.Windows.Forms.Label()
        lblFirstName = New System.Windows.Forms.Label()
        valFirstName = New System.Windows.Forms.Label()
        lblLastName = New System.Windows.Forms.Label()
        valLastName = New System.Windows.Forms.Label()
        lblCourse = New System.Windows.Forms.Label()
        valCourse = New System.Windows.Forms.Label()
        lblEmail = New System.Windows.Forms.Label()
        valEmail = New System.Windows.Forms.Label()
        lblPhone = New System.Windows.Forms.Label()
        valPhone = New System.Windows.Forms.Label()
        lblDateOfBirth = New System.Windows.Forms.Label()
        valDateOfBirth = New System.Windows.Forms.Label()
        lblDateEnrolled = New System.Windows.Forms.Label()
        valDateEnrolled = New System.Windows.Forms.Label()
        btnClose = New System.Windows.Forms.Button()
        SuspendLayout()
        lblHeading.AutoSize = True
        lblHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 20.0!)
        lblHeading.ForeColor = System.Drawing.Color.FromArgb(25, 45, 70)
        lblHeading.Location = New System.Drawing.Point(28, 24)
        lblHeading.Name = "lblHeading"
        lblHeading.Text = "Student details"
        lblStudentNumber.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblStudentNumber.Location = New System.Drawing.Point(30, 92)
        lblStudentNumber.Name = "lblStudentNumber"
        lblStudentNumber.Size = New System.Drawing.Size(225, 22)
        lblStudentNumber.Text = "Student number"
        valStudentNumber.AutoEllipsis = True
        valStudentNumber.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valStudentNumber.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valStudentNumber.Location = New System.Drawing.Point(30, 117)
        valStudentNumber.Name = "valStudentNumber"
        valStudentNumber.Size = New System.Drawing.Size(235, 30)
        lblFirstName.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblFirstName.Location = New System.Drawing.Point(290, 92)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New System.Drawing.Size(225, 22)
        lblFirstName.Text = "First name"
        valFirstName.AutoEllipsis = True
        valFirstName.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valFirstName.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valFirstName.Location = New System.Drawing.Point(290, 117)
        valFirstName.Name = "valFirstName"
        valFirstName.Size = New System.Drawing.Size(235, 30)
        lblLastName.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblLastName.Location = New System.Drawing.Point(30, 170)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New System.Drawing.Size(225, 22)
        lblLastName.Text = "Last name"
        valLastName.AutoEllipsis = True
        valLastName.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valLastName.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valLastName.Location = New System.Drawing.Point(30, 195)
        valLastName.Name = "valLastName"
        valLastName.Size = New System.Drawing.Size(235, 30)
        lblCourse.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblCourse.Location = New System.Drawing.Point(290, 170)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New System.Drawing.Size(225, 22)
        lblCourse.Text = "Course"
        valCourse.AutoEllipsis = True
        valCourse.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valCourse.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valCourse.Location = New System.Drawing.Point(290, 195)
        valCourse.Name = "valCourse"
        valCourse.Size = New System.Drawing.Size(235, 30)
        lblEmail.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblEmail.Location = New System.Drawing.Point(30, 248)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New System.Drawing.Size(225, 22)
        lblEmail.Text = "Email"
        valEmail.AutoEllipsis = True
        valEmail.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valEmail.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valEmail.Location = New System.Drawing.Point(30, 273)
        valEmail.Name = "valEmail"
        valEmail.Size = New System.Drawing.Size(235, 30)
        lblPhone.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblPhone.Location = New System.Drawing.Point(290, 248)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New System.Drawing.Size(225, 22)
        lblPhone.Text = "Phone"
        valPhone.AutoEllipsis = True
        valPhone.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valPhone.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valPhone.Location = New System.Drawing.Point(290, 273)
        valPhone.Name = "valPhone"
        valPhone.Size = New System.Drawing.Size(235, 30)
        lblDateOfBirth.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblDateOfBirth.Location = New System.Drawing.Point(30, 326)
        lblDateOfBirth.Name = "lblDateOfBirth"
        lblDateOfBirth.Size = New System.Drawing.Size(225, 22)
        lblDateOfBirth.Text = "Date of birth"
        valDateOfBirth.AutoEllipsis = True
        valDateOfBirth.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valDateOfBirth.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valDateOfBirth.Location = New System.Drawing.Point(30, 351)
        valDateOfBirth.Name = "valDateOfBirth"
        valDateOfBirth.Size = New System.Drawing.Size(235, 30)
        lblDateEnrolled.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblDateEnrolled.Location = New System.Drawing.Point(290, 326)
        lblDateEnrolled.Name = "lblDateEnrolled"
        lblDateEnrolled.Size = New System.Drawing.Size(225, 22)
        lblDateEnrolled.Text = "Date enrolled"
        valDateEnrolled.AutoEllipsis = True
        valDateEnrolled.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        valDateEnrolled.ForeColor = System.Drawing.Color.FromArgb(35, 50, 70)
        valDateEnrolled.Location = New System.Drawing.Point(290, 351)
        valDateEnrolled.Name = "valDateEnrolled"
        valDateEnrolled.Size = New System.Drawing.Size(235, 30)
        btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        btnClose.Location = New System.Drawing.Point(430, 408)
        btnClose.Name = "btnClose"
        btnClose.Size = New System.Drawing.Size(100, 38)
        btnClose.Text = "Close"
        AcceptButton = btnClose
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        CancelButton = btnClose
        ClientSize = New System.Drawing.Size(560, 470)
        Controls.Add(lblHeading)
        Controls.Add(lblStudentNumber)
        Controls.Add(valStudentNumber)
        Controls.Add(lblFirstName)
        Controls.Add(valFirstName)
        Controls.Add(lblLastName)
        Controls.Add(valLastName)
        Controls.Add(lblCourse)
        Controls.Add(valCourse)
        Controls.Add(lblEmail)
        Controls.Add(valEmail)
        Controls.Add(lblPhone)
        Controls.Add(valPhone)
        Controls.Add(lblDateOfBirth)
        Controls.Add(valDateOfBirth)
        Controls.Add(lblDateEnrolled)
        Controls.Add(valDateEnrolled)
        Controls.Add(btnClose)
        Font = New System.Drawing.Font("Segoe UI", 9.0!)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmStudentDetails"
        ShowInTaskbar = False
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Text = "Student details"
        ResumeLayout(False)
        PerformLayout()
    End Sub

End Class
