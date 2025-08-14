Public Class AddJobClass
    Public Shared Sub GetAddJobFunction()
        If Form1.DateTimePicker2.Value < Form1.DateTimePicker1.Value Or Form1.DateTimePicker1.Value > Form1.DateTimePicker2.Value Then
            MsgBox("From and To range should not be less than to each other.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table")
            Return
        End If

        Dim startDate As Date = Form1.DateTimePicker1.Value
        Dim endDate As Date = Form1.DateTimePicker2.Value
        Dim currentDate As Date = DateTime.Now

        Dim status As String = ""
        If currentDate < startDate Then
            status = "Upcoming"
        ElseIf currentDate >= startDate AndAlso currentDate <= endDate Then
            status = "Ongoing"
        ElseIf currentDate > endDate Then
            status = "Completed"
        End If

        Dim newJob As New JobEntry With {
                .Title = Form1.txtTitle.Text,
                .Description = Form1.txtDescription.Text,
                .StartDate = Form1.DateTimePicker1.Value.Date,
                .EndDate = Form1.DateTimePicker2.Value.Date,
                .BackColorHex = ColorTranslator.ToHtml(Form1.colorPicker.BackColor),
                .Status = status
                }

        Dim jobs = LoadJobs()
        jobs.Add(newJob)
        SaveJobs(jobs)

        MsgBox("Job saved!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "FMESD Time Table")

        Form1.GenerateCalendar(Date.Now)

        Dim result As MsgBoxResult = MsgBox("You haven't set a custom color for this job, do you want to continue?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Job Custom Color")
        If Form1.colorPicker.BackColor = Color.Empty Then
            '/- Bug in Yes option. SaveJobs(jobs) not working inside the if statement but the result variable for message box is working...
            '/- proceed for tomorrow
        End If
    End Sub

    Public Shared Sub ClearFields()
        If Form1.txtTitle.Text = "" And Form1.txtDescription.Text = "" Then
            Form1.lblStatus.Text = "Nothing to be clear. All fields are empty."
            Form1.lblStatus.ForeColor = Color.Green
            Form1.lblStatus.Font = New Font("Segoe UI", 9, FontStyle.Italic)
        Else
            Form1.txtTitle.Clear()
            Form1.txtDescription.Clear()
        End If
    End Sub

    Public Shared Sub EnableButton()
        Form1.Button1.Enabled = Not String.IsNullOrWhiteSpace(Form1.txtTitle.Text) AndAlso
                     Not String.IsNullOrWhiteSpace(Form1.txtDescription.Text)
    End Sub

    Public Shared Sub DTPHandler2(frm1 As Form1)
        frm1.DateTimePicker2.Format = DateTimePickerFormat.Long
        frm1.DateTimePicker2.CustomFormat = Nothing
    End Sub

    Public Shared Sub DTPHandler1(frm1 As Form1)
        frm1.DateTimePicker1.Format = DateTimePickerFormat.Long
        frm1.DateTimePicker1.CustomFormat = Nothing
    End Sub
    Public Shared Sub colorPickerHandler()
        If Form1.ColorDialog1.ShowDialog() = DialogResult.OK Then
            Form1.colorPicker.BackColor = Form1.ColorDialog1.Color
        End If
    End Sub
End Class
