namespace NPC_Browser_V2
{
    partial class Tab
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            URLbar = new Panel();
            WebView = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)WebView).BeginInit();
            SuspendLayout();
            // 
            // URLbar
            // 
            URLbar.Location = new Point(0, 0);
            URLbar.Name = "URLbar";
            URLbar.Size = new Size(800, 30);
            URLbar.TabIndex = 3;
            URLbar.Dock = System.Windows.Forms.DockStyle.Top;
            URLbar.Height = 42;
            // 
            // WebView
            // 
            WebView.AllowExternalDrop = true;
            WebView.CreationProperties = null;
            WebView.DefaultBackgroundColor = Color.White;
            WebView.Name = "WebView";
            WebView.Dock = System.Windows.Forms.DockStyle.Fill;
            WebView.Source = new Uri("https://youtube.com/@csharpprogramming", UriKind.Absolute);
            WebView.TabIndex = 2;
            WebView.ZoomFactor = 1D;
            // 
            // Tab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(WebView);
            Controls.Add(URLbar);
            Name = "Tab";
            Size = new Size(800, 450);
            ((System.ComponentModel.ISupportInitialize)WebView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel URLbar;
        private Microsoft.Web.WebView2.WinForms.WebView2 WebView;
    }
}
