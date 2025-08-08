Imports MySql.Data.MySqlClient

Public Class frmusuarios
    Dim conexion1 As New conexion1()

    Sub vistausuario()
        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "SELECT * FROM vista_usuario"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            'ASIGNAR EL DATATABLE A UN DATAGRIDVIEW O SIMILAR PARA MOSTAR DATOS
            dgvtablausuarios.DataSource = dt


        Catch ex As Exception
            MessageBox.Show("Error al cargar las personas. " & ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmusuarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        vistausuario()

    End Sub

    Private Sub btnguardarusuario_Click(sender As Object, e As EventArgs) Handles btnguardarusuario.Click
        ' Validación de campos obligatorios
        If String.IsNullOrWhiteSpace(txtcorreousuario.Text) OrElse
       String.IsNullOrWhiteSpace(txtcorreousuario.Text) OrElse
         cbotipousuario.SelectedIndex = -1 Then


            MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "INSERT INTO usuarios (nombre, correo, tipo_usuario) VALUES (@nombre, @correo, @tipo_usuario)"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nombre", txtcorreousuario.Text.Trim())
                cmd.Parameters.AddWithValue("@apellidos", txtcorreousuario.Text.Trim())
                cmd.Parameters.AddWithValue("@sangre", cbotipousuario.SelectedItem.ToString())


                Dim result = cmd.ExecuteNonQuery()
                If result > 0 Then
                    MessageBox.Show("Persona registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    txtcorreousuario.Clear()
                    txtnombreusuario.Clear()
                    cbotipousuario.SelectedIndex = -1



                    vistausuario()
                Else
                    MessageBox.Show("No se pudo registrar la persona.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al guardar la persona: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub dgvtablausuarios_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvtablausuarios.CellContentClick
        Dim fila As Integer = dgvtablausuarios.CurrentRow.Index
        lblidusuario.Text = dgvtablausuarios.Item("ID", fila).Value.ToString
        txtnombreusuario.Text = dgvtablausuarios.Item("NOMBRE", fila).Value.ToString
        txtcorreousuario.Text = dgvtablausuarios.Item("CORREO", fila).Value.ToString
        cbotipousuario.SelectedItem = dgvtablausuarios.Item("TIPO DE USUARIO", fila).Value.ToString

    End Sub

    Private Sub lblidusuario_Click(sender As Object, e As EventArgs) Handles lblidusuario.Click

    End Sub
End Class