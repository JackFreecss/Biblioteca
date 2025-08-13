Imports System
Imports System.Data
Imports System.Data.SQLite
Imports System.Diagnostics
Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Text.Json
Imports System.Windows.Forms.DataVisualization.Charting

Public Class frmReportes
    Inherits Form

    Private ReadOnly rutaBD As String = "C:\Users\jacob\source\repos\biblioteca\biblioteca\biblioteca.db"

    ' Controles para navegación secciones
    Private pnlMenu As Panel
    Private btnSeccion1 As Button
    Private btnSeccion2 As Button
    Private btnSeccion3 As Button

    ' Paneles para cada sección
    Private pnlSeccion1 As Panel ' Crear reporte
    Private pnlSeccion2 As Panel ' Buscar reportes
    Private pnlSeccion3 As Panel ' Estadísticas

    ' Sección 1: Crear reporte
    Private cmbTipoReporte As ComboBox
    Private dtpInicio As DateTimePicker
    Private dtpFin As DateTimePicker
    Private btnGenerarReporte As Button
    Private dgvResultados As DataGridView
    Private btnGuardarReporte As Button
    Private txtNombreReporte As TextBox
    Private lblMsgGuardar As Label
    Private datosReporte As String ' JSON del resultado actual

    ' Sección 2: Buscar reportes
    Private txtBuscarReporte As TextBox
    Private cmbFiltroCuatrimestre As ComboBox
    Private flpReportes As FlowLayoutPanel
    Private listaReportes As List(Of ReporteInfo)

    ' Sección 3: Estadísticas
    Private cmbEstadisticasPeriodo As ComboBox
    Private chartEstadisticas As Chart

    ' Clase para manejar reportes guardados
    Private Class ReporteInfo
        Public Property id As Integer
        Public Property nombre As String
        Public Property tipo As String
        Public Property fecha_creacion As String
        Public Property fecha_inicio As String
        Public Property fecha_fin As String
        Public Property datos As String ' JSON o CSV
    End Class

    Public Sub New()
        Me.Text = "Gestión de Reportes"
        Me.Size = New Size(1000, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Size(900, 600)

        ' 1. Panel de menú superior
        pnlMenu = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 50,
            .BackColor = Color.LightSteelBlue
        }

        ' Botones del menú
        btnSeccion1 = New Button() With {.Text = "Crear Reporte", .Size = New Size(150, 40), .Location = New Point(20, 5)}
        btnSeccion2 = New Button() With {.Text = "Buscar Reportes", .Size = New Size(150, 40), .Location = New Point(180, 5)}
        btnSeccion3 = New Button() With {.Text = "Estadísticas", .Size = New Size(150, 40), .Location = New Point(340, 5)}

        AddHandler btnSeccion1.Click, Sub() CambiarSeccion(1)
        AddHandler btnSeccion2.Click, Sub() CambiarSeccion(2)
        AddHandler btnSeccion3.Click, Sub() CambiarSeccion(3)

        pnlMenu.Controls.AddRange({btnSeccion1, btnSeccion2, btnSeccion3})
        Me.Controls.Add(pnlMenu)

        ' 2. Crear las secciones
        CrearSeccion1()
        CrearSeccion2()
        CrearSeccion3()

        ' 3. Configurar posición y anclaje de las secciones (ocultas inicialmente)
        Dim topPosition As Integer = pnlMenu.Height
        Dim heightAvailable As Integer = Me.ClientSize.Height - pnlMenu.Height

        pnlSeccion1.Location = New Point(0, topPosition)
        pnlSeccion1.Size = New Size(Me.ClientSize.Width, heightAvailable)
        pnlSeccion1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        pnlSeccion2.Location = New Point(0, topPosition)
        pnlSeccion2.Size = New Size(Me.ClientSize.Width, heightAvailable)
        pnlSeccion2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        pnlSeccion3.Location = New Point(0, topPosition)
        pnlSeccion3.Size = New Size(Me.ClientSize.Width, heightAvailable)
        pnlSeccion3.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        ' 4. Agregar secciones al formulario
        Me.Controls.Add(pnlSeccion1)
        Me.Controls.Add(pnlSeccion2)
        Me.Controls.Add(pnlSeccion3)

        ' 5. Traer el menú al frente
        pnlMenu.BringToFront()

        CambiarSeccion(1)
    End Sub

    Private Sub CambiarSeccion(n As Integer)
        pnlSeccion1.Visible = (n = 1)
        pnlSeccion2.Visible = (n = 2)
        pnlSeccion3.Visible = (n = 3)
        If n = 2 Then
            ' refrescar cuando entras a la sección 2 por si hubo cambios
            CargarReportes()
        End If
    End Sub

    ' ---------------------------------------
    ' SECCIÓN 1: Crear reporte (layout arreglado)
    ' ---------------------------------------
    Private Sub CrearSeccion1()
        pnlSeccion1 = New Panel() With {
            .Visible = False
        }

        ' Panel superior para filtros (Dock = Top)
        Dim pnlFiltros As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 70
        }

        ' Tipo de reporte (en pnlFiltros)
        Dim lblTipo As New Label() With {
            .Text = "Tipo de Reporte:",
            .Location = New Point(10, 18),
            .AutoSize = True
        }
        cmbTipoReporte = New ComboBox() With {
            .Location = New Point(120, 15),
            .Width = 220,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        cmbTipoReporte.Items.AddRange({"Prestamos", "Usuarios", "Inventario de libros", "Multas", "Libros más prestados"})
        cmbTipoReporte.SelectedIndex = 0

        ' Fechas
        Dim lblInicio As New Label() With {
            .Text = "Fecha Inicio:",
            .Location = New Point(360, 18),
            .AutoSize = True
        }
        dtpInicio = New DateTimePicker() With {
            .Location = New Point(440, 15),
            .Width = 120,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Now.AddMonths(-1)
        }

        Dim lblFin As New Label() With {
            .Text = "Fecha Fin:",
            .Location = New Point(580, 18),
            .AutoSize = True
        }
        dtpFin = New DateTimePicker() With {
            .Location = New Point(650, 15),
            .Width = 120,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Now
        }

        ' Botón Generar
        btnGenerarReporte = New Button() With {
            .Text = "Generar Reporte",
            .Location = New Point(790, 12),
            .Width = 150
        }
        AddHandler btnGenerarReporte.Click, AddressOf GenerarReporte

        pnlFiltros.Controls.AddRange({lblTipo, cmbTipoReporte, lblInicio, dtpInicio, lblFin, dtpFin, btnGenerarReporte})

        ' Panel central para mostrar resultados (Dock = Fill)
        Dim pnlCentro As New Panel() With {
            .Dock = DockStyle.Fill,
            .AutoScroll = False
        }

        dgvResultados = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AutoGenerateColumns = True,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
            .ScrollBars = ScrollBars.Both,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AllowUserToOrderColumns = True,
            .Font = New Font("Segoe UI", 9)
        }
        dgvResultados.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize

        pnlCentro.Controls.Add(dgvResultados)

        ' Panel inferior fijo para controles de guardado
        Dim pnlBottom As New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 70,
            .BackColor = Color.Transparent
        }

        Dim lblGuardar As New Label() With {
            .Text = "Nombre del reporte:",
            .Location = New Point(20, 20),
            .AutoSize = True
        }
        txtNombreReporte = New TextBox() With {
            .Location = New Point(150, 15),
            .Width = 250
        }
        btnGuardarReporte = New Button() With {
            .Text = "Guardar Reporte",
            .Location = New Point(420, 15),
            .Width = 150,
            .Enabled = False,
            .Visible = False ' oculto hasta que se genere un reporte
        }
        AddHandler btnGuardarReporte.Click, AddressOf GuardarReporte

        lblMsgGuardar = New Label() With {
            .Location = New Point(20, 45),
            .ForeColor = Color.Green,
            .AutoSize = True,
            .Text = "Genere un reporte para guardar"
        }

        pnlBottom.Controls.AddRange({lblGuardar, txtNombreReporte, btnGuardarReporte, lblMsgGuardar})

        ' Agregar subpaneles a la sección 1
        pnlSeccion1.Controls.AddRange({pnlCentro, pnlBottom, pnlFiltros})
    End Sub

    Private Sub GenerarReporte(sender As Object, e As EventArgs)
        Dim tipo As String = cmbTipoReporte.SelectedItem.ToString()
        Dim fInicio As Date = dtpInicio.Value.Date
        Dim fFin As Date = dtpFin.Value.Date

        If fFin < fInicio Then
            MessageBox.Show("La fecha fin no puede ser menor a la fecha inicio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim dt As New DataTable()
        Try
            Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                cn.Open()
                Dim cmd As New SQLiteCommand("", cn)

                Select Case tipo
                    Case "Prestamos"
                        cmd.CommandText = "SELECT p.id, l.titulo, u.nombre AS usuario, p.fecha_prestamo, p.fecha_devolucion_esperada, p.fecha_devolucion_real, p.multa, p.estado " &
                                          "FROM Prestamo1 p " &
                                          "JOIN Libro1 l ON p.id_libro = l.id " &
                                          "JOIN Usuario u ON p.id_usuario = u.id " &
                                          "WHERE date(p.fecha_prestamo) BETWEEN @fi AND @ff " &
                                          "ORDER BY p.fecha_prestamo DESC"
                        cmd.Parameters.AddWithValue("@fi", fInicio.ToString("yyyy-MM-dd"))
                        cmd.Parameters.AddWithValue("@ff", fFin.ToString("yyyy-MM-dd"))

                    Case "Usuarios"
                        cmd.CommandText = "SELECT id, nombre, correo, telefono, direccion, rol_usuario, estado, fecha_registro FROM Usuario " &
                                          "WHERE date(fecha_registro) BETWEEN @fi AND @ff " &
                                          "ORDER BY fecha_registro DESC"
                        cmd.Parameters.AddWithValue("@fi", fInicio.ToString("yyyy-MM-dd"))
                        cmd.Parameters.AddWithValue("@ff", fFin.ToString("yyyy-MM-dd"))

                    Case "Inventario de libros"
                        cmd.CommandText = "SELECT id, titulo, autor, isbn, categoria, editorial, anio, ubicacion, estado FROM Libro1 " &
                                          "WHERE anio BETWEEN @anio_inicio AND @anio_fin OR (anio IS NULL) ORDER BY anio DESC"
                        cmd.Parameters.AddWithValue("@anio_inicio", fInicio.Year)
                        cmd.Parameters.AddWithValue("@anio_fin", fFin.Year)

                    Case "Multas"
                        cmd.CommandText = "SELECT p.id, u.nombre AS usuario, l.titulo, p.multa, p.fecha_devolucion_real FROM Prestamo1 p " &
                                          "JOIN Usuario u ON p.id_usuario = u.id " &
                                          "JOIN Libro1 l ON p.id_libro = l.id " &
                                          "WHERE p.multa > 0 AND date(p.fecha_devolucion_real) BETWEEN @fi AND @ff " &
                                          "ORDER BY p.fecha_devolucion_real DESC"
                        cmd.Parameters.AddWithValue("@fi", fInicio.ToString("yyyy-MM-dd"))
                        cmd.Parameters.AddWithValue("@ff", fFin.ToString("yyyy-MM-dd"))

                    Case "Libros más prestados"
                        cmd.CommandText = "SELECT l.titulo, l.autor, COUNT(p.id) AS veces_prestado FROM Prestamo1 p " &
                                          "JOIN Libro1 l ON p.id_libro = l.id " &
                                          "WHERE date(p.fecha_prestamo) BETWEEN @fi AND @ff " &
                                          "GROUP BY l.id ORDER BY veces_prestado DESC LIMIT 50"
                        cmd.Parameters.AddWithValue("@fi", fInicio.ToString("yyyy-MM-dd"))
                        cmd.Parameters.AddWithValue("@ff", fFin.ToString("yyyy-MM-dd"))

                    Case Else
                        MessageBox.Show("Tipo de reporte no válido.")
                        Return
                End Select

                Using rdr = cmd.ExecuteReader()
                    dt.Load(rdr)
                End Using
            End Using

            dgvResultados.DataSource = dt
            datosReporte = DataTableToJson(dt)
            lblMsgGuardar.Text = "Reporte generado. Asigne un nombre y guarde."

            ' Mostrar y habilitar el botón de guardar una vez generado el reporte
            btnGuardarReporte.Visible = True
            btnGuardarReporte.Enabled = True

            ' Formatear columnas para que se vean dentro del área disponible
            FormatearColumnasDataGridView()

        Catch ex As Exception
            MessageBox.Show("Error al generar reporte: " & ex.Message)
        End Try
    End Sub

    Private Sub FormatearColumnasDataGridView()
        Try
            If dgvResultados.Columns Is Nothing OrElse dgvResultados.Columns.Count = 0 Then
                Return
            End If

            ' Ajustar cada columna para que llenen el ancho disponible
            For Each col As DataGridViewColumn In dgvResultados.Columns
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                col.MinimumWidth = 60
            Next

            dgvResultados.Refresh()
        Catch ex As Exception
            ' no bloquear por errores de formato
        End Try
    End Sub

    Private Function DataTableToJson(dt As DataTable) As String
        Dim rows = New List(Of Dictionary(Of String, Object))()
        For Each dr As DataRow In dt.Rows
            Dim row = New Dictionary(Of String, Object)()
            For Each col As DataColumn In dt.Columns
                row(col.ColumnName) = If(dr(col) Is DBNull.Value, Nothing, dr(col))
            Next
            rows.Add(row)
        Next
        Return JsonSerializer.Serialize(rows)
    End Function

    Private Sub GuardarReporte(sender As Object, e As EventArgs)
        Dim nombre As String = txtNombreReporte.Text.Trim()
        If String.IsNullOrEmpty(nombre) Then
            MessageBox.Show("Debe ingresar un nombre para el reporte.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If String.IsNullOrEmpty(datosReporte) Then
            MessageBox.Show("No hay datos para guardar. Genere un reporte primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim tipo As String = cmbTipoReporte.SelectedItem.ToString()
        Dim fInicio As Date = dtpInicio.Value.Date
        Dim fFin As Date = dtpFin.Value.Date
        Dim fechaCreacion As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

        If MessageBox.Show($"¿Guardar reporte como '{nombre}'?", "Confirmar",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                cn.Open()
                Using cmd As New SQLiteCommand("INSERT INTO Reporte (nombre, tipo, fecha_creacion, fecha_inicio, fecha_fin, datos) VALUES (@n, @t, @fc, @fi, @ff, @d)", cn)
                    cmd.Parameters.AddWithValue("@n", nombre)
                    cmd.Parameters.AddWithValue("@t", tipo)
                    cmd.Parameters.AddWithValue("@fc", fechaCreacion)
                    cmd.Parameters.AddWithValue("@fi", fInicio.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@ff", fFin.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@d", datosReporte)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            lblMsgGuardar.ForeColor = Color.Green
            lblMsgGuardar.Text = $"Reporte '{nombre}' guardado correctamente."
            txtNombreReporte.Clear()
            btnGuardarReporte.Enabled = False
            btnGuardarReporte.Visible = False

            ' --- IMPORTANT: actualizar lista de reportes inmediatamente ---
            CargarReportes()

        Catch ex As Exception
            MessageBox.Show("Error al guardar reporte: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------------------------------
    ' SECCIÓN 2: Buscar Reportes Guardados (mejor layout, refresco inmediato)
    ' ---------------------------------------
    Private Sub CrearSeccion2()
        pnlSeccion2 = New Panel() With {
        .Visible = False
    }

        ' Panel superior para controles de búsqueda
        Dim pnlTop As New Panel() With {
        .Dock = DockStyle.Top,
        .Height = 60
    }
        Dim lblBuscar As New Label() With {.Text = "Buscar por nombre:", .Location = New Point(10, 20), .AutoSize = True}
        txtBuscarReporte = New TextBox() With {.Location = New Point(130, 16), .Width = 300}
        AddHandler txtBuscarReporte.TextChanged, AddressOf FiltrarReportes

        Dim lblFiltro As New Label() With {.Text = "Filtrar por:", .Location = New Point(450, 20), .AutoSize = True}
        cmbFiltroCuatrimestre = New ComboBox() With {.Location = New Point(520, 16), .Width = 220, .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbFiltroCuatrimestre.Items.AddRange({"Todos", "1er Cuatrimestre (Ene-Abr)", "2do Cuatrimestre (May-Ago)", "3er Cuatrimestre (Sep-Dic)"})
        cmbFiltroCuatrimestre.SelectedIndex = 0
        AddHandler cmbFiltroCuatrimestre.SelectedIndexChanged, AddressOf FiltrarReportes

        pnlTop.Controls.AddRange({lblBuscar, txtBuscarReporte, lblFiltro, cmbFiltroCuatrimestre})

        flpReportes = New FlowLayoutPanel() With {
        .Dock = DockStyle.Fill,
        .AutoScroll = True,
        .FlowDirection = FlowDirection.TopDown,
        .WrapContents = False,
        .Padding = New Padding(10)
    }

        ' Cuando cambie el tamaño del panel, reajustar ancho de las cards
        AddHandler flpReportes.SizeChanged, Sub(s, e) AjustarAnchoCards()

        pnlSeccion2.Controls.AddRange({flpReportes, pnlTop})

        ' Inicializar lista
        listaReportes = New List(Of ReporteInfo)()
        CargarReportes()
    End Sub


    Private Sub CargarReportes()
        listaReportes = New List(Of ReporteInfo)()
        Try
            Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                cn.Open()
                Using cmd As New SQLiteCommand("SELECT * FROM Reporte ORDER BY fecha_creacion DESC", cn)
                    Using rdr = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim r As New ReporteInfo With {
                                .id = Convert.ToInt32(rdr("id")),
                                .nombre = rdr("nombre").ToString(),
                                .tipo = rdr("tipo").ToString(),
                                .fecha_creacion = rdr("fecha_creacion").ToString(),
                                .fecha_inicio = rdr("fecha_inicio").ToString(),
                                .fecha_fin = rdr("fecha_fin").ToString(),
                                .datos = rdr("datos").ToString()
                            }
                            listaReportes.Add(r)
                        End While
                    End Using
                End Using
            End Using
            MostrarReportes(listaReportes)
        Catch ex As Exception
            MessageBox.Show("Error al cargar reportes: " & ex.Message)
        End Try
    End Sub

    Private Sub MostrarReportes(listado As List(Of ReporteInfo))
        flpReportes.Controls.Clear()
        For Each r In listado
            flpReportes.Controls.Add(CrearCardReporte(r))
        Next
    End Sub

    Private Function CrearCardReporte(r As ReporteInfo) As Panel
        ' calcular ancho disponible (restar padding)
        Dim anchoDisp As Integer = Math.Max(650, Math.Max(650, flpReportes.ClientSize.Width - 30))
        Dim alturaCard As Integer = 120
        Dim p As New Panel() With {.Size = New Size(anchoDisp, alturaCard), .BorderStyle = BorderStyle.FixedSingle, .Margin = New Padding(5)}

        Dim lblNombre As New Label() With {.Text = "Nombre: " & r.nombre, .Location = New Point(10, 10), .AutoSize = True, .Font = New Font("Segoe UI", 10, FontStyle.Bold)}
        Dim lblFechaCreacion As New Label() With {.Text = "Creado: " & r.fecha_creacion, .Location = New Point(10, 30), .AutoSize = True}
        Dim lblPeriodo As New Label() With {.Text = $"Periodo: {r.fecha_inicio} a {r.fecha_fin}", .Location = New Point(10, 50), .AutoSize = True}
        Dim cantidadRegistros As Integer = ContarRegistrosEnDatos(r.datos)
        Dim lblCant As New Label() With {.Text = "Registros: " & cantidadRegistros, .Location = New Point(10, 70), .AutoSize = True}

        ' Crear botones (siempre crear el PDF)
        Dim btnVer As New Button() With {.Text = "Ver", .Size = New Size(80, 30)}
        AddHandler btnVer.Click, Sub() MostrarDatosReporte(r)

        Dim btnPDF As New Button() With {.Text = "Exportar PDF", .Size = New Size(100, 30)}
        AddHandler btnPDF.Click, Sub() ExportarPDFReporte(r)

        Dim btnEditar As New Button() With {.Text = "Editar Nombre", .Size = New Size(110, 30)}
        AddHandler btnEditar.Click, Sub() EditarNombreReporte(r)

        Dim btnEliminar As New Button() With {.Text = "Eliminar", .Size = New Size(80, 30)}
        AddHandler btnEliminar.Click, Sub() EliminarReporte(r)

        ' Agregar etiquetas y botones al panel
        p.Controls.AddRange({lblNombre, lblFechaCreacion, lblPeriodo, lblCant, btnVer, btnPDF, btnEditar, btnEliminar})

        ' Posicionar botones desde la derecha hacia la izquierda con espacio consistente
        Dim spacing As Integer = 8
        Dim rightX As Integer = p.Width - spacing

        ' Orden: eliminar (derecha), editar, pdf, ver (izquierda de este grupo)
        Dim orderedButtons = New List(Of Button) From {btnEliminar, btnEditar, btnPDF, btnVer}
        For Each b In orderedButtons
            b.Location = New Point(rightX - b.Width, 10)
            rightX -= (b.Width + spacing)
        Next

        ' Asegurar que labels no queden cortados (opcional)
        lblNombre.MaximumSize = New Size(Math.Max(200, p.Width - (p.Width - (p.Width - rightX) + 40)), 0)

        Return p
    End Function

    ' Reajusta el ancho de todas las cards existentes y reposiciona botones
    Private Sub AjustarAnchoCards()
        If flpReportes Is Nothing Then Return
        For Each ctrl In flpReportes.Controls.OfType(Of Panel)()
            Dim newWidth = Math.Max(650, flpReportes.ClientSize.Width - 30)
            ctrl.Width = newWidth

            ' reposicionar botones dentro del panel
            Dim spacing As Integer = 8
            Dim rightX As Integer = ctrl.Width - spacing

            Dim btnEliminar = ctrl.Controls.OfType(Of Button)().FirstOrDefault(Function(b) b.Text = "Eliminar")
            Dim btnEditar = ctrl.Controls.OfType(Of Button)().FirstOrDefault(Function(b) b.Text = "Editar Nombre")
            Dim btnPDF = ctrl.Controls.OfType(Of Button)().FirstOrDefault(Function(b) b.Text = "Exportar PDF")
            Dim btnVer = ctrl.Controls.OfType(Of Button)().FirstOrDefault(Function(b) b.Text = "Ver")

            Dim orderedButtons = New List(Of Button) From {btnEliminar, btnEditar, btnPDF, btnVer}
            For Each b In orderedButtons
                If b IsNot Nothing Then
                    b.Location = New Point(rightX - b.Width, 10)
                    rightX -= (b.Width + spacing)
                End If
            Next
        Next
    End Sub


    Private Function ContarRegistrosEnDatos(jsonDatos As String) As Integer
        If String.IsNullOrEmpty(jsonDatos) Then Return 0
        Try
            Dim lista = JsonSerializer.Deserialize(Of List(Of Dictionary(Of String, Object)))(jsonDatos)
            Return If(lista Is Nothing, 0, lista.Count)
        Catch
            Return 0
        End Try
    End Function

    ' ----------------------------
    ' FILTRAR REPORTES (declarada)
    ' ----------------------------
    Private Sub FiltrarReportes(sender As Object, e As EventArgs)
        Try
            Dim txt = If(txtBuscarReporte IsNot Nothing, txtBuscarReporte.Text.Trim().ToLower(), "")
            Dim filtro = If(cmbFiltroCuatrimestre IsNot Nothing AndAlso cmbFiltroCuatrimestre.SelectedItem IsNot Nothing, cmbFiltroCuatrimestre.SelectedItem.ToString(), "Todos")

            If listaReportes Is Nothing Then
                MostrarReportes(New List(Of ReporteInfo)())
                Return
            End If

            Dim filtered = listaReportes.Where(Function(r)
                                                   Dim cumpleNombre = String.IsNullOrEmpty(txt) OrElse r.nombre.ToLower().Contains(txt)
                                                   Dim cumpleFiltro = True
                                                   If filtro <> "Todos" Then
                                                       Dim fechaOk As Boolean = False
                                                       Try
                                                           Dim fecha = Date.ParseExact(r.fecha_inicio, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
                                                           Select Case filtro
                                                               Case "1er Cuatrimestre (Ene-Abr)"
                                                                   fechaOk = fecha.Month >= 1 AndAlso fecha.Month <= 4
                                                               Case "2do Cuatrimestre (May-Ago)"
                                                                   fechaOk = fecha.Month >= 5 AndAlso fecha.Month <= 8
                                                               Case "3er Cuatrimestre (Sep-Dic)"
                                                                   fechaOk = fecha.Month >= 9 AndAlso fecha.Month <= 12
                                                           End Select
                                                       Catch
                                                           fechaOk = True ' si no se puede parsear, no filtrar por fecha
                                                       End Try
                                                       cumpleFiltro = fechaOk
                                                   End If
                                                   Return cumpleNombre And cumpleFiltro
                                               End Function).ToList()
            MostrarReportes(filtered)
        Catch ex As Exception
            ' no detener por problemas de filtrado
            MessageBox.Show("Error en el filtro: " & ex.Message)
        End Try
    End Sub

    Private Sub MostrarDatosReporte(r As ReporteInfo)
        Dim frm As New Form() With {
            .Text = $"Reporte: {r.nombre}",
            .StartPosition = FormStartPosition.CenterParent
        }

        ' ajustar tamaño relativo al formulario principal
        frm.Size = New Size(Math.Max(600, Me.Width - 120), Math.Max(400, Me.Height - 120))

        Dim dgv As New DataGridView() With {.Dock = DockStyle.Fill, .ReadOnly = True, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}
        Try
            Dim lista = JsonSerializer.Deserialize(Of List(Of Dictionary(Of String, Object)))(r.datos)
            Dim dt As New DataTable()
            If lista IsNot Nothing AndAlso lista.Count > 0 Then
                For Each key In lista(0).Keys
                    dt.Columns.Add(key)
                Next
                For Each fila In lista
                    Dim row = dt.NewRow()
                    For Each key In fila.Keys
                        row(key) = If(fila(key), DBNull.Value)
                    Next
                    dt.Rows.Add(row)
                Next
            End If
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al cargar datos: " & ex.Message)
        End Try

        frm.Controls.Add(dgv)
        ' Mostrar como ventana no modal
        frm.Show(Me)
    End Sub

    Private Sub EditarNombreReporte(r As ReporteInfo)
        Using frm As New Form() With {.Text = "Editar Nombre de Reporte", .Size = New Size(420, 170), .StartPosition = FormStartPosition.CenterParent}
            Dim txtNuevoNombre As New TextBox() With {.Text = r.nombre, .Location = New Point(20, 20), .Width = 360}
            Dim btnGuardar As New Button() With {.Text = "Guardar", .Location = New Point(20, 60), .Width = 100}
            Dim btnCancelar As New Button() With {.Text = "Cancelar", .Location = New Point(130, 60), .Width = 100}
            AddHandler btnGuardar.Click, Sub()
                                             Dim nuevoNombre = txtNuevoNombre.Text.Trim()
                                             If nuevoNombre = "" Then
                                                 MessageBox.Show("El nombre no puede estar vacío.")
                                                 Return
                                             End If
                                             Try
                                                 Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                                                     cn.Open()
                                                     Using cmd As New SQLiteCommand("UPDATE Reporte SET nombre=@n WHERE id=@id", cn)
                                                         cmd.Parameters.AddWithValue("@n", nuevoNombre)
                                                         cmd.Parameters.AddWithValue("@id", r.id)
                                                         cmd.ExecuteNonQuery()
                                                     End Using
                                                 End Using
                                                 r.nombre = nuevoNombre
                                                 frm.DialogResult = DialogResult.OK
                                             Catch ex As Exception
                                                 MessageBox.Show("Error al actualizar nombre: " & ex.Message)
                                             End Try
                                         End Sub
            AddHandler btnCancelar.Click, Sub() frm.DialogResult = DialogResult.Cancel
            frm.Controls.AddRange({txtNuevoNombre, btnGuardar, btnCancelar})
            If frm.ShowDialog() = DialogResult.OK Then
                CargarReportes()
            End If
        End Using
    End Sub

    Private Sub EliminarReporte(r As ReporteInfo)
        If MessageBox.Show($"¿Eliminar reporte '{r.nombre}'?", "Confirmar", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                    cn.Open()
                    Using cmd As New SQLiteCommand("DELETE FROM Reporte WHERE id=@id", cn)
                        cmd.Parameters.AddWithValue("@id", r.id)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                CargarReportes()
            Catch ex As Exception
                MessageBox.Show("Error al eliminar reporte: " & ex.Message)
            End Try
        End If
    End Sub

    ' ---------------------------------------
    ' Exportar PDF (generar HTML + intentar Chrome/Edge headless print-to-pdf)
    ' ---------------------------------------
    Private Sub ExportarPDFReporte(r As ReporteInfo)
        Try
            Dim lista = JsonSerializer.Deserialize(Of List(Of Dictionary(Of String, Object)))(r.datos)
            If lista Is Nothing OrElse lista.Count = 0 Then
                MessageBox.Show("No hay datos para exportar en este reporte.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Using save As New SaveFileDialog()
                save.Filter = "PDF Files|*.pdf"
                save.FileName = $"{r.nombre}.pdf"
                If save.ShowDialog() <> DialogResult.OK Then Return

                Dim pdfPath = save.FileName
                Dim tempHtml = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".html")

                ' Construir HTML simple con tabla
                Dim sb As New StringBuilder()
                sb.AppendLine("<!doctype html>")
                sb.AppendLine("<html><head><meta charset='utf-8'><title>" & WebUtility.HtmlEncode(r.nombre) & "</title>")
                sb.AppendLine("<style>body{font-family:Segoe UI, Tahoma, sans-serif; font-size:12px;} table{border-collapse:collapse;width:100%} th,td{border:1px solid #ccc;padding:6px;text-align:left;}</style>")
                sb.AppendLine("</head><body>")
                sb.AppendLine($"<h2>{WebUtility.HtmlEncode(r.nombre)}</h2>")
                sb.AppendLine($"<div style='color:gray'>Periodo: {WebUtility.HtmlEncode(r.fecha_inicio)} a {WebUtility.HtmlEncode(r.fecha_fin)} | Creado: {WebUtility.HtmlEncode(r.fecha_creacion)}</div>")
                sb.AppendLine("<br/>")
                sb.AppendLine("<table>")
                ' encabezados
                Dim keys = lista(0).Keys.ToList()
                sb.AppendLine("<thead><tr>")
                For Each k In keys
                    sb.AppendLine($"<th>{WebUtility.HtmlEncode(k)}</th>")
                Next
                sb.AppendLine("</tr></thead>")
                sb.AppendLine("<tbody>")
                For Each fila In lista
                    sb.AppendLine("<tr>")
                    For Each k In keys
                        Dim val = If(fila.ContainsKey(k) AndAlso fila(k) IsNot Nothing, fila(k).ToString(), "")
                        sb.AppendLine($"<td>{WebUtility.HtmlEncode(val)}</td>")
                    Next
                    sb.AppendLine("</tr>")
                Next
                sb.AppendLine("</tbody></table>")
                sb.AppendLine("</body></html>")

                File.WriteAllText(tempHtml, sb.ToString(), Encoding.UTF8)

                ' Buscar paths comunes de Chrome/Edge
                Dim candidates As New List(Of String) From {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Google\Chrome\Application\chrome.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Google\Chrome\Application\chrome.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google\Chrome\Application\chrome.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft\Edge\Application\msedge.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft\Edge\Application\msedge.exe"),
                    "chrome.exe", "msedge.exe" ' PATH fallback
                }
                Dim browserExe As String = candidates.FirstOrDefault(Function(p) File.Exists(p))
                Dim browserIsPath = False
                If String.IsNullOrEmpty(browserExe) Then
                    ' try using name in PATH
                    Try
                        Dim psiTest As New ProcessStartInfo("chrome.exe") With {.UseShellExecute = True}
                        browserExe = "chrome.exe"
                        browserIsPath = True
                    Catch
                        browserExe = Nothing
                    End Try
                    If browserExe Is Nothing Then
                        Try
                            Dim psiTest2 As New ProcessStartInfo("msedge.exe") With {.UseShellExecute = True}
                            browserExe = "msedge.exe"
                            browserIsPath = True
                        Catch
                            browserExe = Nothing
                        End Try
                    End If
                End If

                If String.IsNullOrEmpty(browserExe) Then
                    ' No se encontró navegador para print-to-pdf -> abrir HTML y notificar
                    MessageBox.Show("No se encontró Google Chrome ni Microsoft Edge para generar PDF automáticamente. Se abrirá el HTML en el navegador para que lo imprimas manualmente (Imprimir -> Guardar como PDF).", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Process.Start(New ProcessStartInfo(tempHtml) With {.UseShellExecute = True})
                    Return
                End If

                ' Invocar navegador headless para imprimir a PDF
                Dim fileUri = "file:///" & tempHtml.Replace("\", "/")
                Dim args = $"--headless --disable-gpu --print-to-pdf=""{pdfPath}"" ""{fileUri}"""
                Dim psi As New ProcessStartInfo() With {
                    .FileName = browserExe,
                    .Arguments = args,
                    .CreateNoWindow = True,
                    .UseShellExecute = False
                }

                Dim proc As Process = Nothing
                Try
                    proc = Process.Start(psi)
                Catch ex As Exception
                    ' si falla Start (por ejemplo porque el exe es nombre en PATH y UseShellExecute False), reintentar con UseShellExecute = True
                    psi.UseShellExecute = True
                    psi.CreateNoWindow = False
                    proc = Process.Start(psi)
                End Try

                ' esperar (máx 20s)
                If proc IsNot Nothing Then
                    proc.WaitForExit(20000)
                End If

                If File.Exists(pdfPath) Then
                    MessageBox.Show("PDF generado correctamente: " & pdfPath, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("No se pudo generar el PDF automáticamente. Se abrirá el HTML en el navegador para imprimir manualmente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Process.Start(New ProcessStartInfo(tempHtml) With {.UseShellExecute = True})
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al exportar PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------------------------------
    ' SECCIÓN 3: Estadísticas (sin cambios funcionales específicos)
    ' ---------------------------------------
    Private Sub CrearSeccion3()
        pnlSeccion3 = New Panel() With {
        .Visible = False
    }

        Dim lblPeriodo As New Label() With {.Text = "Periodo:", .Location = New Point(20, 20), .AutoSize = True}
        cmbEstadisticasPeriodo = New ComboBox() With {.Location = New Point(80, 16), .Width = 200, .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbEstadisticasPeriodo.Items.AddRange({"Cuatrimestre", "Año"})
        cmbEstadisticasPeriodo.SelectedIndex = 0
        AddHandler cmbEstadisticasPeriodo.SelectedIndexChanged, AddressOf GenerarEstadisticas

        ' Panel contenedor para evitar problemas de tamaño
        Dim pnlChartCont As New Panel() With {
        .Location = New Point(20, 60),
        .Dock = DockStyle.Fill,
        .Padding = New Padding(10)
    }

        chartEstadisticas = New Chart()
        chartEstadisticas.Dock = DockStyle.Fill
        chartEstadisticas.ChartAreas.Clear()
        Dim chartArea = New ChartArea("ChartArea1")
        ' ajustes para que no de sensación de zoom
        chartArea.AxisX.LabelStyle.Font = New Font("Segoe UI", 9)
        chartArea.AxisX.LabelStyle.Angle = 0
        chartArea.AxisX.Interval = 1
        chartArea.AxisX.IsMarginVisible = True
        chartArea.AxisY.LabelStyle.Font = New Font("Segoe UI", 9)
        chartArea.Area3DStyle.Enable3D = False
        chartEstadisticas.ChartAreas.Add(chartArea)

        chartEstadisticas.Legends.Clear()
        chartEstadisticas.Legends.Add(New Legend() With {.Docking = Docking.Top, .Font = New Font("Segoe UI", 9)})

        pnlChartCont.Controls.Add(chartEstadisticas)
        pnlSeccion3.Controls.AddRange({lblPeriodo, cmbEstadisticasPeriodo, pnlChartCont})

        GenerarEstadisticas(Nothing, EventArgs.Empty)
    End Sub


    Private Sub GenerarEstadisticas(sender As Object, e As EventArgs)
        chartEstadisticas.Series.Clear()
        chartEstadisticas.Titles.Clear()

        Dim periodo As String = If(cmbEstadisticasPeriodo.SelectedItem IsNot Nothing, cmbEstadisticasPeriodo.SelectedItem.ToString(), "Cuatrimestre")

        Try
            Using cn As New SQLiteConnection(New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}.ConnectionString)
                cn.Open()

                Dim series1 As New Series("Prestamos") With {.ChartType = SeriesChartType.Column}
                Dim series2 As New Series("Usuarios Registrados") With {.ChartType = SeriesChartType.Column}
                Dim series3 As New Series("Multas Totales") With {.ChartType = SeriesChartType.Column}

                If periodo = "Cuatrimestre" Then
                    chartEstadisticas.Titles.Add("Estadísticas por Cuatrimestre")

                    For cuatri As Integer = 1 To 3
                        Dim fInicio As String = ""
                        Dim fFin As String = ""

                        Select Case cuatri
                            Case 1
                                fInicio = DateTime.Now.Year & "-01-01"
                                fFin = DateTime.Now.Year & "-04-30"
                            Case 2
                                fInicio = DateTime.Now.Year & "-05-01"
                                fFin = DateTime.Now.Year & "-08-31"
                            Case 3
                                fInicio = DateTime.Now.Year & "-09-01"
                                fFin = DateTime.Now.Year & "-12-31"
                        End Select

                        Dim prestamosCount As Integer = EjecutarConsultaEscalar(cn, "SELECT COUNT(*) FROM Prestamo1 WHERE date(fecha_prestamo) BETWEEN @fi AND @ff", fInicio, fFin)
                        Dim usuariosCount As Integer = EjecutarConsultaEscalar(cn, "SELECT COUNT(*) FROM Usuario WHERE date(fecha_registro) BETWEEN @fi AND @ff", fInicio, fFin)
                        Dim multasSum As Decimal = EjecutarConsultaDecimal(cn, "SELECT IFNULL(SUM(multa),0) FROM Prestamo1 WHERE date(fecha_devolucion_real) BETWEEN @fi AND @ff", fInicio, fFin)

                        Dim label = $"Cuatri {cuatri}"

                        series1.Points.AddXY(label, prestamosCount)
                        series2.Points.AddXY(label, usuariosCount)
                        series3.Points.AddXY(label, multasSum)
                    Next
                Else
                    chartEstadisticas.Titles.Add("Estadísticas por Mes del Año Actual")
                    Dim year = DateTime.Now.Year
                    For mes As Integer = 1 To 12
                        Dim fInicio = New DateTime(year, mes, 1).ToString("yyyy-MM-dd")
                        Dim fFin = New DateTime(year, mes, DateTime.DaysInMonth(year, mes)).ToString("yyyy-MM-dd")

                        Dim prestamosCount As Integer = EjecutarConsultaEscalar(cn, "SELECT COUNT(*) FROM Prestamo1 WHERE date(fecha_prestamo) BETWEEN @fi AND @ff", fInicio, fFin)
                        Dim usuariosCount As Integer = EjecutarConsultaEscalar(cn, "SELECT COUNT(*) FROM Usuario WHERE date(fecha_registro) BETWEEN @fi AND @ff", fInicio, fFin)
                        Dim multasSum As Decimal = EjecutarConsultaDecimal(cn, "SELECT IFNULL(SUM(multa),0) FROM Prestamo1 WHERE date(fecha_devolucion_real) BETWEEN @fi AND @ff", fInicio, fFin)

                        Dim label = Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(mes)
                        series1.Points.AddXY(label, prestamosCount)
                        series2.Points.AddXY(label, usuariosCount)
                        series3.Points.AddXY(label, multasSum)
                    Next
                End If

                chartEstadisticas.Series.Add(series1)
                chartEstadisticas.Series.Add(series2)
                chartEstadisticas.Series.Add(series3)

                ' Ajustes visuales pequeños
                If chartEstadisticas.ChartAreas.Count > 0 Then
                    chartEstadisticas.ChartAreas(0).AxisX.LabelStyle.Font = New Font("Segoe UI", 9)
                    chartEstadisticas.ChartAreas(0).AxisY.LabelStyle.Font = New Font("Segoe UI", 9)
                    chartEstadisticas.ChartAreas(0).RecalculateAxesScale()
                End If

                chartEstadisticas.Legends.Clear()
                chartEstadisticas.Legends.Add(New Legend() With {.Docking = Docking.Top, .Font = New Font("Segoe UI", 9)})
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al generar estadísticas: " & ex.Message)
        End Try
    End Sub


    Private Function EjecutarConsultaEscalar(cn As SQLiteConnection, sql As String, fInicio As String, fFin As String) As Integer
        Using cmd As New SQLiteCommand(sql, cn)
            cmd.Parameters.AddWithValue("@fi", fInicio)
            cmd.Parameters.AddWithValue("@ff", fFin)
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    Private Function EjecutarConsultaDecimal(cn As SQLiteConnection, sql As String, fInicio As String, fFin As String) As Decimal
        Using cmd As New SQLiteCommand(sql, cn)
            cmd.Parameters.AddWithValue("@fi", fInicio)
            cmd.Parameters.AddWithValue("@ff", fFin)
            Return Convert.ToDecimal(cmd.ExecuteScalar())
        End Using
    End Function

End Class
