Imports System.Drawing.Drawing2D
Imports System.Globalization

Namespace Forms
    Public Class MainForm
        Inherits UserControl

        Private Shared ReadOnly SidebarColor As Color = Color.FromArgb(17, 24, 39)
        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly MainTextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedTextColor As Color = Color.FromArgb(100, 116, 139)

        Private ReadOnly _pageHost As Panel
        Private ReadOnly _pageTitle As Label
        Private ReadOnly _pageDescription As Label
        Private ReadOnly _navigationButtons As New Dictionary(Of String, NavigationButton)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _pages As New Dictionary(Of String, UserControl)(StringComparer.OrdinalIgnoreCase)

        Public Sub New()
            DoubleBuffered = True
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            MinimumSize = New Size(820, 620)

            Dim shell As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 2,
                .RowCount = 1,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .BackColor = CanvasColor
            }
            shell.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 252))
            shell.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            shell.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim sidebar = BuildSidebar()
            Dim workspace As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 2,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .BackColor = CanvasColor
            }
            workspace.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            workspace.RowStyles.Add(New RowStyle(SizeType.Absolute, 112))
            workspace.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim header = BuildHeader()
            _pageTitle = DirectCast(header.Tag, Label)
            _pageDescription = DirectCast(header.Controls("PageDescription"), Label)

            _pageHost = New Panel With {
                .Dock = DockStyle.Fill,
                .BackColor = CanvasColor,
                .Padding = New Padding(28, 8, 28, 28),
                .Margin = Padding.Empty
            }

            workspace.Controls.Add(header, 0, 0)
            workspace.Controls.Add(_pageHost, 0, 1)
            shell.Controls.Add(sidebar, 0, 0)
            shell.Controls.Add(workspace, 1, 0)
            Controls.Add(shell)

            NavigateTo("Dashboard")
        End Sub

        Private Function BuildSidebar() As Control
            Dim sidebar As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 3,
                .BackColor = SidebarColor,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty
            }
            sidebar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            sidebar.RowStyles.Add(New RowStyle(SizeType.Absolute, 142))
            sidebar.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            sidebar.RowStyles.Add(New RowStyle(SizeType.Absolute, 74))

            Dim brand As New Panel With {
                .Dock = DockStyle.Fill,
                .BackColor = SidebarColor,
                .Padding = New Padding(22, 24, 18, 10),
                .Margin = Padding.Empty
            }
            Dim mark As New BrandMark With {
                .Location = New Point(22, 25),
                .Size = New Size(42, 42),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Left
            }
            Dim brandName As New Label With {
                .Text = "Mcash",
                .Font = New Font("Segoe UI", 19.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .AutoSize = True,
                .Location = New Point(76, 26),
                .BackColor = Color.Transparent
            }
            Dim tagline As New Label With {
            .Text = "Kelola Keuangan," & Environment.NewLine & "Raih Tujuanmu.",
                .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(156, 163, 175),
                .AutoSize = False,
                .Location = New Point(22, 82),
                .Size = New Size(210, 42),
                .BackColor = Color.Transparent
            }
            brand.Controls.Add(mark)
            brand.Controls.Add(brandName)
            brand.Controls.Add(tagline)

            Dim navigation As New FlowLayoutPanel With {
                .Dock = DockStyle.Fill,
                .FlowDirection = FlowDirection.TopDown,
                .WrapContents = False,
                .AutoScroll = True,
                .BackColor = SidebarColor,
                .Padding = New Padding(12, 14, 12, 12),
                .Margin = Padding.Empty
            }

            AddNavigationItem(navigation, "Dashboard", "Ringkasan", "grid")
            AddNavigationItem(navigation, "Transactions", "Transaksi", "arrows")
            AddNavigationItem(navigation, "Categories", "Kategori", "tag")
            AddNavigationItem(navigation, "Budgets", "Anggaran", "wallet")
            AddNavigationItem(navigation, "Reports", "Laporan", "chart")
            AddNavigationItem(navigation, "Settings", "Pengaturan", "settings")

            Dim footer As New Panel With {
                .Dock = DockStyle.Fill,
                .BackColor = SidebarColor,
                .Padding = New Padding(22, 15, 18, 0),
                .Margin = Padding.Empty
            }
            Dim footerRule As New Panel With {
                .Dock = DockStyle.Top,
                .Height = 1,
                .BackColor = Color.FromArgb(55, 65, 81)
            }
            Dim footerLabel As New Label With {
                .Text = "KEUANGAN PRIBADI",
                .Dock = DockStyle.Top,
                .Height = 34,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
                .ForeColor = Color.FromArgb(107, 114, 128),
                .Padding = New Padding(0, 4, 0, 0)
            }
            footer.Controls.Add(footerLabel)
            footer.Controls.Add(footerRule)

            sidebar.Controls.Add(brand, 0, 0)
            sidebar.Controls.Add(navigation, 0, 1)
            sidebar.Controls.Add(footer, 0, 2)
            Return sidebar
        End Function

        Private Sub AddNavigationItem(parent As FlowLayoutPanel, key As String, caption As String, iconName As String)
            Dim button As New NavigationButton(caption, iconName) With {
                .Size = New Size(228, 46),
                .Margin = New Padding(0, 0, 0, 4),
                .AccessibleName = caption,
                .AccessibleRole = AccessibleRole.PushButton
            }
            AddHandler button.Click, Sub(sender, args) NavigateTo(key)
            _navigationButtons.Add(key, button)
            parent.Controls.Add(button)
        End Sub

        Private Function BuildHeader() As Panel
            Dim header As New Panel With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.White,
                .Padding = New Padding(30, 18, 32, 16),
                .Margin = Padding.Empty
            }

            Dim headerRule As New Panel With {
                .Dock = DockStyle.Bottom,
                .Height = 1,
                .BackColor = Color.FromArgb(226, 232, 240)
            }
            Dim title As New Label With {
                .Text = "Dashboard",
                .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
                .ForeColor = MainTextColor,
                .AutoSize = True,
                .Location = New Point(30, 20)
            }
            Dim description As New Label With {
                .Name = "PageDescription",
                .Text = String.Empty,
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .AutoSize = True,
                .Location = New Point(32, 59)
            }

            Dim dateLabel As New Label With {
                .Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", CultureInfo.GetCultureInfo("id-ID")),
                .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .AutoSize = True,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .Location = New Point(0, 16),
                .TextAlign = ContentAlignment.MiddleRight
            }
            Dim profileMark As New ProfileMark With {
                .Size = New Size(40, 40),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .Location = New Point(0, 47)
            }
            Dim profileTitle As New Label With {
                .Text = "Ruang lokal",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .ForeColor = MainTextColor,
                .AutoSize = True,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .Location = New Point(0, 47)
            }
            Dim profileSubtitle As New Label With {
                .Text = "Akun pribadi",
                .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .AutoSize = True,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .Location = New Point(0, 66)
            }

            header.Controls.Add(title)
            header.Controls.Add(description)
            header.Controls.Add(dateLabel)
            header.Controls.Add(profileMark)
            header.Controls.Add(profileTitle)
            header.Controls.Add(profileSubtitle)
            header.Controls.Add(headerRule)

            AddHandler header.SizeChanged,
                Sub(sender, args)
                    dateLabel.Left = header.ClientSize.Width - dateLabel.Width - 32
                    profileMark.Left = header.ClientSize.Width - profileMark.Width - 32
                    profileTitle.Left = profileMark.Left - profileTitle.Width - 12
                    profileSubtitle.Left = profileTitle.Left
                End Sub

            header.Tag = title
            Return header
        End Function

        Private Sub NavigateTo(pageKey As String)
            Dim page As UserControl = Nothing
            Dim created As Boolean
            If Not _pages.TryGetValue(pageKey, page) Then
                page = CreatePage(pageKey)
                If page Is Nothing Then Return
                page.Dock = DockStyle.Fill
                _pages.Add(pageKey, page)
                _pageHost.Controls.Add(page)
                created = True
            End If

            For Each pair In _navigationButtons
                pair.Value.SetActive(String.Equals(pair.Key, pageKey, StringComparison.OrdinalIgnoreCase))
            Next

            For Each cachedPage In _pages.Values
                cachedPage.Visible = Object.ReferenceEquals(cachedPage, page)
            Next
            page.BringToFront()
            Dim pageMetadata = TryCast(page, Pages.IWorkspacePage)
            If pageMetadata IsNot Nothing Then
                _pageTitle.Text = pageMetadata.PageTitle
                _pageDescription.Text = pageMetadata.PageDescription
                _pageHost.AccessibleName = pageMetadata.PageTitle & " content"
            End If
            Dim refreshable = TryCast(page, Pages.IRefreshablePage)
            If refreshable IsNot Nothing AndAlso Not created Then refreshable.RefreshData()
        End Sub

        Private Shared Function CreatePage(pageKey As String) As UserControl
            Select Case pageKey
                Case "Dashboard"
                    Return New Pages.DashboardPage()
                Case "Transactions"
                    Return New Pages.TransactionsPage()
                Case "Categories"
                    Return New Pages.CategoriesPage()
                Case "Budgets"
                    Return New Pages.BudgetsPage()
                Case "Reports"
                    Return New Pages.ReportsPage()
                Case "Settings"
                    Return New Pages.SettingsPage()
                Case Else
                    Return Nothing
            End Select
        End Function
    End Class

    Friend Class BrandMark
        Inherits Control

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint, True)
            BackColor = Color.FromArgb(17, 24, 39)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using brush As New SolidBrush(Color.FromArgb(31, 41, 55))
                GraphicsExtensions.FillRoundedRectangle(e.Graphics, brush, New Rectangle(0, 0, Width - 1, Height - 1), 12)
            End Using
            Using brush As New SolidBrush(Color.FromArgb(16, 185, 129)), font As New Font("Segoe UI", 19.0F, FontStyle.Bold)
                Dim format As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString("M", font, brush, New RectangleF(0, 0, Width, Height), format)
            End Using
        End Sub
    End Class

    Friend Class ProfileMark
        Inherits Control

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint, True)
            BackColor = Color.White
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using brush As New SolidBrush(Color.FromArgb(209, 250, 229))
                e.Graphics.FillEllipse(brush, 1, 1, Width - 3, Height - 3)
            End Using
            Using brush As New SolidBrush(Color.FromArgb(5, 150, 105)), font As New Font("Segoe UI", 10.0F, FontStyle.Bold)
                Dim format As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString("L", font, brush, New RectangleF(0, 0, Width, Height), format)
            End Using
        End Sub
    End Class

    Friend Class NavigationButton
        Inherits Control

        Private Shared ReadOnly ActiveColor As Color = Color.FromArgb(31, 41, 55)
        Private Shared ReadOnly HoverColor As Color = Color.FromArgb(24, 34, 51)
        Private Shared ReadOnly Primary As Color = Color.FromArgb(16, 185, 129)
        Private Shared ReadOnly InactiveText As Color = Color.FromArgb(156, 163, 175)
        Private ReadOnly _iconName As String
        Private _isHovered As Boolean
        Private _isActive As Boolean

        Public Sub New(caption As String, iconName As String)
            Text = caption
            _iconName = iconName
            Cursor = Cursors.Hand
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
            TabStop = True
        End Sub

        Public Sub SetActive(value As Boolean)
            If _isActive = value Then Return
            _isActive = value
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            _isHovered = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            _isHovered = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.Clear(If(_isActive, ActiveColor, If(_isHovered OrElse Focused, HoverColor, Color.FromArgb(17, 24, 39))))

            If _isActive Then
                Using brush As New SolidBrush(Primary)
                    GraphicsExtensions.FillRoundedRectangle(e.Graphics, brush, New Rectangle(0, 9, 3, Height - 18), 2)
                End Using
            End If

            Dim iconColor = If(_isActive, Primary, Color.FromArgb(148, 163, 184))
            DrawIcon(e.Graphics, New Rectangle(19, (Height - 20) \ 2, 20, 20), _iconName, iconColor)
            Using font As New Font("Segoe UI", 9.5F, If(_isActive, FontStyle.Bold, FontStyle.Regular)),
                  brush As New SolidBrush(If(_isActive, Color.White, InactiveText))
                e.Graphics.DrawString(Text, font, brush, New PointF(55, (Height - font.Height) / 2.0F))
            End Using

            If Focused Then
                Using pen As New Pen(Color.FromArgb(100, 16, 185, 129), 1.0F)
                    GraphicsExtensions.DrawRoundedRectangle(e.Graphics, pen, New Rectangle(4, 3, Width - 8, Height - 7), 7)
                End Using
            End If
        End Sub

        Private Shared Sub DrawIcon(graphics As Graphics, bounds As Rectangle, iconName As String, color As Color)
            Using pen As New Pen(color, 1.65F)
                pen.StartCap = LineCap.Round
                pen.EndCap = LineCap.Round
                pen.LineJoin = LineJoin.Round
                Dim x = bounds.X
                Dim y = bounds.Y
                Select Case iconName
                    Case "grid"
                        GraphicsExtensions.DrawRoundedRectangle(graphics, pen, New Rectangle(x + 2, y + 2, 7, 7), 1.5F)
                        GraphicsExtensions.DrawRoundedRectangle(graphics, pen, New Rectangle(x + 12, y + 2, 7, 7), 1.5F)
                        GraphicsExtensions.DrawRoundedRectangle(graphics, pen, New Rectangle(x + 2, y + 12, 7, 7), 1.5F)
                        GraphicsExtensions.DrawRoundedRectangle(graphics, pen, New Rectangle(x + 12, y + 12, 7, 7), 1.5F)
                    Case "arrows"
                        graphics.DrawLine(pen, x + 3, y + 6, x + 17, y + 6)
                        graphics.DrawLine(pen, x + 14, y + 3, x + 17, y + 6)
                        graphics.DrawLine(pen, x + 14, y + 9, x + 17, y + 6)
                        graphics.DrawLine(pen, x + 17, y + 14, x + 3, y + 14)
                        graphics.DrawLine(pen, x + 6, y + 11, x + 3, y + 14)
                        graphics.DrawLine(pen, x + 6, y + 17, x + 3, y + 14)
                    Case "tag"
                        Dim points = {New Point(x + 2, y + 7), New Point(x + 9, y + 2), New Point(x + 18, y + 2), New Point(x + 18, y + 11), New Point(x + 11, y + 18), New Point(x + 2, y + 9)}
                        graphics.DrawPolygon(pen, points)
                        graphics.DrawEllipse(pen, x + 12, y + 5, 2, 2)
                    Case "wallet"
                        GraphicsExtensions.DrawRoundedRectangle(graphics, pen, New Rectangle(x + 2, y + 4, 17, 13), 3)
                        graphics.DrawLine(pen, x + 3, y + 8, x + 18, y + 8)
                        GraphicsExtensions.DrawRoundedRectangle(graphics, pen, New Rectangle(x + 13, y + 10, 7, 5), 1.5F)
                    Case "chart"
                        graphics.DrawLine(pen, x + 3, y + 18, x + 3, y + 3)
                        graphics.DrawLine(pen, x + 3, y + 18, x + 19, y + 18)
                        graphics.DrawLine(pen, x + 6, y + 14, x + 10, y + 10)
                        graphics.DrawLine(pen, x + 10, y + 10, x + 13, y + 12)
                        graphics.DrawLine(pen, x + 13, y + 12, x + 18, y + 5)
                    Case "settings"
                        graphics.DrawEllipse(pen, x + 5, y + 5, 10, 10)
                        graphics.DrawEllipse(pen, x + 8, y + 8, 4, 4)
                        graphics.DrawLine(pen, x + 10, y + 1, x + 10, y + 4)
                        graphics.DrawLine(pen, x + 10, y + 16, x + 10, y + 19)
                        graphics.DrawLine(pen, x + 1, y + 10, x + 4, y + 10)
                        graphics.DrawLine(pen, x + 16, y + 10, x + 19, y + 10)
                End Select
            End Using
        End Sub
    End Class
End Namespace

Friend Module GraphicsExtensions
    Public Sub FillRoundedRectangle(graphics As Graphics, brush As Brush, bounds As Rectangle, radius As Single)
        Using path = CreateRoundedRectangle(bounds, radius)
            graphics.FillPath(brush, path)
        End Using
    End Sub

    Public Sub DrawRoundedRectangle(graphics As Graphics, pen As Pen, bounds As Rectangle, radius As Single)
        Using path = CreateRoundedRectangle(bounds, radius)
            graphics.DrawPath(pen, path)
        End Using
    End Sub

    Private Function CreateRoundedRectangle(bounds As Rectangle, radius As Single) As GraphicsPath
        Dim diameter = radius * 2.0F
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90)
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90)
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Module
