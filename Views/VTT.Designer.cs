namespace VeloShop.Views
{
    partial class VTT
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
            this.label2 = new Label();
            this.labelCategorie = new Label();
            this.labelBadgeHeader = new Label();
            this.panelImage = new Panel();
            this.pictureBox1 = new PictureBox();
            this.panelInfo = new Panel();
            this.labelStock = new Label();
            this.labelPrixTitre = new Label();
            this.labelPrixBarre = new Label();
            this.label1 = new Label();
            this.labelBadgePromo = new Label();
            this.labelDescriptionTitre = new Label();
            this.textBox1 = new TextBox();
            this.textBox2 = new TextBox();
            this.textBox3 = new TextBox();
            this.button1 = new Button();
            this.panelHeader.SuspendLayout();
            this.panelImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.label2);
            this.panelHeader.Controls.Add(this.labelCategorie);
            this.panelHeader.Controls.Add(this.labelBadgeHeader);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1072, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            this.label2.ForeColor = Color.White;
            this.label2.Location = new Point(30, 18);
            this.label2.Name = "label2";
            this.label2.Size = new Size(260, 41);
            this.label2.TabIndex = 0;
            this.label2.Text = "🚴 VTT Sport";
            // 
            // labelCategorie
            // 
            this.labelCategorie.AutoSize = true;
            this.labelCategorie.Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point);
            this.labelCategorie.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelCategorie.Location = new Point(35, 65);
            this.labelCategorie.Name = "labelCategorie";
            this.labelCategorie.Size = new Size(240, 19);
            this.labelCategorie.TabIndex = 1;
            this.labelCategorie.Text = "Vélo Tout Terrain • Sport & Aventure";
            // 
            // labelBadgeHeader
            // 
            this.labelBadgeHeader.BackColor = Color.FromArgb(220, 53, 69);
            this.labelBadgeHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelBadgeHeader.ForeColor = Color.White;
            this.labelBadgeHeader.Location = new Point(930, 30);
            this.labelBadgeHeader.Name = "labelBadgeHeader";
            this.labelBadgeHeader.Size = new Size(110, 45);
            this.labelBadgeHeader.TabIndex = 2;
            this.labelBadgeHeader.Text = "-20%";
            this.labelBadgeHeader.TextAlign = ContentAlignment.MiddleCenter;
            this.labelBadgeHeader.Visible = false;
            // 
            // panelImage
            // 
            this.panelImage.BackColor = Color.White;
            this.panelImage.Controls.Add(this.pictureBox1);
            this.panelImage.Location = new Point(30, 130);
            this.panelImage.Name = "panelImage";
            this.panelImage.Size = new Size(370, 300);
            this.panelImage.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = Properties.Resources.VTT2;
            this.pictureBox1.Location = new Point(20, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(330, 260);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelInfo
            // 
            this.panelInfo.BackColor = Color.White;
            this.panelInfo.Controls.Add(this.labelStock);
            this.panelInfo.Controls.Add(this.labelPrixTitre);
            this.panelInfo.Controls.Add(this.labelPrixBarre);
            this.panelInfo.Controls.Add(this.label1);
            this.panelInfo.Controls.Add(this.labelBadgePromo);
            this.panelInfo.Controls.Add(this.labelDescriptionTitre);
            this.panelInfo.Controls.Add(this.textBox1);
            this.panelInfo.Controls.Add(this.textBox2);
            this.panelInfo.Controls.Add(this.textBox3);
            this.panelInfo.Controls.Add(this.button1);
            this.panelInfo.Location = new Point(430, 130);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new Size(610, 300);
            this.panelInfo.TabIndex = 2;
            // 
            // labelDescriptionTitre
            // 
            this.labelDescriptionTitre.AutoSize = true;
            this.labelDescriptionTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelDescriptionTitre.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelDescriptionTitre.Location = new Point(25, 20);
            this.labelDescriptionTitre.Name = "labelDescriptionTitre";
            this.labelDescriptionTitre.Size = new Size(180, 25);
            this.labelDescriptionTitre.TabIndex = 0;
            this.labelDescriptionTitre.Text = "📋 Description";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = Color.White;
            this.textBox1.BorderStyle = BorderStyle.None;
            this.textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.textBox1.ForeColor = Color.FromArgb(120, 100, 90);
            this.textBox1.Location = new Point(25, 55);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new Size(560, 40);
            this.textBox1.TabIndex = 1;
            this.textBox1.TabStop = false;
            this.textBox1.Text = "Un VTT est un vélo conçu pour les chemins accidentés, les sentiers et les";
            // 
            // textBox2
            // 
            this.textBox2.BackColor = Color.White;
            this.textBox2.BorderStyle = BorderStyle.None;
            this.textBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.textBox2.ForeColor = Color.FromArgb(120, 100, 90);
            this.textBox2.Location = new Point(25, 95);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new Size(560, 40);
            this.textBox2.TabIndex = 2;
            this.textBox2.TabStop = false;
            this.textBox2.Text = "terrains vallonnés. Il est équipé de pneus larges et d\'une suspension";
            // 
            // textBox3
            // 
            this.textBox3.BackColor = Color.White;
            this.textBox3.BorderStyle = BorderStyle.None;
            this.textBox3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.textBox3.ForeColor = Color.FromArgb(120, 100, 90);
            this.textBox3.Location = new Point(25, 135);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new Size(560, 40);
            this.textBox3.TabIndex = 3;
            this.textBox3.TabStop = false;
            this.textBox3.Text = "pour offrir confort, stabilité et adhérence";
            // 
            // labelPrixTitre
            // 
            this.labelPrixTitre.AutoSize = true;
            this.labelPrixTitre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelPrixTitre.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelPrixTitre.Location = new Point(25, 180);
            this.labelPrixTitre.Name = "labelPrixTitre";
            this.labelPrixTitre.Size = new Size(80, 20);
            this.labelPrixTitre.TabIndex = 4;
            this.labelPrixTitre.Text = "💰 Prix :";
            // 
            // labelPrixBarre
            // 
            this.labelPrixBarre.AutoSize = true;
            this.labelPrixBarre.Font = new Font("Segoe UI", 14F, FontStyle.Strikeout, GraphicsUnit.Point);
            this.labelPrixBarre.ForeColor = Color.Gray;
            this.labelPrixBarre.Location = new Point(115, 175);
            this.labelPrixBarre.Name = "labelPrixBarre";
            this.labelPrixBarre.Size = new Size(110, 32);
            this.labelPrixBarre.TabIndex = 5;
            this.labelPrixBarre.Text = "299.90 €";
            this.labelPrixBarre.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            this.label1.ForeColor = Color.FromArgb(230, 126, 34);
            this.label1.Location = new Point(230, 165);
            this.label1.Name = "label1";
            this.label1.Size = new Size(160, 45);
            this.label1.TabIndex = 6;
            this.label1.Text = "299.90 €";
            // 
            // labelBadgePromo
            // 
            this.labelBadgePromo.BackColor = Color.FromArgb(220, 53, 69);
            this.labelBadgePromo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.labelBadgePromo.ForeColor = Color.White;
            this.labelBadgePromo.Location = new Point(400, 175);
            this.labelBadgePromo.Name = "labelBadgePromo";
            this.labelBadgePromo.Size = new Size(60, 28);
            this.labelBadgePromo.TabIndex = 7;
            this.labelBadgePromo.Text = "-20%";
            this.labelBadgePromo.TextAlign = ContentAlignment.MiddleCenter;
            this.labelBadgePromo.Visible = false;
            // 
            // labelStock
            // 
            this.labelStock.AutoSize = true;
            this.labelStock.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            this.labelStock.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelStock.Location = new Point(25, 220);
            this.labelStock.Name = "labelStock";
            this.labelStock.Size = new Size(130, 15);
            this.labelStock.TabIndex = 8;
            this.labelStock.Text = "✅ En stock - Livraison 48h";
            // 
            // button1
            // 
            this.button1.BackColor = Color.FromArgb(230, 126, 34);
            this.button1.Cursor = Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.button1.FlatStyle = FlatStyle.Flat;
            this.button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.button1.ForeColor = Color.White;
            this.button1.Location = new Point(25, 250);
            this.button1.Name = "button1";
            this.button1.Size = new Size(560, 40);
            this.button1.TabIndex = 9;
            this.button1.Text = "🛒  Commander maintenant";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // VTT
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(1072, 460);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelImage);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VTT";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - VTT Sport";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelImage;
        private Panel panelInfo;
        private Label label2;
        private Label labelCategorie;
        private Label labelBadgeHeader;
        private Label labelDescriptionTitre;
        private Label labelPrixTitre;
        private Label labelPrixBarre;
        private Label labelStock;
        private PictureBox pictureBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button1;
        private Label label1;
        private Label labelBadgePromo;
    }
}