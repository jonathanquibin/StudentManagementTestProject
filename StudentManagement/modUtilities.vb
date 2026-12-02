Option Explicit On
Option Strict On

Imports System.Drawing
Imports System.Windows.Forms

Public Module modUtilities
    Public Sub ApplyClassicStyle(form As Form)
        form.BackColor = SystemColors.Control
        form.Font = New Font("Microsoft Sans Serif", 8.25!, FontStyle.Regular, GraphicsUnit.Point)
        form.FormBorderStyle = If(form.FormBorderStyle = FormBorderStyle.FixedDialog, FormBorderStyle.FixedDialog, FormBorderStyle.Sizable)

        ApplyControlStyle(form.Controls, form.Font)
    End Sub

    Private Sub ApplyControlStyle(controls As Control.ControlCollection, formFont As Font)
        For Each control As Control In controls
            control.Font = formFont
            control.ForeColor = SystemColors.ControlText

            If TypeOf control Is Button Then
                Dim commandButton As Button = DirectCast(control, Button)
                commandButton.FlatStyle = FlatStyle.Standard
                commandButton.UseVisualStyleBackColor = True
                commandButton.BackColor = SystemColors.Control
            ElseIf TypeOf control Is TextBox Then
                DirectCast(control, TextBox).BorderStyle = BorderStyle.Fixed3D
            ElseIf TypeOf control Is ComboBox Then
                DirectCast(control, ComboBox).FlatStyle = FlatStyle.Standard
            ElseIf TypeOf control Is DataGridView Then
                ApplyGridStyle(DirectCast(control, DataGridView), formFont)
            ElseIf TypeOf control Is Panel OrElse TypeOf control Is TableLayoutPanel OrElse TypeOf control Is FlowLayoutPanel Then
                control.BackColor = SystemColors.Control
            End If

            If control.HasChildren Then
                ApplyControlStyle(control.Controls, formFont)
            End If
        Next
    End Sub

    Private Sub ApplyGridStyle(grid As DataGridView, formFont As Font)
        grid.BackgroundColor = SystemColors.Window
        grid.BorderStyle = BorderStyle.Fixed3D
        grid.CellBorderStyle = DataGridViewCellBorderStyle.Single
        grid.GridColor = SystemColors.ControlDark
        grid.EnableHeadersVisualStyles = True
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised
        grid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control
        grid.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText
        grid.ColumnHeadersDefaultCellStyle.Font = formFont
        grid.DefaultCellStyle.BackColor = SystemColors.Window
        grid.DefaultCellStyle.ForeColor = SystemColors.WindowText
        grid.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight
        grid.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText
        grid.DefaultCellStyle.Font = formFont
        grid.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.Window
        grid.RowTemplate.Height = 22
        grid.ColumnHeadersHeight = 24
    End Sub
End Module
