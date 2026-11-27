namespace DolceStar.ApplicationViews.Configuration
{
    partial class DolceConfig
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
            txtBusinessName = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtPhone = new TextBox();
            label4 = new Label();
            txtCellphone = new TextBox();
            label3 = new Label();
            txtRfc = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            txtCp = new TextBox();
            label11 = new Label();
            txtNumInt = new TextBox();
            label10 = new Label();
            txtNumExt = new TextBox();
            label9 = new Label();
            txtStreat = new TextBox();
            label8 = new Label();
            txtNeighborhood = new TextBox();
            label7 = new Label();
            txtCity = new TextBox();
            label6 = new Label();
            txtState = new TextBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            btnAddImg = new Button();
            pbLogo = new PictureBox();
            groupBox4 = new GroupBox();
            btnAddPrinter = new Button();
            txtPrinter = new TextBox();
            label12 = new Label();
            btnAcept = new Button();
            btnCancell = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Goldenrod;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(918, 72);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "CONFIGURACIÓN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtBusinessName
            // 
            txtBusinessName.CharacterCasing = CharacterCasing.Upper;
            txtBusinessName.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtBusinessName.Location = new Point(175, 41);
            txtBusinessName.Name = "txtBusinessName";
            txtBusinessName.PlaceholderText = "DOLCE STAR";
            txtBusinessName.Size = new Size(684, 32);
            txtBusinessName.TabIndex = 3;
            // 
            // label1
            // 
            label1.BackColor = Color.Khaki;
            label1.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(157, 35);
            label1.TabIndex = 2;
            label1.Text = "Nombre:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtCellphone);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtRfc);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtBusinessName);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Arial Rounded MT Bold", 15.75F);
            groupBox1.Location = new Point(12, 75);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(894, 168);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos empresa.";
            // 
            // txtPhone
            // 
            txtPhone.CharacterCasing = CharacterCasing.Upper;
            txtPhone.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtPhone.Location = new Point(668, 117);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "4875857999";
            txtPhone.Size = new Size(191, 32);
            txtPhone.TabIndex = 9;
            // 
            // label4
            // 
            label4.BackColor = Color.Khaki;
            label4.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label4.Location = new Point(505, 115);
            label4.Name = "label4";
            label4.Size = new Size(157, 35);
            label4.TabIndex = 8;
            label4.Text = "Teléfono:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCellphone
            // 
            txtCellphone.CharacterCasing = CharacterCasing.Upper;
            txtCellphone.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtCellphone.Location = new Point(175, 117);
            txtCellphone.Name = "txtCellphone";
            txtCellphone.PlaceholderText = "3545343454";
            txtCellphone.Size = new Size(275, 32);
            txtCellphone.TabIndex = 7;
            // 
            // label3
            // 
            label3.BackColor = Color.Khaki;
            label3.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label3.Location = new Point(12, 115);
            label3.Name = "label3";
            label3.Size = new Size(157, 35);
            label3.TabIndex = 6;
            label3.Text = "Celular:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtRfc
            // 
            txtRfc.CharacterCasing = CharacterCasing.Upper;
            txtRfc.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtRfc.Location = new Point(175, 79);
            txtRfc.Name = "txtRfc";
            txtRfc.PlaceholderText = "XAXX010101000";
            txtRfc.Size = new Size(275, 32);
            txtRfc.TabIndex = 5;
            // 
            // label2
            // 
            label2.BackColor = Color.Khaki;
            label2.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label2.Location = new Point(12, 77);
            label2.Name = "label2";
            label2.Size = new Size(157, 35);
            label2.TabIndex = 4;
            label2.Text = "RFC:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(txtCp);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(txtNumInt);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(txtNumExt);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtStreat);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(txtNeighborhood);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtCity);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtState);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Arial Rounded MT Bold", 15.75F);
            groupBox2.Location = new Point(12, 249);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(531, 304);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Domicilio.";
            // 
            // txtCp
            // 
            txtCp.CharacterCasing = CharacterCasing.Upper;
            txtCp.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtCp.Location = new Point(175, 259);
            txtCp.Name = "txtCp";
            txtCp.PlaceholderText = "48546";
            txtCp.Size = new Size(350, 32);
            txtCp.TabIndex = 23;
            // 
            // label11
            // 
            label11.BackColor = Color.Khaki;
            label11.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label11.Location = new Point(12, 257);
            label11.Name = "label11";
            label11.Size = new Size(157, 35);
            label11.TabIndex = 22;
            label11.Text = "CP:";
            label11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNumInt
            // 
            txtNumInt.CharacterCasing = CharacterCasing.Upper;
            txtNumInt.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtNumInt.Location = new Point(175, 221);
            txtNumInt.Name = "txtNumInt";
            txtNumInt.PlaceholderText = "5";
            txtNumInt.Size = new Size(350, 32);
            txtNumInt.TabIndex = 21;
            // 
            // label10
            // 
            label10.BackColor = Color.Khaki;
            label10.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label10.Location = new Point(12, 219);
            label10.Name = "label10";
            label10.Size = new Size(157, 35);
            label10.TabIndex = 20;
            label10.Text = "Número int:";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNumExt
            // 
            txtNumExt.CharacterCasing = CharacterCasing.Upper;
            txtNumExt.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtNumExt.Location = new Point(175, 183);
            txtNumExt.Name = "txtNumExt";
            txtNumExt.PlaceholderText = "192";
            txtNumExt.Size = new Size(350, 32);
            txtNumExt.TabIndex = 19;
            // 
            // label9
            // 
            label9.BackColor = Color.Khaki;
            label9.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label9.Location = new Point(12, 181);
            label9.Name = "label9";
            label9.Size = new Size(157, 35);
            label9.TabIndex = 18;
            label9.Text = "Número ext:";
            label9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtStreat
            // 
            txtStreat.CharacterCasing = CharacterCasing.Upper;
            txtStreat.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtStreat.Location = new Point(175, 145);
            txtStreat.Name = "txtStreat";
            txtStreat.PlaceholderText = "HERMANOS HERMOSILLO";
            txtStreat.Size = new Size(350, 32);
            txtStreat.TabIndex = 17;
            // 
            // label8
            // 
            label8.BackColor = Color.Khaki;
            label8.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label8.Location = new Point(12, 143);
            label8.Name = "label8";
            label8.Size = new Size(157, 35);
            label8.TabIndex = 16;
            label8.Text = "Calle:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNeighborhood
            // 
            txtNeighborhood.CharacterCasing = CharacterCasing.Upper;
            txtNeighborhood.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtNeighborhood.Location = new Point(175, 107);
            txtNeighborhood.Name = "txtNeighborhood";
            txtNeighborhood.PlaceholderText = "LINDA VISTA";
            txtNeighborhood.Size = new Size(350, 32);
            txtNeighborhood.TabIndex = 15;
            // 
            // label7
            // 
            label7.BackColor = Color.Khaki;
            label7.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label7.Location = new Point(12, 105);
            label7.Name = "label7";
            label7.Size = new Size(157, 35);
            label7.TabIndex = 14;
            label7.Text = "Colonia:";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCity
            // 
            txtCity.CharacterCasing = CharacterCasing.Upper;
            txtCity.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtCity.Location = new Point(175, 69);
            txtCity.Name = "txtCity";
            txtCity.PlaceholderText = "OCOTLAN";
            txtCity.Size = new Size(350, 32);
            txtCity.TabIndex = 13;
            // 
            // label6
            // 
            label6.BackColor = Color.Khaki;
            label6.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label6.Location = new Point(12, 67);
            label6.Name = "label6";
            label6.Size = new Size(157, 35);
            label6.TabIndex = 12;
            label6.Text = "Ciudad:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtState
            // 
            txtState.CharacterCasing = CharacterCasing.Upper;
            txtState.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtState.Location = new Point(175, 31);
            txtState.Name = "txtState";
            txtState.PlaceholderText = "JALISCO";
            txtState.Size = new Size(350, 32);
            txtState.TabIndex = 11;
            // 
            // label5
            // 
            label5.BackColor = Color.Khaki;
            label5.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label5.Location = new Point(12, 29);
            label5.Name = "label5";
            label5.Size = new Size(157, 35);
            label5.TabIndex = 10;
            label5.Text = "Estado:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox3.Controls.Add(btnAddImg);
            groupBox3.Controls.Add(pbLogo);
            groupBox3.Font = new Font("Arial Rounded MT Bold", 15.75F);
            groupBox3.Location = new Point(549, 249);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(357, 304);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Logo empresa.";
            // 
            // btnAddImg
            // 
            btnAddImg.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAddImg.FlatAppearance.BorderSize = 2;
            btnAddImg.FlatStyle = FlatStyle.Flat;
            btnAddImg.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnAddImg.Location = new Point(51, 254);
            btnAddImg.Name = "btnAddImg";
            btnAddImg.Size = new Size(271, 40);
            btnAddImg.TabIndex = 5;
            btnAddImg.Text = "Agregar Imagen";
            btnAddImg.UseVisualStyleBackColor = true;
            btnAddImg.Click += btnAddImg_Click;
            // 
            // pbLogo
            // 
            pbLogo.Location = new Point(51, 29);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(271, 219);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.Controls.Add(btnAddPrinter);
            groupBox4.Controls.Add(txtPrinter);
            groupBox4.Controls.Add(label12);
            groupBox4.Font = new Font("Arial Rounded MT Bold", 15.75F);
            groupBox4.Location = new Point(12, 559);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(531, 125);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Text = "Impresora.";
            // 
            // btnAddPrinter
            // 
            btnAddPrinter.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAddPrinter.FlatAppearance.BorderSize = 2;
            btnAddPrinter.FlatStyle = FlatStyle.Flat;
            btnAddPrinter.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnAddPrinter.Location = new Point(95, 75);
            btnAddPrinter.Name = "btnAddPrinter";
            btnAddPrinter.Size = new Size(271, 40);
            btnAddPrinter.TabIndex = 26;
            btnAddPrinter.Text = "Agregar Impresora";
            btnAddPrinter.UseVisualStyleBackColor = true;
            btnAddPrinter.Click += btnAddPrinter_Click;
            // 
            // txtPrinter
            // 
            txtPrinter.Font = new Font("Arial Rounded MT Bold", 15.75F);
            txtPrinter.Location = new Point(175, 37);
            txtPrinter.Name = "txtPrinter";
            txtPrinter.ReadOnly = true;
            txtPrinter.Size = new Size(296, 32);
            txtPrinter.TabIndex = 25;
            // 
            // label12
            // 
            label12.BackColor = Color.Khaki;
            label12.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label12.Location = new Point(12, 35);
            label12.Name = "label12";
            label12.Size = new Size(157, 35);
            label12.TabIndex = 24;
            label12.Text = "Tickets:";
            label12.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnAcept
            // 
            btnAcept.FlatAppearance.BorderColor = Color.GreenYellow;
            btnAcept.FlatAppearance.BorderSize = 2;
            btnAcept.FlatStyle = FlatStyle.Flat;
            btnAcept.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnAcept.Location = new Point(770, 644);
            btnAcept.Name = "btnAcept";
            btnAcept.Size = new Size(136, 40);
            btnAcept.TabIndex = 8;
            btnAcept.Text = "Aceptar";
            btnAcept.UseVisualStyleBackColor = true;
            btnAcept.Click += btnAcept_Click;
            // 
            // btnCancell
            // 
            btnCancell.FlatAppearance.BorderColor = Color.OrangeRed;
            btnCancell.FlatAppearance.BorderSize = 2;
            btnCancell.FlatStyle = FlatStyle.Flat;
            btnCancell.Font = new Font("Arial Rounded MT Bold", 15.75F);
            btnCancell.Location = new Point(628, 644);
            btnCancell.Name = "btnCancell";
            btnCancell.Size = new Size(136, 40);
            btnCancell.TabIndex = 9;
            btnCancell.Text = "Cancelar";
            btnCancell.UseVisualStyleBackColor = true;
            btnCancell.Click += btnCancell_Click;
            // 
            // DolceConfig
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(918, 696);
            Controls.Add(btnCancell);
            Controls.Add(btnAcept);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Name = "DolceConfig";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DolceConfig";
            Load += DolceConfig_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private TextBox txtBusinessName;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtRfc;
        private Label label2;
        private TextBox txtCellphone;
        private Label label3;
        private TextBox txtPhone;
        private Label label4;
        private GroupBox groupBox2;
        private TextBox txtState;
        private Label label5;
        private TextBox txtCity;
        private Label label6;
        private TextBox txtNeighborhood;
        private Label label7;
        private TextBox txtNumExt;
        private Label label9;
        private TextBox txtStreat;
        private Label label8;
        private Label label11;
        private TextBox txtNumInt;
        private Label label10;
        private GroupBox groupBox3;
        private PictureBox pbLogo;
        private Button btnAddImg;
        private GroupBox groupBox4;
        private Button btnAddPrinter;
        private TextBox txtPrinter;
        private Label label12;
        private Button btnAcept;
        private Button btnCancell;
        private TextBox txtCp;
    }
}