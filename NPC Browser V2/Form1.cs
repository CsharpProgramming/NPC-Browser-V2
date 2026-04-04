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
    }
}
