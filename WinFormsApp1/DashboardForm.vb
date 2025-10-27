Imports System.IO

Public Class DashboardForm
    ' Shared list to store all students (in-memory storage)
    Public Shared StudentList As New List(Of Student)
    Public Shared CSVFilePath As String = Application.StartupPath & "\students.csv"

    Private Sub DashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load existing data from CSV if file exists
        LoadDataFromCSV()

        ' Apply modern styling
        ApplyStyling()
    End Sub

    Private Sub ApplyStyling()
        ' Set form styling
        Me.Text = "Student Information Management System"

        ' Style buttons with hover effects
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Button Then
                Dim btn As Button = CType(ctrl, Button)
                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderSize = 0
                btn.ForeColor = Color.White
                btn.Font = New Font("Segoe UI", 12, FontStyle.Bold)
                btn.Cursor = Cursors.Hand
            End If
        Next
    End Sub

    ' Function to load data from CSV file
    Private Sub LoadDataFromCSV()
        Try
            If File.Exists(CSVFilePath) Then
                StudentList.Clear()
                Dim lines() As String = File.ReadAllLines(CSVFilePath)

                ' Create CSV file with header if it doesn't exist
                If lines.Length = 0 Then
                    File.WriteAllText(CSVFilePath, "StudentID,FullName,Gender,Department,Subject1,Subject2,Subject3,Grade" & vbCrLf)
                    Return
                End If

                ' Skip header line
                For i As Integer = 1 To lines.Length - 1
                    Dim parts() As String = lines(i).Split(","c)
                    If parts.Length >= 7 Then ' Make sure we have all required fields
                        Dim student As New Student(
                            parts(0).Trim(), ' StudentID
                            parts(1).Trim(), ' FullName
                            parts(2).Trim(), ' Gender
                            parts(3).Trim(), ' Department
                            Integer.Parse(parts(4).Trim()), ' Subject1Marks
                            Integer.Parse(parts(5).Trim()), ' Subject2Marks
                            Integer.Parse(parts(6).Trim()),  ' Subject3Marks
                            parts(7).Trim()  ' Grade
                        )
                        StudentList.Add(student)
                    End If
                Next
            Else
                ' Create new CSV file with header
                File.WriteAllText(CSVFilePath, "StudentID,FullName,Gender,Department,Subject1,Subject2,Subject3,Grade" & vbCrLf)
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAddStudent_Click(sender As Object, e As EventArgs) Handles btnAddStudent.Click
        ' Open Add Student Form
        Dim addForm As New AddStudentForm()
        addForm.ShowDialog()
    End Sub

    Private Sub btnViewRecords_Click(sender As Object, e As EventArgs) Handles btnViewRecords.Click
        ' Open View Records Form
        Dim viewForm As New ViewRecordsForm()
        viewForm.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        ' Confirm exit
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?",
                                                      "Confirm Exit",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ' Button hover effects
    Private Sub Button_MouseEnter(sender As Object, e As EventArgs) Handles btnAddStudent.MouseEnter,
                                                                              btnViewRecords.MouseEnter,
                                                                              btnExit.MouseEnter
        Dim btn As Button = CType(sender, Button)
        btn.BackColor = Color.FromArgb(41, 128, 185) ' Lighter blue on hover
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs) Handles btnAddStudent.MouseLeave,
                                                                              btnViewRecords.MouseLeave,
                                                                              btnExit.MouseLeave
        Dim btn As Button = CType(sender, Button)
        If btn.Name = "btnExit" Then
            btn.BackColor = Color.FromArgb(192, 57, 43) ' Red for exit
        Else
            btn.BackColor = Color.FromArgb(52, 152, 219) ' Blue for others
        End If
    End Sub
End Class
