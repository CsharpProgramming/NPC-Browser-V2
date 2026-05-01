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

        public Tab(string url)
        {
            InitializeComponent();
            WebView.Location = new Point(0, 35);
            WebView.Size = new Size(this.Width, this.Height - 35);
            WebView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            WebView.Source = new Uri(url);

            var urlBar = new UrlBar
            {
                Dock = DockStyle.Fill,
                Height = 30
            };

            URLbar.Dock = DockStyle.Top;
            URLbar.Height = 42;
            URLbar.BackColor = Color.FromArgb(32, 32, 32);
            URLbar.Padding = new Padding(8, 5, 8, 5);
            URLbar.Controls.Add(urlBar);
            urlBar.Navigate += (s, url) => WebView.Source = new Uri(url);

            urlBar.GoBack += (s, e) => { if (WebView.CanGoBack) WebView.GoBack(); };
            urlBar.GoForward += (s, e) => { if (WebView.CanGoForward) WebView.GoForward(); };
            urlBar.RefreshTab += (s, e) => WebView.Reload();
            urlBar.SummarizeClicked += (s, e) => { var form = FindForm() as Form1; if (form != null) Summarize(form.Tabs); };

            WebView.NavigationCompleted += (s, e) =>
            {
                urlBar.SetCanGoBack(WebView.CanGoBack);
                urlBar.SetCanGoForward(WebView.CanGoForward);
            };

            WebView.CoreWebView2InitializationCompleted += (s, e) =>
            {
                if (e.IsSuccess) { WebView.CoreWebView2.DocumentTitleChanged += CoreWebView2_DocumentTitleChanged; }
            };

            WebView.CoreWebView2InitializationCompleted += (s, e) =>
            {
                if (!e.IsSuccess) return;

                WebView.CoreWebView2.DocumentTitleChanged += CoreWebView2_DocumentTitleChanged;

                WebView.CoreWebView2.SourceChanged += (sender, args) =>
                {
                    string url = WebView.CoreWebView2.Source;
                    if (urlBar.InvokeRequired)
                    {
                        urlBar.Invoke(() => urlBar.Text = url);
                    }
                    else { urlBar.Text = url; }
                };
            };
        }

        private void CoreWebView2_DocumentTitleChanged(object? sender, object? e)
        {
            string title = WebView.CoreWebView2.DocumentTitle;
            TabTitle = string.IsNullOrWhiteSpace(title) ? "New Tab" : title;
            TitleChanged?.Invoke(this, EventArgs.Empty);
        }

        public async void Summarize(SimpleTabs tabSystem)
        {
            string sourceTitle = TabTitle;

            var summaryTab = new SummaryTab(sourceTitle);
            tabSystem.AddTab($"Summary: {sourceTitle}", summaryTab);

            try
            {
                string content = await WebView.ExecuteScriptAsync("document.body.innerText");
                string summary = await GetSummary(content);
                summaryTab.ShowSummary(summary);

                // Update the tab title once done
                var tabItem = tabSystem.Tabs.FirstOrDefault(t => t.Content == summaryTab);
                if (tabItem != null)
                {
                    tabItem.Title = "✦ Summary";
                    var lbl = tabItem.Button?.Controls.OfType<Label>()
                                  .FirstOrDefault(l => l.Dock == DockStyle.Fill);
                    if (lbl != null) lbl.Text = "✦ Summary";
                }
            }
            catch (Exception ex)
            {
                summaryTab.ShowError(ex.Message);
            }
        }

        // ── Placeholder — replace with your AI API call ───────────────────────────
        private async Task<string> GetSummary(string pageContent)
        {
            await Task.Delay(1500);
            return $"This is a placeholder summary.\n\nThe page contained {pageContent.Length} characters of content.\n\nReplace the GetSummary method body with your AI API call.";
        }
    }
}