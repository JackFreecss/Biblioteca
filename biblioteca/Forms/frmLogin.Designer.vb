<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlLoginContainer = New Panel()
        btnIngresar = New Button()
        txtContra = New TextBox()
        txtUsuario = New TextBox()
        lblContra = New Label()
        lblUsuario = New Label()
        lblNota = New Label()
        lblIniciarSesion = New Label()
        lblSubtitulo = New Label()
        lblTitulo = New Label()
        lblDemo = New Label()
        pnlLoginContainer.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLoginContainer
        ' 
        pnlLoginContainer.BackColor = Color.White
        pnlLoginContainer.Controls.Add(btnIngresar)
        pnlLoginContainer.Controls.Add(txtContra)
        pnlLoginContainer.Controls.Add(txtUsuario)
        pnlLoginContainer.Controls.Add(lblContra)
        pnlLoginContainer.Controls.Add(lblUsuario)
        pnlLoginContainer.Controls.Add(lblNota)
        pnlLoginContainer.Controls.Add(lblIniciarSesion)
        pnlLoginContainer.Location = New Point(284, 197)
        pnlLoginContainer.Name = "pnlLoginContainer"
        pnlLoginContainer.Padding = New Padding(10)
        pnlLoginContainer.Size = New Size(448, 327)
        pnlLoginContainer.TabIndex = 2
        ' 
        ' btnIngresar
        ' 
        btnIngresar.Location = New Point(186, 259)
        btnIngresar.Name = "btnIngresar"
        btnIngresar.Size = New Size(75, 23)
        btnIngresar.TabIndex = 6
        btnIngresar.Text = "Ingresar"
        btnIngresar.UseVisualStyleBackColor = True
        ' 
        ' txtContra
        ' 
        txtContra.Location = New Point(24, 197)
        txtContra.Name = "txtContra"
        txtContra.Size = New Size(143, 23)
        txtContra.TabIndex = 5
        ' 
        ' txtUsuario
        ' 
        txtUsuario.Location = New Point(22, 133)
        txtUsuario.Name = "txtUsuario"
        txtUsuario.Size = New Size(143, 23)
        txtUsuario.TabIndex = 4
        ' 
        ' lblContra
        ' 
        lblContra.AutoSize = True
        lblContra.Location = New Point(50, 167)
        lblContra.Name = "lblContra"
        lblContra.Size = New Size(67, 15)
        lblContra.TabIndex = 3
        lblContra.Text = "Contraseña"
        ' 
        ' lblUsuario
        ' 
        lblUsuario.AutoSize = True
        lblUsuario.Location = New Point(24, 111)
        lblUsuario.Name = "lblUsuario"
        lblUsuario.Size = New Size(47, 15)
        lblUsuario.TabIndex = 2
        lblUsuario.Text = "Usuario"
        ' 
        ' lblNota
        ' 
        lblNota.AutoSize = True
        lblNota.Location = New Point(98, 66)
        lblNota.Name = "lblNota"
        lblNota.Size = New Size(257, 15)
        lblNota.TabIndex = 1
        lblNota.Text = "Ingresa tus credenciales para acceder al sistema"
        ' 
        ' lblIniciarSesion
        ' 
        lblIniciarSesion.AutoSize = True
        lblIniciarSesion.Font = New Font("Myanmar Text", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblIniciarSesion.Location = New Point(107, 10)
        lblIniciarSesion.Name = "lblIniciarSesion"
        lblIniciarSesion.Size = New Size(222, 56)
        lblIniciarSesion.TabIndex = 0
        lblIniciarSesion.Text = "Iniciar Sesión"
        ' 
        ' lblSubtitulo
        ' 
        lblSubtitulo.AutoSize = True
        lblSubtitulo.Font = New Font("Myanmar Text", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubtitulo.Location = New Point(334, 134)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Size = New Size(319, 37)
        lblSubtitulo.TabIndex = 1
        lblSubtitulo.Text = "Sistema de Gestión de Biblioteca"
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Myanmar Text", 30F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitulo.Location = New Point(350, 49)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(275, 71)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "BiblioSystem"
        ' 
        ' lblDemo
        ' 
        lblDemo.AutoSize = True
        lblDemo.Font = New Font("Segoe UI", 11F)
        lblDemo.Location = New Point(351, 986)
        lblDemo.Name = "lblDemo"
        lblDemo.Size = New Size(375, 20)
        lblDemo.TabIndex = 3
        lblDemo.Text = "Usuario demo: admin@correo.com | Contraseña: admin"
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightCyan
        ClientSize = New Size(1019, 620)
        Controls.Add(lblDemo)
        Controls.Add(pnlLoginContainer)
        Controls.Add(lblSubtitulo)
        Controls.Add(lblTitulo)
        Name = "frmLogin"
        Text = "Form1"
        WindowState = FormWindowState.Maximized
        pnlLoginContainer.ResumeLayout(False)
        pnlLoginContainer.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblSubtitulo As Label
    Friend WithEvents pnlLoginContainer As Panel
    Friend WithEvents lblIniciarSesion As Label
    Friend WithEvents lblNota As Label
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents lblContra As Label
    Friend WithEvents lblUsuario As Label
    Friend WithEvents txtContra As TextBox
    Friend WithEvents btnIngresar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblDemo As Label

End Class
