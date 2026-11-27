using DolceStar.Infrastructure.Services;

namespace DolceStar.ApplicationViews.Products
{
    public partial class CategoryManager : Form
    {
        #region Var control

        //-- Btn Ids --//
        private int _btnId1 = -1;
        private int _btnId2 = -1;
        private int _btnId3 = -1;
        private int _btnId4 = -1;
        private int _btnId5 = -1;
        private int _btnId6 = -1;
        private int _btnId7 = -1;
        private int _btnId8 = -1;
        private int _btnId9 = -1;
        private int _btnId10 = -1;
        private int _btnId11 = -1;
        private int _btnId12 = -1;
        private int _btnId13 = -1;
        private int _btnId14 = -1;
        private int _btnId15 = -1;
        private int _btnId16 = -1;
        private int _btnId17 = -1;
        private int _btnId18 = -1;

        //-- Btn Filled --//
        private bool _filled1 = false;
        private bool _filled2 = false;
        private bool _filled3 = false;
        private bool _filled4 = false;
        private bool _filled5 = false;
        private bool _filled6 = false;
        private bool _filled7 = false;
        private bool _filled8 = false;
        private bool _filled9 = false;
        private bool _filled10 = false;
        private bool _filled11 = false;
        private bool _filled12 = false;
        private bool _filled13 = false;
        private bool _filled14 = false;
        private bool _filled15 = false;
        private bool _filled16 = false;
        private bool _filled17 = false;
        private bool _filled18 = false;

        #endregion

        private readonly int _userId;
        private bool _manageMode = true;

        public CategoryManager(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private async void CategoryManager_Load(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await new ProductService().GetCategoriesAsync();

            if (categories == null)
            {
                MessageBox.Show("Error al cargar las categorías.\nRevisa la conexión y vuelve a la red.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var category in categories)
            {
                switch (category.Pos)
                {
                    case 1:
                        btn1.Text = category.Name;
                        btn1.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId1 = category.Id;
                        _filled1 = true;
                        break;

                    case 2:
                        btn2.Text = category.Name;
                        btn2.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId2 = category.Id;
                        _filled2 = true;
                        break;

                    case 3:
                        btn3.Text = category.Name;
                        btn3.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId3 = category.Id;
                        _filled3 = true;
                        break;

                    case 4:
                        btn4.Text = category.Name;
                        btn4.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId4 = category.Id;
                        _filled4 = true;
                        break;

                    case 5:
                        btn5.Text = category.Name;
                        btn5.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId5 = category.Id;
                        _filled5 = true;
                        break;

                    case 6:
                        btn6.Text = category.Name;
                        btn6.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId6 = category.Id;
                        _filled6 = true;
                        break;

                    case 7:
                        btn7.Text = category.Name;
                        btn7.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId7 = category.Id;
                        _filled7 = true;
                        break;

                    case 8:
                        btn8.Text = category.Name;
                        btn8.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId8 = category.Id;
                        _filled8 = true;
                        break;

                    case 9:
                        btn9.Text = category.Name;
                        btn9.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId9 = category.Id;
                        _filled9 = true;
                        break;

                    case 10:
                        btn10.Text = category.Name;
                        btn10.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId10 = category.Id;
                        _filled10 = true;
                        break;

                    case 11:
                        btn11.Text = category.Name;
                        btn11.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId11 = category.Id;
                        _filled11 = true;
                        break;

                    case 12:
                        btn12.Text = category.Name;
                        btn12.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId12 = category.Id;
                        _filled12 = true;
                        break;

                    case 13:
                        btn13.Text = category.Name;
                        btn13.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId13 = category.Id;
                        _filled13 = true;
                        break;

                    case 14:
                        btn14.Text = category.Name;
                        btn14.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId14 = category.Id;
                        _filled14 = true;
                        break;


                    case 15:
                        btn15.Text = category.Name;
                        btn15.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId15 = category.Id;
                        _filled15 = true;
                        break;

                    case 16:
                        btn16.Text = category.Name;
                        btn16.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId16 = category.Id;
                        _filled16 = true;
                        break;

                    case 17:
                        btn17.Text = category.Name;
                        btn17.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId17 = category.Id;
                        _filled17 = true;
                        break;

                    case 18:
                        btn18.Text = category.Name;
                        btn18.FlatAppearance.BorderColor = Color.FromArgb(category.Color);
                        _btnId18 = category.Id;
                        _filled18 = true;
                        break;
                }
            }
        }

        private async Task BtnLogicControl(int btnId, bool filled, int pos)
        {
            if (_manageMode)
            {
                if (filled)
                {
                    new ProductManager(btnId, _userId).ShowDialog();
                }
                else
                {
                    new CategoryForm(pos, null).ShowDialog();
                    await LoadCategoriesAsync();
                }
            }
            else
            {
                if (filled)
                {
                    var category = await new ProductService().GetCategoryByIdAsync(btnId);
                    if (category == null)
                    {
                        MessageBox.Show("La categoría que desea actualizar no existe.\nIntente nuevamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        await LoadCategoriesAsync();
                        return;
                    }
                    if (category.Id == -1)
                    {
                        MessageBox.Show("Ocurrió un error al obtener la categoría.\nRevisar conexión a la red.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    new CategoryForm(pos, category).ShowDialog();
                }
            }
        }

        private async void btn1_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId1, _filled1, 1);
        }

        private async void btn2_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId2, _filled2, 2);
        }

        private async void btn3_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId3, _filled3, 3);
        }

        private async void btn4_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId4, _filled4, 4);
        }

        private async void btn5_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId5, _filled5, 5);
        }

        private async void btn6_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId6, _filled6, 6);
        }

        private async void btn7_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId7, _filled7, 7);
        }

        private async void btn8_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId8, _filled8, 8);
        }

        private async void btn9_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId9, _filled9, 9);
        }

        private async void btn10_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId10, _filled10, 10);
        }

        private async void btn11_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId11, _filled11, 11);
        }

        private async void btn12_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId12, _filled12, 12);
        }

        private async void btn13_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId13, _filled13, 13);
        }

        private async void btn14_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId14, _filled14, 14);
        }

        private async void btn15_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId15, _filled15, 15);
        }

        private async void btn16_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId16, _filled16, 16);
        }

        private async void btn17_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId17, _filled17, 17);
        }

        private async void btn18_Click(object sender, EventArgs e)
        {
            await BtnLogicControl(_btnId18, _filled18, 18);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            _manageMode = false;
            btnUpdate.Enabled = false;
            btnManager.Enabled = true;
            lblTitle.Text = "ACTALIZAR CATEGORÍAS";
        }

        private void btnManager_Click(object sender, EventArgs e)
        {
            _manageMode = true;
            btnUpdate.Enabled = true;
            btnManager.Enabled = false;
            lblTitle.Text = "ADMINISTRAR CATEGORÍAS";
        }
    }
}