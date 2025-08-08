<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmdashboard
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmdashboard))
        Me.btnusuarios = New System.Windows.Forms.Button()
        Me.btn_consultas = New System.Windows.Forms.Button()
        Me.btn_especialidades = New System.Windows.Forms.Button()
        Me.btn_doctores = New System.Windows.Forms.Button()
        Me.btn_personas = New System.Windows.Forms.Button()
        Me.flpaneldash = New System.Windows.Forms.FlowLayoutPanel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.ppmenu = New System.Windows.Forms.PictureBox()
        Me.btndiagnostico = New System.Windows.Forms.Button()
        Me.btn_salir = New System.Windows.Forms.Button()
        Me.panelperyusu = New System.Windows.Forms.Panel()
        Me.ttmensaje = New System.Windows.Forms.ToolTip(Me.components)
        Me.flpaneldash.SuspendLayout()
        Me.Panel6.SuspendLayout()
        CType(Me.ppmenu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnusuarios
        '
        Me.btnusuarios.BackColor = System.Drawing.Color.Transparent
        Me.btnusuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnusuarios.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnusuarios.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.btnusuarios.Image = CType(resources.GetObject("btnusuarios.Image"), System.Drawing.Image)
        Me.btnusuarios.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnusuarios.Location = New System.Drawing.Point(3, 368)
        Me.btnusuarios.Name = "btnusuarios"
        Me.btnusuarios.Size = New System.Drawing.Size(204, 49)
        Me.btnusuarios.TabIndex = 4
        Me.btnusuarios.Text = "USUARIOS"
        Me.btnusuarios.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnusuarios.UseVisualStyleBackColor = False
        '
        'btn_consultas
        '
        Me.btn_consultas.BackColor = System.Drawing.Color.Transparent
        Me.btn_consultas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_consultas.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_consultas.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.btn_consultas.Image = CType(resources.GetObject("btn_consultas.Image"), System.Drawing.Image)
        Me.btn_consultas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_consultas.Location = New System.Drawing.Point(3, 141)
        Me.btn_consultas.Name = "btn_consultas"
        Me.btn_consultas.Size = New System.Drawing.Size(204, 46)
        Me.btn_consultas.TabIndex = 3
        Me.btn_consultas.Text = "   CONSULTAS"
        Me.btn_consultas.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_consultas.UseVisualStyleBackColor = False
        '
        'btn_especialidades
        '
        Me.btn_especialidades.BackColor = System.Drawing.Color.Transparent
        Me.btn_especialidades.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_especialidades.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_especialidades.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.btn_especialidades.Image = CType(resources.GetObject("btn_especialidades.Image"), System.Drawing.Image)
        Me.btn_especialidades.ImageAlign = System.Drawing.ContentAlignment.TopLeft
        Me.btn_especialidades.Location = New System.Drawing.Point(3, 240)
        Me.btn_especialidades.Name = "btn_especialidades"
        Me.btn_especialidades.Size = New System.Drawing.Size(204, 63)
        Me.btn_especialidades.TabIndex = 2
        Me.btn_especialidades.Text = "ESPECIALIDADES"
        Me.btn_especialidades.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_especialidades.UseVisualStyleBackColor = False
        '
        'btn_doctores
        '
        Me.btn_doctores.BackColor = System.Drawing.Color.Transparent
        Me.btn_doctores.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_doctores.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_doctores.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.btn_doctores.Image = CType(resources.GetObject("btn_doctores.Image"), System.Drawing.Image)
        Me.btn_doctores.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_doctores.Location = New System.Drawing.Point(3, 193)
        Me.btn_doctores.Name = "btn_doctores"
        Me.btn_doctores.Size = New System.Drawing.Size(204, 41)
        Me.btn_doctores.TabIndex = 1
        Me.btn_doctores.Text = "DOCTORES"
        Me.btn_doctores.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_doctores.UseVisualStyleBackColor = False
        '
        'btn_personas
        '
        Me.btn_personas.BackColor = System.Drawing.Color.Transparent
        Me.btn_personas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btn_personas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_personas.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_personas.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.btn_personas.Image = CType(resources.GetObject("btn_personas.Image"), System.Drawing.Image)
        Me.btn_personas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_personas.Location = New System.Drawing.Point(3, 309)
        Me.btn_personas.Name = "btn_personas"
        Me.btn_personas.Size = New System.Drawing.Size(204, 53)
        Me.btn_personas.TabIndex = 0
        Me.btn_personas.Text = "PERSONAS"
        Me.btn_personas.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_personas.UseVisualStyleBackColor = False
        '
        'flpaneldash
        '
        Me.flpaneldash.BackColor = System.Drawing.Color.MidnightBlue
        Me.flpaneldash.Controls.Add(Me.Panel6)
        Me.flpaneldash.Controls.Add(Me.btn_consultas)
        Me.flpaneldash.Controls.Add(Me.btn_doctores)
        Me.flpaneldash.Controls.Add(Me.btn_especialidades)
        Me.flpaneldash.Controls.Add(Me.btn_personas)
        Me.flpaneldash.Controls.Add(Me.btnusuarios)
        Me.flpaneldash.Controls.Add(Me.btndiagnostico)
        Me.flpaneldash.Controls.Add(Me.btn_salir)
        Me.flpaneldash.Dock = System.Windows.Forms.DockStyle.Left
        Me.flpaneldash.Location = New System.Drawing.Point(0, 0)
        Me.flpaneldash.Name = "flpaneldash"
        Me.flpaneldash.Size = New System.Drawing.Size(214, 526)
        Me.flpaneldash.TabIndex = 6
        '
        'Panel6
        '
        Me.Panel6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel6.Controls.Add(Me.ppmenu)
        Me.Panel6.Location = New System.Drawing.Point(3, 3)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(207, 132)
        Me.Panel6.TabIndex = 10
        '
        'ppmenu
        '
        Me.ppmenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.ppmenu.Cursor = System.Windows.Forms.Cursors.Default
        Me.ppmenu.Image = CType(resources.GetObject("ppmenu.Image"), System.Drawing.Image)
        Me.ppmenu.Location = New System.Drawing.Point(-22, -7)
        Me.ppmenu.Name = "ppmenu"
        Me.ppmenu.Size = New System.Drawing.Size(196, 136)
        Me.ppmenu.TabIndex = 7
        Me.ppmenu.TabStop = False
        '
        'btndiagnostico
        '
        Me.btndiagnostico.BackColor = System.Drawing.Color.Transparent
        Me.btndiagnostico.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btndiagnostico.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndiagnostico.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.btndiagnostico.Image = CType(resources.GetObject("btndiagnostico.Image"), System.Drawing.Image)
        Me.btndiagnostico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btndiagnostico.Location = New System.Drawing.Point(3, 423)
        Me.btndiagnostico.Name = "btndiagnostico"
        Me.btndiagnostico.Size = New System.Drawing.Size(204, 52)
        Me.btndiagnostico.TabIndex = 11
        Me.btndiagnostico.Text = "DIAGNOSTICO"
        Me.btndiagnostico.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btndiagnostico.UseVisualStyleBackColor = False
        '
        'btn_salir
        '
        Me.btn_salir.BackColor = System.Drawing.Color.Transparent
        Me.btn_salir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_salir.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.btn_salir.Image = CType(resources.GetObject("btn_salir.Image"), System.Drawing.Image)
        Me.btn_salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_salir.Location = New System.Drawing.Point(3, 481)
        Me.btn_salir.Name = "btn_salir"
        Me.btn_salir.Size = New System.Drawing.Size(201, 42)
        Me.btn_salir.TabIndex = 5
        Me.btn_salir.Text = "        Salir "
        Me.btn_salir.UseVisualStyleBackColor = False
        '
        'panelperyusu
        '
        Me.panelperyusu.Location = New System.Drawing.Point(210, -4)
        Me.panelperyusu.Name = "panelperyusu"
        Me.panelperyusu.Size = New System.Drawing.Size(683, 531)
        Me.panelperyusu.TabIndex = 7
        '
        'frmdashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(892, 526)
        Me.Controls.Add(Me.panelperyusu)
        Me.Controls.Add(Me.flpaneldash)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmdashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmdashboard"
        Me.flpaneldash.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        CType(Me.ppmenu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_consultas As Button
    Friend WithEvents btn_especialidades As Button
    Friend WithEvents btn_doctores As Button
    Friend WithEvents btn_personas As Button
    Friend WithEvents btnusuarios As Button
    Friend WithEvents flpaneldash As FlowLayoutPanel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents btn_salir As Button
    Friend WithEvents ppmenu As PictureBox
    Friend WithEvents panelperyusu As Panel
    Friend WithEvents btndiagnostico As Button
    Friend WithEvents ttmensaje As ToolTip
End Class
