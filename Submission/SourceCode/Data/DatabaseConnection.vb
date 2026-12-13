Imports Microsoft.Data.SqlClient

Public NotInheritable Class DatabaseConnection
    Private Const ConnectionString As String =
        "Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=McashDB;Integrated Security=True;Connect Timeout=15;Encrypt=True;TrustServerCertificate=True;"

    Private Sub New()
    End Sub

    Public Shared Function CreateOpenConnection() As SqlConnection
        Dim connection As New SqlConnection(ConnectionString)

        Try
            connection.Open()
            Return connection
        Catch ex As SqlException
            connection.Dispose()
            Throw New InvalidOperationException(
                "Tidak dapat terhubung ke database McashDB. Pastikan SQL Server LocalDB terpasang dan jalankan Database/McashDB.sql bila database belum disiapkan.", ex)
        Catch
            connection.Dispose()
            Throw
        End Try
    End Function
End Class
