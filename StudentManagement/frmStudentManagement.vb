Imports System.Drawing
Imports System.Windows.Forms
Imports StudentLibrary

Partial Public Class frmStudentManagement
    Private ReadOnly _repository As StudentRepository
    Private ReadOnly _databasePath As String
    Private ReadOnly _studentsBinding As BindingSource

    Public Sub New()
        Me.New(CType(Nothing, String))
    End Sub

    Public Sub New(databasePath As String)
        InitializeComponent()
        _databasePath = If(String.IsNullOrWhiteSpace(databasePath), GetDatabasePath(), IO.Path.GetFullPath(databasePath))
        _repository = New StudentRepository(_databasePath)
        _studentsBinding = New BindingSource()
        studentsGrid.DataSource = _studentsBinding
        AddHandler cmdSearch.Click, AddressOf SearchStudents
        AddHandler cmdClearSearch.Click, AddressOf ClearStudentSearch
        AddHandler txtSearchFirstName.KeyDown, AddressOf SearchKeyDown
        AddHandler txtSearchLastName.KeyDown, AddressOf SearchKeyDown
        lblStatus.Text = "Database: " & _databasePath
    End Sub

    Private Sub SearchStudents(sender As Object, e As EventArgs)
        LoadStudents()
    End Sub

    Private Sub ClearStudentSearch(sender As Object, e As EventArgs)
        txtSearchFirstName.Clear()
        txtSearchLastName.Clear()
        LoadStudents()
        txtSearchFirstName.Focus()
    End Sub

    Private Sub SearchKeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SearchStudents(sender, EventArgs.Empty)
        ElseIf e.KeyCode = Keys.Escape Then
            e.SuppressKeyPress = True
            ClearStudentSearch(sender, EventArgs.Empty)
        End If
    End Sub

    Private Sub RefreshStudents(sender As Object, e As EventArgs) Handles btnRefresh.Click, MyBase.Shown
        LoadStudents()
    End Sub

    Private Function LoadStudents(Optional selectedStudentNumber As String = Nothing) As Boolean
        Try
            Dim students As List(Of StudentRecord) = _repository.Search(txtSearchFirstName.Text, txtSearchLastName.Text)
            _studentsBinding.DataSource = students
            _studentsBinding.ResetBindings(False)
            studentsGrid.ClearSelection()
            studentsGrid.CurrentCell = Nothing
            lblStatus.Text = students.Count & " student record(s) | Database: " & _databasePath

            If Not String.IsNullOrEmpty(selectedStudentNumber) Then
                For Each row As DataGridViewRow In studentsGrid.Rows
                    Dim student As StudentRecord = TryCast(row.DataBoundItem, StudentRecord)
                    If student IsNot Nothing AndAlso String.Equals(student.StudentNumber, selectedStudentNumber, StringComparison.OrdinalIgnoreCase) Then
                        row.Selected = True
                        studentsGrid.CurrentCell = row.Cells("StudentNumber")
                        Return True
                    End If
                Next

                ShowError("The record was saved, but it could not be found in the refreshed list.", New InvalidOperationException("Verify that the application is using the expected Access database."))
                Return False
            End If

            Return True
        Catch ex As Exception
            ShowError("The student list could not be loaded.", ex)
            Return False
        End Try
    End Function

    Private Sub AddStudent(sender As Object, e As EventArgs) Handles btnAdd.Click
        Using editor As New frmAddStudent()
            If editor.ShowDialog(Me) = DialogResult.OK Then
                Dim student As StudentRecord = DirectCast(editor.Tag, StudentRecord)
                Try
                    _repository.Add(student)
                    txtSearchFirstName.Clear()
                    txtSearchLastName.Clear()
                    If LoadStudents(student.StudentNumber) Then
                        MessageBox.Show(Me, "Student saved successfully.", "Student management", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Catch ex As Exception
                    ShowError("The student could not be added. Check that the student number is unique.", ex)
                End Try
            End If
        End Using
    End Sub

    Private Sub EditStudent(sender As Object, e As EventArgs) Handles btnEdit.Click
        Dim student As StudentRecord = GetSelectedStudent()
        If student Is Nothing Then
            MessageBox.Show(Me, "Select a student to edit.", "Student management", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using editor As New frmEditStudent(student)
            If editor.ShowDialog(Me) = DialogResult.OK Then
                Try
                    _repository.Update(DirectCast(editor.Tag, StudentRecord))
                    txtSearchFirstName.Clear()
                    txtSearchLastName.Clear()
                    LoadStudents(student.StudentNumber)
                Catch ex As Exception
                    ShowError("The student could not be updated. Check that the student number is unique.", ex)
                End Try
            End If
        End Using
    End Sub

    Private Sub DeleteStudent(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim student As StudentRecord = GetSelectedStudent()
        If student Is Nothing Then
            MessageBox.Show(Me, "Select a student to delete.", "Student management", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using confirmation As New frmDeleteStudent(student)
            If confirmation.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If
        End Using

        Try
            _repository.Delete(student.StudentId)
            LoadStudents()
        Catch ex As Exception
            ShowError("The student could not be deleted.", ex)
        End Try
    End Sub

    Private Sub ViewStudent(sender As Object, e As EventArgs) Handles btnView.Click
        ShowSelectedStudent()
    End Sub

    Private Sub ViewStudentFromGrid(sender As Object, e As DataGridViewCellEventArgs) Handles studentsGrid.CellDoubleClick
        If e.RowIndex < 0 Then
            Return
        End If
        ShowSelectedStudent()
    End Sub

    Private Sub ShowSelectedStudent()
        Dim student As StudentRecord = GetSelectedStudent()
        If student Is Nothing Then
            MessageBox.Show(Me, "Select a student to view.", "Student management", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using details As New frmStudentDetails(student)
            details.ShowDialog(Me)
        End Using
    End Sub

    Private Function GetSelectedStudent() As StudentRecord
        If studentsGrid.CurrentRow Is Nothing OrElse studentsGrid.CurrentRow.IsNewRow OrElse studentsGrid.CurrentRow.DataBoundItem Is Nothing Then
            Return Nothing
        End If

        Return DirectCast(studentsGrid.CurrentRow.DataBoundItem, StudentRecord)
    End Function

    Private Sub ClearSelection(sender As Object, e As EventArgs) Handles btnClear.Click
        studentsGrid.ClearSelection()
        studentsGrid.CurrentCell = Nothing
        lblStatus.Text = studentsGrid.Rows.Count & " student record(s) | Database: " & _databasePath
    End Sub

    Private Sub OpenDatabase(sender As Object, e As EventArgs) Handles btnOpenDatabase.Click
        Try
            System.Diagnostics.Process.Start(New ProcessStartInfo(_databasePath) With {.UseShellExecute = True})
        Catch ex As Exception
            ShowError("The Access database could not be opened.", ex)
        End Try
    End Sub

    Private Function GetDatabasePath() As String
        Dim configuredPath As String = Environment.GetEnvironmentVariable("STUDENTMANAGEMENT_DATABASE_PATH")
        If Not String.IsNullOrWhiteSpace(configuredPath) Then
            Return IO.Path.GetFullPath(configuredPath, AppContext.BaseDirectory)
        End If

#If DEBUG Then
        Return IO.Path.GetFullPath(IO.Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Students.accdb"))
#Else
        Dim localApplicationDataPath As String = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        If String.IsNullOrWhiteSpace(localApplicationDataPath) Then
            Throw New InvalidOperationException("The per-user application data directory is unavailable.")
        End If

        Return IO.Path.Combine(localApplicationDataPath, "StudentManagement", "Data", "Students.accdb")
#End If
    End Function

    Private Sub ShowError(message As String, exception As Exception)
        Dim logPath As String = Program.LogException(exception)
        Dim userMessage As String = message
        If logPath.Length > 0 Then
            userMessage &= Environment.NewLine & Environment.NewLine & "Technical details were saved to: " & logPath
        Else
            userMessage &= Environment.NewLine & Environment.NewLine & "Technical details could not be saved. Contact your administrator."
        End If

        MessageBox.Show(Me, userMessage, "Student management", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
End Class
