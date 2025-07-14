Imports System.Data.SQLite

Public Class frmLogin
    Private Sub frmLogin_Resize(sender As Object, e As EventArgs) Handles Me.Resize

        container.Width = 548
        container.Height = Me.ClientSize.Height
        container.Left = (Me.ClientSize.Width - container.Width) \ 2
        container.Top = 0
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'container.Dock = DockStyle.Fill
    End Sub
End Class
