<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        Label3 = New Label()
        headerTitle = New Label()
        BorderlessButton1 = New BorderlessButton()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Label2 = New Label()
        TextBox2 = New TextBox()
        LinkLabel1 = New LinkLabel()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = Color.White
        Label3.Location = New Point(35, 84)
        Label3.Name = "Label3"
        Label3.Size = New Size(63, 15)
        Label3.TabIndex = 20
        Label3.Text = "Version 1.5"
        ' 
        ' headerTitle
        ' 
        headerTitle.AutoSize = True
        headerTitle.Font = New Font("Aptos Black", 25F, FontStyle.Bold)
        headerTitle.ForeColor = Color.White
        headerTitle.Location = New Point(25, 40)
        headerTitle.Name = "headerTitle"
        headerTitle.Size = New Size(327, 43)
        headerTitle.TabIndex = 19
        headerTitle.Text = "TIMETABLE SYSTEM"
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
        BorderlessButton1.Location = New Point(420, 329)
        BorderlessButton1.Name = "BorderlessButton1"
        BorderlessButton1.Size = New Size(114, 39)
        BorderlessButton1.TabIndex = 23
        BorderlessButton1.Text = "SIGN IN"
        BorderlessButton1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Aptos Display", 10F)
        Label1.Location = New Point(33, 144)
        Label1.Name = "Label1"
        Label1.Size = New Size(69, 18)
        Label1.TabIndex = 22
        Label1.Text = "Username:"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Aptos Display", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(33, 177)
        TextBox1.MaxLength = 20
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(362, 26)
        TextBox1.TabIndex = 21
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Aptos Display", 10F)
        Label2.Location = New Point(33, 219)
        Label2.Name = "Label2"
        Label2.Size = New Size(66, 18)
        Label2.TabIndex = 25
        Label2.Text = "Password:"
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Aptos Display", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox2.Location = New Point(33, 252)
        TextBox2.MaxLength = 20
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(362, 26)
        TextBox2.TabIndex = 24
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.LinkBehavior = LinkBehavior.NeverUnderline
        LinkLabel1.LinkColor = Color.White
        LinkLabel1.Location = New Point(12, 356)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(66, 15)
        LinkLabel1.TabIndex = 26
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Need help?"
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(37), CByte(100), CByte(202))
        ClientSize = New Size(546, 380)
        Controls.Add(LinkLabel1)
        Controls.Add(Label2)
        Controls.Add(TextBox2)
        Controls.Add(BorderlessButton1)
        Controls.Add(Label1)
        Controls.Add(TextBox1)
        Controls.Add(Label3)
        Controls.Add(headerTitle)
        ForeColor = Color.White
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmLogin"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents headerTitle As Label
    Friend WithEvents BorderlessButton1 As BorderlessButton
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents LinkLabel1 As LinkLabel
End Class
