<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ViewRecordsForm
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
        pnlTop = New Panel()
        lblRecordCount = New Label()
        lblTitle = New Label()
        Panel1 = New Panel()
        btnRefresh = New Button()
        btnSearch = New Button()
        txtSearch = New TextBox()
        Label1 = New Label()
        dgvStudents = New DataGridView()
        pnlButtons = New Panel()
        btnBack = New Button()
        btnExport = New Button()
        btnCalculateGrade = New Button()
        btnDelete = New Button()
        pnlTop.SuspendLayout()
        Panel1.SuspendLayout()
        CType(dgvStudents, ComponentModel.ISupportInitialize).BeginInit()
        pnlButtons.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlTop
        ' 
        pnlTop.BackColor = Color.White
        pnlTop.Controls.Add(lblRecordCount)
        pnlTop.Controls.Add(lblTitle)
        pnlTop.Dock = DockStyle.Top
        pnlTop.Location = New Point(0, 0)
        pnlTop.Name = "pnlTop"
        pnlTop.Size = New Size(1082, 80)
        pnlTop.TabIndex = 0
        ' 
        ' lblRecordCount
        ' 
        lblRecordCount.AutoSize = True
        lblRecordCount.Font = New Font("Segoe UI", 10F)
        lblRecordCount.Location = New Point(941, 22)
        lblRecordCount.Name = "lblRecordCount"
        lblRecordCount.Size = New Size(129, 23)
        lblRecordCount.TabIndex = 1
        lblRecordCount.Text = "Total Records: 0"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblTitle.Location = New Point(12, 22)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(271, 37)
        lblTitle.TabIndex = 0
        lblTitle.Text = "📚 Student Records"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(189), CByte(195), CByte(199))
        Panel1.Controls.Add(btnRefresh)
        Panel1.Controls.Add(btnSearch)
        Panel1.Controls.Add(txtSearch)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 80)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1082, 60)
        Panel1.TabIndex = 2
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(CByte(149), CByte(165), CByte(166))
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(450, 14)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(94, 29)
        btnRefresh.TabIndex = 6
        btnRefresh.Text = "🔄 Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.FromArgb(CByte(52), CByte(152), CByte(219))
        btnSearch.ForeColor = Color.White
        btnSearch.Location = New Point(350, 14)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(94, 29)
        btnSearch.TabIndex = 5
        btnSearch.Text = "🔍 Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(94, 14)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(250, 27)
        txtSearch.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10F)
        Label1.Location = New Point(12, 14)
        Label1.Name = "Label1"
        Label1.Size = New Size(65, 23)
        Label1.TabIndex = 3
        Label1.Text = "Search:"
        ' 
        ' dgvStudents
        ' 
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudents.Dock = DockStyle.Fill
        dgvStudents.Location = New Point(0, 140)
        dgvStudents.Name = "dgvStudents"
        dgvStudents.RowHeadersWidth = 51
        dgvStudents.Size = New Size(1082, 513)
        dgvStudents.TabIndex = 7
        ' 
        ' pnlButtons
        ' 
        pnlButtons.BackColor = Color.White
        pnlButtons.Controls.Add(btnBack)
        pnlButtons.Controls.Add(btnExport)
        pnlButtons.Controls.Add(btnCalculateGrade)
        pnlButtons.Controls.Add(btnDelete)
        pnlButtons.Dock = DockStyle.Bottom
        pnlButtons.Location = New Point(0, 583)
        pnlButtons.Name = "pnlButtons"
        pnlButtons.Size = New Size(1082, 70)
        pnlButtons.TabIndex = 7
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(149), CByte(165), CByte(166))
        btnBack.ForeColor = Color.White
        btnBack.Location = New Point(480, 13)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(150, 45)
        btnBack.TabIndex = 10
        btnBack.Tag = ""
        btnBack.Text = "⬅ Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(22), CByte(160), CByte(133))
        btnExport.ForeColor = Color.White
        btnExport.Location = New Point(324, 13)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(150, 45)
        btnExport.TabIndex = 9
        btnExport.Tag = ""
        btnExport.Text = "📤 Export Records"""
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' btnCalculateGrade
        ' 
        btnCalculateGrade.BackColor = Color.FromArgb(CByte(155), CByte(89), CByte(182))
        btnCalculateGrade.ForeColor = Color.White
        btnCalculateGrade.Location = New Point(168, 13)
        btnCalculateGrade.Name = "btnCalculateGrade"
        btnCalculateGrade.Size = New Size(150, 45)
        btnCalculateGrade.TabIndex = 8
        btnCalculateGrade.Tag = ""
        btnCalculateGrade.Text = "📊 Grade Stats"
        btnCalculateGrade.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.FromArgb(CByte(231), CByte(76), CByte(60))
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(12, 13)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(150, 45)
        btnDelete.TabIndex = 7
        btnDelete.Tag = ""
        btnDelete.Text = "🗑 Delete Selected"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' ViewRecordsForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(236), CByte(240), CByte(241))
        ClientSize = New Size(1082, 653)
        Controls.Add(pnlButtons)
        Controls.Add(dgvStudents)
        Controls.Add(Panel1)
        Controls.Add(pnlTop)
        Name = "ViewRecordsForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ViewRecordsForm"
        pnlTop.ResumeLayout(False)
        pnlTop.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(dgvStudents, ComponentModel.ISupportInitialize).EndInit()
        pnlButtons.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblRecordCount As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents pnlButtons As Panel
    Friend WithEvents btnBack As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents btnCalculateGrade As Button
    Friend WithEvents btnDelete As Button
End Class
