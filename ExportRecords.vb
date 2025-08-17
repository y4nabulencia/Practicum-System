Imports System.IO
Imports Newtonsoft.Json
Imports fmesd_cl

Public Class ExportRecords
    Private Sub ExportRecords_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim jobs As List(Of JobSystem.GetJob.JobEntry) = LoadJobs()
        Dim counter As Integer = 1

        For Each job In jobs
            dgvRecords.Rows.Add(counter, job.Title, job.StartDate.ToLongDateString, job.EndDate.ToLongDateString, job.Status)
            counter += 1
        Next

        For Each row As DataGridViewRow In dgvRecords.Rows
            If Not row.IsNewRow Then
                Dim statusText As String = row.Cells("Column5").Value.ToString()

                Select Case statusText
                    Case "Upcoming"
                        row.Cells("Column5").Style.ForeColor = Color.Red
                    Case "Ongoing"
                        row.Cells("Column5").Style.ForeColor = Color.Blue
                    Case "Completed"
                        row.Cells("Column5").Style.ForeColor = Color.Green
                End Select
            End If
        Next


        ' Suppose the column name is "Title"
        dgvRecords.Columns("Column5").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvRecords.Columns("Column5").HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

    End Sub
End Class