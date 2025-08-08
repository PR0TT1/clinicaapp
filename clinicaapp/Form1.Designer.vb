<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_correo = New System.Windows.Forms.TextBox()
        Me.txt_password = New System.Windows.Forms.TextBox()
        Me.btningresar = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.llcrearusuario = New System.Windows.Forms.LinkLabel()
        Me.pbcontra = New System.Windows.Forms.PictureBox()
        Me.pbcorreo = New System.Windows.Forms.PictureBox()
        Me.btnsalir = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.erroricon = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.GroupBox1.SuspendLayout()
        CType(Me.pbcontra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbcorreo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.erroricon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(49, 67)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "CORREO:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(34, 151)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(158, 24)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "CONTRASEÑA:"
        '
        'txt_correo
        '
        Me.txt_correo.BackColor = System.Drawing.SystemColors.ControlLight
        Me.txt_correo.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_correo.Location = New System.Drawing.Point(213, 67)
        Me.txt_correo.Name = "txt_correo"
        Me.txt_correo.Size = New System.Drawing.Size(233, 22)
        Me.txt_correo.TabIndex = 2
        '
        'txt_password
        '
        Me.txt_password.BackColor = System.Drawing.SystemColors.ControlLight
        Me.txt_password.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_password.Location = New System.Drawing.Point(213, 150)
        Me.txt_password.Name = "txt_password"
        Me.txt_password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_password.Size = New System.Drawing.Size(233, 22)
        Me.txt_password.TabIndex = 3
        '
        'btningresar
        '
        Me.btningresar.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btningresar.Location = New System.Drawing.Point(154, 214)
        Me.btningresar.Name = "btningresar"
        Me.btningresar.Size = New System.Drawing.Size(204, 60)
        Me.btningresar.TabIndex = 4
        Me.btningresar.Text = "INGRESAR"
        Me.btningresar.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.llcrearusuario)
        Me.GroupBox1.Controls.Add(Me.pbcontra)
        Me.GroupBox1.Controls.Add(Me.pbcorreo)
        Me.GroupBox1.Controls.Add(Me.btningresar)
        Me.GroupBox1.Controls.Add(Me.txt_password)
        Me.GroupBox1.Controls.Add(Me.txt_correo)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(199, 52)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(589, 335)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "                               BIENVENIDO"
        '
        'llcrearusuario
        '
        Me.llcrearusuario.AutoSize = True
        Me.llcrearusuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.llcrearusuario.Location = New System.Drawing.Point(210, 289)
        Me.llcrearusuario.Name = "llcrearusuario"
        Me.llcrearusuario.Size = New System.Drawing.Size(92, 15)
        Me.llcrearusuario.TabIndex = 8
        Me.llcrearusuario.TabStop = True
        Me.llcrearusuario.Text = "REGISTRATE"
        '
        'pbcontra
        '
        Me.pbcontra.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pbcontra.Image = CType(resources.GetObject("pbcontra.Image"), System.Drawing.Image)
        Me.pbcontra.Location = New System.Drawing.Point(38, 178)
        Me.pbcontra.Name = "pbcontra"
        Me.pbcontra.Size = New System.Drawing.Size(410, 3)
        Me.pbcontra.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.pbcontra.TabIndex = 9
        Me.pbcontra.TabStop = False
        '
        'pbcorreo
        '
        Me.pbcorreo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pbcorreo.Image = CType(resources.GetObject("pbcorreo.Image"), System.Drawing.Image)
        Me.pbcorreo.Location = New System.Drawing.Point(36, 95)
        Me.pbcorreo.Name = "pbcorreo"
        Me.pbcorreo.Size = New System.Drawing.Size(410, 3)
        Me.pbcorreo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.pbcorreo.TabIndex = 8
        Me.pbcorreo.TabStop = False
        '
        'btnsalir
        '
        Me.btnsalir.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnsalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir.Location = New System.Drawing.Point(675, 398)
        Me.btnsalir.Name = "btnsalir"
        Me.btnsalir.Size = New System.Drawing.Size(113, 40)
        Me.btnsalir.TabIndex = 6
        Me.btnsalir.Text = "SALIR"
        Me.btnsalir.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.ForeColor = System.Drawing.SystemColors.InactiveBorder
        Me.Panel1.Location = New System.Drawing.Point(0, -1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(193, 452)
        Me.Panel1.TabIndex = 7
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(3, 120)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(178, 166)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'erroricon
        '
        Me.erroricon.ContainerControl = Me
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLight
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnsalir)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.pbcontra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbcorreo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.erroricon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_correo As TextBox
    Friend WithEvents txt_password As TextBox
    Friend WithEvents btningresar As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnsalir As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pbcorreo As PictureBox
    Friend WithEvents pbcontra As PictureBox
    Friend WithEvents llcrearusuario As LinkLabel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents erroricon As ErrorProvider
End Class
