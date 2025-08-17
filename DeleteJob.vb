Imports System.IO
Imports System.Reflection
Imports Newtonsoft.Json
Imports FMESD_Jobv1
Public Class DeleteJob

    Private Sub DeleteJob_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FMESD_Jobv1.GetJobListItems()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedItem Is Nothing Then
            MsgBox("Please select a job from the list to delete.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table System")
            Return
        End If

        Dim selectedText As String = ComboBox1.SelectedItem.ToString()
        Dim parts = selectedText.Split("|"c)

        If parts.Length < 2 Then
            MsgBox("Invalid Section", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "FMESD Time Table System")
            Return
        End If

        Dim title As String = parts(0).Trim()
        Dim startDate As Date = Date.Parse(parts(1).Trim())

        JobManagerModule.DeleteJob(title, startDate)

        MsgBox("Job deleted successfully", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "FMESD Time Table System")
        FMESD_Jobv1.GetJobListItems()
        Form1.GenerateCalendar(Date.Now)
    End Sub
End Class