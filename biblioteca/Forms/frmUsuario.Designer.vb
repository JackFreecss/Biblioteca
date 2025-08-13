<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmUsuario
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    Friend WithEvents panelUsuariosActivos As Panel
    Friend WithEvents panelUsuariosInactivos As Panel
    Friend WithEvents panelTotalUsuarios As Panel
    Friend WithEvents panelUsuariosSuspendidos As Panel

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.panelUsuariosActivos = New System.Windows.Forms.Panel()
        Me.panelUsuariosInactivos = New System.Windows.Forms.Panel()
        Me.panelTotalUsuarios = New System.Windows.Forms.Panel()
        Me.panelUsuariosSuspendidos = New System.Windows.Forms.Panel()
        Me.SuspendLayout()
        '
        ' panelUsuariosActivos
        '
        Me.panelUsuariosActivos.Location = New System.Drawing.Point(12, 12)
        Me.panelUsuariosActivos.Name = "panelUsuariosActivos"
        Me.panelUsuariosActivos.Size = New System.Drawing.Size(200, 100)
        Me.panelUsuariosActivos.BackColor = Color.WhiteSmoke
        Me.panelUsuariosActivos.BorderStyle = BorderStyle.FixedSingle
        '
        ' panelUsuariosInactivos
        '
        Me.panelUsuariosInactivos.Location = New System.Drawing.Point(232, 118)
        Me.panelUsuariosInactivos.Name = "panelUsuariosInactivos"
        Me.panelUsuariosInactivos.Size = New System.Drawing.Size(200, 100)
        Me.panelUsuariosInactivos.BackColor = Color.WhiteSmoke
        Me.panelUsuariosInactivos.BorderStyle = BorderStyle.FixedSingle
        '
        ' panelTotalUsuarios
        '
        Me.panelTotalUsuarios.Location = New System.Drawing.Point(12, 118)
        Me.panelTotalUsuarios.Name = "panelTotalUsuarios"
        Me.panelTotalUsuarios.Size = New System.Drawing.Size(200, 100)
        Me.panelTotalUsuarios.BackColor = Color.WhiteSmoke
        Me.panelTotalUsuarios.BorderStyle = BorderStyle.FixedSingle
        '
        ' panelUsuariosSuspendidos
        '
        Me.panelUsuariosSuspendidos.Location = New System.Drawing.Point(232, 12)
        Me.panelUsuariosSuspendidos.Name = "panelUsuariosSuspendidos"
        Me.panelUsuariosSuspendidos.Size = New System.Drawing.Size(200, 100)
        Me.panelUsuariosSuspendidos.BackColor = Color.WhiteSmoke
        Me.panelUsuariosSuspendidos.BorderStyle = BorderStyle.FixedSingle
        '
        ' frmUsuario
        '
        Me.ClientSize = New System.Drawing.Size(450, 350)
        Me.Controls.Add(Me.panelUsuariosSuspendidos)
        Me.Controls.Add(Me.panelTotalUsuarios)
        Me.Controls.Add(Me.panelUsuariosInactivos)
        Me.Controls.Add(Me.panelUsuariosActivos)
        Me.Name = "frmUsuario"
        Me.Text = "frmUsuario"
        Me.ResumeLayout(False)
    End Sub
End Class
