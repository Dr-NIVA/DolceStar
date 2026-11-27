namespace DolceStar.ApplicationViews.Users
{
    partial class UserForm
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
            groupBox1 = new GroupBox();
            txtReferences = new TextBox();
            label4 = new Label();
            txtCellphone = new TextBox();
            label3 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            lblTitle = new Label();
            groupBox2 = new GroupBox();
            txtPasswordConfirm = new TextBox();
            label7 = new Label();
            txtPassword = new TextBox();
            label6 = new Label();
            txtUsername = new TextBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            chkAdmin = new CheckBox();
            btnClean = new Button();
            btnCancel = new Button();
            btnAccept = new Button();
            btnActivate = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtReferences);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtCellphone);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Bodoni MT", 15.75F);
            groupBox1.Location = new Point(12, 78);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(704, 196);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos personales";
            // 
            // txtReferences
            // 
            txtReferences.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtReferences.CharacterCasing = CharacterCasing.Upper;
            txtReferences.Font = new Font("Bodoni MT", 15.75F);
            txtReferences.Location = new Point(161, 104);
            txtReferences.MaxLength = 100;
            txtReferences.Multiline = true;
            txtReferences.Name = "txtReferences";
            txtReferences.PlaceholderText = "EJ. OPCIONAL";
            txtReferences.Size = new Size(537, 80);
            txtReferences.TabIndex = 11;
            txtReferences.KeyPress += txtReferences_KeyPress;
            // 
            // label4
            // 
            label4.BackColor = Color.Lime;
            label4.Font = new Font("Bodoni MT", 15.75F);
            label4.Location = new Point(6, 107);
            label4.Name = "label4";
            label4.Size = new Size(149, 24);
            label4.TabIndex = 10;
            label4.Text = "Referencias:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCellphone
            // 
            txtCellphone.CharacterCasing = CharacterCasing.Upper;
            txtCellphone.Font = new Font("Bodoni MT", 15.75F);
            txtCellphone.Location = new Point(161, 65);
            txtCellphone.MaxLength = 10;
            txtCellphone.Name = "txtCellphone";
            txtCellphone.PlaceholderText = "EJ. 3545432214";
            txtCellphone.Size = new Size(214, 33);
            txtCellphone.TabIndex = 9;
            txtCellphone.KeyPress += txtCellphone_KeyPress;
            // 
            // label3
            // 
            label3.BackColor = Color.Lime;
            label3.Font = new Font("Bodoni MT", 15.75F);
            label3.Location = new Point(6, 68);
            label3.Name = "label3";
            label3.Size = new Size(149, 24);
            label3.TabIndex = 8;
            label3.Text = "Celular:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.CharacterCasing = CharacterCasing.Upper;
            txtName.Font = new Font("Bodoni MT", 15.75F);
            txtName.Location = new Point(161, 26);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "EJ. ALBERTO MEJIA CORONADO";
            txtName.Size = new Size(537, 33);
            txtName.TabIndex = 4;
            txtName.KeyPress += txtName_KeyPress;
            // 
            // label1
            // 
            label1.BackColor = Color.Lime;
            label1.Font = new Font("Bodoni MT", 15.75F);
            label1.Location = new Point(6, 29);
            label1.Name = "label1";
            label1.Size = new Size(149, 24);
            label1.TabIndex = 3;
            label1.Text = "Nombre:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Gold;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Bodoni MT", 24F);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(728, 75);
            lblTitle.TabIndex = 15;
            lblTitle.Text = "REGISTRAR USUARIO";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtPasswordConfirm);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtPassword);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtUsername);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Bodoni MT", 15.75F);
            groupBox2.Location = new Point(12, 280);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(704, 159);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos empresariales";
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPasswordConfirm.Font = new Font("Bodoni MT", 15.75F);
            txtPasswordConfirm.Location = new Point(161, 111);
            txtPasswordConfirm.MaxLength = 10;
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PasswordChar = '*';
            txtPasswordConfirm.PlaceholderText = "EJ. ******";
            txtPasswordConfirm.Size = new Size(537, 33);
            txtPasswordConfirm.TabIndex = 10;
            // 
            // label7
            // 
            label7.BackColor = Color.Lime;
            label7.Font = new Font("Bodoni MT", 15.75F);
            label7.Location = new Point(6, 114);
            label7.Name = "label7";
            label7.Size = new Size(149, 24);
            label7.TabIndex = 9;
            label7.Text = "Confirmación:";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Font = new Font("Bodoni MT", 15.75F);
            txtPassword.Location = new Point(161, 72);
            txtPassword.MaxLength = 10;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "EJ. ******";
            txtPassword.Size = new Size(537, 33);
            txtPassword.TabIndex = 8;
            txtPassword.KeyPress += txtPassword_KeyPress;
            // 
            // label6
            // 
            label6.BackColor = Color.Lime;
            label6.Font = new Font("Bodoni MT", 15.75F);
            label6.Location = new Point(6, 75);
            label6.Name = "label6";
            label6.Size = new Size(149, 24);
            label6.TabIndex = 7;
            label6.Text = "Contraseña:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.CharacterCasing = CharacterCasing.Upper;
            txtUsername.Font = new Font("Bodoni MT", 15.75F);
            txtUsername.Location = new Point(161, 32);
            txtUsername.MaxLength = 10;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "EJ. ANTONIO";
            txtUsername.Size = new Size(537, 33);
            txtUsername.TabIndex = 6;
            txtUsername.KeyPress += txtUsername_KeyPress;
            // 
            // label5
            // 
            label5.BackColor = Color.Lime;
            label5.Font = new Font("Bodoni MT", 15.75F);
            label5.Location = new Point(6, 35);
            label5.Name = "label5";
            label5.Size = new Size(149, 24);
            label5.TabIndex = 5;
            label5.Text = "Usuario:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chkAdmin);
            groupBox3.Font = new Font("Bodoni MT", 15.75F);
            groupBox3.Location = new Point(12, 445);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(704, 83);
            groupBox3.TabIndex = 17;
            groupBox3.TabStop = false;
            groupBox3.Text = "Permisos";
            // 
            // chkAdmin
            // 
            chkAdmin.BackColor = Color.Lime;
            chkAdmin.Location = new Point(24, 32);
            chkAdmin.Name = "chkAdmin";
            chkAdmin.Size = new Size(160, 30);
            chkAdmin.TabIndex = 0;
            chkAdmin.Text = "Administrador";
            chkAdmin.UseVisualStyleBackColor = false;
            // 
            // btnClean
            // 
            btnClean.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClean.FlatAppearance.BorderColor = Color.Fuchsia;
            btnClean.FlatAppearance.BorderSize = 2;
            btnClean.FlatStyle = FlatStyle.Flat;
            btnClean.Font = new Font("Bodoni MT", 15.75F);
            btnClean.Location = new Point(401, 540);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(101, 40);
            btnClean.TabIndex = 20;
            btnClean.Text = "Limpiar";
            btnClean.UseVisualStyleBackColor = true;
            btnClean.Click += btnClean_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.FlatAppearance.BorderColor = Color.Red;
            btnCancel.FlatAppearance.BorderSize = 2;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Bodoni MT", 15.75F);
            btnCancel.Location = new Point(508, 540);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(101, 40);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnAccept
            // 
            btnAccept.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAccept.FlatAppearance.BorderColor = Color.Cyan;
            btnAccept.FlatAppearance.BorderSize = 2;
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Bodoni MT", 15.75F);
            btnAccept.Location = new Point(615, 540);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(101, 40);
            btnAccept.TabIndex = 18;
            btnAccept.Text = "Aceptar";
            btnAccept.UseVisualStyleBackColor = true;
            btnAccept.Click += btnAceptar_Click;
            // 
            // btnActivate
            // 
            btnActivate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnActivate.FlatAppearance.BorderColor = Color.Lime;
            btnActivate.FlatAppearance.BorderSize = 2;
            btnActivate.FlatStyle = FlatStyle.Flat;
            btnActivate.Font = new Font("Bodoni MT", 15.75F);
            btnActivate.Location = new Point(12, 540);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(249, 40);
            btnActivate.TabIndex = 25;
            btnActivate.Text = "Activar usuario";
            btnActivate.UseVisualStyleBackColor = true;
            btnActivate.Visible = false;
            btnActivate.Click += btnActivate_Click;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(728, 592);
            Controls.Add(btnActivate);
            Controls.Add(btnClean);
            Controls.Add(btnCancel);
            Controls.Add(btnAccept);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(lblTitle);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Label lblTitle;
        private TextBox txtName;
        private Label label1;
        private TextBox txtCellphone;
        private Label label3;
        private TextBox txtReferences;
        private Label label4;
        private GroupBox groupBox2;
        private TextBox txtUsername;
        private Label label5;
        private TextBox txtPassword;
        private Label label6;
        private TextBox txtPasswordConfirm;
        private Label label7;
        private GroupBox groupBox3;
        private CheckBox chkAdmin;
        private Button btnClean;
        private Button btnCancel;
        private Button btnAccept;
        private Button btnActivate;
    }
}