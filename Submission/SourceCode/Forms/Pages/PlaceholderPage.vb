Imports System.Drawing.Drawing2D

Namespace Forms.Pages
    Public Interface IWorkspacePage
        ReadOnly Property PageTitle As String
        ReadOnly Property PageDescription As String
    End Interface

    Public Interface IRefreshablePage
        Sub RefreshData()
    End Interface

    Public MustInherit Class PlaceholderPage
        Inherits UserControl
        Implements IWorkspacePage

        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly MainTextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedTextColor As Color = Color.FromArgb(100, 116, 139)
        Private ReadOnly _pageTitle As String
        Private ReadOnly _pageDescription As String

        Protected Sub New(pageTitle As String, pageDescription As String, statusText As String, supportingText As String)
            _pageTitle = pageTitle
            _pageDescription = pageDescription
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            DoubleBuffered = True

            Dim content As New Panel With {
                .Dock = DockStyle.Fill,
                .BackColor = CanvasColor,
                .Padding = New Padding(12),
                .Margin = Padding.Empty
            }
            Dim card As New PlaceholderCard With {
                .Size = New Size(700, 240),
                .Padding = Padding.Empty,
                .BackColor = Color.White
            }
            Dim note As New InformationStrip With {
                .Size = New Size(700, 54),
                .BackColor = Color.White
            }

            Dim statusMark As New StatusMark With {.Size = New Size(54, 54), .Location = New Point(32, 34)}
            Dim eyebrow As New Label With {
                .Text = "PRATINJAU MODUL",
                .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
                .ForeColor = Color.FromArgb(5, 150, 105),
                .AutoSize = True,
                .Location = New Point(104, 35)
            }
            Dim heading As New Label With {
                .Text = statusText,
                .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
                .ForeColor = MainTextColor,
                .AutoSize = False,
                .Location = New Point(104, 55),
                .Size = New Size(540, 30),
                .AutoEllipsis = True
            }
            Dim summary As New Label With {
                .Text = supportingText,
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .AutoSize = False,
                .Location = New Point(32, 112),
                .Size = New Size(636, 48)
            }
            Dim divider As New Panel With {
                .Location = New Point(32, 178),
                .Size = New Size(636, 1),
                .BackColor = Color.FromArgb(226, 232, 240)
            }
            Dim badge As New Label With {
                .Text = "KERANGKA UI",
                .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
                .ForeColor = Color.FromArgb(79, 70, 229),
                .BackColor = Color.FromArgb(238, 242, 255),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Location = New Point(32, 194),
                .Size = New Size(116, 27)
            }
            Dim cardNote As New Label With {
                .Text = "Belum ada data atau operasi keuangan pada halaman ini.",
                .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .AutoSize = False,
                .Location = New Point(162, 196),
                .Size = New Size(506, 24),
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoEllipsis = True
            }
            card.Controls.Add(statusMark)
            card.Controls.Add(eyebrow)
            card.Controls.Add(heading)
            card.Controls.Add(summary)
            card.Controls.Add(divider)
            card.Controls.Add(badge)
            card.Controls.Add(cardNote)

            Dim infoMark As New Label With {
                .Text = "i",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .ForeColor = Color.FromArgb(79, 70, 229),
                .BackColor = Color.FromArgb(238, 242, 255),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Location = New Point(18, 14),
                .Size = New Size(26, 26)
            }
            Dim infoText As New Label With {
                .Text = "Kerangka tampilan ini tidak memuat data keuangan.",
                .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .AutoSize = False,
                .Location = New Point(56, 14),
                .Size = New Size(620, 26),
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoEllipsis = True
            }
            note.Controls.Add(infoMark)
            note.Controls.Add(infoText)

            content.Controls.Add(card)
            content.Controls.Add(note)
            Controls.Add(content)
            AddHandler content.SizeChanged, Sub(sender, args) CenterContent(content, card, note)
            CenterContent(content, card, note)
        End Sub

        Public ReadOnly Property PageTitle As String Implements IWorkspacePage.PageTitle
            Get
                Return _pageTitle
            End Get
        End Property

        Public ReadOnly Property PageDescription As String Implements IWorkspacePage.PageDescription
            Get
                Return _pageDescription
            End Get
        End Property

        Private Shared Sub CenterContent(container As Panel, card As Control, note As Control)
            Dim cardWidth = Math.Max(0, Math.Min(720, container.ClientSize.Width - 32))
            card.Width = cardWidth
            note.Width = cardWidth
            Dim groupHeight = card.Height + 14 + note.Height
            Dim left = Math.Max(0, (container.ClientSize.Width - cardWidth) \ 2)
            Dim top = Math.Max(8, (container.ClientSize.Height - groupHeight) \ 2 - 12)
            card.Location = New Point(left, top)
            note.Location = New Point(left, top + card.Height + 14)
        End Sub
    End Class

    Friend Class PlaceholderCard
        Inherits Panel

        Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
            e.Graphics.Clear(If(Parent Is Nothing, Color.FromArgb(248, 250, 252), Parent.BackColor))
            Using brush As New SolidBrush(Color.White)
                GraphicsExtensions.FillRoundedRectangle(e.Graphics, brush, New Rectangle(0, 0, Width - 1, Height - 1), 14)
            End Using
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using pen As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                GraphicsExtensions.DrawRoundedRectangle(e.Graphics, pen, New Rectangle(0, 0, Width - 1, Height - 1), 14)
            End Using
        End Sub
    End Class

    Friend Class InformationStrip
        Inherits Panel

        Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
            e.Graphics.Clear(If(Parent Is Nothing, Color.FromArgb(248, 250, 252), Parent.BackColor))
            Using brush As New SolidBrush(Color.White)
                GraphicsExtensions.FillRoundedRectangle(e.Graphics, brush, New Rectangle(0, 0, Width - 1, Height - 1), 10)
            End Using
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using pen As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                GraphicsExtensions.DrawRoundedRectangle(e.Graphics, pen, New Rectangle(0, 0, Width - 1, Height - 1), 10)
            End Using
        End Sub
    End Class

    Friend Class StatusMark
        Inherits Control

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint, True)
            BackColor = Color.White
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using background As New SolidBrush(Color.FromArgb(236, 253, 245)),
                  pen As New Pen(Color.FromArgb(5, 150, 105), 1.8F)
                e.Graphics.FillEllipse(background, 1, 1, Width - 3, Height - 3)
                Dim document = New Rectangle(18, 13, 18, 27)
                GraphicsExtensions.DrawRoundedRectangle(e.Graphics, pen, document, 3)
                e.Graphics.DrawLine(pen, 22, 21, 32, 21)
                e.Graphics.DrawLine(pen, 22, 26, 32, 26)
                e.Graphics.DrawLine(pen, 22, 31, 29, 31)
            End Using
        End Sub
    End Class
End Namespace
