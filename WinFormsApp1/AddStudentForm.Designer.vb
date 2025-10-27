<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddStudentForm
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
        grpStudentInfo = New GroupBox()
        Label1 = New Label()
        txtStudentID = New TextBox()
        txtFullName = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        cmbGender = New ComboBox()
        cmbDepartment = New ComboBox()
        grpMarks = New GroupBox()
        txtSubject1 = New TextBox()
        Label6 = New Label()
        txtSubject2 = New TextBox()
        Label5 = New Label()
        txtSubject3 = New TextBox()
        Label7 = New Label()
        btnSave = New Button()
        btnClear = New Button()
        btnBack = New Button()
        grpStudentInfo.SuspendLayout()
        grpMarks.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpStudentInfo
        ' 
        grpStudentInfo.Controls.Add(grpMarks)
        grpStudentInfo.Controls.Add(cmbDepartment)
        grpStudentInfo.Controls.Add(cmbGender)
        grpStudentInfo.Controls.Add(Label3)
        grpStudentInfo.Controls.Add(Label4)
        grpStudentInfo.Controls.Add(txtFullName)
        grpStudentInfo.Controls.Add(Label2)
        grpStudentInfo.Controls.Add(txtStudentID)
        grpStudentInfo.Controls.Add(Label1)
        grpStudentInfo.Font = New Font("Segoe UI", 12F)
        grpStudentInfo.Location = New Point(12, 12)
        grpStudentInfo.Name = "grpStudentInfo"
        grpStudentInfo.Size = New Size(658, 430)
        grpStudentInfo.TabIndex = 0
        grpStudentInfo.TabStop = False
        grpStudentInfo.Text = "Student Info"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(49, 54)
        Label1.Name = "Label1"
        Label1.Size = New Size(104, 28)
        Label1.TabIndex = 0
        Label1.Text = "Student ID"
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Location = New Point(49, 94)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.ReadOnly = True
        txtStudentID.Size = New Size(268, 34)
        txtStudentID.TabIndex = 1
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(49, 190)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(268, 34)
        txtFullName.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(49, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 28)
        Label2.TabIndex = 2
        Label2.Text = "Full Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(344, 150)
        Label3.Name = "Label3"
        Label3.Size = New Size(117, 28)
        Label3.TabIndex = 6
        Label3.Text = "Department"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(344, 54)
        Label4.Name = "Label4"
        Label4.Size = New Size(76, 28)
        Label4.TabIndex = 4
        Label4.Text = "Gender"
        ' 
        ' cmbGender
        ' 
        cmbGender.FormattingEnabled = True
        cmbGender.Location = New Point(344, 94)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(268, 36)
        cmbGender.TabIndex = 8
        ' 
        ' cmbDepartment
        ' 
        cmbDepartment.FormattingEnabled = True
        cmbDepartment.Location = New Point(344, 190)
        cmbDepartment.Name = "cmbDepartment"
        cmbDepartment.Size = New Size(268, 36)
        cmbDepartment.TabIndex = 9
        ' 
        ' grpMarks
        ' 
        grpMarks.Controls.Add(txtSubject3)
        grpMarks.Controls.Add(Label7)
        grpMarks.Controls.Add(txtSubject2)
        grpMarks.Controls.Add(Label5)
        grpMarks.Controls.Add(txtSubject1)
        grpMarks.Controls.Add(Label6)
        grpMarks.Location = New Point(49, 263)
        grpMarks.Name = "grpMarks"
        grpMarks.Size = New Size(563, 118)
        grpMarks.TabIndex = 10
        grpMarks.TabStop = False
        grpMarks.Text = "Subject Marks (0-100)"
        ' 
        ' txtSubject1
        ' 
        txtSubject1.Location = New Point(15, 65)
        txtSubject1.Name = "txtSubject1"
        txtSubject1.Size = New Size(154, 34)
        txtSubject1.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F)
        Label6.Location = New Point(15, 42)
        Label6.Name = "Label6"
        Label6.Size = New Size(113, 20)
        Label6.TabIndex = 11
        Label6.Text = "Subject 1 Marks"
        ' 
        ' txtSubject2
        ' 
        txtSubject2.Location = New Point(191, 65)
        txtSubject2.Name = "txtSubject2"
        txtSubject2.Size = New Size(154, 34)
        txtSubject2.TabIndex = 14
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F)
        Label5.Location = New Point(191, 42)
        Label5.Name = "Label5"
        Label5.Size = New Size(113, 20)
        Label5.TabIndex = 13
        Label5.Text = "Subject 2 Marks"
        ' 
        ' txtSubject3
        ' 
        txtSubject3.Location = New Point(371, 65)
        txtSubject3.Name = "txtSubject3"
        txtSubject3.Size = New Size(154, 34)
        txtSubject3.TabIndex = 16
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F)
        Label7.Location = New Point(371, 42)
        Label7.Name = "Label7"
        Label7.Size = New Size(113, 20)
        Label7.TabIndex = 15
        Label7.Text = "Subject 3 Marks"
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(39), CByte(174), CByte(96))
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(61, 494)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(150, 45)
        btnSave.TabIndex = 1
        btnSave.Text = "💾 Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(243), CByte(156), CByte(18))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(265, 494)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(150, 45)
        btnClear.TabIndex = 2
        btnClear.Text = "🔄 Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(149), CByte(165), CByte(166))
        btnBack.ForeColor = Color.White
        btnBack.Location = New Point(474, 494)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(150, 45)
        btnBack.TabIndex = 3
        btnBack.Text = "⬅ Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' AddStudentForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(236), CByte(240), CByte(241))
        ClientSize = New Size(682, 603)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnSave)
        Controls.Add(grpStudentInfo)
        Name = "AddStudentForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AddStudentForm"
        grpStudentInfo.ResumeLayout(False)
        grpStudentInfo.PerformLayout()
        grpMarks.ResumeLayout(False)
        grpMarks.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpStudentInfo As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbDepartment As ComboBox
    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents grpMarks As GroupBox
    Friend WithEvents txtSubject3 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSubject2 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtSubject1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
End Class
