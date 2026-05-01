using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NPC_Browser_V2
{
    public class SummaryTab : UserControl
    {
        private readonly Label _header;
        private readonly Panel _sourcePill;
        private readonly Label _sourcePillText;
        private readonly Label _thinking;
        private readonly RichTextBox _content;
        private readonly System.Windows.Forms.Timer _thinkingTimer;
        private int _dots;

        private Color BackPage = Color.FromArgb(24, 24, 26);
        private Color BackContent = Color.FromArgb(32, 32, 35);
        private Color AccentPurple = Color.FromArgb(110, 110, 215);
        private Color TextPrimary = Color.FromArgb(215, 215, 220);
        private Color TextSecondary = Color.FromArgb(115, 115, 128);
        private Color PillBack = Color.FromArgb(24, 24, 26);
        private Color PillBorder = Color.FromArgb(65, 65, 75);

        public SummaryTab(string sourceTitle)
        {
            BackColor = BackPage;
            Dock = DockStyle.Fill;
            AutoScroll = true;

            _thinkingTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _thinkingTimer.Tick += (s, e) =>
            {
                _dots = (_dots + 1) % 4;
                _thinking.Text = "✦  AI is thinking" + new string('.', _dots);
            };

            // ── Outer wrapper with generous padding ───────────────────────
            var wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(48, 36, 48, 36),
                BackColor = Color.Transparent
            };

            // ── Top row: header left, source pill right ───────────────────
            var topRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };

            _header = new Label
            {
                Text = "✦  AI Overview",
                Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold),
                ForeColor = TextPrimary,
                AutoSize = true,
                Location = new Point(0, 6)
            };

            // Source pill — positioned top-right
            _sourcePillText = new Label
            {
                Text = sourceTitle.Length > 30 ? sourceTitle[..30] + "…" : sourceTitle,
                Font = new Font("Segoe UI", 8),
                ForeColor = TextSecondary,
                AutoSize = true,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 4, 10, 4)
            };

            _sourcePill = new Panel
            {
                BackColor = PillBack,
                Height = 26
            };
            _sourcePill.Controls.Add(_sourcePillText);
            _sourcePillText.Location = new Point(0, 3);

            _sourcePill.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, _sourcePill.Width - 1, _sourcePill.Height - 1);
                using (var pen = new Pen(PillBorder, 1f))
                using (var path = RoundedPath(rect, 13))
                    g.DrawPath(pen, path);
            };

            // Size and position pill after text is measured
            _sourcePill.Width = _sourcePillText.PreferredWidth + 20;
            topRow.Controls.Add(_header);
            topRow.Controls.Add(_sourcePill);

            topRow.Resize += (s, e) =>
                _sourcePill.Location = new Point(topRow.Width - _sourcePill.Width, 7);

            // ── Divider ───────────────────────────────────────────────────
            var divider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(50, 50, 57)
            };

            // ── Thinking label ────────────────────────────────────────────
            _thinking = new Label
            {
                Text = "✦  AI is thinking",
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                ForeColor = AccentPurple,
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            // ── Rich content area ─────────────────────────────────────────
            _content = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = BackPage,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Visible = false,
                DetectUrls = false,
                WordWrap = true,
                Padding = new Padding(0, 12, 0, 0)
            };

            wrapper.Controls.Add(_content);
            wrapper.Controls.Add(_thinking);
            wrapper.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent });
            wrapper.Controls.Add(divider);
            wrapper.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent });
            wrapper.Controls.Add(topRow);

            Controls.Add(wrapper);
            _thinkingTimer.Start();
        }

        public void ShowSummary(string summary)
        {
            _thinkingTimer.Stop();
            _thinking.Visible = false;

            _content.Clear();
            _content.SelectionFont = new Font("Segoe UI", 10);
            _content.SelectionColor = Color.FromArgb(215, 215, 220);

            foreach (var line in summary.Split('\n'))
            {
                string trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed))
                {
                    _content.AppendText("\n");
                    continue;
                }

                // Render bullet lines
                if (trimmed.StartsWith("- ") || trimmed.StartsWith("• "))
                {
                    trimmed = trimmed.TrimStart('-', '•').Trim();

                    _content.SelectionFont = new Font("Segoe UI", 10);
                    _content.SelectionColor = Color.FromArgb(110, 110, 215);
                    _content.AppendText("  •  ");

                    _content.SelectionFont = new Font("Segoe UI", 10);
                    _content.SelectionColor = Color.FromArgb(200, 200, 210);
                    _content.AppendText(trimmed + "\n");
                }
                // Render bold segments (**text**)
                else if (trimmed.Contains("**"))
                {
                    var parts = trimmed.Split(new[] { "**" }, StringSplitOptions.None);
                    bool bold = false;
                    foreach (var part in parts)
                    {
                        _content.SelectionFont = bold
                            ? new Font("Segoe UI Semibold", 10, FontStyle.Bold)
                            : new Font("Segoe UI", 10);
                        _content.SelectionColor = bold
                            ? Color.FromArgb(230, 230, 238)
                            : Color.FromArgb(200, 200, 210);
                        _content.AppendText(part);
                        bold = !bold;
                    }
                    _content.AppendText("\n");
                }
                else
                {
                    _content.SelectionFont = new Font("Segoe UI", 10);
                    _content.SelectionColor = Color.FromArgb(200, 200, 210);
                    _content.AppendText(trimmed + "\n");
                }
            }

            _content.Visible = true;
        }

        public void ShowError(string error)
        {
            _thinkingTimer.Stop();
            _thinking.ForeColor = Color.FromArgb(210, 80, 80);
            _thinking.Text = $"✕  {error}";
        }

        private static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}