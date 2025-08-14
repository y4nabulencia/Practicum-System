<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class JobForm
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
        lblFillStatus = New Label()
        Button2 = New Button()
        Button1 = New Button()
        GroupBox1 = New GroupBox()
        colorPicker = New Panel()
        Label7 = New Label()
        txtDescription = New RichTextBox()
        txtTitle = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label3 = New Label()
        DateTimePicker2 = New DateTimePicker()
        Label2 = New Label()
        DateTimePicker1 = New DateTimePicker()
        Label1 = New Label()
        ColorDialog1 = New ColorDialog()
        LineSeparator1 = New LineSeparator()
        LineSeparator2 = New LineSeparator()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblFillStatus
        ' 
        lblFillStatus.AutoSize = True
        lblFillStatus.Location = New Point(12, 592)
        lblFillStatus.Name = "lblFillStatus"
        lblFillStatus.Size = New Size(16, 15)
        lblFillStatus.TabIndex = 21
        lblFillStatus.Text = "..."
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(19, 637)
        Button2.Name = "Button2"
        Button2.Size = New Size(142, 33)
        Button2.TabIndex = 20
        Button2.Text = "Clear"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(267, 637)
        Button1.Name = "Button1"
        Button1.Size = New Size(142, 33)
        Button1.TabIndex = 19
        Button1.Text = "Submit"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(LineSeparator2)
        GroupBox1.Controls.Add(LineSeparator1)
        GroupBox1.Controls.Add(colorPicker)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(txtDescription)
        GroupBox1.Controls.Add(txtTitle)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(DateTimePicker2)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(DateTimePicker1)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(390, 577)
        GroupBox1.TabIndex = 18
        GroupBox1.TabStop = False
        GroupBox1.Text = "Fill Form"
        ' 
        ' colorPicker
        ' 
        colorPicker.BorderStyle = BorderStyle.FixedSingle
        colorPicker.Location = New Point(127, 263)
        colorPicker.Name = "colorPicker"
        colorPicker.Size = New Size(31, 26)
        colorPicker.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(22, 269)
        Label7.Name = "Label7"
        Label7.Size = New Size(99, 15)
        Label7.TabIndex = 13
        Label7.Text = "Set custom color:"
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(22, 339)
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(352, 217)
        txtDescription.TabIndex = 12
        txtDescription.Text = ""
        ' 
        ' txtTitle
        ' 
        txtTitle.Location = New Point(101, 220)
        txtTitle.Name = "txtTitle"
        txtTitle.Size = New Size(230, 23)
        txtTitle.TabIndex = 11
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(22, 312)
        Label4.Name = "Label4"
        Label4.Size = New Size(110, 15)
        Label4.TabIndex = 9
        Label4.Text = "Project Description:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(22, 223)
        Label5.Name = "Label5"
        Label5.Size = New Size(73, 15)
        Label5.TabIndex = 8
        Label5.Text = "Project Title:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(22, 181)
        Label6.Name = "Label6"
        Label6.Size = New Size(71, 15)
        Label6.TabIndex = 6
        Label6.Text = "Description"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(37, 131)
        Label3.Name = "Label3"
        Label3.Size = New Size(23, 15)
        Label3.TabIndex = 5
        Label3.Text = "To:"
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Location = New Point(66, 125)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(200, 23)
        DateTimePicker2.TabIndex = 4
        DateTimePicker2.Value = New Date(2025, 8, 1, 10, 14, 55, 0)
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(22, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(38, 15)
        Label2.TabIndex = 3
        Label2.Text = "From:"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(66, 84)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(200, 23)
        DateTimePicker1.TabIndex = 2
        DateTimePicker1.Value = New Date(2025, 8, 1, 10, 14, 48, 0)
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(22, 44)
        Label1.Name = "Label1"
        Label1.Size = New Size(110, 15)
        Label1.TabIndex = 0
        Label1.Text = "Select Date Range"
        ' 
        ' LineSeparator1
        ' 
        LineSeparator1.BackColor = Color.Transparent
        LineSeparator1.LineColor = Color.Gray
        LineSeparator1.Location = New Point(151, 47)
        LineSeparator1.Name = "LineSeparator1"
        LineSeparator1.Orientation = LineSeparator.LineOrientation.Horizontal
        LineSeparator1.Size = New Size(223, 10)
        LineSeparator1.TabIndex = 15
        LineSeparator1.Text = "LineSeparator1"
        ' 
        ' LineSeparator2
        ' 
        LineSeparator2.BackColor = Color.Transparent
        LineSeparator2.LineColor = Color.Gray
        LineSeparator2.Location = New Point(117, 184)
        LineSeparator2.Name = "LineSeparator2"
        LineSeparator2.Orientation = LineSeparator.LineOrientation.Horizontal
        LineSeparator2.Size = New Size(257, 10)
        LineSeparator2.TabIndex = 16
        LineSeparator2.Text = "LineSeparator2"
        ' 
        ' JobForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(418, 687)
        Controls.Add(lblFillStatus)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "JobForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "JobForm"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblFillStatus As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtDescription As RichTextBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents colorPicker As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents LineSeparator1 As LineSeparator
    Friend WithEvents LineSeparator2 As LineSeparator
End Class
