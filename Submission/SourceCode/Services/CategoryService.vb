Public Class CategoryService
    Private ReadOnly _repository As CategoryRepository

    Public Sub New()
        Me.New(New CategoryRepository())
    End Sub

    Public Sub New(repository As CategoryRepository)
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        _repository = repository
    End Sub

    Public Function GetAll() As List(Of Models.Category)
        Return _repository.GetAll()
    End Function

    Public Function GetById(categoryId As Integer) As Models.Category
        Return _repository.GetById(categoryId)
    End Function

    Public Function Insert(category As Models.Category) As Integer
        Validate(category)
        Return _repository.Insert(category)
    End Function

    Public Function Update(category As Models.Category) As Boolean
        If category Is Nothing Then Throw New ArgumentNullException(NameOf(category))
        If category.CategoryID <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(category.CategoryID), "Category ID must be positive.")
        Validate(category)
        Return _repository.Update(category)
    End Function

    Public Function Delete(categoryId As Integer) As Boolean
        If categoryId <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(categoryId), "Category ID must be positive.")
        Return _repository.Delete(categoryId)
    End Function

    Private Shared Sub Validate(category As Models.Category)
        If category Is Nothing Then Throw New ArgumentNullException(NameOf(category))
        If String.IsNullOrWhiteSpace(category.CategoryName) Then Throw New ArgumentException("Nama kategori wajib diisi.", NameOf(category.CategoryName))
        If category.CategoryName.Trim().Length > 100 Then Throw New ArgumentException("Nama kategori maksimal 100 karakter.", NameOf(category.CategoryName))
        If String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase) Then
            category.CategoryType = "Income"
        ElseIf String.Equals(category.CategoryType, "Expense", StringComparison.OrdinalIgnoreCase) Then
            category.CategoryType = "Expense"
        Else
            Throw New ArgumentException("Jenis kategori harus Pemasukan atau Pengeluaran.", NameOf(category.CategoryType))
        End If
        category.CategoryName = category.CategoryName.Trim()
    End Sub
End Class
