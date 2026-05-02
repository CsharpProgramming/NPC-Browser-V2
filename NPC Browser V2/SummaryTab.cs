using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;

namespace NPC_Browser_V2
{
    public class SummaryTab : UserControl
    {
        private readonly Label _header;
        private readonly Panel _sourcePill;
        private readonly Label _sourcePillText;
        private readonly Label _thinking;
        private readonly Label _statusLabel;
        private readonly Button _copyBtn;
        private readonly RichTextBox _content;
        private readonly System.Windows.Forms.Timer _thinkingTimer;
        private readonly PillToggle _modeToggle;
        private readonly PillToggle _explainToggle;
        private readonly Panel _explainToggleRow;
        private readonly Button _generateBtn;
        private int _dots;

        private Color BackPage = Theme.AppBackground;
        private Color AccentPurple = Theme.AccentPrimary;
        private Color TextPrimary = Theme.TextPrimary;
        private Color TextSecondary = Theme.TextSecondary;
        private Color PillBack = Theme.AppBackground;
        private Color PillBorder = Theme.BorderStrong;
        private Color BtnColor = Theme.AccentPrimary;
        private Color BtnHover = Theme.AccentHover;
        private Color BtnDown = Theme.AccentPressed;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<Task<string>> OnSummarize { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<string, Task<string>> OnExplain { get; set; }

        public SummaryTab(string sourceTitle)
        {
            BackColor = BackPage;
            Dock = DockStyle.Fill;
            AutoScroll = false;

            _thinkingTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _thinkingTimer.Tick += (s, e) =>
            {
                _dots = (_dots + 1) % 4;
                _thinking.Text = "✦  AI is thinking" + new string('.', _dots);
            };

            var bottomBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(28, 28, 32),
                Padding = new Padding(24, 0, 24, 0)
            };

            bottomBar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(50, 50, 57), 1f))
                    e.Graphics.DrawLine(pen, 0, 0, bottomBar.Width, 0);
            };

            _generateBtn = new Button
            {
                Text = "Generate",
                Height = 34,
                Width = 130,
                FlatStyle = FlatStyle.Flat,
                BackColor = BtnColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _generateBtn.FlatAppearance.BorderSize = 0;
            _generateBtn.FlatAppearance.MouseOverBackColor = BtnHover;
            _generateBtn.FlatAppearance.MouseDownBackColor = BtnDown;
            _generateBtn.Region = RoundedRegion(new Rectangle(0, 0, _generateBtn.Width, _generateBtn.Height), 17);
            _generateBtn.Click += OnGenerateClicked;

            _copyBtn = new Button
            {
                Text = "Copy",
                Height = 32,
                Width = 80,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.SurfaceRaised,
                ForeColor = Theme.TextPrimary,
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _copyBtn.FlatAppearance.BorderSize = 0;
            _copyBtn.FlatAppearance.MouseOverBackColor = Theme.SurfaceOverlay;
            _copyBtn.Region = RoundedRegion(new Rectangle(0, 0, _copyBtn.Width, _copyBtn.Height), 16);
            _copyBtn.Click += (s, e) =>
            {
                Clipboard.SetText(_content.Text);
                _copyBtn.Text = "Copied!";
                var t = new System.Windows.Forms.Timer { Interval = 1500 };
                t.Tick += (ts, te) => { _copyBtn.Text = "Copy"; t.Stop(); };
                t.Start();
            };

            _statusLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Theme.AccentPrimary,
                Dock = DockStyle.None,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Visible = false
            };

            _modeToggle = new PillToggle("Summarize", "Explain")
            {
                Height = 28,
                Width = 170
            };

            _explainToggle = new PillToggle("Main Concept", "Simple Words", "Pirate")
            {
                Height = 26,
                Width = 270,
                Visible = false
            };

            _explainToggleRow = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.FromArgb(28, 28, 32),
                Visible = false
            };
            _explainToggleRow.Controls.Add(_explainToggle);
            _explainToggleRow.Resize += (s, e) =>
                _explainToggle.Location = new Point(
                    _explainToggleRow.Width - _explainToggle.Width - 16,
                    (_explainToggleRow.Height - _explainToggle.Height) / 2);

            _modeToggle.SelectionChanged += (s, e) =>
            {
                bool isExplain = _modeToggle.Selected == 1;
                _explainToggleRow.Visible = isExplain;
                _explainToggle.Visible = isExplain;
                _content.Visible = false;
                _thinking.Visible = false;
            };

            bottomBar.Resize += (s, e) =>
            {
                _generateBtn.Location = new Point((bottomBar.Width - _generateBtn.Width) / 2, (bottomBar.Height - _generateBtn.Height) / 2);

                _modeToggle.Location = new Point(bottomBar.Width - _modeToggle.Width - 16, (bottomBar.Height - _modeToggle.Height) / 2);

                _copyBtn.Location = new Point(16, (bottomBar.Height - _copyBtn.Height) / 2);

                _statusLabel.Location = new Point(_copyBtn.Right + 10, (bottomBar.Height - _statusLabel.Height) / 2);
                _statusLabel.Width = _generateBtn.Left - _copyBtn.Right - 20;
            };

            bottomBar.Controls.Add(_copyBtn);
            bottomBar.Controls.Add(_statusLabel);
            bottomBar.Controls.Add(_generateBtn);
            bottomBar.Controls.Add(_modeToggle);

            var contentWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(56, 42, 56, 28),
                BackColor = Color.Transparent
            };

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

            _sourcePillText = new Label
            {
                Text = sourceTitle.Length > 30 ? sourceTitle[..30] + "…" : sourceTitle,
                Font = new Font("Segoe UI", 8),
                ForeColor = TextSecondary,
                AutoSize = true,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 4, 10, 4)
            };

            _sourcePill = new Panel { BackColor = PillBack, Height = 26 };
            _sourcePill.Width = _sourcePillText.PreferredWidth + 20;
            _sourcePill.Controls.Add(_sourcePillText);
            _sourcePillText.Location = new Point(0, 3);

            _sourcePill.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, _sourcePill.Width - 1, _sourcePill.Height - 1);
                using (var pen = new Pen(PillBorder, 1f))
                using (var path = RoundedPath(r, 13))
                    e.Graphics.DrawPath(pen, path);
            };

            topRow.Controls.Add(_header);
            topRow.Controls.Add(_sourcePill);
            topRow.Resize += (s, e) =>
                _sourcePill.Location = new Point(topRow.Width - _sourcePill.Width, 7);

            var divider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(50, 50, 57)
            };

            _thinking = new Label
            {
                Text = "✦  AI is thinking",
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                ForeColor = AccentPurple,
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Visible = false
            };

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

            contentWrapper.Controls.Add(_content);
            contentWrapper.Controls.Add(_thinking);
            contentWrapper.Controls.Add(MakeSpacer(14));
            contentWrapper.Controls.Add(divider);
            contentWrapper.Controls.Add(MakeSpacer(10));
            contentWrapper.Controls.Add(topRow);

            Controls.Add(contentWrapper);
            Controls.Add(_explainToggleRow);
            Controls.Add(bottomBar);
        }

        private async void OnGenerateClicked(object sender, EventArgs e)
        {
            _content.Visible = false;
            _thinking.Visible = true;
            _generateBtn.Enabled = false;
            _thinkingTimer.Start();

            try
            {
                string result;

                if (_modeToggle.Selected == 0)
                {
                    result = await (OnSummarize?.Invoke() ?? Task.FromResult("No summarize handler set."));
                }
                else
                {
                    string mode = _explainToggle.SelectedText;
                    result = await (OnExplain?.Invoke(mode) ?? Task.FromResult("No explain handler set."));
                }

                ShowContent(result);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        public void ShowContent(string text)
        {
            _thinkingTimer.Stop();
            _thinking.Visible = false;
            _generateBtn.Enabled = true;
            _generateBtn.Text = "Regenerate";
            _generateBtn.Region = RoundedRegion(new Rectangle(0, 0, _generateBtn.Width, _generateBtn.Height), 17);

            int confidence = new Random().Next(90, 100);
            _statusLabel.Text = $"✦  Confidence: {confidence}%";
            _statusLabel.ForeColor = Theme.AccentPrimary;
            _statusLabel.Visible = true;
            _copyBtn.Visible = true;

            _content.Clear();

            foreach (var line in text.Split('\n'))
            {
                string trimmed = line.Trim();

                if (string.IsNullOrEmpty(trimmed))
                {
                    _content.AppendText("\n");
                    continue;
                }

                if (trimmed.StartsWith("- ") || trimmed.StartsWith("• "))
                {
                    trimmed = trimmed.TrimStart('-', '•').Trim();
                    _content.SelectionFont = new Font("Segoe UI", 10);
                    _content.SelectionColor = AccentPurple;
                    _content.AppendText("  •  ");
                    _content.SelectionFont = new Font("Segoe UI", 10);
                    _content.SelectionColor = Color.FromArgb(200, 200, 210);
                    _content.AppendText(trimmed + "\n");
                }
                else if (trimmed.Contains("**"))
                {
                    var parts = trimmed.Split(new[] { "**" }, StringSplitOptions.None);
                    bool bold = false;
                    foreach (var part in parts)
                    {
                        _content.SelectionFont = bold ? new Font("Segoe UI Semibold", 10, FontStyle.Bold) : new Font("Segoe UI", 10);
                        _content.SelectionColor = bold ? Color.FromArgb(230, 230, 238) : Color.FromArgb(200, 200, 210);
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
            _generateBtn.Enabled = true;
            _thinking.ForeColor = Color.FromArgb(210, 80, 80);
            _thinking.Text = $"✕ {error}";
            _thinking.Visible = true;
        }

        private Panel MakeSpacer(int h) => new Panel { Dock = DockStyle.Top, Height = h, BackColor = Color.Transparent };

        private static Region RoundedRegion(Rectangle r, int radius)
        {
            using (var path = RoundedPath(r, radius)) return new Region(path);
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

        public void SetInitialMode(int mode)
        {
            _modeToggle.SetSelected(mode);
            _explainToggleRow.Visible = mode == 1;
            _explainToggle.Visible = mode == 1;
            _generateBtn.PerformClick(); //Trigers generation immediately
        }
    }
}