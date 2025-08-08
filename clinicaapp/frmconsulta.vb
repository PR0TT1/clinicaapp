Imports System.Drawing.Text
Imports MySql.Data.MySqlClient


Public Class frmconsulta
    Dim conexion1 As New conexion1()
    Public idusuario As Integer


    Private Sub cargaconsulta()
        Try
            Dim conn = conexion1.Abrir()
            Dim query As String = "SELECT * FROM vista_persona_y_consulta"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            'ASIGNAR EL DATATABLE A UN DATAGRIDVIEW O SIMILAR PARA MOSTAR DATOS
            dgvconsultas.DataSource = dt


        Catch ex As Exception
            MessageBox.Show("Error al cargar las especialidades: " & ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub



    Private Sub frmconsulta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargaconsulta()
        For Each col As DataGridViewColumn In dgvconsultas.Columns
            Console.WriteLine(col.Name)
        Next
    End Sub


    Private Sub btnactualizarcons_Click(sender As Object, e As EventArgs) Handles btnactualizarcons.Click
        Dim id As Integer
        If Integer.TryParse(lblidconsulta.Text, id) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim updateQuery As String = "UPDATE consulta SET numero_expediente = @numero_expediente, prioridad = @prioridad, fecha_ingreso = @fecha_ingreso, sintomas = @sintomas, padecimientos = @padecimientos, alergias = @alergias, signos = @signos, presion = @presion, temperatura = @temperatura, peso = @peso, estatura = @estatura WHERE id =@id"
                Using command As New MySqlCommand(updateQuery, conn)

                    command.Parameters.AddWithValue("@numero_expediente", txtexpedientecons.Text.Trim())
                    command.Parameters.AddWithValue("@prioridad", txtprioridadcons.Text.Trim())

                    command.Parameters.AddWithValue("@sintomas", txtsintomascons.Text.Trim())
                    command.Parameters.AddWithValue("@padecimientos", txtpadecimientoscons.Text.Trim())
                    command.Parameters.AddWithValue("@alergias", txtalergiascons.Text.Trim())
                    command.Parameters.AddWithValue("@signos", txtsignoscons.Text.Trim())
                    command.Parameters.AddWithValue("@presion", txtpresioncons.Text.Trim())
                    command.Parameters.AddWithValue("@temperatura", txttempcons.Text.Trim())
                    command.Parameters.AddWithValue("@peso", txtpesocons.Text.Trim())
                    command.Parameters.AddWithValue("@estatura", txtestaturacons.Text.Trim())

                    command.Parameters.AddWithValue("@id", id)
                    Dim fechaIngreso As Date
                    If Date.TryParse(txtingresocons.Text.Trim(), fechaIngreso) Then
                        command.Parameters.AddWithValue("@fecha_ingreso", fechaIngreso)
                    Else
                        MessageBox.Show("Fecha de ingreso inválida. Use el formato correcto (ej. 2025-08-07).", "Error de fecha", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If


                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Consulta actualizada correctamente.", "Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtexpedientecons.Clear()
                        txtprioridadcons.Clear()
                        txtingresocons.Clear()
                        txtsintomascons.Clear()
                        txtpadecimientoscons.Clear()
                        txtalergiascons.Clear()
                        txtsignoscons.Clear()
                        txtpresioncons.Clear()
                        txttempcons.Clear()
                        txtpesocons.Clear()
                        txtestaturacons.Clear()


                        lblidconsulta.Text = ""
                        cargaconsulta()







                    Else
                        MessageBox.Show("No se pudo actualizar la consulta. Inténtelo de nuevo.", "Error de Actualización", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al actualizar la consulta: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Por favor, seleccione una consulta válida.", "Selección Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub






    Private Sub btneliminarcons_Click(sender As Object, e As EventArgs) Handles btneliminarcons.Click
        Dim id_consulta As Integer

        If Integer.TryParse(lblidconsulta.Text, id_consulta) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim deleteQuery As String = "DELETE FROM consulta WHERE id = @id"
                Using command As New MySqlCommand(deleteQuery, conn)
                    command.Parameters.AddWithValue("@id", id_consulta)
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Consulta eliminada exitosamente.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        cargaconsulta() ' Recargar las consultas después de eliminar
                    Else
                        MessageBox.Show("No se pudo eliminar la consulta. Inténtelo de nuevo.", "Error de Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al eliminar la consulta: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Por favor, seleccione una consulta para eliminar.", "Selección Invalida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub






    Private Sub dgvconsultas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvconsultas.CellContentClick
        Dim row As DataGridViewRow = dgvconsultas.Rows(e.RowIndex)

        txtexpedientecons.Text = If(row.Cells("Número de expediente").Value IsNot Nothing, row.Cells("Número de expediente").Value.ToString(), "")
        txtsintomascons.Text = If(row.Cells("Síntomas").Value IsNot Nothing, row.Cells("Síntomas").Value.ToString(), "")
        txtpadecimientoscons.Text = If(row.Cells("Padecimientos").Value IsNot Nothing, row.Cells("Padecimientos").Value.ToString(), "")
        txtalergiascons.Text = If(row.Cells("Alergias").Value IsNot Nothing, row.Cells("Alergias").Value.ToString(), "")
        txtsignoscons.Text = If(row.Cells("Signos").Value IsNot Nothing, row.Cells("Signos").Value.ToString(), "")
        txtpresioncons.Text = If(row.Cells("Presión").Value IsNot Nothing, row.Cells("Presión").Value.ToString(), "")
        txttempcons.Text = If(row.Cells("Temperatura").Value IsNot Nothing, row.Cells("Temperatura").Value.ToString(), "")
        txtpesocons.Text = If(row.Cells("Peso").Value IsNot Nothing, row.Cells("Peso").Value.ToString(), "")
        txtestaturacons.Text = If(row.Cells("Estatura").Value IsNot Nothing, row.Cells("Estatura").Value.ToString(), "")
        lblidconsulta.Text = If(row.Cells("ID_CONSULTA").Value IsNot Nothing, row.Cells("ID_CONSULTA").Value.ToString(), "")

        ' Consulta directa para prioridad y fecha_ingreso
        Dim idConsulta As Integer
        If Integer.TryParse(lblidconsulta.Text, idConsulta) Then
            Try
                Dim conn = conexion1.Abrir()
                Dim cmd As New MySqlCommand("SELECT prioridad, fecha_ingreso FROM consulta WHERE id = @id", conn)
                cmd.Parameters.AddWithValue("@id", idConsulta)
                Dim reader = cmd.ExecuteReader()
                If reader.Read() Then
                    txtprioridadcons.Text = reader("prioridad").ToString()
                    txtingresocons.Text = reader("fecha_ingreso").ToString()
                End If
                reader.Close()
                conn.Close()
            Catch ex As Exception
                MessageBox.Show("Error al obtener prioridad y fecha: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End If

    End Sub

    Private Sub btnguardarcons_Click(sender As Object, e As EventArgs) Handles btnguardarcons.Click
        ' Validación de campos obligatorios
        If String.IsNullOrWhiteSpace(txtexpedientecons.Text) OrElse
   String.IsNullOrWhiteSpace(txtprioridadcons.Text) OrElse
   String.IsNullOrWhiteSpace(txtingresocons.Text) OrElse
   String.IsNullOrWhiteSpace(txtsintomascons.Text) OrElse
   String.IsNullOrWhiteSpace(txtpadecimientoscons.Text) OrElse
   String.IsNullOrWhiteSpace(txtalergiascons.Text) OrElse
   String.IsNullOrWhiteSpace(txtsignoscons.Text) OrElse
   String.IsNullOrWhiteSpace(txtpresioncons.Text) OrElse
   String.IsNullOrWhiteSpace(txttempcons.Text) OrElse
   String.IsNullOrWhiteSpace(txtpesocons.Text) OrElse
   String.IsNullOrWhiteSpace(txtestaturacons.Text) Then




            MessageBox.Show("Por favor, complete todos los campos.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim conn = conexion1.Abrir()
            Dim insertQuery As String = "INSERT INTO consulta (numero_expediente, prioridad, fecha_ingreso, sintomas, padecimientos, alergias, signos, presion, temperatura, peso, estatura) VALUES (@numero_expediente, @prioridad, @fecha_ingreso, @sintomas, @padecimientos, @alergias, @signos, @presion, @temperatura, @peso, @estatura)"
            Using command As New MySqlCommand(insertQuery, conn)
                command.Parameters.AddWithValue("@numero_expediente", txtexpedientecons.Text.Trim())
                command.Parameters.AddWithValue("@prioridad", txtprioridadcons.Text.Trim())
                command.Parameters.Add("@fecha_ingreso", MySqlDbType.Date).Value = txtingresocons.Text.Trim()
                command.Parameters.AddWithValue("@sintomas", txtsintomascons.Text.Trim())
                command.Parameters.AddWithValue("@padecimientos", txtpadecimientoscons.Text.Trim())
                command.Parameters.AddWithValue("@alergias", txtalergiascons.Text.Trim())
                command.Parameters.AddWithValue("@signos", txtsignoscons.Text.Trim())
                command.Parameters.AddWithValue("@presion", txtpresioncons.Text.Trim())
                command.Parameters.AddWithValue("@temperatura", txttempcons.Text.Trim())
                command.Parameters.AddWithValue("@peso", txtpesocons.Text.Trim())
                command.Parameters.AddWithValue("@estatura", txtestaturacons.Text.Trim())

                Dim rowsInserted As Integer = command.ExecuteNonQuery()
                If rowsInserted > 0 Then
                    MessageBox.Show("Consulta registrada correctamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    cargaconsulta()
                    ' Limpiar campos
                    txtexpedientecons.Clear()
                    txtprioridadcons.Clear()
                    txtingresocons.Clear()
                    txtsintomascons.Clear()
                    txtpadecimientoscons.Clear()
                    txtalergiascons.Clear()
                    txtsignoscons.Clear()
                    txtpresioncons.Clear()
                    txttempcons.Clear()
                    txtpesocons.Clear()
                    txtestaturacons.Clear()
                    lblidconsulta.Text = ""
                Else
                    MessageBox.Show("No se pudo registrar la consulta.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al registrar la consulta: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


End Class