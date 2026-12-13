Public Class BudgetService
    Private ReadOnly _repository As BudgetRepository
    Private ReadOnly _categories As CategoryRepository

    Public Sub New()
        Me.New(New BudgetRepository(), New CategoryRepository())
    End Sub

    Public Sub New(repository As BudgetRepository, categories As CategoryRepository)
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        If categories Is Nothing Then Throw New ArgumentNullException(NameOf(categories))
        _repository = repository
        _categories = categories
    End Sub

    Public Function GetAll() As List(Of Models.Budget)
        Return _repository.GetAll()
    End Function

    Public Function GetById(budgetId As Integer) As Models.Budget
        Return _repository.GetById(budgetId)
    End Function

    Public Function Insert(budget As Models.Budget) As Integer
        Validate(budget)
        Return _repository.Insert(budget)
    End Function

    Public Function Update(budget As Models.Budget) As Boolean
        If budget Is Nothing Then Throw New ArgumentNullException(NameOf(budget))
        If budget.BudgetID <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(budget.BudgetID), "Budget ID must be positive.")
        Validate(budget)
        Return _repository.Update(budget)
    End Function

    Public Function Delete(budgetId As Integer) As Boolean
        If budgetId <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(budgetId), "Budget ID must be positive.")
        Return _repository.Delete(budgetId)
    End Function

    Private Sub Validate(budget As Models.Budget)
        If budget Is Nothing Then Throw New ArgumentNullException(NameOf(budget))
        If budget.LimitAmount <= 0D Then Throw New ArgumentOutOfRangeException(NameOf(budget.LimitAmount), "Batas anggaran harus lebih besar dari nol.")
        If Decimal.Round(budget.LimitAmount, 2) <> budget.LimitAmount Then Throw New ArgumentException("Batas anggaran maksimal memiliki dua angka desimal.", NameOf(budget.LimitAmount))
        If budget.LimitAmount > 9999999999999999.99D Then Throw New ArgumentOutOfRangeException(NameOf(budget.LimitAmount), "Batas anggaran melebihi batas maksimum database.")
        If budget.Month < 1 OrElse budget.Month > 12 Then Throw New ArgumentOutOfRangeException(NameOf(budget.Month), "Bulan anggaran harus antara 1 dan 12.")
        If budget.Year < 1 OrElse budget.Year > 9999 Then Throw New ArgumentOutOfRangeException(NameOf(budget.Year), "Tahun anggaran harus antara 1 dan 9999.")
        If budget.CategoryID <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(budget.CategoryID), "Pilih kategori pengeluaran yang valid.")

        Dim category = _categories.GetById(budget.CategoryID)
        If category Is Nothing Then Throw New ArgumentException("Kategori yang dipilih sudah tidak tersedia.", NameOf(budget.CategoryID))
        If Not String.Equals(category.CategoryType, "Expense", StringComparison.OrdinalIgnoreCase) Then
            Throw New ArgumentException("Anggaran hanya dapat diberikan kepada kategori Pengeluaran.", NameOf(budget.CategoryID))
        End If

        Dim duplicate = _repository.GetAll().Any(Function(existing) existing.BudgetID <> budget.BudgetID AndAlso
            existing.CategoryID = budget.CategoryID AndAlso existing.Month = budget.Month AndAlso existing.Year = budget.Year)
        If duplicate Then Throw New ArgumentException("Anggaran untuk kategori dan periode tersebut sudah tersedia.", NameOf(budget.CategoryID))
    End Sub
End Class
