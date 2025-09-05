Imports DocumentFormat.OpenXml.Bibliography
Imports FMESD_Time_Table.LicenseValidator

Public Class Activation
    Dim department As String = LicenseManager.GetDepartmentFromRegistry()
    Private Sub BorderlessButton1_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseEnter
        BorderlessButton1.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton1.ForeColor = Color.FromArgb(31, 31, 31)
    End Sub
    Private Sub BorderlessButton1_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseLeave
        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 202)
        BorderlessButton1.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub BorderlessButton1_Click(sender As Object, e As EventArgs) Handles BorderlessButton1.Click
        Dim enteredKey As String = TextBox1.Text.Trim()
        Dim myHWID As String = LicenseManager.GetHWID()
        Dim department As String = LicenseManager.GetDepartmentFromRegistry()
        Dim departmentId As String = LicenseManager.GetDepartmentIdFromRegistry()

        If String.IsNullOrEmpty(enteredKey) Then
            Form1.isNotActivated = False
            MessageBox.Show("No license key found. Place a license key first.", department & " License - Activation Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim validator As New LicenseValidator
        Dim result As LicenseValidationResult = Nothing

        Try
            result = Task.Run(Function() validator.ActivateLicense(enteredKey, myHWID, department, departmentId)).Result
        Catch ex As Exception
            MessageBox.Show("Could not connect to the license server. Please check your internet connection." &
                                vbCrLf & vbCrLf & "Error: " & ex.Message,
                                "License Server Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        If Not result.IsValid Then
            MessageBox.Show("License Activation failed." & vbCrLf & vbCrLf &
                            "Reason: " & result.Reason,
                            "FMESD License Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        LicenseManager.SaveLicenseToRegistry(enteredKey)

        MessageBox.Show("License successfully activated!" & Environment.NewLine & Environment.NewLine &
                        "License: " & enteredKey & Environment.NewLine &
                        "HWID: " & myHWID,
                        department & " License - Success Activation", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub

    Private Sub Activation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label2.Text = department.ToUpper()
        Me.Text = department & " License - Activation"
    End Sub
End Class