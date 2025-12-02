Imports System.Collections.Generic

Public Interface IFileSystemComponent

    ' Required Attributes
    ReadOnly Property Name As String
    ReadOnly Property Extension As String
    ReadOnly Property Size As Long

    ' Required Operations 
    Function CalculateSize() As Long ' Calculates the size recursively

    ' Required for Composite management (using IReadOnlyList for integrity)
    ReadOnly Property Children As IReadOnlyList(Of IFileSystemComponent)
    Sub Visualize() ' Triggers the visualization

End Interface