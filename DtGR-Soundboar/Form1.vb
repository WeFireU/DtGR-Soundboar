Public Class Form1
    Dim r As New Random()
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BTNOeuh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BTNOeuh.Click
        My.Computer.Audio.Play(My.Resources.oeuh, AudioPlayMode.Background)
    End Sub

    Private Sub BTNBah_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BTNBah.Click
        My.Computer.Audio.Play(My.Resources.well_bah_then, AudioPlayMode.Background)
    End Sub

    Private Sub BTNYeh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BTNYeh.Click
        My.Computer.Audio.Play(My.Resources.yeh, AudioPlayMode.Background)
    End Sub

    Private Sub BTNNo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BTNNo.Click
        My.Computer.Audio.Play(My.Resources.no, AudioPlayMode.Background)
    End Sub

    Private Sub BTNHiGoo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BTNHiGoo.Click
        Select Case r.Next(0, 2)
            Case 0
                My.Computer.Audio.Play(My.Resources.hi_goo1, AudioPlayMode.Background)
            Case 1
                My.Computer.Audio.Play(My.Resources.hi_goo2, AudioPlayMode.Background)
        End Select
        End Sub

    Private Sub BTNHiSophie_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BTNHiSophie.Click
        My.Computer.Audio.Play(My.Resources.hi_sophie, AudioPlayMode.Background)
    End Sub
End Class
