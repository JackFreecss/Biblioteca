Imports System.Data.SQLite

Public Class EstadisticasDB
    Public Shared Function ObtenerConteoLibros(estado As String) As Integer
        Dim conteo As Integer = 0
        Using conexion As SQLiteConnection = ConexionSQLite.GetConexion()
            conexion.Open()
            Dim consulta As String = "SELECT COUNT(*) FROM libro WHERE estado = @estado"
            Using comando As New SQLiteCommand(consulta, conexion)
                comando.Parameters.AddWithValue("@estado", estado)
                conteo = Convert.ToInt32(comando.ExecuteScalar())
            End Using
        End Using
        Return conteo
    End Function

    Public Shared Function ObtenerUsuariosActivos() As Integer
        Dim conteo As Integer = 0
        Using conexion As SQLiteConnection = ConexionSQLite.GetConexion()
            conexion.Open()
            Dim consulta As String = "SELECT COUNT(*) FROM usuario WHERE estado = 'Activo'"
            Using comando As New SQLiteCommand(consulta, conexion)
                conteo = Convert.ToInt32(comando.ExecuteScalar())
            End Using
        End Using
        Return conteo
    End Function
End Class