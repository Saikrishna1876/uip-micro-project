Public Class Student
    ' Properties for Student
    Public Property StudentID As String
    Public Property FullName As String
    Public Property Gender As String
    Public Property Department As String
    Public Property Subject1Marks As Integer
    Public Property Subject2Marks As Integer
    Public Property Subject3Marks As Integer
    Public Property Grade As String

    ' Calculated Properties
    Public ReadOnly Property AverageMarks As Double
        Get
            Return (Subject1Marks + Subject2Marks + Subject3Marks) / 3
        End Get
    End Property


    ' Constructor
    Public Sub New()
    End Sub

    Public Sub New(id As String, name As String, gd As String, dept As String,
                   m1 As Integer, m2 As Integer, m3 As Integer, gr As String)
        StudentID = id
        FullName = name
        Gender = gd
        Department = dept
        Subject1Marks = m1
        Subject2Marks = m2
        Subject3Marks = m3
        Grade = gr
    End Sub
End Class
