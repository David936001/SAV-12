namespace VeloShop.Views
{
    partial class ArticlePanierControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pictureBoxImage = new PictureBox();
            this.labelNom = new Label();
            this.labelPrix = new Label();
            this.labelQuantiteTitre = new Label();
            this.numericQuantite = new NumericUpDown();
            this.buttonSupprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantite)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxImage
            // 
            this.pictureBoxImage.Location = new Point(15, 15);
            this.pictureBoxImage.Name = "pictureBoxImage";
            this.pictureBoxImage.Size = new Size(80, 80);
            this.pictureBoxImage.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBoxImage.TabIndex = 0;
            this.pictureBoxImage.TabStop = false;
            // 
            // labelNom
            // 
            this.labelNom.AutoSize = true;
            this.labelNom.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.labelNom.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelNom.Location = new Point(115, 20);
            this.labelNom.Name = "labelNom";
            this.labelNom.Size = new Size(150, 30);
            this.labelNom.TabIndex = 1;
            this.labelNom.Text = "Nom produit";
            // 
            // labelPrix
            // 
            this.labelPrix.AutoSize = true;
            this.labelPrix.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelPrix.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelPrix.Location = new Point(115, 55);
            this.labelPrix.Name = "labelPrix";
            this.labelPrix.Size = new Size(100, 32);
            this.labelPrix.TabIndex = 2;
            this.labelPrix.Text = "0.00 €";
            // 
            // labelQuantiteTitre
            // 
            this.labelQuantiteTitre.AutoSize = true;
            this.labelQuantiteTitre.Font = new Font("Segoe UI", 10F);
            this.labelQuantiteTitre.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelQuantiteTitre.Location = new Point(380, 35);
            this.labelQuantiteTitre.Name = "labelQuantiteTitre";
            this.labelQuantiteTitre.Size = new Size(90, 23);
            this.labelQuantiteTitre.TabIndex = 3;
            this.labelQuantiteTitre.Text = "Quantité :";
            // 
            // numericQuantite
            // 
            this.numericQuantite.BorderStyle = BorderStyle.FixedSingle;
            this.numericQuantite.Font = new Font("Segoe UI", 11F);
            this.numericQuantite.Location = new Point(470, 33);
            this.numericQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericQuantite.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numericQuantite.Name = "numericQuantite";
            this.numericQuantite.Size = new Size(70, 32);
            this.numericQuantite.TabIndex = 4;
            this.numericQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonSupprimer
            // 
            this.buttonSupprimer.BackColor = Color.White;
            this.buttonSupprimer.Cursor = Cursors.Hand;
            this.buttonSupprimer.FlatAppearance.BorderColor = Color.FromArgb(220, 53, 69);
            this.buttonSupprimer.FlatAppearance.BorderSize = 2;
            this.buttonSupprimer.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 235);
            this.buttonSupprimer.FlatStyle = FlatStyle.Flat;
            this.buttonSupprimer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonSupprimer.ForeColor = Color.FromArgb(220, 53, 69);
            this.buttonSupprimer.Location = new Point(600, 25);
            this.buttonSupprimer.Name = "buttonSupprimer";
            this.buttonSupprimer.Size = new Size(140, 45);
            this.buttonSupprimer.TabIndex = 5;
            this.buttonSupprimer.Text = "🗑 Supprimer";
            this.buttonSupprimer.UseVisualStyleBackColor = false;
            // 
            // ArticlePanierControl
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.Controls.Add(this.buttonSupprimer);
            this.Controls.Add(this.numericQuantite);
            this.Controls.Add(this.labelQuantiteTitre);
            this.Controls.Add(this.labelPrix);
            this.Controls.Add(this.labelNom);
            this.Controls.Add(this.pictureBoxImage);
            this.Name = "ArticlePanierControl";
            this.Size = new Size(760, 110);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantite)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxImage;
        private Label labelNom;
        private Label labelPrix;
        private Label labelQuantiteTitre;
        private NumericUpDown numericQuantite;
        private Button buttonSupprimer;
    }
}