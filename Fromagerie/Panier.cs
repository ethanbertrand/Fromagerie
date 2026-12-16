
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static Fromagerie.FromagesPanierSauvegarde;

namespace Fromagerie
{
    public partial class Panier : Form
    {
        private int idAcheteur;
        private int idCommande;

        private const decimal PAS = 0.250M;

        public Panier(string nomFromageRecu)
        {
            InitializeComponent();

            cmdPanier.AutoSize = false;
            cmdPanier.AutoScroll = true;
            cmdPanier.FlowDirection = FlowDirection.TopDown;
            cmdPanier.WrapContents = false;

            AfficherPanier();
        }

        public Panier(string nomFromageRecu, int idAcheteurRecu, int idCommandeRecu)
        {
            InitializeComponent();

            idAcheteur = idAcheteurRecu;
            idCommande = idCommandeRecu;

            cmdPanier.AutoSize = false;
            cmdPanier.AutoScroll = true;
            cmdPanier.FlowDirection = FlowDirection.TopDown;
            cmdPanier.WrapContents = false;

            AfficherPanier();
        }

        private void AfficherPanier()
        {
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
                    Text = article.nomDuFromage
                };

                Button btnMoins = new Button
                {
                    Text = "-",
                    Width = 30,
                    Location = new Point(250, 20)
                };

                Label lblQte = new Label
                {
                    Text = article.Quantite.ToString("F3") + " kg",
                    Width = 70,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(285, 24)
                };

                Button btnPlus = new Button
                {
                    Text = "+",
                    Width = 30,
                    Location = new Point(360, 20)
                };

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

        private void btnPanier_Click(object sender, EventArgs e)
        {
            if (SessionPanier.Articles.Count == 0)
            {
                MessageBox.Show("Votre panier est vide !");
                return;
            }

            if (idAcheteur <= 0 || idCommande <= 0)
            {
                MessageBox.Show(
                    "Identifiant acheteur ou commande manquant !\n" +
                    "Acheteur : " + idAcheteur + "\n" +
                    "Commande : " + idCommande
                );
                return;
            }

            using (MySqlConnection conn =
                new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        UPDATE Commande
                        SET id_statut = 1,
                            id_1 = @idAcheteur
                        WHERE id = @idCommande";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idAcheteur", idAcheteur);
                        cmd.Parameters.AddWithValue("@idCommande", idCommande);

                        int lignesAffectees = cmd.ExecuteNonQuery();

                        if (lignesAffectees > 0)
                        {
                            MessageBox.Show("Commande passée avec succès !");

                            SessionPanier.Articles.Clear();
                            SessionPanier.Sauvegarder();

                            AfficherPanier();
                        }
                        else
                        {
                            MessageBox.Show("Aucune commande trouvée.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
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

        private void navPanier_Click(object sender, EventArgs e)
        {
            TCatalog page = new TCatalog();
            page.Show();
            this.Hide();
        }
    }
}
