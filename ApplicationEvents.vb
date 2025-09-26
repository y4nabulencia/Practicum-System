Imports FMESD_Time_Table.LicenseValidator

Namespace My
    Partial Friend Class MyApplication

        Private Async Sub MyApplication_Startup(sender As Object, e As ApplicationServices.StartupEventArgs) Handles Me.Startup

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

            ' Determine a single license state early (uses LicenseManager.GetLicenseState)
            Dim licenseState = LicenseManager.GetLicenseState()

            ' Ensure Form1 fields are set BEFORE Form1 uses them (avoid half-initialised UI)
            Form1.TrialExpired = (licenseState = LicenseManager.LicenseState.TrialExpired)
            Form1.isNotActivated = (licenseState <> LicenseManager.LicenseState.Full)

            ' Load the persisted trial-add counter (secure) so Add button logic is ready
            Form1.LimitPerClick = LicenseManager.GetTrialJobCount()

            If String.IsNullOrEmpty(licenseKey) Then

                Select Case licenseState
                    Case LicenseManager.LicenseState.Trial
                        MessageBox.Show("No License Key found. Starting in trial state." & vbCrLf &
                                    "Trial expires in " & (3 - (Date.Now - Date.Parse(LicenseManager.GetTrialInstallDate())).Days) & " day(s).",
                                    department & " - Trial State",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)

                        Form1.ToolStripStatusLabel2.Text = username & "  /"
                        Form1.ToolStripStatusLabel4.Text = department & "  /"
                        Form1.ToolStripStatusLabel6.Text = departmentId & "  /"
                        Form1.marqueeText = "Your product is running in trial mode. Select and purchase your prefered license in the 'Purchase' tab. Product will expire in: " & (3 - (Date.Now - Date.Parse(LicenseManager.GetTrialInstallDate())).Days) & " day(s)."
                        Form1.isNotActivated = False

                    Case LicenseManager.LicenseState.TrialExpired
                        MessageBox.Show("Your 3-day trial has expired. Please activate your license.",
                                    department & " Trial Expired",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Exclamation)

                        Form1.ToolStripStatusLabel2.Text = username & "  /"
                        Form1.ToolStripStatusLabel4.Text = department & "  /"
                        Form1.ToolStripStatusLabel6.Text = departmentId & "  /"
                        Form1.marqueeText = "3-day trial has expired. Limiting feature enforcing."
                        Form1.isNotActivated = False
                End Select
            Else
                Dim validator As New LicenseValidator()
                Dim result As LicenseValidationResult = Nothing
                Dim myHWID As String = LicenseManager.GetHWID()

                Try
                    result = Await validator.ValidateLicense(licenseKey, myHWID, department, departmentId)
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