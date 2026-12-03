
namespace VeloShop.Admin
{
    partial class Dashboard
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
            this.panelHeader = new Panel();
            this.label1 = new Label();
            this.labelSousTitre = new Label();
            this.labelDate = new Label();
            this.panelContent = new Panel();
            this.labelTitreSection = new Label();
            this.button1 = new Button();
            this.button2 = new Button();
            this.button3 = new Button();
            this.button4 = new Button();
            this.button5 = new Button();
            this.button6 = new Button();
            this.labelFooter = new Label();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.labelSousTitre);
            this.panelHeader.Controls.Add(this.labelDate);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1100, 110);
            this.panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.label1.ForeColor = Color.White;
            this.label1.Location = new Point(30, 15);
            this.label1.Name = "label1";
            this.label1.Size = new Size(380, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "⚙️ VeloShop Admin";
            // 
            // labelSousTitre
            // 
            this.labelSousTitre.AutoSize = true;
            this.labelSousTitre.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            this.labelSousTitre.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitre.Location = new Point(35, 68);
            this.labelSousTitre.Name = "labelSousTitre";
            this.labelSousTitre.Size = new Size(250, 25);
            this.labelSousTitre.TabIndex = 1;
            this.labelSousTitre.Text = "Partie Administrateur";
            // 
            // labelDate
            // 
            this.labelDate.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
            this.labelDate.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelDate.ForeColor = Color.FromArgb(200, 180, 170);
            this.labelDate.Location = new Point(850, 40);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new Size(220, 30);
            this.labelDate.TabIndex = 2;
            this.labelDate.Text = "📅";
            this.labelDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = Color.FromArgb(253, 246, 240);
            this.panelContent.Controls.Add(this.labelTitreSection);
            this.panelContent.Controls.Add(this.button1);
            this.panelContent.Controls.Add(this.button2);
            this.panelContent.Controls.Add(this.button3);
            this.panelContent.Controls.Add(this.button4);
            this.panelContent.Controls.Add(this.button5);
            this.panelContent.Controls.Add(this.button6);
            this.panelContent.Dock = DockStyle.Fill;
            this.panelContent.Location = new Point(0, 110);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new Size(1100, 520);
            this.panelContent.TabIndex = 1;
            // 
            // labelTitreSection
            // 
            this.labelTitreSection.AutoSize = true;
            this.labelTitreSection.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreSection.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreSection.Location = new Point(60, 20);
            this.labelTitreSection.Name = "labelTitreSection";
            this.labelTitreSection.Size = new Size(350, 32);
            this.labelTitreSection.TabIndex = 0;
            this.labelTitreSection.Text = "🎯 Que voulez-vous gérer ?";
            // 
            // button1 - Tableau de bord
            // 
            this.button1.BackColor = Color.White;
            this.button1.Cursor = Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button1.FlatAppearance.BorderSize = 2;
            this.button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 235);
            this.button1.FlatStyle = FlatStyle.Flat;
            this.button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.button1.ForeColor = Color.FromArgb(62, 39, 35);
            this.button1.Location = new Point(60, 70);
            this.button1.Name = "button1";
            this.button1.Size = new Size(300, 110);
            this.button1.TabIndex = 1;
            this.button1.Text = "📊\r\nTableau de bord";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2 - Demandes SAV
            // 
            this.button2.BackColor = Color.White;
            this.button2.Cursor = Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button2.FlatAppearance.BorderSize = 2;
            this.button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 235);
            this.button2.FlatStyle = FlatStyle.Flat;
            this.button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.button2.ForeColor = Color.FromArgb(62, 39, 35);
            this.button2.Location = new Point(390, 70);
            this.button2.Name = "button2";
            this.button2.Size = new Size(300, 110);
            this.button2.TabIndex = 2;
            this.button2.Text = "🛠️\r\nDemandes SAV";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3 - Liste des clients
            // 
            this.button3.BackColor = Color.White;
            this.button3.Cursor = Cursors.Hand;
            this.button3.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button3.FlatAppearance.BorderSize = 2;
            this.button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 235);
            this.button3.FlatStyle = FlatStyle.Flat;
            this.button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.button3.ForeColor = Color.FromArgb(62, 39, 35);
            this.button3.Location = new Point(720, 70);
            this.button3.Name = "button3";
            this.button3.Size = new Size(300, 110);
            this.button3.TabIndex = 3;
            this.button3.Text = "👥\r\nListe des clients";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4 - Produits / Pièces détachées
            // 
            this.button4.BackColor = Color.White;
            this.button4.Cursor = Cursors.Hand;
            this.button4.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button4.FlatAppearance.BorderSize = 2;
            this.button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 235);
            this.button4.FlatStyle = FlatStyle.Flat;
            this.button4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.button4.ForeColor = Color.FromArgb(62, 39, 35);
            this.button4.Location = new Point(60, 200);
            this.button4.Name = "button4";
            this.button4.Size = new Size(300, 110);
            this.button4.TabIndex = 4;
            this.button4.Text = "📦\r\nProduits / Pièces";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5 - Chat / Messagerie
            // 
            this.button5.BackColor = Color.White;
            this.button5.Cursor = Cursors.Hand;
            this.button5.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button5.FlatAppearance.BorderSize = 2;
            this.button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 235);
            this.button5.FlatStyle = FlatStyle.Flat;
            this.button5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.button5.ForeColor = Color.FromArgb(62, 39, 35);
            this.button5.Location = new Point(390, 200);
            this.button5.Name = "button5";
            this.button5.Size = new Size(300, 110);
            this.button5.TabIndex = 5;
            this.button5.Text = "💬\r\nChat / Messagerie";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6 - Retours et Remboursements
            // 
            this.button6.BackColor = Color.White;
            this.button6.Cursor = Cursors.Hand;
            this.button6.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.button6.FlatAppearance.BorderSize = 2;
            this.button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 235);
            this.button6.FlatStyle = FlatStyle.Flat;
            this.button6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.button6.ForeColor = Color.FromArgb(62, 39, 35);
            this.button6.Location = new Point(720, 200);
            this.button6.Name = "button6";
            this.button6.Size = new Size(300, 110);
            this.button6.TabIndex = 6;
            this.button6.Text = "💰\r\nRetours / Remb. / Garanties";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // labelFooter
            // 
            this.labelFooter.AutoSize = true;
            this.labelFooter.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.labelFooter.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelFooter.Location = new Point(60, 370);
            this.labelFooter.Name = "labelFooter";
            this.labelFooter.Size = new Size(320, 20);
            this.labelFooter.TabIndex = 9;
            this.labelFooter.Text = "© 2025 VeloShop Admin - Tous droits réservés";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(1100, 530);
            this.Controls.Add(this.labelFooter);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Dashboard Admin";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label label1;
        private Label labelSousTitre;
        private Label labelDate;
        private Panel panelContent;
        private Label labelTitreSection;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label labelFooter;
    }
}