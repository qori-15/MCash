Imports System.Globalization
Imports Mcash.Models

Namespace Forms
    Friend NotInheritable Class TransactionDialog
        Inherits Form

        Private ReadOnly _categories As List(Of Category)
        Private ReadOnly _original As Mcash.Models.Transaction
        Private ReadOnly _typeBox As ComboBox
        Private ReadOnly _categoryBox As ComboBox
        Private ReadOnly _amountBox As TextBox
        Private ReadOnly _datePicker As DateTimePicker
        Private ReadOnly _descriptionBox As TextBox

        Public Sub New(categories As IEnumerable(Of Category), Optional transaction As Mcash.Models.Transaction = Nothing)
            If categories Is Nothing Then Throw New ArgumentNullException(NameOf(categories))
            _categories = categories.ToList()
            _original = transaction
            Text = If(transaction Is Nothing, "Tambah Transaksi", "Ubah Transaksi")
            StartPosition = FormStartPosition.CenterParent
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ShowInTaskbar = False
            ClientSize = New Size(500, 485)
            MinimumSize = New Size(500, 485)
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = Color.White
            Font = New Font("Segoe UI", 9.0F)

            Dim heading As New Label With {.Text = If(transaction Is Nothing, "Transaksi Baru", "Ubah Transaksi"), .Location = New Point(26, 20), .Size = New Size(440, 32), .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(30, 41, 59)}
            Dim subtitle As New Label With {.Text = "Lengkapi informasi transaksi di bawah ini.", .Location = New Point(28, 52), .Size = New Size(440, 23), .ForeColor = Color.FromArgb(100, 116, 139)}

            _typeBox = CreateCombo(94)
            _typeBox.Items.AddRange({"Pemasukan", "Pengeluaran"})
            _categoryBox = CreateCombo(158)
            _amountBox = New TextBox With {.Location = New Point(28, 222), .Size = New Size(444, 32), .Font = Font, .MaxLength = 40, .PlaceholderText = "Contoh: 150000 atau 150000,50"}
            _datePicker = New DateTimePicker With {.Location = New Point(28, 286), .Size = New Size(444, 32), .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMMM yyyy", .Value = Date.Today, .Font = Font}
            _descriptionBox = New TextBox With {.Location = New Point(28, 350), .Size = New Size(444, 60), .Font = Font, .MaxLength = 500, .Multiline = True, .ScrollBars = ScrollBars.Vertical, .PlaceholderText = "Contoh: Catatan opsional"}

            AddField("Jenis Transaksi", 76, _typeBox)
            AddField("Kategori", 140, _categoryBox)
            AddField("Jumlah (Rupiah)", 204, _amountBox)
            AddField("Tanggal Transaksi", 268, _datePicker)
            AddField("Deskripsi (opsional)", 332, _descriptionBox)

            Dim cancelButton As New Button With {.Text = "Batal", .Location = New Point(258, 430), .Size = New Size(100, 36), .DialogResult = DialogResult.Cancel, .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(241, 245, 249), .ForeColor = Color.FromArgb(51, 65, 85)}
            Dim saveButton As New Button With {.Text = "Simpan", .Location = New Point(372, 430), .Size = New Size(100, 36), .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(16, 185, 129), .ForeColor = Color.White, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)}
            cancelButton.FlatAppearance.BorderSize = 0
            saveButton.FlatAppearance.BorderSize = 0
            Controls.AddRange({heading, subtitle, _typeBox, _categoryBox, _amountBox, _datePicker, _descriptionBox, cancelButton, saveButton})
            AcceptButton = saveButton
            CancelButton = cancelButton
            AddHandler _typeBox.SelectedIndexChanged, AddressOf TypeChanged
            AddHandler saveButton.Click, AddressOf SaveClicked

            If transaction Is Nothing Then
                _typeBox.SelectedIndex = 0
            Else
                Dim existingCategory = _categories.FirstOrDefault(Function(item) item.CategoryID = transaction.CategoryID)
                _typeBox.SelectedIndex = If(existingCategory IsNot Nothing AndAlso String.Equals(existingCategory.CategoryType, "Expense", StringComparison.OrdinalIgnoreCase), 1, 0)
                _amountBox.Text = transaction.Amount.ToString("0.00", CultureInfo.GetCultureInfo("id-ID"))
                _datePicker.Value = transaction.TransactionDate.Date
                _descriptionBox.Text = If(transaction.Description, String.Empty)
                PopulateCategories(transaction.CategoryID)
            End If
        End Sub

        Public Function GetTransaction() As Mcash.Models.Transaction
            Dim selected = TryCast(_categoryBox.SelectedItem, TransactionCategoryItem)
            Dim amount As Decimal
            If selected Is Nothing Then Throw New ArgumentException("Pilih kategori transaksi.")
            If Not TryParseAmount(_amountBox.Text, amount) OrElse amount <= 0D Then Throw New ArgumentException("Jumlah harus berupa angka yang lebih besar dari nol.")
            If amount > 9999999999999999.99D Then Throw New ArgumentException("Jumlah melebihi batas maksimum yang didukung.")
            If Decimal.Round(amount, 2) <> amount Then Throw New ArgumentException("Jumlah maksimal memiliki dua angka desimal.")
            If _datePicker.Value = DateTime.MinValue Then Throw New ArgumentException("Tanggal transaksi tidak valid.")
            Return New Mcash.Models.Transaction With {
                .TransactionID = If(_original Is Nothing, 0, _original.TransactionID),
                .CategoryID = selected.Category.CategoryID,
                .Amount = amount,
                .TransactionDate = _datePicker.Value.Date,
                .Description = _descriptionBox.Text.Trim()
            }
        End Function

        Private Shared Function CreateCombo(top As Integer) As ComboBox
            Return New ComboBox With {.Location = New Point(28, top), .Size = New Size(444, 32), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F)}
        End Function

        Private Sub AddField(caption As String, top As Integer, control As Control)
            Controls.Add(New Label With {.Text = caption, .Location = New Point(28, top - 20), .Size = New Size(444, 18), .ForeColor = Color.FromArgb(71, 85, 105), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)})
            Controls.Add(control)
        End Sub

        Private Sub TypeChanged(sender As Object, e As EventArgs)
            PopulateCategories(If(_original Is Nothing, 0, _original.CategoryID))
        End Sub

        Private Sub PopulateCategories(preferredId As Integer)
            Dim desiredType = If(_typeBox.SelectedIndex = 0, "Income", "Expense")
            _categoryBox.Items.Clear()
            For Each category In _categories.Where(Function(item) String.Equals(item.CategoryType, desiredType, StringComparison.OrdinalIgnoreCase)).OrderBy(Function(item) item.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                _categoryBox.Items.Add(New TransactionCategoryItem(category))
            Next
            _categoryBox.SelectedIndex = 0
            For index = 0 To _categoryBox.Items.Count - 1
                If DirectCast(_categoryBox.Items(index), TransactionCategoryItem).Category.CategoryID = preferredId Then _categoryBox.SelectedIndex = index
            Next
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
                GetTransaction()
                DialogResult = DialogResult.OK
                Close()
            Catch ex As ArgumentException
                MessageBox.Show(Me, ex.Message, "Periksa Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                _amountBox.Focus()
            End Try
        End Sub

        Private NotInheritable Class TransactionCategoryItem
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
