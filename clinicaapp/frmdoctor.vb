Imports MySql.Data.MySqlClient
Public Class frmdoctor
    Dim conexion1 As New conexion1()
    Public idusuario As Integer

    Private Sub dgv_doctores_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_doctores.CellContentClick
        ' Aquí puedes manejar el evento de clic en la celda si es necesario
        'se carga la info a los txt
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_doctores.Rows(e.RowIndex)
            txt_nomdoc.Text = row.Cells("NOMBRE").Value.ToString()
            txtapellidodoc.Text = row.Cells("APELLIDOS").Value.ToString()
            txtedaddoc.Text = row.Cells("EDAD").Value.ToString()
            txtdirdoctor.Text = row.Cells("DIRECCION").Value.ToString()
            txtcorreodoc.Text = row.Cells("CORREO").Value.ToString()
            txtnumdoc.Text = row.Cells("TELEFONO").Value.ToString()
            cboespecialidades.Text = row.Cells("ESPECIALIDAD").Value.ToString()
            lbliddoc.Text = row.Cells("ID").Value.ToString() ' Mostrar el ID en la etiqueta lbl_id


        End If


    End Sub








    Sub cargadelasespecialidadesagregadas()
        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "SELECT id, descripcion FROM especialidad"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            cboespecialidades.DataSource = dt
            cboespecialidades.DisplayMember = "descripcion"
            cboespecialidades.ValueMember = "id"
        Catch ex As Exception
            MessageBox.Show("Error al cargar especialidades: " & ex.Message)
        End Try
    End Sub











    Private Sub frmdoctor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'MANDAR A LLAMAR AL METODO CARGAR DATOS
        vistadoctores()
        cargadelasespecialidadesagregadas()



    End Sub

    Sub vistadoctores()
        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "SELECT * FROM vista_doctor"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            'ASIGNAR EL DATATABLE A UN DATAGRIDVIEW O SIMILAR PARA MOSTAR DATOS
            dgv_doctores.DataSource = dt


        Catch ex As Exception
            MessageBox.Show("Error al cargar las especialidades: " & ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub











    Private Sub btn_eliminardoc_Click(sender As Object, e As EventArgs) Handles btn_eliminardoc.Click
        Dim id As Integer

        If Integer.TryParse(lbliddoc.Text, id) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim deleteQuery As String = "DELETE FROM doctor WHERE id = @id"
                Using command As New MySqlCommand(deleteQuery, conn)
                    command.Parameters.AddWithValue("@id", id)
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Doctor eliminado éxitosamente exitosamente.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        vistadoctores() ' Recargar las especialidades después de eliminar
                    Else
                        MessageBox.Show("No se pudo eliminar la especialidad. Inténtelo de nuevo.", "Error de Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al eliminar el doctor: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Por favor, seleccione un doctor para que sea eliminado.", "Selección Invalida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub













    Private Sub bnt_actualizardoc_Click(sender As Object, e As EventArgs) Handles bnt_actualizardoc.Click
        Dim id As Integer
        If Integer.TryParse(lbliddoc.Text, id) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim updateQuery As String = "UPDATE doctor SET nombre_completo = @nombre, apellidos = @apellidos, edad = @edad, direccion = @direccion, correo = @correo, telefono = @telefono, especialidad_id = @especialidad_id where id=@id"
                Using command As New MySqlCommand(updateQuery, conn)

                    command.Parameters.AddWithValue("@nombre", txt_nomdoc.Text.Trim())
                    command.Parameters.AddWithValue("@apellidos", txtapellidodoc.Text.Trim())
                    command.Parameters.AddWithValue("@edad", txtedaddoc.Text.Trim())
                    command.Parameters.AddWithValue("@direccion", txtdirdoctor.Text.Trim())
                    command.Parameters.AddWithValue("@correo", txtcorreodoc.Text.Trim())
                    command.Parameters.AddWithValue("@telefono", txtnumdoc.Text.Trim())
                    command.Parameters.AddWithValue("@especialidad_id", cboespecialidades.SelectedValue)
                    command.Parameters.AddWithValue("@id", id)


                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Doctor actualizado correctamente.", "Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txt_nomdoc.Clear()
                        txtapellidodoc.Clear()
                        txtedaddoc.Clear()
                        txtdirdoctor.Clear()
                        txtcorreodoc.Clear()
                        txtnumdoc.Clear()
                        cboespecialidades.SelectedIndex = -1
                        lbliddoc.Text = ""

                        vistadoctores()
                        dgv_doctores.Refresh()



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











    Private Sub btn_guardardoc_Click(sender As Object, e As EventArgs) Handles btn_guardardoc.Click
        ' Validación de campos obligatorios
        If String.IsNullOrWhiteSpace(txt_nomdoc.Text) OrElse
           String.IsNullOrWhiteSpace(txtapellidodoc.Text) OrElse
           String.IsNullOrWhiteSpace(txtedaddoc.Text) OrElse
           String.IsNullOrWhiteSpace(txtdirdoctor.Text) OrElse
           String.IsNullOrWhiteSpace(txtcorreodoc.Text) OrElse
           String.IsNullOrWhiteSpace(txtnumdoc.Text) OrElse
           cboespecialidades.SelectedValue Is Nothing Then

            MessageBox.Show("Por favor, complete todos los campos.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim conn = conexion1.Abrir()

            ' Consulta con especialidad y doctor
            Dim insertQuery As String = "INSERT INTO doctor (nombre_completo, apellidos, edad, direccion, correo, telefono, especialidad_id, usuarios_id) VALUES (@nombre, @apellidos, @edad, @direccion, @correo, @telefono, @especialidad_id, @usuarios_id)"

            Using command As New MySqlCommand(insertQuery, conn)
                'Parámetros del doctor
                command.Parameters.AddWithValue("@usuarios_id", idusuario)
                command.Parameters.AddWithValue("@nombre", txt_nomdoc.Text.Trim())
                command.Parameters.AddWithValue("@apellidos", txtapellidodoc.Text.Trim())
                command.Parameters.AddWithValue("@edad", txtedaddoc.Text.Trim())
                command.Parameters.AddWithValue("@direccion", txtdirdoctor.Text.Trim())
                command.Parameters.AddWithValue("@correo", txtcorreodoc.Text.Trim())
                command.Parameters.AddWithValue("@telefono", txtnumdoc.Text.Trim())
                command.Parameters.AddWithValue("@especialidad_id", cboespecialidades.SelectedValue)


                Dim rowsAffected As Integer = command.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MessageBox.Show("Doctor registrado exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    txt_nomdoc.Clear()
                    txtapellidodoc.Clear()
                    txtedaddoc.Clear()
                    txtdirdoctor.Clear()
                    txtcorreodoc.Clear()
                    txtnumdoc.Clear()
                    cboespecialidades.SelectedIndex = -1
                    lbliddoc.Text = ""
                    vistadoctores()
                    dgv_doctores.Refresh()
                Else
                    MessageBox.Show("No se pudo registrar el doctor. Inténtelo de nuevo.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al registrar el doctor: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_salirdoc_Click(sender As Object, e As EventArgs) Handles btn_salirdoc.Click
        Dim dashboard As New frmdashboard()
        dashboard.idusuario = UsuarioID
        dashboard.ocultarboton = TipoUsuario
        dashboard.Show()
        Me.Close()

    End Sub
End Class