namespace DolceStar.ApplicationViews.Products
{
    partial class AddOnForm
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
            label2 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            txtPrice = new TextBox();
            btnCancell = new Button();
            btnAcept = new Button();
            btnActivate = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Goldenrod;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(564, 72);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "CREAR ADICIONAL";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.Khaki;
            label2.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label2.Location = new Point(35, 118);
            label2.Name = "label2";
            label2.Size = new Size(157, 35);
            label2.TabIndex = 12;
            label2.Text = "Nombre:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            txtName.CharacterCasing = CharacterCasing.Upper;
            txtName.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtName.Location = new Point(198, 120);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "CREMA BATIDA";
            txtName.Size = new Size(327, 32);
            txtName.TabIndex = 13;
            // 
            // label1
            // 
            label1.BackColor = Color.Khaki;
            label1.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label1.Location = new Point(35, 156);
            label1.Name = "label1";
            label1.Size = new Size(157, 35);
            label1.TabIndex = 14;
            label1.Text = "Precio:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPrice
            // 
            txtPrice.CharacterCasing = CharacterCasing.Upper;
            txtPrice.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtPrice.Location = new Point(198, 158);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "$50.00";
            txtPrice.Size = new Size(327, 32);
            txtPrice.TabIndex = 15;
            // 
            // btnCancell
            // 
            btnCancell.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancell.FlatAppearance.BorderColor = Color.OrangeRed;
            btnCancell.FlatAppearance.BorderSize = 2;
            btnCancell.FlatStyle = FlatStyle.Flat;
            btnCancell.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnCancell.Location = new Point(274, 246);
            btnCancell.Name = "btnCancell";
            btnCancell.Size = new Size(136, 40);
            btnCancell.TabIndex = 21;
            btnCancell.Text = "Cancelar";
            btnCancell.UseVisualStyleBackColor = true;
            btnCancell.Click += btnCancell_Click;
            // 
            // btnAcept
            // 
            btnAcept.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAcept.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAcept.FlatAppearance.BorderSize = 2;
            btnAcept.FlatStyle = FlatStyle.Flat;
            btnAcept.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnAcept.Location = new Point(416, 246);
            btnAcept.Name = "btnAcept";
            btnAcept.Size = new Size(136, 40);
            btnAcept.TabIndex = 20;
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
            btnActivate.Location = new Point(12, 246);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(206, 40);
            btnActivate.TabIndex = 28;
            btnActivate.Text = "Acivar Adicional";
            btnActivate.UseVisualStyleBackColor = true;
            btnActivate.Visible = false;
            btnActivate.Click += btnActivate_Click;
            // 
            // AddOnForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(564, 298);
            Controls.Add(btnActivate);
            Controls.Add(btnCancell);
            Controls.Add(btnAcept);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(txtPrice);
            Controls.Add(lblTitle);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddOnForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Formulario de adicional";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label2;
        private TextBox txtName;
        private Label label1;
        private TextBox txtPrice;
        private Button btnCancell;
        private Button btnAcept;
        private Button btnActivate;
    }
}