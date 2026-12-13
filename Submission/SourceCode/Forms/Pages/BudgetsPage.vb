Imports System.Globalization
Imports Microsoft.Data.SqlClient
Imports Mcash.Models

Namespace Forms.Pages
    Public NotInheritable Class BudgetsPage
        Inherits UserControl
        Implements IWorkspacePage, IRefreshablePage

        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly TextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedColor As Color = Color.FromArgb(100, 116, 139)
        Private ReadOnly _budgetService As BudgetService
        Private ReadOnly _categoryService As CategoryService
        Private ReadOnly _transactionService As TransactionService
        Private ReadOnly _budgets As New List(Of Budget)()
        Private ReadOnly _categories As New List(Of Category)()
        Private ReadOnly _transactions As New List(Of Mcash.Models.Transaction)()
        Private ReadOnly _grid As DataGridView
        Private ReadOnly _monthFilter As ComboBox
        Private ReadOnly _yearFilter As ComboBox
        Private ReadOnly _emptyState As Label
        Private ReadOnly _limitValue As Label
        Private ReadOnly _spentValue As Label
        Private ReadOnly _remainingValue As Label

        Public Sub New()
            Me.New(New BudgetService(), New CategoryService(), New TransactionService())
        End Sub

        Public Sub New(budgetService As BudgetService, categoryService As CategoryService, transactionService As TransactionService)
            If budgetService Is Nothing Then Throw New ArgumentNullException(NameOf(budgetService))
            If categoryService Is Nothing Then Throw New ArgumentNullException(NameOf(categoryService))
            If transactionService Is Nothing Then Throw New ArgumentNullException(NameOf(transactionService))
            _budgetService = budgetService
            _categoryService = categoryService
            _transactionService = transactionService
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            DoubleBuffered = True

            Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(0, 0, 0, 2), .Margin = Padding.Empty, .BackColor = CanvasColor}
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 92))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim summary As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1, .Margin = New Padding(0, 0, 0, 10), .BackColor = CanvasColor}
            For i = 0 To 2
                summary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333F))
            Next
            summary.Controls.Add(CreateSummaryCard("Total Batas Anggaran", Color.FromArgb(79, 70, 229), _limitValue), 0, 0)
            summary.Controls.Add(CreateSummaryCard("Realisasi Pengeluaran", Color.FromArgb(245, 158, 11), _spentValue), 1, 0)
            summary.Controls.Add(CreateSummaryCard("Sisa Anggaran", Color.FromArgb(16, 185, 129), _remainingValue), 2, 0)

            Dim toolbar As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = True, .AutoScroll = False, .FlowDirection = FlowDirection.LeftToRight, .Padding = Padding.Empty, .Margin = Padding.Empty, .BackColor = CanvasColor}
            _monthFilter = New ComboBox With {.Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 8, 4), .AccessibleName = "Filter bulan anggaran"}
            _monthFilter.Items.Add("Semua bulan")
            _monthFilter.Items.AddRange({"Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "November", "Desember"})
            _monthFilter.SelectedIndex = 0
            _yearFilter = New ComboBox With {.Width = 110, .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 8, 4), .AccessibleName = "Filter tahun anggaran"}
            Dim addButton = CreateButton("+ Tambah Anggaran", Color.FromArgb(16, 185, 129), Color.White, 170)
            Dim resetButton = CreateButton("Reset Filter", Color.FromArgb(226, 232, 240), TextColor, 110)
            toolbar.Controls.AddRange({_monthFilter, _yearFilter, addButton, resetButton})

            Dim card As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(10), .Margin = Padding.Empty}
            _grid = BuildGrid()
            _emptyState = New Label With {.Dock = DockStyle.Fill, .Text = "Belum ada anggaran untuk ditampilkan.", .Font = New Font("Segoe UI", 10.0F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleCenter, .Visible = False}
            card.Controls.Add(_grid)
            card.Controls.Add(_emptyState)
            _emptyState.BringToFront()
            layout.Controls.Add(summary, 0, 0)
            layout.Controls.Add(toolbar, 0, 1)
            layout.Controls.Add(card, 0, 2)
            Controls.Add(layout)

            AddHandler _monthFilter.SelectedIndexChanged, AddressOf FilterChanged
            AddHandler _yearFilter.SelectedIndexChanged, AddressOf FilterChanged
            AddHandler addButton.Click, AddressOf AddBudgetClicked
            AddHandler resetButton.Click, AddressOf ResetFilters
            AddHandler _grid.CellContentClick, AddressOf GridCellClick
            AddHandler _grid.CellFormatting, AddressOf GridCellFormatting
            RefreshData()
        End Sub

        Public ReadOnly Property PageTitle As String Implements IWorkspacePage.PageTitle
            Get
                Return "Anggaran"
            End Get
        End Property

        Public ReadOnly Property PageDescription As String Implements IWorkspacePage.PageDescription
            Get
                Return "Rencanakan batas pengeluaran per kategori."
            End Get
        End Property

        Public Sub RefreshData() Implements IRefreshablePage.RefreshData
            Try
                _budgets.Clear()
                _budgets.AddRange(_budgetService.GetAll())
                _categories.Clear()
                _categories.AddRange(_categoryService.GetAll())
                _transactions.Clear()
                _transactions.AddRange(_transactionService.GetAll())
                PopulateYears()
                ApplyFilters()
            Catch ex As Exception
                ShowError("Data anggaran tidak dapat dimuat. Pastikan database McashDB tersedia. " & ex.Message)
                _grid.DataSource = Nothing
                _emptyState.Text = "Data anggaran belum dapat dimuat. Periksa koneksi database lalu pilih menu ini kembali."
                _emptyState.Visible = True
                _emptyState.BringToFront()
            End Try
        End Sub

        Private Sub PopulateYears()
            Dim selectedYear = TryCast(_yearFilter.SelectedItem, YearFilterItem)
            Dim keepYear = If(selectedYear Is Nothing, 0, selectedYear.Year)
            RemoveHandler _yearFilter.SelectedIndexChanged, AddressOf FilterChanged
            _yearFilter.Items.Clear()
            _yearFilter.Items.Add("Semua tahun")
            For Each budgetYear In _budgets.Select(Function(item) item.Year).Distinct().OrderByDescending(Function(value) value)
                _yearFilter.Items.Add(New YearFilterItem(budgetYear))
            Next
            _yearFilter.SelectedIndex = 0
            If keepYear > 0 Then
                For i = 1 To _yearFilter.Items.Count - 1
                    If DirectCast(_yearFilter.Items(i), YearFilterItem).Year = keepYear Then _yearFilter.SelectedIndex = i
                Next
            End If
            AddHandler _yearFilter.SelectedIndexChanged, AddressOf FilterChanged
        End Sub

        Private Sub ApplyFilters()
            Dim month = _monthFilter.SelectedIndex
            Dim yearItem = TryCast(_yearFilter.SelectedItem, YearFilterItem)
            Dim selected = _budgets.Where(Function(item) (month <= 0 OrElse item.Month = month) AndAlso (yearItem Is Nothing OrElse item.Year = yearItem.Year)).ToList()
            Dim rows = selected.Select(Function(item)
                                           Dim category = _categories.FirstOrDefault(Function(value) value.CategoryID = item.CategoryID)
                                           Dim spent = _transactions.Where(Function(t) t.CategoryID = item.CategoryID AndAlso t.TransactionDate.Year = item.Year AndAlso t.TransactionDate.Month = item.Month AndAlso IsExpense(t.CategoryID)).Sum(Function(t) t.Amount)
                                           Return New BudgetGridItem(item, If(category Is Nothing, "(Kategori tidak tersedia)", category.CategoryName), spent)
                                       End Function).ToList()
            Dim totalLimit = rows.Sum(Function(item) item.Budget.LimitAmount)
            Dim totalSpent = rows.Sum(Function(item) item.Spent)
            _limitValue.Text = FormatRupiah(totalLimit)
            _spentValue.Text = FormatRupiah(totalSpent)
            _remainingValue.Text = FormatRupiah(totalLimit - totalSpent)
            _remainingValue.ForeColor = If(totalSpent > totalLimit, Color.FromArgb(185, 28, 28), TextColor)
            _grid.DataSource = rows
            _emptyState.Text = If(_budgets.Count = 0, "Belum ada anggaran. Tambahkan anggaran pertama untuk kategori pengeluaran.", "Tidak ada anggaran yang sesuai dengan filter.")
            _emptyState.Visible = rows.Count = 0
            If _emptyState.Visible Then _emptyState.BringToFront()
        End Sub

        Private Function IsExpense(categoryId As Integer) As Boolean
            Dim category = _categories.FirstOrDefault(Function(item) item.CategoryID = categoryId)
            Return category IsNot Nothing AndAlso String.Equals(category.CategoryType, "Expense", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Sub FilterChanged(sender As Object, e As EventArgs)
            ApplyFilters()
        End Sub

        Private Sub ResetFilters(sender As Object, e As EventArgs)
            _monthFilter.SelectedIndex = 0
            _yearFilter.SelectedIndex = 0
            ApplyFilters()
        End Sub

        Private Sub AddBudgetClicked(sender As Object, e As EventArgs)
            Using dialog As New BudgetDialog(_categories)
                If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                SaveBudget(dialog.GetBudget(), Nothing)
            End Using
        End Sub

        Private Sub EditBudget(budget As Budget)
            Using dialog As New BudgetDialog(_categories, budget)
                If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                SaveBudget(dialog.GetBudget(), budget)
            End Using
        End Sub

        Private Sub SaveBudget(updated As Budget, original As Budget)
            Try
                If original Is Nothing Then
                    _budgetService.Insert(updated)
                Else
                    If Not _budgetService.Update(updated) Then Throw New InvalidOperationException("Anggaran sudah tidak tersedia. Muat ulang daftar, lalu coba lagi.")
                End If
                RefreshData()
                MessageBox.Show(FindForm(), If(original Is Nothing, "Anggaran berhasil ditambahkan.", "Anggaran berhasil diperbarui."), "Mcash - Anggaran", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As ArgumentException
                ShowError(ex.Message)
            Catch ex As SqlException When ex.Number = 2601 OrElse ex.Number = 2627
                ShowError("Anggaran untuk kategori dan periode tersebut sudah tersedia.")
            Catch ex As SqlException When ex.Number = 547 OrElse ex.Number = 51001
                ShowError("Anggaran memerlukan kategori pengeluaran yang masih tersedia.")
            Catch ex As Exception
                ShowError("Anggaran tidak dapat disimpan. " & ex.Message)
            End Try
        End Sub

        Private Sub DeleteBudget(budget As Budget)
            If MessageBox.Show(FindForm(), "Hapus anggaran untuk kategori '" & CategoryName(budget.CategoryID) & "' pada " & New Date(budget.Year, budget.Month, 1).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("id-ID")) & "?", "Konfirmasi Hapus Anggaran", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            Try
                If Not _budgetService.Delete(budget.BudgetID) Then Throw New InvalidOperationException("Anggaran sudah tidak tersedia. Muat ulang daftar, lalu coba lagi.")
                RefreshData()
            Catch ex As Exception
                ShowError("Anggaran tidak dapat dihapus. " & ex.Message)
            End Try
        End Sub

        Private Function CategoryName(categoryId As Integer) As String
            Dim category = _categories.FirstOrDefault(Function(item) item.CategoryID = categoryId)
            Return If(category Is Nothing, "kategori tidak tersedia", category.CategoryName)
        End Function

        Private Sub GridCellClick(sender As Object, e As DataGridViewCellEventArgs)
            If e.RowIndex < 0 Then Return
            Dim row = TryCast(_grid.Rows(e.RowIndex).DataBoundItem, BudgetGridItem)
            If row Is Nothing Then Return
            Select Case _grid.Columns(e.ColumnIndex).Name
                Case "EditAction" : EditBudget(row.Budget)
                Case "DeleteAction" : DeleteBudget(row.Budget)
            End Select
        End Sub

        Private Sub GridCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
            If e.RowIndex < 0 Then Return
            Select Case _grid.Columns(e.ColumnIndex).Name
                Case "LimitAmount", "Spent", "Remaining"
                    If e.Value IsNot Nothing Then
                        e.Value = FormatRupiah(CDec(e.Value))
                        e.FormattingApplied = True
                    End If
                Case "Period"
                    Dim row = TryCast(_grid.Rows(e.RowIndex).DataBoundItem, BudgetGridItem)
                    If row IsNot Nothing Then
                        e.Value = New Date(row.Budget.Year, row.Budget.Month, 1).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("id-ID"))
                        e.FormattingApplied = True
                    End If
                Case "Status"
                    Dim row = TryCast(_grid.Rows(e.RowIndex).DataBoundItem, BudgetGridItem)
                    If row IsNot Nothing Then
                        Dim ratio = If(row.Budget.LimitAmount = 0D, 0D, row.Spent / row.Budget.LimitAmount)
                        e.Value = If(ratio > 1D, "Terlampaui", If(ratio >= 0.8D, "Mendekati batas", "Aman"))
                        e.CellStyle.ForeColor = If(ratio > 1D, Color.FromArgb(185, 28, 28), If(ratio >= 0.8D, Color.FromArgb(180, 83, 9), Color.FromArgb(5, 150, 105)))
                        e.FormattingApplied = True
                    End If
                Case "UsagePercent"
                    Dim row = TryCast(_grid.Rows(e.RowIndex).DataBoundItem, BudgetGridItem)
                    If row IsNot Nothing Then
                        e.Value = row.UsagePercent.ToString("0.0", CultureInfo.GetCultureInfo("id-ID")) & "%"
                        e.FormattingApplied = True
                    End If
            End Select
        End Sub

        Private Function BuildGrid() As DataGridView
            Dim grid As New DataGridView With {.Dock = DockStyle.Fill, .AutoGenerateColumns = False, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .AllowUserToResizeRows = False, .ReadOnly = True, .MultiSelect = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .RowHeadersVisible = False, .BorderStyle = BorderStyle.None, .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, .GridColor = Color.FromArgb(226, 232, 240), .BackgroundColor = Color.White, .EnableHeadersVisualStyles = False, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .ScrollBars = ScrollBars.Both, .RowTemplate = New DataGridViewRow With {.Height = 39}, .Font = New Font("Segoe UI", 9.0F), .ColumnHeadersHeight = 40, .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, .AccessibleName = "Daftar anggaran"}
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105)
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            grid.DefaultCellStyle.BackColor = Color.White
            grid.DefaultCellStyle.ForeColor = TextColor
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 253, 245)
            grid.DefaultCellStyle.SelectionForeColor = TextColor
            grid.DefaultCellStyle.Padding = New Padding(5, 0, 5, 0)
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "CategoryName", .HeaderText = "Kategori Pengeluaran", .DataPropertyName = "CategoryName", .FillWeight = 125, .MinimumWidth = 130, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Period", .HeaderText = "Periode", .FillWeight = 82, .MinimumWidth = 105, .SortMode = DataGridViewColumnSortMode.NotSortable})
            For Each col In {("LimitAmount", "Batas", 100), ("Spent", "Realisasi", 100), ("Remaining", "Sisa", 100)}
                grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = col.Item1, .HeaderText = col.Item2, .DataPropertyName = col.Item1, .FillWeight = col.Item3, .MinimumWidth = 120, .SortMode = DataGridViewColumnSortMode.NotSortable})
            Next
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Status", .HeaderText = "Status", .FillWeight = 105, .MinimumWidth = 125, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "UsagePercent", .HeaderText = "Penggunaan", .FillWeight = 78, .MinimumWidth = 95, .SortMode = DataGridViewColumnSortMode.NotSortable})
            For Each action In {("EditAction", "Ubah", Color.FromArgb(79, 70, 229), 68), ("DeleteAction", "Hapus", Color.FromArgb(185, 28, 28), 72)}
                Dim column As New DataGridViewButtonColumn With {.Name = action.Item1, .HeaderText = action.Item2, .Text = action.Item2, .UseColumnTextForButtonValue = True, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None, .Width = action.Item4, .MinimumWidth = action.Item4, .FlatStyle = FlatStyle.Flat, .SortMode = DataGridViewColumnSortMode.NotSortable}
                column.DefaultCellStyle.ForeColor = action.Item3
                grid.Columns.Add(column)
            Next
            Return grid
        End Function

        Private Shared Function CreateSummaryCard(title As String, accent As Color, ByRef valueLabel As Label) As Control
            Dim card As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(15, 9, 10, 7), .Margin = New Padding(0, 0, 12, 0)}
            Dim titleLabel As New Label With {.Text = title, .Dock = DockStyle.Top, .Height = 22, .Font = New Font("Segoe UI", 8.25F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleLeft}
            valueLabel = New Label With {.Text = "Rp0,00", .Dock = DockStyle.Fill, .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold), .ForeColor = TextColor, .AutoEllipsis = True, .TextAlign = ContentAlignment.MiddleLeft}
            card.Controls.Add(valueLabel)
            card.Controls.Add(titleLabel)
            card.Controls.Add(New Panel With {.Dock = DockStyle.Left, .Width = 3, .BackColor = accent})
            Return card
        End Function

        Private Shared Function CreateButton(text As String, back As Color, fore As Color, width As Integer) As Button
            Dim button As New Button With {.Text = text, .Width = width, .Height = 34, .Margin = New Padding(0, 4, 8, 4), .FlatStyle = FlatStyle.Flat, .BackColor = back, .ForeColor = fore, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Cursor = Cursors.Hand}
            button.FlatAppearance.BorderSize = 0
            Return button
        End Function

        Private Shared Function FormatRupiah(amount As Decimal) As String
            Return "Rp" & amount.ToString("#,##0.00;(#,##0.00)", CultureInfo.GetCultureInfo("id-ID"))
        End Function

        Private Sub ShowError(message As String)
            MessageBox.Show(FindForm(), message, "Mcash - Anggaran", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        Private NotInheritable Class YearFilterItem
            Public Sub New(year As Integer)
                Me.Year = year
            End Sub
            Public ReadOnly Property Year As Integer
            Public Overrides Function ToString() As String
                Return Year.ToString(CultureInfo.InvariantCulture)
            End Function
        End Class
    End Class

    Friend NotInheritable Class BudgetGridItem
        Public Sub New(budget As Budget, categoryName As String, spent As Decimal)
            Me.Budget = budget
            Me.CategoryName = categoryName
            Me.LimitAmount = budget.LimitAmount
            Me.Spent = spent
            Me.Remaining = budget.LimitAmount - spent
            Me.UsagePercent = If(budget.LimitAmount = 0D, 0D, spent / budget.LimitAmount * 100D)
        End Sub
        Public ReadOnly Property Budget As Budget
        Public ReadOnly Property CategoryName As String
        Public ReadOnly Property LimitAmount As Decimal
        Public ReadOnly Property Spent As Decimal
        Public ReadOnly Property Remaining As Decimal
        Public ReadOnly Property UsagePercent As Decimal
    End Class
End Namespace
