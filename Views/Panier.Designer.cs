namespace VeloShop.Views
{
    partial class Panier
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
            this.panelArticles = new Panel();
            this.labelTitreArticles = new Label();
            this.flowLayoutPanelArticles = new FlowLayoutPanel();
            this.labelVide = new Label();
            this.panelTotaux = new Panel();
            this.labelSousTotalTitre = new Label();
            this.labelSousTotalValeur = new Label();
            this.labelCodePromoTitre = new Label();
            this.txtCodePromo = new TextBox();
            this.buttonAppliquerCode = new Button();
            this.labelCodePromoStatus = new Label();
            this.labelLivraisonTitre = new Label();
            this.labelLivraisonValeur = new Label();
            this.panelSeparateur = new Panel();
            this.labelTotalTitre = new Label();
            this.labelTotalValeur = new Label();
            this.label1 = new Label();
            this.button2 = new Button();
            this.button1 = new Button();
            this.panelHeader.SuspendLayout();
            this.panelArticles.SuspendLayout();
            this.panelTotaux.SuspendLayout();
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
            this.labelTitreHeader.Size = new Size(300, 54);
            this.labelTitreHeader.TabIndex = 0;
            this.labelTitreHeader.Text = "🛒 Mon Panier";
            // 
            // labelSousTitreHeader
            // 
            this.labelSousTitreHeader.AutoSize = true;
            this.labelSousTitreHeader.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelSousTitreHeader.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitreHeader.Location = new Point(35, 65);
            this.labelSousTitreHeader.Name = "labelSousTitreHeader";
            this.labelSousTitreHeader.Size = new Size(330, 23);
            this.labelSousTitreHeader.TabIndex = 1;
            this.labelSousTitreHeader.Text = "Retrouvez tous vos articles sélectionnés";
            // 
            // panelArticles
            // 
            this.panelArticles.BackColor = Color.White;
            this.panelArticles.Controls.Add(this.labelTitreArticles);
            this.panelArticles.Controls.Add(this.flowLayoutPanelArticles);
            this.panelArticles.Controls.Add(this.labelVide);
            this.panelArticles.Location = new Point(30, 130);
            this.panelArticles.Name = "panelArticles";
            this.panelArticles.Size = new Size(940, 380);
            this.panelArticles.TabIndex = 1;
            // 
            // labelTitreArticles
            // 
            this.labelTitreArticles.AutoSize = true;
            this.labelTitreArticles.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreArticles.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreArticles.Location = new Point(25, 20);
            this.labelTitreArticles.Name = "labelTitreArticles";
            this.labelTitreArticles.Size = new Size(220, 32);
            this.labelTitreArticles.TabIndex = 0;
            this.labelTitreArticles.Text = "🛍 Vos articles";
            // 
            // flowLayoutPanelArticles
            // 
            this.flowLayoutPanelArticles.AutoScroll = true;
            this.flowLayoutPanelArticles.BackColor = Color.White;
            this.flowLayoutPanelArticles.FlowDirection = FlowDirection.TopDown;
            this.flowLayoutPanelArticles.Location = new Point(25, 65);
            this.flowLayoutPanelArticles.Name = "flowLayoutPanelArticles";
            this.flowLayoutPanelArticles.Size = new Size(890, 295);
            this.flowLayoutPanelArticles.TabIndex = 1;
            this.flowLayoutPanelArticles.WrapContents = false;
            // 
            // labelVide
            // 
            this.labelVide.AutoSize = true;
            this.labelVide.Font = new Font("Segoe UI", 14F, FontStyle.Italic);
            this.labelVide.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelVide.Location = new Point(330, 170);
            this.labelVide.Name = "labelVide";
            this.labelVide.Size = new Size(280, 32);
            this.labelVide.TabIndex = 2;
            this.labelVide.Text = "🛒 Votre panier est vide";
            // 
            // panelTotaux
            // 
            this.panelTotaux.BackColor = Color.White;
            this.panelTotaux.Controls.Add(this.labelSousTotalTitre);
            this.panelTotaux.Controls.Add(this.labelSousTotalValeur);
            this.panelTotaux.Controls.Add(this.labelCodePromoTitre);
            this.panelTotaux.Controls.Add(this.txtCodePromo);
            this.panelTotaux.Controls.Add(this.buttonAppliquerCode);
            this.panelTotaux.Controls.Add(this.labelCodePromoStatus);
            this.panelTotaux.Controls.Add(this.labelLivraisonTitre);
            this.panelTotaux.Controls.Add(this.labelLivraisonValeur);
            this.panelTotaux.Controls.Add(this.panelSeparateur);
            this.panelTotaux.Controls.Add(this.labelTotalTitre);
            this.panelTotaux.Controls.Add(this.labelTotalValeur);
            this.panelTotaux.Location = new Point(550, 525);
            this.panelTotaux.Name = "panelTotaux";
            this.panelTotaux.Size = new Size(420, 260);
            this.panelTotaux.TabIndex = 2;
            // 
            // labelSousTotalTitre
            // 
            this.labelSousTotalTitre.AutoSize = true;
            this.labelSousTotalTitre.Font = new Font("Segoe UI", 11F);
            this.labelSousTotalTitre.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelSousTotalTitre.Location = new Point(25, 15);
            this.labelSousTotalTitre.Name = "labelSousTotalTitre";
            this.labelSousTotalTitre.Size = new Size(120, 25);
            this.labelSousTotalTitre.TabIndex = 0;
            this.labelSousTotalTitre.Text = "Sous-total :";
            // 
            // labelSousTotalValeur
            // 
            this.labelSousTotalValeur.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.labelSousTotalValeur.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelSousTotalValeur.Location = new Point(200, 15);
            this.labelSousTotalValeur.Name = "labelSousTotalValeur";
            this.labelSousTotalValeur.Size = new Size(200, 25);
            this.labelSousTotalValeur.TabIndex = 1;
            this.labelSousTotalValeur.Text = "0.00 €";
            this.labelSousTotalValeur.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelCodePromoTitre
            // 
            this.labelCodePromoTitre.AutoSize = true;
            this.labelCodePromoTitre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelCodePromoTitre.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelCodePromoTitre.Location = new Point(25, 55);
            this.labelCodePromoTitre.Name = "labelCodePromoTitre";
            this.labelCodePromoTitre.Size = new Size(160, 23);
            this.labelCodePromoTitre.TabIndex = 2;
            this.labelCodePromoTitre.Text = "🎁 Code promo";
            // 
            // txtCodePromo
            // 
            this.txtCodePromo.BorderStyle = BorderStyle.FixedSingle;
            this.txtCodePromo.CharacterCasing = CharacterCasing.Upper;
            this.txtCodePromo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.txtCodePromo.ForeColor = Color.FromArgb(62, 39, 35);
            this.txtCodePromo.Location = new Point(25, 82);
            this.txtCodePromo.Name = "txtCodePromo";
            this.txtCodePromo.PlaceholderText = "Entrez votre code...";
            this.txtCodePromo.Size = new Size(240, 32);
            this.txtCodePromo.TabIndex = 3;
            this.txtCodePromo.KeyDown += txtCodePromo_KeyDown;
            // 
            // buttonAppliquerCode
            // 
            this.buttonAppliquerCode.BackColor = Color.FromArgb(230, 126, 34);
            this.buttonAppliquerCode.Cursor = Cursors.Hand;
            this.buttonAppliquerCode.FlatAppearance.BorderSize = 0;
            this.buttonAppliquerCode.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.buttonAppliquerCode.FlatStyle = FlatStyle.Flat;
            this.buttonAppliquerCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonAppliquerCode.ForeColor = Color.White;
            this.buttonAppliquerCode.Location = new Point(275, 82);
            this.buttonAppliquerCode.Name = "buttonAppliquerCode";
            this.buttonAppliquerCode.Size = new Size(125, 32);
            this.buttonAppliquerCode.TabIndex = 4;
            this.buttonAppliquerCode.Text = "✓ Appliquer";
            this.buttonAppliquerCode.UseVisualStyleBackColor = false;
            this.buttonAppliquerCode.Click += buttonAppliquerCode_Click;
            // 
            // labelCodePromoStatus
            // 
            this.labelCodePromoStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.labelCodePromoStatus.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelCodePromoStatus.Location = new Point(25, 118);
            this.labelCodePromoStatus.Name = "labelCodePromoStatus";
            this.labelCodePromoStatus.Size = new Size(375, 22);
            this.labelCodePromoStatus.TabIndex = 5;
            this.labelCodePromoStatus.Text = "";
            this.labelCodePromoStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelLivraisonTitre
            // 
            this.labelLivraisonTitre.AutoSize = true;
            this.labelLivraisonTitre.Font = new Font("Segoe UI", 11F);
            this.labelLivraisonTitre.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelLivraisonTitre.Location = new Point(25, 150);
            this.labelLivraisonTitre.Name = "labelLivraisonTitre";
            this.labelLivraisonTitre.Size = new Size(120, 25);
            this.labelLivraisonTitre.TabIndex = 6;
            this.labelLivraisonTitre.Text = "Livraison :";
            // 
            // labelLivraisonValeur
            // 
            this.labelLivraisonValeur.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.labelLivraisonValeur.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelLivraisonValeur.Location = new Point(200, 150);
            this.labelLivraisonValeur.Name = "labelLivraisonValeur";
            this.labelLivraisonValeur.Size = new Size(200, 25);
            this.labelLivraisonValeur.TabIndex = 7;
            this.labelLivraisonValeur.Text = "5.90 €";
            this.labelLivraisonValeur.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelSeparateur
            // 
            this.panelSeparateur.BackColor = Color.FromArgb(230, 126, 34);
            this.panelSeparateur.Location = new Point(25, 185);
            this.panelSeparateur.Name = "panelSeparateur";
            this.panelSeparateur.Size = new Size(375, 2);
            this.panelSeparateur.TabIndex = 8;
            // 
            // labelTotalTitre
            // 
            this.labelTotalTitre.AutoSize = true;
            this.labelTotalTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTotalTitre.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTotalTitre.Location = new Point(25, 205);
            this.labelTotalTitre.Name = "labelTotalTitre";
            this.labelTotalTitre.Size = new Size(100, 32);
            this.labelTotalTitre.TabIndex = 9;
            this.labelTotalTitre.Text = "TOTAL :";
            // 
            // labelTotalValeur
            // 
            this.labelTotalValeur.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.labelTotalValeur.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelTotalValeur.Location = new Point(170, 200);
            this.labelTotalValeur.Name = "labelTotalValeur";
            this.labelTotalValeur.Size = new Size(230, 45);
            this.labelTotalValeur.TabIndex = 10;
            this.labelTotalValeur.Text = "0.00 €";
            this.labelTotalValeur.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.label1.ForeColor = Color.FromArgb(180, 160, 150);
            this.label1.Location = new Point(30, 795);
            this.label1.Name = "label1";
            this.label1.Size = new Size(240, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "© 2025 VeloShop - Tous droits réservés";
            // 
            // button2
            // 
            this.button2.BackColor = Color.White;
            this.button2.Cursor = Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button2.FlatAppearance.BorderSize = 2;
            this.button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 246, 240);
            this.button2.FlatStyle = FlatStyle.Flat;
            this.button2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.button2.ForeColor = Color.FromArgb(230, 126, 34);
            this.button2.Location = new Point(30, 540);
            this.button2.Name = "button2";
            this.button2.Size = new Size(250, 50);
            this.button2.TabIndex = 3;
            this.button2.Text = "← Continuer mes achats";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = Color.FromArgb(230, 126, 34);
            this.button1.Cursor = Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.button1.FlatStyle = FlatStyle.Flat;
            this.button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.button1.ForeColor = Color.White;
            this.button1.Location = new Point(30, 605);
            this.button1.Name = "button1";
            this.button1.Size = new Size(250, 55);
            this.button1.TabIndex = 4;
            this.button1.Text = "🛒 Finaliser ma commande →";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Panier
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(1000, 840);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelTotaux);
            this.Controls.Add(this.panelArticles);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Panier";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Mon Panier";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelArticles.ResumeLayout(false);
            this.panelArticles.PerformLayout();
            this.panelTotaux.ResumeLayout(false);
            this.panelTotaux.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Panel panelArticles;
        private Panel panelTotaux;
        private Label labelTitreHeader;
        private Label labelSousTitreHeader;
        private Label labelTitreArticles;
        private Label labelVide;
        private FlowLayoutPanel flowLayoutPanelArticles;
        private Label labelSousTotalTitre;
        private Label labelSousTotalValeur;
        private Label labelCodePromoTitre;
        private TextBox txtCodePromo;
        private Button buttonAppliquerCode;
        private Label labelCodePromoStatus;
        private Label labelLivraisonTitre;
        private Label labelLivraisonValeur;
        private Panel panelSeparateur;
        private Label labelTotalTitre;
        private Label labelTotalValeur;
        private Label label1;
        private Button button2;
        private Button button1;
    }
}