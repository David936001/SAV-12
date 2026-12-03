using System;
using System.Windows.Forms;

namespace VeloShop.Admin
{
    public partial class pieceproduit : Form
    {
        private bool _section1Ouverte = false;
        private bool _section2Ouverte = false;
        private bool _section3Ouverte = false;
        private bool _section4Ouverte = false;
        private bool _section5Ouverte = false;
        private bool _section6Ouverte = false;
        private bool _section7Ouverte = false;
        private bool _section8Ouverte = false;

        public pieceproduit()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            _section1Ouverte = !_section1Ouverte;
            bool v = _section1Ouverte;
            label2.Visible = v;
            label10.Visible = v;
            label12.Visible = v;
            label11.Visible = v;
            button1.Text = v ? "1. Produit concerné ▲" : "1. Produit concerné ▼";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _section2Ouverte = !_section2Ouverte;
            bool v = _section2Ouverte;
            label3.Visible = v;
            label13.Visible = v;
            label14.Visible = v;
            label16.Visible = v;
            button2.Text = v ? "2. Pièce(s) concernée(s) ▲" : "2. Pièce(s) concernée(s) ▼";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _section3Ouverte = !_section3Ouverte;
            bool v = _section3Ouverte;
            label4.Visible = v;
            label15.Visible = v;
            label17.Visible = v;
            button3.Text = v ? "3. Nature du problème ▲" : "3. Nature du problème ▼";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _section4Ouverte = !_section4Ouverte;
            bool v = _section4Ouverte;
            label5.Visible = v;
            label19.Visible = v;
            label22.Visible = v;
            button4.Text = v ? "4. Garantie ▲" : "4. Garantie ▼";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            _section5Ouverte = !_section5Ouverte;
            bool v = _section5Ouverte;
            label6.Visible = v;
            label23.Visible = v;
            label18.Visible = v;
            button5.Text = v ? "5. Diagnostic ▲" : "5. Diagnostic ▼";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            _section6Ouverte = !_section6Ouverte;
            bool v = _section6Ouverte;
            label7.Visible = v;
            label24.Visible = v;
            label25.Visible = v;
            label26.Visible = v;
            button6.Text = v ? "6. Solution ▲" : "6. Solution ▼";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            _section7Ouverte = !_section7Ouverte;
            bool v = _section7Ouverte;
            label8.Visible = v;
            label27.Visible = v;
            label28.Visible = v;
            button7.Text = v ? "7. Logistique ▲" : "7. Logistique ▼";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            _section8Ouverte = !_section8Ouverte;
            bool v = _section8Ouverte;
            label9.Visible = v;
            label31.Visible = v;
            label29.Visible = v;
            label30.Visible = v;
            button8.Text = v ? "8. Stock et coûts ▲" : "8. Stock et coûts ▼";
        }
    }
}