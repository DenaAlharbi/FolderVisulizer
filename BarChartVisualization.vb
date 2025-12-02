Imports System.Drawing
Imports System.Collections.Generic
Imports System.Linq ' Required for sorting (.OrderByDescending)

Public Class BarChartVisualization
    Implements IVisualizationStrategy

    Private Const BAR_HEIGHT As Integer = 30
    Private Const PADDING As Integer = 10
    Private Const BYTES_PER_MEGABYTE As Long = 1048576

    Public Sub Draw(g As Graphics, rootComponent As IFileSystemComponent, panelSize As Size) Implements IVisualizationStrategy.Draw

        ' 1. Calculate the maximum size for scaling
        Dim maxBarWidth As Integer = panelSize.Width - 2 * PADDING
        Dim maxTotalSize As Long = rootComponent.Size

        If maxTotalSize = 0 Then
            g.DrawString("Folder is empty.", New Font("Segoe UI", 12), Brushes.Black, PADDING, PADDING)
            ' Ensure scroll size is minimal if empty
            If Folder.AppForm IsNot Nothing Then
                Folder.AppForm.SetVisualizationSize(panelSize.Width, PADDING + 30)
            End If
            Return
        End If

        ' 2. Recursively gather all descendant components
        Dim allComponents As New List(Of IFileSystemComponent)
        GetAllDescendants(rootComponent, allComponents)

        ' Filter list to include only files (Leaf nodes), excluding the root itself.
        Dim componentsToDraw = allComponents.Where(Function(c) TypeOf c Is File).ToList()

        ' Sort the list by size descending
        Dim sortedComponents = componentsToDraw.OrderByDescending(Function(c) c.Size).ToList()

        ' 3. Draw each bar
        Dim currentY As Integer = PADDING
        Using font As New Font("Segoe UI", 9)
            For Each component In sortedComponents

                ' Calculate size in MEGABYTES (MB) and format to two decimal places
                Dim sizeMB As Double = component.Size / BYTES_PER_MEGABYTE

                ' Calculate bar width scaled to the total size
                Dim barWidth As Integer = CInt((component.Size / maxTotalSize) * maxBarWidth)

                ' Define bar color (OrangeRed for Files)
                Dim barColor As Color = Color.OrangeRed

                ' Draw the Bar
                Using brush As New SolidBrush(barColor)
                    g.FillRectangle(brush, PADDING, currentY, barWidth, BAR_HEIGHT)
                End Using

                ' Draw the Label (Size and Name)
                Dim formattedSize As String = sizeMB.ToString("N2")

                Dim labelText As String = $"({formattedSize} MB) {component.Name}.{component.Extension}"

                g.DrawString(labelText, font, Brushes.Black, PADDING + BAR_HEIGHT, currentY + BAR_HEIGHT / 4)

                currentY += BAR_HEIGHT + PADDING
            Next
        End Using

        ' 4. FIX FOR SCROLLBARS: Tell the main form the total height required.
        If Folder.AppForm IsNot Nothing Then
            Folder.AppForm.SetVisualizationSize(maxBarWidth + 2 * PADDING, currentY)
        End If

    End Sub

    ''' <summary>
    ''' Recursively traverses the Composite structure and collects all descendants (including the root).
    ''' </summary>
    Private Sub GetAllDescendants(component As IFileSystemComponent, list As List(Of IFileSystemComponent))
        list.Add(component)

        ' Only Folders (Composites) have children to traverse
        If TypeOf component Is Folder Then
            For Each child In component.Children
                GetAllDescendants(child, list)
            Next
        End If
    End Sub
End Class