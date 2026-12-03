namespace VeloShop.Admin
{
    partial class demandesav
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.label6 = new Label();
            this.labelSousTitre = new Label();
            this.panelTicket = new Panel();
            this.labelTitreTicket = new Label();
            this.label1 = new Label();
            this.label7 = new Label();
            this.label2 = new Label();
            this.label8 = new Label();
            this.label3 = new Label();
            this.label9 = new Label();
            this.panelStatut = new Panel();
            this.labelTitreStatut = new Label();
            this.label4 = new Label();
            this.label10 = new Label();
            this.label5 = new Label();
            this.label11 = new Label();
            this.labelFooter = new Label();
            this.panelHeader.SuspendLayout();
            this.panelTicket.SuspendLayout();
            this.panelStatut.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.label6);
            this.panelHeader.Controls.Add(this.labelSousTitre);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1252, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.label6.ForeColor = Color.White;
            this.label6.Location = new Point(30, 15);
            this.label6.Name = "label6";
            this.label6.Size = new Size(300, 50);
            this.label6.TabIndex = 0;
            this.label6.Text = "🛠️ Demandes SAV";
            // 
            // labelSousTitre
            // 
            this.labelSousTitre.AutoSize = true;
            this.labelSousTitre.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelSousTitre.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitre.Location = new Point(35, 65);
            this.labelSousTitre.Name = "labelSousTitre";
            this.labelSousTitre.Size = new Size(380, 23);
            this.labelSousTitre.TabIndex = 1;
            this.labelSousTitre.Text = "Suivi et gestion des tickets clients";
            // 
            // panelTicket
            // 
            this.panelTicket.BackColor = Color.White;
            this.panelTicket.Controls.Add(this.labelTitreTicket);
            this.panelTicket.Controls.Add(this.label1);
            this.panelTicket.Controls.Add(this.label7);
            this.panelTicket.Controls.Add(this.label2);
            this.panelTicket.Controls.Add(this.label8);
            this.panelTicket.Controls.Add(this.label3);
            this.panelTicket.Controls.Add(this.label9);
            this.panelTicket.Location = new Point(30, 130);
            this.panelTicket.Name = "panelTicket";
            this.panelTicket.Size = new Size(1190, 240);
            this.panelTicket.TabIndex = 1;
            // 
            // labelTitreTicket
            // 
            this.labelTitreTicket.AutoSize = true;
            this.labelTitreTicket.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreTicket.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreTicket.Location = new Point(25, 20);
            this.labelTitreTicket.Name = "labelTitreTicket";
            this.labelTitreTicket.Size = new Size(300, 32);
            this.labelTitreTicket.TabIndex = 0;
            this.labelTitreTicket.Text = "🎫 Détails du Ticket";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.label1.ForeColor = Color.FromArgb(141, 110, 99);
            this.label1.Location = new Point(25, 80);
            this.label1.Name = "label1";
            this.label1.Size = new Size(200, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "🎫 Numéro de ticket";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.label7.ForeColor = Color.FromArgb(230, 126, 34);
            this.label7.Location = new Point(300, 78);
            this.label7.Name = "label7";
            this.label7.Size = new Size(80, 28);
            this.label7.TabIndex = 2;
            this.label7.Text = "(ticket)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.label2.ForeColor = Color.FromArgb(141, 110, 99);
            this.label2.Location = new Point(25, 130);
            this.label2.Name = "label2";
            this.label2.Size = new Size(250, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "📅 Date création / MAJ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new Font("Segoe UI", 12F);
            this.label8.ForeColor = Color.FromArgb(62, 39, 35);
            this.label8.Location = new Point(300, 128);
            this.label8.Name = "label8";
            this.label8.Size = new Size(70, 28);
            this.label8.TabIndex = 4;
            this.label8.Text = "(date)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.label3.ForeColor = Color.FromArgb(141, 110, 99);
            this.label3.Location = new Point(25, 180);
            this.label3.Name = "label3";
            this.label3.Size = new Size(200, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "📡 Canal d'origine";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new Font("Segoe UI", 12F);
            this.label9.ForeColor = Color.FromArgb(62, 39, 35);
            this.label9.Location = new Point(300, 178);
            this.label9.Name = "label9";
            this.label9.Size = new Size(90, 28);
            this.label9.TabIndex = 6;
            this.label9.Text = "(canal)";
            // 
            // panelStatut
            // 
            this.panelStatut.BackColor = Color.White;
            this.panelStatut.Controls.Add(this.labelTitreStatut);
            this.panelStatut.Controls.Add(this.label4);
            this.panelStatut.Controls.Add(this.label10);
            this.panelStatut.Controls.Add(this.label5);
            this.panelStatut.Controls.Add(this.label11);
            this.panelStatut.Location = new Point(30, 390);
            this.panelStatut.Name = "panelStatut";
            this.panelStatut.Size = new Size(1190, 180);
            this.panelStatut.TabIndex = 2;
            // 
            // labelTitreStatut
            // 
            this.labelTitreStatut.AutoSize = true;
            this.labelTitreStatut.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreStatut.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreStatut.Location = new Point(25, 20);
            this.labelTitreStatut.Name = "labelTitreStatut";
            this.labelTitreStatut.Size = new Size(300, 32);
            this.labelTitreStatut.TabIndex = 0;
            this.labelTitreStatut.Text = "📊 Statut & Priorité";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.label4.ForeColor = Color.FromArgb(141, 110, 99);
            this.label4.Location = new Point(25, 75);
            this.label4.Name = "label4";
            this.label4.Size = new Size(80, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "📌 Statut";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.label10.ForeColor = Color.FromArgb(62, 39, 35);
            this.label10.Location = new Point(300, 72);
            this.label10.Name = "label10";
            this.label10.Size = new Size(200, 32);
            this.label10.TabIndex = 2;
            this.label10.Text = "(En cours)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.label5.ForeColor = Color.FromArgb(141, 110, 99);
            this.label5.Location = new Point(25, 125);
            this.label5.Name = "label5";
            this.label5.Size = new Size(120, 25);
            this.label5.TabIndex = 3;
            this.label5.Text = "⚡ Priorité";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.label11.ForeColor = Color.FromArgb(220, 53, 69);
            this.label11.Location = new Point(300, 122);
            this.label11.Name = "label11";
            this.label11.Size = new Size(150, 32);
            this.label11.TabIndex = 4;
            this.label11.Text = "(Haute)";
            // 
            // labelFooter
            // 
            this.labelFooter.AutoSize = true;
            this.labelFooter.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.labelFooter.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelFooter.Location = new Point(30, 600);
            this.labelFooter.Name = "labelFooter";
            this.labelFooter.Size = new Size(320, 20);
            this.labelFooter.TabIndex = 3;
            this.labelFooter.Text = "© 2025 VeloShop Admin - Tous droits réservés";
            // 
            // demandesav
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.Controls.Add(this.labelFooter);
            this.Controls.Add(this.panelStatut);
            this.Controls.Add(this.panelTicket);
            this.Controls.Add(this.panelHeader);
            this.Name = "demandesav";
            this.Size = new Size(1252, 655);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelTicket.ResumeLayout(false);
            this.panelTicket.PerformLayout();
            this.panelStatut.ResumeLayout(false);
            this.panelStatut.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label label6;
        private Label labelSousTitre;
        private Panel panelTicket;
        private Label labelTitreTicket;
        private Label label1;
        private Label label7;
        private Label label2;
        private Label label8;
        private Label label3;
        private Label label9;
        private Panel panelStatut;
        private Label labelTitreStatut;
        private Label label4;
        private Label label10;
        private Label label5;
        private Label label11;
        private Label labelFooter;
    }
}