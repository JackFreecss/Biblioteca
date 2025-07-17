Public Class frmMainMenu
    Private Sub frmMainMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTitulo.Text = "Dashboard"
        lblBienvenida.Text = "Bienvenido, Admin"

        Me.BackColor = Color.FromArgb(249, 250, 251)
        'Me.BackColor = Color.FromArgb(5, 150, 105)
        ' Menu
        pnlMenuLateral.BackColor = Color.FromArgb(255, 255, 255)
        pnlMenuLateral.Height = Me.ClientSize.Height

        lblTitleMenu.Font = New Font("Segoe UI", 20, FontStyle.Bold)

        ' Panel Header
        pnlHeader.Left = pnlMenuLateral.Width
        pnlHeader.Width = (Me.ClientSize.Width - pnlMenuLateral.Width)
    End Sub


    Private Sub btnLibros_Click(sender As Object, e As EventArgs) Handles btnLibros.Click
            Dim frm As New frmLibros()
            frm.Show()
            Me.Hide()
        End Sub

        Private Sub btnUsuarios_Click(sender As Object, e As EventArgs) Handles btnUsuarios.Click
        Dim frm As New frmUsuario()
        frm.Show()
            Me.Hide()
        End Sub

        Private Sub btnPrestamos_Click(sender As Object, e As EventArgs) Handles btnPrestamos.Click
            Dim frm As New frmPrestamos()
            frm.Show()
            Me.Hide()
        End Sub

    Private Sub btnReportes_Click(sender As Object, e As EventArgs) Handles btnReportes.Click
        Dim frm As New frmReportes()
        frm.Show()
        Me.Hide()
    End Sub

    'Private Sub btnConfig_Click(sender As Object, e As EventArgs) Handles btnConfig.Click
    '    Dim frm As New frmConfig()
    '    frm.Show()
    '    Me.Hide()
    'End Sub

    Private Sub btnCerrarSesion_Click(sender As Object, e As EventArgs) Handles btnCerrarSesion.Click
        Application.Exit()
    End Sub

End Class