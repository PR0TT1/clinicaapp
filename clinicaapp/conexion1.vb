Imports MySql.Data.MySqlClient

Public Class conexion1
    Private conexion1 As MySqlConnection

    Public Sub New()
        Dim cadena As String = "server=localhost;user=root;password=sekiryuutei;database=based_clinicas;"
        conexion1 = New MySqlConnection(cadena)
    End Sub
    Public Function Abrir() As MySqlConnection
        If conexion1.State = ConnectionState.Closed Then
            conexion1.Open()
            MessageBox.Show("Conectando...")


        End If
        Return conexion1
    End Function

    Public Sub Cerrar()
        If conexion1.State = ConnectionState.Open Then
            conexion1.Close()

        End If
    End Sub
End Class
