using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static Fromagerie.FromagesPanierSauvegarde;

namespace Fromagerie
{
    public partial class Panier : Form
    {
        private object panierEnCours;
        private Label lblTotalPanier = new Label();

        public Panier(string nomFromageRecu)
        {
            InitializeComponent();

            //cmdPanier -> flowLayoutPanel
            cmdPanier.Dock = DockStyle.Top;
            cmdPanier.AutoSize = true;
            cmdPanier.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            AfficherPanier();

        }

        private void AfficherPanier()
        {
            /*DataGridView TableauDuPanier = new DataGridView();
            TableauDuPanier.DataSource = null;
            TableauDuPanier.DataSource = panierEnCours;*/

            /*DataTable dt = new DataTable();

            using (var connection = new MySqlConnection(Global.ConnectionString))
            using (var adapter = new MySqlDataAdapter("SELECT nom, Poids, prix_kg FROM Fromage ", connection))
            {
                adapter.Fill(dt); // ouvre et ferme la connexion automatiquement
            }*/

            cmdPanier.SuspendLayout();

            cmdPanier.Controls.Clear();

            foreach (var article in SessionPanier.Articles.ToList())
            {
                
                Panel ligne = new Panel
                {
                    Width = cmdPanier.Width - 25,
                    Height = 45,
                    BorderStyle = BorderStyle.FixedSingle
                };

                /*Label lblInfos = new Label
                {
                    Text = $"{article.nomDuFromage} | Poids total : {article.PoidsTotal} kg | {article.Total:C2} " + nomFromageRecu,
                    AutoSize = true,
                    Location = new Point(10, 14)
                };*/

                Label lblInfos = new Label
                {
                    AutoSize = true,
                    Location = new Point(10, 10),

                    Text =
               "Nom : " + article.nomDuFromage + "\n" +
               "Poids : " + article.PoidsTotal + " kg\n" +
               "Prix au kg : " + article.prix_kg.ToString("C2") + "\n" +
               "Quantité : " + article.Quantite + "\n" +
               "Total : " + article.Total.ToString("C2")
                };


                Button btnMoins = new Button
                {
                    Text = "-",
                    Width = 30,
                    Location = new Point(320, 10)
                };

                Label lblQte = new Label
                {
                    Text = article.Quantite.ToString(),
                    Width = 30,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(355, 14)
                };

                Button btnPlus = new Button
                {
                    Text = "+",
                    Width = 30,
                    Location = new Point(390, 10)
                };

                // bouton -
                btnMoins.Click += (s, e) =>
                {
                    if (article.Quantite > 1)
                        article.Quantite--;
                    else
                        SessionPanier.Articles.Remove(article);

                    AfficherPanier(); // Rafraîchit l'affichage
                };

                // bouton +
                btnPlus.Click += (s, e) =>
                {
                    article.Quantite++;
                    AfficherPanier(); // Rafraîchit l'affichage
                };

                ligne.Controls.Add(lblInfos);
                ligne.Controls.Add(btnMoins);
                ligne.Controls.Add(lblQte);
                ligne.Controls.Add(btnPlus);

                cmdPanier.Controls.Add(ligne);
            }

            // Mettre à jour le total global du panier
            decimal totalGeneral = SessionPanier.Articles.Sum(a => a.Total);
            lblTotalPanier.Text = $"Total : {totalGeneral:C2}";


        }


        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
