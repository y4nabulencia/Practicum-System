Imports System.Windows.Forms
Imports System.Collections.Generic

Public Class Timetable_Department
    Public Property SelectedDepartment As String
    Public Property SelectedDepartmentId As String

    ' dictionary for department names and respective ids
    Private ReadOnly departments As New Dictionary(Of String, String) From {
        {"FMESD", "2101"},
        {"Property", "2102"},
        {"MIS", "2103"},
        {"Admin", "2104"},
        {"OR", "2105"},
        {"NICU", "2106"},
        {"Medical Records", "2107"},
        {"Nurse Station", "2108"}
    }

    Private Sub BorderlessButton1_MouseEnter(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseEnter
        BorderlessButton1.BackColor = Color.FromArgb(255, 255, 255)
        BorderlessButton1.ForeColor = Color.FromArgb(31, 31, 31)
    End Sub

    Private Sub BorderlessButton1_MouseLeave(sender As Object, e As EventArgs) Handles BorderlessButton1.MouseLeave
        BorderlessButton1.BackColor = Color.FromArgb(37, 100, 202)
        BorderlessButton1.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub Timetable_Department_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Clear()
        For Each deptName As String In departments.Keys
            ComboBox1.Items.Add(deptName)
        Next
    End Sub

    Private Sub BorderlessButton1_Click(sender As Object, e As EventArgs) Handles BorderlessButton1.Click
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a department for this copy.", "Department is Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedDeptName As String = ComboBox1.SelectedItem.ToString()
        Dim result As DialogResult = MessageBox.Show("Do you wish to proceed and assign: " & selectedDeptName & " as department for this copy?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        Select Case result
            Case vbYes
                SelectedDepartment = selectedDeptName
                SelectedDepartmentId = departments(selectedDeptName)

                LicenseManager.SaveDepartmentToRegistry(SelectedDepartment)
                LicenseManager.SaveDepartmentIdToRegistry(SelectedDepartmentId)

                Me.DialogResult = DialogResult.OK
                MessageBox.Show(SelectedDepartment & " is successfully assigned.", SelectedDepartment & " Timetable System", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            Case vbNo
                ' Abort
        End Select
    End Sub
End Class
