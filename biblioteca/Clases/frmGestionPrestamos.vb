Imports System.Data.SQLite
Imports System.IO
Imports System.Windows.Forms
Imports System.Globalization

Public Class frmGestionPrestamos
    Inherits Form

    ' ********** RUTA DE LA BASE DE DATOS - AJUSTA SI ES NECESARIO **********
    Private ReadOnly rutaBD As String = "C:\Users\jacob\source\repos\biblioteca\biblioteca\biblioteca.db"

    ' Controles principales
    Private lblPrestamosActivos As Label
    Private lblPrestamosVencidos As Label
    Private lblDevueltosHoy As Label
    Private lblTotalMes As Label

    Private txtBuscar As TextBox
    Private cmbEstado As ComboBox
    Private flpResultados As FlowLayoutPanel
    Private btnRefrescar As Button

    Public Sub New()
        Me.Text = "Gestión de Préstamos"
        Me.Size = New Size(1000, 700)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' ----- Cards de estadísticas (arriba) -----
        lblPrestamosActivos = New Label() With {
            .Text = "Préstamos activos: 0",
            .Size = New Size(230, 70),
            .Location = New Point(10, 10),
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.LightSkyBlue,
            .BorderStyle = BorderStyle.FixedSingle
        }
        lblPrestamosVencidos = New Label() With {
            .Text = "Préstamos vencidos: 0",
            .Size = New Size(230, 70),
            .Location = New Point(250, 10),
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.LightCoral,
            .BorderStyle = BorderStyle.FixedSingle
        }
        lblDevueltosHoy = New Label() With {
            .Text = "Devueltos hoy: 0",
            .Size = New Size(230, 70),
            .Location = New Point(490, 10),
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.LightGreen,
            .BorderStyle = BorderStyle.FixedSingle
        }
        lblTotalMes = New Label() With {
            .Text = "Total del mes: 0",
            .Size = New Size(230, 70),
            .Location = New Point(730, 10),
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.Khaki,
            .BorderStyle = BorderStyle.FixedSingle
        }

        ' ----- Barra de búsqueda y combo -----
        txtBuscar = New TextBox() With {
            .Size = New Size(640, 30),
            .Location = New Point(10, 100)
        }
        Try
            txtBuscar.PlaceholderText = "Buscar por usuario o libro..."
        Catch ex As Exception
            ' Si la versión de .NET no soporta PlaceholderText, ignorar.
        End Try
        AddHandler txtBuscar.TextChanged, AddressOf FiltrarYMostrarPrestamos

        cmbEstado = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Size = New Size(200, 30),
            .Location = New Point(660, 100)
        }
        cmbEstado.Items.AddRange(New String() {"Todos", "Activo", "Retrasado", "Devuelto"})
        cmbEstado.SelectedIndex = 0
        AddHandler cmbEstado.SelectedIndexChanged, AddressOf FiltrarYMostrarPrestamos

        btnRefrescar = New Button() With {
            .Text = "Refrescar",
            .Size = New Size(80, 30),
            .Location = New Point(880, 100)
        }
        AddHandler btnRefrescar.Click, Sub() LoadData()

        ' ----- Panel para resultados (cards) -----
        flpResultados = New FlowLayoutPanel() With {
            .Location = New Point(10, 140),
            .Size = New Size(960, 500),
            .AutoScroll = True,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False
        }

        ' Agregar controles al formulario
        Me.Controls.AddRange(New Control() {
                          lblPrestamosActivos,
                          lblPrestamosVencidos,
                          lblDevueltosHoy,
                          lblTotalMes,
                          txtBuscar,
                          cmbEstado,
                          btnRefrescar,
                          flpResultados})

        ' Cargar datos iniciales
        LoadData()
    End Sub

    ' Clase para contener cada préstamo con datos de usuario y libro
    Private Class PrestamoInfo
        Public Property id As Integer
        Public Property id_libro As Integer
        Public Property id_usuario As Integer
        Public Property fecha_prestamo As String
        Public Property fecha_devolucion_esperada As String
        Public Property fecha_devolucion_real As String
        Public Property multa As Decimal
        Public Property estado As String
        Public Property usuario As String
        Public Property libro As String
    End Class

    Private listaPrestamos As List(Of PrestamoInfo)

    ' --------- Cargar estadísticas y lista de préstamos (JOIN Usuario+Libro) ----------
    Private Sub LoadData()
        listaPrestamos = New List(Of PrestamoInfo)()

        If Not File.Exists(rutaBD) Then
            MessageBox.Show("Base de datos no encontrada: " & rutaBD)
            Return
        End If

        Dim csb = New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}
        Using cn As New SQLiteConnection(csb.ConnectionString)
            cn.Open()

            ' Consulta con JOIN para traer nombre de usuario y título del libro
            Dim sql As String = "SELECT p.*, u.nombre AS usuario, l.titulo AS libro FROM Prestamo1 p " &
                                "LEFT JOIN Usuario u ON p.id_usuario = u.id " &
                                "LEFT JOIN libro1 l ON p.id_libro = l.id " &
                                "ORDER BY fecha_prestamo DESC"
            Using cmd As New SQLiteCommand(sql, cn)
                Using rdr = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim pi As New PrestamoInfo With {
                            .id = Convert.ToInt32(rdr("id")),
                            .id_libro = Convert.ToInt32(rdr("id_libro")),
                            .id_usuario = Convert.ToInt32(rdr("id_usuario")),
                            .fecha_prestamo = If(IsDBNull(rdr("fecha_prestamo")), "", rdr("fecha_prestamo").ToString()),
                            .fecha_devolucion_esperada = If(IsDBNull(rdr("fecha_devolucion_esperada")), "", rdr("fecha_devolucion_esperada").ToString()),
                            .fecha_devolucion_real = If(IsDBNull(rdr("fecha_devolucion_real")), "", rdr("fecha_devolucion_real").ToString()),
                            .multa = Convert.ToDecimal(If(IsDBNull(rdr("multa")), 0, rdr("multa"))),
                            .estado = If(IsDBNull(rdr("estado")), "", rdr("estado").ToString()),
                            .usuario = If(IsDBNull(rdr("usuario")), "Sin nombre", rdr("usuario").ToString()),
                            .libro = If(IsDBNull(rdr("libro")), "Sin título", rdr("libro").ToString())
                        }
                        listaPrestamos.Add(pi)
                    End While
                End Using
            End Using

            ' Estadísticas: prestamos activos
            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM Prestamo1 WHERE estado='Activo'", cn)
                lblPrestamosActivos.Text = $"Préstamos activos: {Convert.ToInt32(cmd.ExecuteScalar())}"
            End Using

            ' Préstamos vencidos: estado='Retrasado' OR (estado='Activo' AND fecha_devolucion_esperada < today)
            Dim vencidosCount As Integer = 0
            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM Prestamo1 WHERE estado='Retrasado'", cn)
                vencidosCount = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
            ' Además contar Activos cuyo fecha_devolucion_esperada ya pasó
            Using cmd As New SQLiteCommand("SELECT fecha_devolucion_esperada FROM Prestamo1 WHERE estado='Activo' AND fecha_devolucion_esperada IS NOT NULL", cn)
                Using rdr = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim s = If(IsDBNull(rdr("fecha_devolucion_esperada")), String.Empty, rdr("fecha_devolucion_esperada").ToString())
                        Dim dt As DateTime
                        If Not String.IsNullOrEmpty(s) AndAlso (DateTime.TryParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, dt) OrElse DateTime.TryParse(s, dt)) Then
                            If dt.Date < DateTime.Now.Date Then
                                vencidosCount += 1
                            End If
                        End If
                    End While
                End Using
            End Using
            lblPrestamosVencidos.Text = $"Préstamos vencidos: {vencidosCount}"

            ' Devueltos hoy
            Dim devHoy As Integer = 0
            Try
                ' Usamos date('now','localtime') para comparar con la fecha local del sistema
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM Prestamo1 WHERE estado='Devuelto' AND date(fecha_devolucion_real) = date('now','localtime')", cn)
                    devHoy = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            Catch ex As Exception
                ' Fallback a conteo en memoria si la consulta falla o las fechas tienen formatos distintos
                devHoy = listaPrestamos.Where(Function(p)
                                                  Dim d As DateTime
                                                  If String.IsNullOrEmpty(p.fecha_devolucion_real) Then Return False
                                                  If DateTime.TryParseExact(p.fecha_devolucion_real, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, d) OrElse DateTime.TryParse(p.fecha_devolucion_real, d) Then
                                                      Return d.Date = DateTime.Now.Date
                                                  End If
                                                  Return False
                                              End Function).Count()
            End Try
            lblDevueltosHoy.Text = $"Devueltos hoy: {devHoy}"

            ' Total del mes (fecha_prestamo en mes actual)
            Dim totalMes As Integer = 0
            Using cmd As New SQLiteCommand("SELECT fecha_prestamo FROM Prestamo1 WHERE fecha_prestamo IS NOT NULL", cn)
                Using rdr = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim s = If(IsDBNull(rdr("fecha_prestamo")), String.Empty, rdr("fecha_prestamo").ToString())
                        Dim dt As DateTime
                        If Not String.IsNullOrEmpty(s) AndAlso (DateTime.TryParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, dt) OrElse DateTime.TryParse(s, dt)) Then
                            If dt.Month = DateTime.Now.Month AndAlso dt.Year = DateTime.Now.Year Then
                                totalMes += 1
                            End If
                        End If
                    End While
                End Using
            End Using
            lblTotalMes.Text = $"Total del mes: {totalMes}"
        End Using

        ' Mostrar resultados según filtros (vacío = todos)
        FiltrarYMostrarPrestamos(Nothing, Nothing)
    End Sub

    ' ---------- Filtrado y renderizado de tarjetas ----------
    Private Sub FiltrarYMostrarPrestamos(sender As Object, e As EventArgs)
        flpResultados.Controls.Clear()
        Dim txt = txtBuscar.Text.Trim().ToLower()
        Dim est = cmbEstado.SelectedItem.ToString()

        Dim resultados = listaPrestamos.Where(Function(p)
                                                  Dim cumpleTexto As Boolean = String.IsNullOrEmpty(txt) OrElse
                                                                              p.usuario.ToLower().Contains(txt) OrElse
                                                                              p.libro.ToLower().Contains(txt)
                                                  Dim cumpleEstado As Boolean = (est = "Todos") OrElse (p.estado = est)
                                                  Return cumpleTexto AndAlso cumpleEstado
                                              End Function).ToList()

        For Each p In resultados
            flpResultados.Controls.Add(CrearTarjetaPrestamo(p))
        Next

        ' Si no hay resultados:
        If resultados.Count = 0 Then
            Dim lbl As New Label() With {
                .Text = "No se encontraron préstamos.",
                .AutoSize = True,
                .ForeColor = Color.Gray,
                .Padding = New Padding(10)
            }
            flpResultados.Controls.Add(lbl)
        End If
    End Sub

    Private Function CrearTarjetaPrestamo(p As PrestamoInfo) As Panel
        Dim panelWidth = flpResultados.Width - 30
        Dim pCard = New Panel() With {
            .Size = New Size(panelWidth, 120),
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(5),
            .BackColor = Color.White
        }
        Dim x0 As Integer = 10
        Dim y0 As Integer = 10
        Dim gapY As Integer = 22

        ' Nombre usuario
        pCard.Controls.Add(New Label() With {
            .Text = $"Usuario: {p.usuario}",
            .Location = New Point(x0, y0),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold)
        })

        ' Libro
        pCard.Controls.Add(New Label() With {
            .Text = $"Libro: {p.libro}",
            .Location = New Point(x0, y0 + gapY),
            .AutoSize = True
        })

        ' Fecha préstamo
        pCard.Controls.Add(New Label() With {
            .Text = $"Fecha préstamo: {p.fecha_prestamo}",
            .Location = New Point(380, y0),
            .AutoSize = True
        })

        ' Fecha vencimiento
        pCard.Controls.Add(New Label() With {
            .Text = $"Vence: {p.fecha_devolucion_esperada}",
            .Location = New Point(380, y0 + gapY),
            .AutoSize = True
        })

        ' Días restantes / vencido
        Dim diasInfo As String = "Sin fecha esperada"
        Dim diasLeft As Integer = 0
        Dim fechaEsperada As DateTime
        If Not String.IsNullOrEmpty(p.fecha_devolucion_esperada) AndAlso (DateTime.TryParseExact(p.fecha_devolucion_esperada, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, fechaEsperada) OrElse DateTime.TryParse(p.fecha_devolucion_esperada, fechaEsperada)) Then
            diasLeft = (fechaEsperada.Date - DateTime.Now.Date).Days
            If diasLeft > 0 Then
                diasInfo = $"{diasLeft} días restantes"
            ElseIf diasLeft = 0 Then
                diasInfo = "Vence hoy"
            Else
                diasInfo = $"Vencido {Math.Abs(diasLeft)} días"
            End If
        End If

        pCard.Controls.Add(New Label() With {
            .Text = diasInfo,
            .Location = New Point(600, y0),
            .AutoSize = True,
            .ForeColor = If(diasLeft < 0, Color.DarkRed, Color.DarkGreen)
        })

        ' Estado actual
        pCard.Controls.Add(New Label() With {
            .Text = $"Estado: {p.estado}",
            .Location = New Point(600, y0 + gapY),
            .AutoSize = True
        })

        ' Botón marcar como devuelto (solo si no está devuelto)
        Dim btnDevuelto As New Button() With {
            .Text = "Marcar como devuelto",
            .Size = New Size(140, 30),
            .Location = New Point(panelWidth - 160, 40),
            .BackColor = Color.FromArgb(46, 204, 113),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat
        }
        If p.estado = "Devuelto" Then
            btnDevuelto.Enabled = False
            btnDevuelto.Text = "Ya devuelto"
            btnDevuelto.BackColor = Color.Gray
        Else
            AddHandler btnDevuelto.Click, Sub(sender, e)
                                              If MessageBox.Show("Marcar este préstamo como devuelto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                                                  MarcarComoDevuelto(p.id, p.id_libro)
                                              End If
                                          End Sub
        End If

        pCard.Controls.Add(btnDevuelto)

        Return pCard
    End Function

    ' --------- Acción: marcar préstamo como devuelto ----------
    Private Sub MarcarComoDevuelto(idPrestamo As Integer, idLibro As Integer)
        If Not File.Exists(rutaBD) Then
            MessageBox.Show("Base de datos no encontrada: " & rutaBD)
            Return
        End If

        Dim csb = New SQLiteConnectionStringBuilder() With {.DataSource = rutaBD, .Version = 3}
        Using cn As New SQLiteConnection(csb.ConnectionString)
            cn.Open()
            Using tr = cn.BeginTransaction()
                Try
                    ' Guardamos fecha/hora en formato ISO (yyyy-MM-dd HH:mm:ss)
                    Dim ahora As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

                    ' Actualizar Prestamo1: estado y fecha_devolucion_real
                    Using cmd As New SQLiteCommand("UPDATE Prestamo1 SET estado='Devuelto', fecha_devolucion_real=@f WHERE id=@id", cn, tr)
                        cmd.Parameters.AddWithValue("@f", ahora)
                        cmd.Parameters.AddWithValue("@id", idPrestamo)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Actualizar libro1: marcar disponible
                    Using cmd2 As New SQLiteCommand("UPDATE libro1 SET estado='Disponible' WHERE id=@id", cn, tr)
                        cmd2.Parameters.AddWithValue("@id", idLibro)
                        cmd2.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                Catch ex As Exception
                    tr.Rollback()
                    MessageBox.Show("Error al marcar como devuelto: " & ex.Message)
                End Try
            End Using
        End Using

        ' Recargar datos y UI para que la card "Devueltos hoy" y demás estadísticas se actualicen
        LoadData()
    End Sub

End Class
