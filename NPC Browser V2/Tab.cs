using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NPC_Browser_V2
{
    public partial class Tab : UserControl, INotifyTitleChanged
    {
        public string TabTitle { get; private set; } = "New Tab";
        public event EventHandler? TitleChanged;

        private Label _zoomToast;
        private System.Windows.Forms.Timer _zoomToastTimer;
        private DateTime _lastShortcut = DateTime.MinValue;
        private Form _parentForm;

        public UrlBar UrlBar { get; private set; }
        public Microsoft.Web.WebView2.WinForms.WebView2 BrowserView => WebView;

        public Tab(string url)
        {
            InitializeComponent();

            WebView.Dock = DockStyle.Fill;

            UrlBar = new UrlBar { Dock = DockStyle.Fill };

            URLbar.Dock = DockStyle.Top;
            URLbar.Height = 42;
            URLbar.BackColor = Color.FromArgb(32, 32, 32);
            URLbar.Padding = new Padding(8, 5, 8, 5);
            URLbar.Controls.Add(UrlBar);

            UrlBar.Navigate += (s, navigateUrl) => NavigateTo(navigateUrl);
            UrlBar.GoBack += (s, e) => { if (WebView.CanGoBack) WebView.GoBack(); };
            UrlBar.GoForward += (s, e) => { if (WebView.CanGoForward) WebView.GoForward(); };
            UrlBar.RefreshTab += (s, e) => WebView.Reload();
            UrlBar.SummarizeClicked += (s, e) => { var form = FindForm() as Form1; if (form != null) Summarize(form.Tabs); };
            UrlBar.SettingsClicked += (s, e) => (FindForm() as Form1)?.OpenSettings();

            WebView.NavigationCompleted += (s, e) =>
            {
                UrlBar.SetCanGoBack(WebView.CanGoBack);
                UrlBar.SetCanGoForward(WebView.CanGoForward);
            };

            WebView.CoreWebView2InitializationCompleted += (s, e) =>
            {
                if (!e.IsSuccess) return;

                WebView.CoreWebView2.DocumentTitleChanged += CoreWebView2_DocumentTitleChanged;

                WebView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;
                WebView.CoreWebView2.Settings.IsZoomControlEnabled = true;

                WebView.ZoomFactorChanged += (sender, args) => ShowZoomToast(WebView.ZoomFactor);

                WebView.CoreWebView2.SourceChanged += (sender, args) =>
                {
                    string source = WebView.CoreWebView2.Source;
                    if (source.EndsWith("home.html")) source = "npc://home";
                    if (UrlBar.InvokeRequired)
                        UrlBar.Invoke(() => UrlBar.Text = source);
                    else
                        UrlBar.Text = source;
                };

                WebView.CoreWebView2.NewWindowRequested += (sender, args) =>
                {
                    args.Handled = true;
                    var form = FindForm() as Form1;
                    if (form != null) BeginInvoke(() => form.NewTab(args.Uri));
                };

                WebView.CoreWebView2.ContextMenuRequested += async (sender, args) =>
                {
                    var deferral = args.GetDeferral();
                    try
                    {
                        string selected = await WebView.ExecuteScriptAsync("window.getSelection().toString()");
                        selected = selected.Trim('"');

                        if (!string.IsNullOrWhiteSpace(selected) && selected != "null")
                        {
                            var summarizeItem = WebView.CoreWebView2.Environment.CreateContextMenuItem(
                                "✦  Summarize Selection", null,
                                Microsoft.Web.WebView2.Core.CoreWebView2ContextMenuItemKind.Command);

                            var explainItem = WebView.CoreWebView2.Environment.CreateContextMenuItem(
                                "✦  Explain Selection", null,
                                Microsoft.Web.WebView2.Core.CoreWebView2ContextMenuItemKind.Command);

                            var separator = WebView.CoreWebView2.Environment.CreateContextMenuItem(
                                string.Empty, null,
                                Microsoft.Web.WebView2.Core.CoreWebView2ContextMenuItemKind.Separator);

                            summarizeItem.CustomItemSelected += (si, se) =>
                                BeginInvoke(() => OpenSelectionTab(selected, openAsExplain: false));
                            explainItem.CustomItemSelected += (si, se) =>
                                BeginInvoke(() => OpenSelectionTab(selected, openAsExplain: true));

                            args.MenuItems.Insert(0, explainItem);
                            args.MenuItems.Insert(0, summarizeItem);
                            args.MenuItems.Insert(2, separator);
                        }
                    }
                    finally { deferral.Complete(); }
                };

                NavigateTo(url);
            };

            InitWebView(url);
            InitZoomToast();
        }

        private void NavigateTo(string url)
        {
            if (url == "npc://home")
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "home.html");
                string fileUrl = "file:///" + path.Replace("\\", "/");
                WebView.CoreWebView2.Navigate(fileUrl);
            }
            else
            {
                WebView.CoreWebView2.Navigate(url);
            }
        }

        private async void InitWebView(string url)
        {
            await WebView.EnsureCoreWebView2Async();
            NavigateTo(url);
        }

        private void OpenSelectionTab(string selectedText, bool openAsExplain)
        {
            var form = FindForm() as Form1;
            if (form == null) return;

            string preview = selectedText.Length > 24 ? selectedText[..24] + "…" : selectedText;
            var summaryTab = new SummaryTab($"\"{preview}\"");
            form.Tabs.AddTab("✦ AI Selection", summaryTab);

            summaryTab.OnSummarize = async () => { await Task.Delay(100); return await GetSummary(selectedText); };
            summaryTab.OnExplain = async (mode) => { await Task.Delay(100); return await GetExplanation(selectedText, mode); };
            summaryTab.SetInitialMode(openAsExplain ? 1 : 0);
        }

        private void CoreWebView2_DocumentTitleChanged(object? sender, object? e)
        {
            string title = WebView.CoreWebView2.DocumentTitle;
            TabTitle = string.IsNullOrWhiteSpace(title) ? "New Tab" : title;
            TitleChanged?.Invoke(this, EventArgs.Empty);
        }

        public async void Summarize(SimpleTabs tabSystem)
        {
            var summaryTab = new SummaryTab(TabTitle);
            tabSystem.AddTab("✦ AI Overview", summaryTab);

            summaryTab.OnSummarize = async () =>
            {
                string content = await WebView.ExecuteScriptAsync("document.body.innerText");
                return await GetSummary(content);
            };
            summaryTab.OnExplain = async (mode) =>
            {
                string content = await WebView.ExecuteScriptAsync("document.body.innerText");
                return await GetExplanation(content, mode);
            };
        }

        private string GroqApiKey = ApiKeyStore.Key;
        private const string GroqModel = "llama-3.1-8b-instant";
        private const string GroqEndpoint = "https://api.groq.com/openai/v1/chat/completions";

        private static readonly HttpClient _http = new HttpClient();

        private async Task<string> CallGroq(string prompt)
        {
            var request = new
            {
                model = GroqModel,
                messages = new[]
                {
            new { role = "user", content = prompt }
        }
            };

            var json = System.Text.Json.JsonSerializer.Serialize(request);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GroqApiKey);

            var response = await _http.PostAsync(GroqEndpoint, content);
            var body = await response.Content.ReadAsStringAsync();

            var doc = System.Text.Json.JsonDocument.Parse(body);
            return doc.RootElement
                      .GetProperty("choices")[0]
                      .GetProperty("message")
                      .GetProperty("content")
                      .GetString() ?? "No response.";
        }

        private async Task<string> GetSummary(string pageContent)
        {
            // Trim content to avoid hitting token limits
            if (pageContent.Length > 8000)
                pageContent = pageContent[..8000];

            string prompt = $"""
            Summarize the following webpage content concisely.
            Use bullet points starting with "- " for key points.
            Use **bold** for important terms.
            Keep it under 200 words.
        
            Content:
            {pageContent}
            """;

            return await CallGroq(prompt);
        }

        private async Task<string> GetExplanation(string pageContent, string mode)
        {
            if (pageContent.Length > 8000)
                pageContent = pageContent[..8000];

            string instruction = mode switch
            {
                "Simple Words" => "Explain the main topic of this content like I am 10 years old. Use very simple language and short sentences.",
                "Pirate" => "Explain the main topic of this content in the style of a pirate. Use pirate expressions and language. Have fun with it!",
                _ => "Explain the main concept of this content clearly and concisely. Use bullet points starting with '- ' for key points. Use **bold** for important terms."
            };

            string prompt = $"""
            {instruction}
            Keep it under 200 words.
        
            Content:
            {pageContent}
            """;

            return await CallGroq(prompt);
        }

        private void InitZoomToast()
        {
            _zoomToast = new Label
            {
                AutoSize = false,
                Width = 120,
                Height = 36,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                BackColor = Theme.SurfaceOverlay,
                Visible = false
            };
            _zoomToast.Region = RoundedRegion(new Rectangle(0, 0, _zoomToast.Width, _zoomToast.Height), 8);
            Controls.Add(_zoomToast);
            _zoomToast.BringToFront();
        }

        private void ShowZoomToast(double zoom)
        {
            int percent = (int)Math.Round(zoom * 100);
            _zoomToast.Text = $"Zoom  {percent}%";
            _zoomToast.Location = new Point((Width - _zoomToast.Width) / 2, Height - _zoomToast.Height - 24);
            _zoomToast.BringToFront();
            _zoomToast.Visible = true;

            _zoomToastTimer?.Stop();
            _zoomToastTimer = new System.Windows.Forms.Timer { Interval = 1500 };
            _zoomToastTimer.Tick += (s, e) => { _zoomToast.Visible = false; _zoomToastTimer.Stop(); };
            _zoomToastTimer.Start();
        }

        private static Region RoundedRegion(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return new Region(path);
        }
    }
}