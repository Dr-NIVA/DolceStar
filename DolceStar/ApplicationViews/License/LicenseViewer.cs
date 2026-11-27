using DolceStar.Domain.Dtos;
using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.License
{
    public partial class LicenseViewer : Form
    {
        public LicenseViewer()
        {
            InitializeComponent();
        }

        private async void LicenseViewer_Load(object sender, EventArgs e)
        {
            var query = new LicenseService();
            var res = await query.GetLicenseInfoAsync();

            if (res == null)
            {
                MessageBox.Show("No se pudo obtener la información de la licencia.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (res.LicenseId == "")
            {
                lblTitulo.Text = "AGREGAR LICENCIA";
                btnRefresh.Visible = false;
                return;
            }

            btnAcept.Visible = false;
            txtLicense.Text = res.LicenseId;
            txtClient.Text = res.ClientId;

            txtLicense.ReadOnly = txtClient.ReadOnly = true;

            int daysLeft = (res.ExpirationDate - DateTime.Now).Days;

            txtDays.Text = daysLeft > 1 ? $"{daysLeft} días" : $"{daysLeft} día";
            txtExpDate.Text = res.ExpirationDate.ToString("D");

        }

        

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            var query = new LicenseService();
            var res = await query.RequestLicenseStatusAsync(new RequestLicenseDto
            {
                LicenseId = txtLicense.Text,
                ClientId = txtClient.Text
            });

            if (res.ExpirationDate == DateTime.MinValue)
            {
                MessageBox.Show($"Error al validar la licencia: {res.ErrorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt.Text = res.ErrorMessage;
                return;
            }

            var licenseRes = await query.UpdateLicenseInfoAsync(new Domain.License
            {
                LicenseId = txtLicense.Text,
                ClientId = txtClient.Text,
                ExpirationDate = res.ExpirationDate,
                Active = res.isActive
            });

            switch (licenseRes)
            {
                case 1:
                    MessageBox.Show("Licencia agregada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case -2:
                case -1:
                    MessageBox.Show("Error al registrar la licencia. Intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                default:
                    MessageBox.Show("Ocurrió un error al agregar la licencia.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private async void btnAcept_Click(object sender, EventArgs e)
        {
            if (txtLicense.Text == "" || txtClient.Text == "")
            {
                MessageBox.Show("Por favor, complete ambos campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var query = new LicenseService();
            var res = await query.RequestLicenseStatusAsync(new RequestLicenseDto
            {
                LicenseId = txtLicense.Text,
                ClientId = txtClient.Text
            });

            if (res.ErrorMessage != null && res.ExpirationDate == DateTime.MinValue)
            {
                MessageBox.Show($"Error al validar la licencia: {res.ErrorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt.Text = res.ErrorMessage;
                return;
            }

            var licenseRes = await query.AddLicenseInfoAsync(new Domain.License
            {
                LicenseId = txtLicense.Text,
                ClientId = txtClient.Text,
                ExpirationDate = res.ExpirationDate,
                Active = res.isActive
            });

            switch (licenseRes)
            {
                case 1:
                    MessageBox.Show("Licencia agregada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    break;

                case -2:
                case -1:
                    MessageBox.Show("Error al registrar la licencia. Intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                default:
                    MessageBox.Show("Ocurrió un error al agregar la licencia.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var dRes = MessageBox.Show("¿Está seguro de que desea eliminar la licencia? Esta acción no se puede deshacer.", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dRes == DialogResult.Yes)
            {
                var query = new LicenseService();
                var res = await query.DeleteLicenseInfoAsync(txtLicense.Text, txtClient.Text);
            }
        }
    }
}

