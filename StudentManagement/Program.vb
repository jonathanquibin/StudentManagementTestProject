Option Explicit On
Option Strict On

Imports System.Diagnostics
Imports System.IO
Imports System.Threading

Friend Module Program
    Private ReadOnly LogDirectory As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StudentManagement", "Logs")

    <STAThread()>
    Friend Sub Main(args As String())
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        AddHandler Application.ThreadException, AddressOf HandleUiException
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf HandleDomainException
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Try
            Application.Run(New frmStudentManagement())
        Catch ex As Exception
            ReportException(ex, "Student Management could not start.")
        End Try
    End Sub

    Private Sub HandleUiException(sender As Object, e As ThreadExceptionEventArgs)
        ReportException(e.Exception, "An unexpected error occurred. The current operation could not be completed.")
    End Sub

    Private Sub HandleDomainException(sender As Object, e As UnhandledExceptionEventArgs)
        Dim exception As Exception = TryCast(e.ExceptionObject, Exception)
        If exception Is Nothing Then
            exception = New Exception(Convert.ToString(e.ExceptionObject))
        End If

        ReportException(exception, "An unexpected error occurred. Student Management will close.")
    End Sub

    Friend Function LogException(exception As Exception) As String
        Try
            If String.IsNullOrWhiteSpace(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)) Then
                Throw New IOException("The per-user application data directory is unavailable.")
            End If

            Directory.CreateDirectory(LogDirectory)
            Dim logPath As String = Path.Combine(LogDirectory, "StudentManagement-errors.log")
            File.AppendAllText(logPath, DateTime.Now.ToString("O") & Environment.NewLine & exception.ToString() & Environment.NewLine & Environment.NewLine)
            Return logPath
        Catch loggingException As Exception
            Trace.TraceError("Failed to write the Student Management error log: {0}", loggingException)
            Return String.Empty
        End Try
    End Function

    Private Sub ReportException(exception As Exception, userMessage As String)
        Dim logPath As String = LogException(exception)
        If logPath.Length > 0 Then
            userMessage &= Environment.NewLine & Environment.NewLine & "Technical details were saved to: " & logPath
        Else
            userMessage &= Environment.NewLine & Environment.NewLine & "Technical details could not be saved. Contact your administrator."
        End If

        MessageBox.Show(userMessage, "Student Management", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
End Module
