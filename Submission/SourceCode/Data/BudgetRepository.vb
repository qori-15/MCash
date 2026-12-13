Imports Microsoft.Data.SqlClient
Imports Mcash.Models

Public Class BudgetRepository
    Public Function GetAll() As List(Of Models.Budget)
        Const sql As String = "SELECT BudgetID, CategoryID, [Month], [Year], LimitAmount, CreatedAt FROM dbo.Budgets ORDER BY [Year] DESC, [Month] DESC, CategoryID;"
        Dim results As New List(Of Models.Budget)()

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection), reader = command.ExecuteReader()
            While reader.Read()
                results.Add(MapBudget(reader))
            End While
        End Using

        Return results
    End Function

    Public Function GetById(budgetId As Integer) As Models.Budget
        Const sql As String = "SELECT BudgetID, CategoryID, [Month], [Year], LimitAmount, CreatedAt FROM dbo.Budgets WHERE BudgetID = @BudgetID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            command.Parameters.Add("@BudgetID", SqlDbType.Int).Value = budgetId
            Using reader = command.ExecuteReader()
                If reader.Read() Then Return MapBudget(reader)
            End Using
        End Using

        Return Nothing
    End Function

    Public Function Insert(budget As Models.Budget) As Integer
        Const sql As String = "INSERT INTO dbo.Budgets (CategoryID, [Month], [Year], LimitAmount) VALUES (@CategoryID, @Month, @Year, @LimitAmount); SELECT CONVERT(int, SCOPE_IDENTITY());"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            AddBudgetParameters(command, budget)
            Return CInt(command.ExecuteScalar())
        End Using
    End Function

    Public Function Update(budget As Models.Budget) As Boolean
        Const sql As String = "UPDATE dbo.Budgets SET CategoryID = @CategoryID, [Month] = @Month, [Year] = @Year, LimitAmount = @LimitAmount WHERE BudgetID = @BudgetID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            AddBudgetParameters(command, budget)
            command.Parameters.Add("@BudgetID", SqlDbType.Int).Value = budget.BudgetID
            Return command.ExecuteNonQuery() = 1
        End Using
    End Function

    Public Function Delete(budgetId As Integer) As Boolean
        Const sql As String = "DELETE FROM dbo.Budgets WHERE BudgetID = @BudgetID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            command.Parameters.Add("@BudgetID", SqlDbType.Int).Value = budgetId
            Return command.ExecuteNonQuery() = 1
        End Using
    End Function

    Private Shared Sub AddBudgetParameters(command As SqlCommand, budget As Models.Budget)
        command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = budget.CategoryID
        command.Parameters.Add("@Month", SqlDbType.Int).Value = budget.Month
        command.Parameters.Add("@Year", SqlDbType.Int).Value = budget.Year
        Dim amountParameter = command.Parameters.Add("@LimitAmount", SqlDbType.Decimal)
        amountParameter.Precision = 18
        amountParameter.Scale = 2
        amountParameter.Value = budget.LimitAmount
    End Sub

    Private Shared Function MapBudget(reader As SqlDataReader) As Models.Budget
        Return New Models.Budget With {
            .BudgetID = reader.GetInt32(0),
            .CategoryID = reader.GetInt32(1),
            .Month = reader.GetInt32(2),
            .Year = reader.GetInt32(3),
            .LimitAmount = reader.GetDecimal(4),
            .CreatedAt = reader.GetDateTime(5)
        }
    End Function
End Class
