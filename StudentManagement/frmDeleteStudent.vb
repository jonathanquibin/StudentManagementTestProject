Imports StudentLibrary

Partial Public Class frmDeleteStudent
    Public Sub New()
        Me.New(New StudentRecord())
    End Sub

    Public Sub New(student As StudentRecord)
        InitializeComponent()
        lblStudentName.Text = student.FirstName & " " & student.LastName
        lblStudentNumber.Text = student.StudentNumber
    End Sub

End Class
