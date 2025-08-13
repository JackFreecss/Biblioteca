Imports System.Data.SQLite
Imports System.IO
Imports System.Windows.Forms
Imports System.Linq
Imports System.Drawing

' Un solo archivo que contiene el formulario principal y el módulo de arranque.
Public Class frmGestionLibros
    Inherits Form

    ' Ruta fija de la base de datos (ajusta si hace falta)
    Private ReadOnly rutaBD As String = "C:\Users\jacob\source\repos\biblioteca\biblioteca\biblioteca.db"

    ' Controles principales
    Private txtBuscar As TextBox
    Private cmbEstadoLibro As ComboBox
    Private btnAgregarLibro As Button
    Private flpLibros As FlowLayoutPanel
    Private lblInfo As Label

    ' Lista en memoria
    Private listaLibros As List(Of LibroInfo)

    Public Sub New()
        Me.Text = "Gestión de Libros"
        Me.Size = New Size(980, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Buscador
        txtBuscar = New TextBox() With {
            .PlaceholderText = "Buscar por título o autor...",
            .Size = New Size(480, 26),
            .Location = New Point(10, 10)
        }
        AddHandler txtBuscar.TextChanged, AddressOf FiltrarYMostrarLibros

        ' Combo de estado del libro (según tu tabla: Disponible, Prestado, Vencido)
        cmbEstadoLibro = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Size = New Size(160, 26),
            .Location = New Point(500, 10)
        }
        cmbEstadoLibro.Items.AddRange(New String() {"Todos", "Disponible", "Prestado", "Vencido"})
        cmbEstadoLibro.SelectedIndex = 0
        AddHandler cmbEstadoLibro.SelectedIndexChanged, AddressOf FiltrarYMostrarLibros

        ' Botón agregar libro
        btnAgregarLibro = New Button() With {
            .Text = "Agregar Libro",
            .Size = New Size(120, 30),
            .Location = New Point(680, 8)
        }
        AddHandler btnAgregarLibro.Click, AddressOf AgregarLibro

        ' Información
        lblInfo = New Label() With {
            .Text = "",
            .AutoSize = False,
            .Size = New Size(240, 26),
            .Location = New Point(810, 10),
            .TextAlign = ContentAlignment.MiddleLeft
        }

        ' Panel de tarjetas (cards)
        flpLibros = New FlowLayoutPanel() With {
            .Location = New Point(10, 50),
            .Size = New Size(950, 600),
            .AutoScroll = True,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False
        }

        Me.Controls.AddRange(New Control() {txtBuscar, cmbEstadoLibro, btnAgregarLibro, lblInfo, flpLibros})

        ' Cargar datos
        LoadData()
    End Sub

    ' --- Clases internas para manejo de datos en memoria ---
    Private Class LibroInfo
        Public Property id As Integer
        Public Property titulo As String
        Public Property autor As String
        Public Property isbn As String
        Public Property categoria As String
        Public Property editorial As String
        Public Property anio As Integer?
        Public Property ubicacion As String
        Public Property estado As String ' Disponible/Prestado/Vencido
        ' Contadores derivados
        Public Property totalEjemplares As Integer
        Public Property disponibles As Integer
        Public Property prestadosActivos As Integer
        Public Property danados As Integer
    End Class

    Private Class EjemplarInfo
        Public Property id As Integer
        Public Property id_libro As Integer
        Public Property ubicacion As String
        Public Property estado As String ' Disponible/Prestado/Dañado
        Public Property descripcion As String
        Public Property modified As Boolean = False ' marca para guardar cambios
    End Class

    ' --- Carga inicial de libros desde la BD ---
    Private Sub LoadData()
        listaLibros = New List(Of LibroInfo)()

        If Not File.Exists(rutaBD) Then
            MessageBox.Show("Base de datos no encontrada: " & rutaBD, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim csb = New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}
        Using cn As New SQLiteConnection(csb.ConnectionString)
            cn.Open()
            ' Traer libros
            Using cmd As New SQLiteCommand("SELECT id, titulo, autor, isbn, categoria, editorial, anio, ubicacion, estado FROM libro1", cn)
                Using rdr = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim lb As New LibroInfo With {
                            .id = Convert.ToInt32(rdr("id")),
                            .titulo = rdr("titulo").ToString(),
                            .autor = rdr("autor").ToString(),
                            .isbn = If(IsDBNull(rdr("isbn")), "", rdr("isbn").ToString()),
                            .categoria = If(IsDBNull(rdr("categoria")), "", rdr("categoria").ToString()),
                            .editorial = If(IsDBNull(rdr("editorial")), "", rdr("editorial").ToString()),
                            .anio = If(IsDBNull(rdr("anio")), CType(Nothing, Integer?), Convert.ToInt32(rdr("anio"))),
                            .ubicacion = If(IsDBNull(rdr("ubicacion")), "", rdr("ubicacion").ToString()),
                            .estado = If(IsDBNull(rdr("estado")), "Disponible", rdr("estado").ToString())
                        }
                        listaLibros.Add(lb)
                    End While
                End Using
            End Using

            ' Calcular contadores para cada libro
            For Each lb In listaLibros
                Using cmdTot As New SQLiteCommand("SELECT COUNT(*) FROM ejemplar1 WHERE id_libro=@id", cn)
                    cmdTot.Parameters.AddWithValue("@id", lb.id)
                    lb.totalEjemplares = Convert.ToInt32(cmdTot.ExecuteScalar())
                End Using
                Using cmdDisp As New SQLiteCommand("SELECT COUNT(*) FROM ejemplar1 WHERE id_libro=@id AND estado='Disponible'", cn)
                    cmdDisp.Parameters.AddWithValue("@id", lb.id)
                    lb.disponibles = Convert.ToInt32(cmdDisp.ExecuteScalar())
                End Using
                Using cmdDan As New SQLiteCommand("SELECT COUNT(*) FROM ejemplar1 WHERE id_libro=@id AND estado='Dañado'", cn)
                    cmdDan.Parameters.AddWithValue("@id", lb.id)
                    lb.danados = Convert.ToInt32(cmdDan.ExecuteScalar())
                End Using
                Using cmdPrest As New SQLiteCommand("SELECT COUNT(*) FROM Prestamo1 WHERE id_libro=@id AND estado='Activo'", cn)
                    cmdPrest.Parameters.AddWithValue("@id", lb.id)
                    lb.prestadosActivos = Convert.ToInt32(cmdPrest.ExecuteScalar())
                End Using
            Next
        End Using

        lblInfo.Text = $"Libros cargados: {listaLibros.Count}"
        FiltrarYMostrarLibros(Nothing, Nothing)
    End Sub

    ' --- Filtrado por texto y estado ---
    Private Sub FiltrarYMostrarLibros(sender As Object, e As EventArgs)
        flpLibros.Controls.Clear()
        Dim txt = txtBuscar.Text.Trim().ToLower()
        Dim est = cmbEstadoLibro.SelectedItem.ToString()

        Dim listaFiltrada = listaLibros.Where(Function(x) _
                                             (String.IsNullOrEmpty(txt) OrElse x.titulo.ToLower().Contains(txt) OrElse x.autor.ToLower().Contains(txt)) AndAlso
                                             (est = "Todos" OrElse x.estado = est)).ToList()

        For Each l In listaFiltrada
            flpLibros.Controls.Add(CrearTarjetaLibro(l))
        Next
    End Sub

    ' --- Crear la "card" para cada libro ---
    Private Function CrearTarjetaLibro(l As LibroInfo) As Panel
        Dim p As New Panel() With {
            .Size = New Size(920, 150),
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(6)
        }

        Dim paddingLeft As Integer = 10
        Dim y0 As Integer = 10

        ' Título y autor (grande)
        p.Controls.Add(New Label() With {
            .Text = l.titulo,
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .Location = New Point(paddingLeft, y0),
            .AutoSize = False,
            .Size = New Size(520, 26)
        })
        p.Controls.Add(New Label() With {
            .Text = "Autor: " & l.autor,
            .Font = New Font("Segoe UI", 9, FontStyle.Regular),
            .Location = New Point(paddingLeft, y0 + 30),
            .AutoSize = True
        })

        ' Total disponibles en verde (destacado)
        Dim lblDisponibles As New Label() With {
            .Text = $"Disponibles: {l.disponibles}",
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .Location = New Point(650, y0),
            .AutoSize = True,
            .ForeColor = Color.Green
        }
        p.Controls.Add(lblDisponibles)

        ' Rectángulo dividido en 3: Total (azul), Disponibles (verde), Prestado (rojo)
        Dim rectX As Integer = 650
        Dim rectY As Integer = y0 + 30
        Dim rectW As Integer = 240
        Dim rectH As Integer = 30
        ' Sub-rects (usamos panels)
        Dim w1 As Integer = CInt(rectW * 0.33)
        Dim w2 As Integer = CInt(rectW * 0.33)
        Dim w3 As Integer = rectW - w1 - w2

        Dim p1 As New Panel() With {.Location = New Point(rectX, rectY), .Size = New Size(w1, rectH), .BackColor = Color.LightBlue}
        Dim p2 As New Panel() With {.Location = New Point(rectX + w1, rectY), .Size = New Size(w2, rectH), .BackColor = Color.LightGreen}
        Dim p3 As New Panel() With {.Location = New Point(rectX + w1 + w2, rectY), .Size = New Size(w3, rectH), .BackColor = Color.LightCoral}

        p1.Controls.Add(New Label() With {.Text = $"Total: {l.totalEjemplares}", .AutoSize = False, .Size = New Size(w1, rectH), .TextAlign = ContentAlignment.MiddleCenter})
        p2.Controls.Add(New Label() With {.Text = $"Disp: {l.disponibles}", .AutoSize = False, .Size = New Size(w2, rectH), .TextAlign = ContentAlignment.MiddleCenter})
        p3.Controls.Add(New Label() With {.Text = $"Prest: {l.prestadosActivos}", .AutoSize = False, .Size = New Size(w3, rectH), .TextAlign = ContentAlignment.MiddleCenter})

        p.Controls.AddRange(New Control() {p1, p2, p3})

        ' Abajo: ISBN, categoría, editorial, año, ubicación
        Dim yInfo As Integer = rectY + rectH + 10
        p.Controls.Add(New Label() With {.Text = "ISBN: " & l.isbn, .Location = New Point(paddingLeft, yInfo), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = "Categoría: " & l.categoria, .Location = New Point(paddingLeft + 240, yInfo), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = "Editorial: " & l.editorial, .Location = New Point(paddingLeft + 460, yInfo), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = "Año: " & If(l.anio.HasValue, l.anio.ToString(), ""), .Location = New Point(paddingLeft + 640, yInfo), .AutoSize = True})
        p.Controls.Add(New Label() With {.Text = "Ubicación: " & l.ubicacion, .Location = New Point(paddingLeft + 730, yInfo), .AutoSize = True})

        ' Botones: Ver Ejemplares, Editar, Eliminar
        Dim btnEjemplares As New Button() With {.Text = "Ejemplares", .Size = New Size(95, 28), .Location = New Point(650, yInfo + 30)}
        AddHandler btnEjemplares.Click, Sub() VerEjemplares(l.id, l.titulo, l.autor, l.isbn)

        Dim btnEditar As New Button() With {.Text = "Editar", .Size = New Size(80, 28), .Location = New Point(755, yInfo + 30)}
        AddHandler btnEditar.Click, Sub() EditarLibro(l)

        Dim btnEliminar As New Button() With {.Text = "Eliminar", .Size = New Size(80, 28), .Location = New Point(840, yInfo + 30)}
        AddHandler btnEliminar.Click, Sub() EliminarLibro(l.id)

        p.Controls.AddRange(New Control() {btnEjemplares, btnEditar, btnEliminar})

        Return p
    End Function

    ' --- Agregar libro (ventana modal) ---
    Private Sub AgregarLibro()
        Using frm As New Form() With {
            .Text = "Agregar Nuevo Libro",
            .Size = New Size(480, 420),
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False
        }
            Dim labels() As String = {"Título", "Autor", "ISBN", "Categoría", "Editorial", "Año", "Ubicación", "Estado"}
            Dim controlsDict As New Dictionary(Of String, Control)

            For i As Integer = 0 To labels.Length - 1
                Dim lbl As New Label() With {.Text = labels(i) & ":", .Location = New Point(20, 20 + i * 40), .AutoSize = True}
                frm.Controls.Add(lbl)
                If labels(i) = "Estado" Then
                    Dim cb As New ComboBox() With {.Location = New Point(120, 18 + i * 40), .Width = 300, .DropDownStyle = ComboBoxStyle.DropDownList}
                    cb.Items.AddRange(New String() {"Disponible", "Prestado", "Vencido"})
                    cb.SelectedIndex = 0
                    controlsDict(labels(i)) = cb
                    frm.Controls.Add(cb)
                Else
                    Dim tb As New TextBox() With {.Location = New Point(120, 18 + i * 40), .Width = 300}
                    controlsDict(labels(i)) = tb
                    frm.Controls.Add(tb)
                End If
            Next

            Dim btnSave As New Button() With {.Text = "Guardar", .Location = New Point(120, 20 + labels.Length * 40), .Size = New Size(100, 30)}
            Dim btnCancel As New Button() With {.Text = "Cancelar", .Location = New Point(240, 20 + labels.Length * 40), .Size = New Size(100, 30)}
            AddHandler btnCancel.Click, Sub() frm.DialogResult = DialogResult.Cancel
            AddHandler btnSave.Click, Sub()
                                          ' Validaciones básicas
                                          Dim titulo = CType(controlsDict("Título"), TextBox).Text.Trim()
                                          Dim autor = CType(controlsDict("Autor"), TextBox).Text.Trim()
                                          Dim isbn = CType(controlsDict("ISBN"), TextBox).Text.Trim()
                                          If String.IsNullOrEmpty(titulo) OrElse String.IsNullOrEmpty(autor) OrElse String.IsNullOrEmpty(isbn) Then
                                              MessageBox.Show("Título, Autor e ISBN son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                              Return
                                          End If
                                          ' Insertar en BD
                                          Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                                              cn.Open()
                                              Using cmd As New SQLiteCommand("INSERT INTO libro1(titulo, autor, isbn, categoria, editorial, anio, ubicacion, estado) VALUES(@t,@a,@i,@c,@e,@an,@u,@st)", cn)
                                                  cmd.Parameters.AddWithValue("@t", titulo)
                                                  cmd.Parameters.AddWithValue("@a", autor)
                                                  cmd.Parameters.AddWithValue("@i", isbn)
                                                  cmd.Parameters.AddWithValue("@c", CType(controlsDict("Categoría"), TextBox).Text.Trim())
                                                  cmd.Parameters.AddWithValue("@e", CType(controlsDict("Editorial"), TextBox).Text.Trim())
                                                  Dim anioText = CType(controlsDict("Año"), TextBox).Text.Trim()
                                                  If Integer.TryParse(anioText, Nothing) Then cmd.Parameters.AddWithValue("@an", Convert.ToInt32(anioText)) Else cmd.Parameters.AddWithValue("@an", DBNull.Value)
                                                  cmd.Parameters.AddWithValue("@u", CType(controlsDict("Ubicación"), TextBox).Text.Trim())
                                                  cmd.Parameters.AddWithValue("@st", CType(controlsDict("Estado"), ComboBox).SelectedItem.ToString())
                                                  Try
                                                      cmd.ExecuteNonQuery()
                                                  Catch ex As Exception
                                                      MessageBox.Show("Error al insertar libro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                      Return
                                                  End Try
                                              End Using
                                          End Using
                                          frm.DialogResult = DialogResult.OK
                                      End Sub

            frm.Controls.AddRange(New Control() {btnSave, btnCancel})
            If frm.ShowDialog() = DialogResult.OK Then
                LoadData()
            End If
        End Using
    End Sub

    ' --- Editar libro ---
    Private Sub EditarLibro(l As LibroInfo)
        Using frm As New Form() With {
            .Text = $"Editar Libro ID {l.id}",
            .Size = New Size(480, 420),
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False
        }
            Dim labels() As String = {"Título", "Autor", "ISBN", "Categoría", "Editorial", "Año", "Ubicación", "Estado"}
            Dim controlsDict As New Dictionary(Of String, Control)

            For i As Integer = 0 To labels.Length - 1
                Dim lbl As New Label() With {.Text = labels(i) & ":", .Location = New Point(20, 20 + i * 40), .AutoSize = True}
                frm.Controls.Add(lbl)
                If labels(i) = "Estado" Then
                    Dim cb As New ComboBox() With {.Location = New Point(120, 18 + i * 40), .Width = 300, .DropDownStyle = ComboBoxStyle.DropDownList}
                    cb.Items.AddRange(New String() {"Disponible", "Prestado", "Vencido"})
                    cb.SelectedItem = l.estado
                    controlsDict(labels(i)) = cb
                    frm.Controls.Add(cb)
                Else
                    Dim tb As New TextBox() With {.Location = New Point(120, 18 + i * 40), .Width = 300}
                    Select Case labels(i)
                        Case "Título" : tb.Text = l.titulo
                        Case "Autor" : tb.Text = l.autor
                        Case "ISBN" : tb.Text = l.isbn
                        Case "Categoría" : tb.Text = l.categoria
                        Case "Editorial" : tb.Text = l.editorial
                        Case "Año" : tb.Text = If(l.anio.HasValue, l.anio.ToString(), "")
                        Case "Ubicación" : tb.Text = l.ubicacion
                    End Select
                    controlsDict(labels(i)) = tb
                    frm.Controls.Add(tb)
                End If
            Next

            Dim btnSave As New Button() With {.Text = "Guardar", .Location = New Point(120, 20 + labels.Length * 40), .Size = New Size(100, 30)}
            Dim btnCancel As New Button() With {.Text = "Cancelar", .Location = New Point(240, 20 + labels.Length * 40), .Size = New Size(100, 30)}
            AddHandler btnCancel.Click, Sub() frm.DialogResult = DialogResult.Cancel
            AddHandler btnSave.Click, Sub()
                                          Dim titulo = CType(controlsDict("Título"), TextBox).Text.Trim()
                                          Dim autor = CType(controlsDict("Autor"), TextBox).Text.Trim()
                                          Dim isbn = CType(controlsDict("ISBN"), TextBox).Text.Trim()
                                          If String.IsNullOrEmpty(titulo) OrElse String.IsNullOrEmpty(autor) OrElse String.IsNullOrEmpty(isbn) Then
                                              MessageBox.Show("Título, Autor e ISBN son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                              Return
                                          End If
                                          Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                                              cn.Open()
                                              Using cmd As New SQLiteCommand("UPDATE libro1 SET titulo=@t, autor=@a, isbn=@i, categoria=@c, editorial=@e, anio=@an, ubicacion=@u, estado=@st WHERE id=@id", cn)
                                                  cmd.Parameters.AddWithValue("@t", titulo)
                                                  cmd.Parameters.AddWithValue("@a", autor)
                                                  cmd.Parameters.AddWithValue("@i", isbn)
                                                  cmd.Parameters.AddWithValue("@c", CType(controlsDict("Categoría"), TextBox).Text.Trim())
                                                  cmd.Parameters.AddWithValue("@e", CType(controlsDict("Editorial"), TextBox).Text.Trim())
                                                  Dim anioText = CType(controlsDict("Año"), TextBox).Text.Trim()
                                                  If Integer.TryParse(anioText, Nothing) Then cmd.Parameters.AddWithValue("@an", Convert.ToInt32(anioText)) Else cmd.Parameters.AddWithValue("@an", DBNull.Value)
                                                  cmd.Parameters.AddWithValue("@u", CType(controlsDict("Ubicación"), TextBox).Text.Trim())
                                                  cmd.Parameters.AddWithValue("@st", CType(controlsDict("Estado"), ComboBox).SelectedItem.ToString())
                                                  cmd.Parameters.AddWithValue("@id", l.id)
                                                  Try
                                                      cmd.ExecuteNonQuery()
                                                  Catch ex As Exception
                                                      MessageBox.Show("Error al actualizar libro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                      Return
                                                  End Try
                                              End Using
                                          End Using
                                          frm.DialogResult = DialogResult.OK
                                      End Sub

            frm.Controls.AddRange(New Control() {btnSave, btnCancel})
            If frm.ShowDialog() = DialogResult.OK Then
                LoadData()
            End If
        End Using
    End Sub

    ' --- Eliminar libro (con cascade sobre ejemplares y préstamos relacionados) ---
    Private Sub EliminarLibro(id As Integer)
        If MessageBox.Show("¿Eliminar libro y todos sus ejemplares y préstamos relacionados?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                cn.Open()
                Using tr = cn.BeginTransaction()
                    Try
                        ' Borrar préstamos relacionados (si existen)
                        Using cmdp As New SQLiteCommand("DELETE FROM Prestamo1 WHERE id_libro=@id", cn, tr)
                            cmdp.Parameters.AddWithValue("@id", id)
                            cmdp.ExecuteNonQuery()
                        End Using
                        ' Borrar ejemplares relacionados
                        Using cmde As New SQLiteCommand("DELETE FROM ejemplar1 WHERE id_libro=@id", cn, tr)
                            cmde.Parameters.AddWithValue("@id", id)
                            cmde.ExecuteNonQuery()
                        End Using
                        ' Borrar libro
                        Using cmdl As New SQLiteCommand("DELETE FROM libro1 WHERE id=@id", cn, tr)
                            cmdl.Parameters.AddWithValue("@id", id)
                            cmdl.ExecuteNonQuery()
                        End Using
                        tr.Commit()
                    Catch ex As Exception
                        tr.Rollback()
                        MessageBox.Show("Error al eliminar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
            LoadData()
        End If
    End Sub

    ' --- Ver ejemplares (ventana modal con edición y conteos) ---
    Private Sub VerEjemplares(id_libro As Integer, titulo As String, autor As String, isbn As String)
        ' Cargar datos de ejemplares para el libro
        Dim listaEjemplares As New List(Of EjemplarInfo)()
        If Not File.Exists(rutaBD) Then
            MessageBox.Show("Base de datos no encontrada: " & rutaBD, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Dim total As Integer = 0
        Dim disponibles As Integer = 0
        Dim prestamosActivos As Integer = 0
        Dim danados As Integer = 0

        Dim csb = New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}
        Using cn As New SQLiteConnection(csb.ConnectionString)
            cn.Open()
            Using cmde As New SQLiteCommand("SELECT id, id_libro, ubicacion, estado, descripcion FROM ejemplar1 WHERE id_libro=@id", cn)
                cmde.Parameters.AddWithValue("@id", id_libro)
                Using rdr = cmde.ExecuteReader()
                    While rdr.Read()
                        Dim ej As New EjemplarInfo With {
                            .id = Convert.ToInt32(rdr("id")),
                            .id_libro = Convert.ToInt32(rdr("id_libro")),
                            .ubicacion = If(IsDBNull(rdr("ubicacion")), "", rdr("ubicacion").ToString()),
                            .estado = If(IsDBNull(rdr("estado")), "Disponible", rdr("estado").ToString()),
                            .descripcion = If(IsDBNull(rdr("descripcion")), "", rdr("descripcion").ToString())
                        }
                        listaEjemplares.Add(ej)
                    End While
                End Using
            End Using

            ' Contadores
            Using cmdTot As New SQLiteCommand("SELECT COUNT(*) FROM ejemplar1 WHERE id_libro=@id", cn)
                cmdTot.Parameters.AddWithValue("@id", id_libro)
                total = Convert.ToInt32(cmdTot.ExecuteScalar())
            End Using
            Using cmdDisp As New SQLiteCommand("SELECT COUNT(*) FROM ejemplar1 WHERE id_libro=@id AND estado='Disponible'", cn)
                cmdDisp.Parameters.AddWithValue("@id", id_libro)
                disponibles = Convert.ToInt32(cmdDisp.ExecuteScalar())
            End Using
            Using cmdDan As New SQLiteCommand("SELECT COUNT(*) FROM ejemplar1 WHERE id_libro=@id AND estado='Dañado'", cn)
                cmdDan.Parameters.AddWithValue("@id", id_libro)
                danados = Convert.ToInt32(cmdDan.ExecuteScalar())
            End Using
            Using cmdPrest As New SQLiteCommand("SELECT COUNT(*) FROM Prestamo1 WHERE id_libro=@id AND estado='Activo'", cn)
                cmdPrest.Parameters.AddWithValue("@id", id_libro)
                prestamosActivos = Convert.ToInt32(cmdPrest.ExecuteScalar())
            End Using
        End Using

        ' Construir la ventana modal
        Using frm As New Form() With {
            .Text = $"Ejemplares — {titulo} ",
            .Size = New Size(760, 600),
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False
        }
            ' Encabezado con título y contadores
            Dim lblTitulo As New Label() With {.Text = $"{titulo} — Ejemplares", .Font = New Font("Segoe UI", 12, FontStyle.Bold), .Location = New Point(12, 8), .AutoSize = True}
            Dim lblAutorIsbn As New Label() With {.Text = $"Autor: {autor}    ISBN: {isbn}", .Location = New Point(12, 36), .AutoSize = True}
            frm.Controls.AddRange(New Control() {lblTitulo, lblAutorIsbn})

            Dim lblTot As New Label() With {.Text = $"Total: {total}", .Location = New Point(12, 66), .AutoSize = True}
            Dim lblDisp As New Label() With {.Text = $"Disponibles: {disponibles}", .Location = New Point(120, 66), .AutoSize = True, .ForeColor = Color.Green}
            Dim lblPrest As New Label() With {.Text = $"Préstamos Activos: {prestamosActivos}", .Location = New Point(300, 66), .AutoSize = True}
            Dim lblDan As New Label() With {.Text = $"Dañados: {danados}", .Location = New Point(520, 66), .AutoSize = True, .ForeColor = Color.DarkRed}
            frm.Controls.AddRange(New Control() {lblTot, lblDisp, lblPrest, lblDan})

            ' Subtítulo ejemplares individuales
            Dim lblSub As New Label() With {.Text = "Ejemplares individuales:", .Font = New Font("Segoe UI", 10, FontStyle.Bold), .Location = New Point(12, 96), .AutoSize = True}
            frm.Controls.Add(lblSub)

            ' Panel con cards por ejemplar
            Dim flpEjemplares As New FlowLayoutPanel() With {
                .Location = New Point(12, 120),
                .Size = New Size(720, 380),
                .AutoScroll = True,
                .FlowDirection = FlowDirection.TopDown,
                .WrapContents = False
            }
            frm.Controls.Add(flpEjemplares)

            ' Llenar cards de ejemplares
            For Each ej In listaEjemplares
                Dim p As New Panel() With {.Size = New Size(700, 90), .BorderStyle = BorderStyle.FixedSingle, .Margin = New Padding(5)}
                ' Datos: Título del libro (mostramos título), autor, isbn (repetidos arriba pero solicitado)
                p.Controls.Add(New Label() With {.Text = $"Ejemplar ID: {ej.id}", .Location = New Point(10, 8), .AutoSize = True})
                p.Controls.Add(New Label() With {.Text = $"Ubicación: {ej.ubicacion}", .Location = New Point(10, 28), .AutoSize = True})
                p.Controls.Add(New Label() With {.Text = $"Descripción: {ej.descripcion}", .Location = New Point(10, 48), .AutoSize = True})

                ' Estado (colorear el fondo de un panel pequeño)
                Dim estadoPanel As New Panel() With {.Size = New Size(100, 24), .Location = New Point(560, 10)}
                Select Case ej.estado
                    Case "Disponible"
                        estadoPanel.BackColor = Color.LightGreen
                    Case "Prestado"
                        estadoPanel.BackColor = Color.LightBlue
                    Case "Dañado"
                        estadoPanel.BackColor = Color.LightCoral
                    Case Else
                        estadoPanel.BackColor = Color.LightGray
                End Select
                estadoPanel.BorderStyle = BorderStyle.FixedSingle
                estadoPanel.Controls.Add(New Label() With {.Text = ej.estado, .AutoSize = False, .Size = estadoPanel.Size, .TextAlign = ContentAlignment.MiddleCenter})
                p.Controls.Add(estadoPanel)

                ' Botón editar (abre modal por ejemplar)
                Dim btnEditarEjemplar As New Button() With {.Text = "Editar", .Size = New Size(70, 26), .Location = New Point(560, 40)}
                AddHandler btnEditarEjemplar.Click, Sub()
                                                        EditarEjemplarModal(ej, flpEjemplares)
                                                    End Sub
                p.Controls.Add(btnEditarEjemplar)

                ' Combo in-place para cambiar estado rápido (y marcar modified)
                Dim cbEstado As New ComboBox() With {.Location = New Point(460, 40), .Size = New Size(90, 26), .DropDownStyle = ComboBoxStyle.DropDownList}
                cbEstado.Items.AddRange(New String() {"Disponible", "Prestado", "Dañado"})
                cbEstado.SelectedItem = ej.estado
                AddHandler cbEstado.SelectedIndexChanged, Sub()
                                                              Dim nuevo As String = cbEstado.SelectedItem.ToString()
                                                              If nuevo <> ej.estado Then
                                                                  ej.estado = nuevo
                                                                  ej.modified = True
                                                                  ' actualizar color visualmente
                                                                  Select Case nuevo
                                                                      Case "Disponible" : estadoPanel.BackColor = Color.LightGreen
                                                                      Case "Prestado" : estadoPanel.BackColor = Color.LightBlue
                                                                      Case "Dañado" : estadoPanel.BackColor = Color.LightCoral
                                                                      Case Else : estadoPanel.BackColor = Color.LightGray
                                                                  End Select
                                                              End If
                                                          End Sub
                p.Controls.Add(cbEstado)

                flpEjemplares.Controls.Add(p)
            Next

            ' Botones Guardar y Cerrar
            Dim btnGuardar As New Button() With {.Text = "Guardar cambios", .Size = New Size(140, 36), .Location = New Point(420, 520)}
            Dim btnCerrar As New Button() With {.Text = "Cerrar", .Size = New Size(100, 36), .Location = New Point(580, 520)}
            AddHandler btnCerrar.Click, Sub() frm.DialogResult = DialogResult.Cancel
            AddHandler btnGuardar.Click, Sub()
                                             ' Iterar por listaEjemplares y actualizar los modificados
                                             Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                                                 cn.Open()
                                                 Using tr = cn.BeginTransaction()
                                                     Try
                                                         For Each ej In listaEjemplares.Where(Function(x) x.modified)
                                                             Using cmd As New SQLiteCommand("UPDATE ejemplar1 SET estado=@estado, ubicacion=@ubic, descripcion=@desc WHERE id=@id", cn, tr)
                                                                 cmd.Parameters.AddWithValue("@estado", ej.estado)
                                                                 cmd.Parameters.AddWithValue("@ubic", ej.ubicacion)
                                                                 cmd.Parameters.AddWithValue("@desc", ej.descripcion)
                                                                 cmd.Parameters.AddWithValue("@id", ej.id)
                                                                 cmd.ExecuteNonQuery()
                                                             End Using
                                                         Next
                                                         tr.Commit()
                                                     Catch ex As Exception
                                                         tr.Rollback()
                                                         MessageBox.Show("Error al guardar ejemplares: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                         Return
                                                     End Try
                                                 End Using
                                             End Using
                                             MessageBox.Show("Cambios guardados.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                             ' recargar datos principales
                                             LoadData()
                                             frm.DialogResult = DialogResult.OK
                                         End Sub

            frm.Controls.AddRange(New Control() {btnGuardar, btnCerrar})

            frm.ShowDialog()
        End Using
    End Sub

    ' --- Modal para editar un ejemplar individualmente (ubicación, descripción, estado) ---
    Private Sub EditarEjemplarModal(ej As EjemplarInfo, flpEjemplares As FlowLayoutPanel)
        Using frm As New Form() With {
            .Text = $"Editar Ejemplar {ej.id}",
            .Size = New Size(420, 260),
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False
        }
            Dim lblUb As New Label() With {.Text = "Ubicación:", .Location = New Point(12, 18), .AutoSize = True}
            Dim tbUb As New TextBox() With {.Location = New Point(100, 16), .Width = 280, .Text = ej.ubicacion}

            Dim lblDesc As New Label() With {.Text = "Descripción:", .Location = New Point(12, 58), .AutoSize = True}
            Dim tbDesc As New TextBox() With {.Location = New Point(100, 56), .Width = 280, .Height = 60, .Multiline = True, .Text = ej.descripcion}

            Dim lblEst As New Label() With {.Text = "Estado:", .Location = New Point(12, 130), .AutoSize = True}
            Dim cbEst As New ComboBox() With {.Location = New Point(100, 128), .Width = 160, .DropDownStyle = ComboBoxStyle.DropDownList}
            cbEst.Items.AddRange(New String() {"Disponible", "Prestado", "Dañado"})
            cbEst.SelectedItem = ej.estado

            Dim btnSave As New Button() With {.Text = "Guardar", .Location = New Point(100, 170), .Size = New Size(100, 30)}
            Dim btnCancel As New Button() With {.Text = "Cancelar", .Location = New Point(220, 170), .Size = New Size(100, 30)}
            AddHandler btnCancel.Click, Sub() frm.DialogResult = DialogResult.Cancel
            AddHandler btnSave.Click, Sub()
                                          ej.ubicacion = tbUb.Text.Trim()
                                          ej.descripcion = tbDesc.Text.Trim()
                                          Dim nuevo = cbEst.SelectedItem.ToString()
                                          If nuevo <> ej.estado Then ej.estado = nuevo
                                          ej.modified = True
                                          frm.DialogResult = DialogResult.OK
                                      End Sub

            frm.Controls.AddRange(New Control() {lblUb, tbUb, lblDesc, tbDesc, lblEst, cbEst, btnSave, btnCancel})
            If frm.ShowDialog() = DialogResult.OK Then
                ' reflejar cambios visuales si se desea (recargar la vista de ejemplares al cerrar la ventana principal)
                ' Aquí no recargamos el panel, porque la ventana de ejemplares principal ya usa la listaEjemplares
            End If
        End Using
    End Sub

End Class



