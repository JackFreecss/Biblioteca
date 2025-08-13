Imports System.Data.SQLite
Imports System.IO

Public Class ConexionSQLite

    Private Const DB_FILENAME As String = "biblioteca.db"

    ''' <summary>
    ''' Obtiene una conexión SQLite configurada y lista para abrir.
    ''' Lanza FileNotFoundException si no existe el archivo de base de datos.
    ''' </summary>
    Public Shared Function GetConexion() As SQLiteConnection
        ' Construye la ruta absoluta al archivo .db
        Dim rutaBD As String = Path.Combine(Application.StartupPath, DB_FILENAME)

        ' Verifica que exista el archivo
        If Not File.Exists(rutaBD) Then
            Throw New FileNotFoundException($"No se encontró la base de datos en: {rutaBD}")
        End If

        ' Prepara la cadena de conexión
        Dim csb As New SQLiteConnectionStringBuilder() With {
            .DataSource = rutaBD,
            .Version = 3,
            .ForeignKeys = True    ' Activa el soporte de claves foráneas
        }

        Return New SQLiteConnection(csb.ConnectionString)
    End Function

End Class
