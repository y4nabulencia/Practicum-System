<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ManageJobs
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ManageJobs))
        Panel1 = New Panel()
        Label2 = New Label()
        Label1 = New Label()
        Panel2 = New Panel()
        cmbBoxFlag = New ComboBox()
        LinkLabel4 = New LinkLabel()
        LinkLabel3 = New LinkLabel()
        LinkLabel2 = New LinkLabel()
        LinkLabel1 = New LinkLabel()
        dtp2 = New DateTimePicker()
        dtp1 = New DateTimePicker()
        txtName = New TextBox()
        LineSeparator5 = New LineSeparator()
        lblNameTo = New CheckBox()
        LineSeparator4 = New LineSeparator()
        lblStartTo = New CheckBox()
        LineSeparator3 = New LineSeparator()
        lblEndTo = New CheckBox()
        LineSeparator2 = New LineSeparator()
        lblFlagTo = New CheckBox()
        RichTextBox1 = New RichTextBox()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        LineSeparator1 = New LineSeparator()
        ComboBox1 = New ComboBox()
        Label3 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(795, 61)
        Panel1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Enabled = False
        Label2.Location = New Point(87, 12)
        Label2.Name = "Label2"
        Label2.Size = New Size(682, 30)
        Label2.TabIndex = 1
        Label2.Text = resources.GetString("Label2.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(14, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(67, 15)
        Label1.TabIndex = 0
        Label1.Text = "Instruction:"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(cmbBoxFlag)
        Panel2.Controls.Add(LinkLabel4)
        Panel2.Controls.Add(LinkLabel3)
        Panel2.Controls.Add(LinkLabel2)
        Panel2.Controls.Add(LinkLabel1)
        Panel2.Controls.Add(dtp2)
        Panel2.Controls.Add(dtp1)
        Panel2.Controls.Add(txtName)
        Panel2.Controls.Add(LineSeparator5)
        Panel2.Controls.Add(lblNameTo)
        Panel2.Controls.Add(LineSeparator4)
        Panel2.Controls.Add(lblStartTo)
        Panel2.Controls.Add(LineSeparator3)
        Panel2.Controls.Add(lblEndTo)
        Panel2.Controls.Add(LineSeparator2)
        Panel2.Controls.Add(lblFlagTo)
        Panel2.Controls.Add(RichTextBox1)
        Panel2.Controls.Add(Label12)
        Panel2.Controls.Add(Label11)
        Panel2.Controls.Add(Label10)
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(Label8)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(LineSeparator1)
        Panel2.Controls.Add(ComboBox1)
        Panel2.Controls.Add(Label3)
        Panel2.Location = New Point(12, 79)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(795, 422)
        Panel2.TabIndex = 1
        ' 
        ' cmbBoxFlag
        ' 
        cmbBoxFlag.DropDownStyle = ComboBoxStyle.DropDownList
        cmbBoxFlag.Enabled = False
        cmbBoxFlag.FormattingEnabled = True
        cmbBoxFlag.Items.AddRange(New Object() {"", "Upcoming", "Ongoing", "Completed"})
        cmbBoxFlag.Location = New Point(466, 220)
        cmbBoxFlag.Name = "cmbBoxFlag"
        cmbBoxFlag.Size = New Size(238, 23)
        cmbBoxFlag.TabIndex = 31
        ' 
        ' LinkLabel4
        ' 
        LinkLabel4.AutoSize = True
        LinkLabel4.Enabled = False
        LinkLabel4.Location = New Point(725, 223)
        LinkLabel4.Name = "LinkLabel4"
        LinkLabel4.Size = New Size(31, 15)
        LinkLabel4.TabIndex = 30
        LinkLabel4.TabStop = True
        LinkLabel4.Text = "Save"
        ' 
        ' LinkLabel3
        ' 
        LinkLabel3.AutoSize = True
        LinkLabel3.Enabled = False
        LinkLabel3.Location = New Point(725, 184)
        LinkLabel3.Name = "LinkLabel3"
        LinkLabel3.Size = New Size(31, 15)
        LinkLabel3.TabIndex = 29
        LinkLabel3.TabStop = True
        LinkLabel3.Text = "Save"
        ' 
        ' LinkLabel2
        ' 
        LinkLabel2.AutoSize = True
        LinkLabel2.Enabled = False
        LinkLabel2.Location = New Point(725, 145)
        LinkLabel2.Name = "LinkLabel2"
        LinkLabel2.Size = New Size(31, 15)
        LinkLabel2.TabIndex = 28
        LinkLabel2.TabStop = True
        LinkLabel2.Text = "Save"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.Enabled = False
        LinkLabel1.Location = New Point(725, 109)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(31, 15)
        LinkLabel1.TabIndex = 27
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Save"
        ' 
        ' dtp2
        ' 
        dtp2.Enabled = False
        dtp2.Location = New Point(466, 182)
        dtp2.Name = "dtp2"
        dtp2.Size = New Size(238, 23)
        dtp2.TabIndex = 26
        ' 
        ' dtp1
        ' 
        dtp1.Enabled = False
        dtp1.Location = New Point(466, 144)
        dtp1.Name = "dtp1"
        dtp1.Size = New Size(238, 23)
        dtp1.TabIndex = 25
        ' 
        ' txtName
        ' 
        txtName.Enabled = False
        txtName.Location = New Point(466, 104)
        txtName.Name = "txtName"
        txtName.Size = New Size(238, 23)
        txtName.TabIndex = 24
        ' 
        ' LineSeparator5
        ' 
        LineSeparator5.BackColor = Color.Transparent
        LineSeparator5.LineColor = Color.Gray
        LineSeparator5.Location = New Point(347, 107)
        LineSeparator5.Name = "LineSeparator5"
        LineSeparator5.Orientation = LineSeparator.LineOrientation.Vertical
        LineSeparator5.Size = New Size(10, 17)
        LineSeparator5.TabIndex = 23
        LineSeparator5.Text = "LineSeparator5"
        ' 
        ' lblNameTo
        ' 
        lblNameTo.AutoSize = True
        lblNameTo.Location = New Point(366, 108)
        lblNameTo.Name = "lblNameTo"
        lblNameTo.Size = New Size(93, 19)
        lblNameTo.TabIndex = 22
        lblNameTo.Text = "Edit name to"
        lblNameTo.UseVisualStyleBackColor = True
        ' 
        ' LineSeparator4
        ' 
        LineSeparator4.BackColor = Color.Transparent
        LineSeparator4.LineColor = Color.Gray
        LineSeparator4.Location = New Point(347, 144)
        LineSeparator4.Name = "LineSeparator4"
        LineSeparator4.Orientation = LineSeparator.LineOrientation.Vertical
        LineSeparator4.Size = New Size(10, 17)
        LineSeparator4.TabIndex = 20
        LineSeparator4.Text = "LineSeparator4"
        ' 
        ' lblStartTo
        ' 
        lblStartTo.AutoSize = True
        lblStartTo.Location = New Point(366, 145)
        lblStartTo.Name = "lblStartTo"
        lblStartTo.Size = New Size(86, 19)
        lblStartTo.TabIndex = 19
        lblStartTo.Text = "Edit start to"
        lblStartTo.UseVisualStyleBackColor = True
        ' 
        ' LineSeparator3
        ' 
        LineSeparator3.BackColor = Color.Transparent
        LineSeparator3.LineColor = Color.Gray
        LineSeparator3.Location = New Point(347, 182)
        LineSeparator3.Name = "LineSeparator3"
        LineSeparator3.Orientation = LineSeparator.LineOrientation.Vertical
        LineSeparator3.Size = New Size(10, 17)
        LineSeparator3.TabIndex = 17
        LineSeparator3.Text = "LineSeparator3"
        ' 
        ' lblEndTo
        ' 
        lblEndTo.AutoSize = True
        lblEndTo.Location = New Point(366, 183)
        lblEndTo.Name = "lblEndTo"
        lblEndTo.Size = New Size(83, 19)
        lblEndTo.TabIndex = 16
        lblEndTo.Text = "Edit end to"
        lblEndTo.UseVisualStyleBackColor = True
        ' 
        ' LineSeparator2
        ' 
        LineSeparator2.BackColor = Color.Transparent
        LineSeparator2.LineColor = Color.Gray
        LineSeparator2.Location = New Point(347, 221)
        LineSeparator2.Name = "LineSeparator2"
        LineSeparator2.Orientation = LineSeparator.LineOrientation.Vertical
        LineSeparator2.Size = New Size(10, 17)
        LineSeparator2.TabIndex = 14
        LineSeparator2.Text = "LineSeparator2"
        ' 
        ' lblFlagTo
        ' 
        lblFlagTo.AutoSize = True
        lblFlagTo.Location = New Point(366, 222)
        lblFlagTo.Name = "lblFlagTo"
        lblFlagTo.Size = New Size(83, 19)
        lblFlagTo.TabIndex = 13
        lblFlagTo.Text = "Edit flag to"
        lblFlagTo.UseVisualStyleBackColor = True
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Location = New Point(191, 259)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.ReadOnly = True
        RichTextBox1.Size = New Size(515, 144)
        RichTextBox1.TabIndex = 12
        RichTextBox1.Text = ""
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(191, 223)
        Label12.Name = "Label12"
        Label12.Size = New Size(47, 15)
        Label12.TabIndex = 11
        Label12.Text = "Label12"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(191, 184)
        Label11.Name = "Label11"
        Label11.Size = New Size(47, 15)
        Label11.TabIndex = 10
        Label11.Text = "Label11"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(191, 146)
        Label10.Name = "Label10"
        Label10.Size = New Size(47, 15)
        Label10.TabIndex = 9
        Label10.Text = "Label10"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(191, 109)
        Label9.Name = "Label9"
        Label9.Size = New Size(41, 15)
        Label9.TabIndex = 8
        Label9.Text = "Label9"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(14, 259)
        Label8.Name = "Label8"
        Label8.Size = New Size(70, 15)
        Label8.TabIndex = 7
        Label8.Text = "Description:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(14, 223)
        Label7.Name = "Label7"
        Label7.Size = New Size(42, 15)
        Label7.TabIndex = 6
        Label7.Text = "Status:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(14, 184)
        Label6.Name = "Label6"
        Label6.Size = New Size(57, 15)
        Label6.TabIndex = 5
        Label6.Text = "End Date:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(14, 146)
        Label5.Name = "Label5"
        Label5.Size = New Size(61, 15)
        Label5.TabIndex = 4
        Label5.Text = "Start Date:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(14, 109)
        Label4.Name = "Label4"
        Label4.Size = New Size(70, 15)
        Label4.TabIndex = 3
        Label4.Text = "Project/Job:"
        ' 
        ' LineSeparator1
        ' 
        LineSeparator1.BackColor = Color.Transparent
        LineSeparator1.LineColor = Color.Gray
        LineSeparator1.Location = New Point(26, 74)
        LineSeparator1.Name = "LineSeparator1"
        LineSeparator1.Orientation = LineSeparator.LineOrientation.Horizontal
        LineSeparator1.Size = New Size(730, 10)
        LineSeparator1.TabIndex = 2
        LineSeparator1.Text = "LineSeparator1"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(109, 31)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(597, 23)
        ComboBox1.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(14, 34)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 15)
        Label3.TabIndex = 0
        Label3.Text = "Select Project"
        ' 
        ' ManageJobs
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(819, 514)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "ManageJobs"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FMESD Time Table : Manage Projects"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents LineSeparator1 As LineSeparator
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents cmbFlag As ComboBox
    Friend WithEvents LineSeparator2 As LineSeparator
    Friend WithEvents lblFlagTo As CheckBox
    Friend WithEvents LineSeparator5 As LineSeparator
    Friend WithEvents lblNameTo As CheckBox
    Friend WithEvents LineSeparator4 As LineSeparator
    Friend WithEvents lblStartTo As CheckBox
    Friend WithEvents LineSeparator3 As LineSeparator
    Friend WithEvents lblEndTo As CheckBox
    Friend WithEvents dtp2 As DateTimePicker
    Friend WithEvents dtp1 As DateTimePicker
    Friend WithEvents txtName As TextBox
    Friend WithEvents LinkLabel4 As LinkLabel
    Friend WithEvents LinkLabel3 As LinkLabel
    Friend WithEvents LinkLabel2 As LinkLabel
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents cmbBoxFlag As ComboBox
End Class
