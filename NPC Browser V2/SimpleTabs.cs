using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

public class SimpleTabs : Panel
{
    private FlowLayoutPanel tabBar = new FlowLayoutPanel();
    private Panel contentPanel = new Panel();
    private List<TabItem> tabs = new List<TabItem>();
    private TabItem activeTab = null;

    public Color TabBackColor = Color.FromArgb(45, 45, 48);
    public Color TabHoverColor = Color.FromArgb(62, 62, 66);
    public Color TabActiveColor = Color.FromArgb(70, 70, 75);
    public Color TabActiveBorder = Color.FromArgb(100, 100, 110);
    public Color TabBarColor = Color.FromArgb(37, 37, 40);
    public Color TabTextColor = Color.White;
    public Color TabBorderColor = Color.FromArgb(60, 60, 65);
    public int TabHeight = 36;

    public event EventHandler<TabItem> TabAdded;
    public event EventHandler<TabItem> TabClosed;
    public event EventHandler<TabItem> TabSwitched;

    public SimpleTabs()
    {
        Dock = DockStyle.Fill;

        tabBar.Dock = DockStyle.Top;
        tabBar.Height = TabHeight + 4;
        tabBar.FlowDirection = FlowDirection.LeftToRight;
        tabBar.WrapContents = false;
        tabBar.AutoScroll = false;
        tabBar.BackColor = TabBarColor;
        tabBar.Padding = new Padding(4, 0, 0, 0);

        contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = Color.FromArgb(30, 30, 30);

        Controls.Add(contentPanel);
        Controls.Add(tabBar);

        KeyDown += OnKeyDown;
        KeyPreview_Hook();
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
                e.SuppressKeyPress = true;   // prevent ding sound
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

    // ── Public API ────────────────────────────────────────────────────────────

    public void AddTab(string title, Control content)
    {
        var tab = new TabItem(title, content);
        tabs.Add(tab);

        RemoveNewTabButton();
        tab.Button = CreateTabButton(tab);
        tabBar.Controls.Add(tab.Button);
        AddNewTabButton();

        SwitchTab(tab);   // ← always activate, not just on first tab

        TabAdded?.Invoke(this, tab);
    }

    public void CloseTab(TabItem tab)
    {
        if (!tabs.Contains(tab)) return;

        int idx = tabs.IndexOf(tab);
        tabBar.Controls.Remove(tab.Button);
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

    public TabItem ActiveTab => activeTab;
    public IReadOnlyList<TabItem> Tabs => tabs.AsReadOnly();

    // ── Tab button construction ───────────────────────────────────────────────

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
            Cursor = Cursors.Hand
        };

        if (tab.Title.Length > 14)
            new ToolTip().SetToolTip(lbl, tab.Title);

        // ── 2. Close button — gray, not white ────────────────────────────────
        var close = new Label
        {
            Text = "×",
            Width = 22,
            Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Transparent,          // hidden until tab is hovered
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        Action invalidate = () => container.Invalidate();

        Action<bool> setTabHover = hov =>
        {
            isHovered = hov;
            // 2. Show as muted gray on hover — not white, not the visual focus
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

        // 1. No red circle — just slightly brighter gray on close hover
        close.MouseEnter += (s, e) =>
        {
            isCloseHovered = true;
            close.ForeColor = Color.FromArgb(220, 220, 220);  // brightens slightly, no circle
            invalidate();
        };
        close.MouseLeave += (s, e) =>
        {
            isCloseHovered = false;
            close.ForeColor = isHovered
                ? Color.FromArgb(160, 160, 160)   // back to muted gray if still on tab
                : Color.Transparent;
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

                // 3. Active tab: neutral grey rim instead of blue
                Color borderCol = (tab == activeTab) ? TabActiveBorder : TabBorderColor;
                using (var pen = new Pen(borderCol, 1f))
                    g.DrawPath(pen, path);
            }

            // 1. No circle drawn here anymore
        };

        container.Controls.Add(close);  // index 0 → docks Right first
        container.Controls.Add(lbl);    // index 1 → Fill gets remaining space

        return container;
    }

    // ── "+" new-tab button ────────────────────────────────────────────────────

    private Label _newTabBtn;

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

        _newTabBtn.Click += (s, e) => AddTab("New Tab", new Label
        {
            Text = "New Tab Content",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            BackColor = Color.Transparent
        });

        tabBar.Controls.Add(_newTabBtn);
    }

    private void RemoveNewTabButton()
    {
        if (_newTabBtn != null && tabBar.Controls.Contains(_newTabBtn))
            tabBar.Controls.Remove(_newTabBtn);
    }

    // ── Geometry helpers ──────────────────────────────────────────────────────

    private GraphicsPath RoundedTopRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();

        path.AddArc(r.X, r.Y, d, d, 180, 90);   // top-left
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);   // top-right
        path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);    // bottom (open)
        path.CloseFigure();

        return path;
    }

    // ── TabItem data class ────────────────────────────────────────────────────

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

// Small extension to stop close-click from bubbling to the tab switch handler
internal static class MouseEventArgsExt
{
    public static void Handled(this EventArgs e) { /* marker only */ }
}