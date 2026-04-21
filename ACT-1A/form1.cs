namespace ACT_1A
{
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
            this.Resize += form1_Resize; // Subscribe to Resize event
        }

        private void form1_Load(object sender, EventArgs e)
        {
            // Set initial Dock properties for panels
            panel1.Dock = DockStyle.Right;
            panel2.Dock = DockStyle.Left;
        }

        private void form1_Resize(object sender, EventArgs e)
        {
            // Adjust controls dynamically if needed
            panel1.Width = this.ClientSize.Width / 2;
            panel2.Width = this.ClientSize.Width / 2;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
            this.Hide();
        }
    }
}
