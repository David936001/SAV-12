namespace VeloShop.Views
{
    partial class ReclamationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new Panel();
            this.labelTitreHeader = new Label();
            this.labelSousTitreHeader = new Label();
            this.panelClient = new Panel();
            this.labelTitreClient = new Label();
            this.labelNom = new Label();
            this.txtNom = new TextBox();
            this.labelEmail = new Label();
            this.txtEmail = new TextBox();
            this.labelTelephone = new Label();
            this.txtTelephone = new TextBox();
            this.panelType = new Panel();
            this.labelTitreType = new Label();
            this.radioReparation = new RadioButton();
            this.radioEchange = new RadioButton();
            this.radioRetour = new RadioButton();
            this.radioAutre = new RadioButton();
            this.panelProduit = new Panel();
            this.labelTitreProduit = new Label();
            this.comboBoxProduit = new ComboBox();
            this.panelDescription = new Panel();
            this.labelTitreDescription = new Label();
            this.txtDescription = new TextBox();
            this.buttonAnnuler = new Button();
            this.buttonEnvoyer = new Button();
            this.panelHeader.SuspendLayout();
            this.panelClient.SuspendLayout();
            this.panelType.SuspendLayout();
            this.panelProduit.SuspendLayout();
            this.panelDescription.SuspendLayout();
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
            this.panelHeader.Size = new Size(1000, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // labelTitreHeader
            // 
            this.labelTitreHeader.AutoSize = true;
            this.labelTitreHeader.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.labelTitreHeader.ForeColor = Color.White;
            this.labelTitreHeader.Location = new Point(30, 15);
            this.labelTitreHeader.Name = "labelTitreHeader";
            this.labelTitreHeader.Size = new Size(320, 54);
            this.labelTitreHeader.TabIndex = 0;
            this.labelTitreHeader.Text = "🛠️ Réclamation";
            // 
            // labelSousTitreHeader
            // 
            this.labelSousTitreHeader.AutoSize = true;
            this.labelSousTitreHeader.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelSousTitreHeader.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitreHeader.Location = new Point(35, 68);
            this.labelSousTitreHeader.Name = "labelSousTitreHeader";
            this.labelSousTitreHeader.Size = new Size(380, 23);
            this.labelSousTitreHeader.TabIndex = 1;
            this.labelSousTitreHeader.Text = "Signalez un problème avec votre commande";
            // 
            // panelClient
            // 
            this.panelClient.BackColor = Color.White;
            this.panelClient.Controls.Add(this.labelTitreClient);
            this.panelClient.Controls.Add(this.labelNom);
            this.panelClient.Controls.Add(this.txtNom);
            this.panelClient.Controls.Add(this.labelEmail);
            this.panelClient.Controls.Add(this.txtEmail);
            this.panelClient.Controls.Add(this.labelTelephone);
            this.panelClient.Controls.Add(this.txtTelephone);
            this.panelClient.Location = new Point(30, 130);
            this.panelClient.Name = "panelClient";
            this.panelClient.Size = new Size(460, 230);
            this.panelClient.TabIndex = 1;
            // 
            // labelTitreClient
            // 
            this.labelTitreClient.AutoSize = true;
            this.labelTitreClient.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreClient.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreClient.Location = new Point(20, 15);
            this.labelTitreClient.Name = "labelTitreClient";
            this.labelTitreClient.Size = new Size(250, 32);
            this.labelTitreClient.TabIndex = 0;
            this.labelTitreClient.Text = "👤 Informations Client";
            // 
            // labelNom
            // 
            this.labelNom.AutoSize = true;
            this.labelNom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelNom.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelNom.Location = new Point(20, 55);
            this.labelNom.Name = "labelNom";
            this.labelNom.Size = new Size(100, 23);
            this.labelNom.TabIndex = 1;
            this.labelNom.Text = "👤 Nom";
            // 
            // txtNom
            // 
            this.txtNom.BorderStyle = BorderStyle.FixedSingle;
            this.txtNom.Font = new Font("Segoe UI", 11F);
            this.txtNom.ForeColor = Color.FromArgb(62, 39, 35);
            this.txtNom.Location = new Point(20, 82);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new Size(420, 32);
            this.txtNom.TabIndex = 2;
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelEmail.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelEmail.Location = new Point(20, 120);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new Size(120, 23);
            this.labelEmail.TabIndex = 3;
            this.labelEmail.Text = "📧 Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txtEmail.Font = new Font("Segoe UI", 11F);
            this.txtEmail.ForeColor = Color.FromArgb(62, 39, 35);
            this.txtEmail.Location = new Point(20, 147);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(420, 32);
            this.txtEmail.TabIndex = 4;
            // 
            // labelTelephone
            // 
            this.labelTelephone.AutoSize = true;
            this.labelTelephone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelTelephone.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelTelephone.Location = new Point(20, 185);
            this.labelTelephone.Name = "labelTelephone";
            this.labelTelephone.Size = new Size(130, 23);
            this.labelTelephone.TabIndex = 5;
            this.labelTelephone.Text = "📱 Téléphone";
            // 
            // txtTelephone
            // 
            this.txtTelephone.BorderStyle = BorderStyle.FixedSingle;
            this.txtTelephone.Font = new Font("Segoe UI", 11F);
            this.txtTelephone.ForeColor = Color.FromArgb(62, 39, 35);
            this.txtTelephone.Location = new Point(20, 185);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new Size(420, 32);
            this.txtTelephone.TabIndex = 6;
            this.txtTelephone.Visible = false;
            // 
            // panelType
            // 
            this.panelType.BackColor = Color.White;
            this.panelType.Controls.Add(this.labelTitreType);
            this.panelType.Controls.Add(this.radioReparation);
            this.panelType.Controls.Add(this.radioEchange);
            this.panelType.Controls.Add(this.radioRetour);
            this.panelType.Controls.Add(this.radioAutre);
            this.panelType.Location = new Point(510, 130);
            this.panelType.Name = "panelType";
            this.panelType.Size = new Size(460, 230);
            this.panelType.TabIndex = 2;
            // 
            // labelTitreType
            // 
            this.labelTitreType.AutoSize = true;
            this.labelTitreType.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreType.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreType.Location = new Point(20, 15);
            this.labelTitreType.Name = "labelTitreType";
            this.labelTitreType.Size = new Size(300, 32);
            this.labelTitreType.TabIndex = 0;
            this.labelTitreType.Text = "🔧 Type de réclamation";
            // 
            // radioReparation
            // 
            this.radioReparation.AutoSize = true;
            this.radioReparation.Font = new Font("Segoe UI", 11F);
            this.radioReparation.ForeColor = Color.FromArgb(62, 39, 35);
            this.radioReparation.Location = new Point(20, 60);
            this.radioReparation.Name = "radioReparation";
            this.radioReparation.Size = new Size(200, 29);
            this.radioReparation.TabIndex = 1;
            this.radioReparation.Text = "🔧 Réparation";
            this.radioReparation.UseVisualStyleBackColor = true;
            // 
            // radioEchange
            // 
            this.radioEchange.AutoSize = true;
            this.radioEchange.Font = new Font("Segoe UI", 11F);
            this.radioEchange.ForeColor = Color.FromArgb(62, 39, 35);
            this.radioEchange.Location = new Point(20, 100);
            this.radioEchange.Name = "radioEchange";
            this.radioEchange.Size = new Size(200, 29);
            this.radioEchange.TabIndex = 2;
            this.radioEchange.Text = "🔄 Échange";
            this.radioEchange.UseVisualStyleBackColor = true;
            // 
            // radioRetour
            // 
            this.radioRetour.AutoSize = true;
            this.radioRetour.Font = new Font("Segoe UI", 11F);
            this.radioRetour.ForeColor = Color.FromArgb(62, 39, 35);
            this.radioRetour.Location = new Point(20, 140);
            this.radioRetour.Name = "radioRetour";
            this.radioRetour.Size = new Size(250, 29);
            this.radioRetour.TabIndex = 3;
            this.radioRetour.Text = "💰 Retour / Remboursement";
            this.radioRetour.UseVisualStyleBackColor = true;
            // 
            // radioAutre
            // 
            this.radioAutre.AutoSize = true;
            this.radioAutre.Font = new Font("Segoe UI", 11F);
            this.radioAutre.ForeColor = Color.FromArgb(62, 39, 35);
            this.radioAutre.Location = new Point(20, 180);
            this.radioAutre.Name = "radioAutre";
            this.radioAutre.Size = new Size(150, 29);
            this.radioAutre.TabIndex = 4;
            this.radioAutre.Text = "❓ Autre";
            this.radioAutre.UseVisualStyleBackColor = true;
            // 
            // panelProduit
            // 
            this.panelProduit.BackColor = Color.White;
            this.panelProduit.Controls.Add(this.labelTitreProduit);
            this.panelProduit.Controls.Add(this.comboBoxProduit);
            this.panelProduit.Location = new Point(30, 380);
            this.panelProduit.Name = "panelProduit";
            this.panelProduit.Size = new Size(940, 90);
            this.panelProduit.TabIndex = 3;
            // 
            // labelTitreProduit
            // 
            this.labelTitreProduit.AutoSize = true;
            this.labelTitreProduit.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreProduit.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreProduit.Location = new Point(20, 10);
            this.labelTitreProduit.Name = "labelTitreProduit";
            this.labelTitreProduit.Size = new Size(250, 32);
            this.labelTitreProduit.TabIndex = 0;
            this.labelTitreProduit.Text = "📦 Produit concerné";
            // 
            // comboBoxProduit
            // 
            this.comboBoxProduit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxProduit.Font = new Font("Segoe UI", 11F);
            this.comboBoxProduit.ForeColor = Color.FromArgb(62, 39, 35);
            this.comboBoxProduit.FormattingEnabled = true;
            this.comboBoxProduit.Location = new Point(20, 45);
            this.comboBoxProduit.Name = "comboBoxProduit";
            this.comboBoxProduit.Size = new Size(900, 33);
            this.comboBoxProduit.TabIndex = 1;
            // 
            // panelDescription
            // 
            this.panelDescription.BackColor = Color.White;
            this.panelDescription.Controls.Add(this.labelTitreDescription);
            this.panelDescription.Controls.Add(this.txtDescription);
            this.panelDescription.Location = new Point(30, 490);
            this.panelDescription.Name = "panelDescription";
            this.panelDescription.Size = new Size(940, 210);
            this.panelDescription.TabIndex = 4;
            // 
            // labelTitreDescription
            // 
            this.labelTitreDescription.AutoSize = true;
            this.labelTitreDescription.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreDescription.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreDescription.Location = new Point(20, 10);
            this.labelTitreDescription.Name = "labelTitreDescription";
            this.labelTitreDescription.Size = new Size(300, 32);
            this.labelTitreDescription.TabIndex = 0;
            this.labelTitreDescription.Text = "📝 Description du problème";
            // 
            // txtDescription
            // 
            this.txtDescription.BorderStyle = BorderStyle.FixedSingle;
            this.txtDescription.Font = new Font("Segoe UI", 11F);
            this.txtDescription.ForeColor = Color.FromArgb(62, 39, 35);
            this.txtDescription.Location = new Point(20, 45);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PlaceholderText = "Décrivez votre problème en détail...";
            this.txtDescription.Size = new Size(900, 140);
            this.txtDescription.TabIndex = 1;
            // 
            // buttonAnnuler
            // 
            this.buttonAnnuler.BackColor = Color.White;
            this.buttonAnnuler.Cursor = Cursors.Hand;
            this.buttonAnnuler.FlatAppearance.BorderColor = Color.FromArgb(141, 110, 99);
            this.buttonAnnuler.FlatAppearance.BorderSize = 2;
            this.buttonAnnuler.FlatStyle = FlatStyle.Flat;
            this.buttonAnnuler.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.buttonAnnuler.ForeColor = Color.FromArgb(141, 110, 99);
            this.buttonAnnuler.Location = new Point(30, 720);
            this.buttonAnnuler.Name = "buttonAnnuler";
            this.buttonAnnuler.Size = new Size(250, 55);
            this.buttonAnnuler.TabIndex = 5;
            this.buttonAnnuler.Text = "← Annuler";
            this.buttonAnnuler.UseVisualStyleBackColor = false;
            this.buttonAnnuler.Click += buttonAnnuler_Click;
            // 
            // buttonEnvoyer
            // 
            this.buttonEnvoyer.BackColor = Color.FromArgb(230, 126, 34);
            this.buttonEnvoyer.Cursor = Cursors.Hand;
            this.buttonEnvoyer.FlatAppearance.BorderSize = 0;
            this.buttonEnvoyer.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.buttonEnvoyer.FlatStyle = FlatStyle.Flat;
            this.buttonEnvoyer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.buttonEnvoyer.ForeColor = Color.White;
            this.buttonEnvoyer.Location = new Point(720, 720);
            this.buttonEnvoyer.Name = "buttonEnvoyer";
            this.buttonEnvoyer.Size = new Size(250, 55);
            this.buttonEnvoyer.TabIndex = 6;
            this.buttonEnvoyer.Text = "📤 Envoyer la réclamation";
            this.buttonEnvoyer.UseVisualStyleBackColor = false;
            this.buttonEnvoyer.Click += buttonEnvoyer_Click;
            // 
            // ReclamationForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(1000, 810);
            this.Controls.Add(this.buttonEnvoyer);
            this.Controls.Add(this.buttonAnnuler);
            this.Controls.Add(this.panelDescription);
            this.Controls.Add(this.panelProduit);
            this.Controls.Add(this.panelType);
            this.Controls.Add(this.panelClient);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReclamationForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Réclamation";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelClient.ResumeLayout(false);
            this.panelClient.PerformLayout();
            this.panelType.ResumeLayout(false);
            this.panelType.PerformLayout();
            this.panelProduit.ResumeLayout(false);
            this.panelProduit.PerformLayout();
            this.panelDescription.ResumeLayout(false);
            this.panelDescription.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitreHeader;
        private Label labelSousTitreHeader;
        private Panel panelClient;
        private Label labelTitreClient;
        private Label labelNom;
        private TextBox txtNom;
        private Label labelEmail;
        private TextBox txtEmail;
        private Label labelTelephone;
        private TextBox txtTelephone;
        private Panel panelType;
        private Label labelTitreType;
        private RadioButton radioReparation;
        private RadioButton radioEchange;
        private RadioButton radioRetour;
        private RadioButton radioAutre;
        private Panel panelProduit;
        private Label labelTitreProduit;
        private ComboBox comboBoxProduit;
        private Panel panelDescription;
        private Label labelTitreDescription;
        private TextBox txtDescription;
        private Button buttonAnnuler;
        private Button buttonEnvoyer;
    }
}