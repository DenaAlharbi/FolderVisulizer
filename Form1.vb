Imports System.IO ' Needed for DirectoryInfo, FileInfo, FolderBrowserDialog
Imports System.Windows.Forms ' Needed for FolderBrowserDialog


Public Class Form1
    Private folderRoot As IFileSystemComponent ' Declared here so all methods can use it
    Private explorer As FileSystemExplorer ' New instance of the helper class
    Private visualizationStrategy As IVisualizationStrategy
    ' In Form1.vb
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Keep this minimal. The only essential line is for the shared reference.
        explorer = New FileSystemExplorer(LstFolderExplorer)
        Folder.AppForm = Me
        visualizationStrategy = New TreeVisualization() ' Set default strategy
    End Sub
    Private Sub BtnTree_Click(sender As Object, e As EventArgs) Handles BtnTree.Click
        visualizationStrategy = New TreeVisualization()
        If folderRoot IsNot Nothing Then folderRoot.Visualize()
    End Sub

    Private Sub BtnBarChart_Click(sender As Object, e As EventArgs) Handles BtnBarChart.Click
        visualizationStrategy = New BarChartVisualization()
        If folderRoot IsNot Nothing Then folderRoot.Visualize()
    End Sub

    Private Sub VisulizationPanel_Paint(sender As Object, e As PaintEventArgs) Handles VisulizationPanel.Paint
        If folderRoot IsNot Nothing AndAlso visualizationStrategy IsNot Nothing Then
            visualizationStrategy.Draw(e.Graphics, folderRoot, VisulizationPanel.ClientSize)
        End If
    End Sub

    Private selectedFolderPath As String

    Private Sub BtnBrowse_Click(sender As Object, e As EventArgs) Handles BtnBrowse.Click
        Using dialog As New FolderBrowserDialog()
            If dialog.ShowDialog() = DialogResult.OK Then

                ' 1. BUILD THE STRUCTURE (delegated to the helper)
                folderRoot = explorer.BuildCompositeAndTraverse(dialog.SelectedPath)

                ' 2. Calculate all folder sizes 
                Dim totalSize As Long = folderRoot.CalculateSize()

                ' 3. DISPLAY THE HIERARCHY (delegated to the helper)
                explorer.DisplayStructure(folderRoot)

                ' 4. Final Test Message
                MessageBox.Show($"Structure built successfully! Total Size: {totalSize} Bytes", "Composite Test Result", MessageBoxButtons.OK, MessageBoxIcon.Information)

            End If
        End Using
    End Sub


    Private Sub LstFolderExplorer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LstFolderExplorer.SelectedIndexChanged

    End Sub
    ' --- Inside Form1.vb (Public Class Form1) ---

    Public Sub SetVisualizationSize(width As Integer, height As Integer)
        ' This method updates the virtual size of the panel to enable scrolling.

        If VisulizationPanel IsNot Nothing Then
            ' CRITICAL: This line forces the panel to recalculate scrollbars 
            ' based on the total drawn height.
            VisulizationPanel.AutoScrollMinSize = New Size(width, height)
        End If
    End Sub
End Class
