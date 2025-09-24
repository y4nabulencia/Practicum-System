Imports System.Management
Imports System.Net.NetworkInformation
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.Win32

Public Class LicenseManager
    Private Const RegKeyPath As String = "SOFTWARE\FMESD\TimetableSystem"
    Public Const TrialDays As Integer = 3
    Public Enum LicenseState
        Full
        Trial
        TrialExpired
    End Enum
    Public Shared Function GetLicenseState() As LicenseState
        ' If there's a license key present, treat as Full (server validation still happens in startup)
        Dim licenseKey = GetLicenseKeyFromRegistry()
        If Not String.IsNullOrEmpty(licenseKey) Then
            Return LicenseState.Full
        End If

        ' If no license key, check trial install date
        Dim installDateOpt As Date? = GetTrialInstallDate()
        If Not installDateOpt.HasValue Then
            ' first-run fallback: create trial data and treat as active trial
            SaveTrialData(Date.Today)
            Return LicenseState.Trial
        End If

        Dim installDate As Date = installDateOpt.Value
        Dim daysUsed As Integer = (Date.Today - installDate).Days

        If daysUsed <= TrialDays Then
            Return LicenseState.Trial
        Else
            Return LicenseState.TrialExpired
        End If
    End Function

    Private Shared Function Protect(data As String) As String
        If String.IsNullOrEmpty(data) Then Return ""
        Dim bytes As Byte() = Encoding.UTF8.GetBytes(data)
        Dim encrypted = ProtectedData.Protect(bytes, Nothing, DataProtectionScope.CurrentUser)
        Return Convert.ToBase64String(encrypted)
    End Function
    Private Shared Function Unprotect(data As String) As String
        If String.IsNullOrEmpty(data) Then Return ""
        Try
            Dim bytes As Byte() = Convert.FromBase64String(data)
            Dim decrypted = ProtectedData.Unprotect(bytes, Nothing, DataProtectionScope.CurrentUser)
            Return Encoding.UTF8.GetString(decrypted)
        Catch
            Return ""
        End Try
    End Function
    Private Shared Function HashPassword(password As String, salt As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim combined = Encoding.UTF8.GetBytes(password & salt)
            Dim hash = sha256.ComputeHash(combined)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    Public Shared Function DoesRegistryKeyExist() As Boolean
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath, False)
                Return key IsNot Nothing
            End Using
        Catch
            Return False
        End Try
    End Function

    Public Shared Sub SaveTrialData(installDate As Date)
        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)
            Dim protectedDate As String = Protect(installDate.ToString("yyyy-MM-dd"))
            key.SetValue("InstallDate", protectedDate)

            Dim combined As String = installDate.ToString("yyyy-MM-dd")
            Dim hash As String = ComputeSha256(combined)
            key.SetValue("TrialHash", hash)
        End Using
    End Sub

    Public Shared Function GetTrialInstallDate() As Date?
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath, False)
                If key Is Nothing Then Return Nothing

                Dim protectedDate As String = CStr(key.GetValue("InstallDate", ""))
                Dim decryptedDate As String = Unprotect(protectedDate)

                Dim parsed As Date
                If Date.TryParse(decryptedDate, parsed) Then
                    Return parsed
                End If
            End Using
        Catch
        End Try
        Return Nothing
    End Function

    Public Shared Function IsTrialValid() As Boolean
        Dim installDateOpt As Date? = GetTrialInstallDate()
        If Not installDateOpt.HasValue Then
            SaveTrialData(Date.Today)
            Return True
        End If

        Dim installDate As Date = installDateOpt.Value
        Dim daysUsed As Integer = (Date.Today - installDate).Days
        Return daysUsed <= TrialDays
    End Function
    Public Shared Sub SaveLicenseData(licenseKey As String, department As String, departmentId As String)
        Try
            Dim hwid = GetHWID()

            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)
                key.SetValue("License Key", Protect(licenseKey))
                key.SetValue("Assigned Department", Protect(department))
                key.SetValue("Department Id", Protect(departmentId))
                key.SetValue("HWID", Protect(hwid))

                Dim combined As String = licenseKey & "|" & department & "|" & departmentId & "|" & hwid
                Dim tamperHash As String = ComputeSha256(combined)
                key.SetValue("DataHash", tamperHash)
            End Using
        Catch ex As Exception
            MsgBox("Failed to save license data to registry: " & ex.Message)
        End Try
    End Sub

    Private Shared Function ComputeSha256(rawData As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(rawData)
            Dim hash = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function
    Public Shared Sub SaveUserSession(username As String, password As String)
        Try
            Dim salt = Guid.NewGuid().ToString("N")
            Dim hashedPassword = HashPassword(password, salt)

            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)
                key.SetValue("Username", Protect(username))
                key.SetValue("PasswordHash", hashedPassword)
                key.SetValue("Salt", salt)
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to save user session: " & ex.Message)
        End Try
    End Sub
    Public Shared Function ValidateSavedSession(enteredUsername As String, enteredPassword As String) As Boolean
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath)
                If key Is Nothing Then Return False

                Dim storedUsername As String = Unprotect(CStr(key.GetValue("Username", "")))
                Dim storedHash As String = CStr(key.GetValue("PasswordHash", ""))
                Dim salt As String = CStr(key.GetValue("Salt", ""))

                If String.IsNullOrEmpty(storedUsername) OrElse String.IsNullOrEmpty(storedHash) OrElse String.IsNullOrEmpty(salt) Then
                    Return False
                End If

                Dim enteredHash = HashPassword(enteredPassword, salt)

                Return String.Equals(storedUsername, enteredUsername, StringComparison.OrdinalIgnoreCase) AndAlso
                       String.Equals(storedHash, enteredHash, StringComparison.Ordinal)

            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error validating saved session: " & ex.Message)
        End Try
        Return False
    End Function
    Public Shared Sub ClearUserSession()
        Try
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)
                key.DeleteValue("Username", False)
                key.DeleteValue("PasswordHash", False)
                key.DeleteValue("Salt", False)
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to clear user session: " & ex.Message)
        End Try
    End Sub
    Public Shared Function GetLicenseKeyFromRegistry() As String
        Return GetDecryptedValue("License Key")
    End Function

    Public Shared Function GetDepartmentFromRegistry() As String
        Return GetDecryptedValue("Assigned Department")
    End Function

    Public Shared Function GetDepartmentIdFromRegistry() As String
        Return GetDecryptedValue("Department Id")
    End Function

    Public Shared Function GetUsernameFromRegistry() As String
        Return GetDecryptedValue("Username")
    End Function
    Public Shared Function GetTrialPeriod() As Date
        Return GetDecryptedValue("InstallDate")
    End Function

    Private Shared Function GetDecryptedValue(name As String) As String
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath)
                If key IsNot Nothing Then
                    Return Unprotect(CStr(key.GetValue(name, "")))
                End If
            End Using
        Catch
        End Try
        Return ""
    End Function
    Public Shared Function GetHWID() As String
        Try
            If RuntimeInformation.IsOSPlatform(OSPlatform.Windows) Then
                Dim searcher As New ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor")
                For Each mo As ManagementObject In searcher.Get()
                    Dim hwid As String = mo("ProcessorId").ToString().Trim()
                    If Not String.IsNullOrEmpty(hwid) Then Return hwid
                Next
            End If
        Catch
        End Try

        Try
            Dim cpu As String = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")?.Trim()
            Dim macs As String = String.Join("", NetworkInterface.GetAllNetworkInterfaces().Select(Function(n) n.GetPhysicalAddress().ToString().Trim()))
            Return cpu & macs
        Catch
            Return "UNKNOWN_HWID"
        End Try
    End Function

    Public Shared Function IsRegistryDataValid() As Boolean
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath, False)
                If key Is Nothing Then Return False

                Dim licenseKey As String = Unprotect(CStr(key.GetValue("License Key", "")))
                Dim department As String = Unprotect(CStr(key.GetValue("Assigned Department", "")))
                Dim departmentId As String = Unprotect(CStr(key.GetValue("Department Id", "")))
                Dim hwid As String = Unprotect(CStr(key.GetValue("HWID", "")))
                Dim storedHash As String = CStr(key.GetValue("DataHash", ""))
                Dim trialHash As String = CStr(key.GetValue("TrialHash", ""))

                If Not String.IsNullOrEmpty(licenseKey) Then
                    If String.IsNullOrEmpty(department) OrElse String.IsNullOrEmpty(departmentId) OrElse
                       String.IsNullOrEmpty(hwid) OrElse String.IsNullOrEmpty(storedHash) Then
                        Return False
                    End If

                    Dim combined As String = licenseKey & "|" & department & "|" & departmentId & "|" & hwid
                    Dim expectedHash As String = ComputeSha256(combined)
                    Return String.Equals(storedHash, expectedHash, StringComparison.Ordinal)
                End If

                Dim installDate As Date? = GetTrialInstallDate()
                If Not installDate.HasValue OrElse String.IsNullOrEmpty(trialHash) Then
                    Return False
                End If

                Dim combinedTrial As String = installDate.Value.ToString("yyyy-MM-dd")
                Dim expectedTrialHash As String = ComputeSha256(combinedTrial)
                Return String.Equals(trialHash, expectedTrialHash, StringComparison.Ordinal)
            End Using
        Catch
            Return False
        End Try
    End Function
    ' Save the trial job count securely
    Public Shared Sub SaveTrialJobCount(count As Integer)
        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)
            ' Protect the count
            Dim protectedCount As String = Protect(count.ToString())

            ' Save value
            key.SetValue("TrialJobs", protectedCount)

            ' Create a hash to detect tampering
            Dim combined As String = count.ToString() & "|" & GetHWID()
            Dim hash As String = ComputeSha256(combined)
            key.SetValue("TrialJobsHash", hash)
        End Using
    End Sub

    ' Load the trial job count securely
    Public Shared Function GetTrialJobCount() As Integer
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath, False)
                If key Is Nothing Then Return 0

                Dim protectedCount As String = CStr(key.GetValue("TrialJobs", ""))
                Dim decryptedCount As String = Unprotect(protectedCount)

                Dim storedHash As String = CStr(key.GetValue("TrialJobsHash", ""))
                Dim expectedHash As String = ComputeSha256(decryptedCount & "|" & GetHWID())

                ' Check tampering
                If Not String.Equals(storedHash, expectedHash, StringComparison.Ordinal) Then
                    Return 0 ' tampered or corrupted
                End If

                Dim count As Integer
                If Integer.TryParse(decryptedCount, count) Then
                    Return count
                End If
            End Using
        Catch
        End Try
        Return 0
    End Function
End Class