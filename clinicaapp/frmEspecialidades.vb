Imports MySql.Data.MySqlClient
Public Class frmEspecialidades
    Dim conexion1 As New conexion1()

    Private Sub btnregresar_Click(sender As Object, e As EventArgs) Handles btnregresar.Click
        Dim dashboard As New frmdashboard()
        dashboard.idusuario = UsuarioID
        dashboard.ocultarboton = TipoUsuario
        dashboard.Show()
        Me.Close()

    End Sub






    Private Sub btnguardadresp_Click(sender As Object, e As EventArgs) Handles btnguardadresp.Click
        Dim descripcion As String = txt_especialidad.Text.Trim()
        If String.IsNullOrEmpty(descripcion) Then
            MessageBox.Show("Por favor, ingrese una especialidad.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return ' Salir del sub si los campos están vacíos
        End If
        Try
            Dim conn = conexion1.Abrir()
            Dim insertQuery As String = "INSERT INTO especialidad (descripcion) VALUES (@descripcion)"
            Using command As New MySqlCommand(insertQuery, conn)
                ' Añadir parámetros para evitar inyección SQL
                command.Parameters.AddWithValue("@descripcion", descripcion)


                Dim rowsAffected As Integer = command.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Especialidad '" & descripcion & "' Registrado exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' Opcional: Limpiar los campos después de un registro exitoso
                    txt_especialidad.Clear()

                    txt_especialidad.Focus() ' Poner el foco en el campo de usuario
                Else
                    MessageBox.Show("No se pudo registrar la especialidad. Inténtelo de nuevo.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("ERROR DE BASE DE DATOS AL REGISTRAR LA ESPECIALIDAD: " & ex.Message, "ERROR MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub








    Private Sub frmEspecialidades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'MANDAR A LLAMAR AL METODO CARGAR DATOS
        cargarEspecialidades()
    End Sub
    Sub cargarEspecialidades()
        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "SELECT * FROM especialidad"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            'ASIGNAR EL DATATABLE A UN DATAGRIDVIEW O SIMILAR PARA MOSTAR DATOS
            dgv_especialidades.datasource = dt
        Catch ex As Exception
            MessageBox.Show("Error al cargar las especialidades: " & ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub









    Private Sub dgv_especialidades_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_especialidades.CellContentClick
        ' Aquí puedes manejar el evento de clic en la celda si es necesario
        ' Por ejemplo, si quieres mostrar un mensaje con el ID de la especialidad seleccionada:
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_especialidades.Rows(e.RowIndex)
            Dim especialidadId As Integer = Convert.ToInt32(row.Cells("id").Value) ' Asegúrate de que "id" es el nombre correcto de la columna
            Dim descripcion As String = row.Cells("descripcion").Value.ToString() ' Asegúrate de que "descripcion" es el nombre correcto de la columna
            txt_especialidad.Text = descripcion ' Mostrar la descripción en el TextBox
            lbl_id.Text = especialidadId.ToString() ' Mostrar el ID en la etiqueta lbl_id
            MessageBox.Show("ID de la especialidad seleccionada: " & especialidadId.ToString(), "Especialidad Seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


















    Private Sub btn_eliminarreg_Click(sender As Object, e As EventArgs) Handles btn_eliminarreg.Click
        Dim id_especialidad As Integer

        If Integer.TryParse(lbl_id.Text, id_especialidad) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim deleteQuery As String = "DELETE FROM especialidad WHERE id = @id"
                Using command As New MySqlCommand(deleteQuery, conn)
                    command.Parameters.AddWithValue("@id", id_especialidad)
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Especialidad eliminada exitosamente.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        cargarEspecialidades() ' Recargar las especialidades después de eliminar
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









    Private Sub btn_guardarcambios_Click(sender As Object, e As EventArgs) Handles btn_guardarcambios.Click
        Dim id_especialidad As Integer
        Dim descripcion As String = txt_especialidad.Text.Trim()
        If Integer.TryParse(lbl_id.Text, id_especialidad) AndAlso Not String.IsNullOrEmpty(descripcion) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim updatequerty As String = "UPDATE especialidad SET descripcion = @descripcion WHERE id= @id"
                Using command As New MySqlCommand(updatequerty, conn)
                    command.Parameters.AddWithValue("@descripcion", descripcion)
                    command.Parameters.AddWithValue("@id", id_especialidad)
                    Dim rowsaffected As Integer = command.ExecuteNonQuery()
                    If rowsaffected > 0 Then
                        MessageBox.Show("Especialidad actualizada exitosaente.", "Actualizacion exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        cargarEspecialidades() 'recargar las especialidades despuies de actualizar
                    Else
                        MessageBox.Show("No se puede actualizar especialidad.", "Intentelo de nuevo", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    End If

                End Using
            Catch ex As Exception
                MessageBox.Show("Error al actualizar la especialidad." & ex.Message, "ERROR MYSQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Por favor, selecciona una especialidad y asegurese de que la descripcion no esté vacía.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub


End Class