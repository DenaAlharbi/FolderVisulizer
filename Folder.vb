Imports System.Collections.Generic

Public Class Folder
    Implements IFileSystemComponent

    ' --- Private Fields ---
    Private _name As String
    Private _calculatedSize As Long = 0
    Private _children As New List(Of IFileSystemComponent)

    ' CRITICAL: Static reference back to the main form (Form1)
    Public Shared AppForm As Form1

    Public Sub New(name As String)
        _name = name
    End Sub

    ' --- Composite Management Method ---
    Public Sub Add(component As IFileSystemComponent)
        _children.Add(component)
    End Sub

    ' --- IFileSystemComponent Implementation ---

    ' 1. Name Property
    Public ReadOnly Property Name As String Implements IFileSystemComponent.Name
        Get
            Return _name
        End Get
    End Property

    ' 2. Extension Property (Empty for folders)
    Public ReadOnly Property Extension As String Implements IFileSystemComponent.Extension
        Get
            Return ""
        End Get
    End Property

    ' 3. Size Property
    Public ReadOnly Property Size As Long Implements IFileSystemComponent.Size
        Get
            Return _calculatedSize
        End Get
    End Property

    ' 4. CalculateSize Function (Recursive implementation)
    Public Function CalculateSize() As Long Implements IFileSystemComponent.CalculateSize
        _calculatedSize = 0
        For Each child In _children
            _calculatedSize += child.CalculateSize() ' Recursive call
        Next
        Return _calculatedSize
    End Function

    ' 5. Visualize Sub (Triggers the Strategy drawing in the GUI)

    Public Sub Visualize() Implements IFileSystemComponent.Visualize
        If AppForm IsNot Nothing AndAlso AppForm.VisulizationPanel IsNot Nothing Then
            ' The single-line call triggers the panel to redraw itself
            AppForm.VisulizationPanel.Invalidate()
        End If
    End Sub
    ' 6. Children Property (Uses IReadOnlyList, assuming your interface was fixed)
    Public ReadOnly Property Children As IReadOnlyList(Of IFileSystemComponent) Implements IFileSystemComponent.Children
        Get
            Return _children
        End Get
    End Property
End Class