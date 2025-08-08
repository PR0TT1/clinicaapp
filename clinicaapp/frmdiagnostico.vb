Imports MySql.Data.MySqlClient
Public Class frmdiagnostico
    Dim conexion1 As New conexion1()
    Public Property iddelusuario As Integer
    Sub vistadisgnostico()
        Try
            Using conn = conexion1.Abrir()
                Dim query As String = "SELECT * FROM consulta_tratamientos"
                Dim adapter As New MySqlDataAdapter(query, conn)
                adapter.SelectCommand.Parameters.AddWithValue("@id", iddelusuario)

                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvdiagnostico.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar el diagnóstico. " & ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub frmdiagnostico_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        vistadisgnostico()
    End Sub

    Private Sub dgvdiagnostico_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvdiagnostico.CellContentClick

    End Sub
End Class