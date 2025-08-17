Imports System.IO
Imports Microsoft.NET.Secure '/- Secure dll

Public Class Form1

    ' global variable
    Private currentDate As DateTime = DateTime.Today
    Private selectedDate As Date = Date.MinValue
    Private jobDescription As New Dictionary(Of DateTime, String)

    Public Function LoadJobsForDate(tileDate As Date) As List(Of Tuple(Of String, String))
        Dim jobs As New List(Of Tuple(Of String, String))

        If Not File.Exists("jobs.txt") Then Return jobs

        For Each line In File.ReadAllLines("jobs.txt")
            Dim parts = line.Split("|"c)
            If parts.Length = 4 Then
                Dim startDate = Date.Parse(parts(0))
                Dim endDate = Date.Parse(parts(1))
                Dim title = parts(2)
                Dim description = parts(3)

                If tileDate >= startDate AndAlso tileDate <= endDate Then
                    jobs.Add(Tuple.Create(title, description))
                End If
            End If
        Next
        Return jobs
    End Function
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
    Public Sub GenerateCalendar(startDate As DateTime)
        pnlCalendar.Controls.Clear()

        Dim columns As Integer = 7
        Dim tileMargin As Integer = 5

        Dim totalMargin As Integer = tileMargin * (columns + 1)
        Dim availableWidth As Integer = pnlCalendar.ClientSize.Width - totalMargin

        Dim tileWidth As Integer = Math.Max(50, (availableWidth \ columns) - 1)
        Dim tileHeight As Integer = CInt(tileWidth * 1)


        '/- Prepare
        Dim firstDayOfMonth As New Date(startDate.Year, startDate.Month, 1)
        Dim daysInMonth As Integer = DateTime.DaysInMonth(startDate.Year, startDate.Month)
        Dim startDayOfWeek As Integer = CInt(firstDayOfMonth.DayOfWeek)
        Dim currentCol As Integer = startDayOfWeek
        Dim rowTiles As New List(Of Panel)
        Dim headerHeight As Integer = 45
        Dim rowY As Integer = headerHeight + tileMargin
        Dim jobs = LoadJobs()

        '/- draw weekday header
        Dim daysOfWeek = {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"}
        For i = 0 To 6
            Dim headerLabel As New Label With {
            .Text = daysOfWeek(i),
            .Width = tileWidth,
            .Height = headerHeight,
            .Left = (tileWidth + tileMargin) * i,
            .Top = 0,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .BackColor = Color.LightGray,
            .BorderStyle = BorderStyle.FixedSingle
            }
            pnlCalendar.Controls.Add(headerLabel)
        Next

        '/- calendar tiles
        For day = 1 To daysInMonth
            Dim currentDate As New Date(startDate.Year, startDate.Month, day)
            Dim jobsToday = jobs.Where(Function(j) currentDate >= j.StartDate AndAlso currentDate <= j.EndDate).ToList()

            Dim tilePanel As New Panel With {
            .Width = tileWidth,
            .Height = tileHeight,
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = If(jobsToday.Any(), Color.Azure, Color.White),
            .Left = (tileWidth + tileMargin) * currentCol,
            .Top = rowY,
            .Tag = currentDate
            }

            '/- create day label
            Dim lblDay As New Label With {
            .Text = day.ToString(),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .AutoSize = False,
            .Location = New Point(5, 5),
            .ForeColor = If(jobsToday.Any(), Color.Black, Color.Black),
            .BackColor = Color.Transparent,
            .Tag = currentDate
            }

            '/- addhandler for lblday count
            AddHandler lblDay.Click, AddressOf Tile_Click

            '/- add custom color
            Dim cstmColor As Color = Color.White

            If jobsToday.Any() Then
                '/- container for label
                Dim jobsContainer As New FlowLayoutPanel With {
                .Location = New Point(5, lblDay.Bottom + 2),
                .Size = New Size(tileWidth - 10, tileHeight - lblDay.Bottom - 7),
                .AutoScroll = True,
                .FlowDirection = FlowDirection.TopDown,
                .WrapContents = False,
                .BackColor = Color.Transparent,
                .Tag = currentDate,
                .AutoSize = True,
                .AutoSizeMode = AutoSizeMode.GrowAndShrink
                }

                Dim maxJobsToShow As Integer = 3

                For i As Integer = 0 To Math.Min(jobsToday.Count - 1, maxJobsToShow - 1)
                    Dim job = jobsToday(i)

                    Dim jobLabel As New Label With {
                .Text = "• " & job.Title & Environment.NewLine & "Status: " & job.Status,
                .Font = New Font("Segoe UI", 8, FontStyle.Regular),
                .Size = New Size(jobsContainer.Width, 20),
                .Margin = New Padding(0, 0, 0, 2),
                .BackColor = If(Not String.IsNullOrEmpty(job.BackColorHex), ColorTranslator.FromHtml(job.BackColorHex), Color.LightPink),
                .ForeColor = Color.Black,
                .BorderStyle = BorderStyle.FixedSingle,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Tag = currentDate
                }
                    'auto resize
                    jobLabel.Height = TextRenderer.MeasureText(jobLabel.Text, jobLabel.Font, jobLabel.MaximumSize).Height + 6
                    jobLabel.Width = jobsContainer.Width - 10
                    jobsContainer.Controls.Add(jobLabel)
                    '/- make the jobLabel clickable
                    AddHandler jobLabel.Click, AddressOf Tile_Click
                Next

                '/- show "more..." if there are additional jobs
                If jobsToday.Count > maxJobsToShow Then
                    Dim moreLabel As New Label With {
                .Text = $"+{jobsToday.Count - maxJobsToShow} more project...",
                .Font = New Font("Segoe UI", 8, FontStyle.Italic),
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


            tilePanel.Controls.Add(lblDay)

            AddHandler tilePanel.Click, AddressOf Tile_Click

            pnlCalendar.Controls.Add(tilePanel)
            rowTiles.Add(tilePanel)

            currentCol += 1
            If currentCol >= columns Then
                currentCol = 0
                rowY += rowTiles.Max(Function(p) p.Height) + tileMargin
                rowTiles.Clear()
            End If
        Next

        'adjust for last row
        If rowTiles.Count > 0 Then
            rowY += rowTiles.Max(Function(p) p.Height) + tileMargin
        End If

        pnlCalendar.AutoScroll = True
    End Sub

    Private Sub Tile_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs)
        If e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.Right Then
            e.IsInputKey = True
        End If
    End Sub

    Private resizeTimer As New Timer With {.Interval = 200}

    Private Sub LoadJobCmb()
        ComboBox2.Items.Clear()
        ComboBox2.Items.AddRange(GetJobListItems().ToArray())
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        SecurityManager.mIsSecure = False

        Me.KeyPreview = True
        currentDate = Date.Today
        GenerateCalendar(currentDate)

        Dim year As Integer = year

        For year = DateTime.Today.Year To 9999
            ComboBox1.Items.Add(year)
        Next
        ComboBox1.SelectedItem = DateTime.Today.Year

        Button1.Enabled = False

        DateTimePicker2.Format = DateTimePickerFormat.Custom
        DateTimePicker2.CustomFormat = " "

        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = " "

        '/- Version info
        Label5.Text = SecurityManager.GetStatusText
        Me.Text = SecurityManager.GetFormTitle

        GenerateCalendar(currentDate)
        LoadJobCmb()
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
        '/- open job detail window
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

        'display the current month
        lblMonth.Text = currentDate.ToString("MMMM" + ", " + "yyyy")

        '/ generate the calendar with the selected year from combobox
        GenerateCalendar(currentDate)
    End Sub
    Private Sub TryUpdateCalendar()
        Dim input As String = ComboBox1.Text.Trim()
        Dim year As Integer

        If Integer.TryParse(input, year) AndAlso year >= 1 AndAlso year <= 9999 Then
            currentDate = New Date(year, currentDate.Month, 1)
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
        End Select

        Select Case e.KeyCode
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

    Private Sub BorderlessButton1_Click(sender As Object, e As EventArgs) Handles BorderlessButton1.Click
        'Dim addProject As New JobForm
        'addProject.ShowDialog()

        pnlAdd.BringToFront()
    End Sub

    Private Sub BorderlessButton2_Click(sender As Object, e As EventArgs) Handles BorderlessButton2.Click
        'Dim delProject As New DeleteJob
        'delProject.ShowDialog()

        pnlDelete.BringToFront()
    End Sub

    Private Sub BorderlessButton3_Click(sender As Object, e As EventArgs) Handles BorderlessButton3.Click
        'Dim manProject As New ManageJobs
        'manProject.ShowDialog()


    End Sub

    Private Sub BorderlessButton4_Click(sender As Object, e As EventArgs) Handles BorderlessButton4.Click
        'Dim recordProject As New ExportRecords
        'recordProject.ShowDialog()

        pnlRecords.BringToFront()
    End Sub

    Private Sub BorderlessButton1_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseEnter
        BorderlessButton1.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton1.ForeColor = Color.Black
    End Sub

    Private Sub BorderlessButton1_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseLeave
        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton1.ForeColor = Color.White
    End Sub

    Private Sub BorderlessButton2_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton2.MouseEnter
        BorderlessButton2.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton2.ForeColor = Color.Black
    End Sub

    Private Sub BorderlessButton2_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton2.MouseLeave
        BorderlessButton2.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton2.ForeColor = Color.White
        BorderlessButton2.BorderColor = Color.Transparent
    End Sub
    Private Sub BorderlessButton3_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton3.MouseEnter
        BorderlessButton3.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton3.ForeColor = Color.Black
    End Sub

    Private Sub BorderlessButton3_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton3.MouseLeave
        BorderlessButton3.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton3.ForeColor = Color.White
    End Sub
    Private Sub BorderlessButton4_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton4.MouseEnter
        BorderlessButton4.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton4.ForeColor = Color.Black
    End Sub

    Private Sub BorderlessButton4_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton4.MouseLeave
        BorderlessButton4.BackColor = Color.FromArgb(37, 100, 201)
        BorderlessButton4.ForeColor = Color.White
    End Sub

    Private Sub Panel1_Click(sender As Object, e As EventArgs) Handles Panel1.Click, Label3.Click, Label4.Click
        pnlCalendar.BringToFront()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Prepare job data
        Dim jobTitle = txtTitle.Text
        Dim jobDescription = txtDescription.Text
        Dim jobStart = DateTimePicker1.Value
        Dim jobEnd = DateTimePicker2.Value
        Dim colorHex = ColorTranslator.ToHtml(colorPicker.BackColor)

        If colorPicker.BackColor = Color.Empty OrElse colorPicker.BackColor = SystemColors.Control Then
            Dim result As DialogResult = MsgBox("You haven't pick color for this job, do you want to proceed?", MessageBoxButtons.YesNo + MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                '/- call the addJob function from the DLL
                JobSystem.GetJob.addJob(jobTitle, jobDescription, jobStart, jobEnd, colorHex, AddressOf GenerateCalendar)
            ElseIf result = DialogResult.No Then
                '/- leave
            End If
        Else
            JobSystem.GetJob.addJob(jobTitle, jobDescription, jobStart, jobEnd, colorHex, AddressOf GenerateCalendar)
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

        JobManagerModule.DeleteJob(title, startDate)

        MsgBox("Job deleted successfully", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "FMESD Time Table System")

        LoadJobCmb()
        ComboBox2.SelectedIndex = -1
        GenerateCalendar(currentDate)
    End Sub
End Class
