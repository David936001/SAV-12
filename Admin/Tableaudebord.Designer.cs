namespace VeloShop.Admin
{
    partial class Tableaudebord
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.panelHeader = new Panel();
            this.labelTitreHeader = new Label();
            this.labelSousTitre = new Label();
            this.labelDate = new Label();
            this.panelKPI1 = new Panel();
            this.labelKPI1Titre = new Label();
            this.labelKPI1Valeur = new Label();
            this.labelKPI1Badge = new Label();
            this.panelKPI2 = new Panel();
            this.labelKPI2Titre = new Label();
            this.labelKPI2Valeur = new Label();
            this.labelKPI2Badge = new Label();
            this.panelChart = new Panel();
            this.labelChartTitre = new Label();
            this.chartUtilisateurs = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelTable = new Panel();
            this.labelTableTitre = new Label();
            this.dataGridViewUtilisateurs = new DataGridView();
            this.buttonRefresh = new Button();
            this.panelHeader.SuspendLayout();
            this.panelKPI1.SuspendLayout();
            this.panelKPI2.SuspendLayout();
            this.panelChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartUtilisateurs)).BeginInit();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUtilisateurs)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.labelTitreHeader);
            this.panelHeader.Controls.Add(this.labelSousTitre);
            this.panelHeader.Controls.Add(this.labelDate);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1200, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // labelTitreHeader
            // 
            this.labelTitreHeader.AutoSize = true;
            this.labelTitreHeader.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.labelTitreHeader.ForeColor = Color.White;
            this.labelTitreHeader.Location = new Point(30, 15);
            this.labelTitreHeader.Name = "labelTitreHeader";
            this.labelTitreHeader.Size = new Size(380, 50);
            this.labelTitreHeader.TabIndex = 0;
            this.labelTitreHeader.Text = "📊 Tableau de Bord";
            // 
            // labelSousTitre
            // 
            this.labelSousTitre.AutoSize = true;
            this.labelSousTitre.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelSousTitre.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitre.Location = new Point(35, 65);
            this.labelSousTitre.Name = "labelSousTitre";
            this.labelSousTitre.Size = new Size(300, 23);
            this.labelSousTitre.TabIndex = 1;
            this.labelSousTitre.Text = "Vue d\'ensemble de la boutique";
            // 
            // labelDate
            // 
            this.labelDate.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelDate.ForeColor = Color.FromArgb(200, 180, 170);
            this.labelDate.Location = new Point(950, 40);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new Size(220, 30);
            this.labelDate.TabIndex = 2;
            this.labelDate.Text = "📅 10/11/2025";
            this.labelDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelKPI1
            // 
            this.panelKPI1.BackColor = Color.White;
            this.panelKPI1.Controls.Add(this.labelKPI1Titre);
            this.panelKPI1.Controls.Add(this.labelKPI1Valeur);
            this.panelKPI1.Controls.Add(this.labelKPI1Badge);
            this.panelKPI1.Location = new Point(30, 120);
            this.panelKPI1.Name = "panelKPI1";
            this.panelKPI1.Size = new Size(270, 130);
            this.panelKPI1.TabIndex = 1;
            // 
            // labelKPI1Titre
            // 
            this.labelKPI1Titre.AutoSize = true;
            this.labelKPI1Titre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelKPI1Titre.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelKPI1Titre.Location = new Point(15, 15);
            this.labelKPI1Titre.Name = "labelKPI1Titre";
            this.labelKPI1Titre.Size = new Size(180, 23);
            this.labelKPI1Titre.TabIndex = 0;
            this.labelKPI1Titre.Text = "👥 Utilisateurs";
            // 
            // labelKPI1Valeur
            // 
            this.labelKPI1Valeur.AutoSize = true;
            this.labelKPI1Valeur.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            this.labelKPI1Valeur.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelKPI1Valeur.Location = new Point(10, 40);
            this.labelKPI1Valeur.Name = "labelKPI1Valeur";
            this.labelKPI1Valeur.Size = new Size(90, 71);
            this.labelKPI1Valeur.TabIndex = 1;
            this.labelKPI1Valeur.Text = "0";
            // 
            // labelKPI1Badge
            // 
            this.labelKPI1Badge.BackColor = Color.FromArgb(212, 237, 218);
            this.labelKPI1Badge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelKPI1Badge.ForeColor = Color.FromArgb(21, 115, 71);
            this.labelKPI1Badge.Location = new Point(140, 75);
            this.labelKPI1Badge.Name = "labelKPI1Badge";
            this.labelKPI1Badge.Size = new Size(110, 30);
            this.labelKPI1Badge.TabIndex = 2;
            this.labelKPI1Badge.Text = "+0%";
            this.labelKPI1Badge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelKPI2
            // 
            this.panelKPI2.BackColor = Color.White;
            this.panelKPI2.Controls.Add(this.labelKPI2Titre);
            this.panelKPI2.Controls.Add(this.labelKPI2Valeur);
            this.panelKPI2.Controls.Add(this.labelKPI2Badge);
            this.panelKPI2.Location = new Point(320, 120);
            this.panelKPI2.Name = "panelKPI2";
            this.panelKPI2.Size = new Size(270, 130);
            this.panelKPI2.TabIndex = 2;
            // 
            // labelKPI2Titre
            // 
            this.labelKPI2Titre.AutoSize = true;
            this.labelKPI2Titre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelKPI2Titre.ForeColor = Color.FromArgb(141, 110, 99);
            this.labelKPI2Titre.Location = new Point(15, 15);
            this.labelKPI2Titre.Name = "labelKPI2Titre";
            this.labelKPI2Titre.Size = new Size(180, 23);
            this.labelKPI2Titre.TabIndex = 0;
            this.labelKPI2Titre.Text = "🛠️ Réclamations";
            // 
            // labelKPI2Valeur
            // 
            this.labelKPI2Valeur.AutoSize = true;
            this.labelKPI2Valeur.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            this.labelKPI2Valeur.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelKPI2Valeur.Location = new Point(10, 40);
            this.labelKPI2Valeur.Name = "labelKPI2Valeur";
            this.labelKPI2Valeur.Size = new Size(90, 71);
            this.labelKPI2Valeur.TabIndex = 1;
            this.labelKPI2Valeur.Text = "0";
            // 
            // labelKPI2Badge
            // 
            this.labelKPI2Badge.BackColor = Color.FromArgb(255, 243, 205);
            this.labelKPI2Badge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelKPI2Badge.ForeColor = Color.FromArgb(133, 100, 4);
            this.labelKPI2Badge.Location = new Point(140, 75);
            this.labelKPI2Badge.Name = "labelKPI2Badge";
            this.labelKPI2Badge.Size = new Size(110, 30);
            this.labelKPI2Badge.TabIndex = 2;
            this.labelKPI2Badge.Text = "En cours";
            this.labelKPI2Badge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelChart
            // 
            this.panelChart.BackColor = Color.White;
            this.panelChart.Controls.Add(this.labelChartTitre);
            this.panelChart.Controls.Add(this.chartUtilisateurs);
            this.panelChart.Location = new Point(610, 120);
            this.panelChart.Name = "panelChart";
            this.panelChart.Size = new Size(560, 300);
            this.panelChart.TabIndex = 3;
            // 
            // labelChartTitre
            // 
            this.labelChartTitre.AutoSize = true;
            this.labelChartTitre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.labelChartTitre.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelChartTitre.Location = new Point(15, 10);
            this.labelChartTitre.Name = "labelChartTitre";
            this.labelChartTitre.Size = new Size(300, 28);
            this.labelChartTitre.TabIndex = 0;
            this.labelChartTitre.Text = "📊 Utilisateurs par rôle";
            // 
            // chartUtilisateurs
            // 
            chartArea1.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 240, 240);
            chartArea1.BackColor = Color.White;
            chartArea1.Name = "MainArea";
            this.chartUtilisateurs.ChartAreas.Add(chartArea1);
            legend1.Font = new Font("Segoe UI", 9F);
            legend1.Name = "Legend1";
            this.chartUtilisateurs.Legends.Add(legend1);
            this.chartUtilisateurs.Location = new Point(15, 45);
            this.chartUtilisateurs.Name = "chartUtilisateurs";
            this.chartUtilisateurs.Size = new Size(530, 245);
            this.chartUtilisateurs.TabIndex = 1;
            // 
            // panelTable
            // 
            this.panelTable.BackColor = Color.White;
            this.panelTable.Controls.Add(this.labelTableTitre);
            this.panelTable.Controls.Add(this.dataGridViewUtilisateurs);
            this.panelTable.Controls.Add(this.buttonRefresh);
            this.panelTable.Location = new Point(30, 270);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new Size(560, 400);
            this.panelTable.TabIndex = 4;
            // 
            // labelTableTitre
            // 
            this.labelTableTitre.AutoSize = true;
            this.labelTableTitre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.labelTableTitre.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTableTitre.Location = new Point(15, 10);
            this.labelTableTitre.Name = "labelTableTitre";
            this.labelTableTitre.Size = new Size(300, 28);
            this.labelTableTitre.TabIndex = 0;
            this.labelTableTitre.Text = "👥 Liste des utilisateurs";
            // 
            // dataGridViewUtilisateurs
            // 
            this.dataGridViewUtilisateurs.AllowUserToAddRows = false;
            this.dataGridViewUtilisateurs.AllowUserToDeleteRows = false;
            this.dataGridViewUtilisateurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewUtilisateurs.BackgroundColor = Color.White;
            this.dataGridViewUtilisateurs.BorderStyle = BorderStyle.None;
            this.dataGridViewUtilisateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUtilisateurs.Location = new Point(15, 45);
            this.dataGridViewUtilisateurs.Name = "dataGridViewUtilisateurs";
            this.dataGridViewUtilisateurs.ReadOnly = true;
            this.dataGridViewUtilisateurs.RowHeadersVisible = false;
            this.dataGridViewUtilisateurs.RowTemplate.Height = 35;
            this.dataGridViewUtilisateurs.Size = new Size(530, 300);
            this.dataGridViewUtilisateurs.TabIndex = 1;
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.BackColor = Color.FromArgb(230, 126, 34);
            this.buttonRefresh.Cursor = Cursors.Hand;
            this.buttonRefresh.FlatAppearance.BorderSize = 0;
            this.buttonRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.buttonRefresh.FlatStyle = FlatStyle.Flat;
            this.buttonRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonRefresh.ForeColor = Color.White;
            this.buttonRefresh.Location = new Point(15, 355);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new Size(150, 35);
            this.buttonRefresh.TabIndex = 2;
            this.buttonRefresh.Text = "🔄 Rafraîchir";
            this.buttonRefresh.UseVisualStyleBackColor = false;
            
            // 
            // Tableaudebord
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.panelChart);
            this.Controls.Add(this.panelKPI2);
            this.Controls.Add(this.panelKPI1);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Tableaudebord";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Tableau de Bord Admin";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelKPI1.ResumeLayout(false);
            this.panelKPI1.PerformLayout();
            this.panelKPI2.ResumeLayout(false);
            this.panelKPI2.PerformLayout();
            this.panelChart.ResumeLayout(false);
            this.panelChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartUtilisateurs)).EndInit();
            this.panelTable.ResumeLayout(false);
            this.panelTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUtilisateurs)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitreHeader;
        private Label labelSousTitre;
        private Label labelDate;
        private Panel panelKPI1;
        private Label labelKPI1Titre;
        private Label labelKPI1Valeur;
        private Label labelKPI1Badge;
        private Panel panelKPI2;
        private Label labelKPI2Titre;
        private Label labelKPI2Valeur;
        private Label labelKPI2Badge;
        private Panel panelChart;
        private Label labelChartTitre;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartUtilisateurs;
        private Panel panelTable;
        private Label labelTableTitre;
        private DataGridView dataGridViewUtilisateurs;
        private Button buttonRefresh;
    }
}