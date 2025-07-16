Public Class frmMainMenu
    Private Sub frmMainMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(249, 250, 251)
        'Me.BackColor = Color.FromArgb(5, 150, 105)
        ' Menu
        pnlMenuLateral.BackColor = Color.FromArgb(255, 255, 255)
        pnlMenuLateral.Height = Me.ClientSize.Height
    End Sub
End Class