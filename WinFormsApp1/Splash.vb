Public Class Splash
    Private Sub SplashForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set up the splash screen UI
        Me.Opacity = 0
        Timer1.Interval = 20
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Fade in effect
        If Me.Opacity < 1 Then
            Me.Opacity += 0.05
        Else
            Timer1.Stop()
            Timer2.Start()
        End If
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        ' Display splash for 3 seconds then open main form
        Timer2.Stop()
        Dim mainForm As New DashboardForm()
        mainForm.Show()
        Me.Hide()
    End Sub
End Class
