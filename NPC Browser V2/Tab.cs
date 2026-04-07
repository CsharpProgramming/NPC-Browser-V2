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
        public event EventHandler TitleChanged;

        public Tab(string url)
        {
            InitializeComponent();
            WebView.Location = new Point(0, 35);
            WebView.Size = new Size(this.Width, this.Height - 35);
            WebView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            WebView.Source = new Uri(url);

            WebView.CoreWebView2InitializationCompleted += (s, e) =>
            {
                if (e.IsSuccess) { WebView.CoreWebView2.DocumentTitleChanged += CoreWebView2_DocumentTitleChanged; }
            };
        }

        private void CoreWebView2_DocumentTitleChanged(object sender, object e)
        {
            string title = WebView.CoreWebView2.DocumentTitle;
            TabTitle = string.IsNullOrWhiteSpace(title) ? "New Tab" : title;
            TitleChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
