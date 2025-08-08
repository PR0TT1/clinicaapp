Public Class frmdashboard
    Public idusuario As Integer

    Private frmdasobard As Form = Nothing

    Public Property ocultarboton As String


    Public Sub tipousuario(rol As String)
        If String.IsNullOrEmpty(rol) Then



        End If

        Select Case rol.ToLower()

            Case "administrador"
                flpaneldash.Controls("btnusuarios").Enabled = True
                flpaneldash.Controls("btn_doctores").Enabled = True
                flpaneldash.Controls("btn_especialidades").Enabled = True
                flpaneldash.Controls("btn_personas").Enabled = True
                flpaneldash.Controls("btn_consultas").Enabled = True

            Case "recepcion"
                flpaneldash.Controls("btnusuarios").Enabled = False
                flpaneldash.Controls("btn_doctores").Enabled = True
                flpaneldash.Controls("btn_especialidades").Enabled = False
                flpaneldash.Controls("btn_personas").Enabled = True
                flpaneldash.Controls("btn_consultas").Enabled = True

            Case "doctor"
                flpaneldash.Controls("btnusuarios").Enabled = False
                flpaneldash.Controls("btn_doctores").Enabled = False
                flpaneldash.Controls("btn_especialidades").Enabled = False
                flpaneldash.Controls("btn_personas").Enabled = True
                flpaneldash.Controls("btn_consultas").Enabled = True

            Case "paciente"
                flpaneldash.Controls("btnusuarios").Enabled = True
                flpaneldash.Controls("btn_doctores").Enabled = False
                flpaneldash.Controls("btn_especialidades").Enabled = False
                flpaneldash.Controls("btn_personas").Enabled = False
                flpaneldash.Controls("btn_consultas").Enabled = True
                flpaneldash.Controls("btndiagnostico").Visible = True


        End Select

    End Sub


    Private Sub frmdashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tipousuario(ocultarboton)
        MessageBox.Show("Tipo de usuario: " & ocultarboton & "")



        'ESTO SE UTILIZÓ PARA CAMBIAR DE COLOR LOS BOTONES  AL PASARLOS CON EL CURSOR
        For Each ctrl As Control In flpaneldash.Controls 'Se agarran todos los botones de el flpaneldash
            If TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                btn.FlatStyle = FlatStyle.Popup

                Dim originalColor As Color = btn.BackColor 'para dejar el color original

                AddHandler btn.MouseEnter, Sub(s, e2) 'evento de pasar el cursor
                                               btn.BackColor = Color.FromArgb(80, 85, 95) ' Color al pasar el mouse
                                           End Sub

                ' Evento al salir el cursor
                AddHandler btn.MouseLeave, Sub(s, e3)
                                               btn.BackColor = originalColor ' Restaurar color original
                                           End Sub
            End If
        Next


    End Sub




    Private Sub abrirformhijo(formhijo As Form)

        If frmdasobard IsNot Nothing Then frmdasobard.Close()
        frmdasobard = formhijo
        formhijo.TopLevel = False
        formhijo.FormBorderStyle = FormBorderStyle.None
        formhijo.Dock = DockStyle.Fill
        panelperyusu.Controls.Add(formhijo)
        panelperyusu.Tag = formhijo
        formhijo.BringToFront()
        formhijo.Show()





    End Sub
    Private Sub btn_personas_Click(sender As Object, e As EventArgs) Handles btn_personas.Click
        abrirformhijo(New frmpersonas)
    End Sub

    Private Sub btn_especialidades_Click(sender As Object, e As EventArgs) Handles btn_especialidades.Click
        frmEspecialidades.Show()
        Me.Hide()
    End Sub



    Private Sub btn_salir_Click(sender As Object, e As EventArgs) Handles btn_salir.Click

        Dim opcion As DialogResult
        opcion = MessageBox.Show("REALMENTE DESEA SALIR DE LA APLICACIÓN?", "SALIR DE LA APP",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If (opcion = DialogResult.Yes) Then
            Form1.Close()
            Me.Close()

        End If
    End Sub

    Private Sub btn_doctores_Click(sender As Object, e As EventArgs) Handles btn_doctores.Click

        Dim frm As New frmdoctor()
        frm.idusuario = idusuario
        frm.Show()

        Me.Hide()
    End Sub

    Private Sub btn_consultas_Click(sender As Object, e As EventArgs) Handles btn_consultas.Click
        abrirformhijo(New frmconsulta)
    End Sub

    Private Sub btnusuarios_Click(sender As Object, e As EventArgs) Handles btnusuarios.Click
        abrirformhijo(New frmusuarios)
    End Sub

    Private Sub btndiagnostico_Click(sender As Object, e As EventArgs) Handles btndiagnostico.Click
        abrirformhijo(New frmdiagnostico)
    End Sub

    Private Sub panelperyusu_Paint(sender As Object, e As PaintEventArgs) Handles panelperyusu.Paint

    End Sub

    Private Sub btn_consultas_MouseHover(sender As Object, e As EventArgs) Handles btn_consultas.MouseHover
        ttmensaje.SetToolTip(btn_consultas, "Se ingresan a los datos de consultas ")
        ttmensaje.ToolTipTitle = "CONSULTAS"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub

    Private Sub btn_doctores_MouseHover(sender As Object, e As EventArgs) Handles btn_doctores.MouseHover
        ttmensaje.SetToolTip(btn_doctores, "Se ingresan a los datos de doctores.")
        ttmensaje.ToolTipTitle = "DOCTORES"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub

    Private Sub btn_especialidades_MouseHover(sender As Object, e As EventArgs) Handles btn_especialidades.MouseHover
        ttmensaje.SetToolTip(btn_especialidades, "Se ingresan a los datos de especialidades.")
        ttmensaje.ToolTipTitle = "ESPECIALIDADES"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub

    Private Sub btn_personas_MouseHover(sender As Object, e As EventArgs) Handles btn_personas.MouseHover
        ttmensaje.SetToolTip(btn_personas, "Se ingresan a los datos de personas.")
        ttmensaje.ToolTipTitle = "PERSONAS"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub

    Private Sub btnusuarios_MouseHover(sender As Object, e As EventArgs) Handles btnusuarios.MouseHover
        ttmensaje.SetToolTip(btnusuarios, "Se ingresan a los datos de usuarios.")
        ttmensaje.ToolTipTitle = "USUARIOS"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub

    Private Sub btndiagnostico_MouseHover(sender As Object, e As EventArgs) Handles btndiagnostico.MouseHover
        ttmensaje.SetToolTip(btndiagnostico, "Se puede ver el diagnostico de los pacientes.")
        ttmensaje.ToolTipTitle = "DIAGNOSTICO"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub

    Private Sub btn_salir_MouseHover(sender As Object, e As EventArgs) Handles btn_salir.MouseHover
        ttmensaje.SetToolTip(btn_salir, "Si desea salir del app.")
        ttmensaje.ToolTipTitle = "SALIR"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub
End Class
