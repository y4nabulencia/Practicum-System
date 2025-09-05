<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ExportOptions
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        ComboBox1 = New ComboBox()
        ComboBox2 = New ComboBox()
        Label2 = New Label()
        DateTimePicker1 = New DateTimePicker()
        Label3 = New Label()
        Label4 = New Label()
        DateTimePicker2 = New DateTimePicker()
        LinkLabel1 = New LinkLabel()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(29, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(68, 19)
        Label1.TabIndex = 0
        Label1.Text = "Export in:"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"", "Year Format", "Month Format", "Custom Format"})
        ComboBox1.Location = New Point(99, 29)
        ComboBox1.Margin = New Padding(3, 4, 3, 4)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(140, 27)
        ComboBox1.TabIndex = 1
        ' 
        ' ComboBox2
        ' 
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"Month", "Year", "Custom"})
        ComboBox2.Location = New Point(379, 29)
        ComboBox2.Margin = New Padding(3, 4, 3, 4)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(140, 27)
        ComboBox2.TabIndex = 3
        ComboBox2.Visible = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(281, 33)
        Label2.Name = "Label2"
        Label2.Size = New Size(90, 19)
        Label2.TabIndex = 2
        Label2.Text = "Select a Year:"
        Label2.Visible = False
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(97, 107)
        DateTimePicker1.Margin = New Padding(3, 4, 3, 4)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(235, 26)
        DateTimePicker1.TabIndex = 4
        DateTimePicker1.Visible = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(29, 112)
        Label3.Name = "Label3"
        Label3.Size = New Size(46, 19)
        Label3.TabIndex = 5
        Label3.Text = "From:"
        Label3.Visible = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(29, 161)
        Label4.Name = "Label4"
        Label4.Size = New Size(27, 19)
        Label4.TabIndex = 7
        Label4.Text = "To:"
        Label4.Visible = False
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Location = New Point(97, 156)
        DateTimePicker2.Margin = New Padding(3, 4, 3, 4)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(235, 26)
        DateTimePicker2.TabIndex = 6
        DateTimePicker2.Visible = False
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.LinkBehavior = LinkBehavior.HoverUnderline
        LinkLabel1.Location = New Point(397, 161)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(97, 19)
        LinkLabel1.TabIndex = 8
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Export Record"
        LinkLabel1.Visible = False
        ' 
        ' ExportOptions
        ' 
        AutoScaleDimensions = New SizeF(8F, 19F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(555, 209)
        Controls.Add(LinkLabel1)
        Controls.Add(Label4)
        Controls.Add(DateTimePicker2)
        Controls.Add(Label3)
        Controls.Add(DateTimePicker1)
        Controls.Add(ComboBox2)
        Controls.Add(Label2)
        Controls.Add(ComboBox1)
        Controls.Add(Label1)
        Font = New Font("Aptos Display", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "ExportOptions"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Export Option"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents LinkLabel1 As LinkLabel
End Class
