Imports System.Runtime.Serialization
Imports fmesd_cl

Public Class JobForm
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'If String.IsNullOrWhiteSpace(txtTitle.Text) Then
        '    MsgBox("Job Title is required.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table")
        '    Return
        'End If

        If DateTimePicker2.Value < DateTimePicker1.Value Or DateTimePicker1.Value > DateTimePicker2.Value Then
            MsgBox("From and To range should not be less than to each other.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table")
            Return
        End If

        Dim startDate As Date = DateTimePicker1.Value
        Dim endDate As Date = DateTimePicker2.Value
        Dim currentDate As Date = DateTime.Now

        Dim status As String = ""
        If currentDate < startDate Then
            status = "Upcoming"
        ElseIf currentDate >= startDate AndAlso currentDate <= endDate Then
            status = "Ongoing"
        ElseIf currentDate > endDate Then
            status = "Completed"
        End If

        Dim newJob As New JobSystem.GetJob.JobEntry With {
                .Title = txtTitle.Text,
                .Description = txtDescription.Text,
                .StartDate = DateTimePicker1.Value.Date,
                .EndDate = DateTimePicker2.Value.Date,
                .BackColorHex = ColorTranslator.ToHtml(colorPicker.BackColor),
                .Status = status
                }

        Dim jobs = LoadJobs()
        jobs.Add(newJob)
        SaveJobs(jobs)

        MsgBox("Job saved!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "FMESD Time Table")

        Form1.GenerateCalendar(Date.Now)

        Dim result As MsgBoxResult = MsgBox("You haven't set a custom color for this job, do you want to continue?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Job Custom Color")
        If colorPicker.BackColor = Color.Empty Then
            '/- Bug in Yes option. SaveJobs(jobs) not working inside the if statement but the result variable for message box is working...
            '/- proceed for tomorrow
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If txtTitle.Text = "" And txtDescription.Text = "" Then
            lblFillStatus.Text = "Nothing to be clear. All fields are empty."
            lblFillStatus.ForeColor = Color.Green
            lblFillStatus.Font = New Font("Segoe UI", 9, FontStyle.Italic)
        Else
            txtTitle.Clear()
            txtDescription.Clear()
        End If
    End Sub

    Private Sub JobForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Button1.Enabled = False

        DateTimePicker2.Format = DateTimePickerFormat.Custom
        DateTimePicker2.CustomFormat = " "

        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = " "

    End Sub

    Private Sub txtTitle_TextChanged(sender As Object, e As EventArgs) Handles txtTitle.TextChanged, txtDescription.TextChanged
        Button1.Enabled = Not String.IsNullOrWhiteSpace(txtTitle.Text) AndAlso Not String.IsNullOrWhiteSpace(txtDescription.Text)
    End Sub

    Private Sub DateTimePicker2_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker2.ValueChanged
        DateTimePicker2.Format = DateTimePickerFormat.Long
        DateTimePicker2.CustomFormat = Nothing
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        DateTimePicker1.Format = DateTimePickerFormat.Long
        DateTimePicker1.CustomFormat = Nothing
    End Sub

    Private Sub Panel1_Click(sender As Object, e As EventArgs) Handles colorPicker.Click
        If ColorDialog1.ShowDialog() = DialogResult.OK Then
            colorPicker.BackColor = ColorDialog1.Color
        End If
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class