using DolceStar.Domain;
using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Products
{
    public partial class AddOnForm : Form
    {
        private AddOn _addOn = new AddOn();
        private readonly bool _isUpdate = false;

        public AddOnForm(AddOn? addon)
        {
            InitializeComponent();
            if (addon != null)
            {
                lblTitle.Text = "ACTUALIZAR ADICIONAL";
                txtName.Text = addon.Name;
                txtPrice.Text = addon.Price.ToString("C");
                _addOn = addon;
                _isUpdate = true;
                btnActivate.Visible = _addOn.Deleted;
            }
        }

        private async void btnAcept_Click(object sender, EventArgs e)
        {
            //-- Validate fields --//
            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                MessageBox.Show("El nombre es un campo obligatorio.", "Campo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtPrice.Text.Trim()))
            {
                MessageBox.Show("El precio es un campo obligatorio.", "Campo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out var price))
            {
                MessageBox.Show("El precio debe ser un número válido.", "Campo inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //-- Set AddOn properties --//
            _addOn.Name = txtName.Text.Trim();
            _addOn.Price = price;
            _addOn.UpdatedAt = DateTime.Now;

            if (_isUpdate)
            {
                var dr = MessageBox.Show("¿Desea actualizar el adicional?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    var res = await new ProductService().UpdateAddOnAsync(_addOn);
                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Ocurrió un error al actualizar el adicional.\nRevisa la conexión con a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                        case -2:
                            MessageBox.Show("Ocurrió un error al actualizar el adicional.\nIntenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                        case -3:
                            MessageBox.Show("El adicional que intentas actualizar no existe.\nIntenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                        default:
                            MessageBox.Show("Adicional actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Close();
                            break;
                    }
                }
            }
            else
            {
                var dr = MessageBox.Show("¿Desea registrar un nuevo adicional?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    _addOn.CreatedAt = DateTime.Now;
                    var res = await new ProductService().CreateAddOnAsync(_addOn);
                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Ocurrió un error al registrar el adicional.\nRevisa la conexión con a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case -2:
                            MessageBox.Show("Ocurrió un error al registrar el adicional.\nIntenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        default:
                            MessageBox.Show("Adicional registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Close();
                            break;
                    }
                }
            }
        }

        private void btnCancell_Click(object sender, EventArgs e)
        {
            var dr = MessageBox.Show("¿Desea cancelar la operación?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Close();
            }
        }

        private async void btnActivate_Click(object sender, EventArgs e)
        {
            var dr = MessageBox.Show("¿Desea activar el adicional?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                _addOn.Deleted = false;
                _addOn.UpdatedAt = DateTime.Now;
                var res = await new ProductService().UpdateAddOnAsync(_addOn);
                switch (res)
                {
                    case -1:
                        MessageBox.Show("Ocurrió un error al actualizar el adicional.\nRevisa la conexión con a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;

                    case -2:
                        MessageBox.Show("Ocurrió un error al actualizar el adicional.\nIntenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;

                    case -3:
                        MessageBox.Show("El adicional que intentas actualizar no existe.\nIntenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;

                    default:
                        MessageBox.Show("Adicional actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                        break;
                }
            }
        }
    }
}
