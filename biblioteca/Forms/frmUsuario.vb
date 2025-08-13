Imports System.Data.SQLite

Public Class frmUsuario

    Private Sub frmUsuario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarConteoUsuarios()
    End Sub

    Private Sub MostrarConteoUsuarios()
        Try
            Using conexion As New SQLiteConnection("Data Source=biblioteca.db;Version=3;")
                conexion.Open()
                Dim cmd As New SQLiteCommand("SELECT estado, COUNT(*) AS cantidad FROM Usuario GROUP BY estado", conexion)
                Dim reader = cmd.ExecuteReader()

                Dim activos As Integer = 0
                Dim suspendidos As Integer = 0
                Dim inactivos As Integer = 0
                Dim total As Integer = 0

                While reader.Read()
                    Dim estado = reader("estado").ToString().ToLower()
                    Dim cantidad = Convert.ToInt32(reader("cantidad"))

                    Select Case estado
                        Case "activo"
                            activos = cantidad
                        Case "suspendido"
                            suspendidos = cantidad
                        Case "inactivo"
                            inactivos = cantidad
                    End Select
                    total += cantidad
                End While

                panelUsuariosActivos.Controls.Clear()
                panelUsuariosActivos.Controls.Add(New Label With {
                    .Text = $"Activos: {activos}",
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 12, FontStyle.Bold),
                    .Location = New Point(10, 10)
                })

                panelUsuariosSuspendidos.Controls.Clear()
                panelUsuariosSuspendidos.Controls.Add(New Label With {
                    .Text = $"Suspendidos: {suspendidos}",
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 12, FontStyle.Bold),
                    .Location = New Point(10, 10)
                })

                panelUsuariosInactivos.Controls.Clear()
                panelUsuariosInactivos.Controls.Add(New Label With {
                    .Text = $"Inactivos: {inactivos}",
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 12, FontStyle.Bold),
                    .Location = New Point(10, 10)
                })

                panelTotalUsuarios.Controls.Clear()
                panelTotalUsuarios.Controls.Add(New Label With {
                    .Text = $"Total: {total}",
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 12, FontStyle.Bold),
                    .Location = New Point(10, 10)
                })
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error al cargar conteo de usuarios: {ex.Message}")
        End Try
    End Sub

End Class
