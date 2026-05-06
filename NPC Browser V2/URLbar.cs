using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NPC_Browser_V2
{
    public class UrlBar : Control
    {
        private readonly Panel _shell;
        private readonly TextBox _input;
        private readonly Label _btnBack;
        private readonly Label _btnForward;
        private readonly Label _btnRefresh;
        private readonly Label _btnSummarize;
        private readonly Label _btnSettings;
        private bool _isFocused;
        private string _placeholder = "Search or enter address";
        private bool _aiMode = false;

        public Color BarBackColor = Theme.TabBar;
        public Color BarFocusColor = Theme.TabBar;
        public Color BarBorderColor = Theme.BorderStrong;
        public Color BarFocusBorder = Theme.BorderStrong;
        public Color TextColor = Theme.TextPrimary;
        public Color PlaceholderColor = Theme.TextPlaceholder;
        public Color BtnColor = Theme.ControlDefault;
        public Color BtnDisabledColor = Theme.ControlDisabled;
        public Color AiBorderColor = Theme.AccentPrimary;
        public Color AiGlowColor = Theme.AccentSubtle;

        public event EventHandler<string>? Navigate;
        public event EventHandler? GoBack;
        public event EventHandler? GoForward;
        public event EventHandler? RefreshTab;
        public event EventHandler SummarizeClicked;
        public event EventHandler SettingsClicked;

        private const int BtnW = 26;
        private const int BtnGap = 2;
        private const int PillPad = 10;

        public void SelectAll() => _input.SelectAll();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new string Text
        {
            get => _input.Text;
            set => _input.Text = value;
        }

        public UrlBar()
        {
            Height = 32;
            BackColor = BarBackColor;

            _shell = new Panel { BackColor = BarBackColor };

            _btnBack = MakeNavBtn("←");
            _btnForward = MakeNavBtn("→");
            _btnRefresh = MakeNavBtn("↻");
            _btnSettings = MakeNavBtn("⚙");
            _btnSettings.Click += (s, e) => SettingsClicked?.Invoke(this, EventArgs.Empty);
            _shell.Controls.Add(_btnSettings);
            _btnSummarize = MakeNavBtn("✦");
            _btnSummarize.Click += (s, e) => SummarizeClicked?.Invoke(this, EventArgs.Empty);
            _shell.Controls.Add(_btnSummarize);


            _btnBack.Click += (s, e) => GoBack?.Invoke(this, EventArgs.Empty);
            _btnForward.Click += (s, e) => GoForward?.Invoke(this, EventArgs.Empty);
            _btnRefresh.Click += (s, e) => RefreshTab?.Invoke(this, EventArgs.Empty);

            _input = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = BarBackColor,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ShortcutsEnabled = true
            };

            _shell.Controls.Add(_btnBack);
            _shell.Controls.Add(_btnForward);
            _shell.Controls.Add(_btnRefresh);
            _shell.Controls.Add(_input);
            Controls.Add(_shell);

            _input.LostFocus += (s, e) => { _isFocused = false; Repaint(); };
            _input.GotFocus += (s, e) =>
            {
                _isFocused = true;
                BeginInvoke(() => _input.SelectAll());
                _shell.Invalidate();
            };

            _input.MouseDown += (s, e) =>
            {
                if (!_isFocused)
                {
                    _isFocused = true;
                    BeginInvoke(() => _input.SelectAll());
                    _shell.Invalidate();
                }
            };
            _input.TextChanged += (s, e) =>
            {
                bool wasAi = _aiMode;
                _aiMode = IsNaturalLanguage(_input.Text);

                if (_aiMode != wasAi)
                    _shell.Invalidate();
            };

            _input.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;

                    if (_aiMode && !string.IsNullOrWhiteSpace(_input.Text))
                    {
                        string raw = _input.Text.Trim();
                        _input.Text = "✦  Thinking...";
                        _input.Enabled = false;

                        try
                        {
                            string url = await AiResolveUrl(raw);
                            _input.Text = url;
                            _input.Enabled = true;
                            _aiMode = false;
                            _shell.Invalidate();
                            Navigate?.Invoke(this, url);
                        }
                        catch
                        {
                            _input.Text = raw;
                            _input.Enabled = true;
                        }
                    }
                    else
                    {
                        CommitNavigation();
                    }
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    _input.SelectAll();
                    Parent?.Focus();
                }
            };

            _shell.Click += (s, e) => _input.Focus();
            _shell.Paint += OnShellPaint;

            Resize += (s, e) => LayoutControls();
            LayoutControls();
        }

        private void Repaint()
        {
            Color bg = _isFocused ? BarFocusColor : BarBackColor;
            _shell.BackColor = bg;
            _input.BackColor = bg;
            foreach (var btn in new[] { _btnBack, _btnForward, _btnRefresh })
                btn.BackColor = bg;
            _shell.Invalidate();
        }

        private void LayoutControls()
        {
            _shell.SetBounds(0, 0, Width, Height);

            int padV = (Height - _input.PreferredHeight) / 2;
            int btnY = (Height - BtnW) / 2;

            int b0 = PillPad;
            int b1 = b0 + BtnW + BtnGap;
            int b2 = b1 + BtnW + BtnGap;
            int b3 = b2 + BtnW + BtnGap;
            int inputX = b2 + BtnW + 14;
            int inputX2 = b3 + BtnW + 14;

            _btnBack.SetBounds(b0, btnY, BtnW, BtnW);
            _btnForward.SetBounds(b1, btnY, BtnW, BtnW);
            _btnRefresh.SetBounds(b2, btnY, BtnW, BtnW);
            _btnSettings.SetBounds(b3, btnY, BtnW, BtnW);
            _btnSummarize.SetBounds(Width - PillPad - BtnW, (Height - BtnW) / 2, BtnW, BtnW);
            _input.SetBounds(inputX, padV, Width - inputX - PillPad - BtnW - 6, _input.PreferredHeight);
            _input.SetBounds(inputX, padV, Width - inputX - PillPad, _input.PreferredHeight);
            _input.SetBounds(inputX2, padV, Width - inputX2 - PillPad - BtnW - 6, _input.PreferredHeight);
        }

        private void OnShellPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = _shell.ClientRectangle;
            rect.Inflate(-1, -1);

            Color bg = _isFocused ? BarFocusColor : BarBackColor;
            Color border = _aiMode ? AiBorderColor
                         : _isFocused ? BarFocusBorder
                         : BarBorderColor;

            _input.BackColor = bg;
            _input.ForeColor = _aiMode ? Color.FromArgb(180, 180, 255) : TextColor;

            using (var path = RoundedRect(rect, rect.Height / 2))
            {
                g.SetClip(path);
                using (var brush = new SolidBrush(bg))
                    g.FillPath(brush, path);
                g.ResetClip();

                using (var pen = new Pen(border, 1.5f))
                    g.DrawPath(pen, path);
            }

            // Separator — now after b3 (4 buttons)
            int sepX = b2X() + BtnW + 8;
            using (var pen = new Pen(BarBorderColor, 1f))
                g.DrawLine(pen, sepX, 7, sepX, rect.Height - 7);

            // AI mode indicator
            if (_aiMode)
            {
                using (var brush = new SolidBrush(AiBorderColor))
                    g.DrawString("✦", new Font("Segoe UI", 9), brush,
                        new PointF(sepX + 4, (Height - 14) / 2f));
            }

            // Placeholder
            if (!_isFocused && string.IsNullOrEmpty(_input.Text))
            {
                using (var brush = new SolidBrush(PlaceholderColor))
                using (var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter
                })
                    g.DrawString(_placeholder, _input.Font, brush,
                        new RectangleF(_input.Left, 0, _input.Width, Height), sf);
            }
        }

        private int b2X() => PillPad + (BtnW + BtnGap) * 3;

        private Label MakeNavBtn(string symbol) => new Label
        {
            Text = symbol,
            Font = new Font("Segoe UI", 12, FontStyle.Regular),
            ForeColor = BtnColor,
            BackColor = BarBackColor,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            AutoSize = false
        };

        public void SetCanGoBack(bool can) => _btnBack.ForeColor = can ? BtnColor : BtnDisabledColor;
        public void SetCanGoForward(bool can) => _btnForward.ForeColor = can ? BtnColor : BtnDisabledColor;

        private void CommitNavigation()
        {
            string raw = _input.Text.Trim();
            if (string.IsNullOrEmpty(raw)) return;
            if (raw.StartsWith("npc://", StringComparison.OrdinalIgnoreCase)) { Navigate?.Invoke(this, raw); return; } //Custom URLs, bypass normalization
            _input.Text = NormalizeUrl(raw);
            Navigate?.Invoke(this, _input.Text);
        }

        private static string NormalizeUrl(string input)
        {
            if (input.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                input.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return input;

            if (input.Contains(".") && !input.Contains(" "))
                return "https://" + input;

            return "https://duckduckgo.com/?q=" + Uri.EscapeDataString(input);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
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

        private static bool IsNaturalLanguage(string input)
        {
            string t = input.Trim();
            if (string.IsNullOrEmpty(t)) return false; //Empty
            if (t.StartsWith("npc://", StringComparison.OrdinalIgnoreCase)) return false; //Custom URLs
            if (t.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return false; //URL
            if (t.Contains("/")) return false; //Probably URL
            if (t.Contains(".") && !t.Contains(" ")) return false; //Probably URL

            if (t.Contains("?")) return true; //Question means ask AI
            if (t.Contains("!")) return true; //Probably question/command for AI

            return t.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 3; //Over 3 words long ask AI, probably not a URL
        }

        private static readonly HttpClient _urlHttp = new HttpClient();

        private async Task<string> AiResolveUrl(string input)
        {
            string apiKey = ApiKeyStore.Key;
            string endpoint = "https://api.groq.com/openai/v1/chat/completions";

            var request = new
            {
                model = "llama-3.1-8b-instant",
                messages = new[]
                {
                new
                {
                    role    = "user",
                    content = $"""
                        Given user input: "{input}"
                        Return ONLY a URL, nothing else. No explanation, no punctuation, just the raw URL. Do not return more than one option. Always pick one option, only pick one URL, never add alternative options to your response.
                        - If it describes a website, return the direct URL
                        - If it describes a search query or question perform a web search: https://duckduckgo.com/?q= + user input
                        """
                    }
                }
            };

            var json = System.Text.Json.JsonSerializer.Serialize(request);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            _urlHttp.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            var response = await _urlHttp.PostAsync(endpoint, content);
            var body = await response.Content.ReadAsStringAsync();

            var doc = System.Text.Json.JsonDocument.Parse(body);
            var url = doc.RootElement
                         .GetProperty("choices")[0]
                         .GetProperty("message")
                         .GetProperty("content")
                         .GetString()?.Trim() ?? "";

            if (!url.StartsWith("http")) return "https://duckduckgo.com/?q=" + Uri.EscapeDataString(input); // Fallback if AI returns something weird

            return url;
        }
    }
}