Imports System.Data.SQLite

Public Class ConexionSQLite

    Public Class ConexionSQLite
        Public Shared Function GetConexion() As SQLiteConnection
            Dim cadena As String = "Data Source=biblioteca.db;Version=3;"
            Return New SQLiteConnection(cadena)
        End Function
    End Class

End Class
