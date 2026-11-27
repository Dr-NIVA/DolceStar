using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Users
{
    public partial class Login : Form
    {
        public bool IsAdmin { get; private set; }
        public int UserId { get; private set; }

        private readonly bool _checkAdmin;

        public Login(bool checkAdmin = false)
        {
            InitializeComponent();
            _checkAdmin = checkAdmin;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Por favor introduzca un nombre de usuario.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Por favor introduzca una contraseña.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnAcept_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            var userQuery = new UserService();
            if (_checkAdmin)
            {
                //check admin
                var user = await userQuery.LogInAsync(txtUsername.Text, txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Conexión fallida, verifique su conexión a internet o contacte al administrador.", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                if (user.Id == -1)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (user.Admin)
                {
                    IsAdmin = true;
                    UserId = user.Id;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Acceso denegado. Se requieren privilegios de administrador.", "Error de Autorización", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                //login only
                var user = await userQuery.LogInAsync(txtUsername.Text, txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Conexión fallida, verifique su conexión a internet o contacte al administrador.", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (user.Id == -1)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UserId = user.Id;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private async void Login_Load(object sender, EventArgs e)
        {
            var useConfig = new ConfigurationService();
            var config = await useConfig.GetAsync();
            var img = new DolceFramesService().GetDolceImg(config.Logo);
            pbLogo.Image = img;
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '\r')
            {
                btnAcept.PerformClick();
            }
        }
    }
}
