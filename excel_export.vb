Imports ClosedXML.Excel
Imports DocumentFormat.OpenXml.Spreadsheet

Public Class excel_export
    Public Shared Sub ExportJobsToExcel(jobs As List(Of JobEntry), filePath As String)
        Using Workbook As New XLWorkbook()
            Dim worksheet = Workbook.Worksheets.Add("Job Records")

            ' header row in excel sheet
            worksheet.Cell(1, 1).Value = "Title"
            worksheet.Cell(1, 2).Value = "Start Date"
            worksheet.Cell(1, 3).Value = "End Date"
            worksheet.Cell(1, 4).Value = "Description"
            worksheet.Cell(1, 5).Value = "Status"

            ' data rows in excel sheet
            For i = 0 To jobs.Count - 1
                worksheet.Cell(i + 2, 1).Value = jobs(i).Title
                worksheet.Cell(i + 2, 2).Value = jobs(i).StartDate.Date
                worksheet.Cell(i + 2, 3).Value = jobs(i).EndDate.Date
                worksheet.Cell(i + 2, 4).Value = jobs(i).Description
                worksheet.Cell(i + 2, 5).Value = jobs(i).Status
            Next

            worksheet.Columns().AdjustToContents()
            worksheet.Columns(4).Style.Alignment.WrapText = True

            Workbook.SaveAs(filePath)
        End Using
    End Sub
End Class
