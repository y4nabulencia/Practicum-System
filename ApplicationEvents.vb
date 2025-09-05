Imports System.ComponentModel
Imports System.DirectoryServices
Imports System.Management
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading.Tasks
Imports DocumentFormat.OpenXml.Bibliography
Imports FMESD_Time_Table.LicenseValidator
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication
        Private Sub MyApplication_Startup(sender As Object, e As ApplicationServices.StartupEventArgs) Handles Me.Startup
            Dim licenseKey As String = LicenseManager.GetLicenseKeyFromRegistry()
            Dim myHWID As String = LicenseManager.GetHWID()
            Dim department As String = LicenseManager.GetDepartmentFromRegistry()
            Dim departmentid As String = LicenseManager.GetDepartmentIdFromRegistry()

            e.Cancel = False

            If String.IsNullOrEmpty(department) Then
                Using deptForm As New Timetable_Department()
                    If deptForm.ShowDialog() = DialogResult.OK Then
                        department = deptForm.SelectedDepartment
                    Else
                        MessageBox.Show("You must select a department to continue.", "Activation Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        e.Cancel = True
                        Return
                    End If
                End Using
            End If

            If String.IsNullOrEmpty(licenseKey) Then
                Form1.isNotActivated = False
                MessageBox.Show("No License Key found. Starting in trial state.", department & " - Trial State", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Form1.ToolStripStatusLabel2.Text = "No license key found" & "  /"
                Form1.ToolStripStatusLabel4.Text = department & "  /"
                Form1.ToolStripStatusLabel6.Text = departmentid & "  /"
                Return
            End If

            Dim validator As New LicenseValidator
            Dim result As LicenseValidationResult = Nothing

            Try
                result = Task.Run(Function() validator.ValidateLicense(licenseKey, myHWID, department, departmentid)).Result
            Catch ex As Exception
                MessageBox.Show("Could not connect to the license server. Please check your internet connection." &
                                vbCrLf & vbCrLf & "Error: " & ex.Message,
                                "License Server Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Form1.isNotActivated = False
                e.Cancel = True
                Return
            End Try

            If Not result.IsValid Then
                MessageBox.Show("License validation failed." & vbCrLf & vbCrLf &
                                "Reason: " & result.Reason,
                                "FMESD License Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Form1.isNotActivated = False
                e.Cancel = True
                Return
            End If

            MessageBox.Show("Validation Success." & vbCrLf & vbCrLf &
                            "License Key: " & licenseKey & vbCrLf &
                            "Department: " & department & vbCrLf &
                            "Registered to: " & result.AssignedTo & vbCrLf &
                            "Your product is in full version state.",
                            "FMESD License - Full Version", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Form1.isNotActivated = True
            Form1.ToolStripStatusLabel2.Text = result.AssignedTo & "  /"
            Form1.ToolStripStatusLabel4.Text = department & "  /"
            Form1.ToolStripStatusLabel6.Text = result.DepartmentId & "  /"
        End Sub
    End Class
End Namespace