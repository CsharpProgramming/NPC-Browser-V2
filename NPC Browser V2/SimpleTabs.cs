using NPC_Browser_V2;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

public class SimpleTabs : Panel
{
    private Panel tabBar = new Panel();
    private FlowLayoutPanel tabFlow = new FlowLayoutPanel();
    private Panel winControls = new Panel();
    private Panel contentPanel = new Panel();
    private List<TabItem> tabs = new List<TabItem>();
    private TabItem activeTab = null;
    private Label _newTabBtn;

    public Color TabBackColor = Color.FromArgb(45, 45, 48);
    public Color TabHoverColor = Color.FromArgb(62, 62, 66);
    public Color TabActiveColor = Color.FromArgb(70, 70, 75);
    public Color TabActiveBorder = Color.FromArgb(100, 100, 110);
    public Color TabBarColor = Color.FromArgb(32, 32, 32);
    public Color TabTextColor = Color.White;
    public Color TabBorderColor = Color.FromArgb(60, 60, 65);
    public int TabHeight = 36;

    public event EventHandler<TabItem> TabAdded;
    public event EventHandler<TabItem> TabClosed;
    public event EventHandler<TabItem> TabSwitched;

    public TabItem ActiveTab => activeTab;
    public IReadOnlyList<TabItem> Tabs => tabs.AsReadOnly();

    public SimpleTabs()
    {
        Dock = DockStyle.Fill;

        tabBar.Dock = DockStyle.Top;
        tabBar.Height = TabHeight + 4;
        tabBar.BackColor = TabBarColor;

        tabFlow.Dock = DockStyle.Fill;
        tabFlow.FlowDirection = FlowDirection.LeftToRight;
        tabFlow.WrapContents = false;
        tabFlow.AutoScroll = false;
        tabFlow.BackColor = Color.Transparent;
        tabFlow.Padding = new Padding(4, 0, 0, 0);

        winControls.Dock = DockStyle.Right;
        winControls.Width = 108;
        winControls.BackColor = Color.Transparent;

        BuildWindowControls();
        AttachDrag(tabBar);
        AttachDrag(tabFlow);

        tabBar.Controls.Add(tabFlow);
        tabBar.Controls.Add(winControls);

        contentPanel.Dock = DockStyle.Fill;

        Controls.Add(contentPanel);
        Controls.Add(tabBar);

        KeyPreview_Hook();
    }

    public void AddTab(string title, Control content)
    {
        var tab = new TabItem(title, content);
        tabs.Add(tab);

        RemoveNewTabButton();
        tab.Button = CreateTabButton(tab);
        tabFlow.Controls.Add(tab.Button);
        AddNewTabButton();

        if (content is INotifyTitleChanged notifier)
        {
            notifier.TitleChanged += (s, e) =>
            {
                tab.Title = notifier.TabTitle;

                var lbl = tab.Button.Controls.OfType<Label>()
                              .FirstOrDefault(l => l.Dock == DockStyle.Fill);
                if (lbl != null)
                {
                    lbl.Text = tab.Title;
                    new ToolTip().SetToolTip(lbl, tab.Title);
                }
            };
        }

        SwitchTab(tab);
        TabAdded?.Invoke(this, tab);
    }

    public void CloseTab(TabItem tab)
    {
        if (!tabs.Contains(tab)) return;

        int idx = tabs.IndexOf(tab);
        tabFlow.Controls.Remove(tab.Button);
        tabs.Remove(tab);

        if (activeTab == tab)
        {
            activeTab = null;
            contentPanel.Controls.Clear();
            if (tabs.Any())
                SwitchTab(tabs[Math.Min(idx, tabs.Count - 1)]);
        }

        TabClosed?.Invoke(this, tab);
    }

    public void SwitchTab(TabItem tab)
    {
        if (tab == null || !tabs.Contains(tab)) return;

        activeTab = tab;
        contentPanel.Controls.Clear();
        contentPanel.Controls.Add(tab.Content);
        tab.Content.Dock = DockStyle.Fill;

        foreach (var t in tabs)
            t.Button?.Invalidate();

        TabSwitched?.Invoke(this, tab);
    }

