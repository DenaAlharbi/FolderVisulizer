Imports System.Drawing
Imports System.Windows.Forms
Imports System.Collections.Generic

Public Class TreeVisualization
    Implements IVisualizationStrategy

    Private Const INDENT_WIDTH As Integer = 100
    Private Const NODE_WIDTH As Integer = 80
    Private Const NODE_HEIGHT As Integer = 25
    Private Const PADDING_X As Integer = 40
    Private Const PADDING_Y As Integer = 40
    Private Const MIN_SUBTREE_HEIGHT As Integer = 60    ' ensures spacing between siblings

    ' --- FIX: nextAvailableY is not used anymore, so we don't need it as a field.

    Public Sub Draw(g As Graphics, rootComponent As IFileSystemComponent, panelSize As Size) Implements IVisualizationStrategy.Draw

        ' 1. FIRST PASS: Measure the total height required by the entire tree structure.
        Dim totalDrawingHeight As Integer = MeasureHeight(rootComponent)

        Using font As New Font("Segoe UI", 10)
            Using linePen As New Pen(Color.Gray, 1)

                ' 2. SECOND PASS: Start drawing at top padding
                DrawNode(g, rootComponent, 0, PADDING_Y, font, linePen)

            End Using
        End Using

        ' *** FIX FOR SCROLLBARS ***
        ' The total height is now known from the MeasureHeight pass.
        If Folder.AppForm IsNot Nothing Then
            ' requiredWidth remains panelSize.Width as a safe default for horizontal scrolling.
            Dim requiredWidth As Integer = panelSize.Width

            ' The height is the measured total height.
            Folder.AppForm.SetVisualizationSize(requiredWidth, totalDrawingHeight + PADDING_Y * 2)
        End If

    End Sub

    ' --- First pass: measure subtree height ---
    Private Function MeasureHeight(component As IFileSystemComponent) As Integer
        If component.Children.Count = 0 Then
            ' Leaf node height (node + spacing)
            Return NODE_HEIGHT + PADDING_Y
        End If

        Dim totalHeight As Integer = 0
        For Each child In component.Children
            totalHeight += MeasureHeight(child)
        Next

        ' Enforce minimum spacing so siblings don’t overlap
        Return Math.Max(totalHeight, MIN_SUBTREE_HEIGHT)
    End Function

    ' --- Second pass: draw nodes centered above children ---
    Private Function DrawNode(g As Graphics, component As IFileSystemComponent,
                              depth As Integer, yTop As Integer,
                              font As Font, linePen As Pen) As Point

        Dim subtreeHeight As Integer = MeasureHeight(component)
        ' Calculate Y position: start of subtree + half of subtree height - half of node height (for centering)
        Dim nodeX As Integer = PADDING_X + depth * INDENT_WIDTH
        Dim nodeY As Integer = yTop + subtreeHeight \ 2 - NODE_HEIGHT \ 2

        Dim nodeRect As New Rectangle(nodeX, nodeY, NODE_WIDTH, NODE_HEIGHT)

        ' Draw node box
        Dim nodeColor As Color = If(TypeOf component Is Folder, Color.LightGray, Color.LightBlue)
        Using nodeBrush As New SolidBrush(nodeColor)
            g.FillRectangle(nodeBrush, nodeRect)
        End Using
        g.DrawRectangle(Pens.Gray, nodeRect)

        ' Draw text (avoid duplicate extensions)
        Dim nameText As String = component.Name
        If TypeOf component Is File AndAlso Not component.Name.EndsWith($".{component.Extension}") Then
            nameText &= $".{component.Extension}"
        End If

        Using textBrush As New SolidBrush(Color.Black)
            Dim format As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString(nameText, font, textBrush, nodeRect, format)
        End Using

        ' Draw children
        Dim childY As Integer = yTop
        Dim nodeCenterY As Integer = nodeRect.Top + NODE_HEIGHT \ 2
        Dim verticalChannelX As Integer = nodeRect.Right + 10


        For Each child In component.Children
            Dim childHeight As Integer = MeasureHeight(child)

            ' Draw child and get its center point
            Dim childCenter As Point = DrawNode(g, child, depth + 1, childY, font, linePen)

            ' Connect parent to child
            ' 1. Horizontal line from parent node (right side) to vertical channel
            g.DrawLine(linePen, nodeRect.Right, nodeCenterY, verticalChannelX, nodeCenterY)

            ' 2. Vertical line from parent's horizontal line down to child's horizontal line
            g.DrawLine(linePen, verticalChannelX, nodeCenterY, verticalChannelX, childCenter.Y)

            ' 3. Horizontal line from vertical channel to child node (left side)
            g.DrawLine(linePen, verticalChannelX, childCenter.Y, childCenter.X, childCenter.Y)

            childY += childHeight
        Next

        ' Return the center point (Left edge, vertical center) of the current node
        Return New Point(nodeRect.Left, nodeCenterY)
    End Function

End Class