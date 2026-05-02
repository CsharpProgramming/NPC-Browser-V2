using System.Drawing;
using System.Windows.Forms;

namespace NPC_Browser_V2
{
    public partial class ApiKeyForm : Form
    {
        public ApiKeyForm()
        {
            Text = "Settings";
            Width = 440;
            Height = 220;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.AppBackground;

            var label = new Label
            {
                Text = "Groq API Key",
                Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                Location = new Point(24, 28),
                AutoSize = true
            };

            var input = new TextBox
            {
                Text = ApiKeyStore.Key,
                Font = new Font("Segoe UI", 9),
                ForeColor = Theme.TextPrimary,
                BackColor = Theme.SurfaceRaised,
                BorderStyle = BorderStyle.None,
                Location = new Point(24, 54),
                Width = 384,
                Height = 32,
                UseSystemPasswordChar = true
            };

            // Wrap input in a panel to fake a nice border
            var inputBox = new Panel
            {
                Location = new Point(24, 50),
                Width = 384,
                Height = 34,
                BackColor = Theme.SurfaceRaised
            };
            inputBox.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.BorderStrong, 1f))
                    e.Graphics.DrawRectangle(pen, 0, 0, inputBox.Width - 1, inputBox.Height - 1);
            };
            input.Location = new Point(8, 7);
            input.Width = inputBox.Width - 16;
            inputBox.Controls.Add(input);

            var showBtn = new CheckBox
            {
                Text = "Show key",
                ForeColor = Theme.TextSecondary,
                Font = new Font("Segoe UI", 8),
                Location = new Point(24, 96),
                AutoSize = true
            };
            showBtn.CheckedChanged += (s, e) =>
                input.UseSystemPasswordChar = !showBtn.Checked;

            var saveBtn = new Button
            {
                Text = "Save",
                Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                BackColor = Theme.SurfaceRaised,
                FlatStyle = FlatStyle.Flat,
                Width = 120,
                Height = 34,
                Cursor = Cursors.Hand
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.FlatAppearance.MouseOverBackColor = Theme.SurfaceOverlay;
            saveBtn.FlatAppearance.MouseDownBackColor = Theme.BorderSubtle;
            saveBtn.Region = RoundedRegion(new Rectangle(0, 0, saveBtn.Width, saveBtn.Height), 17);
            saveBtn.Click += (s, e) =>
            {
                ApiKeyStore.Key = input.Text.Trim();
                ApiKeyStore.Save();
                Close();
            };
            saveBtn.Location = new Point((ClientSize.Width - saveBtn.Width) / 2, 130);

            Controls.Add(label);
            Controls.Add(inputBox);
            Controls.Add(showBtn);
            Controls.Add(saveBtn);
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