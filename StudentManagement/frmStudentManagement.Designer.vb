<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmStudentManagement
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend pageLayout As System.Windows.Forms.TableLayoutPanel
    Friend headerPanel As System.Windows.Forms.Panel
    Friend searchPanel As System.Windows.Forms.Panel
    Friend lblTitle As System.Windows.Forms.Label
    Friend lblSubtitle As System.Windows.Forms.Label
    Friend lblSearchFirstName As System.Windows.Forms.Label
    Friend lblSearchLastName As System.Windows.Forms.Label
    Friend WithEvents txtSearchFirstName As System.Windows.Forms.TextBox
    Friend WithEvents txtSearchLastName As System.Windows.Forms.TextBox
    Friend WithEvents cmdSearch As System.Windows.Forms.Button
    Friend WithEvents cmdClearSearch As System.Windows.Forms.Button
    Friend actionsPanel As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnView As System.Windows.Forms.Button
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnOpenDatabase As System.Windows.Forms.Button
    Friend gridContainer As System.Windows.Forms.Panel
    Friend WithEvents studentsGrid As System.Windows.Forms.DataGridView
    Friend footerPanel As System.Windows.Forms.Panel
    Friend lblStatus As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        pageLayout = New System.Windows.Forms.TableLayoutPanel()
        headerPanel = New System.Windows.Forms.Panel()
        searchPanel = New System.Windows.Forms.Panel()
        lblTitle = New System.Windows.Forms.Label()
        lblSubtitle = New System.Windows.Forms.Label()
        lblSearchFirstName = New System.Windows.Forms.Label()
        lblSearchLastName = New System.Windows.Forms.Label()
        txtSearchFirstName = New System.Windows.Forms.TextBox()
        txtSearchLastName = New System.Windows.Forms.TextBox()
        cmdSearch = New System.Windows.Forms.Button()
        cmdClearSearch = New System.Windows.Forms.Button()
        actionsPanel = New System.Windows.Forms.FlowLayoutPanel()
        btnView = New System.Windows.Forms.Button()
        btnAdd = New System.Windows.Forms.Button()
        btnEdit = New System.Windows.Forms.Button()
        btnDelete = New System.Windows.Forms.Button()
        btnClear = New System.Windows.Forms.Button()
        btnRefresh = New System.Windows.Forms.Button()
        btnOpenDatabase = New System.Windows.Forms.Button()
        gridContainer = New System.Windows.Forms.Panel()
        studentsGrid = New System.Windows.Forms.DataGridView()
        colStudentNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colLastName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colCourse = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colPhone = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colStudentId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        footerPanel = New System.Windows.Forms.Panel()
        lblStatus = New System.Windows.Forms.Label()
        pageLayout.SuspendLayout()
        headerPanel.SuspendLayout()
        searchPanel.SuspendLayout()
        actionsPanel.SuspendLayout()
        gridContainer.SuspendLayout()
        CType(studentsGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        footerPanel.SuspendLayout()
        SuspendLayout()
        pageLayout.ColumnCount = 1
        pageLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        pageLayout.Controls.Add(headerPanel, 0, 0)
        pageLayout.Controls.Add(searchPanel, 0, 1)
        pageLayout.Controls.Add(actionsPanel, 0, 2)
        pageLayout.Controls.Add(gridContainer, 0, 3)
        pageLayout.Controls.Add(footerPanel, 0, 4)
        pageLayout.Dock = System.Windows.Forms.DockStyle.Fill
        pageLayout.Location = New System.Drawing.Point(0, 0)
        pageLayout.Name = "pageLayout"
        pageLayout.RowCount = 5
        pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86.0!))
        pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64.0!))
        pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58.0!))
        pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        pageLayout.Size = New System.Drawing.Size(1120, 760)
        headerPanel.BackColor = System.Drawing.Color.FromArgb(25, 45, 70)
        headerPanel.Controls.Add(lblTitle)
        headerPanel.Controls.Add(lblSubtitle)
        headerPanel.Dock = System.Windows.Forms.DockStyle.Fill
        headerPanel.Location = New System.Drawing.Point(3, 3)
        headerPanel.Name = "headerPanel"
        headerPanel.TabIndex = 0
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 22.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        lblTitle.ForeColor = System.Drawing.Color.White
        lblTitle.Location = New System.Drawing.Point(28, 10)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New System.Drawing.Size(286, 41)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Student Management"
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(205, 216, 229)
        lblSubtitle.Location = New System.Drawing.Point(31, 56)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New System.Drawing.Size(247, 19)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Manage student records in one place"
        lblSearchFirstName.AutoSize = True
        lblSearchFirstName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 70)
        lblSearchFirstName.Location = New System.Drawing.Point(24, 4)
        lblSearchFirstName.Name = "lblSearchFirstName"
        lblSearchFirstName.TabIndex = 2
        lblSearchFirstName.Text = "First name"
        lblSearchLastName.AutoSize = True
        lblSearchLastName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 70)
        lblSearchLastName.Location = New System.Drawing.Point(266, 4)
        lblSearchLastName.Name = "lblSearchLastName"
        lblSearchLastName.TabIndex = 3
        lblSearchLastName.Text = "Last name"
        txtSearchFirstName.AccessibleName = "Search first name"
        txtSearchFirstName.Location = New System.Drawing.Point(24, 24)
        txtSearchFirstName.Name = "txtSearchFirstName"
        txtSearchFirstName.Size = New System.Drawing.Size(220, 23)
        txtSearchFirstName.TabIndex = 4
        txtSearchLastName.AccessibleName = "Search last name"
        txtSearchLastName.Location = New System.Drawing.Point(266, 24)
        txtSearchLastName.Name = "txtSearchLastName"
        txtSearchLastName.Size = New System.Drawing.Size(220, 23)
        txtSearchLastName.TabIndex = 5
        cmdSearch.AccessibleName = "Search students"
        cmdSearch.Location = New System.Drawing.Point(508, 23)
        cmdSearch.Name = "cmdSearch"
        cmdSearch.Size = New System.Drawing.Size(82, 25)
        cmdSearch.TabIndex = 6
        cmdSearch.Text = "Search"
        cmdSearch.UseVisualStyleBackColor = True
        cmdClearSearch.AccessibleName = "Clear student search"
        cmdClearSearch.Location = New System.Drawing.Point(598, 23)
        cmdClearSearch.Name = "cmdClearSearch"
        cmdClearSearch.Size = New System.Drawing.Size(82, 25)
        cmdClearSearch.TabIndex = 7
        cmdClearSearch.Text = "Clear"
        cmdClearSearch.UseVisualStyleBackColor = True
        searchPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        searchPanel.Controls.Add(lblSearchFirstName)
        searchPanel.Controls.Add(lblSearchLastName)
        searchPanel.Controls.Add(txtSearchFirstName)
        searchPanel.Controls.Add(txtSearchLastName)
        searchPanel.Controls.Add(cmdSearch)
        searchPanel.Controls.Add(cmdClearSearch)
        searchPanel.Dock = System.Windows.Forms.DockStyle.Fill
        searchPanel.Location = New System.Drawing.Point(3, 92)
        searchPanel.Name = "searchPanel"
        searchPanel.TabIndex = 1
        actionsPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        actionsPanel.Controls.Add(btnView)
        actionsPanel.Controls.Add(btnAdd)
        actionsPanel.Controls.Add(btnEdit)
        actionsPanel.Controls.Add(btnDelete)
        actionsPanel.Controls.Add(btnClear)
        actionsPanel.Controls.Add(btnRefresh)
        actionsPanel.Controls.Add(btnOpenDatabase)
        actionsPanel.Dock = System.Windows.Forms.DockStyle.Fill
        actionsPanel.Location = New System.Drawing.Point(3, 156)
        actionsPanel.Name = "actionsPanel"
        actionsPanel.Padding = New System.Windows.Forms.Padding(22, 10, 0, 6)
        actionsPanel.Size = New System.Drawing.Size(1114, 52)
        actionsPanel.TabIndex = 2
        actionsPanel.WrapContents = True
        btnView.BackColor = System.Drawing.Color.FromArgb(55, 75, 99)
        btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnView.ForeColor = System.Drawing.Color.White
        btnView.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        btnView.Name = "btnView"
        btnView.Size = New System.Drawing.Size(140, 36)
        btnView.Text = "View details"
        btnView.UseVisualStyleBackColor = False
        btnAdd.BackColor = System.Drawing.Color.FromArgb(31, 111, 235)
        btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnAdd.ForeColor = System.Drawing.Color.White
        btnAdd.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New System.Drawing.Size(140, 36)
        btnAdd.Text = "Add student"
        btnAdd.UseVisualStyleBackColor = False
        btnEdit.BackColor = System.Drawing.Color.FromArgb(55, 75, 99)
        btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnEdit.ForeColor = System.Drawing.Color.White
        btnEdit.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New System.Drawing.Size(140, 36)
        btnEdit.Text = "Edit selected"
        btnEdit.UseVisualStyleBackColor = False
        btnDelete.BackColor = System.Drawing.Color.FromArgb(190, 55, 55)
        btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnDelete.ForeColor = System.Drawing.Color.White
        btnDelete.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New System.Drawing.Size(140, 36)
        btnDelete.Text = "Delete selected"
        btnDelete.UseVisualStyleBackColor = False
        btnClear.BackColor = System.Drawing.Color.FromArgb(230, 235, 241)
        btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnClear.ForeColor = System.Drawing.Color.FromArgb(45, 55, 70)
        btnClear.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        btnClear.Name = "btnClear"
        btnClear.Size = New System.Drawing.Size(140, 36)
        btnClear.Text = "Clear selection"
        btnClear.UseVisualStyleBackColor = False
        btnRefresh.BackColor = System.Drawing.Color.FromArgb(230, 235, 241)
        btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnRefresh.ForeColor = System.Drawing.Color.FromArgb(45, 55, 70)
        btnRefresh.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New System.Drawing.Size(140, 36)
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        btnOpenDatabase.BackColor = System.Drawing.Color.FromArgb(230, 235, 241)
        btnOpenDatabase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnOpenDatabase.ForeColor = System.Drawing.Color.FromArgb(45, 55, 70)
        btnOpenDatabase.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        btnOpenDatabase.Name = "btnOpenDatabase"
        btnOpenDatabase.Size = New System.Drawing.Size(140, 36)
        btnOpenDatabase.Text = "Open database"
        btnOpenDatabase.UseVisualStyleBackColor = False
        gridContainer.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        gridContainer.Controls.Add(studentsGrid)
        gridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        gridContainer.Location = New System.Drawing.Point(3, 214)
        gridContainer.Name = "gridContainer"
        gridContainer.Padding = New System.Windows.Forms.Padding(22, 4, 22, 12)
        gridContainer.TabIndex = 2
        studentsGrid.AllowUserToAddRows = False
        studentsGrid.AllowUserToDeleteRows = False
        studentsGrid.AllowUserToResizeRows = False
        studentsGrid.AutoGenerateColumns = False
        studentsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        studentsGrid.BackgroundColor = System.Drawing.Color.White
        studentsGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        studentsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        studentsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        studentsGrid.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        studentsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(25, 45, 70)
        studentsGrid.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        studentsGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White
        studentsGrid.ColumnHeadersDefaultCellStyle.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        studentsGrid.ColumnHeadersHeight = 44
        studentsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        studentsGrid.ColumnHeadersVisible = True
        studentsGrid.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        studentsGrid.DefaultCellStyle.BackColor = System.Drawing.Color.White
        studentsGrid.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        studentsGrid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(45, 55, 70)
        studentsGrid.DefaultCellStyle.Padding = New System.Windows.Forms.Padding(10, 0, 6, 0)
        studentsGrid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 252)
        studentsGrid.GridColor = System.Drawing.Color.FromArgb(229, 234, 240)
        colStudentNumber.DataPropertyName = "StudentNumber"
        colStudentNumber.HeaderText = "Student number"
        colStudentNumber.Name = "StudentNumber"
        colStudentNumber.Width = 145
        colFirstName.DataPropertyName = "FirstName"
        colFirstName.HeaderText = "First name"
        colFirstName.Name = "FirstName"
        colFirstName.Width = 140
        colLastName.DataPropertyName = "LastName"
        colLastName.HeaderText = "Last name"
        colLastName.Name = "LastName"
        colLastName.Width = 150
        colCourse.DataPropertyName = "Course"
        colCourse.HeaderText = "Course"
        colCourse.Name = "Course"
        colCourse.Width = 180
        colEmail.DataPropertyName = "Email"
        colEmail.HeaderText = "Email"
        colEmail.Name = "Email"
        colEmail.Width = 240
        colPhone.DataPropertyName = "Phone"
        colPhone.HeaderText = "Phone"
        colPhone.Name = "Phone"
        colPhone.Width = 130
        colStudentId.DataPropertyName = "StudentId"
        colStudentId.HeaderText = "StudentId"
        colStudentId.Name = "StudentId"
        colStudentId.Visible = False
        colStudentId.Width = 80
        studentsGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {colStudentNumber, colFirstName, colLastName, colCourse, colEmail, colPhone, colStudentId})
        studentsGrid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 228, 250)
        studentsGrid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(25, 45, 70)
        studentsGrid.Dock = System.Windows.Forms.DockStyle.Fill
        studentsGrid.EnableHeadersVisualStyles = False
        studentsGrid.Location = New System.Drawing.Point(22, 4)
        studentsGrid.MultiSelect = False
        studentsGrid.Name = "studentsGrid"
        studentsGrid.ReadOnly = True
        studentsGrid.RowHeadersVisible = False
        studentsGrid.RowTemplate.Height = 42
        studentsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        studentsGrid.TabIndex = 0
        footerPanel.BackColor = System.Drawing.Color.White
        footerPanel.Controls.Add(lblStatus)
        footerPanel.Dock = System.Windows.Forms.DockStyle.Fill
        footerPanel.Location = New System.Drawing.Point(3, 667)
        footerPanel.Name = "footerPanel"
        footerPanel.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        footerPanel.TabIndex = 3
        lblStatus.Dock = System.Windows.Forms.DockStyle.Fill
        lblStatus.ForeColor = System.Drawing.Color.FromArgb(95, 110, 125)
        lblStatus.Name = "lblStatus"
        lblStatus.TabIndex = 0
        lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        ClientSize = New System.Drawing.Size(1120, 760)
        Controls.Add(pageLayout)
        Font = New System.Drawing.Font("Segoe UI", 9.0!)
        MinimumSize = New System.Drawing.Size(1040, 680)
        Name = "frmStudentManagement"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Student Management"
        pageLayout.ResumeLayout(False)
        headerPanel.ResumeLayout(False)
        headerPanel.PerformLayout()
        searchPanel.ResumeLayout(False)
        searchPanel.PerformLayout()
        actionsPanel.ResumeLayout(False)
        gridContainer.ResumeLayout(False)
        CType(studentsGrid, System.ComponentModel.ISupportInitialize).EndInit()
        footerPanel.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend colStudentNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend colFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend colLastName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend colCourse As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend colEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend colPhone As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend colStudentId As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class
