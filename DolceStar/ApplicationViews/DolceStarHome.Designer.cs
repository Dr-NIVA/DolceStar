namespace DolceStar.ApplicationViews
{
    partial class DolceStarHome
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
            btnReport = new Button();
            btnProducts = new Button();
            btnBranch = new Button();
            btnPOS = new Button();
            btnHumanResources = new Button();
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
            lblTitle.TabIndex = 1;
            lblTitle.Text = "INICIO";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Snow;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(btnReport, 2, 1);
            tableLayoutPanel1.Controls.Add(btnProducts, 0, 1);
            tableLayoutPanel1.Controls.Add(btnBranch, 2, 0);
            tableLayoutPanel1.Controls.Add(btnPOS, 1, 0);
            tableLayoutPanel1.Controls.Add(btnHumanResources, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 72);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1064, 555);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // btnReport
            // 
            btnReport.Dock = DockStyle.Fill;
            btnReport.FlatAppearance.BorderColor = Color.GreenYellow;
            btnReport.FlatAppearance.BorderSize = 2;
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReport.Location = new Point(711, 280);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(350, 272);
            btnReport.TabIndex = 36;
            btnReport.Text = "Reportes";
            btnReport.UseVisualStyleBackColor = true;
            // 
            // btnProducts
            // 
            btnProducts.Dock = DockStyle.Fill;
            btnProducts.FlatAppearance.BorderColor = Color.GreenYellow;
            btnProducts.FlatAppearance.BorderSize = 2;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProducts.Location = new Point(3, 280);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(348, 272);
            btnProducts.TabIndex = 34;
            btnProducts.Text = "Productos";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnBranch
            // 
            btnBranch.Dock = DockStyle.Fill;
            btnBranch.FlatAppearance.BorderColor = Color.GreenYellow;
            btnBranch.FlatAppearance.BorderSize = 2;
            btnBranch.FlatStyle = FlatStyle.Flat;
            btnBranch.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBranch.Location = new Point(711, 3);
            btnBranch.Name = "btnBranch";
            btnBranch.Size = new Size(350, 271);
            btnBranch.TabIndex = 33;
            btnBranch.Text = "Sucursal";
            btnBranch.UseVisualStyleBackColor = true;
            // 
            // btnPOS
            // 
            btnPOS.Dock = DockStyle.Fill;
            btnPOS.FlatAppearance.BorderColor = Color.GreenYellow;
            btnPOS.FlatAppearance.BorderSize = 2;
            btnPOS.FlatStyle = FlatStyle.Flat;
            btnPOS.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPOS.Location = new Point(357, 3);
            btnPOS.Name = "btnPOS";
            btnPOS.Size = new Size(348, 271);
            btnPOS.TabIndex = 32;
            btnPOS.Text = "Punto de Venta";
            btnPOS.UseVisualStyleBackColor = true;
            // 
            // btnHumanResources
            // 
            btnHumanResources.Dock = DockStyle.Fill;
            btnHumanResources.FlatAppearance.BorderColor = Color.GreenYellow;
            btnHumanResources.FlatAppearance.BorderSize = 2;
            btnHumanResources.FlatStyle = FlatStyle.Flat;
            btnHumanResources.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHumanResources.Location = new Point(3, 3);
            btnHumanResources.Name = "btnHumanResources";
            btnHumanResources.Size = new Size(348, 271);
            btnHumanResources.TabIndex = 31;
            btnHumanResources.Text = "Recursos Humanos";
            btnHumanResources.UseVisualStyleBackColor = true;
            btnHumanResources.Click += btnHumanResources_Click;
            // 
            // DolceStarHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1064, 627);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lblTitle);
            MinimumSize = new Size(1080, 666);
            Name = "DolceStarHome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DolceStarHome";
            WindowState = FormWindowState.Maximized;
            Load += DolceStarHome_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnReport;
        private Button btnProducts;
        private Button btnBranch;
        private Button btnPOS;
        private Button btnHumanResources;
    }
}