<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMainMenu
    Inherits System.Windows.Forms.Form

    Friend WithEvents pnlMenuLateral As Panel
    Friend WithEvents lblTitleMenu As Label
    Friend WithEvents btnReportes As Button
    Friend WithEvents btnPrestamos As Button
    Friend WithEvents btnUsuarios As Button
    Friend WithEvents btnLibros As Button
    Friend WithEvents btnCerrarSesion As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblBienvenida As Label
    Friend WithEvents lblTitulo As Label
    Friend WithEvents pnlprofile As Panel
    Friend WithEvents lblletrainicial As Label
    Friend WithEvents lblSeccionEstadisticas As Label
    Friend WithEvents panelLibrosDisponibles As Panel
    Friend WithEvents panelLibrosPrestados As Panel
    Friend WithEvents panelLibrosVencidos As Panel
    Friend WithEvents panelUsuariosActivos As Panel
    Friend WithEvents panelUsuariosSuspendidos As Panel
    Friend WithEvents panelUsuariosInactivos As Panel
    Friend WithEvents panelTotalUsuarios As Panel

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlMenuLateral = New Panel()
        lblTitleMenu = New Label()
        btnReportes = New Button()
        btnPrestamos = New Button()
        btnUsuarios = New Button()
        btnLibros = New Button()
        btnCerrarSesion = New Button()
        pnlHeader = New Panel()
        lblTitulo = New Label()
        lblBienvenida = New Label()
        pnlprofile = New Panel()
        lblletrainicial = New Label()
        lblSeccionEstadisticas = New Label()
        panelLibrosDisponibles = New Panel()
        panelLibrosPrestados = New Panel()
        panelLibrosVencidos = New Panel()
        panelUsuariosActivos = New Panel()
        panelUsuariosSuspendidos = New Panel()
        panelUsuariosInactivos = New Panel()
        panelTotalUsuarios = New Panel()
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
        pnlMenuLateral.Location = New Point(0, 0)
        pnlMenuLateral.Name = "pnlMenuLateral"
        pnlMenuLateral.Size = New Size(295, 450)
        pnlMenuLateral.TabIndex = 10
        ' 
        ' lblTitleMenu
        ' 
        lblTitleMenu.AutoSize = True
        lblTitleMenu.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblTitleMenu.Location = New Point(3, 115)
        lblTitleMenu.Name = "lblTitleMenu"
        lblTitleMenu.Size = New Size(151, 25)
        lblTitleMenu.TabIndex = 0
        lblTitleMenu.Text = "📚 BiblioSystem"
        ' 
        ' btnReportes
        ' 
        btnReportes.Dock = DockStyle.Top
        btnReportes.Location = New Point(0, 84)
        btnReportes.Name = "btnReportes"
        btnReportes.Size = New Size(295, 28)
        btnReportes.TabIndex = 1
        btnReportes.Text = "Reportes"
        btnReportes.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnPrestamos
        ' 
        btnPrestamos.Dock = DockStyle.Top
        btnPrestamos.Location = New Point(0, 56)
        btnPrestamos.Name = "btnPrestamos"
        btnPrestamos.Size = New Size(295, 28)
        btnPrestamos.TabIndex = 2
        btnPrestamos.Text = "Préstamos"
        btnPrestamos.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnUsuarios
        ' 
        btnUsuarios.Dock = DockStyle.Top
        btnUsuarios.Location = New Point(0, 28)
        btnUsuarios.Name = "btnUsuarios"
        btnUsuarios.Size = New Size(295, 28)
        btnUsuarios.TabIndex = 3
        btnUsuarios.Text = "Gestión de Usuarios"
        btnUsuarios.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnLibros
        ' 
        btnLibros.Dock = DockStyle.Top
        btnLibros.Location = New Point(0, 0)
        btnLibros.Name = "btnLibros"
        btnLibros.Size = New Size(295, 28)
        btnLibros.TabIndex = 4
        btnLibros.Text = "Gestión de Libros"
        btnLibros.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnCerrarSesion
        ' 
        btnCerrarSesion.Dock = DockStyle.Bottom
        btnCerrarSesion.Location = New Point(0, 422)
        btnCerrarSesion.Name = "btnCerrarSesion"
        btnCerrarSesion.Size = New Size(295, 28)
        btnCerrarSesion.TabIndex = 5
        btnCerrarSesion.Text = "Cerrar Sesión"
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Transparent
        pnlHeader.Controls.Add(lblTitulo)
        pnlHeader.Controls.Add(lblBienvenida)
        pnlHeader.Location = New Point(295, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(987, 62)
        pnlHeader.TabIndex = 9
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblTitulo.Location = New Point(20, 19)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(174, 21)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "Dashboard Biblioteca"
        ' 
        ' lblBienvenida
        ' 
        lblBienvenida.AutoSize = True
        lblBienvenida.Font = New Font("Segoe UI", 10.0F)
        lblBienvenida.Location = New Point(850, 35)
        lblBienvenida.Name = "lblBienvenida"
        lblBienvenida.Size = New Size(130, 19)
        lblBienvenida.TabIndex = 1
        lblBienvenida.Text = "Bienvenido, Usuario"
        ' 
        ' pnlprofile
        ' 
        pnlprofile.Location = New Point(1000, 0)
        pnlprofile.Name = "pnlprofile"
        pnlprofile.Size = New Size(200, 200)
        pnlprofile.TabIndex = 8
        ' 
        ' lblletrainicial
        ' 
        lblletrainicial.AutoSize = True
        lblletrainicial.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblletrainicial.Location = New Point(10, 10)
        lblletrainicial.Name = "lblletrainicial"
        lblletrainicial.Size = New Size(36, 41)
        lblletrainicial.TabIndex = 0
        lblletrainicial.Text = "J"
        ' 
        ' lblSeccionEstadisticas
        ' 
        lblSeccionEstadisticas.AutoSize = True
        lblSeccionEstadisticas.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblSeccionEstadisticas.Location = New Point(318, 70)
        lblSeccionEstadisticas.Name = "lblSeccionEstadisticas"
        lblSeccionEstadisticas.Size = New Size(256, 25)
        lblSeccionEstadisticas.TabIndex = 7
        lblSeccionEstadisticas.Text = "📊 Estadísticas de Biblioteca"
        ' 
        ' panelLibrosDisponibles
        ' 
        panelLibrosDisponibles.Location = New Point(318, 110)
        panelLibrosDisponibles.Name = "panelLibrosDisponibles"
        panelLibrosDisponibles.Size = New Size(200, 100)
        panelLibrosDisponibles.TabIndex = 6
        ' 
        ' panelLibrosPrestados
        ' 
        panelLibrosPrestados.Location = New Point(524, 110)
        panelLibrosPrestados.Name = "panelLibrosPrestados"
        panelLibrosPrestados.Size = New Size(200, 100)
        panelLibrosPrestados.TabIndex = 5
        ' 
        ' panelLibrosVencidos
        ' 
        panelLibrosVencidos.Location = New Point(318, 220)
        panelLibrosVencidos.Name = "panelLibrosVencidos"
        panelLibrosVencidos.Size = New Size(200, 100)
        panelLibrosVencidos.TabIndex = 4
        ' 
        ' panelUsuariosActivos
        ' 
        panelUsuariosActivos.Location = New Point(524, 220)
        panelUsuariosActivos.Name = "panelUsuariosActivos"
        panelUsuariosActivos.Size = New Size(200, 100)
        panelUsuariosActivos.TabIndex = 3
        ' 
        ' panelUsuariosSuspendidos
        ' 
        panelUsuariosSuspendidos.Location = New Point(730, 220)
        panelUsuariosSuspendidos.Name = "panelUsuariosSuspendidos"
        panelUsuariosSuspendidos.Size = New Size(200, 100)
        panelUsuariosSuspendidos.TabIndex = 2
        ' 
        ' panelUsuariosInactivos
        ' 
        panelUsuariosInactivos.Location = New Point(318, 330)
        panelUsuariosInactivos.Name = "panelUsuariosInactivos"
        panelUsuariosInactivos.Size = New Size(200, 100)
        panelUsuariosInactivos.TabIndex = 1
        ' 
        ' panelTotalUsuarios
        ' 
        panelTotalUsuarios.Location = New Point(524, 330)
        panelTotalUsuarios.Name = "panelTotalUsuarios"
        panelTotalUsuarios.Size = New Size(200, 100)
        panelTotalUsuarios.TabIndex = 0
        ' 
        ' frmMainMenu
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1280, 480)
        Controls.Add(panelTotalUsuarios)
        Controls.Add(panelUsuariosInactivos)
        Controls.Add(panelUsuariosSuspendidos)
        Controls.Add(panelUsuariosActivos)
        Controls.Add(panelLibrosVencidos)
        Controls.Add(panelLibrosPrestados)
        Controls.Add(panelLibrosDisponibles)
        Controls.Add(lblSeccionEstadisticas)
        Controls.Add(pnlprofile)
        Controls.Add(pnlHeader)
        Controls.Add(pnlMenuLateral)
        Name = "frmMainMenu"
        Text = "Dashboard Biblioteca"
        pnlMenuLateral.ResumeLayout(False)
        pnlMenuLateral.PerformLayout()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
