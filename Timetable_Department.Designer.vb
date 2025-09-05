<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Timetable_Department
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
        BorderlessButton1 = New BorderlessButton()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        ComboBox1 = New ComboBox()
        SuspendLayout()
        ' 
        ' BorderlessButton1
        ' 
        BorderlessButton1.BackColor = Color.FromArgb(CByte(37), CByte(100), CByte(202))
        BorderlessButton1.BorderColor = Color.Transparent
        BorderlessButton1.BorderThickness = 1
        BorderlessButton1.FlatAppearance.BorderSize = 0
        BorderlessButton1.FlatStyle = FlatStyle.Flat
        BorderlessButton1.ForeColor = Color.White
        BorderlessButton1.Location = New Point(393, 190)
        BorderlessButton1.Name = "BorderlessButton1"
        BorderlessButton1.Size = New Size(101, 24)
        BorderlessButton1.TabIndex = 17
        BorderlessButton1.Text = "Confirm"
        BorderlessButton1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(25, 158)
        Label1.Name = "Label1"
        Label1.Size = New Size(237, 15)
        Label1.TabIndex = 14
        Label1.Text = "Select and Assign Department for this copy:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Aptos Black", 25F, FontStyle.Bold)
        Label2.Location = New Point(25, 31)
        Label2.Name = "Label2"
        Label2.Size = New Size(327, 43)
        Label2.TabIndex = 16
        Label2.Text = "TIMETABLE SYSTEM"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(37, 75)
        Label3.Name = "Label3"
        Label3.Size = New Size(63, 15)
        Label3.TabIndex = 18
        Label3.Text = "Version 1.3"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Aptos Display", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"", "FMESD", "Property", "MIS", "Admin", "OR", "NICU", "Medical Records", "Nurse Station"})
        ComboBox1.Location = New Point(25, 189)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(362, 27)
        ComboBox1.TabIndex = 19
        ' 
        ' Timetable_Department
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(37), CByte(100), CByte(202))
        ClientSize = New Size(513, 241)
        Controls.Add(ComboBox1)
        Controls.Add(Label3)
        Controls.Add(BorderlessButton1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "Timetable_Department"
        StartPosition = FormStartPosition.CenterParent
        Text = "Timetable System - Department Selection"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BorderlessButton1 As BorderlessButton
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ComboBox1 As ComboBox
End Class
