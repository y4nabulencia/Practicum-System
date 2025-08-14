Imports System.IO
Imports System.Reflection.Emit
Imports Newtonsoft.Json

Module JobManagerModule

    Private ReadOnly FilePath As String = "jobs.json"

    Public Function LoadJobs() As List(Of JobEntry)
        If File.Exists(FilePath) Then
            Return JsonConvert.DeserializeObject(Of List(Of JobEntry))(File.ReadAllText(FilePath))
        End If
        Return New List(Of JobEntry)()
    End Function

    Public Sub SaveJobs(jobs As List(Of JobEntry))
        Dim json = JsonConvert.SerializeObject(jobs, Formatting.Indented)
        File.WriteAllText(FilePath, json)
    End Sub

    Public Function LoadJobsForDate(dateToCheck As Date) As List(Of JobEntry)
        Return LoadJobs().Where(Function(job) job.StartDate <= dateToCheck AndAlso job.EndDate >= dateToCheck).ToList()
    End Function

    Public Sub DeleteJob(title As String, startDate As Date)
        If Not File.Exists("jobs.json") Then Exit Sub

        Dim jobs As List(Of JobEntry) = JsonConvert.DeserializeObject(Of List(Of JobEntry))(File.ReadAllText("jobs.json"))

        'remove job matching
        jobs = jobs.Where(Function(j) Not (j.Title = title AndAlso j.StartDate = startDate.Date)).ToList()

        File.WriteAllText("jobs.json", JsonConvert.SerializeObject(jobs, Formatting.Indented))
    End Sub
    Public Sub UpdateJobTitle(index As Integer, newTitle As String)
        Dim jobs As List(Of JobEntry) = JsonConvert.DeserializeObject(Of List(Of JobEntry))(File.ReadAllText("jobs.json"))

        If index >= 0 AndAlso index < jobs.Count Then
            jobs(index).Title = newTitle
            File.WriteAllText("jobs.json", JsonConvert.SerializeObject(jobs, Formatting.Indented))
        End If
        MsgBox("Project Title successfully updated!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
    End Sub

    '/- CHANGES MADE ON 8/11/2025 @ 8:45 AM : CONVERTED TO FUNCTION TO RETURN BOOLEAN FOR SUCCESS OR FAILURE
    Public Function UpdateJobDates(index As Integer, newStartDate As Date) As Boolean
        Dim jobs As List(Of JobEntry) = LoadJobs() ' This recalculates status already, but saves JSON too

        If index >= 0 AndAlso index < jobs.Count Then
            '/- validation
            If newStartDate > jobs(index).EndDate Then
                MsgBox("Start date cannot be after end date.", MsgBoxStyle.Exclamation)
                Return False
            End If
            jobs(index).StartDate = newStartDate
        End If

        ' Recalculate status for all jobs here to keep consistency
        Dim today As Date = Date.Today
        For Each job In jobs
            If today < job.StartDate.Date Then
                job.Status = "Upcoming"
            ElseIf today >= job.StartDate.Date AndAlso today <= job.EndDate.Date Then
                job.Status = "Ongoing"
            ElseIf today > job.EndDate.Date Then
                job.Status = "Completed"
            End If
        Next

        ' Save the updated statuses and dates back to the file
        File.WriteAllText(FilePath, JsonConvert.SerializeObject(jobs, Formatting.Indented))
        Return True
    End Function

    Public Sub UpdateJobDates2(index As Integer, endDate As Date)
        Dim jobs As List(Of JobEntry) = LoadJobs() ' This recalculates status already, but saves JSON too

        If index >= 0 AndAlso index < jobs.Count Then
            If jobs(index).StartDate > jobs(index).EndDate Then
                MsgBox("Start date cannot be after end date.", MsgBoxStyle.Exclamation)
                Return
            End If
            jobs(index).EndDate = endDate
        End If

        ' Recalculate status for all jobs here to keep consistency
        Dim today As Date = Date.Today
        For Each job In jobs
            If Date.Today < job.StartDate.Date Then
                job.Status = "Upcoming"
            ElseIf Date.Today >= job.StartDate.Date AndAlso Date.Today <= job.EndDate.Date Then
                job.Status = "Ongoing"
            ElseIf Date.Today > job.EndDate.Date Then
                job.Status = "Completed"
            End If
        Next

        ' Save the updated statuses and dates back to the file
        File.WriteAllText(FilePath, JsonConvert.SerializeObject(jobs, Formatting.Indented))
    End Sub
End Module
