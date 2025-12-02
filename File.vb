Imports System.Collections.Generic

Public Class File
    Implements IFileSystemComponent

    Private _name As String
    Private _extension As String
    Private _size As Long

    Public Sub New(name As String, size As Long, extension As String)
        _name = name
        _size = size
        _extension = extension
    End Sub

    ' Implementation of IFileSystemComponent
    ' --- Use this safe multi-line syntax for properties ---

    Public ReadOnly Property Name As String Implements IFileSystemComponent.Name
        Get
            Return _name
        End Get
    End Property

    Public ReadOnly Property Extension As String Implements IFileSystemComponent.Extension
        Get
            Return _extension
        End Get
    End Property

    Public ReadOnly Property Size As Long Implements IFileSystemComponent.Size
        Get
            Return _size
        End Get
    End Property

    ' Leaf implementation: size is simply its own size.
    Public Function CalculateSize() As Long Implements IFileSystemComponent.CalculateSize
        Return _size
    End Function

    Public Sub Visualize() Implements IFileSystemComponent.Visualize
        ' No operation required here.
    End Sub
    ' Leaf nodes return an empty list for children.
    Public ReadOnly Property Children As IReadOnlyList(Of IFileSystemComponent) Implements IFileSystemComponent.Children
        Get
            Return New List(Of IFileSystemComponent)
        End Get
    End Property
End Class