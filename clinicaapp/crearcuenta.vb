Imports System.ComponentModel
Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports Mysqlx

Public Class crearcuenta
    Dim conexion1 As New conexion1()

    ' Contraseña de administrador predefinida
    Const contraamin As String = "contra1"

    Private Sub btnregresar_Click(sender As Object, e As EventArgs) Handles btnregresar.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles gbcrearcontra.Enter

    End Sub

    Private Sub bnguardar_Click(sender As Object, e As EventArgs) Handles bnguardar.Click
        Dim nombre As String = txt_crearnombre.Text.Trim()
        Dim password As String = txt_crearpassword.Text.Trim()
        Dim correo As String = txt_crearcorreo.Text.Trim()
        Dim tipo_usuario As String = cbo_tipousuario.Text.Trim()
        ' Validaciones básicas
        If String.IsNullOrEmpty(nombre) OrElse String.IsNullOrEmpty(password) OrElse String.IsNullOrEmpty(correo) OrElse String.IsNullOrEmpty(tipo_usuario) Then
            MessageBox.Show("Por favor, ingrese un nombre de usuario y una contraseña.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return ' Salir del sub si los campos están vacíos
        End If
        'validar la contra de admin para usuarios de privilegios
        If tipo_usuario = "ADMINISTRADOR" Or tipo_usuario = "DOCTOR" Or tipo_usuario = "RECEPCION" Then
            If txtcontraadmin.Text.Trim() <> contraamin Then
                MessageBox.Show("Contraseña de autorización incorrecta.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
        End If



        Try
            Dim conn = conexion1.Abrir()
            Dim insertQuery As String = "INSERT INTO usuarios (nombre,correo,password,tipo_usuario) VALUES (@nombre,@correo,@password,@tipo_usuario)"
            Using command As New MySqlCommand(insertQuery, conn)
                ' Añadir parámetros para evitar inyección SQL
                command.Parameters.AddWithValue("@nombre", nombre)
                command.Parameters.AddWithValue("@correo", correo)
                command.Parameters.AddWithValue("@password", HashSHA256(password)) ' ¡Recordatorio: HASEAR CONTRASEÑA
                command.Parameters.AddWithValue("@tipo_usuario", tipo_usuario)

                Dim rowsAffected As Integer = command.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Usuario '" & nombre & "' registrado exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' Opcional: Limpiar los campos después de un registro exitoso
                    txt_crearnombre.Clear()
                    txt_crearpassword.Clear()
                    txt_crearcorreo.Clear()
                    txtcontraadmin.Clear()
                    cbo_tipousuario.SelectedIndex = -1 'limpiar combo box
                    txt_crearnombre.Focus() ' Poner el foco en el campo de usuario
                Else
                    MessageBox.Show("No se pudo registrar el usuario. Inténtelo de nuevo.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("ERROR DE BASE DE DATOS AL REGISTRAR USUARIO: " & ex.Message, "ERROR MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try





    End Sub
    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub cbo_tipousuario_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbo_tipousuario.SelectedIndexChanged
        If cbo_tipousuario.SelectedItem IsNot Nothing Then

            Dim eleccioncbo As String = cbo_tipousuario.SelectedItem.ToString()
            'ESTO ES PARA QUE A LA HORA DE CREAR UN USUARIO CON PRIVILEGIOS PIDA UN PASSWORD COMO METODO DE SEGURIDAD
            If eleccioncbo = "ADMINISTRADOR" Or eleccioncbo = "RECEPCION" Or eleccioncbo = "DOCTOR" Then
                txtcontraadmin.Visible = True
                lblcodigoadmin.Visible = True
            Else
                txtcontraadmin.Visible = False
                lblcodigoadmin.Visible = False
            End If
        End If
    End Sub

    Private Sub crearcuenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtcontraadmin.Visible = False
        lblcodigoadmin.Visible = False
        cbo_tipousuario.Items.AddRange(New String() {"RECEPCION", "DOCTOR", "ADMINISTRADOR"})
    End Sub


    Private Sub txtcontraadmin_Validating(sender As Object, e As CancelEventArgs) Handles txtcontraadmin.Validating
        If DirectCast(sender, TextBox).Text.Length > 0 Then
            Me.erroricon.SetError(sender, "")
        Else
            Me.erroricon.SetError(sender, "ES NECESARIO LA AUTORIZACIÓN DEL ADMIN")
        End If
    End Sub



    Private Sub txt_crearpassword_Validating(sender As Object, e As CancelEventArgs) Handles txt_crearpassword.Validating
        If DirectCast(sender, TextBox).Text.Length > 0 Then
            Me.erroricon.SetError(sender, "")
        Else
            Me.erroricon.SetError(sender, "COLOQUE SU CONTRASEÑA")
        End If
    End Sub
End Class