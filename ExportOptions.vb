Imports System.Globalization
Imports System.IO
Imports Newtonsoft.Json

Public Class ExportOptions
    Dim currentYear As Integer = DateTime.Now.Year
    Private Sub ExportOptions_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex = 0 Then
            ComboBox2.Visible = False
            DateTimePicker1.Visible = False
            DateTimePicker2.Visible = False
            Label2.Visible = False
            Label3.Visible = False
            Label4.Visible = False
            LinkLabel1.Visible = False
            Exit Sub
        End If

        ComboBox2.Items.Clear()
        Dim currentYear As Integer = DateTime.Now.Year

        Select Case ComboBox1.SelectedItem.ToString()
            Case "Year Format"
                For y = currentYear To 9999
                    ComboBox2.Items.Add(y.ToString())
                    Label2.Text = "Select a Year:"
                    Label2.Visible = True
                Next
                ComboBox2.Visible = True
                LinkLabel1.Visible = False
                HideCustomControls()
                HideLabels()
            Case "Month Format"
                For y As Integer = currentYear To currentYear
                    For m = 1 To 12
                        ComboBox2.Items.Add(New Date(y, m, 1).ToString("MMMM yyyy"))
                        Label2.Text = "Select Month:"
                    Next
                Next
                ComboBox2.Visible = True
                LinkLabel1.Visible = False
                HideCustomControls()
                HideLabels()
            Case "Custom Format"
                ComboBox2.Visible = False
                LinkLabel1.Visible = False
                ShowCustomControls()
                ShowLabels()
        End Select
    End Sub

    Private Sub HideLabels()
        Label2.Visible = True
        Label3.Visible = False
        Label4.Visible = False
    End Sub

    Private Sub ShowLabels()
        Label2.Visible = False
        Label3.Visible = True
        Label4.Visible = True
    End Sub

    Private Sub ShowCustomControls()
        DateTimePicker1.Visible = True
        DateTimePicker2.Visible = True
    End Sub

    Private Sub HideCustomControls()
        DateTimePicker1.Visible = False
        DateTimePicker2.Visible = False
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim startDate As Date
        Dim endDate As Date

        Dim filePath As String = "jobs.json"

        If Not File.Exists(filePath) Then
            MsgBox("The file 'jobs.json' does not exist.", MsgBoxStyle.Critical, "File Not Found")
            Exit Sub
        End If

        Dim jsonData As String = File.ReadAllText(filePath)

        Dim allJobs As List(Of JobEntry) = JsonConvert.DeserializeObject(Of List(Of JobEntry))(jsonData)

        Select Case ComboBox1.SelectedItem.ToString()
            Case "Year Format"
                Dim selectedYear As Integer = CInt(ComboBox2.SelectedItem)
                startDate = New Date(selectedYear, 1, 1)
                endDate = New Date(selectedYear, 12, 31)

            Case "Month Format"
                Dim selectedDateString As String = ComboBox2.SelectedItem.ToString()
                Dim selectedDate As Date = DateTime.ParseExact(selectedDateString, "MMMM yyyy", CultureInfo.CurrentCulture)

                Dim selectedYear As Integer = selectedDate.Year
                Dim selectedMonth As Integer = selectedDate.Month

                startDate = New Date(selectedYear, selectedMonth, 1)
                endDate = New Date(selectedYear, selectedMonth, DateTime.DaysInMonth(selectedYear, selectedMonth))

                Label2.Visible = True
                ComboBox2.Visible = True
                HideCustomControls()
                HideLabels()

            Case "Custom Format"
                startDate = DateTimePicker1.Value.Date
                endDate = DateTimePicker2.Value.Date

            Case Else
                MsgBox("Please select a valid option.", MsgBoxStyle.Exclamation, "Invalid Selection")
        End Select

        Dim jobsToExport As List(Of JobEntry) = allJobs.Where(Function(job) job.StartDate.Date >= startDate AndAlso job.EndDate.Date <= endDate).ToList()

        If jobsToExport.Count = 0 Then
            MsgBox("No jobs found for the selected date range.", MsgBoxStyle.Information, "No Jobs Found")
            Exit Sub
        End If

        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "Excel Workbook|*.xlsx"
        saveFileDialog.Title = "Save Jobs to Excel"
        saveFileDialog.FileName = "Jobs_" & startDate.ToString("yyyyMMdd") & "_to_" & endDate.ToString("yyyyMMdd") & ".xlsx"

        If saveFileDialog.ShowDialog() = DialogResult.OK Then
            Try
                excel_export.ExportJobsToExcel(jobsToExport, saveFileDialog.FileName)
                MsgBox("Jobs exported successfully to " & saveFileDialog.FileName, MsgBoxStyle.Information, "Export Successful")
            Catch ex As Exception
                MsgBox("An error occurred while exporting jobs: " & ex.Message, MsgBoxStyle.Critical, "Export Error")
            End Try
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.SelectedIndex <> -1 Then
            LinkLabel1.Visible = True
            Exit Sub
        End If
    End Sub
    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        LinkLabel1.Visible = False
    End Sub
    Private Sub DateTimePicker2_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker2.ValueChanged
        LinkLabel1.Visible = True
    End Sub
End Class