Imports Microsoft.Data.SqlClient

Public NotInheritable Class DatabaseStatusService
    Public Function CheckConnection(ByRef databaseName As String, ByRef failureMessage As String) As Boolean
        databaseName = String.Empty
        failureMessage = String.Empty
        Try
            Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand("SELECT DB_NAME();", connection)
                databaseName = Convert.ToString(command.ExecuteScalar(), Globalization.CultureInfo.InvariantCulture)
            End Using
            Return Not String.IsNullOrWhiteSpace(databaseName)
        Catch ex As Exception
            failureMessage = "Periksa instalasi SQL Server LocalDB dan pastikan database McashDB dapat dijangkau."
            Return False
        End Try
    End Function
End Class
