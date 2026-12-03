namespace VeloShop.Views
{
    partial class Commander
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
            this.panelRecap = new Panel();
            this.label2 = new Label();
            this.pictureBox1 = new PictureBox();
            this.labelPrixRecap = new Label();
            this.panelClient = new Panel();
            this.label13 = new Label();
            this.label1 = new Label();
            this.maskedTextBox1 = new MaskedTextBox();
            this.label3 = new Label();
            this.textBox1 = new TextBox();
            this.label4 = new Label();
            this.maskedTextBox2 = new MaskedTextBox();
            this.label5 = new Label();
            this.textBox9 = new TextBox();
            this.panelLivraison = new Panel();
            this.label15 = new Label();
            this.label6 = new Label();
            this.textBox2 = new TextBox();
            this.label7 = new Label();
            this.textBox3 = new TextBox();
            this.label8 = new Label();
            this.textBox4 = new TextBox();
            this.label14 = new Label();
            this.textBox5 = new TextBox();
            this.panelCommande = new Panel();
            this.label16 = new Label();
            this.label9 = new Label();
            this.textBox6 = new TextBox();
            this.label10 = new Label();
            this.textBox7 = new TextBox();
            this.label11 = new Label();
            this.textBox8 = new TextBox();
            this.label12 = new Label();
            this.textBoxTotal = new TextBox();
            this.label19 = new Label();
            this.button1 = new Button();
            this.button2 = new Button();
            this.label17 = new Label();
            this.button3 = new Button();
            this.button4 = new Button();
            this.buttonAnnuler = new Button();
            this.buttonValider = new Button();
            this.panelHeader.SuspendLayout();
            this.panelRecap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelClient.SuspendLayout();
            this.panelLivraison.SuspendLayout();
            this.panelCommande.SuspendLayout();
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
            this.panelHeader.Size = new Size(1366, 90);
            this.panelHeader.TabIndex = 0;
            // 
            // labelTitreHeader
            // 
            this.labelTitreHeader.AutoSize = true;
            this.labelTitreHeader.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.labelTitreHeader.ForeColor = Color.White;
            this.labelTitreHeader.Location = new Point(30, 12);
            this.labelTitreHeader.Name = "labelTitreHeader";
            this.labelTitreHeader.Size = new Size(420, 50);
            this.labelTitreHeader.TabIndex = 0;
            this.labelTitreHeader.Text = "🛒 Finaliser ma commande";
            // 
            // labelSousTitreHeader
            // 
            this.labelSousTitreHeader.AutoSize = true;
            this.labelSousTitreHeader.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelSousTitreHeader.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitreHeader.Location = new Point(35, 58);
            this.labelSousTitreHeader.Name = "labelSousTitreHeader";
            this.labelSousTitreHeader.Size = new Size(350, 23);
            this.labelSousTitreHeader.TabIndex = 1;
            this.labelSousTitreHeader.Text = "Vérifiez vos informations avant de valider";
            // 
            // panelRecap
            // 
            this.panelRecap.BackColor = Color.White;
            this.panelRecap.Controls.Add(this.label2);
            this.panelRecap.Controls.Add(this.pictureBox1);
            this.panelRecap.Controls.Add(this.labelPrixRecap);
            this.panelRecap.Location = new Point(30, 120);
            this.panelRecap.Name = "panelRecap";
            this.panelRecap.Size = new Size(280, 350);
            this.panelRecap.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.label2.ForeColor = Color.FromArgb(62, 39, 35);
            this.label2.Location = new Point(75, 240);
            this.label2.Name = "label2";
            this.label2.Size = new Size(65, 37);
            this.label2.TabIndex = 0;
            this.label2.Text = "VTT";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = Properties.Resources.VTT2;
            this.pictureBox1.Location = new Point(50, 40);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(180, 180);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // labelPrixRecap
            // 
            this.labelPrixRecap.AutoSize = true;
            this.labelPrixRecap.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.labelPrixRecap.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelPrixRecap.Location = new Point(65, 285);
            this.labelPrixRecap.Name = "labelPrixRecap";
            this.labelPrixRecap.Size = new Size(150, 41);
            this.labelPrixRecap.TabIndex = 2;
            this.labelPrixRecap.Text = "299.90 €";
            // 
            // panelClient
            // 
            this.panelClient.BackColor = Color.White;
            this.panelClient.Controls.Add(this.label13);
            this.panelClient.Controls.Add(this.label1);
            this.panelClient.Controls.Add(this.maskedTextBox1);
            this.panelClient.Controls.Add(this.label3);
            this.panelClient.Controls.Add(this.textBox1);
            this.panelClient.Controls.Add(this.label4);
            this.panelClient.Controls.Add(this.maskedTextBox2);
            this.panelClient.Controls.Add(this.label5);
            this.panelClient.Controls.Add(this.textBox9);
            this.panelClient.Location = new Point(330, 120);
            this.panelClient.Name = "panelClient";
            this.panelClient.Size = new Size(480, 350);
            this.panelClient.TabIndex = 2;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.label13.ForeColor = Color.FromArgb(62, 39, 35);
            this.label13.Location = new Point(25, 20);
            this.label13.Name = "label13";
            this.label13.Size = new Size(250, 32);
            this.label13.TabIndex = 0;
            this.label13.Text = "👤 Information Client";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label1.ForeColor = Color.FromArgb(141, 110, 99);
            this.label1.Location = new Point(25, 70);
            this.label1.Name = "label1";
            this.label1.Size = new Size(80, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "👤 Nom";
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.BorderStyle = BorderStyle.FixedSingle;
            this.maskedTextBox1.Font = new Font("Segoe UI", 11F);
            this.maskedTextBox1.ForeColor = Color.FromArgb(62, 39, 35);
            this.maskedTextBox1.Location = new Point(25, 98);
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new Size(200, 32);
            this.maskedTextBox1.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label3.ForeColor = Color.FromArgb(141, 110, 99);
            this.label3.Location = new Point(250, 70);
            this.label3.Name = "label3";
            this.label3.Size = new Size(100, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "👤 Prénom";
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = BorderStyle.FixedSingle;
            this.textBox1.Font = new Font("Segoe UI", 11F);
            this.textBox1.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox1.Location = new Point(250, 98);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(200, 32);
            this.textBox1.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label4.ForeColor = Color.FromArgb(141, 110, 99);
            this.label4.Location = new Point(25, 160);
            this.label4.Name = "label4";
            this.label4.Size = new Size(140, 23);
            this.label4.TabIndex = 5;
            this.label4.Text = "📧 Adresse e-mail";
            // 
            // maskedTextBox2
            // 
            this.maskedTextBox2.BorderStyle = BorderStyle.FixedSingle;
            this.maskedTextBox2.Font = new Font("Segoe UI", 11F);
            this.maskedTextBox2.ForeColor = Color.FromArgb(62, 39, 35);
            this.maskedTextBox2.Location = new Point(25, 188);
            this.maskedTextBox2.Name = "maskedTextBox2";
            this.maskedTextBox2.Size = new Size(425, 32);
            this.maskedTextBox2.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label5.ForeColor = Color.FromArgb(141, 110, 99);
            this.label5.Location = new Point(25, 250);
            this.label5.Name = "label5";
            this.label5.Size = new Size(130, 23);
            this.label5.TabIndex = 7;
            this.label5.Text = "📱 Téléphone";
            // 
            // textBox9
            // 
            this.textBox9.BorderStyle = BorderStyle.FixedSingle;
            this.textBox9.Font = new Font("Segoe UI", 11F);
            this.textBox9.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox9.Location = new Point(25, 278);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new Size(425, 32);
            this.textBox9.TabIndex = 8;
            // 
            // panelLivraison
            // 
            this.panelLivraison.BackColor = Color.White;
            this.panelLivraison.Controls.Add(this.label15);
            this.panelLivraison.Controls.Add(this.label6);
            this.panelLivraison.Controls.Add(this.textBox2);
            this.panelLivraison.Controls.Add(this.label7);
            this.panelLivraison.Controls.Add(this.textBox3);
            this.panelLivraison.Controls.Add(this.label8);
            this.panelLivraison.Controls.Add(this.textBox4);
            this.panelLivraison.Controls.Add(this.label14);
            this.panelLivraison.Controls.Add(this.textBox5);
            this.panelLivraison.Location = new Point(830, 120);
            this.panelLivraison.Name = "panelLivraison";
            this.panelLivraison.Size = new Size(500, 350);
            this.panelLivraison.TabIndex = 3;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.label15.ForeColor = Color.FromArgb(62, 39, 35);
            this.label15.Location = new Point(25, 20);
            this.label15.Name = "label15";
            this.label15.Size = new Size(300, 32);
            this.label15.TabIndex = 0;
            this.label15.Text = "📦 Adresse de livraison";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label6.ForeColor = Color.FromArgb(141, 110, 99);
            this.label6.Location = new Point(25, 70);
            this.label6.Name = "label6";
            this.label6.Size = new Size(110, 23);
            this.label6.TabIndex = 1;
            this.label6.Text = "📍 Adresse";
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = BorderStyle.FixedSingle;
            this.textBox2.Font = new Font("Segoe UI", 11F);
            this.textBox2.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox2.Location = new Point(25, 98);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new Size(445, 32);
            this.textBox2.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label7.ForeColor = Color.FromArgb(141, 110, 99);
            this.label7.Location = new Point(25, 160);
            this.label7.Name = "label7";
            this.label7.Size = new Size(150, 23);
            this.label7.TabIndex = 3;
            this.label7.Text = "📮 Code postal";
            // 
            // textBox3
            // 
            this.textBox3.BorderStyle = BorderStyle.FixedSingle;
            this.textBox3.Font = new Font("Segoe UI", 11F);
            this.textBox3.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox3.Location = new Point(25, 188);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new Size(200, 32);
            this.textBox3.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label8.ForeColor = Color.FromArgb(141, 110, 99);
            this.label8.Location = new Point(250, 160);
            this.label8.Name = "label8";
            this.label8.Size = new Size(90, 23);
            this.label8.TabIndex = 5;
            this.label8.Text = "🏙 Ville";
            // 
            // textBox4
            // 
            this.textBox4.BorderStyle = BorderStyle.FixedSingle;
            this.textBox4.Font = new Font("Segoe UI", 11F);
            this.textBox4.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox4.Location = new Point(250, 188);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new Size(220, 32);
            this.textBox4.TabIndex = 6;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label14.ForeColor = Color.FromArgb(141, 110, 99);
            this.label14.Location = new Point(25, 250);
            this.label14.Name = "label14";
            this.label14.Size = new Size(90, 23);
            this.label14.TabIndex = 7;
            this.label14.Text = "🌍 Pays";
            // 
            // textBox5
            // 
            this.textBox5.BorderStyle = BorderStyle.FixedSingle;
            this.textBox5.Font = new Font("Segoe UI", 11F);
            this.textBox5.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox5.Location = new Point(25, 278);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new Size(445, 32);
            this.textBox5.TabIndex = 8;
            // 
            // panelCommande
            // 
            this.panelCommande.BackColor = Color.White;
            this.panelCommande.Controls.Add(this.label16);
            this.panelCommande.Controls.Add(this.label9);
            this.panelCommande.Controls.Add(this.textBox6);
            this.panelCommande.Controls.Add(this.label10);
            this.panelCommande.Controls.Add(this.textBox7);
            this.panelCommande.Controls.Add(this.label11);
            this.panelCommande.Controls.Add(this.textBox8);
            this.panelCommande.Controls.Add(this.label12);
            this.panelCommande.Controls.Add(this.textBoxTotal);
            this.panelCommande.Controls.Add(this.label19);
            this.panelCommande.Controls.Add(this.button1);
            this.panelCommande.Controls.Add(this.button2);
            this.panelCommande.Controls.Add(this.label17);
            this.panelCommande.Controls.Add(this.button3);
            this.panelCommande.Controls.Add(this.button4);
            this.panelCommande.Location = new Point(30, 490);
            this.panelCommande.Name = "panelCommande";
            this.panelCommande.Size = new Size(1300, 200);
            this.panelCommande.TabIndex = 4;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.label16.ForeColor = Color.FromArgb(62, 39, 35);
            this.label16.Location = new Point(25, 15);
            this.label16.Name = "label16";
            this.label16.Size = new Size(400, 32);
            this.label16.TabIndex = 0;
            this.label16.Text = "📋 Informations sur la commande";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label9.ForeColor = Color.FromArgb(141, 110, 99);
            this.label9.Location = new Point(25, 65);
            this.label9.Name = "label9";
            this.label9.Size = new Size(180, 23);
            this.label9.TabIndex = 1;
            this.label9.Text = "📦 Produit(s)";
            // 
            // textBox6
            // 
            this.textBox6.BorderStyle = BorderStyle.FixedSingle;
            this.textBox6.Font = new Font("Segoe UI", 11F);
            this.textBox6.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox6.Location = new Point(25, 93);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new Size(200, 32);
            this.textBox6.TabIndex = 2;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label10.ForeColor = Color.FromArgb(141, 110, 99);
            this.label10.Location = new Point(245, 65);
            this.label10.Name = "label10";
            this.label10.Size = new Size(110, 23);
            this.label10.TabIndex = 3;
            this.label10.Text = "🔢 Quantité";
            // 
            // textBox7
            // 
            this.textBox7.BorderStyle = BorderStyle.FixedSingle;
            this.textBox7.Font = new Font("Segoe UI", 11F);
            this.textBox7.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox7.Location = new Point(245, 93);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new Size(150, 32);
            this.textBox7.TabIndex = 4;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label11.ForeColor = Color.FromArgb(141, 110, 99);
            this.label11.Location = new Point(415, 65);
            this.label11.Name = "label11";
            this.label11.Size = new Size(160, 23);
            this.label11.TabIndex = 5;
            this.label11.Text = "🚚 Frais livraison";
            // 
            // textBox8
            // 
            this.textBox8.BorderStyle = BorderStyle.FixedSingle;
            this.textBox8.Font = new Font("Segoe UI", 11F);
            this.textBox8.ForeColor = Color.FromArgb(62, 39, 35);
            this.textBox8.Location = new Point(415, 93);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new Size(150, 32);
            this.textBox8.TabIndex = 6;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label12.ForeColor = Color.FromArgb(141, 110, 99);
            this.label12.Location = new Point(585, 65);
            this.label12.Name = "label12";
            this.label12.Size = new Size(130, 23);
            this.label12.TabIndex = 7;
            this.label12.Text = "💰 Total à payer";
            // 
            // textBoxTotal
            // 
            this.textBoxTotal.BackColor = Color.White;
            this.textBoxTotal.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.textBoxTotal.ForeColor = Color.FromArgb(230, 126, 34);
            this.textBoxTotal.Location = new Point(585, 93);
            this.textBoxTotal.Name = "textBoxTotal";
            this.textBoxTotal.ReadOnly = true;
            this.textBoxTotal.Size = new Size(180, 39);
            this.textBoxTotal.TabIndex = 8;
            this.textBoxTotal.Text = "299.90 €";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label19.ForeColor = Color.FromArgb(141, 110, 99);
            this.label19.Location = new Point(800, 65);
            this.label19.Name = "label19";
            this.label19.Size = new Size(180, 23);
            this.label19.TabIndex = 9;
            this.label19.Text = "🚚 Mode livraison";
            // 
            // button1
            // 
            this.button1.BackColor = Color.White;
            this.button1.Cursor = Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button1.FlatAppearance.BorderSize = 2;
            this.button1.FlatStyle = FlatStyle.Flat;
            this.button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.button1.ForeColor = Color.FromArgb(230, 126, 34);
            this.button1.Location = new Point(800, 93);
            this.button1.Name = "button1";
            this.button1.Size = new Size(140, 40);
            this.button1.TabIndex = 10;
            this.button1.Text = "📍 Point relais";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = Color.White;
            this.button2.Cursor = Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button2.FlatAppearance.BorderSize = 2;
            this.button2.FlatStyle = FlatStyle.Flat;
            this.button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.button2.ForeColor = Color.FromArgb(230, 126, 34);
            this.button2.Location = new Point(950, 93);
            this.button2.Name = "button2";
            this.button2.Size = new Size(130, 40);
            this.button2.TabIndex = 11;
            this.button2.Text = "⚡ Express";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.label17.ForeColor = Color.FromArgb(141, 110, 99);
            this.label17.Location = new Point(1100, 65);
            this.label17.Name = "label17";
            this.label17.Size = new Size(160, 23);
            this.label17.TabIndex = 12;
            this.label17.Text = "💳 Paiement";
            // 
            // button3
            // 
            this.button3.BackColor = Color.White;
            this.button3.Cursor = Cursors.Hand;
            this.button3.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button3.FlatAppearance.BorderSize = 2;
            this.button3.FlatStyle = FlatStyle.Flat;
            this.button3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.button3.ForeColor = Color.FromArgb(230, 126, 34);
            this.button3.Location = new Point(1100, 93);
            this.button3.Name = "button3";
            this.button3.Size = new Size(180, 40);
            this.button3.TabIndex = 13;
            this.button3.Text = "💳 Carte bancaire";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.BackColor = Color.White;
            this.button4.Cursor = Cursors.Hand;
            this.button4.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button4.FlatAppearance.BorderSize = 2;
            this.button4.FlatStyle = FlatStyle.Flat;
            this.button4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.button4.ForeColor = Color.FromArgb(230, 126, 34);
            this.button4.Location = new Point(1100, 140);
            this.button4.Name = "button4";
            this.button4.Size = new Size(180, 40);
            this.button4.TabIndex = 14;
            this.button4.Text = "🅿️ Paypal";
            this.button4.UseVisualStyleBackColor = false;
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
            this.buttonAnnuler.Location = new Point(950, 720);
            this.buttonAnnuler.Name = "buttonAnnuler";
            this.buttonAnnuler.Size = new Size(180, 50);
            this.buttonAnnuler.TabIndex = 5;
            this.buttonAnnuler.Text = "← Annuler";
            this.buttonAnnuler.UseVisualStyleBackColor = false;
            this.buttonAnnuler.Click += new System.EventHandler(this.buttonAnnuler_Click);
            // 
            // buttonValider
            // 
            this.buttonValider.BackColor = Color.FromArgb(230, 126, 34);
            this.buttonValider.Cursor = Cursors.Hand;
            this.buttonValider.FlatAppearance.BorderSize = 0;
            this.buttonValider.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.buttonValider.FlatStyle = FlatStyle.Flat;
            this.buttonValider.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.buttonValider.ForeColor = Color.White;
            this.buttonValider.Location = new Point(1150, 720);
            this.buttonValider.Name = "buttonValider";
            this.buttonValider.Size = new Size(180, 50);
            this.buttonValider.TabIndex = 6;
            this.buttonValider.Text = "✅ Valider la commande";
            this.buttonValider.UseVisualStyleBackColor = false;
            this.buttonValider.Click += new System.EventHandler(this.buttonValider_Click);
            // 
            // Commander
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(1366, 800);
            this.Controls.Add(this.buttonValider);
            this.Controls.Add(this.buttonAnnuler);
            this.Controls.Add(this.panelCommande);
            this.Controls.Add(this.panelLivraison);
            this.Controls.Add(this.panelClient);
            this.Controls.Add(this.panelRecap);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Commander";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Finaliser ma commande";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelRecap.ResumeLayout(false);
            this.panelRecap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelClient.ResumeLayout(false);
            this.panelClient.PerformLayout();
            this.panelLivraison.ResumeLayout(false);
            this.panelLivraison.PerformLayout();
            this.panelCommande.ResumeLayout(false);
            this.panelCommande.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelRecap;
        private Panel panelClient;
        private Panel panelLivraison;
        private Panel panelCommande;
        private Label labelTitreHeader;
        private Label labelSousTitreHeader;
        private PictureBox pictureBox1;
        private Label label2;
        private Label labelPrixRecap;
        private Label label13;
        private Label label1;
        private MaskedTextBox maskedTextBox1;
        private Label label3;
        private TextBox textBox1;
        private Label label4;
        private MaskedTextBox maskedTextBox2;
        private Label label5;
        private TextBox textBox9;
        private Label label15;
        private Label label6;
        private TextBox textBox2;
        private Label label7;
        private TextBox textBox3;
        private Label label8;
        private TextBox textBox4;
        private Label label14;
        private TextBox textBox5;
        private Label label16;
        private Label label9;
        private TextBox textBox6;
        private Label label10;
        private TextBox textBox7;
        private Label label11;
        private TextBox textBox8;
        private Label label12;
        private TextBox textBoxTotal;
        private Label label19;
        private Button button1;
        private Button button2;
        private Label label17;
        private Button button3;
        private Button button4;
        private Button buttonAnnuler;
        private Button buttonValider;
    }
}