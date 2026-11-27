using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Configuration
{
    public partial class DolceConfig : Form
    {
        private readonly Domain.Configuration _config;
        private readonly bool _isNewConfig;
        private string _logo;
        private string _printer;
         
        public DolceConfig(Domain.Configuration config)
        {
            if (config != null)
            {
                _config = config;
                _isNewConfig = false;
            }
            else
            {
                _isNewConfig = true;
            }
            InitializeComponent();
        }

        private void DolceConfig_Load(object sender, EventArgs e)
        {
            if (!_isNewConfig)
            {
                txtBusinessName.Text = _config.BusinessName;
                txtRfc.Text = _config.RFC;
                txtCellphone.Text = _config.Cellphone;
                txtPhone.Text = _config.Phone;
                txtState.Text = _config.State;
                txtCity.Text = _config.City;
                txtNeighborhood.Text = _config.Neighborhood;
                txtStreat.Text = _config.Streat;
                txtNumExt.Text = _config.NumExt;
                txtNumInt.Text = _config.NumInt;
                txtCp.Text = _config.CP.ToString();
                pbLogo.Image = new DolceFramesService().GetDolceImg(_config.Logo);
                txtPrinter.Text = _config.TicketPrinter;
            }
        }

        private void btnCancell_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddImg_Click(object sender, EventArgs e)
        {
            btnAddImg.Enabled = false;
            try
            { 
                var t = new Thread(() =>
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "Archivos png|*.png|Archivos jpg|*.jpg| Archivos jpeg|*.jpeg";
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        if (!string.IsNullOrEmpty(openFileDialog.FileName))
                        {
                            try
                            {
                                byte[] imageArray = File.ReadAllBytes(openFileDialog.FileName);
                                string img = Convert.ToBase64String(imageArray);

                                _logo = img;

                                pbLogo.Image = new DolceFramesService().GetDolceImg(img);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                    }
                });

                t.SetApartmentState(ApartmentState.STA);
                t.Start();
                t.Join();
            }
            catch { }
            btnAddImg.Enabled = true;
        }

        private bool FullConfigLoaded()
        {
            if (string.IsNullOrEmpty(txtBusinessName.Text))
            {
                MessageBox.Show("El nombre de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtRfc.Text))
            {
                MessageBox.Show("El RFC de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtCellphone.Text))
            {
                MessageBox.Show("El celular de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtState.Text))
            {
                MessageBox.Show("El nombre del estado de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtCity.Text))
            {
                MessageBox.Show("El nombre de la ciudad de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtNeighborhood.Text))
            {
                MessageBox.Show("El nombre de la colonia de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtStreat.Text))
            {
                MessageBox.Show("El nombre de la calle de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtNumExt.Text))
            {
                MessageBox.Show("El número exterior de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtCp.Text))
            {
                MessageBox.Show("El código postal de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(_logo))
            {
                MessageBox.Show("El logo de la empresa es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtPrinter.Text))
            {
                MessageBox.Show("La impresora de tickets es obligatorio.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private async void btnAcept_Click(object sender, EventArgs e)
        {
            btnAcept.Enabled = false;
            if (!FullConfigLoaded())
            {
                btnAcept.Enabled = true;
                return;
            }

            if (_isNewConfig)
            {

                var dRes = MessageBox.Show("¿Desea guardar los datos de la empresa?", "Guardar empresa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes != DialogResult.Yes)
                {
                    btnAcept.Enabled = true;
                    return;
                }

                //-- Create Model --//
                Domain.Configuration model = new Domain.Configuration();

                model.BusinessName = txtBusinessName.Text.Trim();
                model.RFC = txtRfc.Text.Trim();
                model.Cellphone = txtCellphone.Text.Trim();
                model.Phone = txtPhone.Text.Trim();

                model.State = txtState.Text.Trim();
                model.City = txtCity.Text.Trim();
                model.Neighborhood = txtNeighborhood.Text.Trim();
                model.Streat = txtStreat.Text.Trim();
                model.NumExt = txtNumExt.Text.Trim();
                model.NumInt = txtNumInt.Text.Trim();
                model.CP = txtCp.Text.Trim();

                model.Logo = _logo;
                model.TicketPrinter = txtPrinter.Text;

                //-- Saving company in database --//

                var service = new ConfigurationService();
                var res = await service.CreateAsync(model);

                switch (res)
                {
                    case -1:
                        MessageBox.Show("Ocurrió un error al guardar la empresa, verifique su conexión con internet.", "Error de guardado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnAcept.Enabled = true;
                        return;

                    case -2:
                        MessageBox.Show("Ocurrió un error al guardar la empresa, intente nuevamente.", "Error de guardado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnAcept.Enabled = true;
                        return;

                    default:
                        MessageBox.Show("La empresa se guardó correctamente en la base de datos.", "Empresa guardada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                        return;
                }
            }
            else
            {
                var dRes = MessageBox.Show("¿Desea modificar los datos de la empresa?", "Modificar empresa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes != DialogResult.Yes)
                {
                    btnAcept.Enabled = true;
                    return;
                }

                //-- Create Model --//
                Domain.Configuration model = new Domain.Configuration();

                model.Id = _config.Id;

                model.BusinessName = txtBusinessName.Text.Trim();
                model.RFC = txtRfc.Text.Trim();
                model.Cellphone = txtCellphone.Text.Trim();
                model.Phone = txtPhone.Text.Trim();

                model.State = txtState.Text.Trim();
                model.City = txtCity.Text.Trim();
                model.Neighborhood = txtNeighborhood.Text.Trim();
                model.Streat = txtStreat.Text.Trim();
                model.NumExt = txtNumExt.Text.Trim();
                model.NumInt = txtNumInt.Text.Trim();
                model.CP = txtCp.Text.Trim();

                model.Logo = _logo;
                model.TicketPrinter = txtPrinter.Text;

                //-- Modify company --//
                var service = new ConfigurationService();
                var res = await service.UpdateAsync(model);

                switch (res)
                {
                    case -1:
                        MessageBox.Show("Ocurrió un error al modificar la empresa, verifique su conexión con internet.", "Error de modificar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnAcept.Enabled = true;
                        return;

                    case -2:
                        MessageBox.Show("Ocurrió un error al modificar la empresa, intente nuevamente.", "Error de modificar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnAcept.Enabled = true;
                        return;

                    case -3:
                        MessageBox.Show("No existe empresa a modificar.", "Error de modificar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnAcept.Enabled = true;
                        return;

                    default:
                        MessageBox.Show("La empresa se modificó correctamente en la base de datos.", "Empresa modificada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                        return;
                }
            }
        }

        private void btnAddPrinter_Click(object sender, EventArgs e)
        {
            btnAddPrinter.Enabled = false;
            var printDialog = new PrintDialog();
            printDialog.ShowDialog();
            _printer = printDialog.PrinterSettings.PrinterName;
            txtPrinter.Text = _printer;
            btnAddPrinter.Enabled = true;
        }
    }
}
