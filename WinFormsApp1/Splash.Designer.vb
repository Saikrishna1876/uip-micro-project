<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Splash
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
        components = New ComponentModel.Container()
        lblTitle = New Label()
        lblSubtitle = New Label()
        lblAuthor = New Label()
        ProgressBar1 = New ProgressBar()
        Timer1 = New Timer(components)
        Timer2 = New Timer(components)
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(181, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(469, 154)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Student Information Management System"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Font = New Font("Segoe UI", 14F)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(236), CByte(240), CByte(241))
        lblSubtitle.Location = New Point(12, 177)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(138, 54)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Version 1.0"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblAuthor
        ' 
        lblAuthor.Font = New Font("Segoe UI", 12F)
        lblAuthor.ForeColor = Color.FromArgb(CByte(149), CByte(165), CByte(166))
        lblAuthor.Location = New Point(12, 231)
        lblAuthor.Name = "lblAuthor"
        lblAuthor.Size = New Size(235, 40)
        lblAuthor.TabIndex = 2
        lblAuthor.Text = "Developed By Saikrishna"
        lblAuthor.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(12, 357)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(811, 29)
        ProgressBar1.Style = ProgressBarStyle.Marquee
        ProgressBar1.TabIndex = 3
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 20
        ' 
        ' Timer2
        ' 
        Timer2.Interval = 3000
        ' 
        ' Splash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(44), CByte(62), CByte(80))
        ClientSize = New Size(835, 398)
        ControlBox = False
        Controls.Add(ProgressBar1)
        Controls.Add(lblAuthor)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "Splash"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        ResumeLayout(False)

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblAuthor As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Timer2 As Timer

End Class
