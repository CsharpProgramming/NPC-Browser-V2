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

        public Microsoft.Web.WebView2.WinForms.WebView2 BrowserView => WebView;

        public UrlBar UrlBar { get; private set; }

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

            WebView.NavigationCompleted += (s, e) =>
            {
                UrlBar.SetCanGoBack(WebView.CanGoBack);
                UrlBar.SetCanGoForward(WebView.CanGoForward);
            };

            WebView.CoreWebView2InitializationCompleted += (s, e) =>
            {
                if (!e.IsSuccess) return;

                WebView.CoreWebView2.DocumentTitleChanged += CoreWebView2_DocumentTitleChanged;

                WebView.CoreWebView2.SourceChanged += (sender, args) =>
                {
                    string source = WebView.CoreWebView2.Source;
                    if (source.EndsWith("home.html")) { source = "npc://home"; }
                    if (UrlBar.InvokeRequired) { UrlBar.Invoke(() => UrlBar.Text = source); }
                    else { UrlBar.Text = source; }
                };

                WebView.CoreWebView2.NewWindowRequested += (sender, args) =>
                {
                    args.Handled = true;
                    var form = FindForm() as Form1;
                    if (form != null) { BeginInvoke(() => form.NewTab(args.Uri)); }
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

                    finally
                    {
                        deferral.Complete();
                    }
                };

                NavigateTo(url);
            };

            InitWebView(url);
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

            summaryTab.OnSummarize = async () =>
            {
                await Task.Delay(100);
                return await GetSummary(selectedText);
            };

            summaryTab.OnExplain = async (mode) =>
            {
                await Task.Delay(100);
                return await GetExplanation(selectedText, mode);
            };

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

        private async Task<string> GetSummary(string pageContent) //PLACEHOLDER: Replace with AI API call
        {
            await Task.Delay(1500);
            return $"This is a placeholder summary.\n\nThe page contained {pageContent.Length} characters.\n\nReplace with your AI API call.";
        }

        private async Task<string> GetExplanation(string pageContent, string mode) //PLACEHOLDER: Replace with AI API call
        {
            await Task.Delay(1500);

            return mode switch
            {
                "Simple Words" => $"This is a placeholder simple explanation.\n\nThe page had {pageContent.Length} characters.\n\nReplace with your AI API call using a 'explain like I am 10' prompt.",
                "Pirate" => $"Arrr! This be a placeholder pirate explanation!\n\nThe page had {pageContent.Length} characters, ye scallywag!\n\nReplace with yer AI API call using a pirate prompt, matey!",
                _ => $"This is a placeholder main concept explanation.\n\nThe page had {pageContent.Length} characters.\n\nReplace with your AI API call."
            };
        }
    }
}