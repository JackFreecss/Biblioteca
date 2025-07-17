<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainMenu
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlMenuLateral = New Panel()
        lblTitleMenu = New Label()
        btnReportes = New Button()
        btnPrestamos = New Button()
        btnUsuarios = New Button()
        btnLibros = New Button()
        btnCerrarSesion = New Button()
        pnlHeader = New Panel()
        lblBienvenida = New Label()
        lblTitulo = New Label()
        pnlMenuLateral.SuspendLayout()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlMenuLateral
        ' 
        pnlMenuLateral.BackColor = Color.White
        pnlMenuLateral.Controls.Add(lblTitleMenu)
        pnlMenuLateral.Controls.Add(btnReportes)
        pnlMenuLateral.Controls.Add(btnPrestamos)
        pnlMenuLateral.Controls.Add(btnUsuarios)
        pnlMenuLateral.Controls.Add(btnLibros)
        pnlMenuLateral.Controls.Add(btnCerrarSesion)
        pnlMenuLateral.Location = New Point(-1, 0)
        pnlMenuLateral.Name = "pnlMenuLateral"
        pnlMenuLateral.Size = New Size(295, 450)
        pnlMenuLateral.TabIndex = 0
        ' 
        ' lblTitleMenu
        ' 
        lblTitleMenu.AutoSize = True
        lblTitleMenu.Location = New Point(48, 9)
        lblTitleMenu.Name = "lblTitleMenu"
        lblTitleMenu.Size = New Size(75, 15)
        lblTitleMenu.TabIndex = 9
        lblTitleMenu.Text = "BiblioSystem"
        ' 
        ' btnReportes
        ' 
        btnReportes.ImageAlign = ContentAlignment.MiddleLeft
        btnReportes.Location = New Point(0, 263)
        btnReportes.Name = "btnReportes"
        btnReportes.Size = New Size(295, 28)
        btnReportes.TabIndex = 8
        btnReportes.Text = "Reportes"
        btnReportes.UseVisualStyleBackColor = True
        ' 
        ' btnPrestamos
        ' 
        btnPrestamos.ImageAlign = ContentAlignment.MiddleLeft
        btnPrestamos.Location = New Point(0, 228)
        btnPrestamos.Name = "btnPrestamos"
        btnPrestamos.Size = New Size(295, 28)
        btnPrestamos.TabIndex = 7
        btnPrestamos.Text = "Préstamos"
        btnPrestamos.UseVisualStyleBackColor = True
        ' 
        ' btnUsuarios
        ' 
        btnUsuarios.ImageAlign = ContentAlignment.MiddleLeft
        btnUsuarios.Location = New Point(0, 194)
        btnUsuarios.Name = "btnUsuarios"
        btnUsuarios.Size = New Size(295, 28)
        btnUsuarios.TabIndex = 6
        btnUsuarios.Text = "Gestión de Usuarios"
        btnUsuarios.UseVisualStyleBackColor = True
        ' 
        ' btnLibros
        ' 
        btnLibros.ImageAlign = ContentAlignment.MiddleLeft
        btnLibros.Location = New Point(0, 159)
        btnLibros.Name = "btnLibros"
        btnLibros.Size = New Size(295, 28)
        btnLibros.TabIndex = 5
        btnLibros.Text = "Gestión de Libros"
        btnLibros.UseVisualStyleBackColor = True
        ' 
        ' btnCerrarSesion
        ' 
        btnCerrarSesion.Dock = DockStyle.Bottom
        btnCerrarSesion.Location = New Point(0, 427)
        btnCerrarSesion.Name = "btnCerrarSesion"
        btnCerrarSesion.Size = New Size(295, 23)
        btnCerrarSesion.TabIndex = 4
        btnCerrarSesion.Text = "Cerrar Sesión"
        btnCerrarSesion.UseVisualStyleBackColor = True
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblBienvenida)
        pnlHeader.Controls.Add(lblTitulo)
        pnlHeader.Location = New Point(294, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(989, 62)
        pnlHeader.TabIndex = 1
        ' 
        ' lblBienvenida
        ' 
        lblBienvenida.AutoSize = True
        lblBienvenida.Location = New Point(852, 35)
        lblBienvenida.Name = "lblBienvenida"
        lblBienvenida.Size = New Size(0, 15)
        lblBienvenida.TabIndex = 1
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Location = New Point(55, 19)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(0, 15)
        lblTitulo.TabIndex = 0
        ' 
        ' frmMainMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1282, 450)
        Controls.Add(pnlHeader)
        Controls.Add(pnlMenuLateral)
        Name = "frmMainMenu"
        Text = "frmMainMenu"
        WindowState = FormWindowState.Maximized
        pnlMenuLateral.ResumeLayout(False)
        pnlMenuLateral.PerformLayout()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlMenuLateral As Panel
    Friend WithEvents btnCerrarSesion As Button
    Friend WithEvents lblTitleMenu As Label
    Friend WithEvents btnReportes As Button
    Friend WithEvents btnPrestamos As Button
    Friend WithEvents btnUsuarios As Button
    Friend WithEvents btnLibros As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblBienvenida As Label
End Class
