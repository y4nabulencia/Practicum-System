Public Class LineSeparator
    Inherits Control

    Public Enum LineOrientation
        Horizontal
        Vertical
    End Enum

    Private _orientation As LineOrientation = LineOrientation.Horizontal
    Public Property Orientation As LineOrientation
        Get
            Return _orientation
        End Get
        Set(value As LineOrientation)
            _orientation = value
            Invalidate()
        End Set
    End Property

    Private _lineColor As Color = Color.Gray
    Public Property LineColor As Color
        Get
            Return _lineColor
        End Get
        Set(value As Color)
            _lineColor = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        Me.SetStyle(ControlStyles.SupportsTransparentBackColor Or ControlStyles.UserPaint, True)
        Me.BackColor = Color.Transparent
        Me.Height = 2
        Me.Width = 100
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using pen As New Pen(_lineColor, 1)
            If _orientation = LineOrientation.Horizontal Then
                Dim y As Integer = Me.Height \ 2
                e.Graphics.DrawLine(pen, 0, y, Me.Width, y)
            Else
                Dim x As Integer = Me.Width \ 2
                e.Graphics.DrawLine(pen, x, 0, x, Me.Height)
            End If
        End Using
    End Sub
End Class
