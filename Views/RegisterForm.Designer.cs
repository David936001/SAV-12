namespace VeloShop.Views
{
    partial class RegisterForm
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
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new Panel();
            this.labelTitreHeader = new Label();
            this.labelSousTitreHeader = new Label();
            this.panelCard = new Panel();
            this.labelTitreCard = new Label();
            this.label1 = new Label();
            this.lblLastName = new MaskedTextBox();
            this.label2 = new Label();
            this.lblFirstName = new TextBox();
            this.label3 = new Label();
            this.lblEmail = new TextBox();
            this.label4 = new Label();
            this.lblPassword = new TextBox();
            this.label5 = new Label();
            this.lblConfirmPassword = new TextBox();
            this.btnBackToLogin = new Button();
            this.btnCreateAccount = new Button();
            this.labelFooter = new Label();
            this.panelHeader.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.labelTitreHeader);
            this.panelHeader.Controls.Add(this.labelSousTitreHeader);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(800, 110);
            this.panelHeader.TabIndex = 0;
            // 
            // labelTitreHeader
            // 
            this.labelTitreHeader.AutoSize = true;
            this.labelTitreHeader.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelTitreHeader.ForeColor = Color.White;
            this.labelTitreHeader.Location = new Point(40, 15);
            this.labelTitreHeader.Name = "labelTitreHeader";
            this.labelTitreHeader.Size = new Size(260, 47);
            this.labelTitreHeader.TabIndex = 0;
            this.labelTitreHeader.Text = "🚴 VeloShop";
            // 
            // labelSousTitreHeader
            // 
            this.labelSousTitreHeader.AutoSize = true;
            this.labelSousTitreHeader.Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point);
            this.labelSousTitreHeader.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitreHeader.Location = new Point(45, 68);
            this.labelSousTitreHeader.Name = "labelSousTitreHeader";
            this.labelSousTitreHeader.Size = new Size(320, 19);
            this.labelSousTitreHeader.TabIndex = 1;
            this.labelSousTitreHeader.Text = "Créez votre compte en quelques secondes";
            // 
            // panelCard
            // 
            this.panelCard.BackColor = Color.White;
            this.panelCard.Controls.Add(this.labelTitreCard);
            this.panelCard.Controls.Add(this.label1);
            this.panelCard.Controls.Add(this.lblLastName);
            this.panelCard.Controls.Add(this.label2);
            this.panelCard.Controls.Add(this.lblFirstName);
            this.panelCard.Controls.Add(this.label3);
            this.panelCard.Controls.Add(this.lblEmail);
            this.panelCard.Controls.Add(this.label4);
            this.panelCard.Controls.Add(this.lblPassword);
            this.panelCard.Controls.Add(this.label5);
            this.panelCard.Controls.Add(this.lblConfirmPassword);
            this.panelCard.Controls.Add(this.btnBackToLogin);
            this.panelCard.Controls.Add(this.btnCreateAccount);
            this.panelCard.Location = new Point(100, 150);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new Size(600, 440);
            this.panelCard.TabIndex = 1;
            // 
            // labelTitreCard
            // 
            this.labelTitreCard.AutoSize = true;
            this.labelTitreCard.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelTitreCard.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreCard.Location = new Point(30, 25);
            this.labelTitreCard.Name = "labelTitreCard";
            this.labelTitreCard.Size = new Size(240, 32);
            this.labelTitreCard.TabIndex = 0;
            this.labelTitreCard.Text = "✨ Créer un compte";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.label1.ForeColor = Color.FromArgb(141, 110, 99);
            this.label1.Location = new Point(35, 80);
            this.label1.Name = "label1";
            this.label1.Size = new Size(80, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "👤 Nom";
            // 
            // lblLastName
            // 
            this.lblLastName.BorderStyle = BorderStyle.FixedSingle;
            this.lblLastName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblLastName.ForeColor = Color.FromArgb(62, 39, 35);
            this.lblLastName.Location = new Point(35, 105);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new Size(255, 27);
            this.lblLastName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.label2.ForeColor = Color.FromArgb(141, 110, 99);
            this.label2.Location = new Point(310, 80);
            this.label2.Name = "label2";
            this.label2.Size = new Size(100, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "👤 Prénom";
            // 
            // lblFirstName
            // 
            this.lblFirstName.BorderStyle = BorderStyle.FixedSingle;
            this.lblFirstName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblFirstName.ForeColor = Color.FromArgb(62, 39, 35);
            this.lblFirstName.Location = new Point(310, 105);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new Size(255, 27);
            this.lblFirstName.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.label3.ForeColor = Color.FromArgb(141, 110, 99);
            this.label3.Location = new Point(35, 155);
            this.label3.Name = "label3";
            this.label3.Size = new Size(90, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "📧 E-mail";
            // 
            // lblEmail
            // 
            this.lblEmail.BorderStyle = BorderStyle.FixedSingle;
            this.lblEmail.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblEmail.ForeColor = Color.FromArgb(62, 39, 35);
            this.lblEmail.Location = new Point(35, 180);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(530, 27);
            this.lblEmail.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.label4.ForeColor = Color.FromArgb(141, 110, 99);
            this.label4.Location = new Point(35, 230);
            this.label4.Name = "label4";
            this.label4.Size = new Size(140, 19);
            this.label4.TabIndex = 7;
            this.label4.Text = "🔑 Mot de passe";
            // 
            // lblPassword
            // 
            this.lblPassword.BorderStyle = BorderStyle.FixedSingle;
            this.lblPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblPassword.ForeColor = Color.FromArgb(62, 39, 35);
            this.lblPassword.Location = new Point(35, 255);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.PasswordChar = '*';
            this.lblPassword.Size = new Size(255, 27);
            this.lblPassword.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.label5.ForeColor = Color.FromArgb(141, 110, 99);
            this.label5.Location = new Point(310, 230);
            this.label5.Name = "label5";
            this.label5.Size = new Size(170, 19);
            this.label5.TabIndex = 9;
            this.label5.Text = "🔒 Confirmation";
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            this.lblConfirmPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblConfirmPassword.ForeColor = Color.FromArgb(62, 39, 35);
            this.lblConfirmPassword.Location = new Point(310, 255);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.PasswordChar = '*';
            this.lblConfirmPassword.Size = new Size(255, 27);
            this.lblConfirmPassword.TabIndex = 10;
            // 
            // btnBackToLogin
            // 
            this.btnBackToLogin.BackColor = Color.White;
            this.btnBackToLogin.Cursor = Cursors.Hand;
            this.btnBackToLogin.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.btnBackToLogin.FlatAppearance.BorderSize = 2;
            this.btnBackToLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 246, 240);
            this.btnBackToLogin.FlatStyle = FlatStyle.Flat;
            this.btnBackToLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnBackToLogin.ForeColor = Color.FromArgb(230, 126, 34);
            this.btnBackToLogin.Location = new Point(35, 350);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new Size(255, 45);
            this.btnBackToLogin.TabIndex = 11;
            this.btnBackToLogin.Text = "← Retour";
            this.btnBackToLogin.UseVisualStyleBackColor = false;
            // 
            // btnCreateAccount
            // 
            this.btnCreateAccount.BackColor = Color.FromArgb(230, 126, 34);
            this.btnCreateAccount.Cursor = Cursors.Hand;
            this.btnCreateAccount.FlatAppearance.BorderSize = 0;
            this.btnCreateAccount.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.btnCreateAccount.FlatStyle = FlatStyle.Flat;
            this.btnCreateAccount.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnCreateAccount.ForeColor = Color.White;
            this.btnCreateAccount.Location = new Point(310, 350);
            this.btnCreateAccount.Name = "btnCreateAccount";
            this.btnCreateAccount.Size = new Size(255, 45);
            this.btnCreateAccount.TabIndex = 12;
            this.btnCreateAccount.Text = "✨ Créer mon compte";
            this.btnCreateAccount.UseVisualStyleBackColor = false;
            this.btnCreateAccount.Click += new System.EventHandler(this.btnCreateAccount_Click);
            // 
            // labelFooter
            // 
            this.labelFooter.AutoSize = true;
            this.labelFooter.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point);
            this.labelFooter.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelFooter.Location = new Point(300, 610);
            this.labelFooter.Name = "labelFooter";
            this.labelFooter.Size = new Size(220, 13);
            this.labelFooter.TabIndex = 2;
            this.labelFooter.Text = "© 2025 VeloShop - Tous droits réservés";
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(800, 650);
            this.Controls.Add(this.labelFooter);
            this.Controls.Add(this.panelCard);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Créer un compte";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Panel panelCard;
        private Label labelTitreHeader;
        private Label labelSousTitreHeader;
        private Label labelTitreCard;
        private Label labelFooter;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnCreateAccount;
        private MaskedTextBox lblLastName;
        private TextBox lblFirstName;
        private TextBox lblEmail;
        private TextBox lblPassword;
        private TextBox lblConfirmPassword;
        private Button btnBackToLogin;
    }
}