using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Users
{
    public partial class UserManager : Form
    {
        private int _userId;

        public UserManager(int userId)
        {
            InitializeComponent();
            _userId = userId;
            dgvUsers = new DolceFramesService().DolceGridView(dgvUsers);
        }

        private async void UserManager_Load(object sender, EventArgs e)
        {
            await LoadUsers();
        }

        private async Task LoadUsers()
        {
            dgvUsers.Rows.Clear();

            var users = await new UserService().GetAllAsync();
            if (users == null)
            {
                MessageBox.Show("Error al cargar usuarios.\nReevisa la conexión a la red y vuelve a intentarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var user in users)
            {
                string[] row = new string[]
                {
                    user.Id.ToString(),
                    user.Name,
                    user.Cellphone,
                    user.References,
                    user.Username,
                    user.Password,
                    user.Admin ? "Administrador" : "Sin rango",
                    !user.Deleted ? "Activo" : "Inactivo"
                };
                dgvUsers.Rows.Add(row);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            new UserForm(null, _userId).ShowDialog();
            await LoadUsers();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                var userId = int.Parse(dgvUsers.SelectedRows[0].Cells[0].Value.ToString());
                var user = await new UserService().GetByIdAsync(userId);
                new UserForm(user, _userId).ShowDialog();
                await LoadUsers();
            }
        }

        private async void btnDisable_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                var dRes = MessageBox.Show("¿Está seguro de que desea deshabilitar este usuario?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    var res = await new UserService().DeleteAsync(int.Parse(dgvUsers.SelectedRows[0].Cells[0].Value.ToString()), _userId);
                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Error al deshabilitar usuario.\nReevisa la conexión a la red y vuelve a intentarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case -2:
                            MessageBox.Show("El usuario no existe o ya ha sido deshabilitado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 1:
                            MessageBox.Show("Usuario deshabilitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                    }
                    await LoadUsers();
                }
            }
        }
    }
}
