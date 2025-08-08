<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmpersonas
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
        Me.txtpernombre = New System.Windows.Forms.TextBox()
        Me.txtperapellidos = New System.Windows.Forms.TextBox()
        Me.txtpertel = New System.Windows.Forms.TextBox()
        Me.txtpernumemer = New System.Windows.Forms.TextBox()
        Me.cbosangre = New System.Windows.Forms.ComboBox()
        Me.dtpnacimiento = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvpersonas = New System.Windows.Forms.DataGridView()
        Me.btnperguardar = New System.Windows.Forms.Button()
        Me.btneliminarpers = New System.Windows.Forms.Button()
        Me.btnactualizarper = New System.Windows.Forms.Button()
        Me.lblidpersona = New System.Windows.Forms.Label()
        CType(Me.dgvpersonas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtpernombre
        '
        Me.txtpernombre.Location = New System.Drawing.Point(69, 54)
        Me.txtpernombre.Name = "txtpernombre"
        Me.txtpernombre.Size = New System.Drawing.Size(116, 20)
        Me.txtpernombre.TabIndex = 0
        '
        'txtperapellidos
        '
        Me.txtperapellidos.Location = New System.Drawing.Point(69, 108)
        Me.txtperapellidos.Name = "txtperapellidos"
        Me.txtperapellidos.Size = New System.Drawing.Size(116, 20)
        Me.txtperapellidos.TabIndex = 1
        '
        'txtpertel
        '
        Me.txtpertel.Location = New System.Drawing.Point(69, 161)
        Me.txtpertel.Name = "txtpertel"
        Me.txtpertel.Size = New System.Drawing.Size(116, 20)
        Me.txtpertel.TabIndex = 2
        '
        'txtpernumemer
        '
        Me.txtpernumemer.Location = New System.Drawing.Point(439, 57)
        Me.txtpernumemer.Name = "txtpernumemer"
        Me.txtpernumemer.Size = New System.Drawing.Size(116, 20)
        Me.txtpernumemer.TabIndex = 4
        '
        'cbosangre
        '
        Me.cbosangre.FormattingEnabled = True
        Me.cbosangre.Items.AddRange(New Object() {"A+", "A−", "B+", "B−", "AB+", "AB−", "O+", "O−"})
        Me.cbosangre.Location = New System.Drawing.Point(439, 107)
        Me.cbosangre.Name = "cbosangre"
        Me.cbosangre.Size = New System.Drawing.Size(115, 21)
        Me.cbosangre.TabIndex = 5
        '
        'dtpnacimiento
        '
        Me.dtpnacimiento.Location = New System.Drawing.Point(375, 161)
        Me.dtpnacimiento.Name = "dtpnacimiento"
        Me.dtpnacimiento.Size = New System.Drawing.Size(195, 20)
        Me.dtpnacimiento.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(319, 57)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "nemergecia"
        '
        'dgvpersonas
        '
        Me.dgvpersonas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvpersonas.Location = New System.Drawing.Point(61, 320)
        Me.dgvpersonas.Name = "dgvpersonas"
        Me.dgvpersonas.Size = New System.Drawing.Size(549, 129)
        Me.dgvpersonas.TabIndex = 9
        '
        'btnperguardar
        '
        Me.btnperguardar.BackColor = System.Drawing.Color.SteelBlue
        Me.btnperguardar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnperguardar.Location = New System.Drawing.Point(467, 207)
        Me.btnperguardar.Name = "btnperguardar"
        Me.btnperguardar.Size = New System.Drawing.Size(103, 40)
        Me.btnperguardar.TabIndex = 10
        Me.btnperguardar.Text = "GUARDAR"
        Me.btnperguardar.UseVisualStyleBackColor = False
        '
        'btneliminarpers
        '
        Me.btneliminarpers.BackColor = System.Drawing.Color.SteelBlue
        Me.btneliminarpers.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btneliminarpers.Location = New System.Drawing.Point(61, 455)
        Me.btneliminarpers.Name = "btneliminarpers"
        Me.btneliminarpers.Size = New System.Drawing.Size(103, 40)
        Me.btneliminarpers.TabIndex = 11
        Me.btneliminarpers.Text = "ELIMINAR REGISTRO"
        Me.btneliminarpers.UseVisualStyleBackColor = False
        '
        'btnactualizarper
        '
        Me.btnactualizarper.BackColor = System.Drawing.Color.SteelBlue
        Me.btnactualizarper.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnactualizarper.Location = New System.Drawing.Point(507, 455)
        Me.btnactualizarper.Name = "btnactualizarper"
        Me.btnactualizarper.Size = New System.Drawing.Size(103, 40)
        Me.btnactualizarper.TabIndex = 12
        Me.btnactualizarper.Text = "ACTUALIZAR"
        Me.btnactualizarper.UseVisualStyleBackColor = False
        '
        'lblidpersona
        '
        Me.lblidpersona.AutoSize = True
        Me.lblidpersona.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblidpersona.Location = New System.Drawing.Point(118, 234)
        Me.lblidpersona.Name = "lblidpersona"
        Me.lblidpersona.Size = New System.Drawing.Size(0, 13)
        Me.lblidpersona.TabIndex = 13
        Me.lblidpersona.Visible = False
        '
        'frmpersonas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(683, 531)
        Me.Controls.Add(Me.lblidpersona)
        Me.Controls.Add(Me.btnactualizarper)
        Me.Controls.Add(Me.btneliminarpers)
        Me.Controls.Add(Me.btnperguardar)
        Me.Controls.Add(Me.dgvpersonas)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpnacimiento)
        Me.Controls.Add(Me.cbosangre)
        Me.Controls.Add(Me.txtpernumemer)
        Me.Controls.Add(Me.txtpertel)
        Me.Controls.Add(Me.txtperapellidos)
        Me.Controls.Add(Me.txtpernombre)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmpersonas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmpersonas"
        CType(Me.dgvpersonas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtpernombre As TextBox
    Friend WithEvents txtperapellidos As TextBox
    Friend WithEvents txtpertel As TextBox
    Friend WithEvents txtpernumemer As TextBox
    Friend WithEvents cbosangre As ComboBox
    Friend WithEvents dtpnacimiento As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvpersonas As DataGridView
    Friend WithEvents btnperguardar As Button
    Friend WithEvents btneliminarpers As Button
    Friend WithEvents btnactualizarper As Button
    Friend WithEvents lblidpersona As Label
End Class
