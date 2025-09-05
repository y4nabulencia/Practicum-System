Imports System.Net.Http
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Threading.Tasks

Public Class LicenseValidator

    Public Class LicenseValidationRequest
        Public Property LicenseKey As String
        Public Property HWID As String
        Public Property Department As String
        Public Property DepartmentId As String
    End Class

    Public Class LicenseValidationResult
        <JsonPropertyName("isValid")>
        Public Property IsValid As Boolean

        <JsonPropertyName("reason")>
        Public Property Reason As String

        <JsonPropertyName("assignedTo")>
        Public Property AssignedTo As String

        <JsonPropertyName("expiryDate")>
        Public Property ExpiryDate As DateTime

        <JsonPropertyName("hwid")>
        Public Property HWID As String

        <JsonPropertyName("isActive")>
        Public Property IsActive As Boolean

        <JsonPropertyName("departmentId")>
        Public Property DepartmentId As String

    End Class

    ' my fucking API URL's
    Private ReadOnly validateAPIUrl As String = "http://localhost:5262/api/license/validate"
    Private ReadOnly activateAPIUrl As String = "http://localhost:5262/api/license/activate"

    Public Async Function ValidateLicense(licenseKey As String, hwid As String, department As String, departmentId As String) As Task(Of LicenseValidationResult)
        Try
            Using client As New HttpClient()
                Dim payload As New LicenseValidationRequest With {
                    .LicenseKey = licenseKey,
                    .HWID = hwid,
                    .Department = department,
                    .DepartmentId = departmentId
                }

                Dim json As String = JsonSerializer.Serialize(payload)
                Dim content As New StringContent(json, System.Text.Encoding.UTF8, "application/json")

                Dim response As HttpResponseMessage = Await client.PostAsync(validateAPIUrl, content)

                If response.IsSuccessStatusCode Then
                    Dim responseString As String = Await response.Content.ReadAsStringAsync()
                    Dim result As LicenseValidationResult = JsonSerializer.Deserialize(Of LicenseValidationResult)(responseString, New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True})
                    If result IsNot Nothing Then
                        Return result
                    Else
                        Return New LicenseValidationResult With {.IsValid = False, .Reason = "Invalid server response."}
                    End If
                Else
                    Return New LicenseValidationResult With {
                        .IsValid = False,
                        .Reason = "Server error: " & response.StatusCode.ToString()
                    }
                End If
            End Using
        Catch ex As Exception
            Return New LicenseValidationResult With {
                .IsValid = False,
                .Reason = "Exception: " & ex.Message
            }
        End Try
    End Function

    Public Async Function ActivateLicense(licenseKey As String, hwid As String, department As String, departmentId As String) As Task(Of LicenseValidationResult)
        Try
            Using client As New HttpClient()
                Dim payload As New LicenseValidationRequest With {
                    .LicenseKey = licenseKey,
                    .HWID = hwid,
                    .Department = department,
                    .DepartmentId = departmentId
                }

                Dim json As String = JsonSerializer.Serialize(payload)
                Dim content As New StringContent(json, System.Text.Encoding.UTF8, "application/json")

                Dim response As HttpResponseMessage = Await client.PostAsync(activateAPIUrl, content)

                If response.IsSuccessStatusCode Then
                    Dim responseString As String = Await response.Content.ReadAsStringAsync()
                    Return JsonSerializer.Deserialize(Of LicenseValidationResult)(responseString, New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True})
                Else
                    Return New LicenseValidationResult With {
                        .IsValid = False,
                        .Reason = "Server Error: " & response.StatusCode.ToString()
                    }
                End If
            End Using
        Catch ex As Exception
            Return New LicenseValidationResult With {
                .IsValid = False,
                .Reason = "Exception: " & ex.Message
            }
        End Try
    End Function
End Class
