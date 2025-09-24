Imports FMESD_Time_Table.LicenseValidator
Public Class Activation
    Private ReadOnly Department As String = LicenseManager.GetDepartmentFromRegistry()
    Private ReadOnly DepartmentId As String = LicenseManager.GetDepartmentIdFromRegistry()
    Private Sub BorderlessButton1_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseEnter
        BorderlessButton1.BackColor = Color.White
        BorderlessButton1.ForeColor = Color.FromArgb(31, 31, 31)
    End Sub
    Private Sub BorderlessButton1_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseLeave
        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 202)
        BorderlessButton1.ForeColor = Color.White
    End Sub
    Private Sub BorderlessButton1_Click(sender As Object, e As EventArgs) Handles BorderlessButton1.Click
        Dim enteredKey As String = TextBox1.Text.Trim()
        Dim myHWID As String = LicenseManager.GetHWID()

        If String.IsNullOrEmpty(enteredKey) Then
            MessageBox.Show("Please enter a license key.",
                            $"{Department} License - Activation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrEmpty(Department) OrElse String.IsNullOrEmpty(DepartmentId) Then
            MessageBox.Show("Department information is missing. Please restart the application to select a department.",
                            "Activation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim validator As New LicenseValidator()
        Dim result As LicenseValidationResult = Nothing

        Try
            result = Task.Run(Function() validator.ActivateLicense(enteredKey, myHWID, Department, DepartmentId)).Result
        Catch ex As Exception
            MessageBox.Show("Could not connect to the license server. Please check your internet connection." &
                            vbCrLf & vbCrLf & "Error: " & ex.Message,
                            "License Server Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        If result Is Nothing OrElse Not result.IsValid Then
            MessageBox.Show("License Activation failed." & vbCrLf & vbCrLf &
                            "Reason: " & If(result?.Reason, "Unknown error"),
                            "FMESD License Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        LicenseManager.SaveLicenseData(enteredKey, Department, DepartmentId)

        LicenseManager.SaveTrialJobCount(0)
        Form1.LimitPerClick = 0

        MessageBox.Show("License successfully activated!" & Environment.NewLine & Environment.NewLine &
                "License: " & enteredKey & Environment.NewLine &
                "HWID: " & myHWID,
                $"{Department} License - Success Activation",
                MessageBoxButtons.OK, MessageBoxIcon.Information)

        Me.DialogResult = DialogResult.OK

        Form1.RestartApp()

    End Sub
    Private Sub Activation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label2.Text = If(String.IsNullOrEmpty(Department), "UNKNOWN", Department.ToUpper())
        Me.Text = $"{If(String.IsNullOrEmpty(Department), "FMESD", Department)} License - Activation"
    End Sub
End Class
