Imports System.Drawing.Drawing2D

Public Class CustomPanel
    Inherits Panel

    Private _borderColor As Color = Color.FromArgb(140, 151, 66)
    Private _borderWidth As Integer = 1
    Private _cornerRadius As Integer = 10

    Public Sub New()
        MyBase.New()
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.ResizeRedraw, True)
        Me.BorderStyle = BorderStyle.None
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        ' Anti-alias for curves
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        ' Align shape so border is fully visible
        Dim inset As Single = _borderWidth / 2.0F
        Dim rect As New RectangleF(inset, inset, Me.Width - _borderWidth, Me.Height - _borderWidth)

        Using path As GraphicsPath = GetRoundedRectanglePath(rect, _cornerRadius)
            ' Fill background
            Using brush As New SolidBrush(Me.BackColor)
                e.Graphics.FillPath(brush, path)
            End Using

            ' Turn off smoothing for crisp 1px border lines
            e.Graphics.SmoothingMode = SmoothingMode.None
            Using pen As New Pen(_borderColor, _borderWidth)
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
    End Sub

    Private Function GetRoundedRectanglePath(rect As RectangleF, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim diameter As Single = radius * 2
        Dim arcRect As New RectangleF(rect.X, rect.Y, diameter, diameter)

        ' Top left
        path.AddArc(arcRect, 180, 90)
        ' Top right
        arcRect.X = rect.Right - diameter
        path.AddArc(arcRect, 270, 90)
        ' Bottom right
        arcRect.Y = rect.Bottom - diameter
        path.AddArc(arcRect, 0, 90)
        ' Bottom left
        arcRect.X = rect.Left
        path.AddArc(arcRect, 90, 90)

        path.CloseFigure()
        Return path
    End Function

    ' Border color property
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Me.Invalidate()
        End Set
    End Property

    ' Border width property
    Public Property BorderWidth As Integer
        Get
            Return _borderWidth
        End Get
        Set(value As Integer)
            _borderWidth = value
            Me.Invalidate()
        End Set
    End Property

    ' Corner radius property
    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = value
            Me.Invalidate()
        End Set
    End Property
End Class
