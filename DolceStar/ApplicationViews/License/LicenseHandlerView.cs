using DolceStar.Domain.Dtos;
using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.License
{
    public partial class LicenseHandlerView : Form
    {
        private bool _canClose = false;
        private readonly LicenseService _service = new LicenseService();
        public LicenseHandlerView()
        {
            InitializeComponent();
        }

        private async void LicenseHandlerView_Load(object sender, EventArgs e)
        {

            var localRes = await _service.GetLicenseInfoAsync();
            if (localRes == null || localRes.LicenseId == "")
            {
                var dres = MessageBox.Show("No se encontró información de licencia en el sistema. Desea agregar una licencia?.", "Falta de licencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dres == DialogResult.Yes)
                {
                    new LicenseViewer().ShowDialog();
                    localRes = await _service.GetLicenseInfoAsync();
                }
                else
                {
                    _canClose = true;
                    Dispose();
                    return;
                }
            }

            var serverRes = await _service.RequestLicenseStatusAsync(new RequestLicenseDto
            {
                ClientId = localRes.ClientId,
                LicenseId = localRes.LicenseId,
            });

            if (serverRes.ExpirationDate == DateTime.MinValue)
            {
                MessageBox.Show($"Error al realizar petición. Si el error perciste muestre el mensaje de error al ingeniero.\nError: {serverRes.ErrorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                localRes.Active = false;
                await _service.UpdateLicenseInfoAsync(localRes);
                _canClose = true;
                Close();
            }

            if (serverRes.ExpirationDate.Date == DateTime.Now.Date)
            {
                MessageBox.Show("La licencia expira en hoy, favor de cubiri el pago de la licencia para no interrumpir las actividades del sistema.", "Aviso importante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (serverRes.ExpirationDate.Date < DateTime.Now.Date)
            {
                MessageBox.Show("La licencia ha expirado, es necesario cubir el pago para operar el sistema con normalidad.", "Suspensión temporal", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            if (localRes.ExpirationDate.Date != serverRes.ExpirationDate.Date)
            {
                localRes.ExpirationDate = serverRes.ExpirationDate;
            }

            if (localRes.Active != serverRes.isActive)
            {
                localRes.Active = serverRes.isActive;
            }

            var res = await _service.UpdateLicenseInfoAsync(localRes);

            if (res == 1)
            {
                _canClose = true;
                Close();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al actualizar la licencia", "Error de licencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            _canClose = true;
        }

        private void LicenseHandlerView_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = !_canClose;
        }
    }
}
