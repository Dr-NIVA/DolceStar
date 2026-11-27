using DolceStar.Domain;
using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Users
{
    public partial class UserForm : Form
    {
        private User _user = new User();
        private readonly int _adminId;
        private bool _isUpdate = false;
        private UserService _service = new UserService();

        public UserForm(User user, int userId)
        {
            InitializeComponent();
            if (user != null)
            {
                _user = user;
                _adminId = userId;
                FillUser();
            }
        }

        private async void btnAceptar_Click(object sender, EventArgs e)
        {
            btnAccept.Enabled = false;
            if (Validate())
            {
                if (_isUpdate)
                {
                    DialogResult uRes = MessageBox.Show("¿Desea modificar al usuario con los permisos seleccionados?", "Modificar usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (uRes == DialogResult.Yes)
                    {
                        _user.AddDate = DateTime.Now;
                        var dbRes = await _service.UpdateAsync(_user);
                        switch (dbRes)
                        {
                            case -1: //UsernameBusy
                                MessageBox.Show("Ya existe un usuario con ese nombre de usuario.\nEs necesario seleccionar otro usuario.", "Usuario ocupado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                btnAccept.Enabled = true;
                                txtUsername.Focus();
                                return;

                            case -2: //CellphoneBusy
                                MessageBox.Show("Ya existe un usuario con ese celular.\nSe recomienda revisar el número, si es correcto verifique si existe un usuario eliminado con ese mismo número.", "Celular ocupado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                btnAccept.Enabled = true;
                                txtCellphone.Focus();
                                return;

                            case -3:
                                MessageBox.Show("El usuario no se pudo modificar.\nIntente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                btnAccept.Enabled = true;
                                return;
                        }

                        MessageBox.Show("Se modificó el usuario correctamente en la base de datos.", "Modificación de usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Dispose();
                    }
                }
                else
                {
                    DialogResult res = MessageBox.Show("¿Desea dar de alta al usuario con los permisos seleccionados?", "Registrar usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (res == DialogResult.Yes)
                    {
                        _user.AddDate = DateTime.Now;
                        var dbRes = await _service.CreateAsync(_user);
                        switch (dbRes)
                        {
                            case -1: //UsernameBusy
                                MessageBox.Show("Ya existe un usuario con ese nombre de usuario.\nEs necesario seleccionar otro usuario.", "Usuario ocupado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                btnAccept.Enabled = true;
                                txtUsername.Focus();
                                return;

                            case -2: //CellphoneBusy
                                MessageBox.Show("Ya existe un usuario con ese celular.\nSe recomienda revisar el número, si es correcto verifique si existe un usuario eliminado con ese mismo número.", "Celular ocupado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                btnAccept.Enabled = true;
                                txtCellphone.Focus();
                                return;
                        }

                        MessageBox.Show("Se registró el usuario correctamente en la base de datos.", "Registro de usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Dispose();
                    }
                }
            }
        }

        private new bool Validate()
        {
            //Name
            if (txtName.Text.Trim().Length == 0)
            {
                MessageBox.Show("El campo nombre no puede estar vacío.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAccept.Enabled = true;
                txtName.Focus();
                return false;
            }
            _user.Name = txtName.Text.Trim();

            //Cellphone
            if (txtCellphone.Text.Trim().Length == 0)
            {
                MessageBox.Show("El campo celular no puede estar vacío.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAccept.Enabled = true;
                txtCellphone.Focus();
                return false;
            }
            long aux;
            if (!long.TryParse(txtCellphone.Text.Trim(), out aux))
            {
                MessageBox.Show("El campo celular solo acepta valores numéricos.", "Dato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAccept.Enabled = true;
                txtCellphone.Focus();
                return false;
            }
            _user.Cellphone = txtCellphone.Text.Trim();

            //References
            if (string.IsNullOrEmpty(txtReferences.Text))
            {
                MessageBox.Show("El campo referencia no puede estar vacío.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAccept.Enabled = true;
                txtReferences.Focus();
            }
            _user.References = txtReferences.Text;

            //Username
            if (txtUsername.Text.Trim().Length == 0)
            {
                MessageBox.Show("El campo usuario no puede estar vacío.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAccept.Enabled = true;
                txtUsername.Focus();
                return false;
            }
            _user.Username = txtUsername.Text.Trim();

            //Password
            if (txtPassword.Text.Trim().Length == 0 || txtPasswordConfirm.Text.Trim().Length == 0)
            {
                MessageBox.Show("Los campos de contraseña no pueden estar vacíos.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAccept.Enabled = true;
                txtPassword.Focus();
                return false;
            }
            if (!txtPassword.Text.Trim().Equals(txtPasswordConfirm.Text.Trim()))
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Contraseña no coincide", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnAccept.Enabled = true;
                txtPassword.Focus();
                return false;
            }
            _user.Password = txtPassword.Text.Trim();

            //Privileges
            _user.Admin = chkAdmin.Checked;

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("¿Desea cerrar el formulario?", "Cerrar formulario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Dispose();
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("¿Desea limpiar las cajas de texto del formulario?", "Limpiar formulario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                //Data
                txtName.Text = "";
                txtCellphone.Text = "";
                txtReferences.Text = "";
                txtUsername.Text = "";
                txtPassword.Text = "";
                txtPasswordConfirm.Text = "";

                //Privileges
                chkAdmin.Checked = false;
            }
        }

        private void txtCellphone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if (e.KeyChar == '\r')
            {
                txtReferences.Focus();
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                txtCellphone.Focus();
            }
        }

        private void txtReferences_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                txtUsername.Focus();
            }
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
            if (e.KeyChar == '\r')
            {
                txtPasswordConfirm.Focus();
            }
        }

        private void FillUser()
        {
            Text = "Actualizar usuario";
            lblTitle.Text = "MODIFICAR USUARIO";
            txtName.Text = _user.Name;
            txtCellphone.Text = _user.Cellphone;
            txtReferences.Text = _user.References;
            txtUsername.Text = _user.Username;
            txtPasswordConfirm.Text = txtPassword.Text = _user.Password;
            chkAdmin.Checked = _user.Admin;
            _isUpdate = true;
            btnActivate.Visible = true;
        }

        private async void btnActivate_Click(object sender, EventArgs e)
        {
            var mbRes = MessageBox.Show("¿Desea reactivar el usuario?", "Reactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (mbRes == DialogResult.Yes)
            {
                var res = await _service.ActiveAsync(_user.Id, _adminId);
                switch (res)
                {
                    case -1:
                        MessageBox.Show("El usuario no se pudo reactivar por temas de conexión.\nPor favor revisa que la computadora tenga conexión a la red.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    case -2:
                        MessageBox.Show("Error al reactivar usuario, intenta de nuevo.", "Error al reactivar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    case 1:
                        MessageBox.Show("El usuario se reactivó correctamente.", "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                        break;
                }
            }
        }
    }
}
