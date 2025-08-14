Public Class BorderlessButton
    Inherits Button

    Private _borderColor As Color = Color.Black
    Private _borderThickness As Integer = 2

    Public Property BorderColor As Color

        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    Public Property BorderThickness As Integer
        Get
            Return _borderThickness
        End Get
        Set(value As Integer)
            _borderThickness = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        BackColor = Color.FromArgb(37, 100, 201)
        ForeColor = Color.White
    End Sub

    Protected Overrides Sub OnPaint(pe As PaintEventArgs)
        pe.Graphics.Clear(BackColor)

        Using borderPen As New Pen(_borderColor, _borderThickness)
            Dim react As Rectangle = ClientRectangle
            react.Width -= 1
            react.Height -= 1
            pe.Graphics.DrawRectangle(borderPen, react)
        End Using

        TextRenderer.DrawText(pe.Graphics, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub
End Class