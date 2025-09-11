Public Class JobDetailWindow
    Public departmentId As String

    Public Sub LoadJobsForDate(currentDate As Date)
        Dim departmentId As String = LicenseManager.GetDepartmentIdFromRegistry()

        If String.IsNullOrWhiteSpace(departmentId) Then
            MessageBox.Show("Department ID could not be loaded. Please re-assign your department or contact support.",
                            "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim jobsToday As List(Of JobEntry) = LoadJobsForDateFromDb(currentDate, departmentId)

        FlowLayoutPanel1.Controls.Clear()

        If jobsToday.Any() Then
            For Each job In jobsToday
                Dim status As String = job.Status

                Dim statusForeColor As Color
                Dim statusBackColor As Color

                Select Case status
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

                Dim panelWidth As Integer = FlowLayoutPanel1.Width - 25
                Dim jobPanel As New Panel With {
                    .Width = panelWidth,
                    .AutoSize = False,
                    .BackColor = Color.LightBlue,
                    .Margin = New Padding(5),
                    .Padding = New Padding(5)
                }

                Dim labelWidth As Integer = 90
                Dim valueMaxWidth As Integer = panelWidth - labelWidth - 35
                Dim currentY As Integer = 10

                Dim lblTitle As New Label With {
                    .Text = job.Title,
                    .Font = New Font("Aptos Display", 20, FontStyle.Bold),
                    .AutoSize = True,
                    .Location = New Point(10, currentY)
                }
                jobPanel.Controls.Add(lblTitle)
                currentY += lblTitle.Height + 40

                Dim addRow = Sub(labelText As String, valueText As String, foreColor As Color)
                                 Dim lbl As New Label With {
                                     .Text = labelText,
                                     .Font = New Font("Aptos Display", 11, FontStyle.Bold),
                                     .AutoSize = False,
                                     .Width = labelWidth,
                                     .Location = New Point(10, currentY)
                                 }
                                 jobPanel.Controls.Add(lbl)

                                 Dim val As New Label With {
                                     .Text = valueText,
                                     .Font = New Font("Aptos Display", 11, FontStyle.Regular),
                                     .AutoSize = False,
                                     .MaximumSize = New Size(valueMaxWidth, 0),
                                     .Width = valueMaxWidth,
                                     .Location = New Point(lbl.Right, currentY),
                                     .ForeColor = foreColor
                                 }
                                 val.AutoSize = True
                                 jobPanel.Controls.Add(val)

                                 currentY += val.Height + 20
                             End Sub

                addRow("From:", job.StartDate.ToLongDateString(), Color.Black)
                addRow("To:", job.EndDate.ToLongDateString() & " (Expected due)", Color.Black)
                addRow("Description:", job.Description, Color.Black)
                addRow("Status:", status.ToUpper(), statusForeColor)

                Dim lastLabel As Label = CType(jobPanel.Controls(jobPanel.Controls.Count - 1), Label)
                lastLabel.BackColor = statusBackColor
                lastLabel.Padding = New Padding(3)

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
            Me.Text = "Job(s) registered on: " & currentDate.ToLongDateString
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
