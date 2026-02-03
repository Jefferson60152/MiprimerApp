Public Class Form1

    Private Sub btnmostrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMostrar.Click
        btnMostrar.Enabled = False
        TimerMostrar.Enabled = True
    End Sub

    Private Sub btnOcultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOcultar.Click
        btnOcultar.Enabled = False
        TimerOcultar.Enabled = True
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerMostrar.Tick
        lbl1.Visible = True
        PictureBox2.Visible = True
        btnOcultar.Enabled = True
        TimerMostrar.Enabled = False
    End Sub

    Private Sub TimerOcultar_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerOcultar.Tick
        btnMostrar.Enabled = True
        lbl1.Visible = False
        PictureBox2.Visible = False
        TimerOcultar.Enabled = False
    End Sub
End Class
