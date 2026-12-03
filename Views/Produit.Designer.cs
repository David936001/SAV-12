namespace VeloShop.Views
{
    partial class Produit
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
            panelHeader = new Panel();
            labelTitreHeader = new Label();
            labelSousTitre = new Label();
            pictureLogo = new PictureBox();
            buttonReclamation = new Button();
            buttonPanier = new Button();
            panelToolbar = new Panel();
            labelRecherche = new Label();
            txtRecherche = new TextBox();
            labelCategorie = new Label();
            comboBoxCategorie = new ComboBox();
            labelTri = new Label();
            comboBoxTri = new ComboBox();
            panelCards = new Panel();
            labelTitrePromo = new Label();
            panelCard1 = new Panel();
            labelBadgePromo1 = new Label();
            labelPrixBarre1 = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            buttonVTT = new Button();
            panelCard2 = new Panel();
            labelBadgePromo2 = new Label();
            labelPrixBarre2 = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            button2 = new Button();
            panelCard3 = new Panel();
            labelBadgePromo3 = new Label();
            labelPrixBarre3 = new Label();
            pictureBox3 = new PictureBox();
            label3 = new Label();
            button4 = new Button();
            panelCard4 = new Panel();
            labelBadgePromo4 = new Label();
            labelPrixBarre4 = new Label();
            pictureBox4 = new PictureBox();
            label4 = new Label();
            button3 = new Button();
            panelCard5 = new Panel();
            labelBadgePromo5 = new Label();
            labelPrixBarre5 = new Label();
            pictureBox6 = new PictureBox();
            label6 = new Label();
            button6 = new Button();
            panelCard6 = new Panel();
            labelBadgePromo6 = new Label();
            labelPrixBarre6 = new Label();
            pictureBox5 = new PictureBox();
            label5 = new Label();
            button5 = new Button();
            labelAucunResultat = new Label();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureLogo).BeginInit();
            panelToolbar.SuspendLayout();
            panelCards.SuspendLayout();
            panelCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panelCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panelCard4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panelCard5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            panelCard6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            panelHeader.Controls.Add(labelTitreHeader);
            panelHeader.Controls.Add(labelSousTitre);
            panelHeader.Controls.Add(pictureLogo);
            panelHeader.Controls.Add(buttonReclamation);
            panelHeader.Controls.Add(buttonPanier);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1280, 100);
            panelHeader.TabIndex = 0;
            // 
            // labelTitreHeader
            // 
            labelTitreHeader.AutoSize = true;
            labelTitreHeader.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            labelTitreHeader.ForeColor = Color.White;
            labelTitreHeader.Location = new Point(115, 20);
            labelTitreHeader.Name = "labelTitreHeader";
            labelTitreHeader.Size = new Size(250, 50);
            labelTitreHeader.TabIndex = 1;
            labelTitreHeader.Text = "🚴 VeloShop";
            // 
            // labelSousTitre
            // 
            labelSousTitre.AutoSize = true;
            labelSousTitre.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            labelSousTitre.ForeColor = Color.FromArgb(230, 126, 34);
            labelSousTitre.Location = new Point(120, 62);
            labelSousTitre.Name = "labelSousTitre";
            labelSousTitre.Size = new Size(244, 23);
            labelSousTitre.TabIndex = 2;
            labelSousTitre.Text = "Votre boutique de vélos en ligne";
            // 
            // pictureLogo
            // 
            pictureLogo.BackColor = Color.Transparent;
            pictureLogo.Image = Properties.Resources.VTT2;
            pictureLogo.Location = new Point(30, 15);
            pictureLogo.Name = "pictureLogo";
            pictureLogo.Size = new Size(70, 70);
            pictureLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureLogo.TabIndex = 0;
            pictureLogo.TabStop = false;
            // 
            // buttonReclamation
            // 
            buttonReclamation.BackColor = Color.FromArgb(230, 126, 34);
            buttonReclamation.Cursor = Cursors.Hand;
            buttonReclamation.FlatAppearance.BorderSize = 0;
            buttonReclamation.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            buttonReclamation.FlatStyle = FlatStyle.Flat;
            buttonReclamation.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonReclamation.ForeColor = Color.White;
            buttonReclamation.Location = new Point(870, 25);
            buttonReclamation.Name = "buttonReclamation";
            buttonReclamation.Size = new Size(170, 50);
            buttonReclamation.TabIndex = 4;
            buttonReclamation.Text = "🛠️ Réclamation";
            buttonReclamation.UseVisualStyleBackColor = false;
            buttonReclamation.Click += buttonReclamation_Click;
            // 
            // buttonPanier
            // 
            buttonPanier.BackColor = Color.FromArgb(230, 126, 34);
            buttonPanier.Cursor = Cursors.Hand;
            buttonPanier.FlatAppearance.BorderSize = 0;
            buttonPanier.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            buttonPanier.FlatStyle = FlatStyle.Flat;
            buttonPanier.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonPanier.ForeColor = Color.White;
            buttonPanier.Location = new Point(1060, 25);
            buttonPanier.Name = "buttonPanier";
            buttonPanier.Size = new Size(190, 50);
            buttonPanier.TabIndex = 3;
            buttonPanier.Text = "🛒 Mon Panier";
            buttonPanier.UseVisualStyleBackColor = false;
            buttonPanier.Click += buttonPanier_Click;
            // 
            // panelToolbar
            // 
            panelToolbar.BackColor = Color.White;
            panelToolbar.Controls.Add(labelRecherche);
            panelToolbar.Controls.Add(txtRecherche);
            panelToolbar.Controls.Add(labelCategorie);
            panelToolbar.Controls.Add(comboBoxCategorie);
            panelToolbar.Controls.Add(labelTri);
            panelToolbar.Controls.Add(comboBoxTri);
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Location = new Point(0, 100);
            panelToolbar.Name = "panelToolbar";
            panelToolbar.Size = new Size(1280, 80);
            panelToolbar.TabIndex = 1;
            // 
            // labelRecherche
            // 
            labelRecherche.AutoSize = true;
            labelRecherche.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelRecherche.ForeColor = Color.FromArgb(141, 110, 99);
            labelRecherche.Location = new Point(40, 10);
            labelRecherche.Name = "labelRecherche";
            labelRecherche.Size = new Size(120, 23);
            labelRecherche.TabIndex = 0;
            labelRecherche.Text = "🔍 Rechercher";
            // 
            // txtRecherche
            // 
            txtRecherche.BorderStyle = BorderStyle.FixedSingle;
            txtRecherche.Font = new Font("Segoe UI", 11F);
            txtRecherche.ForeColor = Color.FromArgb(62, 39, 35);
            txtRecherche.Location = new Point(40, 38);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.PlaceholderText = "Nom du produit...";
            txtRecherche.Size = new Size(400, 32);
            txtRecherche.TabIndex = 1;
            txtRecherche.TextChanged += txtRecherche_TextChanged;
            // 
            // labelCategorie
            // 
            labelCategorie.AutoSize = true;
            labelCategorie.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelCategorie.ForeColor = Color.FromArgb(141, 110, 99);
            labelCategorie.Location = new Point(470, 10);
            labelCategorie.Name = "labelCategorie";
            labelCategorie.Size = new Size(140, 23);
            labelCategorie.TabIndex = 2;
            labelCategorie.Text = "📂 Catégorie";
            // 
            // comboBoxCategorie
            // 
            comboBoxCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategorie.Font = new Font("Segoe UI", 11F);
            comboBoxCategorie.ForeColor = Color.FromArgb(62, 39, 35);
            comboBoxCategorie.FormattingEnabled = true;
            comboBoxCategorie.Location = new Point(470, 38);
            comboBoxCategorie.Name = "comboBoxCategorie";
            comboBoxCategorie.Size = new Size(250, 33);
            comboBoxCategorie.TabIndex = 3;
            comboBoxCategorie.SelectedIndexChanged += comboBoxCategorie_SelectedIndexChanged;
            // 
            // labelTri
            // 
            labelTri.AutoSize = true;
            labelTri.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelTri.ForeColor = Color.FromArgb(141, 110, 99);
            labelTri.Location = new Point(750, 10);
            labelTri.Name = "labelTri";
            labelTri.Size = new Size(130, 23);
            labelTri.TabIndex = 4;
            labelTri.Text = "📊 Trier par";
            // 
            // comboBoxTri
            // 
            comboBoxTri.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTri.Font = new Font("Segoe UI", 11F);
            comboBoxTri.ForeColor = Color.FromArgb(62, 39, 35);
            comboBoxTri.FormattingEnabled = true;
            comboBoxTri.Location = new Point(750, 38);
            comboBoxTri.Name = "comboBoxTri";
            comboBoxTri.Size = new Size(280, 33);
            comboBoxTri.TabIndex = 5;
            comboBoxTri.SelectedIndexChanged += comboBoxTri_SelectedIndexChanged;
            // 
            // panelCards
            // 
            panelCards.AutoScroll = true;
            panelCards.BackColor = Color.FromArgb(253, 246, 240);
            panelCards.Controls.Add(labelTitrePromo);
            panelCards.Controls.Add(panelCard1);
            panelCards.Controls.Add(panelCard2);
            panelCards.Controls.Add(panelCard3);
            panelCards.Controls.Add(panelCard4);
            panelCards.Controls.Add(panelCard5);
            panelCards.Controls.Add(panelCard6);
            panelCards.Controls.Add(labelAucunResultat);
            panelCards.Dock = DockStyle.Fill;
            panelCards.Location = new Point(0, 180);
            panelCards.Name = "panelCards";
            panelCards.Size = new Size(1280, 420);
            panelCards.TabIndex = 2;
            // 
            // labelTitrePromo
            // 
            labelTitrePromo.AutoSize = true;
            labelTitrePromo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelTitrePromo.ForeColor = Color.FromArgb(220, 53, 69);
            labelTitrePromo.Location = new Point(40, 5);
            labelTitrePromo.Name = "labelTitrePromo";
            labelTitrePromo.Size = new Size(300, 37);
            labelTitrePromo.TabIndex = 10;
            labelTitrePromo.Text = "🔥 Promotions du moment";
            labelTitrePromo.Visible = false;
            // 
            // panelCard1
            // 
            panelCard1.BackColor = Color.White;
            panelCard1.Controls.Add(labelBadgePromo1);
            panelCard1.Controls.Add(labelPrixBarre1);
            panelCard1.Controls.Add(pictureBox1);
            panelCard1.Controls.Add(label1);
            panelCard1.Controls.Add(buttonVTT);
            panelCard1.Location = new Point(40, 50);
            panelCard1.Name = "panelCard1";
            panelCard1.Size = new Size(380, 210);
            panelCard1.TabIndex = 0;
            // 
            // labelBadgePromo1
            // 
            labelBadgePromo1.BackColor = Color.FromArgb(220, 53, 69);
            labelBadgePromo1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelBadgePromo1.ForeColor = Color.White;
            labelBadgePromo1.Location = new Point(310, 10);
            labelBadgePromo1.Name = "labelBadgePromo1";
            labelBadgePromo1.Size = new Size(60, 30);
            labelBadgePromo1.TabIndex = 20;
            labelBadgePromo1.Text = "-20%";
            labelBadgePromo1.TextAlign = ContentAlignment.MiddleCenter;
            labelBadgePromo1.Visible = false;
            // 
            // labelPrixBarre1
            // 
            labelPrixBarre1.AutoSize = true;
            labelPrixBarre1.Font = new Font("Segoe UI", 10F, FontStyle.Strikeout);
            labelPrixBarre1.ForeColor = Color.Gray;
            labelPrixBarre1.Location = new Point(190, 80);
            labelPrixBarre1.Name = "labelPrixBarre1";
            labelPrixBarre1.Size = new Size(80, 23);
            labelPrixBarre1.TabIndex = 21;
            labelPrixBarre1.Text = "299.90 €";
            labelPrixBarre1.Visible = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.VTT2;
            pictureBox1.Location = new Point(20, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(44, 62, 80);
            label1.Location = new Point(190, 40);
            label1.Name = "label1";
            label1.Size = new Size(58, 32);
            label1.TabIndex = 1;
            label1.Text = "VTT";
            // 
            // buttonVTT
            // 
            buttonVTT.BackColor = Color.FromArgb(230, 126, 34);
            buttonVTT.Cursor = Cursors.Hand;
            buttonVTT.FlatAppearance.BorderSize = 0;
            buttonVTT.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            buttonVTT.FlatStyle = FlatStyle.Flat;
            buttonVTT.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonVTT.ForeColor = Color.White;
            buttonVTT.Location = new Point(190, 130);
            buttonVTT.Name = "buttonVTT";
            buttonVTT.Size = new Size(160, 40);
            buttonVTT.TabIndex = 2;
            buttonVTT.Text = "👁 Voir l'aperçu";
            buttonVTT.UseVisualStyleBackColor = false;
            buttonVTT.Click += buttonVTT_Click;
            // 
            // panelCard2
            // 
            panelCard2.BackColor = Color.White;
            panelCard2.Controls.Add(labelBadgePromo2);
            panelCard2.Controls.Add(labelPrixBarre2);
            panelCard2.Controls.Add(pictureBox2);
            panelCard2.Controls.Add(label2);
            panelCard2.Controls.Add(button2);
            panelCard2.Location = new Point(450, 50);
            panelCard2.Name = "panelCard2";
            panelCard2.Size = new Size(380, 210);
            panelCard2.TabIndex = 1;
            // 
            // labelBadgePromo2
            // 
            labelBadgePromo2.BackColor = Color.FromArgb(220, 53, 69);
            labelBadgePromo2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelBadgePromo2.ForeColor = Color.White;
            labelBadgePromo2.Location = new Point(310, 10);
            labelBadgePromo2.Name = "labelBadgePromo2";
            labelBadgePromo2.Size = new Size(60, 30);
            labelBadgePromo2.TabIndex = 20;
            labelBadgePromo2.Text = "-15%";
            labelBadgePromo2.TextAlign = ContentAlignment.MiddleCenter;
            labelBadgePromo2.Visible = false;
            // 
            // labelPrixBarre2
            // 
            labelPrixBarre2.AutoSize = true;
            labelPrixBarre2.Font = new Font("Segoe UI", 10F, FontStyle.Strikeout);
            labelPrixBarre2.ForeColor = Color.Gray;
            labelPrixBarre2.Location = new Point(190, 80);
            labelPrixBarre2.Name = "labelPrixBarre2";
            labelPrixBarre2.Size = new Size(80, 23);
            labelPrixBarre2.TabIndex = 21;
            labelPrixBarre2.Text = "290.99 €";
            labelPrixBarre2.Visible = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Velo_electrique;
            pictureBox2.Location = new Point(20, 25);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(150, 150);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(190, 40);
            label2.Name = "label2";
            label2.Size = new Size(184, 32);
            label2.TabIndex = 1;
            label2.Text = "Vélo électrique";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(230, 126, 34);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(190, 130);
            button2.Name = "button2";
            button2.Size = new Size(160, 40);
            button2.TabIndex = 2;
            button2.Text = "👁 Voir l'aperçu";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panelCard3
            // 
            panelCard3.BackColor = Color.White;
            panelCard3.Controls.Add(labelBadgePromo3);
            panelCard3.Controls.Add(labelPrixBarre3);
            panelCard3.Controls.Add(pictureBox3);
            panelCard3.Controls.Add(label3);
            panelCard3.Controls.Add(button4);
            panelCard3.Location = new Point(860, 50);
            panelCard3.Name = "panelCard3";
            panelCard3.Size = new Size(380, 210);
            panelCard3.TabIndex = 2;
            // 
            // labelBadgePromo3
            // 
            labelBadgePromo3.BackColor = Color.FromArgb(220, 53, 69);
            labelBadgePromo3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelBadgePromo3.ForeColor = Color.White;
            labelBadgePromo3.Location = new Point(310, 10);
            labelBadgePromo3.Name = "labelBadgePromo3";
            labelBadgePromo3.Size = new Size(60, 30);
            labelBadgePromo3.TabIndex = 20;
            labelBadgePromo3.Text = "-30%";
            labelBadgePromo3.TextAlign = ContentAlignment.MiddleCenter;
            labelBadgePromo3.Visible = false;
            // 
            // labelPrixBarre3
            // 
            labelPrixBarre3.AutoSize = true;
            labelPrixBarre3.Font = new Font("Segoe UI", 10F, FontStyle.Strikeout);
            labelPrixBarre3.ForeColor = Color.Gray;
            labelPrixBarre3.Location = new Point(190, 80);
            labelPrixBarre3.Name = "labelPrixBarre3";
            labelPrixBarre3.Size = new Size(70, 23);
            labelPrixBarre3.TabIndex = 21;
            labelPrixBarre3.Text = "21.90 €";
            labelPrixBarre3.Visible = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.casquevelo;
            pictureBox3.Location = new Point(20, 25);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(150, 150);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(190, 40);
            label3.Name = "label3";
            label3.Size = new Size(251, 32);
            label3.TabIndex = 1;
            label3.Text = "Casque pour homme";
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(230, 126, 34);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(190, 130);
            button4.Name = "button4";
            button4.Size = new Size(160, 40);
            button4.TabIndex = 2;
            button4.Text = "👁 Voir l'aperçu";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // panelCard4
            // 
            panelCard4.BackColor = Color.White;
            panelCard4.Controls.Add(labelBadgePromo4);
            panelCard4.Controls.Add(labelPrixBarre4);
            panelCard4.Controls.Add(pictureBox4);
            panelCard4.Controls.Add(label4);
            panelCard4.Controls.Add(button3);
            panelCard4.Location = new Point(40, 270);
            panelCard4.Name = "panelCard4";
            panelCard4.Size = new Size(380, 210);
            panelCard4.TabIndex = 3;
            // 
            // labelBadgePromo4
            // 
            labelBadgePromo4.BackColor = Color.FromArgb(220, 53, 69);
            labelBadgePromo4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelBadgePromo4.ForeColor = Color.White;
            labelBadgePromo4.Location = new Point(310, 10);
            labelBadgePromo4.Name = "labelBadgePromo4";
            labelBadgePromo4.Size = new Size(60, 30);
            labelBadgePromo4.TabIndex = 20;
            labelBadgePromo4.Text = "-0%";
            labelBadgePromo4.TextAlign = ContentAlignment.MiddleCenter;
            labelBadgePromo4.Visible = false;
            // 
            // labelPrixBarre4
            // 
            labelPrixBarre4.AutoSize = true;
            labelPrixBarre4.Font = new Font("Segoe UI", 10F, FontStyle.Strikeout);
            labelPrixBarre4.ForeColor = Color.Gray;
            labelPrixBarre4.Location = new Point(190, 80);
            labelPrixBarre4.Name = "labelPrixBarre4";
            labelPrixBarre4.Size = new Size(70, 23);
            labelPrixBarre4.TabIndex = 21;
            labelPrixBarre4.Text = "15.90 €";
            labelPrixBarre4.Visible = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.pompe2;
            pictureBox4.Location = new Point(20, 25);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(150, 150);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(190, 40);
            label4.Name = "label4";
            label4.Size = new Size(93, 32);
            label4.TabIndex = 1;
            label4.Text = "Pompe";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(230, 126, 34);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(190, 130);
            button3.Name = "button3";
            button3.Size = new Size(160, 40);
            button3.TabIndex = 2;
            button3.Text = "👁 Voir l'aperçu";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panelCard5
            // 
            panelCard5.BackColor = Color.White;
            panelCard5.Controls.Add(labelBadgePromo5);
            panelCard5.Controls.Add(labelPrixBarre5);
            panelCard5.Controls.Add(pictureBox6);
            panelCard5.Controls.Add(label6);
            panelCard5.Controls.Add(button6);
            panelCard5.Location = new Point(450, 270);
            panelCard5.Name = "panelCard5";
            panelCard5.Size = new Size(380, 210);
            panelCard5.TabIndex = 4;
            // 
            // labelBadgePromo5
            // 
            labelBadgePromo5.BackColor = Color.FromArgb(220, 53, 69);
            labelBadgePromo5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelBadgePromo5.ForeColor = Color.White;
            labelBadgePromo5.Location = new Point(310, 10);
            labelBadgePromo5.Name = "labelBadgePromo5";
            labelBadgePromo5.Size = new Size(60, 30);
            labelBadgePromo5.TabIndex = 20;
            labelBadgePromo5.Text = "-10%";
            labelBadgePromo5.TextAlign = ContentAlignment.MiddleCenter;
            labelBadgePromo5.Visible = false;
            // 
            // labelPrixBarre5
            // 
            labelPrixBarre5.AutoSize = true;
            labelPrixBarre5.Font = new Font("Segoe UI", 10F, FontStyle.Strikeout);
            labelPrixBarre5.ForeColor = Color.Gray;
            labelPrixBarre5.Location = new Point(190, 80);
            labelPrixBarre5.Name = "labelPrixBarre5";
            labelPrixBarre5.Size = new Size(70, 23);
            labelPrixBarre5.TabIndex = 21;
            labelPrixBarre5.Text = "39.90 €";
            labelPrixBarre5.Visible = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.pneue;
            pictureBox6.Location = new Point(20, 25);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(150, 150);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 0;
            pictureBox6.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(44, 62, 80);
            label6.Location = new Point(190, 40);
            label6.Name = "label6";
            label6.Size = new Size(162, 32);
            label6.TabIndex = 1;
            label6.Text = "Pneu de vélo";
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(230, 126, 34);
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(190, 130);
            button6.Name = "button6";
            button6.Size = new Size(160, 40);
            button6.TabIndex = 2;
            button6.Text = "👁 Voir l'aperçu";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // panelCard6
            // 
            panelCard6.BackColor = Color.White;
            panelCard6.Controls.Add(labelBadgePromo6);
            panelCard6.Controls.Add(labelPrixBarre6);
            panelCard6.Controls.Add(pictureBox5);
            panelCard6.Controls.Add(label5);
            panelCard6.Controls.Add(button5);
            panelCard6.Location = new Point(860, 270);
            panelCard6.Name = "panelCard6";
            panelCard6.Size = new Size(380, 210);
            panelCard6.TabIndex = 5;
            // 
            // labelBadgePromo6
            // 
            labelBadgePromo6.BackColor = Color.FromArgb(220, 53, 69);
            labelBadgePromo6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelBadgePromo6.ForeColor = Color.White;
            labelBadgePromo6.Location = new Point(310, 10);
            labelBadgePromo6.Name = "labelBadgePromo6";
            labelBadgePromo6.Size = new Size(60, 30);
            labelBadgePromo6.TabIndex = 20;
            labelBadgePromo6.Text = "-25%";
            labelBadgePromo6.TextAlign = ContentAlignment.MiddleCenter;
            labelBadgePromo6.Visible = false;
            // 
            // labelPrixBarre6
            // 
            labelPrixBarre6.AutoSize = true;
            labelPrixBarre6.Font = new Font("Segoe UI", 10F, FontStyle.Strikeout);
            labelPrixBarre6.ForeColor = Color.Gray;
            labelPrixBarre6.Location = new Point(190, 80);
            labelPrixBarre6.Name = "labelPrixBarre6";
            labelPrixBarre6.Size = new Size(70, 23);
            labelPrixBarre6.TabIndex = 21;
            labelPrixBarre6.Text = "19.90 €";
            labelPrixBarre6.Visible = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.lmr;
            pictureBox5.Location = new Point(20, 25);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(150, 150);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 0;
            pictureBox5.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(44, 62, 80);
            label5.Location = new Point(190, 40);
            label5.Name = "label5";
            label5.Size = new Size(196, 32);
            label5.TabIndex = 1;
            label5.Text = "Lumière de vélo";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(230, 126, 34);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(190, 130);
            button5.Name = "button5";
            button5.Size = new Size(160, 40);
            button5.TabIndex = 2;
            button5.Text = "👁 Voir l'aperçu";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // labelAucunResultat
            // 
            labelAucunResultat.AutoSize = true;
            labelAucunResultat.Font = new Font("Segoe UI", 16F, FontStyle.Italic);
            labelAucunResultat.ForeColor = Color.FromArgb(180, 160, 150);
            labelAucunResultat.Location = new Point(500, 180);
            labelAucunResultat.Name = "labelAucunResultat";
            labelAucunResultat.Size = new Size(300, 37);
            labelAucunResultat.TabIndex = 6;
            labelAucunResultat.Text = "🔍 Aucun résultat trouvé";
            labelAucunResultat.Visible = false;
            // 
            // Produit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 246, 240);
            ClientSize = new Size(1280, 600);
            Controls.Add(panelCards);
            Controls.Add(panelToolbar);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Produit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VeloShop - Liste des produits";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureLogo).EndInit();
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            panelCards.ResumeLayout(false);
            panelCards.PerformLayout();
            panelCard1.ResumeLayout(false);
            panelCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelCard2.ResumeLayout(false);
            panelCard2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panelCard3.ResumeLayout(false);
            panelCard3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panelCard4.ResumeLayout(false);
            panelCard4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panelCard5.ResumeLayout(false);
            panelCard5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            panelCard6.ResumeLayout(false);
            panelCard6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitreHeader;
        private Label labelSousTitre;
        private PictureBox pictureLogo;
        private Button buttonReclamation;
        private Button buttonPanier;
        private Panel panelToolbar;
        private Label labelRecherche;
        private TextBox txtRecherche;
        private Label labelCategorie;
        private ComboBox comboBoxCategorie;
        private Label labelTri;
        private ComboBox comboBoxTri;
        private Panel panelCards;
        private Label labelTitrePromo;
        private Panel panelCard1;
        private Label labelBadgePromo1;
        private Label labelPrixBarre1;
        private PictureBox pictureBox1;
        private Label label1;
        private Button buttonVTT;
        private Panel panelCard2;
        private Label labelBadgePromo2;
        private Label labelPrixBarre2;
        private PictureBox pictureBox2;
        private Label label2;
        private Button button2;
        private Panel panelCard3;
        private Label labelBadgePromo3;
        private Label labelPrixBarre3;
        private PictureBox pictureBox3;
        private Label label3;
        private Button button4;
        private Panel panelCard4;
        private Label labelBadgePromo4;
        private Label labelPrixBarre4;
        private PictureBox pictureBox4;
        private Label label4;
        private Button button3;
        private Panel panelCard5;
        private Label labelBadgePromo5;
        private Label labelPrixBarre5;
        private PictureBox pictureBox6;
        private Label label6;
        private Button button6;
        private Panel panelCard6;
        private Label labelBadgePromo6;
        private Label labelPrixBarre6;
        private PictureBox pictureBox5;
        private Label label5;
        private Button button5;
        private Label labelAucunResultat;
    }
}