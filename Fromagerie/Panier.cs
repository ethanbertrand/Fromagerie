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
            cmdPanier.Dock = DockStyle.Top;
            cmdPanier.AutoSize = true;
            cmdPanier.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            AfficherPanier();

        }

        private void AfficherPanier()
        {
            
            cmdPanier.SuspendLayout();
            cmdPanier.Controls.Clear();

            decimal prixTotalPanier = 0;
            decimal poidsTotalPanier = 0;

            //FAUT AJT LES AUTRES LIGNES EN PANIER QUAND J'AJT UN FROMAGE car ça
            //m'affiche que le dernier fromage ajouté au panier, pas les autres.
            //finalement le problème c'est par rapport à l'id dans la bdd askip 
            //donc il faut renommer les id!
            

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
                    /*+
                           "Prix au kg : " + article.prix_kg.ToString("C2")*/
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

                    AfficherPanier();
                };

                btnPlus.Click += (s, e) =>
                {
                    article.Quantite += PAS;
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



            /*
            foreach (var article in SessionPanier.Articles.ToList())
            {
                
                Panel ligne = new Panel
                {
                    Width = cmdPanier.Width - 25,
                    Height = 45,
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label lblInfos = new Label
                {
                    AutoSize = true,
                    Location = new Point(10, 10),

                    Text =
               "Nom : " + article.nomDuFromage + "\n" +
               //"Poids : " + article.PoidsTotal + " kg\n" +
               "Prix au kg : " + article.prix_kg.ToString("C2") + "\n" +
               "Quantité : " + article.Quantite.ToString("F3") + " kg\n" +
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
                    Text = article.Quantite.ToString("F3") + " kg",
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
                    if (article.Quantite > PAS)
                    {
                        article.Quantite -= PAS;
                    }
                    else
                    {
                        SessionPanier.Articles.Remove(article);
                    }
                    AfficherPanier(); // Rafraîchit l'affichage
                };


                /* btnPlus.Click += (s, e) =>
                 {
                     article.Quantite++;
                     AfficherPanier(); // Rafraîchit l'affichage
                 };*/

            // bouton +
            //pour l'instant ça affiche plus la quantité quand j'suis sur cette page Panier.cs!
            /*btnPlus.Click += (s, e) =>
            {
                article.Quantite += PAS;

                AfficherPanier();
            };


            ligne.Controls.Add(lblInfos);
            ligne.Controls.Add(btnMoins);
            ligne.Controls.Add(lblQte);
            ligne.Controls.Add(btnPlus);

            cmdPanier.Controls.Add(ligne);

            // Calcul des totaux
            poidsTotalPanier += article.Quantite;
            prixTotalPanier += article.Total;
        }
        */
            /*// Mettre à jour le total global du panier
            decimal totalGeneral = SessionPanier.Articles.Sum(a => a.Total);
            //Total marche pas encore
            lblTotalPanier.Text = $"Total : {totalGeneral:C2}";
            */


            // Récapitulatif du panier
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
        }


        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
