Imports StudentLibrary

Friend Module StudentEditorUtilities
    Friend Sub Configure(form As Form, heading As Label, studentNumber As TextBox, firstName As TextBox, lastName As TextBox, email As TextBox, phone As TextBox, course As TextBox, saveButton As Button, cancelButton As Button, title As String)
        studentNumber.MaxLength = 20
        firstName.MaxLength = 50
        lastName.MaxLength = 50
        email.MaxLength = 100
        phone.MaxLength = 25
        course.MaxLength = 75
        saveButton.TabIndex = 17
        cancelButton.TabIndex = 18
        form.Text = title
        heading.Text = title
    End Sub

    Friend Function TryCreateStudent(owner As Form, originalStudent As StudentRecord, studentNumber As TextBox, firstName As TextBox, lastName As TextBox, email As TextBox, phone As TextBox, course As TextBox, dateOfBirth As DateTimePicker, dateEnrolled As DateTimePicker) As StudentRecord
        Dim student As New StudentRecord With {
            .StudentId = If(originalStudent Is Nothing, 0, originalStudent.StudentId),
            .StudentNumber = studentNumber.Text.Trim(),
            .FirstName = firstName.Text.Trim(),
            .LastName = lastName.Text.Trim(),
            .Email = email.Text.Trim(),
            .Phone = phone.Text.Trim(),
            .Course = course.Text.Trim(),
            .DateOfBirth = dateOfBirth.Value.Date,
            .DateEnrolled = dateEnrolled.Value.Date
        }

        Dim validationError As String = StudentValidation.GetValidationError(student)
        If validationError.Length > 0 Then
            MessageBox.Show(owner, validationError, "Student details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            FocusInvalidControl(student, studentNumber, firstName, lastName, email, phone, course, dateOfBirth, dateEnrolled)
            Return Nothing
        End If

        Return student
    End Function

    Private Sub FocusInvalidControl(student As StudentRecord, studentNumber As TextBox, firstName As TextBox, lastName As TextBox, email As TextBox, phone As TextBox, course As TextBox, dateOfBirth As DateTimePicker, dateEnrolled As DateTimePicker)
        If String.IsNullOrWhiteSpace(student.StudentNumber) OrElse student.StudentNumber.Trim().Length > 20 Then
            studentNumber.Focus()
        ElseIf String.IsNullOrWhiteSpace(student.FirstName) OrElse student.FirstName.Trim().Length > 50 Then
            firstName.Focus()
        ElseIf String.IsNullOrWhiteSpace(student.LastName) OrElse student.LastName.Trim().Length > 50 Then
            lastName.Focus()
        ElseIf Not StudentValidation.IsValidEmail(student.Email) Then
            email.Focus()
        ElseIf Not StudentValidation.IsValidPhone(student.Phone) Then
            phone.Focus()
        ElseIf student.Course.Trim().Length > 75 Then
            course.Focus()
        ElseIf student.DateOfBirth.Date > Date.Today Then
            dateOfBirth.Focus()
        Else
            dateEnrolled.Focus()
        End If
    End Sub
End Module
