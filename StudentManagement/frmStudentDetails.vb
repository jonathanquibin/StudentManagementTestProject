Imports StudentLibrary

Partial Public Class frmStudentDetails
    Public Sub New()
        Me.New(New StudentRecord())
    End Sub

    Public Sub New(student As StudentRecord)
        InitializeComponent()
        valStudentNumber.Text = DisplayValue(student.StudentNumber)
        valFirstName.Text = DisplayValue(student.FirstName)
        valLastName.Text = DisplayValue(student.LastName)
        valCourse.Text = DisplayValue(student.Course)
        valEmail.Text = DisplayValue(student.Email)
        valPhone.Text = DisplayValue(student.Phone)
        valDateOfBirth.Text = student.DateOfBirth.ToShortDateString()
        valDateEnrolled.Text = student.DateEnrolled.ToShortDateString()
    End Sub

    Private Function DisplayValue(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return "Not provided"
        End If

        Return value
    End Function
End Class
