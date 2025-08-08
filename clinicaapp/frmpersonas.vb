Imports MySql.Data.MySqlClient
Public Class frmpersonas
    Dim conexion1 As New conexion1()
    Public idusuario As Integer
    Sub vistapersonas()
        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "SELECT * FROM vista_usuarios_personas_detalle"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            'ASIGNAR EL DATATABLE A UN DATAGRIDVIEW O SIMILAR PARA MOSTAR DATOS
            dgvpersonas.DataSource = dt


        Catch ex As Exception
            MessageBox.Show("Error al cargar las personas. " & ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub btnperguardar_Click(sender As Object, e As EventArgs) Handles btnperguardar.Click
        ' Validación de campos obligatorios
        If String.IsNullOrWhiteSpace(txtpernombre.Text) OrElse
       String.IsNullOrWhiteSpace(txtpernombre.Text) OrElse
       String.IsNullOrWhiteSpace(txtpertel.Text) OrElse
       cbosangre.SelectedIndex = -1 OrElse
       String.IsNullOrWhiteSpace(txtpernumemer.Text) Then

            MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validación de fecha válida
        If dtpnacimiento.Value.Date > Date.Today Then
            MessageBox.Show("La fecha de nacimiento no puede ser en el futuro.", "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "INSERT INTO personas (nombre_completo, apellidos, telefono, fecha_nacimiento, tipo_sangre, contacto_emergencia, usuarios_id) VALUES (@nombre, @apellidos, @telefono, @fecha, @sangre, @contacto, @usuarios_id)"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nombre", txtpernombre.Text.Trim())
                cmd.Parameters.AddWithValue("@apellidos", txtperapellidos.Text.Trim())
                cmd.Parameters.AddWithValue("@telefono", txtpertel.Text.Trim())
                cmd.Parameters.AddWithValue("@fecha", dtpnacimiento.Value.Date)
                cmd.Parameters.AddWithValue("@sangre", cbosangre.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@contacto", txtpernumemer.Text.Trim())
                cmd.Parameters.AddWithValue("@usuarios_id", idusuario)

                Dim result = cmd.ExecuteNonQuery()
                If result > 0 Then
                    MessageBox.Show("Persona registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    txtperapellidos.Clear()
                    txtpernombre.Clear()
                    txtpernumemer.Clear()
                    txtpertel.Clear()
                    cbosangre.SelectedIndex = -1
                    dtpnacimiento.CustomFormat = ""


                    vistapersonas()
                Else
                    MessageBox.Show("No se pudo registrar la persona.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al guardar la persona: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub lblidpersona_Click(sender As Object, e As EventArgs) Handles lblidpersona.Click

    End Sub

    Private Sub dgvpersonas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpersonas.CellContentClick
        Dim fila As Integer = dgvpersonas.CurrentRow.Index
        lblidpersona.Text = dgvpersonas.Item("ID", fila).Value.ToString
        txtpernombre.Text = dgvpersonas.Item("NOMBRE", fila).Value.ToString
        txtperapellidos.Text = dgvpersonas.Item("APELLIDOS", fila).Value.ToString
        txtpertel.Text = dgvpersonas.Item("TELEFONO", fila).Value.ToString
        dtpnacimiento.Value = Convert.ToDateTime(dgvpersonas.Item("FECHA DE NACIMIENTO", fila).Value)
        cbosangre.SelectedItem = dgvpersonas.Item("TIPO DE SANGRE", fila).Value.ToString
        txtpernumemer.Text = dgvpersonas.Item("CONTACTO DE EMERGENCIA", fila).Value.ToString

    End Sub

    Private Sub frmpersonas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        vistapersonas()

    End Sub


    Private Sub btneliminarpers_Click(sender As Object, e As EventArgs) Handles btneliminarpers.Click
        Dim id_persona As Integer

        If Integer.TryParse(lblidpersona.Text, id_persona) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim deleteQuery As String = "DELETE FROM especialidad WHERE id = @id"
                Using command As New MySqlCommand(deleteQuery, conn)
                    command.Parameters.AddWithValue("@id", id_persona)
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Especialidad eliminada exitosamente.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Else
                        MessageBox.Show("No se pudo eliminar la especialidad. Inténtelo de nuevo.", "Error de Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al eliminar la especialidad: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Por favor, seleccione una especialidad para eliminar.", "Selección Invalida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnactualizarper_Click(sender As Object, e As EventArgs) Handles btnactualizarper.Click
        Dim id As Integer
        If Integer.TryParse(lblidpersona.Text, id) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim updateQuery As String = "UPDATE personas SET nombre_completo = @nombre, apellidos = @apellidos,telefono = @telefono, fecha_nacimiento= @fecha_nacimiento,tipo_sangre = @tipo_sangre,contacto_emergencia = @contacto_emergencia where id=@id"
                Using command As New MySqlCommand(updateQuery, conn)

                    command.Parameters.AddWithValue("@nombre", txtpernombre.Text.Trim())
                    command.Parameters.AddWithValue("@apellidos", txtperapellidos.Text.Trim())
                    command.Parameters.AddWithValue("@telefono", txtpertel.Text.Trim())
                    command.Parameters.AddWithValue("@fecha_nacimiento", dtpnacimiento.Value.Date)
                    command.Parameters.AddWithValue("@tipo_sangre", cbosangre.SelectedValue)
                    command.Parameters.AddWithValue("@contacto_emergencia", txtpernumemer.Text.Trim())
                    command.Parameters.AddWithValue("@id", id)


                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Doctor actualizado correctamente.", "Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtpernombre.Clear()
                        txtperapellidos.Clear()
                        txtpertel.Clear()
                        txtpernumemer.Clear()
                        dtpnacimiento.Value = Date.Today
                        cbosangre.SelectedIndex = -1
                        lblidpersona.Text = ""

                        vistapersonas()
                        dgvpersonas.Refresh()



                    Else
                        MessageBox.Show("No se pudo actualizar el doctor. Inténtelo de nuevo.", "Error de Actualización", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al actualizar el doctor: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Por favor, seleccione un doctor válido.", "Selección Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
End Class