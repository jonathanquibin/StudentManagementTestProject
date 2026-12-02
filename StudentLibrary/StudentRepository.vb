Option Explicit On
Option Strict On

Imports System.Data.OleDb
Imports System.IO
Imports System.Text

Public Class StudentRepository
    Private ReadOnly _connectionString As String
    Private ReadOnly _databasePath As String

    Public Sub New(databasePath As String)
        If String.IsNullOrWhiteSpace(databasePath) Then
            Throw New ArgumentException("A database path is required.", NameOf(databasePath))
        End If

        _databasePath = Path.GetFullPath(databasePath)
        Dim directoryPath As String = Path.GetDirectoryName(_databasePath)
        If Not Directory.Exists(directoryPath) Then
            Directory.CreateDirectory(directoryPath)
        End If

        Dim connectionStringBuilder As New OleDbConnectionStringBuilder With {
            .Provider = "Microsoft.ACE.OLEDB.12.0",
            .DataSource = _databasePath,
            .PersistSecurityInfo = False
        }
        _connectionString = connectionStringBuilder.ConnectionString
    End Sub

    Public Function GetAll() As List(Of StudentRecord)
        Return ReadStudents("SELECT StudentId, StudentNumber, FirstName, LastName, Email, Phone, Course, DateOfBirth, DateEnrolled FROM Students ORDER BY LastName, FirstName", Nothing)
    End Function

    Public Function Search(firstName As String, lastName As String) As List(Of StudentRecord)
        Dim firstNameFilter As String = If(firstName, String.Empty).Trim()
        Dim lastNameFilter As String = If(lastName, String.Empty).Trim()
        Dim sql As New StringBuilder("SELECT StudentId, StudentNumber, FirstName, LastName, Email, Phone, Course, DateOfBirth, DateEnrolled FROM Students")
        Dim parameters As New List(Of String)()

        If firstNameFilter.Length > 0 Then
            sql.Append(" WHERE FirstName LIKE ?")
            parameters.Add(CreateLikePattern(firstNameFilter))
        End If
        If lastNameFilter.Length > 0 Then
            sql.Append(If(parameters.Count = 0, " WHERE ", " AND "))
            sql.Append("LastName LIKE ?")
            parameters.Add(CreateLikePattern(lastNameFilter))
        End If
        sql.Append(" ORDER BY LastName, FirstName")

        Return ReadStudents(sql.ToString(), parameters)
    End Function

    Private Function ReadStudents(sql As String, parameterValues As IEnumerable(Of String)) As List(Of StudentRecord)
        Dim students As New List(Of StudentRecord)()
        Using connection As New OleDbConnection(_connectionString)
            Using command As New OleDbCommand(sql, connection)
                If parameterValues IsNot Nothing Then
                    For Each parameterValue As String In parameterValues
                        command.Parameters.Add("?", OleDbType.VarWChar).Value = parameterValue
                    Next
                End If

                connection.Open()
                Using reader As OleDbDataReader = command.ExecuteReader()
                    While reader.Read()
                        students.Add(MapStudent(reader))
                    End While
                End Using
            End Using
        End Using

        Return students
    End Function

    Private Shared Function MapStudent(reader As OleDbDataReader) As StudentRecord
        Return New StudentRecord With {
            .StudentId = Convert.ToInt32(reader("StudentId")),
            .StudentNumber = Convert.ToString(reader("StudentNumber")),
            .FirstName = Convert.ToString(reader("FirstName")),
            .LastName = Convert.ToString(reader("LastName")),
            .Email = Convert.ToString(reader("Email")),
            .Phone = Convert.ToString(reader("Phone")),
            .Course = Convert.ToString(reader("Course")),
            .DateOfBirth = Convert.ToDateTime(reader("DateOfBirth")),
            .DateEnrolled = Convert.ToDateTime(reader("DateEnrolled"))
        }
    End Function

    Private Shared Function CreateLikePattern(value As String) As String
        Dim escapedValue As New StringBuilder()
        For Each character As Char In value
            Select Case character
                Case "["c
                    escapedValue.Append("[[]")
                Case "]"c
                    escapedValue.Append("[]]")
                Case "*"c, "?"c, "#"c, "%"c, "_"c
                    escapedValue.Append("["c).Append(character).Append("]"c)
                Case Else
                    escapedValue.Append(character)
            End Select
        Next

        Return "%" & escapedValue.ToString() & "%"
    End Function

    Public Sub Add(student As StudentRecord)
        ValidateStudent(student)
        Dim sql As String = "INSERT INTO Students (StudentNumber, FirstName, LastName, Email, Phone, Course, DateOfBirth, DateEnrolled) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"

        Using connection As New OleDbConnection(_connectionString)
            connection.Open()
            EnsureStudentNumberAvailable(connection, student.StudentNumber, 0)
            Using command As New OleDbCommand(sql, connection)
                AddStudentParameters(command, student)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub Update(student As StudentRecord)
        ValidateStudent(student)
        Dim sql As String = "UPDATE Students SET StudentNumber = ?, FirstName = ?, LastName = ?, Email = ?, Phone = ?, Course = ?, DateOfBirth = ?, DateEnrolled = ? WHERE StudentId = ?"

        Using connection As New OleDbConnection(_connectionString)
            connection.Open()
            EnsureStudentNumberAvailable(connection, student.StudentNumber, student.StudentId)
            Using command As New OleDbCommand(sql, connection)
                AddStudentParameters(command, student)
                command.Parameters.Add("?", OleDbType.Integer).Value = student.StudentId
                If command.ExecuteNonQuery() = 0 Then
                    Throw New InvalidOperationException("The selected student no longer exists.")
                End If
            End Using
        End Using
    End Sub

    Public Sub Delete(studentId As Integer)
        Using connection As New OleDbConnection(_connectionString)
            Using command As New OleDbCommand("DELETE FROM Students WHERE StudentId = ?", connection)
                command.Parameters.Add("?", OleDbType.Integer).Value = studentId
                connection.Open()
                If command.ExecuteNonQuery() = 0 Then
                    Throw New InvalidOperationException("The selected student no longer exists.")
                End If
            End Using
        End Using
    End Sub

    Public ReadOnly Property DatabasePath As String
        Get
            Return _databasePath
        End Get
    End Property

    Private Shared Sub ValidateStudent(student As StudentRecord)
        Dim validationError As String = StudentValidation.GetValidationError(student)
        If validationError.Length > 0 Then
            Throw New ArgumentException(validationError, NameOf(student))
        End If
    End Sub

    Private Shared Sub EnsureStudentNumberAvailable(connection As OleDbConnection, studentNumber As String, excludedStudentId As Integer)
        Using command As New OleDbCommand("SELECT COUNT(*) FROM Students WHERE StudentNumber = ? AND StudentId <> ?", connection)
            command.Parameters.Add("?", OleDbType.VarWChar, 20).Value = studentNumber.Trim()
            command.Parameters.Add("?", OleDbType.Integer).Value = excludedStudentId
            If Convert.ToInt32(command.ExecuteScalar()) > 0 Then
                Throw New InvalidOperationException("A student with this student number already exists.")
            End If
        End Using
    End Sub

    Private Shared Sub AddStudentParameters(command As OleDbCommand, student As StudentRecord)
        command.Parameters.Add("?", OleDbType.VarWChar, 20).Value = student.StudentNumber.Trim()
        command.Parameters.Add("?", OleDbType.VarWChar, 50).Value = student.FirstName
        command.Parameters.Add("?", OleDbType.VarWChar, 50).Value = student.LastName
        command.Parameters.Add("?", OleDbType.VarWChar, 100).Value = student.Email
        command.Parameters.Add("?", OleDbType.VarWChar, 25).Value = student.Phone
        command.Parameters.Add("?", OleDbType.VarWChar, 75).Value = student.Course
        command.Parameters.Add("?", OleDbType.Date).Value = student.DateOfBirth
        command.Parameters.Add("?", OleDbType.Date).Value = student.DateEnrolled
    End Sub

End Class
