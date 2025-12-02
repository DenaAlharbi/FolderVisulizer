<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.BtnBrowse = New System.Windows.Forms.Button()
        Me.LstFolderExplorer = New System.Windows.Forms.ListBox()
        Me.VisulizationPanel = New System.Windows.Forms.Panel()
        Me.BtnTree = New System.Windows.Forms.Button()
        Me.BtnBarChart = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.VisulizationPanel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.BtnBrowse)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LstFolderExplorer)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.AccessibleName = ""
        Me.SplitContainer1.Panel2.Controls.Add(Me.VisulizationPanel)
        Me.SplitContainer1.Size = New System.Drawing.Size(980, 583)
        Me.SplitContainer1.SplitterDistance = 326
        Me.SplitContainer1.TabIndex = 0
        '
        'BtnBrowse
        '
        Me.BtnBrowse.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.BtnBrowse.Location = New System.Drawing.Point(193, 509)
        Me.BtnBrowse.Name = "BtnBrowse"
        Me.BtnBrowse.Size = New System.Drawing.Size(118, 62)
        Me.BtnBrowse.TabIndex = 1
        Me.BtnBrowse.Text = "Browse"
        Me.BtnBrowse.UseVisualStyleBackColor = True
        '
        'LstFolderExplorer
        '
        Me.LstFolderExplorer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LstFolderExplorer.FormattingEnabled = True
        Me.LstFolderExplorer.ItemHeight = 25
        Me.LstFolderExplorer.Location = New System.Drawing.Point(0, 0)
        Me.LstFolderExplorer.Name = "LstFolderExplorer"
        Me.LstFolderExplorer.Size = New System.Drawing.Size(326, 583)
        Me.LstFolderExplorer.TabIndex = 0
        '
        'VisulizationPanel
        '
        Me.VisulizationPanel.AutoScroll = True
        Me.VisulizationPanel.Controls.Add(Me.Panel1)
        Me.VisulizationPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.VisulizationPanel.Location = New System.Drawing.Point(0, 0)
        Me.VisulizationPanel.Margin = New System.Windows.Forms.Padding(3, 3, 0, 0)
        Me.VisulizationPanel.Name = "VisulizationPanel"
        Me.VisulizationPanel.Size = New System.Drawing.Size(650, 583)
        Me.VisulizationPanel.TabIndex = 1
        '
        'BtnTree
        '
        Me.BtnTree.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.BtnTree.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.BtnTree.Location = New System.Drawing.Point(3, 3)
        Me.BtnTree.Name = "BtnTree"
        Me.BtnTree.Size = New System.Drawing.Size(118, 58)
        Me.BtnTree.TabIndex = 0
        Me.BtnTree.Text = "Tree"
        Me.BtnTree.UseVisualStyleBackColor = True
        '
        'BtnBarChart
        '
        Me.BtnBarChart.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.BtnBarChart.Location = New System.Drawing.Point(127, 3)
        Me.BtnBarChart.Name = "BtnBarChart"
        Me.BtnBarChart.Size = New System.Drawing.Size(118, 58)
        Me.BtnBarChart.TabIndex = 1
        Me.BtnBarChart.Text = "BarChart"
        Me.BtnBarChart.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.BtnTree)
        Me.Panel1.Controls.Add(Me.BtnBarChart)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(650, 84)
        Me.Panel1.TabIndex = 2
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(980, 583)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.VisulizationPanel.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents LstFolderExplorer As ListBox
    Friend WithEvents BtnBrowse As Button
    Friend WithEvents VisulizationPanel As Panel
    Friend WithEvents BtnTree As Button
    Friend WithEvents BtnBarChart As Button
    Friend WithEvents Panel1 As Panel
End Class
