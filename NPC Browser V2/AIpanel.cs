using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;

namespace NPC_Browser_V2
{
    public class AiPanel : Panel
    {
        private readonly Label _header;
        private readonly Label _subheader;
        private readonly Panel _divider;
        private readonly Panel _summaryBox;
        private readonly Label _summaryText;
        private readonly Button _summarizeBtn;
        private readonly Label _statusLabel;

        private Color BackPrimary = Color.FromArgb(28, 28, 30);
        private Color BackSecondary = Color.FromArgb(38, 38, 42);
        private Color BackTertiary = Color.FromArgb(48, 48, 52);
        private Color AccentColor = Color.FromArgb(120, 120, 230);
        private Color TextPrimary = Color.FromArgb(220, 220, 225);
        private Color TextSecondary = Color.FromArgb(130, 130, 140);
        private Color BorderColor = Color.FromArgb(58, 58, 65);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<string, Task<string>> SummarizeFunc { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<Task<string>> GetPageContent { get; set; }

        public AiPanel()
        {
            Width = 300;
            Dock = DockStyle.Right;
            BackColor = BackPrimary;
            Padding = new Padding(16);

            // ── Header ────────────────────────────────────────────────────
            _header = new Label
            {
                Text = "✦ AI Assistant",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = TextPrimary,
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _subheader = new Label
            {
                Text = "Summarize the current page",
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = TextSecondary,
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _divider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = BorderColor,
                Margin = new Padding(0, 8, 0, 8)
            };

            // ── Summarize button ──────────────────────────────────────────
            _summarizeBtn = new Button
            {
                Text = "Summarize Page",
                Dock = DockStyle.Top,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _summarizeBtn.FlatAppearance.BorderSize = 0;
            _summarizeBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(140, 140, 255);
            _summarizeBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 200);
            _summarizeBtn.Click += OnSummarizeClicked;

            // ── Status label ──────────────────────────────────────────────
            _statusLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = TextSecondary,
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // ── Summary box ───────────────────────────────────────────────
            _summaryText = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                AutoSize = false,
                Padding = new Padding(10)
            };

            _summaryBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BackSecondary,
                Padding = new Padding(2),
                Visible = false
            };
            _summaryBox.Controls.Add(_summaryText);
            _summaryBox.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderColor, 1f))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        _summaryBox.Width - 1, _summaryBox.Height - 1);
            };

            // ── Spacer between button and box ─────────────────────────────
            var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };

            // Controls added bottom-up due to DockStyle.Top stacking
            Controls.Add(_summaryBox);
            Controls.Add(spacer);
            Controls.Add(_statusLabel);
            Controls.Add(_summarizeBtn);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent });
            Controls.Add(_divider);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6, BackColor = Color.Transparent });
            Controls.Add(_subheader);
            Controls.Add(_header);

            // Left border line to visually separate from WebView
            Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderColor, 1f))
                    e.Graphics.DrawLine(pen, 0, 0, 0, Height);
            };
        }

        private async void OnSummarizeClicked(object sender, EventArgs e)
        {
            if (GetPageContent == null || SummarizeFunc == null) return;

            SetState(PanelState.Loading);

            try
            {
                string content = await GetPageContent();
                string summary = await SummarizeFunc(content);
                ShowSummary(summary);
            }
            catch (Exception ex)
            {
                SetState(PanelState.Error, ex.Message);
            }
        }

        private void ShowSummary(string text)
        {
            _summaryText.Text = text;
            _summaryBox.Visible = true;
            SetState(PanelState.Done);
        }

        private void SetState(PanelState state, string error = null)
        {
            switch (state)
            {
                case PanelState.Loading:
                    _summarizeBtn.Enabled = false;
                    _summarizeBtn.Text = "Summarizing...";
                    _statusLabel.Text = "Reading page content...";
                    _summaryBox.Visible = false;
                    break;

                case PanelState.Done:
                    _summarizeBtn.Enabled = true;
                    _summarizeBtn.Text = "Summarize Again";
                    _statusLabel.Text = "Summary complete";
                    break;

                case PanelState.Error:
                    _summarizeBtn.Enabled = true;
                    _summarizeBtn.Text = "Summarize Page";
                    _statusLabel.Text = $"Error: {error}";
                    _statusLabel.ForeColor = Color.FromArgb(200, 80, 80);
                    break;
            }
        }

        private enum PanelState { Loading, Done, Error }
    }
}