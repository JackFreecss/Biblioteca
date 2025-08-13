
Imports System.Data.SQLite
Imports System.IO
Imports System.Windows.Forms
Imports System.Linq

Public Class frmGestionUsuarios1
    Inherits Form

    ' Ruta fija de la base de datos
    Private ReadOnly rutaBD As String = "C:\Users\jacob\source\repos\biblioteca\biblioteca\biblioteca.db"

    ' Controles principales
    Private lblTotalUsuarios As Label
    Private lblUsuariosActivos As Label
    Private lblUsuariosSuspendidos As Label
    Private lblUsuariosConMulta As Label
    Private txtBuscar As TextBox
    Private cmbEstado As ComboBox
    Private flpUsuarios As FlowLayoutPanel
    Private btnAgregarUsuario As Button

    Public Sub New()
        Me.Text = "Gestión de Usuarios"
        Me.Size = New Size(900, 600)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Estadísticas
        lblTotalUsuarios = New Label() With {.Text = "Total Usuarios: 0", .Size = New Size(200, 50), .Location = New Point(10, 10), .Font = New Font("Segoe UI", 12, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter, .BackColor = Color.LightGray}
        lblUsuariosActivos = New Label() With {.Text = "Usuarios Activos: 0", .Size = New Size(200, 50), .Location = New Point(220, 10), .Font = New Font("Segoe UI", 12, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter, .BackColor = Color.LightGreen}
        lblUsuariosSuspendidos = New Label() With {.Text = "Usuarios Suspendidos: 0", .Size = New Size(200, 50), .Location = New Point(430, 10), .Font = New Font("Segoe UI", 12, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter, .BackColor = Color.LightCoral}
        lblUsuariosConMulta = New Label() With {.Text = "Usuarios con Multa: 0", .Size = New Size(200, 50), .Location = New Point(640, 10), .Font = New Font("Segoe UI", 12, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter, .BackColor = Color.Khaki}

        ' Botón para agregar usuarios
        btnAgregarUsuario = New Button() With {.Text = "Agregar Usuario", .Size = New Size(150, 30), .Location = New Point(750, 75)}
        AddHandler btnAgregarUsuario.Click, AddressOf AgregarUsuario

        ' Filtro
        txtBuscar = New TextBox() With {.PlaceholderText = "Buscar por nombre o correo...", .Size = New Size(400, 25), .Location = New Point(10, 75)}
        AddHandler txtBuscar.TextChanged, AddressOf FiltrarYMostrarUsuarios
        cmbEstado = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Size = New Size(150, 25), .Location = New Point(420, 75)}
        cmbEstado.Items.AddRange(New String() {"Todos", "Activo", "Suspendido", "Inactivo"})
        cmbEstado.SelectedIndex = 0
        AddHandler cmbEstado.SelectedIndexChanged, AddressOf FiltrarYMostrarUsuarios

        ' Panel de tarjetas
        flpUsuarios = New FlowLayoutPanel() With {.Location = New Point(10, 110), .Size = New Size(860, 440), .AutoScroll = True, .FlowDirection = FlowDirection.TopDown, .WrapContents = False}

        ' Agregar controles
        Me.Controls.AddRange(New Control() {lblTotalUsuarios, lblUsuariosActivos, lblUsuariosSuspendidos, lblUsuariosConMulta, txtBuscar, cmbEstado, flpUsuarios, btnAgregarUsuario})

        ' Cargar datos iniciales
        LoadData()
    End Sub

    Private Class UsuarioInfo
        Public Property id As Integer
        Public Property nombre As String
        Public Property correo As String
        Public Property telefono As String
        Public Property direccion As String
        Public Property rol_usuario As String
        Public Property estado As String
        Public Property prestamosActivos As Integer
        Public Property prestamosTotales As Integer
        Public Property multasTotales As Decimal
    End Class

    Private listaUsuarios As List(Of UsuarioInfo)

    Private Sub LoadData()
        listaUsuarios = New List(Of UsuarioInfo)()
        If Not File.Exists(rutaBD) Then
            MessageBox.Show("Base de datos no encontrada: " & rutaBD)
            Return
        End If

        Dim csb = New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}
        Using cn As New SQLiteConnection(csb.ConnectionString)
            cn.Open()
            Using cmdU As New SQLiteCommand("SELECT * FROM Usuario", cn)
                Using rdr = cmdU.ExecuteReader()
                    While rdr.Read()
                        Dim u = New UsuarioInfo() With {
                            .id = Convert.ToInt32(rdr("id")),
                            .nombre = rdr("nombre").ToString(),
                            .correo = If(IsDBNull(rdr("correo")), "", rdr("correo").ToString()),
                            .telefono = If(IsDBNull(rdr("telefono")), "", rdr("telefono").ToString()),
                            .direccion = If(IsDBNull(rdr("direccion")), "", rdr("direccion").ToString()),
                            .rol_usuario = If(IsDBNull(rdr("rol_usuario")), "", rdr("rol_usuario").ToString()),
                            .estado = If(IsDBNull(rdr("estado")), "", rdr("estado").ToString())
                        }
                        listaUsuarios.Add(u)
                    End While
                End Using
            End Using
            For Each u In listaUsuarios
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM Prestamo1 WHERE id_usuario=@id AND estado='Activo'", cn)
                    cmd.Parameters.AddWithValue("@id", u.id)
                    u.prestamosActivos = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM Prestamo1 WHERE id_usuario=@id", cn)
                    cmd.Parameters.AddWithValue("@id", u.id)
                    u.prestamosTotales = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
                Using cmd As New SQLiteCommand("SELECT IFNULL(SUM(multa),0) FROM Prestamo1 WHERE id_usuario=@id", cn)
                    cmd.Parameters.AddWithValue("@id", u.id)
                    u.multasTotales = Convert.ToDecimal(cmd.ExecuteScalar())
                End Using
            Next
        End Using

        UpdateStats()
        FiltrarYMostrarUsuarios(Nothing, Nothing)
    End Sub

    Private Sub UpdateStats()
        lblTotalUsuarios.Text = $"Total Usuarios: {listaUsuarios.Count}"
        lblUsuariosActivos.Text = $"Usuarios Activos: {listaUsuarios.Where(Function(x) x.estado = "Activo").Count()}"
        lblUsuariosSuspendidos.Text = $"Usuarios Suspendidos: {listaUsuarios.Where(Function(x) x.estado = "Suspendido").Count()}"
        lblUsuariosConMulta.Text = $"Usuarios con Multa: {listaUsuarios.Where(Function(x) x.multasTotales > 0).Count()}"
    End Sub

    Private Sub FiltrarYMostrarUsuarios(sender As Object, e As EventArgs)
        flpUsuarios.Controls.Clear()
        Dim txt = txtBuscar.Text.Trim().ToLower()
        Dim est = cmbEstado.SelectedItem.ToString()
        For Each u In listaUsuarios.Where(Function(x) _
                                             (String.IsNullOrEmpty(txt) OrElse x.nombre.ToLower().Contains(txt) OrElse x.correo.ToLower().Contains(txt)) AndAlso
                                             (est = "Todos" OrElse x.estado = est))
            flpUsuarios.Controls.Add(CrearTarjeta(u))
        Next
    End Sub

    Private Function CrearTarjeta(u As UsuarioInfo) As Panel
        Dim p = New Panel() With {.Size = New Size(830, 100), .BorderStyle = BorderStyle.FixedSingle, .Margin = New Padding(5)}
        Dim y0 As Integer = 10
        Dim gapY As Integer = 20
        p.Controls.Add(New Label() With {.Text = $"Nombre: {u.nombre}", .Location = New Point(10, y0), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Correo: {u.correo}", .Location = New Point(10, y0 + gapY), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Teléfono: {u.telefono}", .Location = New Point(200, y0), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Dirección: {u.direccion}", .Location = New Point(200, y0 + gapY), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Rol: {u.rol_usuario}", .Location = New Point(400, y0), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Estado: {u.estado}", .Location = New Point(400, y0 + gapY), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Activos: {u.prestamosActivos}", .Location = New Point(550, y0), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Totales: {u.prestamosTotales}", .Location = New Point(550, y0 + gapY), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = $"Multas: ${u.multasTotales:F2}", .Location = New Point(650, y0 + 2 * gapY), .AutoSize = True, .ForeColor = Color.DarkRed})
        Dim btnE As Button = New Button() With {.Text = "Editar", .Size = New Size(75, 25), .Location = New Point(680, y0)}
        AddHandler btnE.Click, Sub() EditUsuario(u)
        Dim btnD As Button = New Button() With {.Text = "Eliminar", .Size = New Size(75, 25), .Location = New Point(680, y0 + gapY)}
        AddHandler btnD.Click, Sub() DeleteUsuario(u.id)
        Dim btnL As Button = New Button() With {.Text = "Ver Préstamos", .Size = New Size(90, 25), .Location = New Point(760, y0)}
        AddHandler btnL.Click, Sub() ShowPrestamos(u.id)
        p.Controls.AddRange(New Control() {btnE, btnD, btnL})
        Return p
    End Function

    Private Sub EditUsuario(u As UsuarioInfo)
        Using frm As New Form() With {.Text = $"Editar Usuario {u.id}", .Size = New Size(400, 400), .StartPosition = FormStartPosition.CenterParent}
            Dim labels() As String = {"Nombre", "Correo", "Teléfono", "Dirección"}
            Dim tbs As New Dictionary(Of String, TextBox)
            For i As Integer = 0 To labels.Length - 1
                Dim lbl As Label = New Label() With {.Text = labels(i) & ":", .Location = New Point(20, 20 + i * 40)}
                Dim tb As TextBox = New TextBox() With {.Location = New Point(120, 18 + i * 40), .Width = 230}
                Select Case labels(i)
                    Case "Nombre"
                        tb.Text = u.nombre
                    Case "Correo"
                        tb.Text = u.correo
                    Case "Teléfono"
                        tb.Text = u.telefono
                    Case "Dirección"
                        tb.Text = u.direccion
                End Select
                tbs(labels(i)) = tb
                frm.Controls.Add(lbl)
                frm.Controls.Add(tb)
            Next
            Dim lblRol As Label = New Label() With {.Text = "Rol:", .Location = New Point(20, 20 + 4 * 40)}
            Dim cbRol As ComboBox = New ComboBox() With {.Location = New Point(120, 18 + 4 * 40), .Width = 230, .DropDownStyle = ComboBoxStyle.DropDownList}
            cbRol.Items.AddRange(New String() {"Estudiante", "General", "Docente"})
            cbRol.SelectedItem = u.rol_usuario
            frm.Controls.Add(lblRol)
            frm.Controls.Add(cbRol)
            Dim lblEst As Label = New Label() With {.Text = "Estado:", .Location = New Point(20, 20 + 5 * 40)}
            Dim cbEst As ComboBox = New ComboBox() With {.Location = New Point(120, 18 + 5 * 40), .Width = 230, .DropDownStyle = ComboBoxStyle.DropDownList}
            cbEst.Items.AddRange(New String() {"Activo", "Suspendido", "Inactivo"})
            cbEst.SelectedItem = u.estado
            frm.Controls.Add(lblEst)
            frm.Controls.Add(cbEst)
            Dim btnSave As Button = New Button() With {.Text = "Guardar", .Location = New Point(120, 20 + 6 * 40)}
            AddHandler btnSave.Click, Sub()
                                          Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                                              cn.Open()
                                              Using cmd As New SQLiteCommand("UPDATE Usuario SET nombre=@n, correo=@c, telefono=@t, direccion=@d, rol_usuario=@r, estado=@s WHERE id=@id", cn)
                                                  cmd.Parameters.AddWithValue("@n", tbs("Nombre").Text)
                                                  cmd.Parameters.AddWithValue("@c", tbs("Correo").Text)
                                                  cmd.Parameters.AddWithValue("@t", tbs("Teléfono").Text)
                                                  cmd.Parameters.AddWithValue("@d", tbs("Dirección").Text)
                                                  cmd.Parameters.AddWithValue("@r", cbRol.SelectedItem)
                                                  cmd.Parameters.AddWithValue("@s", cbEst.SelectedItem)
                                                  cmd.Parameters.AddWithValue("@id", u.id)
                                                  cmd.ExecuteNonQuery()
                                              End Using
                                          End Using
                                          frm.DialogResult = DialogResult.OK
                                      End Sub
            Dim btnCancel As Button = New Button() With {.Text = "Cancelar", .Location = New Point(220, 20 + 6 * 40)}
            AddHandler btnCancel.Click, Sub() frm.DialogResult = DialogResult.Cancel
            frm.Controls.Add(btnSave)
            frm.Controls.Add(btnCancel)
            If frm.ShowDialog() = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub DeleteUsuario(id As Integer)
        If MessageBox.Show("¿Eliminar usuario?", "Confirmar", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                cn.Open()
                Using cmd As New SQLiteCommand("DELETE FROM Usuario WHERE id=@id", cn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
        End If
    End Sub

    Private Sub ShowPrestamos(id As Integer)
        Using frm As New Form() With {.Text = $"Préstamos Usuario {id}", .Size = New Size(600, 400), .StartPosition = FormStartPosition.CenterParent}
            Dim dt As New DataTable()
            Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                cn.Open()
                Using cmd As New SQLiteCommand("SELECT * FROM Prestamo1 WHERE id_usuario=@id", cn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using rdr = cmd.ExecuteReader()
                        dt.Load(rdr)
                    End Using
                End Using
            End Using
            Dim dgv As New DataGridView() With {.Dock = DockStyle.Fill, .ReadOnly = True, .DataSource = dt, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}
            frm.Controls.Add(dgv)
            frm.ShowDialog()
        End Using
    End Sub

    ' Nuevo método para agregar usuario
    Private Sub AgregarUsuario()
        Using frm As New Form() With {.Text = "Agregar Nuevo Usuario", .Size = New Size(400, 450), .StartPosition = FormStartPosition.CenterParent}
            ' Controles para entrada
            Dim labels() As String = {"Nombre", "Correo", "Teléfono", "Dirección"}
            Dim tbs As New Dictionary(Of String, TextBox)
            For i As Integer = 0 To labels.Length - 1
                Dim lbl As New Label() With {.Text = labels(i) & ":", .Location = New Point(20, 20 + i * 40)}
                Dim tb As New TextBox() With {.Location = New Point(120, 18 + i * 40), .Width = 230}
                tbs(labels(i)) = tb
                frm.Controls.Add(lbl)
                frm.Controls.Add(tb)
            Next
            ' Rol
            Dim lblRol As New Label() With {.Text = "Rol:", .Location = New Point(20, 20 + 4 * 40)}
            Dim cbRol As New ComboBox() With {.Location = New Point(120, 18 + 4 * 40), .Width = 230, .DropDownStyle = ComboBoxStyle.DropDownList}
            cbRol.Items.AddRange(New String() {"Estudiante", "General", "Docente"})
            cbRol.SelectedIndex = 0
            frm.Controls.Add(lblRol)
            frm.Controls.Add(cbRol)
            ' Estado
            Dim lblEst As New Label() With {.Text = "Estado:", .Location = New Point(20, 20 + 5 * 40)}
            Dim cbEst As New ComboBox() With {.Location = New Point(120, 18 + 5 * 40), .Width = 230, .DropDownStyle = ComboBoxStyle.DropDownList}
            cbEst.Items.AddRange(New String() {"Activo", "Suspendido", "Inactivo"})
            cbEst.SelectedItem = "Activo"
            frm.Controls.Add(lblEst)
            frm.Controls.Add(cbEst)
            ' Botones
            Dim btnSave As New Button() With {.Text = "Guardar", .Location = New Point(120, 20 + 6 * 40)}
            AddHandler btnSave.Click, Sub()
                                          ' Insertar en BD
                                          Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                                              cn.Open()
                                              Using cmd As New SQLiteCommand("INSERT INTO Usuario(nombre, correo, telefono, direccion, rol_usuario, estado, fecha_registro) VALUES(@n,@c,@t,@d,@r,@s,@f)", cn)
                                                  cmd.Parameters.AddWithValue("@n", tbs("Nombre").Text)
                                                  cmd.Parameters.AddWithValue("@c", tbs("Correo").Text)
                                                  cmd.Parameters.AddWithValue("@t", tbs("Teléfono").Text)
                                                  cmd.Parameters.AddWithValue("@d", tbs("Dirección").Text)
                                                  cmd.Parameters.AddWithValue("@r", cbRol.SelectedItem)
                                                  cmd.Parameters.AddWithValue("@s", cbEst.SelectedItem)
                                                  cmd.Parameters.AddWithValue("@f", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                                                  cmd.ExecuteNonQuery()
                                              End Using
                                          End Using
                                          frm.DialogResult = DialogResult.OK
                                      End Sub
            Dim btnCancel As New Button() With {.Text = "Cancelar", .Location = New Point(220, 20 + 6 * 40)}
            AddHandler btnCancel.Click, Sub() frm.DialogResult = DialogResult.Cancel
            frm.Controls.Add(btnSave)
            frm.Controls.Add(btnCancel)
            If frm.ShowDialog() = DialogResult.OK Then LoadData()
        End Using
    End Sub
End Class