Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization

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
    Public Class LoginRequest
        Public Property Username As String
        Public Property Password As String
        Public Property DepartmentId As String
    End Class
    Public Class LoginResponse
        <JsonPropertyName("success")>
        Public Property Success As Boolean

        <JsonPropertyName("message")>
        Public Property Message As String
        <JsonPropertyName("departmentId")>
        Public Property DepartmentId As String
        <JsonPropertyName("departmentName")>
        Public Property DepartmentName As String
    End Class

    ' my fucking API URL's
    Private ReadOnly validateAPIUrl As String = "http://localhost:5262/api/license/validate"
    Private ReadOnly activateAPIUrl As String = "http://localhost:5262/api/license/activate"
    Private ReadOnly loginAPIUrl As String = "http://localhost:5262/api/license/login"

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

    Public Async Function Login(username As String, password As String, departmentId As String) As Task(Of LoginResponse)
        Try
            Using client As New HttpClient()
                Dim payload As New LoginRequest With {
                    .Username = username,
                    .Password = password,
                    .DepartmentId = departmentId
                }

                Dim json As String = JsonSerializer.Serialize(payload)
                Dim content As New StringContent(json, Encoding.UTF8, "application/json")

                Dim response As HttpResponseMessage = Await client.PostAsync(loginAPIUrl, content)
                Dim responseString As String = Await response.Content.ReadAsStringAsync()

                ' Deserialize no matter what (server always returns { success, message })
                Dim result As LoginResponse = JsonSerializer.Deserialize(Of LoginResponse)(
                    responseString,
                    New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True}
                )

                If result IsNot Nothing Then
                    Return result
                Else
                    Return New LoginResponse With {
                        .Success = False,
                        .Message = "Invalid response from server."
                    }
                End If
            End Using
        Catch ex As Exception
            Return New LoginResponse With {
                .Success = False,
                .Message = "Exception: " & ex.Message
            }
        End Try
    End Function
End Class
