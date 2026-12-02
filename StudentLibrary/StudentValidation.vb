Option Explicit On
Option Strict On

Imports System.Text.RegularExpressions

Public Module StudentValidation
    Private Const InternationalPhoneCharactersPattern As String = "^\+?[0-9][0-9\s().-]*$"
    Private Const InternationalPhoneDigitsPattern As String = "^\+?[0-9]{7,15}$"

    Public Function IsValidEmail(email As String) As Boolean
        If String.IsNullOrWhiteSpace(email) Then
            Return True
        End If

        Dim emailPattern As String = "^(?!\.)(?!.*\.\.)[A-Za-z0-9.!#$%&'*+/=?^_`{|}~-]+(?<!\.)@[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?)+$"
        Return email.Length <= 100 AndAlso Regex.IsMatch(email, emailPattern, RegexOptions.CultureInvariant)
    End Function

    Public Function IsValidPhone(phone As String) As Boolean
        Dim trimmedPhone As String = If(phone, String.Empty).Trim()
        If trimmedPhone.Length = 0 OrElse trimmedPhone.Length > 25 OrElse Not Regex.IsMatch(trimmedPhone, InternationalPhoneCharactersPattern, RegexOptions.CultureInvariant) Then
            Return False
        End If

        Dim normalizedPhone As String = Regex.Replace(trimmedPhone, "[\s().-]", String.Empty)
        Return Regex.IsMatch(normalizedPhone, InternationalPhoneDigitsPattern, RegexOptions.CultureInvariant)
    End Function

    Public Function GetValidationError(student As StudentRecord) As String
        If student Is Nothing Then
            Return "Student details are required."
        End If
        If String.IsNullOrWhiteSpace(student.StudentNumber) Then
            Return "Enter a student number."
        End If
        If student.StudentNumber.Trim().Length > 20 Then
            Return "The student number cannot exceed 20 characters."
        End If
        If String.IsNullOrWhiteSpace(student.FirstName) Then
            Return "Enter a first name."
        End If
        If student.FirstName.Trim().Length > 50 Then
            Return "The first name cannot exceed 50 characters."
        End If
        If String.IsNullOrWhiteSpace(student.LastName) Then
            Return "Enter a last name."
        End If
        If student.LastName.Trim().Length > 50 Then
            Return "The last name cannot exceed 50 characters."
        End If
        If Not IsValidEmail(student.Email) Then
            Return "Enter a valid email address (maximum 100 characters), or leave it blank."
        End If
        If Not IsValidPhone(student.Phone) Then
            Return "Enter a valid phone number with 7 to 15 digits. International formats such as +1 202 555 0123 are accepted."
        End If
        If If(student.Course, String.Empty).Trim().Length > 75 Then
            Return "The course cannot exceed 75 characters."
        End If
        If student.DateOfBirth.Date > Date.Today Then
            Return "Date of birth cannot be in the future."
        End If
        If student.DateEnrolled.Date < student.DateOfBirth.Date Then
            Return "Date enrolled cannot be earlier than date of birth."
        End If
        If student.DateEnrolled.Date > Date.Today Then
            Return "Date enrolled cannot be in the future."
        End If

        Return String.Empty
    End Function
End Module