    private Panel CreateTabButton(TabItem tab)
    {
        var container = new Panel
        {
            Height = TabHeight,
            Width = 150,
            Margin = new Padding(3, 4, 0, 0),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };

        bool isHovered = false;
        bool isCloseHovered = false;

        var lbl = new Label
        {
            Text = tab.Title,
            ForeColor = TabTextColor,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 4, 0),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            AutoEllipsis = true,
            AutoSize = false
        };

        if (tab.Title.Length > 14)
            new ToolTip().SetToolTip(lbl, tab.Title);

        var close = new Label
        {
            Text = "×",
            Width = 22,
            Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Transparent,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        Action invalidate = () => container.Invalidate();

        Action<bool> setTabHover = hov =>
        {
            isHovered = hov;
            close.ForeColor = hov ? Color.FromArgb(160, 160, 160) : Color.Transparent;
            invalidate();
        };

        EventHandler guardedLeave = (s, e) =>
        {
            var pos = container.PointToClient(Cursor.Position);
            if (!container.ClientRectangle.Contains(pos))
                setTabHover(false);
        };

        foreach (Control c in new Control[] { container, lbl, close })
        {
            c.MouseEnter += (s, e) => setTabHover(true);
            c.MouseLeave += guardedLeave;
        }

        close.MouseEnter += (s, e) =>
        {
            isCloseHovered = true;
            close.ForeColor = Color.FromArgb(220, 220, 220);
            invalidate();
        };
        close.MouseLeave += (s, e) =>
        {
            isCloseHovered = false;
            close.ForeColor = isHovered ? Color.FromArgb(160, 160, 160) : Color.Transparent;
            invalidate();
        };

        close.Click += (s, e) => CloseTab(tab);
        lbl.Click += (s, e) => SwitchTab(tab);
        container.Click += (s, e) => SwitchTab(tab);
        container.MouseDown += (s, e) => { if (e.Button == MouseButtons.Middle) CloseTab(tab); };
        lbl.MouseDown += (s, e) => { if (e.Button == MouseButtons.Middle) CloseTab(tab); };

        container.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = container.ClientRectangle;
            rect.Inflate(-1, -1);

            Color bg = (tab == activeTab) ? TabActiveColor
                     : isHovered ? TabHoverColor
                     : TabBackColor;

            using (var path = RoundedTopRect(rect, 10))
            {
                using (var brush = new SolidBrush(bg))
                    g.FillPath(brush, path);

                using (var pen = new Pen((tab == activeTab) ? TabActiveBorder : TabBorderColor, 1f))
                    g.DrawPath(pen, path);
            }
        };

        container.Controls.Add(close);
        container.Controls.Add(lbl);

