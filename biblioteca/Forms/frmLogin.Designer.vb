<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        container = New Panel()
        Label1 = New Label()
        container.SuspendLayout()
        SuspendLayout()
        ' 
        ' container
        ' 
        container.AutoSize = True
        container.BackColor = SystemColors.ActiveCaption
        container.Controls.Add(Label1)
        container.Location = New Point(284, 1)
        container.Name = "container"
        container.Size = New Size(448, 500)
        container.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(122, 73)
        Label1.Name = "Label1"
        Label1.Size = New Size(41, 15)
        Label1.TabIndex = 0
        Label1.Text = "Label1"
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1019, 450)
        Controls.Add(container)
        Name = "frmLogin"
        Text = "Form1"
        WindowState = FormWindowState.Maximized
        container.ResumeLayout(False)
        container.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents container As Panel
    Friend WithEvents Label1 As Label

End Class
