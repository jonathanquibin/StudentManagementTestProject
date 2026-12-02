Imports StudentLibrary

Partial Public Class frmAddStudent
    Public Sub New()
        InitializeComponent()
        StudentEditorUtilities.Configure(Me, lblHeading, txtStudentNumber, txtFirstName, txtLastName, txtEmail, txtPhone, txtCourse, btnSave, btnCancel, "Add student")
    End Sub

    Private Sub SaveStudent(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim student As StudentRecord = StudentEditorUtilities.TryCreateStudent(Me, Nothing, txtStudentNumber, txtFirstName, txtLastName, txtEmail, txtPhone, txtCourse, dateOfBirthPicker, dateEnrolledPicker)
        If student Is Nothing Then
            Return
        End If

        Tag = student
        DialogResult = DialogResult.OK
        Close()
    End Sub

End Class
