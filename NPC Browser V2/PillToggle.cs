using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NPC_Browser_V2
{
    public class PillToggle : Control
    {
        private readonly string[] _options;
        private int _selected = 0;

        public int Selected => _selected;
        public string SelectedText => _options[_selected];
        public event EventHandler SelectionChanged;

        private Color TrackColor = Color.FromArgb(38, 38, 42);
        private Color ThumbColor = Color.FromArgb(65, 65, 75);
        private Color TextActive = Color.FromArgb(220, 220, 225);
        private Color TextInactive = Color.FromArgb(100, 100, 112);
        private Color BorderColor = Color.FromArgb(58, 58, 68);

        public PillToggle(params string[] options)
        {
            _options = options;
            Height = 34;
            Width = options.Length * 100;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;

            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            MouseClick += (s, e) =>
            {
                int slotW = Width / _options.Length;
                int clicked = e.X / slotW;
                if (clicked >= 0 && clicked < _options.Length && clicked != _selected)
                {
                    _selected = clicked;
                    Invalidate();
                    SelectionChanged?.Invoke(this, EventArgs.Empty);
                }
            };
        }

        public void SetSelected(int index)
        {
            if (index < 0 || index >= _options.Length) return;
            _selected = index;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = ClientRectangle;
            rect.Inflate(-1, -1);
            int radius = rect.Height / 2;
            int slotW = rect.Width / _options.Length;

            // Track background
            using (var path = RoundedPath(rect, radius))
            {
                using (var brush = new SolidBrush(TrackColor))
                    g.FillPath(brush, path);
                using (var pen = new Pen(BorderColor, 1f))
                    g.DrawPath(pen, path);
            }

            // Active thumb
            int thumbPad = 3;
            var thumbRect = new Rectangle(
                rect.X + _selected * slotW + thumbPad,
                rect.Y + thumbPad,
                slotW - thumbPad * 2,
                rect.Height - thumbPad * 2);

            using (var path = RoundedPath(thumbRect, thumbRect.Height / 2))
            using (var brush = new SolidBrush(ThumbColor))
                g.FillPath(brush, path);

            // Labels
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i < _options.Length; i++)
                {
                    var labelRect = new RectangleF(rect.X + i * slotW, rect.Y, slotW, rect.Height);
                    bool active = i == _selected;

                    using (var brush = new SolidBrush(active ? TextActive : TextInactive))
                    using (var font = new Font("Segoe UI Semibold", 8.5f, active ? FontStyle.Bold : FontStyle.Regular))
                        g.DrawString(_options[i], font, brush, labelRect, sf);
                }
            }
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
    }
}