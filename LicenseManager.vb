Imports System.Management
Imports System.Net.NetworkInformation
Imports System.Runtime.InteropServices
Imports System.Text
Imports Microsoft.Win32
Public Class LicenseManager

    ' registry path for license
    Private Const RegKeyPath As String = "SOFTWARE\FMESD\TimetableSystem"

    Public Shared Function GetDepartmentFromRegistry()
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath)
                If key IsNot Nothing Then
                    Dim licenseKeyValue = key.GetValue("Assigned Department")
                    If licenseKeyValue IsNot Nothing Then
                        Return licenseKeyValue.ToString().Trim()
                    End If
                End If
            End Using
        Catch ex As Exception

        End Try
        Return ""
    End Function
    Public Shared Function GetDepartmentIdFromRegistry()
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath)
                If key IsNot Nothing Then
                    Dim licenseKeyValue = key.GetValue("Department Id")
                    If licenseKeyValue IsNot Nothing Then
                        Return licenseKeyValue.ToString().Trim()
                    End If
                End If
            End Using
        Catch ex As Exception

        End Try
        Return ""
    End Function

    Public Shared Function SaveDepartmentToRegistry(department As String)
        Try

            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)

                key.SetValue("Assigned Department", department)
            End Using
        Catch ex As Exception
            MsgBox("Failed to assign department to registry: " & ex.Message)
        End Try
        Return ""
    End Function

    Public Shared Function SaveDepartmentIdToRegistry(departmentId As String)
        Try
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)
                key.SetValue("Department Id", departmentId)
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to assign department to registry: " & ex.Message)
        End Try
        Return ""
    End Function



    Public Shared Sub SaveLicenseToRegistry(licenseKey As String)
        Try

            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegKeyPath)

                key.SetValue("License Key", licenseKey)
            End Using
        Catch ex As Exception
            MsgBox("Failed to save license key to registry: " & ex.Message)
        End Try
    End Sub

    Public Shared Function GetLicenseKeyFromRegistry() As String
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegKeyPath)
                If key IsNot Nothing Then
                    Dim licenseKeyValue = key.GetValue("License Key")
                    If licenseKeyValue IsNot Nothing Then
                        Return licenseKeyValue.ToString().Trim()
                    End If
                End If
            End Using
        Catch ex As Exception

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
            Dim combined As String = cpu & macs
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(combined)
            Return Convert.ToBase64String(bytes)
        Catch
            Return "UNKNOWN_HWID"
        End Try
    End Function
End Class