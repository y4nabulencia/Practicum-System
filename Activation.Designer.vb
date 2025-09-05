<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Activation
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
        TextBox1 = New TextBox()
        Label3 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        BorderlessButton1 = New BorderlessButton()
        SuspendLayout()
        ' 
        ' TextBox1
        ' 
        TextBox1.CharacterCasing = CharacterCasing.Upper
        TextBox1.Font = New Font("Aptos Display", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(12, 190)
        TextBox1.MaxLength = 20
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(362, 26)
        TextBox1.TabIndex = 0
        TextBox1.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Aptos SemiBold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(12, 61)
        Label3.Name = "Label3"
        Label3.Size = New Size(362, 34)
        Label3.TabIndex = 10
        Label3.Text = "Timetable License Activation"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Aptos Display", 10F)
        Label1.Location = New Point(12, 157)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 18)
        Label1.TabIndex = 2
        Label1.Text = "Place your license key:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Aptos Black", 25F, FontStyle.Bold)
        Label2.Location = New Point(12, 18)
        Label2.Name = "Label2"
        Label2.Size = New Size(131, 43)
        Label2.TabIndex = 11
        Label2.Text = "FMESD"
        ' 
        ' BorderlessButton1
        ' 
        BorderlessButton1.BackColor = Color.FromArgb(CByte(37), CByte(100), CByte(202))
        BorderlessButton1.BorderColor = Color.Transparent
        BorderlessButton1.BorderThickness = 1
        BorderlessButton1.FlatAppearance.BorderSize = 0
        BorderlessButton1.FlatStyle = FlatStyle.Flat
        BorderlessButton1.Font = New Font("Aptos Display", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BorderlessButton1.ForeColor = Color.White
        BorderlessButton1.Location = New Point(380, 189)
        BorderlessButton1.Name = "BorderlessButton1"
        BorderlessButton1.Size = New Size(101, 24)
        BorderlessButton1.TabIndex = 12
        BorderlessButton1.Text = "Activate"
        BorderlessButton1.UseVisualStyleBackColor = False
        ' 
        ' Activation
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(37), CByte(100), CByte(202))
        ClientSize = New Size(493, 225)
        Controls.Add(BorderlessButton1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Label3)
        Controls.Add(TextBox1)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "Activation"
        StartPosition = FormStartPosition.CenterParent
        Text = "FMESD License"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BorderlessButton1 As BorderlessButton
End Class
