namespace VeloShop.Admin
{
    partial class Listedesclients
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
            this.panelTable = new Panel();
            this.dataGridViewClients = new DataGridView();
            this.buttonRetour = new Button();
            this.labelFooter = new Label();
            this.panelHeader.SuspendLayout();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClients)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.labelSousTitre);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(900, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.label1.ForeColor = Color.White;
            this.label1.Location = new Point(30, 15);
            this.label1.Name = "label1";
            this.label1.Size = new Size(320, 50);
            this.label1.TabIndex = 0;
            this.label1.Text = "👥 Liste des clients";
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
            this.labelSousTitre.Text = "Tous les clients enregistrés dans la base";
            // 
            // panelTable
            // 
            this.panelTable.BackColor = Color.White;
            this.panelTable.Controls.Add(this.dataGridViewClients);
            this.panelTable.Location = new Point(30, 130);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new Size(840, 450);
            this.panelTable.TabIndex = 1;
            // 
            // dataGridViewClients
            // 
            this.dataGridViewClients.AllowUserToAddRows = false;
            this.dataGridViewClients.AllowUserToDeleteRows = false;
            this.dataGridViewClients.BackgroundColor = Color.White;
            this.dataGridViewClients.BorderStyle = BorderStyle.None;
            this.dataGridViewClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClients.Dock = DockStyle.Fill;
            this.dataGridViewClients.Location = new Point(0, 0);
            this.dataGridViewClients.Name = "dataGridViewClients";
            this.dataGridViewClients.ReadOnly = true;
            this.dataGridViewClients.RowHeadersVisible = false;
            this.dataGridViewClients.RowTemplate.Height = 35;
            this.dataGridViewClients.Size = new Size(840, 450);
            this.dataGridViewClients.TabIndex = 0;
            // 
            // buttonRetour
            // 
            this.buttonRetour.BackColor = Color.White;
            this.buttonRetour.Cursor = Cursors.Hand;
            this.buttonRetour.FlatAppearance.BorderColor = Color.FromArgb(230, 126, 34);
            this.buttonRetour.FlatAppearance.BorderSize = 2;
            this.buttonRetour.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 246, 240);
            this.buttonRetour.FlatStyle = FlatStyle.Flat;
            this.buttonRetour.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.buttonRetour.ForeColor = Color.FromArgb(230, 126, 34);
            this.buttonRetour.Location = new Point(30, 600);
            this.buttonRetour.Name = "buttonRetour";
            this.buttonRetour.Size = new Size(220, 50);
            this.buttonRetour.TabIndex = 2;
            this.buttonRetour.Text = "← Retour";
            this.buttonRetour.UseVisualStyleBackColor = false;
            this.buttonRetour.Click += new System.EventHandler(this.buttonRetour_Click);
            // 
            // labelFooter
            // 
            this.labelFooter.AutoSize = true;
            this.labelFooter.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.labelFooter.ForeColor = Color.FromArgb(180, 160, 150);
            this.labelFooter.Location = new Point(30, 660);
            this.labelFooter.Name = "labelFooter";
            this.labelFooter.Size = new Size(320, 20);
            this.labelFooter.TabIndex = 3;
            this.labelFooter.Text = "© 2025 VeloShop Admin - Tous droits réservés";
            // 
            // Listedesclients
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(900, 710);
            this.Controls.Add(this.labelFooter);
            this.Controls.Add(this.buttonRetour);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Listedesclients";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Liste des clients";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label label1;
        private Label labelSousTitre;
        private Panel panelTable;
        private DataGridView dataGridViewClients;
        private Button buttonRetour;
        private Label labelFooter;
    }
}