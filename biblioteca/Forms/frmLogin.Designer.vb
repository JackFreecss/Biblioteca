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
        containerForm = New Panel()
        InputUsuario = New TextBox()
        labelContra = New Label()
        labelUsuario = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        labelTitle = New Label()
        Container = New Panel()
        containerForm.SuspendLayout()
        Container.SuspendLayout()
        SuspendLayout()
        ' 
        ' containerForm
        ' 
        containerForm.BackColor = Color.White
        containerForm.Controls.Add(InputUsuario)
        containerForm.Controls.Add(labelContra)
        containerForm.Controls.Add(labelUsuario)
        containerForm.Controls.Add(Label3)
        containerForm.Controls.Add(Label2)
        containerForm.Location = New Point(3, 145)
        containerForm.Name = "containerForm"
        containerForm.Padding = New Padding(10)
        containerForm.Size = New Size(448, 258)
        containerForm.TabIndex = 2
        ' 
        ' InputUsuario
        ' 
        InputUsuario.Location = New Point(19, 133)
        InputUsuario.Name = "InputUsuario"
        InputUsuario.Size = New Size(143, 23)
        InputUsuario.TabIndex = 4
        ' 
        ' labelContra
        ' 
        labelContra.AutoSize = True
        labelContra.Location = New Point(50, 167)
        labelContra.Name = "labelContra"
        labelContra.Size = New Size(67, 15)
        labelContra.TabIndex = 3
        labelContra.Text = "Contraseña"
        ' 
        ' labelUsuario
        ' 
        labelUsuario.AutoSize = True
        labelUsuario.Location = New Point(24, 111)
        labelUsuario.Name = "labelUsuario"
        labelUsuario.Size = New Size(47, 15)
        labelUsuario.TabIndex = 2
        labelUsuario.Text = "Usuario"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(98, 66)
        Label3.Name = "Label3"
        Label3.Size = New Size(257, 15)
        Label3.TabIndex = 1
        Label3.Text = "Ingresa tus credenciales para acceder al sistema"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Myanmar Text", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(107, 10)
        Label2.Name = "Label2"
        Label2.Size = New Size(222, 56)
        Label2.TabIndex = 0
        Label2.Text = "Iniciar Sesión"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Myanmar Text", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(67, 94)
        Label1.Name = "Label1"
        Label1.Size = New Size(319, 37)
        Label1.TabIndex = 1
        Label1.Text = "Sistema de Gestión de Biblioteca"
        ' 
        ' labelTitle
        ' 
        labelTitle.AutoSize = True
        labelTitle.Font = New Font("Myanmar Text", 30F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        labelTitle.Location = New Point(88, 23)
        labelTitle.Name = "labelTitle"
        labelTitle.Size = New Size(275, 71)
        labelTitle.TabIndex = 0
        labelTitle.Text = "BiblioSystem"
        ' 
        ' Container
        ' 
        Container.BackColor = Color.Transparent
        Container.Controls.Add(containerForm)
        Container.Controls.Add(labelTitle)
        Container.Controls.Add(Label1)
        Container.Location = New Point(12, 12)
        Container.Name = "Container"
        Container.Size = New Size(489, 437)
        Container.TabIndex = 3
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightCyan
        ClientSize = New Size(1019, 450)
        Controls.Add(Container)
        Name = "frmLogin"
        Text = "Form1"
        WindowState = FormWindowState.Maximized
        containerForm.ResumeLayout(False)
        containerForm.PerformLayout()
        Container.ResumeLayout(False)
        Container.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents labelTitle As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents containerForm As Panel
    Friend WithEvents Container As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents InputUsuario As TextBox
    Friend WithEvents labelContra As Label
    Friend WithEvents labelUsuario As Label

End Class
