<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class crearcuenta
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
        Me.txt_crearnombre = New System.Windows.Forms.TextBox()
        Me.gbcrearcontra = New System.Windows.Forms.GroupBox()
        Me.lblcodigoadmin = New System.Windows.Forms.Label()
        Me.txtcontraadmin = New System.Windows.Forms.TextBox()
        Me.cbo_tipousuario = New System.Windows.Forms.ComboBox()
        Me.txt_tipousuario = New System.Windows.Forms.Label()
        Me.txt_crearcorreo = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnregresar = New System.Windows.Forms.Button()
        Me.bnguardar = New System.Windows.Forms.Button()
        Me.txt_crearpassword = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.erroricon = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.gbcrearcontra.SuspendLayout()
        CType(Me.erroricon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txt_crearnombre
        '
        Me.txt_crearnombre.Location = New System.Drawing.Point(241, 45)
        Me.txt_crearnombre.Name = "txt_crearnombre"
        Me.txt_crearnombre.Size = New System.Drawing.Size(205, 29)
        Me.txt_crearnombre.TabIndex = 2
        '
        'gbcrearcontra
        '
        Me.gbcrearcontra.Controls.Add(Me.lblcodigoadmin)
        Me.gbcrearcontra.Controls.Add(Me.txtcontraadmin)
        Me.gbcrearcontra.Controls.Add(Me.cbo_tipousuario)
        Me.gbcrearcontra.Controls.Add(Me.txt_tipousuario)
        Me.gbcrearcontra.Controls.Add(Me.txt_crearcorreo)
        Me.gbcrearcontra.Controls.Add(Me.Label3)
        Me.gbcrearcontra.Controls.Add(Me.btnregresar)
        Me.gbcrearcontra.Controls.Add(Me.bnguardar)
        Me.gbcrearcontra.Controls.Add(Me.txt_crearpassword)
        Me.gbcrearcontra.Controls.Add(Me.txt_crearnombre)
        Me.gbcrearcontra.Controls.Add(Me.Label2)
        Me.gbcrearcontra.Controls.Add(Me.Label1)
        Me.gbcrearcontra.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbcrearcontra.Location = New System.Drawing.Point(23, 58)
        Me.gbcrearcontra.Name = "gbcrearcontra"
        Me.gbcrearcontra.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.gbcrearcontra.Size = New System.Drawing.Size(733, 370)
        Me.gbcrearcontra.TabIndex = 1
        Me.gbcrearcontra.TabStop = False
        Me.gbcrearcontra.Text = "                                CREAR CUENTA"
        '
        'lblcodigoadmin
        '
        Me.lblcodigoadmin.AutoSize = True
        Me.lblcodigoadmin.Location = New System.Drawing.Point(537, 58)
        Me.lblcodigoadmin.Name = "lblcodigoadmin"
        Me.lblcodigoadmin.Size = New System.Drawing.Size(144, 72)
        Me.lblcodigoadmin.TabIndex = 11
        Me.lblcodigoadmin.Text = "  Autorización " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "         de " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "administrador:"
        '
        'txtcontraadmin
        '
        Me.txtcontraadmin.Location = New System.Drawing.Point(525, 150)
        Me.txtcontraadmin.Name = "txtcontraadmin"
        Me.txtcontraadmin.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtcontraadmin.Size = New System.Drawing.Size(165, 29)
        Me.txtcontraadmin.TabIndex = 10
        '
        'cbo_tipousuario
        '
        Me.cbo_tipousuario.FormattingEnabled = True
        Me.cbo_tipousuario.Items.AddRange(New Object() {"PACIENTE"})
        Me.cbo_tipousuario.Location = New System.Drawing.Point(239, 197)
        Me.cbo_tipousuario.Name = "cbo_tipousuario"
        Me.cbo_tipousuario.Size = New System.Drawing.Size(206, 32)
        Me.cbo_tipousuario.TabIndex = 9
        '
        'txt_tipousuario
        '
        Me.txt_tipousuario.AutoSize = True
        Me.txt_tipousuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_tipousuario.Location = New System.Drawing.Point(34, 195)
        Me.txt_tipousuario.Name = "txt_tipousuario"
        Me.txt_tipousuario.Size = New System.Drawing.Size(163, 24)
        Me.txt_tipousuario.TabIndex = 8
        Me.txt_tipousuario.Text = "Tipo de usuario:"
        '
        'txt_crearcorreo
        '
        Me.txt_crearcorreo.Location = New System.Drawing.Point(241, 101)
        Me.txt_crearcorreo.Name = "txt_crearcorreo"
        Me.txt_crearcorreo.Size = New System.Drawing.Size(205, 29)
        Me.txt_crearcorreo.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(34, 104)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(159, 24)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Ingresar correo:"
        '
        'btnregresar
        '
        Me.btnregresar.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnregresar.Location = New System.Drawing.Point(38, 289)
        Me.btnregresar.Name = "btnregresar"
        Me.btnregresar.Size = New System.Drawing.Size(173, 60)
        Me.btnregresar.TabIndex = 5
        Me.btnregresar.Text = "REGRESAR"
        Me.btnregresar.UseVisualStyleBackColor = False
        '
        'bnguardar
        '
        Me.bnguardar.BackColor = System.Drawing.Color.DodgerBlue
        Me.bnguardar.Location = New System.Drawing.Point(495, 289)
        Me.bnguardar.Name = "bnguardar"
        Me.bnguardar.Size = New System.Drawing.Size(173, 60)
        Me.bnguardar.TabIndex = 4
        Me.bnguardar.Text = "GUARDAR"
        Me.bnguardar.UseVisualStyleBackColor = False
        '
        'txt_crearpassword
        '
        Me.txt_crearpassword.Location = New System.Drawing.Point(241, 150)
        Me.txt_crearpassword.Name = "txt_crearpassword"
        Me.txt_crearpassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_crearpassword.Size = New System.Drawing.Size(205, 29)
        Me.txt_crearpassword.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(34, 155)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(201, 24)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Ingresar contraseña:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(34, 50)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nombre:"
        '
        'erroricon
        '
        Me.erroricon.ContainerControl = Me
        '
        'crearcuenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.gbcrearcontra)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "crearcuenta"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "crearcuenta"
        Me.gbcrearcontra.ResumeLayout(False)
        Me.gbcrearcontra.PerformLayout()
        CType(Me.erroricon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents txt_crearnombre As TextBox
    Friend WithEvents gbcrearcontra As GroupBox
    Friend WithEvents txt_tipousuario As Label
    Friend WithEvents txt_crearcorreo As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnregresar As Button
    Friend WithEvents bnguardar As Button
    Friend WithEvents txt_crearpassword As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cbo_tipousuario As ComboBox
    Friend WithEvents lblcodigoadmin As Label
    Friend WithEvents txtcontraadmin As TextBox
    Friend WithEvents erroricon As ErrorProvider
End Class
