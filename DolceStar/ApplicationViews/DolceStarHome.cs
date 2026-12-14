using DolceStar.ApplicationViews.Products;
using DolceStar.ApplicationViews.Users;
using DolceStar.Domain;
using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews
{
    public partial class DolceStarHome : Form
    {
        private bool _LoginStatus = false;
        private User _user = new User();
        public DolceStarHome()
        {
            InitializeComponent();
        }

        private async void DolceStarHome_Load(object sender, EventArgs e)
        {
            if (!_LoginStatus)
            {
                var loginForm = new Login();

                var result = loginForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    _LoginStatus = true;
                    _user = await new UserService().GetByIdAsync(loginForm.UserId);
                }
                else
                {
                    this.Close();
                    return;
                }
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            if (_user.Admin)
            {
                var objACSelector = new AddOnCategorySelector();
                objACSelector.ShowDialog();

                if (objACSelector.CategorySelected)
                {
                    new CategoryManager(_user.Id).ShowDialog();
                }

                if (objACSelector.AddOnSelected)
                {
                    new AddOnManager(_user.Id).ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("No tienes permisos para acceder a esta sección.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHumanResources_Click(object sender, EventArgs e)
        {
            new UserManager(_user.Id).ShowDialog();
        }
    }
}
