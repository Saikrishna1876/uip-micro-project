Namespace My
    Partial Friend Class MyApplication
        Private Sub MyApplication_Startup(sender As Object, e As ApplicationServices.StartupEventArgs) Handles Me.Startup
            ' Show splash screen on startup
            Dim splash As New Splash()
            splash.ShowDialog()
        End Sub
    End Class
End Namespace
