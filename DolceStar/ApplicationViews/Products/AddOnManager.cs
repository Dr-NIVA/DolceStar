using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Products
{
    public partial class AddOnManager : Form
    {
        private int _userId;

        public AddOnManager(int userId)
        {
            _userId = userId;
            InitializeComponent();
            dgvAddOns = new DolceFramesService().DolceGridView(dgvAddOns);
        }

        private async void AddOnManager_Load(object sender, EventArgs e)
        {
            await LoadTable();
        }

        private async Task LoadTable()
        {
            var res = await new ProductService().GetAllAddOnsAsync();

            if (res == null)
            {
                MessageBox.Show("Error al obtener los adicionales.\nRevisa la conexión a la red.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (res.Count == 0)
            {
                MessageBox.Show("No hay adicionales registrados en el sistema.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dgvAddOns.Rows.Clear();
            foreach (var item in res)
            {
                var row = new string[5];
                row[0] = item.Id.ToString();
                row[1] = item.Name;
                row[2] = item.Price.ToString("C");
                row[3] = item.UpdatedAt.ToString("dd - MMM - yyyy");
                row[4] = item.Deleted ? "Desactivado" : "Activo";

                dgvAddOns.Rows.Add(row);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            new AddOnForm(null).ShowDialog();
            await LoadTable();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAddOns.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un adicional para actualizar.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var AddOn = await new ProductService().GetAddOnByIdAsync(int.Parse(dgvAddOns.SelectedRows[0].Cells[0].Value.ToString()));

            if (AddOn == null)
            {
                MessageBox.Show("El adicional seleccionado no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (AddOn.Id == -1)
            {
                MessageBox.Show("Error al obtener el adicional seleccionado.\nRevisa la conexión a la red.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            new AddOnForm(AddOn).ShowDialog();
            await LoadTable();
        }

        private async void btnDisable_Click(object sender, EventArgs e)
        {
            if (dgvAddOns.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un adicional para desactivar.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dr = MessageBox.Show("¿Desea desactivar el adicional seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                var res = await new ProductService().DeleteAddOnAsync(int.Parse(dgvAddOns.SelectedRows[0].Cells[0].Value.ToString()), _userId);
                switch (res)
                {
                    case -1:
                        MessageBox.Show("Ocurrió un error al desactivar el adicional.\nRevisa la conexión con a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2:
                        MessageBox.Show("Ocurrió un error al desactivar el adicional.\nIntenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show("El adicional ha sido desactivado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }

                await LoadTable();
            }
        }
    }
}
