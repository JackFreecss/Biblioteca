Imports System.Data.SQLite

Public Class ConexionSQLite
    Public Shared Function GetConexion() As SQLiteConnection
        ' Ruta absoluta desde la raíz del proyecto hacia el ejecutable
        Dim rutaBD As String = IO.Path.Combine(Application.StartupPath, "biblioteca.db")
        Dim conexion As New SQLiteConnection("Data Source=" & rutaBD)

        ' DEBUG      
        'MessageBox.Show("Ruta utilizada: " & rutaBD, "Debug Ruta BD")

        Return conexion
    End Function

End Class
