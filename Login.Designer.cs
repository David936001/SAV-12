namespace VeloShop
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.label2 = new Label();
            this.labelSousTitreHeader = new Label();
            this.panelCard = new Panel();
            this.labelTitreCard = new Label();
            this.Nom = new Label();
            this.txtEmail = new TextBox();
            this.label1 = new Label();
            this.lblPassword = new TextBox();
            this.btnLogin = new Button();
            this.labelSeparateur = new Label();
            this.btnRegister = new Button();
            this.labelFooter = new Label();
            this.panelHeader.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.label2);
            this.panelHeader.Controls.Add(this.labelSousTitreHeader);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(800, 110);
            this.panelHeader.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point);
            this.label2.ForeColor = Color.White;
            this.label2.Location = new Point(40, 15);
            this.label2.Name = "label2";
            this.label2.Size = new Size(260, 47);
            this.label2.TabIndex = 0;
            this.label2.Text = "🚴 VeloShop";
            // 
            // labelSousTitreHeader
            // 
            this.labelSousTitreHeader.AutoSize = true;
            this.labelSousTitreHeader.Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point);
            this.labelSousTitreHeader.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitreHeader.Location = new Point(45, 68);
            this.labelSousTitreHeader.Name = "labelSousTitreHeader";
            this.labelSousTitreHeader.Size = new Size(230, 19);
            this.labelSousTitreHeader.TabIndex = 1;
            this.labelSousTitreHeader.Text = "Connectez-vous à votre compte";
            // 
            // panelCard
            // 
            this.panelCard.BackColor = Color.White;
            this.panelCard.Controls.Add(this.labelTitreCard);
            this.panelCard.Controls.Add(this.Nom);
            this.panelCard.Controls.Add(this.txtEmail);
            this.panelCard.Controls.Add(this.label1);
            this.panelCard.Controls.Add(this.lblPassword);
            this.panelCard.Controls.Add(this.btnLogin);
            this.panelCard.Controls.Add(this.labelSeparateur);
            this.panelCard.Controls.Add(this.btnRegister);
            this.panelCard.Location = new Point(200, 150);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new Size(400, 400);
            this.panelCard.TabIndex = 1;
            // 
            // labelTitreCard
            // 
            this.labelTitreCard.AutoSize = true;
            this.labelTitreCard.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelTitreCard.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreCard.Location = new Point(30, 25);
            this.labelTitreCard.Name = "labelTitreCard";
            this.labelTitreCard.Size = new Size(180, 32);
            this.labelTitreCard.TabIndex = 0;
            this.labelTitreCard.Text = "🔐 Connexion";
            // 
            // Nom
            // 
            this.Nom.AutoSize = true;
            this.Nom.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.Nom.ForeColor = Color.FromArgb(141, 110, 99);
            this.Nom.Location = new Point(35, 80);
            this.Nom.Name = "Nom";
            this.Nom.Size = new Size(90, 19);
            this.Nom.TabIndex = 1;
            this.Nom.Text = "📧 E-mail";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txtEmail.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.txtEmail.ForeColor = Color.FromArgb(62, 39, 35);
            this.txtEmail.Location = new Point(35, 105);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(330, 27);
            this.txtEmail.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.label1.ForeColor = Color.FromArgb(141, 110, 99);
            this.label1.Location = new Point(35, 150);
            this.label1.Name = "label1";
            this.label1.Size = new Size(140, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "🔑 Mot de passe";
            // 
            // lblPassword
            // 
            this.lblPassword.BorderStyle = BorderStyle.FixedSingle;
            this.lblPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblPassword.ForeColor = Color.FromArgb(62, 39, 35);
            this.lblPassword.Location = new Point(35, 175);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.PasswordChar = '*';
            this.lblPassword.Size = new Size(330, 27);
            this.lblPassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = Color.FromArgb(230, 126, 34);
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(35, 230);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(330, 42);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Se connecter";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // labelSeparateur
            // 
            this.labelSeparateur.AutoSize = true;
            this.labelSeparateur.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            this.labelSeparateur.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelSeparateur.Location = new Point(175, 285);
            this.labelSeparateur.Name = "labelSeparateur";
            this.labelSeparateur.Size = new Size(50, 15);
            this.labelSeparateur.TabIndex = 6;
            this.labelSeparateur.Text = "──── ou ────";
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = Color.White;
            this.btnRegister.Cursor = Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.btnRegister.FlatAppearance.BorderSize = 2;
            this.btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 246, 240);
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnRegister.ForeColor = Color.FromArgb(230, 126, 34);
            this.btnRegister.Location = new Point(35, 315);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(330, 42);
            this.btnRegister.TabIndex = 7;
            this.btnRegister.Text = "Créer un compte";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // labelFooter
            // 
            this.labelFooter.AutoSize = true;
            this.labelFooter.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point);
            this.labelFooter.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelFooter.Location = new Point(300, 570);
            this.labelFooter.Name = "labelFooter";
            this.labelFooter.Size = new Size(220, 13);
            this.labelFooter.TabIndex = 2;
            this.labelFooter.Text = "© 2025 VeloShop - Tous droits réservés";
            // 
            // Login
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(800, 600);
            this.Controls.Add(this.labelFooter);
            this.Controls.Add(this.panelCard);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Connexion";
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
        private Label labelTitreCard;
        private Label labelFooter;
        private Label labelSousTitreHeader;
        private Label labelSeparateur;
        private Label Nom;
        private Label label1;
        private Button btnLogin;
        private Button btnRegister;
        private TextBox txtEmail;
        private TextBox lblPassword;
        private Label label2;
    }
}