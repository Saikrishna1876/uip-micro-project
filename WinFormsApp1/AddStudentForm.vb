Imports System.IO

Public Class AddStudentForm

    Private Sub AddStudentForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize ComboBox for Gender
        cmbGender.Items.AddRange(New String() {"Male", "Female", "Other"})
        cmbGender.SelectedIndex = 0

        ' Initialize ComboBox for Department
        cmbDepartment.Items.AddRange(New String() {"Computer Science", "Information Technology",
                                                    "Electronics", "Mechanical", "Civil", "Electrical"})
        cmbDepartment.SelectedIndex = 0

        ' Generate Student ID automatically
        GenerateStudentID()

        ' Apply styling
        ApplyStyling()
    End Sub

    Private Sub ApplyStyling()
        Me.Text = "Add New Student"

        ' Style all labels
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label Then
                Dim lbl As Label = CType(ctrl, Label)
                lbl.Font = New Font("Segoe UI", 11, FontStyle.Regular)
                lbl.ForeColor = Color.FromArgb(52, 73, 94)
            End If
        Next

        ' Style textboxes
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then
                Dim txt As TextBox = CType(ctrl, TextBox)
                txt.Font = New Font("Segoe UI", 10)
                txt.BorderStyle = BorderStyle.FixedSingle
            End If
        Next
    End Sub

    ' Generate unique Student ID
    Private Sub GenerateStudentID()
        Dim newID As Integer = DashboardForm.StudentList.Count + 1
        txtStudentID.Text = "STU" & newID.ToString("D4")
        txtStudentID.ReadOnly = True
        txtStudentID.BackColor = Color.LightGray
    End Sub

    ' Validation: Allow only numbers in marks textboxes
    Private Sub txtMarks_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSubject1.KeyPress,
                                                                                      txtSubject2.KeyPress,
                                                                                      txtSubject3.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
            MessageBox.Show("Please enter only numbers for marks.", "Invalid Input",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Save Button Click Event
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validate all fields
        If ValidateFields() Then
            Try
                ' Calculate average marks
                Dim totalMarks As Integer = Integer.Parse(txtSubject1.Text) +
                                          Integer.Parse(txtSubject2.Text) +
                                          Integer.Parse(txtSubject3.Text)
                Dim averageMarks As Double = totalMarks / 3.0

                ' Calculate grade based on average
                Dim grade As String = ""
                Select Case averageMarks
                    Case >= 90
                        grade = "A+"
                    Case >= 80
                        grade = "A"
                    Case >= 70
                        grade = "B+"
                    Case >= 60
                        grade = "B"
                    Case >= 50
                        grade = "C"
                    Case Else
                        grade = "F"
                End Select

                ' Create new student object
                Dim newStudent As New Student(
                    txtStudentID.Text,
                    txtFullName.Text.Trim(),
                    cmbGender.SelectedItem.ToString(),
                    cmbDepartment.SelectedItem.ToString(),
                    Integer.Parse(txtSubject1.Text),
                    Integer.Parse(txtSubject2.Text),
                    Integer.Parse(txtSubject3.Text),
                    grade
                )

                ' Add to list
                DashboardForm.StudentList.Add(newStudent)

                ' Save to CSV file
                SaveToCSV(newStudent)

                ' Success message
                MessageBox.Show("Student record saved successfully!" & vbCrLf &
                              "Student ID: " & newStudent.StudentID & vbCrLf &
                              "Average Marks: " & newStudent.AverageMarks.ToString("F2") & vbCrLf &
                              "Grade: " & newStudent.Grade,
                              "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Clear fields for next entry
                ClearFields()

            Catch ex As Exception
                MessageBox.Show("Error saving student: " & ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Validate all input fields
    Private Function ValidateFields() As Boolean
        ' Check if full name is empty
        If String.IsNullOrWhiteSpace(txtFullName.Text) Then
            MessageBox.Show("Please enter student's full name.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFullName.Focus()
            Return False
        End If

        ' Validate marks for Subject 1
        If Not ValidateMarks(txtSubject1, "Subject 1") Then Return False
        If Not ValidateMarks(txtSubject2, "Subject 2") Then Return False
        If Not ValidateMarks(txtSubject3, "Subject 3") Then Return False

        Return True
    End Function

    ' Validate individual marks field
    Private Function ValidateMarks(txt As TextBox, subjectName As String) As Boolean
        If String.IsNullOrWhiteSpace(txt.Text) Then
            MessageBox.Show($"Please enter marks for {subjectName}.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt.Focus()
            Return False
        End If

        Dim marks As Integer
        If Not Integer.TryParse(txt.Text, marks) Then
            MessageBox.Show($"Invalid marks for {subjectName}.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt.Focus()
            Return False
        End If

        If marks < 0 Or marks > 100 Then
            MessageBox.Show($"Marks for {subjectName} must be between 0 and 100.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt.Focus()
            Return False
        End If

        Return True
    End Function

    ' Save student data to CSV file
    Private Sub SaveToCSV(student As Student)
        Try
            Dim fileExists As Boolean = File.Exists(DashboardForm.CSVFilePath)

            Using writer As New StreamWriter(DashboardForm.CSVFilePath, True)
                ' Write header if file doesn't exist
                If Not fileExists Then
                    writer.WriteLine("StudentID,FullName,Gender,Department,Subject1,Subject2,Subject3")
                End If

                ' Write student data
                writer.WriteLine($"{student.StudentID},{student.FullName},{student.Gender}," &
                               $"{student.Department},{student.Subject1Marks}," &
                               $"{student.Subject2Marks},{student.Subject3Marks}")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error writing to CSV: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Clear all input fields
    Private Sub ClearFields()
        txtFullName.Clear()
        txtSubject1.Clear()
        txtSubject2.Clear()
        txtSubject3.Clear()
        cmbGender.SelectedIndex = 0
        cmbDepartment.SelectedIndex = 0
        GenerateStudentID()
        txtFullName.Focus()
    End Sub

    ' Clear Button Click Event
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    ' Back Button Click Event
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub
End Class
