Imports System.Data.SQLite

Public Class frmLogin
    Private Sub frmLogin_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        ' Container 
        Container.Width = Me.ClientSize.Width
        Container.Height = Me.ClientSize.Height
        Container.Top = 0
        ' Posición Horizontal
        labelTitle.Left = (Container.Width - labelTitle.Width) \ 2
        Label1.Left = (Container.Width - Label1.Width) \ 2
        containerForm.Left = (Container.Width - containerForm.Width) \ 2
        'InputUsuario.Left = (Container.Width) / 2
        ' Posición Vertical
        containerForm.Top = (Container.Height - containerForm.Height) \ 2
        Label1.Top = (Container.Height - (containerForm.Height + 70)) \ 2
        labelTitle.Top = (Container.Height - (containerForm.Height + 200)) \ 2

        'Ancho Formulario
        InputUsuario.Width = containerForm.Width - 40
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'container.Dock = DockStyle.Fill
    End Sub
End Class
