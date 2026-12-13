Imports System.Globalization
Imports Microsoft.Data.SqlClient
Imports Mcash.Models

Namespace Forms.Pages
    Public NotInheritable Class TransactionsPage
        Inherits UserControl
        Implements IWorkspacePage, IRefreshablePage

        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly MainTextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedTextColor As Color = Color.FromArgb(100, 116, 139)
        Private ReadOnly _service As TransactionService
        Private ReadOnly _categoryService As CategoryService
        Private ReadOnly _allTransactions As New List(Of Mcash.Models.Transaction)()
        Private ReadOnly _categories As New List(Of Category)()
        Private ReadOnly _grid As DataGridView
        Private ReadOnly _searchBox As TextBox
        Private ReadOnly _typeFilter As ComboBox
        Private ReadOnly _categoryFilter As ComboBox
        Private ReadOnly _startDate As DateTimePicker
        Private ReadOnly _endDate As DateTimePicker
        Private ReadOnly _emptyState As Label
        Private ReadOnly _incomeValue As Label
        Private ReadOnly _expenseValue As Label
        Private ReadOnly _balanceValue As Label

        Public Sub New()
            Me.New(New TransactionService(), New CategoryService())
        End Sub

        Public Sub New(service As TransactionService, categoryService As CategoryService)
            If service Is Nothing Then Throw New ArgumentNullException(NameOf(service))
            If categoryService Is Nothing Then Throw New ArgumentNullException(NameOf(categoryService))
            _service = service
            _categoryService = categoryService
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            DoubleBuffered = True

            Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(0, 0, 0, 2), .Margin = Padding.Empty, .BackColor = CanvasColor}
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 106))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 88))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim summary As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1, .Margin = New Padding(0, 0, 0, 10), .BackColor = CanvasColor}
            For index = 0 To 2
                summary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333F))
            Next
            summary.Controls.Add(CreateSummaryCard("Total Pemasukan", Color.FromArgb(16, 185, 129), _incomeValue), 0, 0)
            summary.Controls.Add(CreateSummaryCard("Total Pengeluaran", Color.FromArgb(245, 158, 11), _expenseValue), 1, 0)
            summary.Controls.Add(CreateSummaryCard("Selisih", Color.FromArgb(99, 102, 241), _balanceValue), 2, 0)

            Dim toolbar As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Padding = New Padding(0, 0, 0, 4), .Margin = Padding.Empty, .BackColor = CanvasColor}
            toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            toolbar.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            toolbar.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            Dim filterRow As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .WrapContents = True, .AutoScroll = False, .FlowDirection = FlowDirection.LeftToRight, .Padding = New Padding(0, 0, 0, 2), .Margin = Padding.Empty, .BackColor = CanvasColor}
            Dim actionRow As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False, .FlowDirection = FlowDirection.RightToLeft, .Padding = Padding.Empty, .Margin = Padding.Empty, .BackColor = CanvasColor}
            _searchBox = New TextBox With {.Width = 210, .Height = 30, .PlaceholderText = "Cari deskripsi...", .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 8, 4), .AccessibleName = "Cari deskripsi transaksi"}
            _typeFilter = New ComboBox With {.Width = 145, .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 8, 4), .AccessibleName = "Filter jenis transaksi"}
            _typeFilter.Items.AddRange({"Semua jenis", "Pemasukan", "Pengeluaran"})
            _typeFilter.SelectedIndex = 0
            _categoryFilter = New ComboBox With {.Width = 175, .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 8, 4), .AccessibleName = "Filter kategori"}
            _startDate = CreateFilterDate("Tanggal mulai")
            _endDate = CreateFilterDate("Tanggal akhir")
            Dim resetButton = CreateButton("Reset Filter", Color.FromArgb(226, 232, 240), MainTextColor, 105)
            Dim addButton = CreateButton("+ Tambah Transaksi", Color.FromArgb(16, 185, 129), Color.White, 166)
            filterRow.Controls.AddRange({_searchBox, _typeFilter, _categoryFilter, _startDate, _endDate})
            actionRow.Controls.AddRange({addButton, resetButton})
            toolbar.Controls.Add(filterRow, 0, 0)
            toolbar.Controls.Add(actionRow, 0, 1)

            Dim tableCard As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(10), .Margin = Padding.Empty}
            _grid = BuildGrid()
            _emptyState = New Label With {.Dock = DockStyle.Fill, .Text = "Belum ada transaksi untuk ditampilkan.", .Font = New Font("Segoe UI", 10.0F), .ForeColor = MutedTextColor, .TextAlign = ContentAlignment.MiddleCenter, .Visible = False}
            tableCard.Controls.Add(_grid)
            tableCard.Controls.Add(_emptyState)
            _emptyState.BringToFront()

            layout.Controls.Add(summary, 0, 0)
            layout.Controls.Add(toolbar, 0, 1)
            layout.Controls.Add(tableCard, 0, 2)
            Controls.Add(layout)

            Dim resizeToolbar As Action = Sub()
                                             Dim availableWidth = Math.Max(1, layout.ClientSize.Width - layout.Padding.Horizontal)
                                             Dim filtersHeight = filterRow.GetPreferredSize(New Size(availableWidth, 0)).Height
                                             Dim toolbarHeight = Math.Max(40, filtersHeight + 4) + 42
                                             layout.RowStyles(1).Height = toolbarHeight
                                             toolbar.Height = toolbarHeight
                                         End Sub
            AddHandler layout.SizeChanged, Sub(sender, e) resizeToolbar()
            resizeToolbar()

            AddHandler _searchBox.TextChanged, AddressOf FilterChanged
            AddHandler _typeFilter.SelectedIndexChanged, AddressOf TypeFilterChanged
            AddHandler _categoryFilter.SelectedIndexChanged, AddressOf FilterChanged
            AddHandler _startDate.ValueChanged, AddressOf FilterChanged
            AddHandler _endDate.ValueChanged, AddressOf FilterChanged
            AddHandler _startDate.MouseUp, AddressOf FilterChanged
            AddHandler _endDate.MouseUp, AddressOf FilterChanged
            AddHandler _startDate.KeyUp, AddressOf FilterChanged
            AddHandler _endDate.KeyUp, AddressOf FilterChanged
            AddHandler resetButton.Click, AddressOf ResetFilters
            AddHandler addButton.Click, AddressOf AddTransactionClicked
            AddHandler _grid.CellContentClick, AddressOf GridCellContentClick
            AddHandler _grid.CellFormatting, AddressOf GridCellFormatting
            ReloadData(displayError:=True)
        End Sub

        Public ReadOnly Property PageTitle As String Implements IWorkspacePage.PageTitle
            Get
                Return "Transaksi"
            End Get
        End Property
        Public ReadOnly Property PageDescription As String Implements IWorkspacePage.PageDescription
            Get
                Return "Catat dan tinjau pemasukan serta pengeluaran."
            End Get
        End Property

        Public Sub RefreshData() Implements IRefreshablePage.RefreshData
            ReloadData(displayError:=True)
        End Sub

        Private Shared Function CreateFilterDate(accessibleName As String) As DateTimePicker
            Return New DateTimePicker With {.Width = 142, .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .ShowCheckBox = True, .Checked = False, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 8, 4), .AccessibleName = accessibleName}
        End Function

        Private Shared Function CreateButton(caption As String, backColor As Color, foreColor As Color, width As Integer) As Button
            Dim button As New Button With {.Text = caption, .Width = width, .Height = 34, .Margin = New Padding(0, 2, 8, 2), .FlatStyle = FlatStyle.Flat, .BackColor = backColor, .ForeColor = foreColor, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Cursor = Cursors.Hand}
            button.FlatAppearance.BorderSize = 0
            Return button
        End Function

        Private Shared Function CreateSummaryCard(title As String, accent As Color, ByRef valueLabel As Label) As Control
            Dim card As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(15, 9, 10, 7), .Margin = New Padding(0, 0, 12, 0)}
            Dim accentBar As New Panel With {.Dock = DockStyle.Left, .Width = 3, .BackColor = accent, .Margin = New Padding(0, 4, 12, 4)}
            Dim titleLabel As New Label With {.Text = title, .Dock = DockStyle.Top, .Height = 23, .Font = New Font("Segoe UI", 8.25F), .ForeColor = MutedTextColor, .TextAlign = ContentAlignment.MiddleLeft}
            valueLabel = New Label With {.Text = "Rp0", .Dock = DockStyle.Fill, .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold), .ForeColor = MainTextColor, .AutoEllipsis = True, .TextAlign = ContentAlignment.MiddleLeft}
            card.Controls.Add(valueLabel)
            card.Controls.Add(titleLabel)
            card.Controls.Add(accentBar)
            Return card
        End Function

        Private Shared Function BuildGrid() As DataGridView
            Dim grid As New DataGridView With {.Dock = DockStyle.Fill, .AutoGenerateColumns = False, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .AllowUserToResizeRows = False, .ReadOnly = True, .MultiSelect = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .RowHeadersVisible = False, .BorderStyle = BorderStyle.None, .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, .GridColor = Color.FromArgb(226, 232, 240), .BackgroundColor = Color.White, .EnableHeadersVisualStyles = False, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .ScrollBars = ScrollBars.Both, .RowTemplate = New DataGridViewRow With {.Height = 39}, .Font = New Font("Segoe UI", 9.0F), .ColumnHeadersHeight = 40, .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, .AccessibleName = "Daftar transaksi"}
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105)
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252)
            grid.DefaultCellStyle.BackColor = Color.White
            grid.DefaultCellStyle.ForeColor = MainTextColor
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 253, 245)
            grid.DefaultCellStyle.SelectionForeColor = MainTextColor
            grid.DefaultCellStyle.Padding = New Padding(5, 0, 5, 0)
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "RowNumber", .HeaderText = "No.", .Width = 48, .MinimumWidth = 42, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "TransactionDate", .HeaderText = "Tanggal", .DataPropertyName = "TransactionDate", .FillWeight = 76, .MinimumWidth = 92, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Description", .HeaderText = "Deskripsi", .DataPropertyName = "Description", .FillWeight = 135, .MinimumWidth = 115, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "CategoryName", .HeaderText = "Kategori", .DataPropertyName = "CategoryName", .FillWeight = 100, .MinimumWidth = 105, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "TypeLabel", .HeaderText = "Jenis", .DataPropertyName = "TypeLabel", .FillWeight = 76, .MinimumWidth = 90, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Amount", .HeaderText = "Jumlah", .DataPropertyName = "Amount", .FillWeight = 105, .MinimumWidth = 115, .SortMode = DataGridViewColumnSortMode.NotSortable})
            grid.Columns("TransactionDate").DefaultCellStyle.Format = "dd MMM yyyy"
            grid.Columns("TransactionDate").DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("id-ID")
            grid.Columns("Amount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            For Each pair In {("EditAction", "Ubah", Color.FromArgb(79, 70, 229), 68), ("DeleteAction", "Hapus", Color.FromArgb(185, 28, 28), 72)}
                Dim column As New DataGridViewButtonColumn With {.Name = pair.Item1, .HeaderText = pair.Item2, .Text = pair.Item2, .UseColumnTextForButtonValue = True, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None, .Width = pair.Item4, .MinimumWidth = pair.Item4, .FlatStyle = FlatStyle.Flat, .SortMode = DataGridViewColumnSortMode.NotSortable}
                column.DefaultCellStyle.ForeColor = pair.Item3
                grid.Columns.Add(column)
            Next
            Return grid
        End Function

        Private Sub ReloadData(displayError As Boolean)
            Try
                _allTransactions.Clear()
                _allTransactions.AddRange(_service.GetAll())
                _categories.Clear()
                _categories.AddRange(_categoryService.GetAll())
            Catch ex As Exception
                If displayError Then ShowError("Data transaksi tidak dapat dimuat." & Environment.NewLine & ex.Message)
            End Try
            Dim previousIndex = _categoryFilter.SelectedIndex
            RemoveHandler _categoryFilter.SelectedIndexChanged, AddressOf FilterChanged
            _categoryFilter.Items.Clear()
            _categoryFilter.Items.Add("Semua kategori")
            For Each category In _categories.OrderBy(Function(item) item.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                _categoryFilter.Items.Add(New CategoryFilterItem(category))
            Next
            _categoryFilter.SelectedIndex = Math.Min(Math.Max(previousIndex, 0), _categoryFilter.Items.Count - 1)
            AddHandler _categoryFilter.SelectedIndexChanged, AddressOf FilterChanged
            ApplyFilters()
        End Sub

        Private Sub TypeFilterChanged(sender As Object, e As EventArgs)
            Dim prior = TryCast(_categoryFilter.SelectedItem, CategoryFilterItem)
            RemoveHandler _categoryFilter.SelectedIndexChanged, AddressOf FilterChanged
            _categoryFilter.Items.Clear()
            _categoryFilter.Items.Add("Semua kategori")
            Dim selectedType As String = Me.SelectedType()
            For Each category In _categories.OrderBy(Function(item) item.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                If selectedType Is Nothing OrElse String.Equals(category.CategoryType, selectedType, StringComparison.OrdinalIgnoreCase) Then _categoryFilter.Items.Add(New CategoryFilterItem(category))
            Next
            _categoryFilter.SelectedIndex = 0
            If prior IsNot Nothing Then
                For i = 1 To _categoryFilter.Items.Count - 1
                    Dim candidate = DirectCast(_categoryFilter.Items(i), CategoryFilterItem)
                    If candidate.Category.CategoryID = prior.Category.CategoryID Then _categoryFilter.SelectedIndex = i
                Next
            End If
            AddHandler _categoryFilter.SelectedIndexChanged, AddressOf FilterChanged
            ApplyFilters()
        End Sub

        Private Function SelectedType() As String
            Select Case _typeFilter.SelectedIndex
                Case 1 : Return "Income"
                Case 2 : Return "Expense"
                Case Else : Return Nothing
            End Select
        End Function

        Private Sub FilterChanged(sender As Object, e As EventArgs)
            If _startDate.Checked AndAlso _endDate.Checked AndAlso _startDate.Value.Date > _endDate.Value.Date Then
                _endDate.Value = _startDate.Value.Date
            End If
            ApplyFilters()
        End Sub

        Private Sub ApplyFilters()
            Dim startValue As Date? = If(_startDate.Checked, _startDate.Value.Date, CType(Nothing, Date?))
            Dim endValue As Date? = If(_endDate.Checked, _endDate.Value.Date, CType(Nothing, Date?))
            Dim search = _searchBox.Text.Trim()
            Dim kind = SelectedType()
            Dim selectedCategory = TryCast(_categoryFilter.SelectedItem, CategoryFilterItem)
            Dim filtered = _allTransactions.Where(Function(item)
                Dim category = _categories.FirstOrDefault(Function(c) c.CategoryID = item.CategoryID)
                Return (search.Length = 0 OrElse If(item.Description, String.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) AndAlso
                    (kind Is Nothing OrElse (category IsNot Nothing AndAlso String.Equals(category.CategoryType, kind, StringComparison.OrdinalIgnoreCase))) AndAlso
                    (selectedCategory Is Nothing OrElse item.CategoryID = selectedCategory.Category.CategoryID) AndAlso
                    (Not startValue.HasValue OrElse item.TransactionDate.Date >= startValue.Value) AndAlso
                    (Not endValue.HasValue OrElse item.TransactionDate.Date <= endValue.Value)
            End Function).OrderByDescending(Function(item) item.TransactionDate).ThenByDescending(Function(item) item.TransactionID).ToList()

            Dim income = filtered.Where(Function(item) IsType(item, "Income")).Sum(Function(item) item.Amount)
            Dim expense = filtered.Where(Function(item) IsType(item, "Expense")).Sum(Function(item) item.Amount)
            _incomeValue.Text = FormatRupiah(income)
            _expenseValue.Text = FormatRupiah(expense)
            _balanceValue.Text = FormatRupiah(income - expense)
            _balanceValue.ForeColor = If(income - expense < 0D, Color.FromArgb(185, 28, 28), MainTextColor)
            _grid.DataSource = filtered.Select(Function(item) New TransactionGridItem(item, _categories.FirstOrDefault(Function(c) c.CategoryID = item.CategoryID))).ToList()
            _emptyState.Text = If(_allTransactions.Count = 0, "Belum ada transaksi. Tambahkan transaksi pertama.", "Tidak ada transaksi yang sesuai dengan pencarian atau filter.")
            _emptyState.Visible = filtered.Count = 0
            If _emptyState.Visible Then _emptyState.BringToFront()
        End Sub

        Private Function IsType(item As Mcash.Models.Transaction, type As String) As Boolean
            Dim category = _categories.FirstOrDefault(Function(c) c.CategoryID = item.CategoryID)
            Return category IsNot Nothing AndAlso String.Equals(category.CategoryType, type, StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function FormatRupiah(amount As Decimal) As String
            Return "Rp" & amount.ToString("#,##0.00", CultureInfo.GetCultureInfo("id-ID"))
        End Function

        Private Sub ResetFilters(sender As Object, e As EventArgs)
            _searchBox.Clear()
            _typeFilter.SelectedIndex = 0
            _startDate.Checked = False
            _endDate.Checked = False
            _categoryFilter.SelectedIndex = 0
            ApplyFilters()
        End Sub

        Private Sub GridCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
            If e.RowIndex < 0 Then Return
            Dim rowItem = TryCast(_grid.Rows(e.RowIndex).DataBoundItem, TransactionGridItem)
            If _grid.Columns(e.ColumnIndex).Name = "RowNumber" Then
                e.Value = (e.RowIndex + 1).ToString(CultureInfo.InvariantCulture)
                e.FormattingApplied = True
            ElseIf rowItem IsNot Nothing AndAlso _grid.Columns(e.ColumnIndex).Name = "Amount" Then
                e.Value = FormatRupiah(rowItem.Transaction.Amount)
                e.CellStyle.ForeColor = If(IsType(rowItem.Transaction, "Income"), Color.FromArgb(5, 150, 105), Color.FromArgb(217, 119, 6))
                e.FormattingApplied = True
            ElseIf rowItem IsNot Nothing AndAlso _grid.Columns(e.ColumnIndex).Name = "TypeLabel" Then
                e.CellStyle.ForeColor = If(IsType(rowItem.Transaction, "Income"), Color.FromArgb(5, 150, 105), Color.FromArgb(217, 119, 6))
            End If
        End Sub

        Private Sub GridCellContentClick(sender As Object, e As DataGridViewCellEventArgs)
            If e.RowIndex < 0 Then Return
            Dim rowItem = TryCast(_grid.Rows(e.RowIndex).DataBoundItem, TransactionGridItem)
            If rowItem Is Nothing Then Return
            Select Case _grid.Columns(e.ColumnIndex).Name
                Case "EditAction" : EditTransaction(rowItem.Transaction)
                Case "DeleteAction" : DeleteTransaction(rowItem.Transaction)
            End Select
        End Sub

        Private Sub AddTransactionClicked(sender As Object, e As EventArgs)
            Dim availableCategories As List(Of Category)
            Try
                availableCategories = _categoryService.GetAll()
            Catch ex As Exception
                ShowError("Daftar kategori tidak dapat dimuat." & Environment.NewLine & ex.Message)
                Return
            End Try
            Using dialog As New TransactionDialog(availableCategories)
                If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                Try
                    _service.Insert(dialog.GetTransaction())
                    ReloadData(displayError:=False)
                    MessageBox.Show(FindForm(), "Transaksi berhasil ditambahkan.", "Mcash - Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As ArgumentException
                    ShowError(ex.Message)
                Catch ex As Exception
                    ShowError("Transaksi tidak dapat disimpan." & Environment.NewLine & ex.Message)
                End Try
            End Using
        End Sub

        Private Sub EditTransaction(transaction As Mcash.Models.Transaction)
            Dim availableCategories As List(Of Category)
            Try
                availableCategories = _categoryService.GetAll()
            Catch ex As Exception
                ShowError("Daftar kategori tidak dapat dimuat." & Environment.NewLine & ex.Message)
                Return
            End Try
            Using dialog As New TransactionDialog(availableCategories, transaction)
                If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                Try
                    Dim updated = dialog.GetTransaction()
                    updated.TransactionID = transaction.TransactionID
                    If Not _service.Update(updated) Then
                        ShowError("Transaksi sudah tidak tersedia. Muat ulang daftar, lalu coba lagi.")
                        Return
                    End If
                    ReloadData(displayError:=False)
                    MessageBox.Show(FindForm(), "Transaksi berhasil diperbarui.", "Mcash - Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As ArgumentException
                    ShowError(ex.Message)
                Catch ex As Exception
                    ShowError("Perubahan transaksi tidak dapat disimpan." & Environment.NewLine & ex.Message)
                End Try
            End Using
        End Sub

        Private Sub DeleteTransaction(transaction As Mcash.Models.Transaction)
            Dim confirmation = MessageBox.Show(FindForm(), "Hapus transaksi '" & If(transaction.Description, "(tanpa deskripsi)") & "'?", "Konfirmasi Hapus Transaksi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            If confirmation <> DialogResult.Yes Then Return
            Try
                If Not _service.Delete(transaction.TransactionID) Then
                    ShowError("Transaksi sudah tidak tersedia. Muat ulang daftar, lalu coba lagi.")
                    Return
                End If
                ReloadData(displayError:=False)
                MessageBox.Show(FindForm(), "Transaksi berhasil dihapus.", "Mcash - Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ShowError("Transaksi tidak dapat dihapus." & Environment.NewLine & ex.Message)
            End Try
        End Sub

        Private Sub ShowError(message As String)
            MessageBox.Show(FindForm(), message, "Mcash - Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        Private NotInheritable Class CategoryFilterItem
            Public Sub New(category As Category)
                Me.Category = category
            End Sub
            Public ReadOnly Property Category As Category
            Public Overrides Function ToString() As String
                Return Category.CategoryName
            End Function
        End Class

        Private NotInheritable Class TransactionGridItem
            Public Sub New(transaction As Mcash.Models.Transaction, category As Category)
                Me.Transaction = transaction
                CategoryName = If(category Is Nothing, "(Kategori tidak tersedia)", category.CategoryName)
                TypeLabel = If(category Is Nothing, "-", If(String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase), "Pemasukan", "Pengeluaran"))
                Amount = transaction.Amount
                TransactionDate = transaction.TransactionDate
                Description = If(transaction.Description, String.Empty)
            End Sub
            Public ReadOnly Property Transaction As Mcash.Models.Transaction
            Public ReadOnly Property CategoryName As String
            Public ReadOnly Property TypeLabel As String
            Public ReadOnly Property Amount As Decimal
            Public ReadOnly Property TransactionDate As DateTime
            Public ReadOnly Property Description As String
        End Class
    End Class
End Namespace

