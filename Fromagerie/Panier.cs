using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using static Fromagerie.FromagesPanierSauvegarde;

namespace Fromagerie
{
    public partial class Panier : Form
    {
        private object panierEnCours;
        private Label lblTotalPanier = new Label();

        private const decimal PAS = 0.250M;

        public Panier(string nomFromageRecu)
        {
            InitializeComponent();


            //cmdPanier -> flowLayoutPanel
            //cmdPanier.Dock = DockStyle.Fill;
            cmdPanier.AutoSize = false;
            cmdPanier.AutoScroll = true;
            //cmdPanier.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cmdPanier.FlowDirection = FlowDirection.TopDown;
            cmdPanier.WrapContents = false;
            AfficherPanier();

        }

        private void AfficherPanier()
        {
            //MessageBox.Show("Articles : " + SessionPanier.Articles.Count);
            //MessageBox.Show(string.Join("\n", SessionPanier.Articles.Select(a => a.nomDuFromage + " x" + a.Quantite)));
            cmdPanier.SuspendLayout();
            cmdPanier.Controls.Clear();

            decimal prixTotalPanier = 0;
            decimal poidsTotalPanier = 0;

            

            foreach (var article in SessionPanier.Articles.ToList())
            {
                Panel ligne = new Panel
                {
                    Width = cmdPanier.Width - 25,
                    Height = 70,
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label lblNom = new Label
                {
                    AutoSize = true,
                    Location = new Point(10, 10),
                    Text = article.nomDuFromage + "\n"
                };

                Button btnMoins = new Button { Text = "-", Width = 30, Location = new Point(250, 20) };

                Label lblQte = new Label
                {
                    Text = article.Quantite.ToString("F3") + " kg",
                    Width = 70,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(285, 24)
                };

                Button btnPlus = new Button { Text = "+", Width = 30, Location = new Point(360, 20) };

                Label lblPrix = new Label
                {
                    AutoSize = true,
                    Location = new Point(410, 24),
                    Text = (article.prix_kg * article.Quantite).ToString("C2")
                };

                btnMoins.Click += (s, e) =>
                {
                    if (article.Quantite > PAS)
                        article.Quantite -= PAS;
                    else
                    SessionPanier.Articles.Remove(article);
                    SessionPanier.Sauvegarder();
                    AfficherPanier();
                };

                btnPlus.Click += (s, e) =>
                {
                    article.Quantite += PAS;
                    SessionPanier.Sauvegarder();
                    AfficherPanier();
                };

                ligne.Controls.Add(lblNom);
                ligne.Controls.Add(btnMoins);
                ligne.Controls.Add(lblQte);
                ligne.Controls.Add(btnPlus);
                ligne.Controls.Add(lblPrix);
                cmdPanier.Controls.Add(ligne);

                poidsTotalPanier += article.Quantite;
                prixTotalPanier += article.prix_kg * article.Quantite;
            }


            Label lblTotalPanier = new Label
            {
                AutoSize = true,

                Text =
                    "Poids total du panier : " +
                    poidsTotalPanier.ToString("F3") + " kg\n" +

                    "Prix total du panier : " +
                    prixTotalPanier.ToString("C2")
            };
            cmdPanier.Controls.Add(lblTotalPanier);
            cmdPanier.ResumeLayout(true);
        }


        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmdPanier_Paint(object sender, PaintEventArgs e)
        {

        }

        private void navCatalogue_Click(object sender, EventArgs e)
        {
            TCatalog page = new TCatalog();
            page.Show();
            this.Hide();
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void navAccueil_Click(object sender, EventArgs e)
        {
            catalogue page = new catalogue();
            page.Show();
            this.Hide();
        }
    }
}
