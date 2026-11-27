namespace DolceStar.ApplicationViews.Products
{
    partial class CategoryForm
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
            cdCategory = new ColorDialog();
            btnPickColor = new Button();
            lblColor = new Label();
            label3 = new Label();
            btnCancell = new Button();
            btnAcept = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Goldenrod;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(608, 72);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "CREAR CATEGORÍA";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtName
            // 
            txtName.CharacterCasing = CharacterCasing.Upper;
            txtName.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtName.Location = new Point(230, 139);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "FRAPPE";
            txtName.Size = new Size(275, 32);
            txtName.TabIndex = 7;
            // 
            // label2
            // 
            label2.BackColor = Color.Khaki;
            label2.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label2.Location = new Point(67, 137);
            label2.Name = "label2";
            label2.Size = new Size(157, 35);
            label2.TabIndex = 6;
            label2.Text = "Nombre:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnPickColor
            // 
            btnPickColor.FlatAppearance.BorderColor = Color.GreenYellow;
            btnPickColor.FlatAppearance.BorderSize = 2;
            btnPickColor.FlatStyle = FlatStyle.Flat;
            btnPickColor.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnPickColor.Location = new Point(230, 258);
            btnPickColor.Name = "btnPickColor";
            btnPickColor.Size = new Size(271, 40);
            btnPickColor.TabIndex = 8;
            btnPickColor.Text = "Seleccionar Color";
            btnPickColor.UseVisualStyleBackColor = true;
            btnPickColor.Click += btnPickColor_Click;
            // 
            // lblColor
            // 
            lblColor.BackColor = Color.White;
            lblColor.Font = new Font("Arial Rounded MT Bold", 15.75F);
            lblColor.Location = new Point(230, 197);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(275, 35);
            lblColor.TabIndex = 9;
            lblColor.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.BackColor = Color.Khaki;
            label3.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label3.Location = new Point(67, 197);
            label3.Name = "label3";
            label3.Size = new Size(157, 35);
            label3.TabIndex = 10;
            label3.Text = "Color:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCancell
            // 
            btnCancell.FlatAppearance.BorderColor = Color.OrangeRed;
            btnCancell.FlatAppearance.BorderSize = 2;
            btnCancell.FlatStyle = FlatStyle.Flat;
            btnCancell.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnCancell.Location = new Point(318, 362);
            btnCancell.Name = "btnCancell";
            btnCancell.Size = new Size(136, 40);
            btnCancell.TabIndex = 12;
            btnCancell.Text = "Cancelar";
            btnCancell.UseVisualStyleBackColor = true;
            btnCancell.Click += btnCancell_Click;
            // 
            // btnAcept
            // 
            btnAcept.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAcept.FlatAppearance.BorderSize = 2;
            btnAcept.FlatStyle = FlatStyle.Flat;
            btnAcept.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnAcept.Location = new Point(460, 362);
            btnAcept.Name = "btnAcept";
            btnAcept.Size = new Size(136, 40);
            btnAcept.TabIndex = 11;
            btnAcept.Text = "Aceptar";
            btnAcept.UseVisualStyleBackColor = true;
            btnAcept.Click += btnAcept_Click;
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(608, 414);
            Controls.Add(btnCancell);
            Controls.Add(btnAcept);
            Controls.Add(label3);
            Controls.Add(lblColor);
            Controls.Add(btnPickColor);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Crear categoría";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtName;
        private Label label2;
        private ColorDialog cdCategory;
        private Button btnPickColor;
        private Label lblColor;
        private Label label3;
        private Button btnCancell;
        private Button btnAcept;
    }
}