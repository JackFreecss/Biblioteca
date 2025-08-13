Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class TarjetaUsuario
    Inherits UserControl

    Public lblId, lblNombre, lblCorreo, lblTelefono, lblDireccion As Label
    Public lblRol, lblEstado, lblFecha As Label
    Public lblPrestamosActivos, lblTotalPrestamos, lblMultas As Label

    Public Sub New()
        Me.Size = New Size(300, 180)
        Me.Margin = New Padding(10)
        Me.BackColor = Color.White
        Me.BorderStyle = BorderStyle.FixedSingle

        lblId = New Label() With {.AutoSize = True, .Location = New Point(10, 10)}
        lblNombre = New Label() With {.AutoSize = True, .Location = New Point(10, 30)}
        lblCorreo = New Label() With {.AutoSize = True, .Location = New Point(10, 50)}
        lblTelefono = New Label() With {.AutoSize = True, .Location = New Point(10, 70)}
        lblDireccion = New Label() With {.AutoSize = True, .Location = New Point(150, 10)}
        lblRol = New Label() With {.AutoSize = True, .Location = New Point(150, 30)}
        lblEstado = New Label() With {.AutoSize = True, .Location = New Point(150, 50)}
        lblFecha = New Label() With {.AutoSize = True, .Location = New Point(150, 70)}

        lblPrestamosActivos = New Label() With {.AutoSize = True, .Location = New Point(10, 100), .ForeColor = Color.DarkBlue}
        lblTotalPrestamos = New Label() With {.AutoSize = True, .Location = New Point(10, 120), .ForeColor = Color.DarkGreen}
        lblMultas = New Label() With {.AutoSize = True, .Location = New Point(10, 140), .ForeColor = Color.DarkRed}

        Me.Controls.AddRange(New Control() {
            lblId, lblNombre, lblCorreo, lblTelefono,
            lblDireccion, lblRol, lblEstado, lblFecha,
            lblPrestamosActivos, lblTotalPrestamos, lblMultas
        })
    End Sub
    Public Property IdText As String
        Get
            Return lblId.Text
        End Get
        Set(value As String)
            lblId.Text = $"ID: {value}"
        End Set
    End Property

    Public Property NombreText As String
        Get
            Return lblNombre.Text
        End Get
        Set(value As String)
            lblNombre.Text = $"Nombre: {value}"
        End Set
    End Property

    Public Property CorreoText As String
        Get
            Return lblCorreo.Text
        End Get
        Set(value As String)
            lblCorreo.Text = $"Correo: {value}"
        End Set
    End Property

    Public Property TelefonoText As String
        Get
            Return lblTelefono.Text
        End Get
        Set(value As String)
            lblTelefono.Text = $"Tel: {value}"
        End Set
    End Property

    Public Property DireccionText As String
        Get
            Return lblDireccion.Text
        End Get
        Set(value As String)
            lblDireccion.Text = $"Dir: {value}"
        End Set
    End Property

    Public Property RolText As String
        Get
            Return lblRol.Text
        End Get
        Set(value As String)
            lblRol.Text = $"Rol: {value}"
        End Set
    End Property

    Public Property EstadoText As String
        Get
            Return lblEstado.Text
        End Get
        Set(value As String)
            lblEstado.Text = $"Estado: {value}"
        End Set
    End Property

    Public Property FechaText As String
        Get
            Return lblFecha.Text
        End Get
        Set(value As String)
            lblFecha.Text = $"Registro: {value}"
        End Set
    End Property

    Public Property PrestamosActivosText As String
        Get
            Return lblPrestamosActivos.Text
        End Get
        Set(value As String)
            lblPrestamosActivos.Text = $"Activos: {value}"
        End Set
    End Property

    Public Property TotalPrestamosText As String
        Get
            Return lblTotalPrestamos.Text
        End Get
        Set(value As String)
            lblTotalPrestamos.Text = $"Total préstamos: {value}"
        End Set
    End Property

    Public Property MultasText As String
        Get
            Return lblMultas.Text
        End Get
        Set(value As String)
            lblMultas.Text = $"Multas: ${value}"
        End Set
    End Property
End Class