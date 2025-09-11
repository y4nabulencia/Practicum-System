Imports FMESD_Time_Table.LicenseValidator

Namespace My
    Partial Friend Class MyApplication

        Private Sub MyApplication_Startup(sender As Object, e As ApplicationServices.StartupEventArgs) Handles Me.Startup

            If Not LicenseManager.DoesRegistryKeyExist() Then
                Using deptForm As New Timetable_Department()
                    If deptForm.ShowDialog() <> DialogResult.OK Then
                        MessageBox.Show("You must select a department to continue.",
                                        "Activation Cancelled",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error)
                        e.Cancel = True
                        Return
                    End If
                End Using
                LicenseManager.SaveTrialData(Date.Today)
            End If

            If Not LicenseManager.IsRegistryDataValid() Then
                MessageBox.Show("System Data has been tampered with or altered intentionally.",
                                "Security Alert", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Dim licenseKey As String = LicenseManager.GetLicenseKeyFromRegistry()
            Dim department As String = LicenseManager.GetDepartmentFromRegistry()
            Dim departmentId As String = LicenseManager.GetDepartmentIdFromRegistry()

            If String.IsNullOrEmpty(department) OrElse String.IsNullOrEmpty(departmentId) Then
                MessageBox.Show("Department information is missing or corrupted. Please re-activate the system.",
                                "Registry Data Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
                e.Cancel = True
                Return
            End If

            Dim username As String = ""
            Using loginForm As New frmLogin()
                Dim loginResult As DialogResult = loginForm.ShowDialog()
                If loginResult <> DialogResult.OK Then
                    e.Cancel = True
                    Return
                End If

                username = loginForm.EnteredUsername

                If Not String.Equals(loginForm.DepartmentId, departmentId, StringComparison.OrdinalIgnoreCase) Then
                    MessageBox.Show("Login failed. This account is not registered to department: " & departmentId,
                                    "Department Mismatch",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error)
                    e.Cancel = True
                    Return
                End If
            End Using

            If String.IsNullOrEmpty(licenseKey) Then
                Form1.isNotActivated = False

                If Not LicenseManager.IsTrialValid() Then
                    MessageBox.Show("Your 3-day trial has expired. Please activate your license.",
                                    department & " Trial Expired",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Exclamation)

                    Using actv_form As New Activation()
                        Dim activationResult As DialogResult = actv_form.ShowDialog()
                        If activationResult <> DialogResult.OK Then
                            e.Cancel = True
                            Return
                        End If
                    End Using
                Else

                    MessageBox.Show("No License Key found. Starting in trial state." & vbCrLf &
                                    "Trial expires in " & (3 - (Date.Now - Date.Parse(LicenseManager.GetTrialInstallDate())).Days) & " day(s).",
                                    department & " - Trial State",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)

                    Form1.ToolStripStatusLabel2.Text = username & "  /"
                    Form1.ToolStripStatusLabel4.Text = department & "  /"
                    Form1.ToolStripStatusLabel6.Text = departmentId & "  /"
                End If
            Else
                Dim validator As New LicenseValidator()
                Dim result As LicenseValidationResult = Nothing
                Dim myHWID As String = LicenseManager.GetHWID()

                Try
                    result = Task.Run(Function() validator.ValidateLicense(licenseKey, myHWID, department, departmentId)).Result
                Catch ex As Exception
                    MessageBox.Show("Could not connect to the license server. Please check your internet connection." &
                                    vbCrLf & vbCrLf & "Error: " & ex.Message,
                                    "License Server Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error)
                    e.Cancel = True
                    Return
                End Try

                If result Is Nothing OrElse Not result.IsValid Then
                    MessageBox.Show("License validation failed." & vbCrLf & vbCrLf &
                                    "Reason: " & If(result?.Reason, "Unknown"),
                                    "FMESD License Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error)
                    e.Cancel = True
                    Return
                End If

                Form1.isNotActivated = True
                Form1.ToolStripStatusLabel2.Text = username & "  /"
                Form1.ToolStripStatusLabel4.Text = department & "  /"
                Form1.ToolStripStatusLabel6.Text = departmentId & "  /"
            End If
        End Sub
    End Class

End Namespace