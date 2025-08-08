<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmusuarios
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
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

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvtablausuarios = New System.Windows.Forms.DataGridView()
        Me.txtnombreusuario = New System.Windows.Forms.TextBox()
        Me.txtcorreousuario = New System.Windows.Forms.TextBox()
        Me.cbotipousuario = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnactualizarusuario = New System.Windows.Forms.Button()
        Me.btnguardarusuario = New System.Windows.Forms.Button()
        Me.btneliminarusuario = New System.Windows.Forms.Button()
        Me.lblidusuario = New System.Windows.Forms.Label()
        CType(Me.dgvtablausuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvtablausuarios
        '
        Me.dgvtablausuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvtablausuarios.Location = New System.Drawing.Point(26, 185)
        Me.dgvtablausuarios.Name = "dgvtablausuarios"
        Me.dgvtablausuarios.Size = New System.Drawing.Size(421, 144)
        Me.dgvtablausuarios.TabIndex = 0
        '
        'txtnombreusuario
        '
        Me.txtnombreusuario.Location = New System.Drawing.Point(131, 30)
        Me.txtnombreusuario.Name = "txtnombreusuario"
        Me.txtnombreusuario.Size = New System.Drawing.Size(135, 20)
        Me.txtnombreusuario.TabIndex = 1
        '
        'txtcorreousuario
        '
        Me.txtcorreousuario.Location = New System.Drawing.Point(131, 115)
        Me.txtcorreousuario.Name = "txtcorreousuario"
        Me.txtcorreousuario.Size = New System.Drawing.Size(135, 20)
        Me.txtcorreousuario.TabIndex = 3
        '
        'cbotipousuario
        '
        Me.cbotipousuario.FormattingEnabled = True
        Me.cbotipousuario.Location = New System.Drawing.Point(322, 71)
        Me.cbotipousuario.Name = "cbotipousuario"
        Me.cbotipousuario.Size = New System.Drawing.Size(163, 21)
        Me.cbotipousuario.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(37, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "NOMBRE: "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(38, 115)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "CORREO: "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(331, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(105, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "TIPO DE USUARIO:"
        '
        'btnactualizarusuario
        '
        Me.btnactualizarusuario.BackColor = System.Drawing.Color.SteelBlue
        Me.btnactualizarusuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnactualizarusuario.Location = New System.Drawing.Point(465, 349)
        Me.btnactualizarusuario.Name = "btnactualizarusuario"
        Me.btnactualizarusuario.Size = New System.Drawing.Size(143, 38)
        Me.btnactualizarusuario.TabIndex = 8
        Me.btnactualizarusuario.Text = "ACTUALIZAR"
        Me.btnactualizarusuario.UseVisualStyleBackColor = False
        '
        'btnguardarusuario
        '
        Me.btnguardarusuario.BackColor = System.Drawing.Color.SteelBlue
        Me.btnguardarusuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnguardarusuario.Location = New System.Drawing.Point(465, 143)
        Me.btnguardarusuario.Name = "btnguardarusuario"
        Me.btnguardarusuario.Size = New System.Drawing.Size(143, 38)
        Me.btnguardarusuario.TabIndex = 9
        Me.btnguardarusuario.Text = "GUARDAR"
        Me.btnguardarusuario.UseVisualStyleBackColor = False
        '
        'btneliminarusuario
        '
        Me.btneliminarusuario.BackColor = System.Drawing.Color.SteelBlue
        Me.btneliminarusuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btneliminarusuario.Location = New System.Drawing.Point(465, 239)
        Me.btneliminarusuario.Name = "btneliminarusuario"
        Me.btneliminarusuario.Size = New System.Drawing.Size(143, 38)
        Me.btneliminarusuario.TabIndex = 10
        Me.btneliminarusuario.Text = "ELIMINAR REGISTRO"
        Me.btneliminarusuario.UseVisualStyleBackColor = False
        '
        'lblidusuario
        '
        Me.lblidusuario.AutoSize = True
        Me.lblidusuario.Location = New System.Drawing.Point(23, 349)
        Me.lblidusuario.Name = "lblidusuario"
        Me.lblidusuario.Size = New System.Drawing.Size(0, 13)
        Me.lblidusuario.TabIndex = 11
        Me.lblidusuario.Visible = False
        '
        'frmusuarios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(667, 492)
        Me.Controls.Add(Me.lblidusuario)
        Me.Controls.Add(Me.btneliminarusuario)
        Me.Controls.Add(Me.btnguardarusuario)
        Me.Controls.Add(Me.btnactualizarusuario)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cbotipousuario)
        Me.Controls.Add(Me.txtcorreousuario)
        Me.Controls.Add(Me.txtnombreusuario)
        Me.Controls.Add(Me.dgvtablausuarios)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmusuarios"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmusuarios"
        CType(Me.dgvtablausuarios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvtablausuarios As DataGridView
    Friend WithEvents txtnombreusuario As TextBox
    Friend WithEvents txtcorreousuario As TextBox
    Friend WithEvents cbotipousuario As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnactualizarusuario As Button
    Friend WithEvents btnguardarusuario As Button
    Friend WithEvents btneliminarusuario As Button
    Friend WithEvents lblidusuario As Label
End Class
