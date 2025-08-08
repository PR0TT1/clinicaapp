<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEspecialidades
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

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lbl_id = New System.Windows.Forms.Label()
        Me.btnguardadresp = New System.Windows.Forms.Button()
        Me.txt_especialidad = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnregresar = New System.Windows.Forms.Button()
        Me.dgv_especialidades = New System.Windows.Forms.DataGridView()
        Me.btn_guardarcambios = New System.Windows.Forms.Button()
        Me.btn_eliminarreg = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgv_especialidades, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lbl_id)
        Me.GroupBox1.Controls.Add(Me.btnguardadresp)
        Me.GroupBox1.Controls.Add(Me.txt_especialidad)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(38, 31)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(587, 195)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Agregar especialidades"
        '
        'lbl_id
        '
        Me.lbl_id.AutoSize = True
        Me.lbl_id.Location = New System.Drawing.Point(43, 96)
        Me.lbl_id.Name = "lbl_id"
        Me.lbl_id.Size = New System.Drawing.Size(0, 20)
        Me.lbl_id.TabIndex = 6
        Me.lbl_id.Visible = False
        '
        'btnguardadresp
        '
        Me.btnguardadresp.BackColor = System.Drawing.Color.SteelBlue
        Me.btnguardadresp.Location = New System.Drawing.Point(461, 144)
        Me.btnguardadresp.Name = "btnguardadresp"
        Me.btnguardadresp.Size = New System.Drawing.Size(120, 45)
        Me.btnguardadresp.TabIndex = 2
        Me.btnguardadresp.Text = "GUARDAR"
        Me.btnguardadresp.UseVisualStyleBackColor = False
        '
        'txt_especialidad
        '
        Me.txt_especialidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_especialidad.Location = New System.Drawing.Point(165, 42)
        Me.txt_especialidad.Name = "txt_especialidad"
        Me.txt_especialidad.Size = New System.Drawing.Size(158, 26)
        Me.txt_especialidad.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(20, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(128, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ESPECIALIDAD"
        '
        'btnregresar
        '
        Me.btnregresar.BackColor = System.Drawing.Color.SteelBlue
        Me.btnregresar.Location = New System.Drawing.Point(668, 31)
        Me.btnregresar.Name = "btnregresar"
        Me.btnregresar.Size = New System.Drawing.Size(102, 45)
        Me.btnregresar.TabIndex = 3
        Me.btnregresar.Text = "REGRESAR"
        Me.btnregresar.UseVisualStyleBackColor = False
        '
        'dgv_especialidades
        '
        Me.dgv_especialidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_especialidades.Location = New System.Drawing.Point(38, 244)
        Me.dgv_especialidades.Name = "dgv_especialidades"
        Me.dgv_especialidades.Size = New System.Drawing.Size(587, 120)
        Me.dgv_especialidades.TabIndex = 4
        '
        'btn_guardarcambios
        '
        Me.btn_guardarcambios.BackColor = System.Drawing.Color.SteelBlue
        Me.btn_guardarcambios.Location = New System.Drawing.Point(668, 91)
        Me.btn_guardarcambios.Name = "btn_guardarcambios"
        Me.btn_guardarcambios.Size = New System.Drawing.Size(102, 45)
        Me.btn_guardarcambios.TabIndex = 3
        Me.btn_guardarcambios.Text = "editar"
        Me.btn_guardarcambios.UseVisualStyleBackColor = False
        '
        'btn_eliminarreg
        '
        Me.btn_eliminarreg.BackColor = System.Drawing.Color.SteelBlue
        Me.btn_eliminarreg.Location = New System.Drawing.Point(668, 155)
        Me.btn_eliminarreg.Name = "btn_eliminarreg"
        Me.btn_eliminarreg.Size = New System.Drawing.Size(102, 45)
        Me.btn_eliminarreg.TabIndex = 5
        Me.btn_eliminarreg.Text = "ELIMINAR REGISTRO"
        Me.btn_eliminarreg.UseVisualStyleBackColor = False
        '
        'frmEspecialidades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btn_eliminarreg)
        Me.Controls.Add(Me.btn_guardarcambios)
        Me.Controls.Add(Me.dgv_especialidades)
        Me.Controls.Add(Me.btnregresar)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmEspecialidades"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmEspecialidades"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgv_especialidades, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnguardadresp As Button
    Friend WithEvents txt_especialidad As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnregresar As Button
    Friend WithEvents dgv_especialidades As DataGridView
    Friend WithEvents btn_guardarcambios As Button
    Friend WithEvents btn_eliminarreg As Button
    Friend WithEvents lbl_id As Label
End Class
