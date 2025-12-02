Imports System.Drawing
Imports System.Collections.Generic

Public Interface IVisualizationStrategy

    ''' <summary>
    ''' Defines the method used to draw the visualization onto the panel.
    ''' </summary>
    ''' <param name="g">The Graphics object for drawing.</param>
    ''' <param name="rootComponent">The root of the Composite data structure.</param>
    ''' <param name="panelSize">The available client size of the visualization panel.</param>
    Sub Draw(g As Graphics, rootComponent As IFileSystemComponent, panelSize As Size)

End Interface