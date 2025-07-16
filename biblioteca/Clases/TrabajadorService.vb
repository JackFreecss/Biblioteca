Imports System.Data.SQLite
Public Class TrabajadorService
    Public Shared Function ValidarLogin(usuario As String, contrasenia As String) As Trabajador
        Dim trabajador As Trabajador = Nothing
        Using conn = ConexionSQLite.GetConexion()
            conn.Open()
            'MessageBox.Show("Base de datos conectada: " & conn.DataSource)
            Dim query As New SQLiteCommand("SELECT * FROM Trabajador WHERE usuario = @usuario AND contrasenia = @contrasenia AND activo = 1", conn)
            query.Parameters.AddWithValue("@usuario", usuario)
            query.Parameters.AddWithValue("@contrasenia", contrasenia)

            Using reader = query.ExecuteReader()
                If reader.Read() Then
                    trabajador = New Trabajador With {
                        .Id = Convert.ToInt32(reader("id")),
                        .Nombre = reader("nombre").ToString(),
                        .Usuario = reader("usuario").ToString(),
                        .Contrasenia = reader("contrasenia").ToString(),
                        .Rol = reader("rol").ToString(),
                        .Activo = Convert.ToBoolean(reader("activo"))
                    }
                End If
            End Using
        End Using
        Return trabajador
    End Function
End Class
