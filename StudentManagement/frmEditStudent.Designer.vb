<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmEditStudent
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend lblHeading As System.Windows.Forms.Label
    Friend lblStudentNumber As System.Windows.Forms.Label
    Friend txtStudentNumber As System.Windows.Forms.TextBox
    Friend lblFirstName As System.Windows.Forms.Label
    Friend txtFirstName As System.Windows.Forms.TextBox
    Friend lblLastName As System.Windows.Forms.Label
    Friend txtLastName As System.Windows.Forms.TextBox
    Friend lblEmail As System.Windows.Forms.Label
    Friend txtEmail As System.Windows.Forms.TextBox
    Friend lblPhone As System.Windows.Forms.Label
    Friend txtPhone As System.Windows.Forms.TextBox
    Friend lblCourse As System.Windows.Forms.Label
    Friend txtCourse As System.Windows.Forms.TextBox
    Friend lblDateOfBirth As System.Windows.Forms.Label
    Friend dateOfBirthPicker As System.Windows.Forms.DateTimePicker
    Friend lblDateEnrolled As System.Windows.Forms.Label
    Friend dateEnrolledPicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend btnCancel As System.Windows.Forms.Button

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblHeading = New Label()
        lblStudentNumber = New Label()
        txtStudentNumber = New TextBox()
        lblFirstName = New Label()
        txtFirstName = New TextBox()
        lblLastName = New Label()
        txtLastName = New TextBox()
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblPhone = New Label()
        txtPhone = New TextBox()
        lblCourse = New Label()
        txtCourse = New TextBox()
        lblDateOfBirth = New Label()
        dateOfBirthPicker = New DateTimePicker()
        lblDateEnrolled = New Label()
        dateEnrolledPicker = New DateTimePicker()
        btnSave = New Button()
        btnCancel = New Button()
        SuspendLayout()

        lblHeading.AutoSize = True
        lblHeading.Font = New Font("Segoe UI Semibold", 18.0F)
        lblHeading.ForeColor = Color.FromArgb(CByte(25), CByte(45), CByte(70))
        lblHeading.Location = New Point(32, 29)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(0, 41)
        lblHeading.TabIndex = 0

        lblStudentNumber.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblStudentNumber.Location = New Point(34, 104)
        lblStudentNumber.Name = "lblStudentNumber"
        lblStudentNumber.Size = New Size(166, 32)
        lblStudentNumber.TabIndex = 1
        lblStudentNumber.Text = "Student number"

        txtStudentNumber.Location = New Point(211, 99)
        txtStudentNumber.Margin = New Padding(3, 4, 3, 4)
        txtStudentNumber.Name = "txtStudentNumber"
        txtStudentNumber.Size = New Size(331, 27)
        txtStudentNumber.TabIndex = 2

        lblFirstName.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblFirstName.Location = New Point(34, 189)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(166, 32)
        lblFirstName.TabIndex = 3
        lblFirstName.Text = "First name"

        txtFirstName.Location = New Point(211, 184)
        txtFirstName.Margin = New Padding(3, 4, 3, 4)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(331, 27)
        txtFirstName.TabIndex = 4

        lblLastName.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblLastName.Location = New Point(34, 275)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(166, 32)
        lblLastName.TabIndex = 5
        lblLastName.Text = "Last name"

        txtLastName.Location = New Point(211, 269)
        txtLastName.Margin = New Padding(3, 4, 3, 4)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(331, 27)
        txtLastName.TabIndex = 6

        lblEmail.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblEmail.Location = New Point(34, 360)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(166, 32)
        lblEmail.TabIndex = 7
        lblEmail.Text = "Email"

        txtEmail.Location = New Point(211, 355)
        txtEmail.Margin = New Padding(3, 4, 3, 4)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(331, 27)
        txtEmail.TabIndex = 8

        lblPhone.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblPhone.Location = New Point(34, 445)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(166, 32)
        lblPhone.TabIndex = 9
        lblPhone.Text = "Phone"

        txtPhone.Location = New Point(211, 440)
        txtPhone.Margin = New Padding(3, 4, 3, 4)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(331, 27)
        txtPhone.TabIndex = 10

        lblCourse.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblCourse.Location = New Point(34, 531)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New Size(166, 32)
        lblCourse.TabIndex = 11
        lblCourse.Text = "Course"

        txtCourse.Location = New Point(211, 525)
        txtCourse.Margin = New Padding(3, 4, 3, 4)
        txtCourse.Name = "txtCourse"
        txtCourse.Size = New Size(331, 27)
        txtCourse.TabIndex = 12

        lblDateOfBirth.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblDateOfBirth.Location = New Point(34, 616)
        lblDateOfBirth.Name = "lblDateOfBirth"
        lblDateOfBirth.Size = New Size(166, 32)
        lblDateOfBirth.TabIndex = 13
        lblDateOfBirth.Text = "Date of birth"

        dateOfBirthPicker.Format = DateTimePickerFormat.Short
        dateOfBirthPicker.Location = New Point(211, 611)
        dateOfBirthPicker.Margin = New Padding(3, 4, 3, 4)
        dateOfBirthPicker.Name = "dateOfBirthPicker"
        dateOfBirthPicker.Size = New Size(331, 27)
        dateOfBirthPicker.TabIndex = 14

        lblDateEnrolled.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblDateEnrolled.Location = New Point(34, 701)
        lblDateEnrolled.Name = "lblDateEnrolled"
        lblDateEnrolled.Size = New Size(166, 32)
        lblDateEnrolled.TabIndex = 15
        lblDateEnrolled.Text = "Date enrolled"

        dateEnrolledPicker.Format = DateTimePickerFormat.Short
        dateEnrolledPicker.Location = New Point(211, 696)
        dateEnrolledPicker.Margin = New Padding(3, 4, 3, 4)
        dateEnrolledPicker.Name = "dateEnrolledPicker"
        dateEnrolledPicker.Size = New Size(331, 27)
        dateEnrolledPicker.TabIndex = 16

        btnSave.BackColor = Color.FromArgb(CByte(31), CByte(111), CByte(235))
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(400, 739)
        btnSave.Margin = New Padding(3, 4, 3, 4)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(149, 51)
        btnSave.TabIndex = 16
        btnSave.Text = "Save student"
        btnSave.UseVisualStyleBackColor = False

        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(283, 739)
        btnCancel.Margin = New Padding(3, 4, 3, 4)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(105, 51)
        btnCancel.TabIndex = 17
        btnCancel.Text = "Cancel"

        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        CancelButton = btnCancel
        ClientSize = New Size(583, 813)
        Controls.Add(lblHeading)
        Controls.Add(lblStudentNumber)
        Controls.Add(txtStudentNumber)
        Controls.Add(lblFirstName)
        Controls.Add(txtFirstName)
        Controls.Add(lblLastName)
        Controls.Add(txtLastName)
        Controls.Add(lblEmail)
        Controls.Add(txtEmail)
        Controls.Add(lblPhone)
        Controls.Add(txtPhone)
        Controls.Add(lblCourse)
        Controls.Add(txtCourse)
        Controls.Add(lblDateOfBirth)
        Controls.Add(dateOfBirthPicker)
        Controls.Add(lblDateEnrolled)
        Controls.Add(dateEnrolledPicker)
        Controls.Add(btnSave)
        Controls.Add(btnCancel)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmEditStudent"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        ResumeLayout(False)
        PerformLayout()
    End Sub

End Class
