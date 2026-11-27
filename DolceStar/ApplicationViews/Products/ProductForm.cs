using DolceStar.Domain;
using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Products
{
    public partial class ProductForm : Form
    {
        private Product _product = new Product();
        private readonly bool _isUpdate = false;
        public ProductForm(int productCategoryId, Product? product)
        {
            InitializeComponent();
            _product.ProductCategoryId = productCategoryId;
            if (product != null)
            {
                _product = product;
                _isUpdate = true;
                lblTitle.Text = "ACTUALIZAR PRODUCTO";
                txtName.Text = _product.Name;
                txtPrice.Text = _product.Price.ToString("C");
                chkNeedStock.Checked = _product.NeedStock;
                txtStock.Text = _product.Stock.ToString();
                btnActivate.Visible = _product.Deleted;
            }
        }

        private async void ProductForm_Load(object sender, EventArgs e)
        {
            var cat = await new ProductService().GetCategoryByIdAsync(_product.ProductCategoryId);
            if (cat == null)
            {
                MessageBox.Show("No se pudo obtener la categoría del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (cat.Id == -1)
            {
                MessageBox.Show("Ocurrió un error al obtener la categoría del producto.\nRevisar conexión a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtCategory.Text = cat.Name;
        }

        private void chkNeedStock_CheckedChanged(object sender, EventArgs e)
        {
            _product.NeedStock = chkNeedStock.Checked;
            txtStock.Enabled = chkNeedStock.Checked;
        }

        private async void btnAcept_Click(object sender, EventArgs e)
        {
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

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("El precio debe ser un número válido.", "Campo inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_product.NeedStock && string.IsNullOrEmpty(txtStock.Text.Trim()))
            {
                MessageBox.Show("El stock es un campo obligatorio.", "Campo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_product.NeedStock && !int.TryParse(txtStock.Text.Trim(), out int stock))
            {
                MessageBox.Show("El stock debe ser un número válido.", "Campo inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_isUpdate)
            {
                var dr = MessageBox.Show($"¿Desea actualizar el producto: {txtName.Text.Trim()}?", "Actualizar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    //-- Update product --//
                    _product.Name = txtName.Text.Trim();
                    _product.Price = price;
                    if (_product.NeedStock)
                    {
                        _product.Stock = int.Parse(txtStock.Text.Trim());
                    }
                    else
                    {
                        _product.Stock = 0;
                    }

                    var res = await new ProductService().UpdateProductAsync(_product);
                    //-- Check result --//
                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Ocurrió un error al actualizar el producto.\nRevisar conexión a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case -2:
                            MessageBox.Show("Ocurrió un error al actualizar el producto.\nIntenta nuevamente registrar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case -3:
                            MessageBox.Show("El producto que intentas actualizar no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        default:
                            MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                            break;
                    }
                }
            }
            else
            {
                var dr = MessageBox.Show($"¿Desea agregar el producto: {txtName.Text.Trim()}?", "Agregar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {

                    //-- Create new product --//
                    _product.Name = txtName.Text.Trim();
                    _product.Price = price;
                    if (_product.NeedStock)
                    {
                        _product.Stock = int.Parse(txtStock.Text.Trim());
                    }
                    else
                    {
                        _product.Stock = 0;
                    }
                    _product.CreatedAt = DateTime.Now;

                    var res = await new ProductService().CreateProductAsync(_product);

                    //-- Check result --//
                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Ocurrió un error al agregar el producto.\nRevisar conexión a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                        case -2:
                            MessageBox.Show("Ocurrió un error al agregar el producto.\nIntenta nuevamente registrar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                        default:
                            MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                            break;
                    }
                }
            }
        }

        private async void btnActivate_Click(object sender, EventArgs e)
        {
            var dr = MessageBox.Show($"¿Desea activar el producto: {txtName.Text.Trim()}?", "Activar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(dr == DialogResult.Yes)
            {
                _product.Deleted = false;
                _product.UpdatedAt = DateTime.Now;
                var res = await new ProductService().UpdateProductAsync(_product);
                switch (res)
                {
                    case -1:
                        MessageBox.Show("Ocurrió un error al actualizar el producto.\nRevisar conexión a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2:
                        MessageBox.Show("Ocurrió un error al actualizar el producto.\nIntenta nuevamente registrar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -3:
                        MessageBox.Show("El producto que intentas actualizar no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                        break;
                }
            }
        }
    }
}