        return container;
    }

    private void AddNewTabButton()
    {
        _newTabBtn = new Label
        {
            Text = "+",
            Width = 28,
            Height = TabHeight - 6,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 160, 160),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            Margin = new Padding(6, 6, 0, 0)
        };

        _newTabBtn.MouseEnter += (s, e) => _newTabBtn.ForeColor = Color.White;
        _newTabBtn.MouseLeave += (s, e) => _newTabBtn.ForeColor = Color.FromArgb(160, 160, 160);
        var browserTab = new Tab("https://www.duckduckgo.com/");
        _newTabBtn.Click += (s, e) => AddTab("New Tab", browserTab);

        tabFlow.Controls.Add(_newTabBtn);
    }

    private void RemoveNewTabButton()
    {
        if (_newTabBtn != null && tabFlow.Controls.Contains(_newTabBtn))
            tabFlow.Controls.Remove(_newTabBtn);
    }

    private void BuildWindowControls()
    {
        winControls.Controls.Clear();

        var btnClose = MakeWinButton("×", new Font("Segoe UI", 11, FontStyle.Regular),
            hoverBg: Color.FromArgb(196, 43, 28), hoverFore: Color.White);
        btnClose.Click += (s, e) => FindForm()?.Close();

        var btnMax = MakeWinButton("□", new Font("Segoe UI", 9, FontStyle.Regular));
        btnMax.Click += (s, e) =>
        {
            var form = FindForm();
            if (form == null) return;
            form.WindowState = form.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        };

        var btnMin = MakeWinButton("−", new Font("Segoe UI", 11, FontStyle.Regular));
        btnMin.Click += (s, e) =>
        {
            var form = FindForm();
            if (form != null) form.WindowState = FormWindowState.Minimized;
        };

        winControls.Controls.Add(btnClose);
        winControls.Controls.Add(btnMax);
        winControls.Controls.Add(btnMin);

        LayoutWinButtons();
        winControls.Resize += (s, e) => LayoutWinButtons();
    }

    private void LayoutWinButtons()
    {
        int x = winControls.Width - 36;
        foreach (Control c in winControls.Controls)
        {
            c.SetBounds(x, 0, 36, winControls.Height);
            x -= 36;
        }
    }

    private Label MakeWinButton(string text, Font font, Color? hoverBg = null, Color? hoverFore = null)
    {
        var lbl = new Label
        {
            Text = text,
            Font = font,
            ForeColor = Color.FromArgb(160, 160, 160),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            Dock = DockStyle.None
        };

        Color normalFore = Color.FromArgb(160, 160, 160);
        Color litFore = hoverFore ?? Color.White;
        Color litBg = hoverBg ?? Color.FromArgb(62, 62, 66);

        lbl.MouseEnter += (s, e) => { lbl.ForeColor = litFore; lbl.BackColor = litBg; };
        lbl.MouseLeave += (s, e) => { lbl.ForeColor = normalFore; lbl.BackColor = Color.Transparent; };

        return lbl;
    }

    private void AttachDrag(Control c)
    {
        Point dragStart = Point.Empty;
        bool dragging = false;
        Size restoreSize = Size.Empty;

        c.MouseDown += (s, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            dragging = true;
            dragStart = e.Location;
        };

        c.MouseMove += (s, e) =>
        {
            if (!dragging) return;
            var form = FindForm();
            if (form == null) return;

            if (form.WindowState == FormWindowState.Maximized)
            {
                form.WindowState = FormWindowState.Normal;
                form.Location = new Point(Cursor.Position.X - restoreSize.Width / 2, Cursor.Position.Y - 10);
                dragStart = new Point(restoreSize.Width / 2, 10);
                return;
            }

            form.Location = new Point(
                form.Location.X + e.X - dragStart.X,
                form.Location.Y + e.Y - dragStart.Y);
        };

        c.MouseUp += (s, e) => dragging = false;

        c.DoubleClick += (s, e) =>
        {
            var form = FindForm();
            if (form == null) return;

            if (form.WindowState == FormWindowState.Maximized)
            {
                restoreSize = form.Size;
                form.WindowState = FormWindowState.Normal;
            }
            else
            {
                restoreSize = form.Size;
                form.WindowState = FormWindowState.Maximized;
            }
        };
    }

    private void KeyPreview_Hook()
    {
        ParentChanged += (s, e) =>
        {
            var form = FindForm();
            if (form != null)
            {
                form.KeyPreview = true;
                form.KeyDown += OnKeyDown;
            }
        };
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (!e.Control) return;

        switch (e.KeyCode)
        {
            case Keys.T:
                AddTab("New Tab", new Label
                {
                    Text = "New Tab Content",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    BackColor = Color.Transparent
                });
                e.SuppressKeyPress = true;
                e.Handled = true;
                break;

            case Keys.W:
                if (activeTab != null)
                    CloseTab(activeTab);
                e.SuppressKeyPress = true;
                e.Handled = true;
                break;
        }
    }

    private GraphicsPath RoundedTopRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();

        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
        path.CloseFigure();

        return path;
    }

    public class TabItem
    {
        public string Title;
        public Control Content;
        public Control Button;

        public TabItem(string title, Control content)
        {
            Title = title;
            Content = content;
        }
    }
}