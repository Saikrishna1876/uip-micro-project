<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblTitle = New Label()
        btnAddStudent = New Button()
        btnViewRecords = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 20F)
        lblTitle.ForeColor = Color.FromArgb(CByte(44), CByte(62), CByte(80))
        lblTitle.Location = New Point(60, 84)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(646, 46)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Student Information Management System"
        lblTitle.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnAddStudent
        ' 
        btnAddStudent.BackColor = Color.FromArgb(CByte(52), CByte(152), CByte(219))
        btnAddStudent.ForeColor = Color.White
        btnAddStudent.Location = New Point(252, 236)
        btnAddStudent.Name = "btnAddStudent"
        btnAddStudent.Size = New Size(250, 60)
        btnAddStudent.TabIndex = 1
        btnAddStudent.Text = "➕ Add New Student"
        btnAddStudent.UseVisualStyleBackColor = False
        ' 
        ' btnViewRecords
        ' 
        btnViewRecords.BackColor = Color.FromArgb(CByte(52), CByte(152), CByte(219))
        btnViewRecords.ForeColor = Color.White
        btnViewRecords.Location = New Point(252, 302)
        btnViewRecords.Name = "btnViewRecords"
        btnViewRecords.Size = New Size(250, 60)
        btnViewRecords.TabIndex = 2
        btnViewRecords.Text = "📋 View All Records"
        btnViewRecords.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.FromArgb(CByte(192), CByte(57), CByte(43))
        btnExit.ForeColor = Color.White
        btnExit.Location = New Point(252, 368)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(250, 60)
        btnExit.TabIndex = 3
        btnExit.Text = "❌ Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' DashboardForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(236), CByte(240), CByte(241))
        ClientSize = New Size(782, 553)
        Controls.Add(btnExit)
        Controls.Add(btnViewRecords)
        Controls.Add(btnAddStudent)
        Controls.Add(lblTitle)
        Name = "DashboardForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "DashboardForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnAddStudent As Button
    Friend WithEvents btnViewRecords As Button
    Friend WithEvents btnExit As Button
End Class
