Imports System.ComponentModel
Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Crypto.Digests
Public Class Form1
    Dim conexion1 As New conexion1() 'OBJETO DE CLASE CONEXION, HACE QUE SE LIGUE A LA BASE DE DATOS
    Public id_del_usuario_logueado As Integer

    Public Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim conn = conexion1.Abrir() 'PROBAR EL ESTADO DE CONEXION CON EL SERVER 







    End Sub
    Private Sub AbrirDashboard(id As Integer, rol As String)
        Dim dashboard As New frmdashboard()
        dashboard.idusuario = id
        dashboard.ocultarboton = rol.Trim().ToLower()
        dashboard.Show()
        Me.Hide()



    End Sub




    Private Sub btningresar_Click(sender As Object, e As EventArgs) Handles btningresar.Click

        Dim conn = conexion1.Abrir() 'instancia a objetos de la clase de conexio para abrir la conexion de base de datos

        If conn IsNot Nothing Then
            Dim correo As String = txt_correo.Text.Trim()
            Dim password As String = txt_password.Text.Trim()
            If String.IsNullOrEmpty(correo) OrElse String.IsNullOrEmpty(password) Then
                MessageBox.Show("Por favor, ingrese su correo y una contraseña.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return ' Salir del sub si los campos están vacíos

            End If
            Dim hashpassword As String = HashSHA256(password) 'se haseha contra para compararla a la base de datos
            Dim query As String = "SELECT * FROM usuarios WHERE correo = @correo and password = @password"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@correo", correo)
                cmd.Parameters.AddWithValue("@password", hashpassword)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then 'si existe// si es verdadero

                        UsuarioID = Convert.ToInt32(reader("id"))
                        TipoUsuario = reader("tipo_usuario").ToString().Trim().ToLower()


                        Dim tipodeusuario As String = reader("tipo_usuario").ToString()
                        Dim dashboard As New frmdashboard()
                        dashboard.idusuario = UsuarioID
                        dashboard.ocultarboton = tipodeusuario
                        dashboard.Show()
                        Me.Hide()





                        MessageBox.Show("INICIO DE SESIÓN ÉXITOSO.", "ÉXITO", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("USUARIO O CONTRASEÑA INCORRECTO.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    End If
                End Using
            End Using
            conexion1.Cerrar()

        Else
            MessageBox.Show("NO SE PUDO CONECTAR A LA BASE DE DATOS...", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End If
    End Sub
    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        cerrar()
        Me.Close()

    End Sub

    Public Sub cerrar()
        conexion1.Cerrar()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub llcrearusuario_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles llcrearusuario.LinkClicked
        crearcuenta.Show()
        Me.Hide()
    End Sub




    Private Sub txt_password_Validating(sender As Object, e As CancelEventArgs) Handles txt_password.Validating
        If DirectCast(sender, TextBox).Text.Length > 0 Then
            Me.erroricon.SetError(sender, "")
        Else
            Me.erroricon.SetError(sender, "COLOQUE SU CONTRASEÑA")
        End If
    End Sub
End Class
