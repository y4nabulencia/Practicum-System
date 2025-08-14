Public Class JobDetailWindow

    Public Sub LoadJobsForDate(selectedDate As Date)
        Dim jobs = JobManagerModule.LoadJobs().Where(Function(j) selectedDate >= j.StartDate AndAlso selectedDate <= j.EndDate).ToList()

        FlowLayoutPanel1.Controls.Clear()

        If jobs.Any() Then
            For Each job In jobs

                Dim statusForeColor As Color
                Dim statusBackColor As Color

                Select Case job.Status
                    Case "Upcoming"
                        statusForeColor = Color.White
                        statusBackColor = Color.Red
                    Case "Ongoing"
                        statusForeColor = Color.Black
                        statusBackColor = Color.Orange
                    Case "Completed"
                        statusForeColor = Color.White
                        statusBackColor = Color.Green
                    Case Else
                        statusForeColor = Color.White
                        statusBackColor = Color.Blue
                End Select


                '/- job panel container
                Dim panelWidth As Integer = FlowLayoutPanel1.Width - 25
                Dim jobPanel As New Panel With {
                    .Width = panelWidth,
                    .AutoSize = False, ' fixed width
                    .BackColor = Color.LightBlue,
                    .Margin = New Padding(5),
                    .Padding = New Padding(5)
                }

                Dim labelWidth As Integer = 90
                Dim valueMaxWidth As Integer = panelWidth - labelWidth - 35
                Dim currentY As Integer = 10

                '/- title label
                Dim lblTitle As New Label With {
                    .Text = job.Title,
                    .Font = New Font("Segoe UI", 10, FontStyle.Bold),
                    .AutoSize = True,
                    .Location = New Point(10, currentY)
                }
                jobPanel.Controls.Add(lblTitle)
                currentY += lblTitle.Height + 40

                '/- function to add a row of label + value
                Dim addRow = Sub(labelText As String, valueText As String, foreColor As Color)
                                 Dim lbl As New Label With {
                                     .Text = labelText,
                                     .Font = New Font("Segoe UI", 9, FontStyle.Bold),
                                     .AutoSize = False,
                                     .Width = labelWidth,
                                     .Location = New Point(10, currentY)
                                 }
                                 jobPanel.Controls.Add(lbl)

                                 Dim val As New Label With {
                                     .Text = valueText,
                                     .Font = New Font("Segoe UI", 9, FontStyle.Regular),
                                     .AutoSize = False,
                                     .MaximumSize = New Size(valueMaxWidth, 0),
                                     .Width = valueMaxWidth,
                                     .Location = New Point(lbl.Right, currentY),
                                     .ForeColor = foreColor
                                 }
                                 val.AutoSize = True ' allow wrapping
                                 jobPanel.Controls.Add(val)

                                 currentY += val.Height + 20
                             End Sub

                '/- add rows
                addRow("From:", job.StartDate.ToLongDateString(), Color.Black)
                addRow("To:", job.EndDate.ToLongDateString(), Color.Black)
                addRow("Description:", job.Description, Color.Black)
                addRow("Status:", job.Status, statusForeColor)

                Dim lastLabel As Label = CType(jobPanel.Controls(jobPanel.Controls.Count - 1), Label)
                lastLabel.BackColor = statusBackColor
                lastLabel.Padding = New Padding(3)

                '/- auto adjust height if all the controls are added
                Dim maxBottom As Integer = 0
                For Each ctrl As Control In jobPanel.Controls
                    If ctrl.Bottom > maxBottom Then maxBottom = ctrl.Bottom
                Next
                jobPanel.Height = maxBottom + 10

                FlowLayoutPanel1.Controls.Add(jobPanel)
                FlowLayoutPanel1.Dock = DockStyle.Fill
                Label1.Visible = False
            Next
        Else
            Label1.Text = "May project ba? syempre wala. Hindi ka pa naglalagay ng project dito eh :v"
            Label1.Font = New Font("Segoe UI", 9, FontStyle.Italic)
            Me.Text = "Job(s) registered on: " & selectedDate.ToLongDateString
        End If
    End Sub
    Private Sub FlowLayoutPanel1_Resize(sender As Object, e As EventArgs) Handles FlowLayoutPanel1.Resize
        For Each ctrl As Control In FlowLayoutPanel1.Controls
            ctrl.Width = FlowLayoutPanel1.ClientSize.Width - 10
        Next
    End Sub

    Private Sub JobDetailWindow_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class