Imports Microsoft.Data.SqlClient
Imports Mcash.Models

Public Class CategoryRepository
    Public Function GetAll() As List(Of Models.Category)
        Const sql As String = "SELECT CategoryID, CategoryName, CategoryType, CreatedAt FROM dbo.Categories ORDER BY CategoryName;"
        Dim results As New List(Of Models.Category)()

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection), reader = command.ExecuteReader()
            While reader.Read()
                results.Add(MapCategory(reader))
            End While
        End Using

        Return results
    End Function

    Public Function GetById(categoryId As Integer) As Models.Category
        Const sql As String = "SELECT CategoryID, CategoryName, CategoryType, CreatedAt FROM dbo.Categories WHERE CategoryID = @CategoryID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId
            Using reader = command.ExecuteReader()
                If reader.Read() Then Return MapCategory(reader)
            End Using
        End Using

        Return Nothing
    End Function

    Public Function Insert(category As Models.Category) As Integer
        Const sql As String = "INSERT INTO dbo.Categories (CategoryName, CategoryType) VALUES (@CategoryName, @CategoryType); SELECT CONVERT(int, SCOPE_IDENTITY());"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            AddCategoryParameters(command, category)
            Return CInt(command.ExecuteScalar())
        End Using
    End Function

    Public Function Update(category As Models.Category) As Boolean
        Const sql As String = "UPDATE dbo.Categories SET CategoryName = @CategoryName, CategoryType = @CategoryType WHERE CategoryID = @CategoryID;"

        Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
            AddCategoryParameters(command, category)
            command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = category.CategoryID
            Return command.ExecuteNonQuery() = 1
        End Using
    End Function

    Public Function Delete(categoryId As Integer) As Boolean
        Const sql As String = "DELETE FROM dbo.Categories WHERE CategoryID = @CategoryID;"

        Try
            Using connection = DatabaseConnection.CreateOpenConnection(), command As New SqlCommand(sql, connection)
                command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId
                Return command.ExecuteNonQuery() = 1
            End Using
        Catch ex As SqlException When ex.Number = 547
            Throw New InvalidOperationException("Kategori tidak dapat dihapus karena masih digunakan oleh transaksi atau anggaran.", ex)
        End Try
    End Function

    Private Shared Sub AddCategoryParameters(command As SqlCommand, category As Models.Category)
        command.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = category.CategoryName
        command.Parameters.Add("@CategoryType", SqlDbType.NVarChar, 20).Value = category.CategoryType
    End Sub

    Private Shared Function MapCategory(reader As SqlDataReader) As Models.Category
        Return New Models.Category With {
            .CategoryID = reader.GetInt32(0),
            .CategoryName = reader.GetString(1),
            .CategoryType = reader.GetString(2),
            .CreatedAt = reader.GetDateTime(3)
        }
    End Function
End Class
