Public Class frmLogin

    Public Property EnteredUsername As String
    Public Property EnteredPassword As String

    Public Property DepartmentId As String
    Private ReadOnly DepartmentName As String
    Public Sub New()
        InitializeComponent()
        DepartmentName = LicenseManager.GetDepartmentFromRegistry()
        DepartmentId = LicenseManager.GetDepartmentIdFromRegistry()
    End Sub

    Public Async Sub keyDownFunc(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then

            Dim username As String = TextBox1.Text.Trim()
            Dim password As String = TextBox2.Text.Trim()

            If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
                MessageBox.Show("Please enter both username and password.", "Validation error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If Not LicenseManager.IsRegistryDataValid() Then
                MessageBox.Show("Authentication Failed" & Environment.NewLine & Environment.NewLine &
                                "System Data is compromised, system can't validate your credentials. Contact support for assistance." & Environment.NewLine & Environment.NewLine,
                                    "Security Alert", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
            End If

            Dim validator As New LicenseValidator()
            Dim loginResult As LicenseValidator.LoginResponse = Await validator.Login(username, password, DepartmentId)

            If loginResult.Success Then
                Me.EnteredUsername = username
                Me.EnteredPassword = password

                LicenseManager.SaveUserSession(username, password)

                Me.DialogResult = DialogResult.OK
            Else
                MessageBox.Show($"Authentication failed.{Environment.NewLine}{Environment.NewLine}Reason: {loginResult.Message}",
                                $"{If(String.IsNullOrEmpty(DepartmentName), "FMESD", DepartmentName)} - Authentication",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.DialogResult = DialogResult.None

            End If
        End If
    End Sub
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        headerTitle.Text = If(String.IsNullOrEmpty(DepartmentName),
                              "FMESD LOGIN",
                              DepartmentName.ToUpper() & " LOGIN")
        Me.Text = If(String.IsNullOrEmpty(DepartmentName),
                     "FMESD - Login",
                     DepartmentName & " - Login")
    End Sub
    Private Sub BorderlessButton1_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseEnter
        BorderlessButton1.BackColor = Color.White
        BorderlessButton1.ForeColor = Color.FromArgb(31, 31, 31)
    End Sub
    Private Sub BorderlessButton1_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseLeave
        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 202)
        BorderlessButton1.ForeColor = Color.White
    End Sub
    Private Async Sub BorderlessButton1_Click(sender As Object, e As EventArgs) Handles BorderlessButton1.Click
        Dim username As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text.Trim()

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please enter both username and password.", "Validation error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not LicenseManager.IsRegistryDataValid() Then
            MessageBox.Show("Authentication Failed" & Environment.NewLine & Environment.NewLine &
                            "System Data is compromised, system can't validate your credentials. Contact support for assistance." & Environment.NewLine & Environment.NewLine,
                                "Security Alert", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        End If

        Dim validator As New LicenseValidator()
        Dim loginResult As LicenseValidator.LoginResponse = Await validator.Login(username, password, DepartmentId)

        If loginResult.Success Then
            Me.EnteredUsername = username
            Me.EnteredPassword = password

            LicenseManager.SaveUserSession(username, password)

            Me.DialogResult = DialogResult.OK
        Else
            MessageBox.Show($"Authentication failed.{Environment.NewLine}{Environment.NewLine}Reason: {loginResult.Message}",
                            $"{If(String.IsNullOrEmpty(DepartmentName), "FMESD", DepartmentName)} - Authentication",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.None

        End If
    End Sub

    Private Async Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox2.KeyDown, TextBox1.KeyDown
        Await Task.Run(Sub() keyDownFunc(sender, e))
    End Sub
End Class
