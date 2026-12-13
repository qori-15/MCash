Public Class TransactionService
    Private ReadOnly _repository As TransactionRepository
    Private ReadOnly _categories As CategoryRepository

    Public Sub New()
        Me.New(New TransactionRepository(), New CategoryRepository())
    End Sub

    Public Sub New(repository As TransactionRepository, categories As CategoryRepository)
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        If categories Is Nothing Then Throw New ArgumentNullException(NameOf(categories))
        _repository = repository
        _categories = categories
    End Sub

    Public Function GetAll() As List(Of Models.Transaction)
        Return _repository.GetAll()
    End Function

    Public Function GetById(transactionId As Integer) As Models.Transaction
        Return _repository.GetById(transactionId)
    End Function

    Public Function Insert(transaction As Models.Transaction) As Integer
        Validate(transaction)
        Return _repository.Insert(transaction)
    End Function

    Public Function Update(transaction As Models.Transaction) As Boolean
        If transaction Is Nothing Then Throw New ArgumentNullException(NameOf(transaction))
        If transaction.TransactionID <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(transaction.TransactionID), "Transaction ID must be positive.")
        Validate(transaction)
        Return _repository.Update(transaction)
    End Function

    Public Function Delete(transactionId As Integer) As Boolean
        If transactionId <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(transactionId), "Transaction ID must be positive.")
        Return _repository.Delete(transactionId)
    End Function

    Private Sub Validate(transaction As Models.Transaction)
        If transaction Is Nothing Then Throw New ArgumentNullException(NameOf(transaction))
        If transaction.Amount <= 0D Then Throw New ArgumentOutOfRangeException(NameOf(transaction.Amount), "Jumlah transaksi harus lebih besar dari nol.")
        If Decimal.Round(transaction.Amount, 2) <> transaction.Amount Then Throw New ArgumentException("Jumlah transaksi maksimal memiliki dua angka desimal.", NameOf(transaction.Amount))
        If transaction.Amount > 9999999999999999.99D Then Throw New ArgumentOutOfRangeException(NameOf(transaction.Amount), "Jumlah transaksi melebihi batas maksimum database.")
        If transaction.TransactionDate = DateTime.MinValue Then Throw New ArgumentException("Tanggal transaksi wajib diisi.", NameOf(transaction.TransactionDate))
        If transaction.CategoryID <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(transaction.CategoryID), "Pilih kategori transaksi yang valid.")

        Dim category = _categories.GetById(transaction.CategoryID)
        If category Is Nothing Then Throw New ArgumentException("Kategori transaksi yang dipilih sudah tidak tersedia.", NameOf(transaction.CategoryID))
        If transaction.Description IsNot Nothing AndAlso transaction.Description.Length > 500 Then
            Throw New ArgumentException("Deskripsi transaksi maksimal 500 karakter.", NameOf(transaction.Description))
        End If
    End Sub
End Class
