namespace VeloShop.Admin
{
    partial class chat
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
            this.labelTitre = new Label();
            this.labelSousTitre = new Label();
            this.panelUtilisateurs = new Panel();
            this.labelTitreUtilisateurs = new Label();
            this.listBoxUtilisateurs = new ListBox();
            this.textBox1 = new TextBox();
            this.label1 = new Label();
            this.panelChat = new Panel();
            this.labelTitreChat = new Label();
            this.richTextBoxMessages = new RichTextBox();
            this.panelSend = new Panel();
            this.maskedTextBox1 = new MaskedTextBox();
            this.button1 = new Button();
            this.panelActions = new Panel();
            this.button2 = new Button();
            this.button3 = new Button();
            this.panelHeader.SuspendLayout();
            this.panelUtilisateurs.SuspendLayout();
            this.panelChat.SuspendLayout();
            this.panelSend.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = Color.FromArgb(44, 24, 16);
            this.panelHeader.Controls.Add(this.labelTitre);
            this.panelHeader.Controls.Add(this.labelSousTitre);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1200, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // labelTitre
            // 
            this.labelTitre.AutoSize = true;
            this.labelTitre.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.labelTitre.ForeColor = Color.White;
            this.labelTitre.Location = new Point(30, 15);
            this.labelTitre.Name = "labelTitre";
            this.labelTitre.Size = new Size(250, 50);
            this.labelTitre.TabIndex = 0;
            this.labelTitre.Text = "💬 Chat Admin";
            // 
            // labelSousTitre
            // 
            this.labelSousTitre.AutoSize = true;
            this.labelSousTitre.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            this.labelSousTitre.ForeColor = Color.FromArgb(230, 126, 34);
            this.labelSousTitre.Location = new Point(35, 65);
            this.labelSousTitre.Name = "labelSousTitre";
            this.labelSousTitre.Size = new Size(350, 23);
            this.labelSousTitre.TabIndex = 1;
            this.labelSousTitre.Text = "Communiquez avec vos clients";
            // 
            // panelUtilisateurs
            // 
            this.panelUtilisateurs.BackColor = Color.White;
            this.panelUtilisateurs.Controls.Add(this.labelTitreUtilisateurs);
            this.panelUtilisateurs.Controls.Add(this.listBoxUtilisateurs);
            this.panelUtilisateurs.Controls.Add(this.textBox1);
            this.panelUtilisateurs.Controls.Add(this.label1);
            this.panelUtilisateurs.Location = new Point(30, 130);
            this.panelUtilisateurs.Name = "panelUtilisateurs";
            this.panelUtilisateurs.Size = new Size(350, 600);
            this.panelUtilisateurs.TabIndex = 1;
            // 
            // labelTitreUtilisateurs
            // 
            this.labelTitreUtilisateurs.AutoSize = true;
            this.labelTitreUtilisateurs.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreUtilisateurs.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreUtilisateurs.Location = new Point(15, 15);
            this.labelTitreUtilisateurs.Name = "labelTitreUtilisateurs";
            this.labelTitreUtilisateurs.Size = new Size(220, 32);
            this.labelTitreUtilisateurs.TabIndex = 0;
            this.labelTitreUtilisateurs.Text = "👥 Utilisateurs";
            // 
            // listBoxUtilisateurs
            // 
            this.listBoxUtilisateurs.BorderStyle = BorderStyle.FixedSingle;
            this.listBoxUtilisateurs.Font = new Font("Segoe UI", 11F);
            this.listBoxUtilisateurs.FormattingEnabled = true;
            this.listBoxUtilisateurs.ItemHeight = 25;
            this.listBoxUtilisateurs.Location = new Point(15, 130);
            this.listBoxUtilisateurs.Name = "listBoxUtilisateurs";
            this.listBoxUtilisateurs.Size = new Size(320, 454);
            this.listBoxUtilisateurs.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = BorderStyle.FixedSingle;
            this.textBox1.Font = new Font("Segoe UI", 11F);
            this.textBox1.Location = new Point(15, 85);
            this.textBox1.Name = "textBox1";
            this.textBox1.PlaceholderText = "🔍 Rechercher un utilisateur...";
            this.textBox1.Size = new Size(320, 32);
            this.textBox1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.label1.ForeColor = Color.FromArgb(180, 160, 150);
            this.label1.Location = new Point(15, 60);
            this.label1.Name = "label1";
            this.label1.Size = new Size(100, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "🔍 Rechercher";
            // 
            // panelChat
            // 
            this.panelChat.BackColor = Color.White;
            this.panelChat.Controls.Add(this.labelTitreChat);
            this.panelChat.Controls.Add(this.richTextBoxMessages);
            this.panelChat.Controls.Add(this.panelSend);
            this.panelChat.Location = new Point(400, 130);
            this.panelChat.Name = "panelChat";
            this.panelChat.Size = new Size(590, 600);
            this.panelChat.TabIndex = 2;
            // 
            // labelTitreChat
            // 
            this.labelTitreChat.AutoSize = true;
            this.labelTitreChat.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitreChat.ForeColor = Color.FromArgb(62, 39, 35);
            this.labelTitreChat.Location = new Point(15, 15);
            this.labelTitreChat.Name = "labelTitreChat";
            this.labelTitreChat.Size = new Size(300, 32);
            this.labelTitreChat.TabIndex = 0;
            this.labelTitreChat.Text = "💬 Conversation";
            // 
            // richTextBoxMessages
            // 
            this.richTextBoxMessages.BackColor = Color.FromArgb(250, 250, 250);
            this.richTextBoxMessages.BorderStyle = BorderStyle.FixedSingle;
            this.richTextBoxMessages.Font = new Font("Segoe UI", 11F);
            this.richTextBoxMessages.Location = new Point(15, 60);
            this.richTextBoxMessages.Name = "richTextBoxMessages";
            this.richTextBoxMessages.ReadOnly = true;
            this.richTextBoxMessages.Size = new Size(560, 450);
            this.richTextBoxMessages.TabIndex = 1;
            this.richTextBoxMessages.Text = "";
            // 
            // panelSend
            // 
            this.panelSend.BackColor = Color.FromArgb(253, 246, 240);
            this.panelSend.Controls.Add(this.maskedTextBox1);
            this.panelSend.Controls.Add(this.button1);
            this.panelSend.Location = new Point(15, 520);
            this.panelSend.Name = "panelSend";
            this.panelSend.Size = new Size(560, 65);
            this.panelSend.TabIndex = 2;
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.BorderStyle = BorderStyle.FixedSingle;
            this.maskedTextBox1.Font = new Font("Segoe UI", 11F);
            this.maskedTextBox1.Location = new Point(10, 15);
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new Size(440, 32);
            this.maskedTextBox1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = Color.FromArgb(230, 126, 34);
            this.button1.Cursor = Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.button1.FlatStyle = FlatStyle.Flat;
            this.button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.button1.ForeColor = Color.White;
            this.button1.Location = new Point(460, 12);
            this.button1.Name = "button1";
            this.button1.Size = new Size(90, 40);
            this.button1.TabIndex = 1;
            this.button1.Text = "📤 Envoyer";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // panelActions
            // 
            this.panelActions.BackColor = Color.White;
            this.panelActions.Controls.Add(this.button2);
            this.panelActions.Controls.Add(this.button3);
            this.panelActions.Location = new Point(1010, 130);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new Size(160, 600);
            this.panelActions.TabIndex = 3;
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
            this.button2.Location = new Point(15, 20);
            this.button2.Name = "button2";
            this.button2.Size = new Size(130, 55);
            this.button2.TabIndex = 0;
            this.button2.Text = "← Retour";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = Color.FromArgb(230, 126, 34);
            this.button3.Cursor = Cursors.Hand;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
            this.button3.FlatStyle = FlatStyle.Flat;
            this.button3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.button3.ForeColor = Color.White;
            this.button3.Location = new Point(15, 90);
            this.button3.Name = "button3";
            this.button3.Size = new Size(130, 55);
            this.button3.TabIndex = 1;
            this.button3.Text = "🔄 Rafraîchir";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // chat
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(253, 246, 240);
            this.ClientSize = new Size(1200, 760);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.panelChat);
            this.Controls.Add(this.panelUtilisateurs);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "chat";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VeloShop - Chat Admin";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelUtilisateurs.ResumeLayout(false);
            this.panelUtilisateurs.PerformLayout();
            this.panelChat.ResumeLayout(false);
            this.panelChat.PerformLayout();
            this.panelSend.ResumeLayout(false);
            this.panelSend.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitre;
        private Label labelSousTitre;
        private Panel panelUtilisateurs;
        private Label labelTitreUtilisateurs;
        private ListBox listBoxUtilisateurs;
        private TextBox textBox1;
        private Label label1;
        private Panel panelChat;
        private Label labelTitreChat;
        private RichTextBox richTextBoxMessages;
        private Panel panelSend;
        private MaskedTextBox maskedTextBox1;
        private Button button1;
        private Panel panelActions;
        private Button button2;
        private Button button3;
    }

}
