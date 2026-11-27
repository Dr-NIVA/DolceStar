namespace DolceStar.ApplicationViews.Products
{
    partial class AddOnCategorySelector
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
            tableLayoutPanel1 = new TableLayoutPanel();
            btnAddOn = new Button();
            btnCategory = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Goldenrod;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1064, 72);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "SELECTOR";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Controls.Add(btnAddOn, 3, 1);
            tableLayoutPanel1.Controls.Add(btnCategory, 1, 1);
            tableLayoutPanel1.Location = new Point(0, 75);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.Size = new Size(1052, 540);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btnAddOn
            // 
            btnAddOn.Dock = DockStyle.Fill;
            btnAddOn.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAddOn.FlatAppearance.BorderSize = 2;
            btnAddOn.FlatStyle = FlatStyle.Flat;
            btnAddOn.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddOn.Location = new Point(581, 84);
            btnAddOn.Name = "btnAddOn";
            btnAddOn.Size = new Size(362, 372);
            btnAddOn.TabIndex = 33;
            btnAddOn.Text = "ADICIONALES";
            btnAddOn.UseVisualStyleBackColor = true;
            btnAddOn.Click += btnAddOn_Click;
            // 
            // btnCategory
            // 
            btnCategory.Dock = DockStyle.Fill;
            btnCategory.FlatAppearance.BorderColor = Color.GreenYellow;
            btnCategory.FlatAppearance.BorderSize = 2;
            btnCategory.FlatStyle = FlatStyle.Flat;
            btnCategory.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCategory.Location = new Point(108, 84);
            btnCategory.Name = "btnCategory";
            btnCategory.Size = new Size(362, 372);
            btnCategory.TabIndex = 32;
            btnCategory.Text = "CATEGORÍAS";
            btnCategory.UseVisualStyleBackColor = true;
            btnCategory.Click += btnCategory_Click;
            // 
            // AddOnCategorySelector
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(1064, 627);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddOnCategorySelector";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Selector";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnAddOn;
        private Button btnCategory;
    }
}