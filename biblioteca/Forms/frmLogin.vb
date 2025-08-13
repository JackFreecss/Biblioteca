Imports System.Data.SQLite

Public Class frmLogin
    'Private Sub frmLogin_Resize(sender As Object, e As EventArgs) Handles Me.Resize
    '    ' Container 
    '    Container.Width = Me.ClientSize.Width
    '    Container.Height = Me.ClientSize.Height
    '    Container.Top = 0

    '    ' Posición Horizontal
    '    labelTitle.Left = (Container.Width - labelTitle.Width) \ 2
    '    Label1.Left = (Container.Width - Label1.Width) \ 2
    '    containerForm.Left = (Container.Width - containerForm.Width) \ 2

    '    ' Posición Vertical
    '    containerForm.Top = (Container.Height - containerForm.Height) \ 2
    '    Label1.Top = (Container.Height - (containerForm.Height + 70)) \ 2
    '    labelTitle.Top = (Container.Height - (containerForm.Height + 200)) \ 2

    '    'Ancho Formulario
    '    InputUsuario.Width = containerForm.Width - 40
    'End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Estilo de fondo
        Me.BackColor = Color.FromArgb(206, 251, 241)

        ' Contenedor principal
        'pnlLoginContainer.Width = 350
        pnlLoginContainer.Height = 360
        pnlLoginContainer.Left = (Me.ClientSize.Width - pnlLoginContainer.Width) \ 2
        pnlLoginContainer.Top = (Me.ClientSize.Height - pnlLoginContainer.Height) \ 2
        pnlLoginContainer.BackColor = Color.White
        pnlLoginContainer.BorderStyle = BorderStyle.FixedSingle

        '' Estilo de Labels
        lblTitulo.Font = New Font("Segoe UI", 30, FontStyle.Bold)
        lblTitulo.Left = (Me.ClientSize.Width - lblTitulo.Width) \ 2

        lblSubtitulo.Font = New Font("Segoe UI", 16, FontStyle.Regular)
        lblSubtitulo.Left = (Me.ClientSize.Width - lblSubtitulo.Width) \ 2

        lblIniciarSesion.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblIniciarSesion.Left = (pnlLoginContainer.Width - lblIniciarSesion.Width) \ 2

        lblNota.Font = New Font("Segoe UI", 14, FontStyle.Regular)
        lblNota.Left = (pnlLoginContainer.Width - lblNota.Width) \ 2

        lblUsuario.Font = New Font("Segoe UI", 14)
        lblContra.Font = New Font("Segoe UI", 14)

        lblDemo.Left = (Me.ClientSize.Width - lblDemo.Width) \ 2

        '' Inputs
        txtUsuario.Font = New Font("Segoe UI", 14)
        txtContra.Font = New Font("Segoe UI", 14)
        txtContra.UseSystemPasswordChar = True

        '' Botón
        btnIngresar.BackColor = Color.FromArgb(5, 150, 105)
        btnIngresar.ForeColor = Color.White
        btnIngresar.FlatStyle = FlatStyle.Flat
        btnIngresar.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        '' Label demo
        'lblDemo.Text = "Usuario demo: admin@correo.com | Contraseña: admin"
        lblDemo.Font = New Font("Segoe UI", 11)
        lblDemo.ForeColor = Color.Gray
    End Sub

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Dim usuario = txtUsuario.Text.Trim()
        Dim contrasenia = txtContra.Text.Trim()

        If usuario = "" Or contrasenia = "" Then
            MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Debug
        'MessageBox.Show("Usuario: '" & usuario & "'" & vbCrLf & "Contraseña: '" & contrasenia & "'")

        Dim trabajador As Trabajador = TrabajadorService.ValidarLogin(usuario, contrasenia)
        If trabajador IsNot Nothing Then
            seccion.trabajadoractual = trabajador
            MessageBox.Show("Bienvenido, " & trabajador.Nombre & "!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Hide()
            frmMainMenu.Show()
        Else
            MessageBox.Show("Credenciales incorrectas o usuario inactivo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

End Class
