namespace DolceStar.ApplicationViews.License
{
    partial class LicenseViewer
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
            lblTitulo = new Label();
            label3 = new Label();
            txtLicense = new TextBox();
            label1 = new Label();
            txtClient = new TextBox();
            label2 = new Label();
            txtDays = new TextBox();
            label4 = new Label();
            txtExpDate = new TextBox();
            btnRefresh = new Button();
            label5 = new Label();
            txt = new TextBox();
            btnDelete = new Button();
            btnAcept = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.Goldenrod;
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Arial Rounded MT Bold", 24F);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(721, 75);
            lblTitulo.TabIndex = 15;
            lblTitulo.Text = "VISOR DE LICENCIA";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BackColor = Color.Khaki;
            label3.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label3.Location = new Point(60, 106);
            label3.Name = "label3";
            label3.Size = new Size(166, 24);
            label3.TabIndex = 16;
            label3.Text = "Licencia:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLicense
            // 
            txtLicense.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtLicense.Location = new Point(232, 103);
            txtLicense.MaxLength = 30;
            txtLicense.Name = "txtLicense";
            txtLicense.PlaceholderText = "EJ. 691e92258a408b8dc0hjdef9";
            txtLicense.Size = new Size(346, 32);
            txtLicense.TabIndex = 17;
            // 
            // label1
            // 
            label1.BackColor = Color.Khaki;
            label1.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label1.Location = new Point(60, 145);
            label1.Name = "label1";
            label1.Size = new Size(166, 24);
            label1.TabIndex = 18;
            label1.Text = "Cliente:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtClient
            // 
            txtClient.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtClient.Location = new Point(232, 142);
            txtClient.MaxLength = 30;
            txtClient.Name = "txtClient";
            txtClient.PlaceholderText = "EJ. as1e92258a408b8dcoe85lkg";
            txtClient.Size = new Size(346, 32);
            txtClient.TabIndex = 19;
            // 
            // label2
            // 
            label2.BackColor = Color.Khaki;
            label2.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label2.Location = new Point(60, 211);
            label2.Name = "label2";
            label2.Size = new Size(166, 24);
            label2.TabIndex = 22;
            label2.Text = "Días restantes:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDays
            // 
            txtDays.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtDays.Location = new Point(232, 208);
            txtDays.MaxLength = 30;
            txtDays.Name = "txtDays";
            txtDays.PlaceholderText = "EJ. 7 Días";
            txtDays.ReadOnly = true;
            txtDays.Size = new Size(346, 32);
            txtDays.TabIndex = 23;
            // 
            // label4
            // 
            label4.BackColor = Color.Khaki;
            label4.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label4.Location = new Point(60, 250);
            label4.Name = "label4";
            label4.Size = new Size(166, 24);
            label4.TabIndex = 24;
            label4.Text = "Expira el:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtExpDate
            // 
            txtExpDate.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtExpDate.Location = new Point(232, 247);
            txtExpDate.MaxLength = 50;
            txtExpDate.Name = "txtExpDate";
            txtExpDate.PlaceholderText = "EJ. 23 de Enero del 2026";
            txtExpDate.ReadOnly = true;
            txtExpDate.Size = new Size(346, 32);
            txtExpDate.TabIndex = 25;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRefresh.FlatAppearance.BorderColor = Color.GreenYellow;
            btnRefresh.FlatAppearance.BorderSize = 2;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Bodoni MT", 15.75F);
            btnRefresh.Location = new Point(77, 467);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(225, 40);
            btnRefresh.TabIndex = 26;
            btnRefresh.Text = "Refrescar información";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label5
            // 
            label5.BackColor = Color.Khaki;
            label5.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label5.Location = new Point(60, 322);
            label5.Name = "label5";
            label5.Size = new Size(166, 24);
            label5.TabIndex = 27;
            label5.Text = "Msj. Servidor:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt
            // 
            txt.BackColor = SystemColors.MenuText;
            txt.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txt.ForeColor = Color.Lime;
            txt.Location = new Point(232, 319);
            txt.MaxLength = 13;
            txt.Multiline = true;
            txt.Name = "txt";
            txt.Size = new Size(346, 129);
            txt.TabIndex = 28;
            // 
            // btnDelete
            // 
            btnDelete.FlatAppearance.BorderColor = Color.OrangeRed;
            btnDelete.FlatAppearance.BorderSize = 2;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnDelete.Location = new Point(431, 467);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(136, 40);
            btnDelete.TabIndex = 31;
            btnDelete.Text = "Eliminar";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAcept
            // 
            btnAcept.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAcept.FlatAppearance.BorderSize = 2;
            btnAcept.FlatStyle = FlatStyle.Flat;
            btnAcept.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnAcept.Location = new Point(573, 467);
            btnAcept.Name = "btnAcept";
            btnAcept.Size = new Size(136, 40);
            btnAcept.TabIndex = 30;
            btnAcept.Text = "Aceptar";
            btnAcept.UseVisualStyleBackColor = true;
            btnAcept.Click += btnAcept_Click;
            // 
            // LicenseViewer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(721, 519);
            Controls.Add(btnDelete);
            Controls.Add(btnAcept);
            Controls.Add(label5);
            Controls.Add(txt);
            Controls.Add(btnRefresh);
            Controls.Add(label4);
            Controls.Add(txtExpDate);
            Controls.Add(label2);
            Controls.Add(txtDays);
            Controls.Add(label1);
            Controls.Add(txtClient);
            Controls.Add(label3);
            Controls.Add(txtLicense);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LicenseViewer";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Visor de Licencia";
            Load += LicenseViewer_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label label3;
        private TextBox txtLicense;
        private Label label1;
        private TextBox txtClient;
        private Label label2;
        private TextBox txtDays;
        private Label label4;
        private TextBox txtExpDate;
        private Button btnRefresh;
        private Label label5;
        private TextBox txt;
        private Button btnDelete;
        private Button btnAcept;
    }
}