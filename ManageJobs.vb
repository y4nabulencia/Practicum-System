Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Newtonsoft.Json
Public Class ManageJobs
    Private jobsList As List(Of JobSystem.GetJob.JobEntry)

    Private Sub ClearJobDetails()
        ComboBox1.SelectedIndex = -1
        ComboBox1.Text = ""

        ' Clear all job detail labels
        Label9.Text = ""
        Label10.Text = ""
        Label11.Text = ""
        Label12.Text = ""
        RichTextBox1.Text = ""
    End Sub

    Private Sub EnableAllControls()
        '/- show all labels and controls
        Label4.Visible = True
        Label5.Visible = True
        Label6.Visible = True
        Label7.Visible = True
        Label8.Visible = True
        Label9.Visible = True
        Label10.Visible = True
        Label11.Visible = True
        Label12.Visible = True
        LinkLabel1.Visible = True
        LinkLabel2.Visible = True
        LinkLabel3.Visible = True
        LinkLabel4.Visible = True
        RichTextBox1.Visible = True
        lblFlagTo.Visible = True
        lblEndTo.Visible = True
        lblStartTo.Visible = True
        lblNameTo.Visible = True
        cmbBoxFlag.Visible = True
        dtp1.Visible = True
        dtp2.Visible = True
        txtName.Visible = True
        LineSeparator2.Visible = True
        LineSeparator3.Visible = True
        LineSeparator4.Visible = True
        LineSeparator5.Visible = True
    End Sub

    Private Sub DisableAllControls()
        '/- hide all labels and controls
        Label4.Visible = False
        Label5.Visible = False
        Label6.Visible = False
        Label7.Visible = False
        Label8.Visible = False
        Label9.Visible = False
        Label10.Visible = False
        Label11.Visible = False
        Label12.Visible = False
        LinkLabel1.Visible = False
        LinkLabel2.Visible = False
        LinkLabel3.Visible = False
        LinkLabel4.Visible = False
        RichTextBox1.Visible = False
        lblFlagTo.Visible = False
        lblEndTo.Visible = False
        lblStartTo.Visible = False
        lblNameTo.Visible = False
        cmbBoxFlag.Visible = False
        dtp1.Visible = False
        dtp2.Visible = False
        txtName.Visible = False
        LineSeparator2.Visible = False
        LineSeparator3.Visible = False
        LineSeparator4.Visible = False
        LineSeparator5.Visible = False
        txtName.Text = ""
        cmbBoxFlag.Text = ""
        lblNameTo.Checked = False
        lblStartTo.Checked = False
        lblEndTo.Checked = False
        lblFlagTo.Checked = False
    End Sub

    Private Sub LoadJobsCmb()
        If Not File.Exists("jobs.json") Then Exit Sub

        jobsList = JsonConvert.DeserializeObject(Of List(Of JobSystem.GetJob.JobEntry))(File.ReadAllText("jobs.json"))

        ComboBox1.Items.Clear()
        For Each job In jobsList
            ComboBox1.Items.Add($"{job.Title} | {job.StartDate.ToLongDateString}")
        Next
    End Sub
    Private Sub ManageJobs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadJobsCmb()
        DisableAllControls()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex = -1 Then Exit Sub

        Dim selectedJob As JobSystem.GetJob.JobEntry = jobsList(ComboBox1.SelectedIndex)
        Label9.Text = selectedJob.Title
        Label10.Text = selectedJob.StartDate.ToLongDateString()
        Label11.Text = selectedJob.EndDate.ToLongDateString()
        Label12.Text = selectedJob.Status
        RichTextBox1.Text = selectedJob.Description

        If Label12.Text = "Upcoming" Then
            Label12.ForeColor = Color.White
            Label12.BackColor = Color.Red
        End If

        If Label12.Text = "Ongoing" Then
            Label12.ForeColor = Color.White
            Label12.BackColor = Color.Blue
        End If

        If Label12.Text = "Completed" Then
            Label12.ForeColor = Color.White
            Label12.BackColor = Color.Green
        End If

        EnableAllControls()
    End Sub

    '/- checkbox tick change
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles lblFlagTo.CheckedChanged
        If lblFlagTo.Checked = True Then
            cmbBoxFlag.Enabled = True
            LinkLabel4.Enabled = True
        ElseIf lblFlagTo.Checked = False Then
            cmbBoxFlag.Enabled = False
            cmbBoxFlag.Text = ""
            LinkLabel4.Enabled = False
        End If
    End Sub
    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles lblEndTo.CheckedChanged
        If lblEndTo.Checked = True Then
            dtp2.Enabled = True
            LinkLabel3.Enabled = True
        ElseIf lblEndTo.Checked = False Then
            dtp2.Enabled = False
            LinkLabel3.Enabled = False
        End If
    End Sub
    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles lblStartTo.CheckedChanged
        If lblStartTo.Checked = True Then
            dtp1.Enabled = True
            LinkLabel2.Enabled = True
        ElseIf lblStartTo.Checked = False Then
            dtp1.Enabled = False
            LinkLabel2.Enabled = False
        End If
    End Sub
    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles lblNameTo.CheckedChanged
        If lblNameTo.Checked = True Then
            txtName.Enabled = True
        ElseIf lblNameTo.Checked = False Then
            txtName.Enabled = False
            txtName.Text = ""
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged
        LinkLabel1.Enabled = Not String.IsNullOrWhiteSpace(txtName.Text)
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a job to update.")
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please enter a new job title.")
            Exit Sub
        End If

        UpdateJobTitle(ComboBox1.SelectedIndex, txtName.Text)
        LoadJobsCmb()
        ClearJobDetails()
        DisableAllControls()
    End Sub
    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a job to update.")
            Exit Sub
        End If

        If JobManagerModule.UpdateJobStartDate(ComboBox1.SelectedIndex, dtp1.Value) Then
            ' Refresh ComboBox
            LoadJobsCmb()
            ClearJobDetails()
            DisableAllControls()
        End If
    End Sub

    Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a job to update.")
            Exit Sub
        End If

        ' Save updated date
        JobManagerModule.UpdateJobEndDate(ComboBox1.SelectedIndex, dtp2.Value)

        ' Reload jobs from file
        Dim jobs As List(Of JobSystem.GetJob.JobEntry) = JsonConvert.DeserializeObject(Of List(Of JobSystem.GetJob.JobEntry))(File.ReadAllText("jobs.json"))
        Dim updatedJob = jobs(ComboBox1.SelectedIndex)

        ' Refresh ComboBox
        LoadJobsCmb()
        ClearJobDetails()
        DisableAllControls()
    End Sub


    '/- Button1.Enabled = Not String.IsNullOrWhiteSpace(txtTitle.Text) AndAlso Not String.IsNullOrWhiteSpace(txtDescription.Text)


End Class