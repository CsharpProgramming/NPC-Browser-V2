using System.Runtime.InteropServices;

namespace NPC_Browser_V2
{
    public partial class Form1 : Form
    {
        SimpleTabs tabs = new SimpleTabs();

        public Form1()
        {
            InitializeComponent();

            Controls.Add(tabs);
            tabs.AddTab("Home", new Label() { Text = "Home Page", TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White}); 
        }

        protected override CreateParams CreateParams
        {
            get {
                var cp = base.CreateParams;
                cp.Style |= 0x00040000; // WS_SIZEBOX: windows resize funtionality
                return cp;
            }
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int darkMode = 1;
            DwmSetWindowAttribute(Handle, 20, ref darkMode, sizeof(int));
        }
    }
}
