using DolceStar.Infrastructure.Services;
using System.Data;

namespace DolceStar.ApplicationViews.Products
{
    public partial class ProductManager : Form
    {
        private readonly int _productCategoryId;
        private readonly int _userId;
        private DataTable dtProducts = new DataTable();


        public ProductManager(int productCategoryId, int userId)
        {
            InitializeComponent();
            _productCategoryId = productCategoryId;
            _userId = userId;
            dgvProducts = new DolceFramesService().DolceGridView(dgvProducts);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            new ProductForm(_productCategoryId, null).ShowDialog();
            await LoadProductsAsync();
        }

        private async void ProductManager_Load(object sender, EventArgs e)
        {
            lblTitle.Text = (await new ProductService().GetCategoryByIdAsync(_productCategoryId))?.Name ?? "Categoría no encontrada";

            for (int i = 0; i < dgvProducts.Columns.Count; i++)
            {
                switch (i)
                {
                    case 0:
                        dtProducts.Columns.Add("ID", typeof(int));
                        break;

                    case 1:
                        dtProducts.Columns.Add("Nombre", typeof(string));
                        break;

                    case 2:
                        dtProducts.Columns.Add("Precio", typeof(string));
                        break;

                    case 3:
                        dtProducts.Columns.Add("Existencias", typeof(string));
                        break;

                    case 4:
                        dtProducts.Columns.Add("Actualizado", typeof(string));
                        break;

                    case 5:
                        dtProducts.Columns.Add("Registrado", typeof(string));
                        break;

                    case 6:
                        dtProducts.Columns.Add("Estado", typeof(string));
                        break;

                }
                dgvProducts.Columns[i].DataPropertyName = dtProducts.Columns[i].ColumnName;
            }

            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            var service = new ProductService();

            var products = await service.GetProductsByCategoryIdAsync(_productCategoryId);

            if (products == null)
            {
                MessageBox.Show("Ocurrió un error al obtener los productos.\nRevisar conexión a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (products.Count == 0)
            {
                MessageBox.Show("No se encontraron productos para esta categoría.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dtProducts.Rows.Clear();

            foreach (var product in products)
            {
                var dr = dtProducts.NewRow();
                dr[0] = product.Id;
                dr[1] = product.Name;
                dr[2] = product.Price.ToString("C");
                dr[3] = product.NeedStock ? product.Stock : "No necesita";
                dr[4] = product.UpdatedAt.ToString("dd/MM/yyyy");
                dr[5] = product.CreatedAt.ToString("dd/MM/yyyy");
                dr[6] = product.Deleted ? "Inactivo" : "Activo";
                dtProducts.Rows.Add(dr);
            }

            dgvProducts.DataSource = dtProducts;
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var product = await new ProductService().GetProductByIdAsync((int)dgvProducts.SelectedRows[0].Cells[0].Value);

                new ProductForm(_productCategoryId, product).ShowDialog();

                await LoadProductsAsync();
            }
        }

        private async void btnDisable_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var productId = (int)dgvProducts.SelectedRows[0].Cells[0].Value;
                var productName = dgvProducts.SelectedRows[0].Cells[1].Value.ToString();
                var dr = MessageBox.Show($"¿Desea desactivar el producto: {productName}?", "Desactivar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    var res = await new ProductService().DeleteProductAsync(productId, _userId);
                    switch (res)
                    {
                        case -1:
                            MessageBox.Show("Error al desactivar producto.\nRevisa la conexión y vuelve a intentar.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        case -2:
                            MessageBox.Show("Error al desactivar producto.\nRevisa que los datos esten registrados correctamente.", "Error de desactivación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        default:
                            MessageBox.Show("El producto se ha desactivado correctamente.", "Desactivación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadProductsAsync();
                            return;
                    }
                }
            }
        }
    }
}
