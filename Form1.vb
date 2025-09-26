Imports System.Runtime.InteropServices
Public Class Form1

    Public isSignOut As Boolean = False
    Public isRestarting As Boolean = False

    Private jobsCache As List(Of JobEntry)
    Public _departmentId As String
    Public _departmentName As String
    Public _username As String = LicenseManager.GetUsernameFromRegistry()

    Private currentDate As DateTime = DateTime.Today
    Private selectedDate As Date = Date.MinValue
    Private jobDescription As New Dictionary(Of DateTime, String)

    Public Shared TrialExpired As Boolean = False
    Public Shared LimitPerClick As Integer

    Public isNotActivated As Boolean = False

    ' Centralized restart logic
    Public Shared Sub RestartApp()
        LicenseManager.ClearUserSession()
        Application.Restart()
        Environment.Exit(0)
    End Sub

    <DllImport("user32.dll", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub

    <DllImport("user32.dll", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(hWnd As IntPtr, wMsg As Integer, wParam As Integer, lParam As Integer)
    End Sub

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2
    Private Sub DragForm()
        ReleaseCapture()
        SendMessage(Me.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
    End Sub
    Private Function LoadJobs() As List(Of JobEntry)
        If String.IsNullOrWhiteSpace(_departmentId) Then
            _departmentId = LicenseManager.GetDepartmentIdFromRegistry()

            If String.IsNullOrWhiteSpace(_departmentId) Then
                MessageBox.Show("Department ID could not be loaded. Please re-assign your department or contact support.",
                            "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
                Return New List(Of JobEntry)()
            End If
        End If

        Dim deptId As Integer = Convert.ToInt32(_departmentId)
        Return JobManagerModule.LoadJobs(deptId)
    End Function
    Private Async Function LoadJobsAsync() As Task(Of List(Of JobEntry))
        Return Await Task.Run(Function()
                                  Dim jobs = LoadJobs()
                                  Dim today As Date = Date.Today
                                  For Each job In jobs
                                      job.Status = GetJobStatus(job, today)
                                  Next
                                  Return jobs
                              End Function)
    End Function
    Private Function GetContrastColor(bg As Color) As Color
        Dim brightness As Double = (0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B)

        If brightness < 128 Then
            Return Color.White
        Else
            Return Color.Black
        End If
    End Function


    Public Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        GenerateCalendar(currentDate)
    End Sub

    Public Class FormHandlers
        Public Shared Sub EnableButton(btn As Button, txtTitle As TextBox, txtDescription As TextBox)
            btn.Enabled = Not String.IsNullOrWhiteSpace(txtTitle.Text) AndAlso
                          Not String.IsNullOrWhiteSpace(txtDescription.Text)
        End Sub

        Public Shared Sub DTPHandler2(dtp As DateTimePicker)
            dtp.Format = DateTimePickerFormat.Long
            dtp.CustomFormat = Nothing
        End Sub

        Public Shared Sub DTPHandler1(dtp As DateTimePicker)
            dtp.Format = DateTimePickerFormat.Long
            dtp.CustomFormat = Nothing
        End Sub

        Public Shared Sub ColorPickerHandler(colorDialog As ColorDialog, colorBox As Control)
            If colorDialog.ShowDialog() = DialogResult.OK Then
                colorBox.BackColor = colorDialog.Color
            End If
        End Sub

        Public Shared Sub ClearFields(btn As Button, txtTitle As TextBox, txtDescription As TextBox, lblStats As Label)
            If txtTitle.Text = "" And Form1.txtDescription.Text = "" Then
                lblStats.Text = "Nothing to be clear. All fields are empty."
                lblStats.ForeColor = Color.Green
                lblStats.Font = New Font("Segoe UI", 9, FontStyle.Italic)
            Else
                txtTitle.Clear()
                txtDescription.Clear()
            End If
        End Sub
    End Class
    Public Sub GenerateCalendar(startDate As Date)
        Dim jobs As List(Of JobEntry)
        Try
            jobs = LoadJobs()
        Catch ex As Exception
            MessageBox.Show("Error loading jobs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        Dim today As Date = Date.Today
        For Each job In jobs
            job.Status = GetJobStatus(job, today)
        Next

        ' group jobs by date
        Dim jobsByDate As New Dictionary(Of Date, List(Of JobEntry))
        For Each job In jobs
            Dim totalDays As Integer = (job.EndDate.Date - job.StartDate.Date).Days
            For i As Integer = 0 To totalDays
                Dim d As Date = job.StartDate.Date.AddDays(i)
                If Not jobsByDate.ContainsKey(d) Then
                    jobsByDate.Add(d, New List(Of JobEntry))
                End If
                jobsByDate(d).Add(job)
            Next
        Next

        pnlCalendar.SuspendLayout()
        pnlCalendar.Controls.Clear()

        ' fixed values
        Dim columns As Integer = 7
        Dim tileMargin As Integer = 5
        Dim headerHeight As Integer = 45

        ' figure out how many rows we need
        Dim firstDayOfMonth As New Date(startDate.Year, startDate.Month, 1)
        Dim daysInMonth As Integer = Date.DaysInMonth(startDate.Year, startDate.Month)
        Dim startDayOfWeek As Integer = CInt(firstDayOfMonth.DayOfWeek)
        Dim cellsNeeded As Integer = startDayOfWeek + daysInMonth
        Dim rows As Integer = CInt(Math.Ceiling(cellsNeeded / columns))

        ' tile sizes so they fill the panel
        Dim availableWidth As Integer = pnlCalendar.ClientSize.Width - (tileMargin * (columns + 1))
        Dim tileWidth As Integer = Math.Max(50, (availableWidth \ columns))
        Dim availableHeight As Integer = pnlCalendar.ClientSize.Height - headerHeight - (tileMargin * (rows + 1))
        Dim tileHeight As Integer = Math.Max(50, (availableHeight \ rows))

        ' header labels
        Dim daysOfWeek = {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"}
        For i = 0 To 6
            Dim headerLabel As New Label With {
            .Text = daysOfWeek(i),
            .Width = tileWidth,
            .Height = headerHeight,
            .Left = (tileWidth + tileMargin) * i + tileMargin,
            .Top = 0,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Aptos Display", 12, FontStyle.Bold),
            .BackColor = Color.LightGray,
            .BorderStyle = BorderStyle.FixedSingle
        }
            pnlCalendar.Controls.Add(headerLabel)
        Next

        ' day tiles
        Dim currentCol As Integer = startDayOfWeek
        Dim rowY As Integer = headerHeight + tileMargin
        For day = 1 To daysInMonth
            Dim currentDate As New Date(startDate.Year, startDate.Month, day)
            Dim jobsToday As List(Of JobEntry) =
            If(jobsByDate.ContainsKey(currentDate.Date), jobsByDate(currentDate.Date), New List(Of JobEntry))

            Dim tilePanel As New Panel With {
            .Width = tileWidth,
            .Height = tileHeight,
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = If(jobsToday.Any(), Color.Azure, Color.White),
            .Font = New Font("Aptos Display", 10, FontStyle.Regular),
            .Left = (tileWidth + tileMargin) * currentCol + tileMargin,
            .Top = rowY,
            .Tag = currentDate
        }

            Dim lblDay As New Label With {
            .Text = day.ToString(),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .AutoSize = False,
            .Location = New Point(5, 5),
            .ForeColor = Color.Black,
            .BackColor = Color.Transparent,
            .Tag = currentDate
        }
            AddHandler lblDay.Click, AddressOf Tile_Click
            tilePanel.Controls.Add(lblDay)

            ' jobs list
            If jobsToday.Any() Then
                Dim jobsContainer As New FlowLayoutPanel With {
                .Location = New Point(5, lblDay.Bottom + 2),
                .Size = New Size(tileWidth - 10, tileHeight - lblDay.Bottom - 7),
                .AutoScroll = True,
                .FlowDirection = FlowDirection.TopDown,
                .WrapContents = False,
                .BackColor = Color.Transparent,
                .Tag = currentDate
            }

                Dim sampleJobHeight As Integer = 0
                If jobsToday.Count > 0 Then
                    Dim sampleJob = jobsToday(0)
                    Dim backColor As Color = Color.LightPink
                    If Not String.IsNullOrEmpty(sampleJob.BackColorHex) Then
                        Try
                            backColor = ColorTranslator.FromHtml(sampleJob.BackColorHex)
                        Catch
                            backColor = Color.LightPink
                        End Try
                    End If
                    Dim sampleLabel As New Label With {
                    .Text = "• " & sampleJob.Title & Environment.NewLine & "Status: " & sampleJob.Status.ToUpper(),
                    .Font = New Font("Aptos Display", 9.5, FontStyle.Regular)
                }
                    sampleJobHeight = TextRenderer.MeasureText(sampleLabel.Text, sampleLabel.Font, sampleLabel.MaximumSize).Height + 6
                End If

                Dim availableJobHeight As Integer = jobsContainer.Height
                Dim maxJobsToShow As Integer = If(sampleJobHeight > 0, Math.Max(1, availableJobHeight \ (sampleJobHeight + 2)), 0)

                For i As Integer = 0 To Math.Min(jobsToday.Count - 1, maxJobsToShow - 1)
                    Dim job = jobsToday(i)
                    Dim status As String = job.Status

                    Dim backColor As Color = Color.LightPink
                    If Not String.IsNullOrEmpty(job.BackColorHex) Then
                        Try
                            backColor = ColorTranslator.FromHtml(job.BackColorHex)
                        Catch
                            backColor = Color.LightPink
                        End Try
                    End If

                    Dim jobLabel As New Label With {
                    .Text = "• " & job.Title & Environment.NewLine & "Status: " & status.ToUpper(),
                    .Font = New Font("Aptos Display", 9.5, FontStyle.Regular),
                    .Margin = New Padding(0, 0, 0, 2),
                    .BackColor = backColor,
                    .ForeColor = GetContrastColor(backColor),
                    .BorderStyle = BorderStyle.FixedSingle,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Tag = currentDate
                }
                    jobLabel.Height = TextRenderer.MeasureText(jobLabel.Text, jobLabel.Font, jobLabel.MaximumSize).Height + 6
                    jobLabel.Width = jobsContainer.Width - 10
                    jobsContainer.Controls.Add(jobLabel)
                    AddHandler jobLabel.Click, AddressOf Tile_Click
                Next

                If jobsToday.Count > maxJobsToShow Then
                    Dim moreLabel As New Label With {
                    .Text = $"+{jobsToday.Count - maxJobsToShow} more project...",
                    .Font = New Font("Aptos Display", 9, FontStyle.Italic),
                    .Size = New Size(jobsContainer.Width, 20),
                    .Margin = New Padding(0),
                    .BackColor = Color.Transparent,
                    .ForeColor = Color.Gray,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Tag = currentDate
                }
                    jobsContainer.Controls.Add(moreLabel)
                    AddHandler moreLabel.Click, AddressOf Tile_Click
                End If

                tilePanel.Controls.Add(jobsContainer)
            End If

            AddHandler tilePanel.Click, AddressOf Tile_Click
            pnlCalendar.Controls.Add(tilePanel)

            currentCol += 1
            If currentCol >= columns Then
                currentCol = 0
                rowY += tileHeight + tileMargin
            End If
        Next

        pnlCalendar.AutoScroll = False  ' no scrolling needed
        pnlCalendar.ResumeLayout()
    End Sub
    Private Sub Tile_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs)
        If e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.Right Then
            e.IsInputKey = True
        End If
    End Sub

    Private resizeTimer As New Timer With {.Interval = 200}
    Private Sub LoadJobCmb()
        jobsList = LoadJobs()
        ComboBox2.Items.Clear()
        cmbLoadManage.Items.Clear()
        For Each job In jobsList
            ComboBox2.Items.Add($"{job.Title} | {job.StartDate.ToLongDateString}")
            cmbLoadManage.Items.Add($"{job.Title} | {job.StartDate.ToLongDateString}")
        Next
    End Sub

    Private Sub LoadRecords()
        dgvRecords.Rows.Clear()
        Dim jobs As List(Of JobEntry) = LoadJobs()
        Dim counter As Integer = 1

        For Each job In jobs
            Dim status As String = GetJobStatus(job, Date.Today)
            dgvRecords.Rows.Add(counter, job.Title, job.StartDate.ToLongDateString, job.EndDate.ToLongDateString, status)
            counter += 1
        Next

        For Each row As DataGridViewRow In dgvRecords.Rows
            If Not row.IsNewRow Then
                Dim statusText As String = row.Cells("Column5").Value.ToString()
                Select Case statusText
                    Case "Upcoming" : row.Cells("Column5").Style.ForeColor = Color.Red
                    Case "Ongoing" : row.Cells("Column5").Style.ForeColor = Color.Blue
                    Case "Completed" : row.Cells("Column5").Style.ForeColor = Color.Green
                End Select
            End If
        Next

        dgvRecords.Columns("Column5").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvRecords.Columns("Column5").HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Private Sub ReloadRecords()
        dgvRecords.Rows.Clear()
        LoadRecords()
    End Sub

    Private Sub btnIcon()
        With BorderlessButton1
            .Text = "    ADD PROJECT"
            .Image = My.Resources.ic_addjob_white
            .ImageAlign = ContentAlignment.MiddleLeft
            .TextAlign = ContentAlignment.MiddleCenter
            .TextImageRelation = TextImageRelation.ImageBeforeText

            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .ForeColor = Color.White
            .Font = New Font("Aptos Display", 11, FontStyle.Bold)
            .Padding = New Padding(12, 0, 0, 0) ' pushes content inward
        End With

        With BorderlessButton2
            .Text = "    DELETE PROJECT"
            .Image = My.Resources.ic_deletejob_white
            .ImageAlign = ContentAlignment.MiddleLeft
            .TextAlign = ContentAlignment.MiddleCenter
            .TextImageRelation = TextImageRelation.ImageBeforeText

            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .ForeColor = Color.White
            .Font = New Font("Aptos Display", 11, FontStyle.Bold)
            .Padding = New Padding(12, 0, 0, 0) ' pushes content inward
        End With

        With BorderlessButton3
            .Text = "   CUSTOMIZE RECORDS"
            .Image = My.Resources.ic_manage_white
            .ImageAlign = ContentAlignment.MiddleLeft
            .TextAlign = ContentAlignment.MiddleCenter
            .TextImageRelation = TextImageRelation.ImageBeforeText

            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .ForeColor = Color.White
            .Font = New Font("Aptos Display", 11, FontStyle.Bold)
            .Padding = New Padding(12, 0, 0, 0) ' pushes content inward
        End With

        With BorderlessButton4
            .Text = "   HISTORY"
            .Image = My.Resources.ic_records_white1
            .ImageAlign = ContentAlignment.MiddleLeft
            .TextAlign = ContentAlignment.MiddleCenter
            .TextImageRelation = TextImageRelation.ImageBeforeText

            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .ForeColor = Color.White
            .Font = New Font("Aptos Display", 11, FontStyle.Bold)
            .Padding = New Padding(12, 0, 0, 0) ' pushes content inward
        End With

    End Sub
    Public marqueeX As Integer
    Public marqueeText As String
    Public marqueeFont As New Font("Aptos Display", 11, FontStyle.Regular)

    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim username As String = LicenseManager.GetUsernameFromRegistry()

        _departmentId = LicenseManager.GetDepartmentIdFromRegistry()
        _departmentName = LicenseManager.GetDepartmentFromRegistry()

        If String.IsNullOrWhiteSpace(_departmentId) OrElse
       String.IsNullOrWhiteSpace(_departmentName) OrElse
       String.IsNullOrWhiteSpace(_username) Then

            MessageBox.Show("Unable to load license information. Please re-activate your copy.",
                        "License Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
            Return
        End If

        pnlCalendar.Visible = True
        lblLoading.Visible = True

        jobsCache = Await LoadJobsAsync()
        lblLoading.Visible = False

        If isNotActivated = False Then
            Me.Text = _departmentName.ToUpper() & " Timetable System: Dashboard - Trial version"
            Label5.Text = "Version 1.5 - Trial version"
            ToolStripStatusLabel7.Text = "THIS PRODUCT IS SUBJECT TO EXPIRES IN: " & (3 - (Date.Now - Date.Parse(LicenseManager.GetTrialInstallDate())).Days) & " DAY(s).  /"
            ToolStripStatusLabel8.Visible = True
            ToolStripStatusLabel8.Text = "REGISTER MY PRODUCT"
        Else
            Me.Text = _departmentName.ToUpper() & " Timetable System: Dashboard - Full version"
            Label5.Text = "Version 1.5 - Full version"
            ToolStripStatusLabel7.Visible = False
            ToolStripStatusLabel8.Visible = False
        End If

        Me.KeyPreview = True
        currentDate = Date.Today

        ComboBox1.Items.Clear()
        For yr As Integer = DateTime.Today.Year To 9999
            ComboBox1.Items.Add(yr)
        Next
        ComboBox1.SelectedItem = DateTime.Today.Year

        Button1.Enabled = False

        DateTimePicker2.Format = DateTimePickerFormat.Custom
        DateTimePicker2.CustomFormat = " "

        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = " "

        LimitPerClick = LicenseManager.GetTrialJobCount()

        'marqueeeffect
        AddHandler StatusStrip2.Paint, AddressOf StatusStrip2_Paint

        marqueeX = StatusStrip2.Width
        Timer1.Interval = 10
        Timer1.Start()

        GenerateCalendar(currentDate)
        LoadJobCmb()
        DisableAllControls()
        LoadRecords()
        btnIcon()
    End Sub
    Private Sub StatusStrip2_Paint(sender As Object, e As PaintEventArgs)
        TextRenderer.DrawText(e.Graphics, marqueeText, marqueeFont, New Point(marqueeX, 2), Color.Black)
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        marqueeX -= 1
        Dim textWidth As Integer = TextRenderer.MeasureText(marqueeText, marqueeFont).Width
        If marqueeX + textWidth < 0 Then
            marqueeX = StatusStrip2.Width
        End If
        StatusStrip2.Invalidate() ' forces redraw
    End Sub

    Private Sub Tile_Click(sender As Object, e As EventArgs)
        Dim clickedPanel As Panel
        If TypeOf sender Is Label Then
            clickedPanel = CType(DirectCast(sender, Label).Parent, Panel)
        ElseIf TypeOf sender Is Panel Then
            clickedPanel = CType(sender, Panel)
        Else
            Return
        End If

        selectedDate = CType(clickedPanel.Tag, Date)
        Dim jobwindow As New JobDetailWindow()
        jobwindow.Text = "Job(s) registered on: " & selectedDate.ToLongDateString()
        jobwindow.LoadJobsForDate(selectedDate)
        jobwindow.ShowDialog()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim selectedYear As Integer = ComboBox1.SelectedItem
        currentDate = New Date(selectedYear, currentDate.Month, 1)
        UpdateCalendar()
    End Sub

    Private Sub ComboBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            TryUpdateCalendar()
        End If
    End Sub

    Private Sub UpdateCalendar()
        If Not ComboBox1.Items.Contains(currentDate.Year) Then
            ComboBox1.Items.Add(currentDate.Year)
        End If
        ComboBox1.SelectedItem = currentDate.Year
        lblMonth.Text = currentDate.ToString("MMMM, yyyy")
        GenerateCalendar(currentDate)
    End Sub

    Private Sub TryUpdateCalendar()
        Dim input As String = ComboBox1.Text.Trim()
        Dim y As Integer
        If Integer.TryParse(input, y) AndAlso y >= 1 AndAlso y <= 9999 Then
            currentDate = New Date(y, currentDate.Month, 1)
            UpdateCalendar()
        Else
            MsgBox("Please enter a valid year between 1 to 9999", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly)
            ComboBox1.SelectedItem = currentDate.Year
        End If
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Right
                currentDate = currentDate.AddMonths(1)
                UpdateCalendar()
                e.Handled = True
            Case Keys.Left
                currentDate = currentDate.AddMonths(-1)
                UpdateCalendar()
                e.Handled = True
            Case Keys.Up
                currentDate = currentDate.AddYears(1)
                UpdateCalendar()
                e.Handled = True
            Case Keys.Down
                currentDate = currentDate.AddYears(-1)
                UpdateCalendar()
                e.Handled = True
        End Select
    End Sub

    Private Sub BorderlessButton1_MouseClick(sender As Object, e As EventArgs) Handles BorderlessButton1.Click
        LoadJobCmb()
        pnlAdd.BringToFront()

        'btnIcon helper call
        BorderlessButton1.Image = My.Resources.ic_addjob
        BorderlessButton2.Image = My.Resources.ic_deletejob_white
        BorderlessButton3.Image = My.Resources.ic_manage_white
        BorderlessButton4.Image = My.Resources.ic_records_white1

        BorderlessButton1.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton1.ForeColor = Color.FromArgb(31, 31, 31)
        BorderlessButton2.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton2.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton3.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton3.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton4.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton4.BackColor = Color.FromArgb(37, 100, 201)
    End Sub

    Private Sub BorderlessButton2_Click(sender As Object, e As EventArgs) Handles BorderlessButton2.Click
        LoadJobCmb()
        pnlDelete.BringToFront()

        'btnIcon helper call
        BorderlessButton1.Image = My.Resources.ic_addjob_white
        BorderlessButton2.Image = My.Resources.ic_deletejob
        BorderlessButton3.Image = My.Resources.ic_manage_white
        BorderlessButton4.Image = My.Resources.ic_records_white1

        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton1.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton2.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton2.ForeColor = Color.FromArgb(31, 31, 31)
        BorderlessButton3.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton3.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton4.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton4.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub BorderlessButton3_Click(sender As Object, e As EventArgs) Handles BorderlessButton3.Click
        pnlManage.BringToFront()

        'btnIcon helper call
        BorderlessButton1.Image = My.Resources.ic_addjob_white
        BorderlessButton2.Image = My.Resources.ic_deletejob_white
        BorderlessButton3.Image = My.Resources.ic_manage
        BorderlessButton4.Image = My.Resources.ic_records_white1

        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton1.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton2.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton2.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton3.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton3.ForeColor = Color.FromArgb(31, 31, 31)
        BorderlessButton4.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton4.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub BorderlessButton4_Click(sender As Object, e As EventArgs) Handles BorderlessButton4.Click
        ReloadRecords()
        pnlProjects.BringToFront()

        'btnIcon helper call
        BorderlessButton1.Image = My.Resources.ic_addjob_white
        BorderlessButton2.Image = My.Resources.ic_deletejob_white
        BorderlessButton3.Image = My.Resources.ic_manage_white
        BorderlessButton4.Image = My.Resources.ic_records1

        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton1.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton2.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton2.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton3.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton3.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton4.ForeColor = Color.FromArgb(31, 31, 31)
        BorderlessButton4.BackColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub Panel1_Click(sender As Object, e As EventArgs) Handles Panel1.Click, Label3.Click, Label4.Click
        pnlCalendar.BringToFront()
        GenerateCalendar(currentDate)

        'btnIcon helper call
        BorderlessButton1.Image = My.Resources.ic_addjob_white
        BorderlessButton2.Image = My.Resources.ic_deletejob_white
        BorderlessButton3.Image = My.Resources.ic_manage_white
        BorderlessButton4.Image = My.Resources.ic_records_white1

        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton1.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton2.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton2.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton3.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton3.ForeColor = Color.FromArgb(255, 255, 255)
        BorderlessButton4.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton4.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TrialExpired AndAlso LimitPerClick >= 5 Then
            MessageBox.Show("Trial expired. You can only add up to 5 jobs in trial version. Please activate for unlimited addition of jobs or projects.",
                        "Trial Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim jobTitle = txtTitle.Text
        Dim jobDescription = txtDescription.Text
        Dim jobStart = DateTimePicker1.Value
        Dim jobEnd = DateTimePicker2.Value
        Dim colorHex = ColorTranslator.ToHtml(colorPicker.BackColor)

        If colorPicker.BackColor = Color.Empty OrElse colorPicker.BackColor = SystemColors.Control Then
            Dim result As DialogResult = MsgBox("You haven't pick color for this job, do you want to proceed?", MessageBoxButtons.YesNo + MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                GetJob.AddJob(jobTitle, jobDescription, jobStart, jobEnd, colorHex, _departmentId, AddressOf GenerateCalendar)
            End If
        Else
            GetJob.AddJob(jobTitle, jobDescription, jobStart, jobEnd, colorHex, _departmentId, AddressOf GenerateCalendar)
        End If
        ' Increment and save count securely
        If TrialExpired Then
            LimitPerClick += 1
            LicenseManager.SaveTrialJobCount(LimitPerClick)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If txtTitle.Text = "" And txtDescription.Text = "" Then
            lblStatus.Text = "Nothing to be clear. All fields are empty."
            lblStatus.ForeColor = Color.Green
            lblStatus.Font = New Font("Segoe UI", 9, FontStyle.Italic)
        Else
            txtTitle.Clear()
            txtDescription.Clear()
        End If
    End Sub

    Private Sub txtTitle_TextChanged(sender As Object, e As EventArgs) Handles txtTitle.TextChanged, txtDescription.TextChanged
        Button1.Enabled = Not String.IsNullOrWhiteSpace(txtTitle.Text) AndAlso
                          Not String.IsNullOrWhiteSpace(txtDescription.Text)
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        DateTimePicker1.Format = DateTimePickerFormat.Long
        DateTimePicker1.CustomFormat = Nothing
    End Sub

    Private Sub DateTimePicker2_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker2.ValueChanged
        DateTimePicker2.Format = DateTimePickerFormat.Long
        DateTimePicker2.CustomFormat = Nothing
    End Sub

    Private Sub colorPicker_Click(sender As Object, e As EventArgs) Handles colorPicker.Click
        If ColorDialog1.ShowDialog = DialogResult.OK Then
            colorPicker.BackColor = ColorDialog1.Color
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ComboBox2.SelectedItem Is Nothing Then
            MsgBox("Please select a job from the list to delete.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table System")
            Return
        End If

        Dim selectedText As String = ComboBox2.SelectedItem.ToString()
        Dim parts = selectedText.Split("|"c)
        If parts.Length < 2 Then
            MsgBox("Invalid selection format.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table System")
            Return
        End If

        Dim title As String = parts(0).Trim()
        Dim startDate As Date
        If Not Date.TryParse(parts(1).Trim(), startDate) Then
            MsgBox("Invalid date format.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table System")
            Return
        End If

        Dim result As DialogResult =
            MsgBox($"Do you really want to delete the job '{title}' starting on {startDate.ToShortDateString()}?",
                   MsgBoxStyle.YesNo + MsgBoxStyle.Question, "FMESD Time Table System")

        If result = DialogResult.Yes Then
            DeleteJob(title, startDate, _departmentId)

            delStatus.Text = $"Job '{title}' starting on {startDate.ToShortDateString()} has been deleted successfully."
            delStatus.Visible = True
            delStatus.ForeColor = Color.White
            delStatus.BackColor = Color.Green
            fadeTimer.Start()

            LoadJobCmb()
            ComboBox2.SelectedIndex = -1
            GenerateCalendar(currentDate)
        End If
    End Sub

    Private WithEvents fadeTimer As New Timer With {.Interval = 10000}
    Private Sub fadeTimer_Tick(sendar As Object, e As EventArgs) Handles fadeTimer.Tick
        fadeTimer.Stop()
        delStatus.Visible = False
    End Sub

    Private Sub ClearJobDetails()
        cmbLoadManage.SelectedIndex = -1
        cmbLoadManage.Text = ""
        Label24.Text = ""
        Label25.Text = ""
        Label26.Text = ""
        Label27.Text = ""
        txtDesc.Text = ""
    End Sub

    Private Sub EnableAllControls()
        Label28.Visible = True
        Label29.Visible = True
        Label30.Visible = True
        Label31.Visible = True
        Label32.Visible = True
        Label24.Visible = True
        Label25.Visible = True
        Label26.Visible = True
        Label27.Visible = True
        LinkLabel1.Visible = True
        LinkLabel2.Visible = True
        LinkLabel3.Visible = True
        LinkLabel4.Visible = True
        lblDesc.Visible = True
        txtDesc.Visible = True
        lblFlagTo.Visible = True
        lblEndTo.Visible = True
        lblStartTo.Visible = True
        lblNameTo.Visible = True
        LinkLabel1.Visible = True
        cbDesc.Visible = True
        cmbBoxFlag.Visible = True
        dtp1.Visible = True
        dtp2.Visible = True
        txtName.Visible = True
    End Sub

    Private Sub DisableAllControls()
        Label28.Visible = False
        Label29.Visible = False
        Label30.Visible = False
        Label31.Visible = False
        Label32.Visible = False
        Label24.Visible = False
        Label25.Visible = False
        Label26.Visible = False
        Label27.Visible = False
        LinkLabel1.Visible = False
        LinkLabel2.Visible = False
        LinkLabel3.Visible = False
        LinkLabel4.Visible = False
        lblDesc.Visible = False
        txtDesc.Visible = False
        lblFlagTo.Visible = False
        lblEndTo.Visible = False
        lblStartTo.Visible = False
        lblNameTo.Visible = False
        cbDesc.Visible = False
        cmbBoxFlag.Visible = False
        dtp1.Visible = False
        dtp2.Visible = False
        txtName.Visible = False
        txtName.Text = ""
        cmbBoxFlag.Text = ""
        lblNameTo.Checked = False
        lblStartTo.Checked = False
        lblEndTo.Checked = False
        lblFlagTo.Checked = False
    End Sub

    Private jobsList As List(Of JobEntry)

    Private Sub cmbLoadManage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLoadManage.SelectedIndexChanged
        If cmbLoadManage.SelectedIndex = -1 Then Exit Sub

        Dim selectedJob As JobEntry = jobsList(cmbLoadManage.SelectedIndex)
        Label27.Text = selectedJob.Title
        Label26.Text = selectedJob.StartDate.ToLongDateString()
        Label25.Text = selectedJob.EndDate.ToLongDateString()
        Label24.Text = selectedJob.Status
        txtDesc.Text = selectedJob.Description

        If Label24.Text = "Upcoming" Then
            Label24.ForeColor = Color.White
            Label24.BackColor = Color.Red
        ElseIf Label24.Text = "Ongoing" Then
            Label24.ForeColor = Color.White
            Label24.BackColor = Color.Blue
        ElseIf Label24.Text = "Completed" Then
            Label24.ForeColor = Color.White
            Label24.BackColor = Color.Green
        End If

        EnableAllControls()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles lblFlagTo.CheckedChanged
        If lblFlagTo.Checked Then
            cmbBoxFlag.Enabled = True
            LinkLabel4.Enabled = True
        Else
            cmbBoxFlag.Enabled = False
            cmbBoxFlag.Text = ""
            LinkLabel4.Enabled = False
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles lblEndTo.CheckedChanged
        If lblEndTo.Checked Then
            dtp2.Enabled = True
            LinkLabel3.Enabled = True
        Else
            dtp2.Enabled = False
            LinkLabel3.Enabled = False
        End If
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles lblStartTo.CheckedChanged
        If lblStartTo.Checked Then
            dtp1.Enabled = True
            LinkLabel2.Enabled = True
        Else
            dtp1.Enabled = False
            LinkLabel2.Enabled = False
        End If
    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles lblNameTo.CheckedChanged
        If lblNameTo.Checked Then
            txtName.Enabled = True
        Else
            txtName.Enabled = False
            txtName.Text = ""
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged
        LinkLabel1.Enabled = Not String.IsNullOrWhiteSpace(txtName.Text)
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If cmbLoadManage.SelectedIndex = -1 Then
            MessageBox.Show("Please select a job to update.")
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please enter a new job title.")
            Exit Sub
        End If

        UpdateJobTitle(cmbLoadManage.SelectedIndex, txtName.Text, _departmentId)
        LoadJobCmb()
        ClearJobDetails()
        DisableAllControls()
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If cmbLoadManage.SelectedIndex = -1 Then
            MessageBox.Show("Please select a job to update.")
            Exit Sub
        End If

        Dim selJob As JobEntry = jobsList(cmbLoadManage.SelectedIndex)

        If UpdateJobStartDateInDb(selJob.Title, selJob.StartDate, dtp1.Value.Date, _departmentId) Then
            MessageBox.Show("Job start date updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadJobCmb()
            ClearJobDetails()
            DisableAllControls()
            GenerateCalendar(currentDate)
        Else
            MessageBox.Show("Failed to update start date. Check the date range or record identity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        If cmbLoadManage.SelectedIndex = -1 Then
            MessageBox.Show("Please select a job to update.")
            Exit Sub
        End If

        Dim selJob As JobEntry = jobsList(cmbLoadManage.SelectedIndex)
        If UpdateJobEndDateInDb(selJob.Title, selJob.StartDate, dtp2.Value.Date, _departmentId) Then
            MessageBox.Show("Job end date updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadJobCmb()
            ClearJobDetails()
            DisableAllControls()
            GenerateCalendar(currentDate)
        Else
            MessageBox.Show("Failed to update end date. Check the date range or record identity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Public Function GetJobStatus(job As JobEntry, refDate As Date) As String
        If refDate < job.StartDate.Date Then
            Return "Upcoming"
        ElseIf refDate > job.EndDate.Date Then
            Return "Completed"
        Else
            Return "Ongoing"
        End If
    End Function

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.SelectedIndex = -1 Then Exit Sub

        Dim selectedJob As JobEntry = jobsList(ComboBox2.SelectedIndex)
        Label39.Text = selectedJob.Title
        Label40.Text = selectedJob.StartDate.ToLongDateString()
        Label41.Text = selectedJob.EndDate.ToLongDateString()
        Label42.Text = selectedJob.Status
        RichTextBox2.Text = selectedJob.Description

        If Label42.Text = "Upcoming" Then
            Label42.ForeColor = Color.White : Label42.BackColor = Color.Red
        ElseIf Label42.Text = "Ongoing" Then
            Label42.ForeColor = Color.White : Label42.BackColor = Color.Blue
        ElseIf Label42.Text = "Completed" Then
            Label42.ForeColor = Color.White : Label42.BackColor = Color.Green
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)
        Dim jobs = LoadJobs()
        Dim sfd As New SaveFileDialog With {
            .Filter = "Excel Workbook|*.xlsx",
            .Title = "Export As"
        }
        If sfd.ShowDialog = DialogResult.OK Then
            excel_export.ExportJobsToExcel(jobs, sfd.FileName)
            MsgBox("Export success!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "FMESD Time Table System")
        End If
    End Sub

    Private Sub LinkLabel5_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel5.LinkClicked
        Dim exp_rec As New ExportOptions
        exp_rec.ShowDialog()
    End Sub
    Private Sub ToolStripStatusLabel8_Click(sender As Object, e As EventArgs) Handles ToolStripStatusLabel8.Click
        Activation.ShowDialog()
    End Sub

    Private Sub lblDesc_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblDesc.LinkClicked

    End Sub

    Private Sub cbDesc_CheckedChanged(sender As Object, e As EventArgs) Handles cbDesc.CheckedChanged

    End Sub

    Private Sub ToolStripStatusLabel7_Click(sender As Object, e As EventArgs) Handles ToolStripStatusLabel7.Click

    End Sub

    Private Sub BorderlessButton5_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton5.MouseEnter
        BorderlessButton5.Image = My.Resources.ic_close_blue
    End Sub

    Private Sub BorderlessButton5_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton5.MouseLeave
        BorderlessButton5.Image = My.Resources.ic_close
    End Sub

    Private Sub BorderlessButton6_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton6.MouseEnter
        BorderlessButton6.Image = My.Resources.ic_maximize_blue
    End Sub

    Private Sub BorderlessButton6_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton6.MouseLeave
        BorderlessButton6.Image = My.Resources.ic_maximize2
    End Sub

    Private Sub BorderlessButton5_Click(sender As Object, e As EventArgs) Handles BorderlessButton5.Click
        ' If restarting, skip confirmation
        If isRestarting Then
            Return
        End If

        ' Normal close → confirm sign-out
        If Not isSignOut Then
            Dim result As DialogResult = MessageBox.Show(
                "Do you really want to sign out?",
                "Sign out session",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If result = DialogResult.Yes Then
                isSignOut = True
                isRestarting = True

                ' 🔹 Use the shared restart method
                RestartApp()
            End If
        End If
    End Sub

    Private Sub BorderlessButton6_Click(sender As Object, e As EventArgs) Handles BorderlessButton6.Click
        If Me.WindowState = FormWindowState.Maximized Then
            Me.WindowState = FormWindowState.Normal
        Else
            Me.WindowState = FormWindowState.Maximized
        End If
    End Sub

    Private Sub Panel6_MouseDown(sender As Object, e As MouseEventArgs) Handles Panel6.MouseDown
        If e.Button = MouseButtons.Left Then
            DragForm()
        End If
    End Sub
    Private Sub StatusStrip2_MouseDown(sender As Object, e As MouseEventArgs) Handles StatusStrip2.MouseDown
        If e.Button = MouseButtons.Left Then
            DragForm()
        End If
    End Sub
End Class
