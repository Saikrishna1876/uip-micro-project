Imports System.IO

Public Class ViewRecordsForm

    Private Sub ViewRecordsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configure DataGridView
        ConfigureDataGridView()

        ' Load all records
        LoadAllRecords()

        ' Apply styling
        ApplyStyling()
    End Sub

    Private Sub ApplyStyling()
        Me.Text = "View Student Records"

        ' Style buttons
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Button Then
                Dim btn As Button = CType(ctrl, Button)
                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderSize = 0
                btn.ForeColor = Color.White
                btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                btn.Cursor = Cursors.Hand
            End If
        Next
    End Sub

    ' Configure DataGridView appearance and columns
    Private Sub ConfigureDataGridView()
        With dgvStudents
            .AutoGenerateColumns = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersHeight = 40
            .RowTemplate.Height = 35
            .EnableHeadersVisualStyles = False
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241)

            ' Define columns
            .Columns.Clear()

            Dim colID As New DataGridViewTextBoxColumn()
            colID.HeaderText = "Student ID"
            colID.DataPropertyName = "StudentID"
            colID.Width = 120
            .Columns.Add(colID)

            Dim colName As New DataGridViewTextBoxColumn()
            colName.HeaderText = "Full Name"
            colName.DataPropertyName = "FullName"
            colName.Width = 200
            .Columns.Add(colName)

            Dim colGender As New DataGridViewTextBoxColumn()
            colGender.HeaderText = "Gender"
            colGender.DataPropertyName = "Gender"
            colGender.Width = 100
            .Columns.Add(colGender)

            Dim colDept As New DataGridViewTextBoxColumn()
            colDept.HeaderText = "Department"
            colDept.DataPropertyName = "Department"
            colDept.Width = 180
            .Columns.Add(colDept)

            Dim colSub1 As New DataGridViewTextBoxColumn()
            colSub1.HeaderText = "Subject 1"
            colSub1.DataPropertyName = "Subject1Marks"
            colSub1.Width = 90
            .Columns.Add(colSub1)

            Dim colSub2 As New DataGridViewTextBoxColumn()
            colSub2.HeaderText = "Subject 2"
            colSub2.DataPropertyName = "Subject2Marks"
            colSub2.Width = 90
            .Columns.Add(colSub2)

            Dim colSub3 As New DataGridViewTextBoxColumn()
            colSub3.HeaderText = "Subject 3"
            colSub3.DataPropertyName = "Subject3Marks"
            colSub3.Width = 90
            .Columns.Add(colSub3)

            Dim colAvg As New DataGridViewTextBoxColumn()
            colAvg.HeaderText = "Average"
            colAvg.DataPropertyName = "AverageMarks"
            colAvg.Width = 90
            colAvg.DefaultCellStyle.Format = "F2"
            .Columns.Add(colAvg)

            Dim colGrade As New DataGridViewTextBoxColumn()
            colGrade.HeaderText = "Grade"
            colGrade.DataPropertyName = "Grade"
            colGrade.Width = 80
            .Columns.Add(colGrade)
        End With
    End Sub

    ' Load all student records into DataGridView
    Private Sub LoadAllRecords()
        Try
            dgvStudents.DataSource = Nothing
            dgvStudents.DataSource = DashboardForm.StudentList

            ' Update record count label
            lblRecordCount.Text = $"Total Records: {DashboardForm.StudentList.Count}"

            ' Color code grades
            'ColorCodeGrades()
        Catch ex As Exception
            MessageBox.Show("Error loading records: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Color code grade cells based on value
    'Private Sub ColorCodeGrades()
    '    MessageBox.Show("Columns: " & dgvStudents.Columns.)
    '    If Not dgvStudents.Columns.Contains("Grade") Then
    '        Return
    '    End If
    '    Dim gradeColumnIndex As Integer = dgvStudents.Columns("Grade").Index
    '    For Each row As DataGridViewRow In dgvStudents.Rows
    '        If row.Cells(gradeColumnIndex).Value IsNot Nothing Then
    '            Dim grade As String = row.Cells(gradeColumnIndex).Value.ToString()
    '            Select Case grade
    '                Case "A"
    '                    row.Cells(gradeColumnIndex).Style.BackColor = Color.FromArgb(46, 204, 113)
    '                    row.Cells(gradeColumnIndex).Style.ForeColor = Color.White
    '                Case "B"
    '                    row.Cells(gradeColumnIndex).Style.BackColor = Color.FromArgb(52, 152, 219)
    '                    row.Cells(gradeColumnIndex).Style.ForeColor = Color.White
    '                Case "C"
    '                    row.Cells(gradeColumnIndex).Style.BackColor = Color.FromArgb(241, 196, 15)
    '                Case "D"
    '                    row.Cells(gradeColumnIndex).Style.BackColor = Color.FromArgb(230, 126, 34)
    '                    row.Cells(gradeColumnIndex).Style.ForeColor = Color.White
    '                Case "F"
    '                    row.Cells(gradeColumnIndex).Style.BackColor = Color.FromArgb(231, 76, 60)
    '                    row.Cells(gradeColumnIndex).Style.ForeColor = Color.White
    '            End Select
    '        End If
    '    Next
    'End Sub

    ' Search by Student ID
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If String.IsNullOrWhiteSpace(txtSearch.Text) Then
            MessageBox.Show("Please enter a Student ID to search.", "Search",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Dim searchID As String = txtSearch.Text.Trim().ToUpper()
            Dim foundStudents As List(Of Student) = DashboardForm.StudentList.Where(
                Function(s)
                    Return s.StudentID.ToUpper().Contains(searchID) OrElse
                           s.FullName.ToUpper().Contains(searchID)
                End Function).ToList()

            If foundStudents.Count > 0 Then
                dgvStudents.DataSource = Nothing
                dgvStudents.DataSource = foundStudents
                lblRecordCount.Text = $"Found {foundStudents.Count} record(s)"
                'ColorCodeGrades()
            Else
                MessageBox.Show("No student found with the given ID or Name.", "Search Result",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error during search: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Refresh to show all records
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadAllRecords()
    End Sub

    ' Delete selected record
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvStudents.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to delete.", "Delete",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Dim selectedStudent As Student = CType(dgvStudents.SelectedRows(0).DataBoundItem, Student)

            Dim result As DialogResult = MessageBox.Show(
                $"Are you sure you want to delete this record?{vbCrLf}" &
                $"Student ID: {selectedStudent.StudentID}{vbCrLf}" &
                $"Name: {selectedStudent.FullName}",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                ' Remove from list
                DashboardForm.StudentList.Remove(selectedStudent)

                ' Update CSV file
                UpdateCSVFile()

                ' Refresh grid
                LoadAllRecords()

                MessageBox.Show("Record deleted successfully.", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting record: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Update CSV file with current data
    Private Sub UpdateCSVFile()
        Try
            Using writer As New StreamWriter(DashboardForm.CSVFilePath, False)
                ' Write header
                writer.WriteLine("StudentID,FullName,Gender,Department,Subject1,Subject2,Subject3")

                ' Write all student records
                For Each student In DashboardForm.StudentList
                    writer.WriteLine($"{student.StudentID},{student.FullName},{student.Gender}," &
                                   $"{student.Department},{student.Subject1Marks}," &
                                   $"{student.Subject2Marks},{student.Subject3Marks}")
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating CSV file: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Calculate and show grade statistics
    Private Sub btnCalculateGrade_Click(sender As Object, e As EventArgs) Handles btnCalculateGrade.Click
        If DashboardForm.StudentList.Count = 0 Then
            MessageBox.Show("No records available.", "Grade Statistics",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Dim gradeA = DashboardForm.StudentList.Where(Function(s) s.Grade = "A").Count()
            Dim gradeB = DashboardForm.StudentList.Where(Function(s) s.Grade = "B").Count()
            Dim gradeC = DashboardForm.StudentList.Where(Function(s) s.Grade = "C").Count()
            Dim gradeD = DashboardForm.StudentList.Where(Function(s) s.Grade = "D").Count()
            Dim gradeF = DashboardForm.StudentList.Where(Function(s) s.Grade = "F").Count()
            Dim avgMarks = DashboardForm.StudentList.Average(Function(s) s.AverageMarks)

            Dim stats As String = "📊 Grade Distribution Statistics" & vbCrLf & vbCrLf &
                                 $"Grade A: {gradeA} students" & vbCrLf &
                                 $"Grade B: {gradeB} students" & vbCrLf &
                                 $"Grade C: {gradeC} students" & vbCrLf &
                                 $"Grade D: {gradeD} students" & vbCrLf &
                                 $"Grade F: {gradeF} students" & vbCrLf & vbCrLf &
                                 $"Class Average: {avgMarks:F2}"

            MessageBox.Show(stats, "Grade Statistics", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error calculating statistics: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Export records to CSV
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
            saveDialog.FileName = $"StudentRecords_{DateTime.Now:yyyyMMdd_HHmmss}.csv"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Using writer As New StreamWriter(saveDialog.FileName)
                    ' Write header with all fields including calculated ones
                    writer.WriteLine("StudentID,FullName,Gender,Department," &
                                   "Subject1,Subject2,Subject3,Average,Grade")

                    ' Write all student data
                    For Each student In DashboardForm.StudentList
                        writer.WriteLine($"{student.StudentID},{student.FullName}," &
                                       $"{student.Gender},{student.Department}," &
                                       $"{student.Subject1Marks},{student.Subject2Marks}," &
                                       $"{student.Subject3Marks},{student.AverageMarks:F2}," &
                                       $"{student.Grade}")
                    Next
                End Using

                MessageBox.Show($"Records exported successfully to:{vbCrLf}{saveDialog.FileName}",
                              "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error exporting records: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub
End Class
