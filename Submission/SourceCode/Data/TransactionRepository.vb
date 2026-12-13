Imports Microsoft.Data.SqlClient
Imports Mcash.Models

Public Class TransactionRepository
    Public Function GetAll() As List(Of Models.Transaction)
        Const sql As String = "SELECT TransactionID, CategoryID, Amount, Description, TransactionDate, CreatedAt FROM dbo.Transactions ORDER BY TransactionDate DESC, TransactionID DESC;"
        Dim results As New List(Of Models.Transaction)()

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection), reader = command.ExecuteReader()
            While reader.Read()
                results.Add(MapTransaction(reader))
            End While
        End Using

        Return results
    End Function

    Public Function GetById(transactionId As Integer) As Models.Transaction
        Const sql As String = "SELECT TransactionID, CategoryID, Amount, Description, TransactionDate, CreatedAt FROM dbo.Transactions WHERE TransactionID = @TransactionID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            command.Parameters.Add("@TransactionID", SqlDbType.Int).Value = transactionId
            Using reader = command.ExecuteReader()
                If reader.Read() Then Return MapTransaction(reader)
            End Using
        End Using

        Return Nothing
    End Function

    Public Function Insert(transaction As Models.Transaction) As Integer
        Const sql As String = "INSERT INTO dbo.Transactions (CategoryID, Amount, Description, TransactionDate) VALUES (@CategoryID, @Amount, @Description, @TransactionDate); SELECT CONVERT(int, SCOPE_IDENTITY());"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            AddTransactionParameters(command, transaction)
            Return CInt(command.ExecuteScalar())
        End Using
    End Function

    Public Function Update(transaction As Models.Transaction) As Boolean
        Const sql As String = "UPDATE dbo.Transactions SET CategoryID = @CategoryID, Amount = @Amount, Description = @Description, TransactionDate = @TransactionDate WHERE TransactionID = @TransactionID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            AddTransactionParameters(command, transaction)
            command.Parameters.Add("@TransactionID", SqlDbType.Int).Value = transaction.TransactionID
            Return command.ExecuteNonQuery() = 1
        End Using
    End Function

    Public Function Delete(transactionId As Integer) As Boolean
        Const sql As String = "DELETE FROM dbo.Transactions WHERE TransactionID = @TransactionID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            command.Parameters.Add("@TransactionID", SqlDbType.Int).Value = transactionId
            Return command.ExecuteNonQuery() = 1
        End Using
    End Function

    Private Shared Sub AddTransactionParameters(command As SqlCommand, transaction As Models.Transaction)
        command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = transaction.CategoryID
        Dim amountParameter = command.Parameters.Add("@Amount", SqlDbType.Decimal)
        amountParameter.Precision = 18
        amountParameter.Scale = 2
        amountParameter.Value = transaction.Amount
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = If(transaction.Description Is Nothing, CType(DBNull.Value, Object), transaction.Description)
        command.Parameters.Add("@TransactionDate", SqlDbType.Date).Value = transaction.TransactionDate.Date
    End Sub

    Private Shared Function MapTransaction(reader As SqlDataReader) As Models.Transaction
        Return New Models.Transaction With {
            .TransactionID = reader.GetInt32(0),
            .CategoryID = reader.GetInt32(1),
            .Amount = reader.GetDecimal(2),
            .Description = If(reader.IsDBNull(3), Nothing, reader.GetString(3)),
            .TransactionDate = reader.GetDateTime(4),
            .CreatedAt = reader.GetDateTime(5)
        }
    End Function
End Class
