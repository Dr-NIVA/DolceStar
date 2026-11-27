namespace DolceStar.ApplicationViews.Products
{
    public partial class AddOnCategorySelector : Form
    {
        public bool CategorySelected { get; private set; } = false;
        public bool AddOnSelected { get; private set; } = false;

        public AddOnCategorySelector()
        {
            InitializeComponent();
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            CategorySelected = true;
            Close();
        }

        private void btnAddOn_Click(object sender, EventArgs e)
        {
            AddOnSelected = true;
            Close();
        }
    }
}
