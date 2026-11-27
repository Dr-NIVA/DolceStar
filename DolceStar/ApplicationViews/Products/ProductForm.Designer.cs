namespace DolceStar.ApplicationViews.Products
{
    partial class ProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtPrice = new TextBox();
            label1 = new Label();
            txtStock = new TextBox();
            label3 = new Label();
            txtCategory = new TextBox();
            label4 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            chkNeedStock = new CheckBox();
            btnCancell = new Button();
            btnAcept = new Button();
            btnActivate = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Goldenrod;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(604, 72);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "CREAR PRODUCTO";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtName
            // 
            txtName.CharacterCasing = CharacterCasing.Upper;
            txtName.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtName.Location = new Point(169, 68);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "CARAMELO";
            txtName.Size = new Size(327, 32);
            txtName.TabIndex = 9;
            // 
            // label2
            // 
            label2.BackColor = Color.Khaki;
            label2.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label2.Location = new Point(6, 66);
            label2.Name = "label2";
            label2.Size = new Size(157, 35);
            label2.TabIndex = 8;
            label2.Text = "Nombre:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPrice
            // 
            txtPrice.CharacterCasing = CharacterCasing.Upper;
            txtPrice.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtPrice.Location = new Point(169, 106);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "$50.00";
            txtPrice.Size = new Size(327, 32);
            txtPrice.TabIndex = 11;
            // 
            // label1
            // 
            label1.BackColor = Color.Khaki;
            label1.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label1.Location = new Point(6, 104);
            label1.Name = "label1";
            label1.Size = new Size(157, 35);
            label1.TabIndex = 10;
            label1.Text = "Precio:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtStock
            // 
            txtStock.CharacterCasing = CharacterCasing.Upper;
            txtStock.Enabled = false;
            txtStock.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtStock.Location = new Point(169, 97);
            txtStock.Name = "txtStock";
            txtStock.PlaceholderText = "12";
            txtStock.Size = new Size(327, 32);
            txtStock.TabIndex = 13;
            // 
            // label3
            // 
            label3.BackColor = Color.Khaki;
            label3.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label3.Location = new Point(6, 95);
            label3.Name = "label3";
            label3.Size = new Size(157, 35);
            label3.TabIndex = 12;
            label3.Text = "Existencias:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCategory
            // 
            txtCategory.CharacterCasing = CharacterCasing.Upper;
            txtCategory.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtCategory.Location = new Point(169, 30);
            txtCategory.Name = "txtCategory";
            txtCategory.PlaceholderText = "CATEGORY";
            txtCategory.ReadOnly = true;
            txtCategory.Size = new Size(327, 32);
            txtCategory.TabIndex = 15;
            // 
            // label4
            // 
            label4.BackColor = Color.Khaki;
            label4.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label4.Location = new Point(6, 28);
            label4.Name = "label4";
            label4.Size = new Size(157, 35);
            label4.TabIndex = 14;
            label4.Text = "Categoría:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtCategory);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtPrice);
            groupBox1.Font = new Font("Arial Rounded MT Bold", 15.75F);
            groupBox1.Location = new Point(34, 87);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(514, 162);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos generales";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkNeedStock);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtStock);
            groupBox2.Font = new Font("Arial Rounded MT Bold", 15.75F);
            groupBox2.Location = new Point(34, 276);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(514, 167);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Existencias";
            // 
            // chkNeedStock
            // 
            chkNeedStock.AutoSize = true;
            chkNeedStock.Location = new Point(119, 41);
            chkNeedStock.Name = "chkNeedStock";
            chkNeedStock.Size = new Size(248, 28);
            chkNeedStock.TabIndex = 14;
            chkNeedStock.Text = "Registrar existencias.";
            chkNeedStock.UseVisualStyleBackColor = true;
            chkNeedStock.CheckedChanged += chkNeedStock_CheckedChanged;
            // 
            // btnCancell
            // 
            btnCancell.FlatAppearance.BorderColor = Color.OrangeRed;
            btnCancell.FlatAppearance.BorderSize = 2;
            btnCancell.FlatStyle = FlatStyle.Flat;
            btnCancell.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnCancell.Location = new Point(314, 459);
            btnCancell.Name = "btnCancell";
            btnCancell.Size = new Size(136, 40);
            btnCancell.TabIndex = 19;
            btnCancell.Text = "Cancelar";
            btnCancell.UseVisualStyleBackColor = true;
            // 
            // btnAcept
            // 
            btnAcept.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAcept.FlatAppearance.BorderSize = 2;
            btnAcept.FlatStyle = FlatStyle.Flat;
            btnAcept.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnAcept.Location = new Point(456, 459);
            btnAcept.Name = "btnAcept";
            btnAcept.Size = new Size(136, 40);
            btnAcept.TabIndex = 18;
            btnAcept.Text = "Aceptar";
            btnAcept.UseVisualStyleBackColor = true;
            btnAcept.Click += btnAcept_Click;
            // 
            // btnActivate
            // 
            btnActivate.FlatAppearance.BorderColor = Color.GreenYellow;
            btnActivate.FlatAppearance.BorderSize = 2;
            btnActivate.FlatStyle = FlatStyle.Flat;
            btnActivate.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnActivate.Location = new Point(12, 459);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(271, 40);
            btnActivate.TabIndex = 27;
            btnActivate.Text = "Acivar Producto";
            btnActivate.UseVisualStyleBackColor = true;
            btnActivate.Visible = false;
            btnActivate.Click += btnActivate_Click;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(604, 511);
            Controls.Add(btnActivate);
            Controls.Add(btnCancell);
            Controls.Add(btnAcept);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Formulario de producto";
            Load += ProductForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private TextBox txtName;
        private Label label2;
        private TextBox txtPrice;
        private Label label1;
        private TextBox txtStock;
        private Label label3;
        private TextBox txtCategory;
        private Label label4;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private CheckBox chkNeedStock;
        private Button btnCancell;
        private Button btnAcept;
        private Button btnActivate;
    }
}