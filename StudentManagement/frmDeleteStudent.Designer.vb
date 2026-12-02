<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmDeleteStudent
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend lblHeading As System.Windows.Forms.Label
    Friend lblMessage As System.Windows.Forms.Label
    Friend lblStudentName As System.Windows.Forms.Label
    Friend lblStudentNumber As System.Windows.Forms.Label
    Friend btnCancel As System.Windows.Forms.Button
    Friend btnDelete As System.Windows.Forms.Button

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblHeading = New Label()
        lblMessage = New Label()
        lblStudentName = New Label()
        lblStudentNumber = New Label()
        btnCancel = New Button()
        btnDelete = New Button()
        SuspendLayout()

        lblHeading.AutoSize = True
        lblHeading.Font = New Font("Segoe UI Semibold", 18.0F)
        lblHeading.ForeColor = Color.FromArgb(CByte(25), CByte(45), CByte(70))
        lblHeading.Location = New Point(32, 29)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(220, 41)
        lblHeading.TabIndex = 0
        lblHeading.Text = "Delete student"

        lblMessage.AutoSize = True
        lblMessage.ForeColor = Color.FromArgb(CByte(70), CByte(85), CByte(105))
        lblMessage.Location = New Point(34, 109)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(306, 20)
        lblMessage.TabIndex = 1
        lblMessage.Text = "Are you sure you want to delete this student?"

        lblStudentName.AutoSize = True
        lblStudentName.Font = New Font("Segoe UI Semibold", 11.0F)
        lblStudentName.ForeColor = Color.FromArgb(CByte(25), CByte(45), CByte(70))
        lblStudentName.Location = New Point(34, 149)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(0, 25)
        lblStudentName.TabIndex = 2

        lblStudentNumber.AutoSize = True
        lblStudentNumber.ForeColor = Color.FromArgb(CByte(95), CByte(110), CByte(125))
        lblStudentNumber.Location = New Point(34, 187)
        lblStudentNumber.Name = "lblStudentNumber"
        lblStudentNumber.Size = New Size(0, 20)
        lblStudentNumber.TabIndex = 3

        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(240, 245)
        btnCancel.Margin = New Padding(3, 4, 3, 4)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(105, 51)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Cancel"

        btnDelete.BackColor = Color.FromArgb(CByte(190), CByte(55), CByte(55))
        btnDelete.DialogResult = DialogResult.OK
        btnDelete.FlatAppearance.BorderSize = 0
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(357, 245)
        btnDelete.Margin = New Padding(3, 4, 3, 4)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(162, 51)
        btnDelete.TabIndex = 5
        btnDelete.Text = "Delete student"
        btnDelete.UseVisualStyleBackColor = False

        AcceptButton = btnCancel
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        CancelButton = btnCancel
        ClientSize = New Size(537, 320)
        Controls.Add(lblHeading)
        Controls.Add(lblMessage)
        Controls.Add(lblStudentName)
        Controls.Add(lblStudentNumber)
        Controls.Add(btnCancel)
        Controls.Add(btnDelete)
        Font = New Font("Segoe UI", 9F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmDeleteStudent"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Delete student"
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class
