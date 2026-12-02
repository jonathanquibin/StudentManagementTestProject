Imports StudentLibrary

Partial Public Class frmEditStudent
    Private ReadOnly _student As StudentRecord

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(student As StudentRecord)
        InitializeComponent()
        StudentEditorUtilities.Configure(Me, lblHeading, txtStudentNumber, txtFirstName, txtLastName, txtEmail, txtPhone, txtCourse, btnSave, btnCancel, "Edit student")
        _student = student

        If student IsNot Nothing Then
            txtStudentNumber.Text = student.StudentNumber
            txtStudentNumber.ReadOnly = True
            txtFirstName.Text = student.FirstName
            txtLastName.Text = student.LastName
            txtEmail.Text = student.Email
            txtPhone.Text = student.Phone
            txtCourse.Text = student.Course
            dateOfBirthPicker.Value = student.DateOfBirth
            dateEnrolledPicker.Value = student.DateEnrolled
        End If
    End Sub

    Private Sub SaveStudent(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim student As StudentRecord = StudentEditorUtilities.TryCreateStudent(Me, _student, txtStudentNumber, txtFirstName, txtLastName, txtEmail, txtPhone, txtCourse, dateOfBirthPicker, dateEnrolledPicker)
        If student Is Nothing Then
            Return
        End If

        Tag = student
        DialogResult = DialogResult.OK
        Close()
    End Sub

End Class
