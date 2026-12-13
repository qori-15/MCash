Imports System.Globalization
Imports Mcash.Models

Namespace Forms
    Friend NotInheritable Class BudgetDialog
        Inherits Form

        Private ReadOnly _categories As List(Of Category)
        Private ReadOnly _original As Budget
        Private ReadOnly _categoryBox As ComboBox
        Private ReadOnly _amountBox As TextBox
        Private ReadOnly _monthBox As ComboBox
        Private ReadOnly _yearBox As NumericUpDown

        Public Sub New(categories As IEnumerable(Of Category), Optional budget As Budget = Nothing)
            If categories Is Nothing Then Throw New ArgumentNullException(NameOf(categories))
            _categories = categories.Where(Function(item) String.Equals(item.CategoryType, "Expense", StringComparison.OrdinalIgnoreCase)).ToList()
            _original = budget
            Text = If(budget Is Nothing, "Tambah Anggaran", "Ubah Anggaran")
            StartPosition = FormStartPosition.CenterParent
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ShowInTaskbar = False
            ClientSize = New Size(460, 350)
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = Color.White
            Font = New Font("Segoe UI", 9.0F)

            Controls.Add(New Label With {.Text = If(budget Is Nothing, "Anggaran Baru", "Ubah Anggaran"), .Location = New Point(24, 18), .Size = New Size(410, 32), .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(30, 41, 59)})
            Controls.Add(New Label With {.Text = "Tentukan batas pengeluaran untuk satu kategori dan periode.", .Location = New Point(26, 51), .Size = New Size(410, 22), .ForeColor = Color.FromArgb(100, 116, 139)})

            _categoryBox = CreateCombo(96)
            For Each category In _categories.OrderBy(Function(item) item.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                _categoryBox.Items.Add(New BudgetCategoryItem(category))
            Next
            _monthBox = CreateCombo(158)
            _monthBox.Width = 210
            _monthBox.Items.AddRange({"Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "November", "Desember"})
            _yearBox = New NumericUpDown With {.Location = New Point(254, 158), .Size = New Size(180, 32), .Minimum = 1, .Maximum = 9999, .Value = Date.Today.Year, .Font = Font}
            _amountBox = New TextBox With {.Location = New Point(26, 220), .Size = New Size(408, 32), .Font = Font, .MaxLength = 40, .PlaceholderText = "Contoh: 150000 atau 150000,50"}

            AddField("Kategori Pengeluaran", 96, _categoryBox)
            Controls.Add(New Label With {.Text = "Bulan", .Location = New Point(26, 138), .Size = New Size(210, 18), .ForeColor = Color.FromArgb(71, 85, 105), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)})
            Controls.Add(_monthBox)
            Controls.Add(New Label With {.Text = "Tahun", .Location = New Point(254, 138), .Size = New Size(180, 18), .ForeColor = Color.FromArgb(71, 85, 105), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)})
            AddField("Batas Anggaran (Rupiah)", 220, _amountBox)

            Dim cancelButton As New Button With {.Text = "Batal", .Location = New Point(220, 290), .Size = New Size(100, 36), .DialogResult = DialogResult.Cancel, .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(241, 245, 249), .ForeColor = Color.FromArgb(51, 65, 85)}
            Dim saveButton As New Button With {.Text = "Simpan", .Location = New Point(334, 290), .Size = New Size(100, 36), .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(16, 185, 129), .ForeColor = Color.White, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)}
            cancelButton.FlatAppearance.BorderSize = 0
            saveButton.FlatAppearance.BorderSize = 0
            Controls.AddRange({cancelButton, saveButton})
            AcceptButton = saveButton
            CancelButton = cancelButton
            AddHandler saveButton.Click, AddressOf SaveClicked

            If budget Is Nothing Then
                If _categoryBox.Items.Count > 0 Then _categoryBox.SelectedIndex = 0
                _monthBox.SelectedIndex = Date.Today.Month - 1
            Else
                For index = 0 To _categoryBox.Items.Count - 1
                    If DirectCast(_categoryBox.Items(index), BudgetCategoryItem).Category.CategoryID = budget.CategoryID Then _categoryBox.SelectedIndex = index
                Next
                _monthBox.SelectedIndex = budget.Month - 1
                _yearBox.Value = budget.Year
                _amountBox.Text = budget.LimitAmount.ToString("0.00", CultureInfo.GetCultureInfo("id-ID"))
            End If
        End Sub

        Public Function GetBudget() As Budget
            Dim selected = TryCast(_categoryBox.SelectedItem, BudgetCategoryItem)
            Dim limitAmount As Decimal
            If selected Is Nothing Then Throw New ArgumentException("Pilih kategori pengeluaran.")
            If _monthBox.SelectedIndex < 0 Then Throw New ArgumentException("Pilih bulan anggaran.")
            If Not TryParseAmount(_amountBox.Text, limitAmount) OrElse limitAmount <= 0D Then Throw New ArgumentException("Batas anggaran harus berupa angka yang lebih besar dari nol.")
            If limitAmount > 9999999999999999.99D Then Throw New ArgumentException("Batas anggaran melebihi nilai maksimum yang didukung.")
            If Decimal.Round(limitAmount, 2) <> limitAmount Then Throw New ArgumentException("Batas anggaran maksimal memiliki dua angka desimal.")
            Return New Budget With {.BudgetID = If(_original Is Nothing, 0, _original.BudgetID), .CategoryID = selected.Category.CategoryID, .Month = _monthBox.SelectedIndex + 1, .Year = CInt(_yearBox.Value), .LimitAmount = limitAmount}
        End Function

        Private Shared Function CreateCombo(top As Integer) As ComboBox
            Return New ComboBox With {.Location = New Point(26, top), .Size = New Size(408, 32), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F)}
        End Function

        Private Sub AddField(caption As String, top As Integer, control As Control)
            Controls.Add(New Label With {.Text = caption, .Location = New Point(26, top - 20), .Size = New Size(408, 18), .ForeColor = Color.FromArgb(71, 85, 105), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)})
            Controls.Add(control)
        End Sub

        Private Shared Function TryParseAmount(input As String, ByRef amount As Decimal) As Boolean
            Dim cleaned = If(input, String.Empty).Trim().Replace("Rp", String.Empty, StringComparison.OrdinalIgnoreCase).Replace(" ", String.Empty)
            If cleaned.Length = 0 Then Return False
            Dim hasDot = cleaned.Contains("."c)
            Dim hasComma = cleaned.Contains(","c)
            If hasDot AndAlso hasComma Then Return TryParseIndonesianAmount(cleaned, amount)
            If hasComma Then
                Dim parts = cleaned.Split(","c)
                If parts.Length <> 2 OrElse Not IsDigits(parts(0)) OrElse parts(1).Length < 1 OrElse parts(1).Length > 2 OrElse Not IsDigits(parts(1)) Then Return False
                Return Decimal.TryParse(cleaned, NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("id-ID"), amount)
            End If
            If hasDot Then
                Dim parts = cleaned.Split("."c)
                If parts.Length = 2 AndAlso IsDigits(parts(0)) AndAlso parts(1).Length >= 1 AndAlso parts(1).Length <= 2 AndAlso IsDigits(parts(1)) Then
                    Return Decimal.TryParse(cleaned, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, amount)
                End If
                If IsValidThousands(parts) Then Return Decimal.TryParse(cleaned, NumberStyles.AllowThousands, CultureInfo.GetCultureInfo("id-ID"), amount)
                Return False
            End If
            If Not IsDigits(cleaned) Then Return False
            Return Decimal.TryParse(cleaned, NumberStyles.None, CultureInfo.InvariantCulture, amount)
        End Function

        Private Shared Function TryParseIndonesianAmount(value As String, ByRef amount As Decimal) As Boolean
            Dim parts = value.Split(","c)
            If parts.Length <> 2 OrElse parts(1).Length < 1 OrElse parts(1).Length > 2 OrElse Not IsDigits(parts(1)) Then Return False
            If Not IsValidThousands(parts(0).Split("."c)) Then Return False
            Return Decimal.TryParse(value, NumberStyles.Number, CultureInfo.GetCultureInfo("id-ID"), amount)
        End Function

        Private Shared Function IsValidThousands(parts As String()) As Boolean
            If parts.Length = 0 OrElse parts(0).Length < 1 OrElse parts(0).Length > 3 OrElse Not IsDigits(parts(0)) Then Return False
            For index = 1 To parts.Length - 1
                If parts(index).Length <> 3 OrElse Not IsDigits(parts(index)) Then Return False
            Next
            Return True
        End Function

        Private Shared Function IsDigits(value As String) As Boolean
            Return value IsNot Nothing AndAlso value.Length > 0 AndAlso value.All(Function(character) character >= "0"c AndAlso character <= "9"c)
        End Function

        Private Sub SaveClicked(sender As Object, e As EventArgs)
            Try
                GetBudget()
                DialogResult = DialogResult.OK
                Close()
            Catch ex As ArgumentException
                MessageBox.Show(Me, ex.Message, "Periksa Anggaran", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                _amountBox.Focus()
            End Try
        End Sub

        Private NotInheritable Class BudgetCategoryItem
            Public Sub New(category As Category)
                Me.Category = category
            End Sub
            Public ReadOnly Property Category As Category
            Public Overrides Function ToString() As String
                Return Category.CategoryName
            End Function
        End Class
    End Class
End Namespace
