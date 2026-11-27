using DolceStar.Domain;
using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Products
{
    public partial class CategoryForm : Form
    {
        private ProductCategory _category = new ProductCategory();
        private bool _isUpdate = false;
        private bool _colorChanged = false;
        public CategoryForm(int pos, ProductCategory? category)
        {
            InitializeComponent();
            _category.Pos = pos;
            if (category != null)
            {
                _category = category;
                _isUpdate = true;
                _colorChanged = true;
                lblTitle.Text = "ACTUALIZAR CATEGORÍA";
                SetCategory();
            }
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            cdCategory.ShowDialog();
            lblColor.BackColor = cdCategory.Color;
            _colorChanged = true;
        }

        private void SetCategory()
        {
            txtName.Text = _category.Name;
            lblColor.BackColor = Color.FromArgb(_category.Color);
            cdCategory.Color = Color.FromArgb(_category.Color);
        }

        private async void btnAcept_Click(object sender, EventArgs e)
        {
            var service = new ProductService();

            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                MessageBox.Show("El nombre es un campo obligatorio.", "Campo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_colorChanged)
            {
                MessageBox.Show("El color de la categoría es obligatorio.", "Campo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var cat = new ProductCategory()
            {
                Name = txtName.Text.Trim(),
                Color = lblColor.BackColor.ToArgb()
            };

            _category.Name = cat.Name;
            _category.Color = cat.Color;

            if (_isUpdate)
            {
                var dr = MessageBox.Show($"¿Desea modificar la categoría: {cat.Name}?", "Modificar categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    var res = await service.UpdateCategoryAsync(_category);

                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Error al modificar categoría.\nRevisa la conexión y vuelve a intentar.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;

                        case -2:
                            MessageBox.Show("Error al modificar categoría.\nRevisa que los datos esten registrados correctamente.", "Error de modificación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;

                        case -3:
                            MessageBox.Show("Error al modificar categoría.\nIntente modificar nuevamente la categoría.", "Error de categoría", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;

                        default:
                            MessageBox.Show("La categoría se ha modificado correctamente.", "Modificación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Close();
                            return;
                    }
                }
            }
            else
            {
                var dr = MessageBox.Show($"¿Desea registrar la categoría: {_category.Name}?", "Registrar categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    var res = await service.CreateCategoryAsync(_category);

                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Error al registrar categoría.\nRevisa la conexión y vuelve a intentar.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;

                        case -2:
                            MessageBox.Show("Error al registrar categoría.\nRevisa que los datos esten registrados correctamente.", "Error de registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;

                        default:
                            MessageBox.Show("La categoría se ha registrado correctamente.", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Close();
                            return;

                    }
                }
            }
        }

        private void btnCancell_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes ==
                MessageBox.Show("¿Desea cerrar la ventana?", "Cerrar ventana", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                Dispose();
            }
        }
    }
}
