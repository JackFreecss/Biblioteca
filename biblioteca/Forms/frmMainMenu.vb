Imports System.Data.SQLite
Imports System.IO

Public Class frmMainMenu

    Public Sub New()
        InitializeComponent()

        ' Inicializar colores base para paneles
        panelLibrosDisponibles.BackColor = Color.LightGray
        panelLibrosPrestados.BackColor = Color.LightGray
        panelLibrosVencidos.BackColor = Color.LightGray
        panelUsuariosActivos.BackColor = Color.LightGray
        panelUsuariosSuspendidos.BackColor = Color.LightGray
        panelUsuariosInactivos.BackColor = Color.LightGray
        panelTotalUsuarios.BackColor = Color.LightGray

        AddHandler Me.Load, AddressOf OnFormLoad

        Me.Text = "📊 Dashboard Biblioteca"
    End Sub

    Private Sub OnFormLoad(sender As Object, e As EventArgs)
        Try
            CargarEstadisticas()
        Catch ex As Exception
            MessageBox.Show("Error al cargar estadísticas:" & vbCrLf & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarEstadisticas()
        Dim cntDisponibles As Integer = GetCount("SELECT COUNT(*) FROM libro1 WHERE estado = 'Disponible';")
        Dim cntPrestados As Integer = GetCount("SELECT COUNT(*) FROM libro1 WHERE estado = 'Prestado';")
        Dim cntVencidos As Integer = GetCount("SELECT COUNT(*) FROM libro1 WHERE estado = 'Vencido';")
        Dim cntUsuariosAct As Integer = GetCount("SELECT COUNT(*) FROM usuario WHERE estado = 'Activo';")
        Dim cntUsuariosSusp As Integer = GetCount("SELECT COUNT(*) FROM usuario WHERE estado = 'Suspendido';")
        Dim cntUsuariosInac As Integer = GetCount("SELECT COUNT(*) FROM usuario WHERE estado = 'Inactivo';")
        Dim cntUsuariosTot As Integer = GetCount("SELECT COUNT(*) FROM usuario;")

        RellenarPanel(panelLibrosDisponibles, "Libros Disponibles", cntDisponibles)
        RellenarPanel(panelLibrosPrestados, "Libros Prestados", cntPrestados)
        RellenarPanel(panelLibrosVencidos, "Libros Vencidos", cntVencidos)
        RellenarPanel(panelUsuariosActivos, "Usuarios Activos", cntUsuariosAct)
        RellenarPanel(panelUsuariosSuspendidos, "Usuarios Suspendidos", cntUsuariosSusp)
        RellenarPanel(panelUsuariosInactivos, "Usuarios Inactivos", cntUsuariosInac)
        RellenarPanel(panelTotalUsuarios, "Total Usuarios", cntUsuariosTot)
    End Sub
    Private Sub btnUsuarios_Click(sender As Object, e As EventArgs) Handles btnUsuarios.Click
        ' Crear instancia del formulario de gestión de usuarios
        Dim gestionUsuariosForm As New frmGestionUsuarios1()

        ' Mostrar el formulario (modal o no modal según prefieras)
        gestionUsuariosForm.ShowDialog() ' Para modal (el usuario debe cerrar para volver al menú)
        ' gestionUsuariosForm.Show()    ' Para no modal (el formulario queda abierto junto con el menú)
    End Sub

    Private Sub btnLibros_Click(sender As Object, e As EventArgs) Handles btnLibros.Click
        ' Crear instancia del formulario de gestión de usuarios
        Dim gestionLibrosForm As New frmGestionLibros()

        ' Mostrar el formulario (modal o no modal según prefieras)
        gestionLibrosForm.ShowDialog() ' Para modal (el usuario debe cerrar para volver al menú)
        ' gestionUsuariosForm.Show()    ' Para no modal (el formulario queda abierto junto con el menú)
    End Sub

    Private Sub btnPrestamos_Click(sender As Object, e As EventArgs) Handles btnPrestamos.Click
        ' Crear instancia del formulario de gestión de usuarios
        Dim gestionPrestamosForm As New frmGestionPrestamos()

        ' Mostrar el formulario (modal o no modal según prefieras)
        gestionPrestamosForm.ShowDialog() ' Para modal (el usuario debe cerrar para volver al menú)
        ' gestionUsuariosForm.Show()    ' Para no modal (el formulario queda abierto junto con el menú)
    End Sub

    Private Sub btnReportes_Click(sender As Object, e As EventArgs) Handles btnReportes.Click
        ' Crear instancia del formulario de gestión de usuarios
        Dim gestionReportesForm As New frmReportes()

        ' Mostrar el formulario (modal o no modal según prefieras)
        gestionReportesForm.ShowDialog() ' Para modal (el usuario debe cerrar para volver al menú)
        ' gestionUsuariosForm.Show()    ' Para no modal (el formulario queda abierto junto con el menú)
    End Sub


    Private Function GetCount(sql As String) As Integer
        Dim rutaBD As String = Path.Combine(Application.StartupPath, "biblioteca.db")
        If Not File.Exists(rutaBD) Then
            Throw New FileNotFoundException($"Base de datos no encontrada: {rutaBD}")
        End If

        Dim csb = New SQLiteConnectionStringBuilder() With {
            .DataSource = rutaBD,
            .Version = 3,
            .ForeignKeys = True
        }

        Using cn As New SQLiteConnection(csb.ConnectionString)
            cn.Open()
            Using cmd As New SQLiteCommand(sql, cn)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    Private Sub RellenarPanel(p As Panel, titulo As String, valor As Integer)
        p.Controls.Clear()
        p.BorderStyle = BorderStyle.FixedSingle
        p.Padding = New Padding(5)

        Dim lblTit As New Label With {
            .AutoSize = False,
            .Text = titulo,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Dock = DockStyle.Top,
            .Height = CInt(p.Height * 0.25),
            .ForeColor = Color.Black,
            .BackColor = Color.Transparent
        }

        Dim lblVal As New Label With {
            .AutoSize = False,
            .Text = valor.ToString("N0"),
            .Font = New Font("Segoe UI", 28, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Dock = DockStyle.Fill,
            .ForeColor = Color.Black,
            .BackColor = Color.Transparent
        }

        p.Controls.Add(lblVal)
        p.Controls.Add(lblTit)

        Select Case titulo
            Case "Libros Disponibles" : p.BackColor = Color.LightGreen
            Case "Libros Prestados" : p.BackColor = Color.LightBlue
            Case "Libros Vencidos" : p.BackColor = Color.LightCoral
            Case "Usuarios Activos" : p.BackColor = Color.Khaki
            Case "Usuarios Suspendidos" : p.BackColor = Color.Orange
            Case "Usuarios Inactivos" : p.BackColor = Color.LightGray
            Case "Total Usuarios" : p.BackColor = Color.Silver
            Case Else : p.BackColor = Color.WhiteSmoke
        End Select

        p.Visible = True
        p.BringToFront()
        p.Refresh()
    End Sub

End Class
