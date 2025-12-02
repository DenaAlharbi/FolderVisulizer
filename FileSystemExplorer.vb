Imports System.IO
Imports System.Windows.Forms
Imports System.Collections.Generic

Public Class FileSystemExplorer

    ' CRITICAL: The Explorer needs a reference to the ListBox to display the hierarchy.
    Private ReadOnly LstDisplay As ListBox

    Public Sub New(targetListBox As ListBox)
        LstDisplay = targetListBox
    End Sub

    ' --- 1. BUILD COMPOSITE AND TRAVERSE ---

    ''' <summary>
    ''' Recursively traverses the file system and builds the Composite structure.
    ''' </summary>
    Public Function BuildCompositeAndTraverse(path As String) As Folder
        Dim currentDir As New DirectoryInfo(path)
        Dim currentFolder As New Folder(currentDir.Name)

        Try
            ' 1. Process Files
            For Each fileInfo As FileInfo In currentDir.GetFiles()
                Dim fileExtension As String = If(fileInfo.Extension.Length > 0, fileInfo.Extension.Substring(1), "")
                Dim newFile As New File(fileInfo.Name, fileInfo.Length, fileExtension)
                currentFolder.Add(newFile)
            Next

            ' 2. Process Subfolders (Recursion)
            For Each subDirInfo As DirectoryInfo In currentDir.GetDirectories()
                Dim subFolder As Folder = BuildCompositeAndTraverse(subDirInfo.FullName)
                currentFolder.Add(subFolder)
            Next

        Catch ex As UnauthorizedAccessException
            ' Handle permission errors
            MessageBox.Show($"Access denied to: {path}", "Permission Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return currentFolder
    End Function

    ' --- 2. DISPLAY HIERARCHY ---

    ''' <summary>
    ''' Clears the ListBox and recursively displays the File/Folder hierarchy with indentation.
    ''' </summary>
    Public Sub DisplayStructure(rootComponent As IFileSystemComponent)
        LstDisplay.Items.Clear()
        DisplayHierarchy(rootComponent, 0)
    End Sub

    ' Recursive helper function for indentation display
    Private Sub DisplayHierarchy(component As IFileSystemComponent, depth As Integer)
        Dim indent As String = New String(" "c, depth * 4) ' 4 spaces per level

        Dim prefix As String = ""
        If TypeOf component Is Folder Then
            prefix = "📁 "
            ' Display Folder name and its calculated size
            LstDisplay.Items.Add($"{indent}{prefix}{component.Name} ({component.Size} B)")

            ' Recursively call for children
            For Each child In component.Children
                DisplayHierarchy(child, depth + 1)
            Next

        ElseIf TypeOf component Is File Then
            prefix = "📄 "
            ' Display File name and its size
            LstDisplay.Items.Add($"{indent}{prefix}{component.Name} ({component.Size} B)")
        End If
    End Sub
End Class