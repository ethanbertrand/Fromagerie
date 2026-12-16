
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

            ConfigurerFenetre();

            idAcheteur = Global.idAcheteur;
            idCommande = Global.idCommande;

            ConfigurerPanier();
            ChargerPanierDepuisBDD();
        }

        public Panier(
            string nomFromageRecu,
            int idAcheteurRecu,
            int idCommandeRecu)
        {
            InitializeComponent();

            ConfigurerFenetre();

            idAcheteur = idAcheteurRecu;
            idCommande = idCommandeRecu;

            ConfigurerPanier();
            ChargerPanierDepuisBDD();
        }
        private void CentrerBoutonValidation()
        {
            btnPanier.Left =
                (mainPanel.ClientSize.Width - btnPanier.Width) / 2;

            btnPanier.Top = cartCard.Bottom + 15;
        }
        private void ConfigurerFenetre()
        {
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            mainPanel.Resize += (s, e) =>
            {
                CentrerBoutonValidation();
            };

            this.Shown += (s, e) =>
            {
                CentrerBoutonValidation();
            };
        }

        private void ConfigurerPanier()
        {
            cmdPanier.AutoSize = false;
            cmdPanier.AutoScroll = true;
            cmdPanier.FlowDirection = FlowDirection.TopDown;
            cmdPanier.WrapContents = false;
        }

        

        // Recharge uniquement les articles de la commande de cet utilisateur.
        private void ChargerPanierDepuisBDD()
        {
            SessionPanier.Articles.Clear();

            if (idAcheteur <= 0 || idCommande <= 0)
            {
                AfficherPanier();
                return;
            }

            try
            {
                using (var conn =
                    new MySqlConnection(Global.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            f.id,
                            f.nom,
                            f.poids,
                            f.prix_kg,
                            a.Quantite
                        FROM Achat a
                        INNER JOIN Fromage f
                            ON f.id = a.id_1
                        INNER JOIN Commande c
                            ON c.id = a.id
                        WHERE c.id = @idCommande
                        AND c.id_1 = @idAcheteur
                        AND c.id_statut = 5";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@idCommande", idCommande);

                        cmd.Parameters.AddWithValue(
                            "@idAcheteur", idAcheteur);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                SessionPanier.Articles.Add(
                                    new FromagesPanierSauvegarde
                                    {
                                        IdFromage =
                                            Convert.ToInt32(reader["id"]),

                                        nomDuFromage =
                                            reader["nom"].ToString(),

                                        Poids =
                                            Convert.ToDecimal(reader["poids"]),

                                        prix_kg =
                                            Convert.ToDecimal(reader["prix_kg"]),

                                        Quantite =
                                            Convert.ToDecimal(reader["Quantite"])
                                    });
                            }
                        }
                    }
                }

                AfficherPanier();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement du panier : " + ex.Message);
            }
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
                    Width = cmdPanier.ClientSize.Width - 25,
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
                    decimal nouvelleQuantite = article.Quantite - PAS;

                    if (nouvelleQuantite <= 0)
                    {
                        nouvelleQuantite = 0;
                    }

                    if (ModifierQuantite(article.IdFromage, nouvelleQuantite))
                    {
                        if (nouvelleQuantite == 0)
                            SessionPanier.Articles.Remove(article);
                        else
                            article.Quantite = nouvelleQuantite;

                        AfficherPanier();
                    }
                };

                btnPlus.Click += (s, e) =>
                {
                    decimal nouvelleQuantite = article.Quantite + PAS;

                    if (ModifierQuantite(article.IdFromage, nouvelleQuantite))
                    {
                        article.Quantite = nouvelleQuantite;
                        AfficherPanier();
                    }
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
                Padding = new Padding(10),
                Text =
                    "Poids total du panier : " +
                    poidsTotalPanier.ToString("F3") + " kg\n" +
                    "Prix total du panier : " +
                    prixTotalPanier.ToString("C2")
            };

            cmdPanier.Controls.Add(lblTotalPanier);

            cmdPanier.ResumeLayout(true);
        }

        // Met à jour la quantité dans Achat et recalcule Commande.prix_total.
        private bool ModifierQuantite(int idFromage, decimal nouvelleQuantite)
        {
            try
            {
                using (var conn =
                    new MySqlConnection(Global.ConnectionString))
                {
                    conn.Open();

                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string query;

                            if (nouvelleQuantite <= 0)
                            {
                                query = @"
                                    DELETE FROM Achat
                                    WHERE id = @idCommande
                                    AND id_1 = @idFromage";
                            }
                            else
                            {
                                query = @"
                                    UPDATE Achat
                                    SET Quantite = @quantite
                                    WHERE id = @idCommande
                                    AND id_1 = @idFromage";
                            }

                            using (var cmd =
                                new MySqlCommand(query, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@idCommande", idCommande);

                                cmd.Parameters.AddWithValue(
                                    "@idFromage", idFromage);

                                if (nouvelleQuantite > 0)
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@quantite", nouvelleQuantite);
                                }

                                int lignes = cmd.ExecuteNonQuery();

                                if (lignes == 0)
                                {
                                    throw new Exception(
                                        "Article introuvable dans la commande.");
                                }
                            }

                            RecalculerPrixTotal(conn, transaction);

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la modification du panier : " + ex.Message);

                return false;
            }
        }

        private void RecalculerPrixTotal(
            MySqlConnection conn,
            MySqlTransaction transaction)
        {
            string query = @"
                UPDATE Commande
                SET prix_total = (
                    SELECT COALESCE(SUM(a.Quantite * f.prix_kg), 0)
                    FROM Achat a
                    INNER JOIN Fromage f
                        ON f.id = a.id_1
                    WHERE a.id = @idCommande
                )
                WHERE id = @idCommande
                AND id_1 = @idAcheteur
                AND id_statut = 5";

            using (var cmd =
                new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue(
                    "@idCommande", idCommande);

                cmd.Parameters.AddWithValue(
                    "@idAcheteur", idAcheteur);

                cmd.ExecuteNonQuery();
            }
        }

        // Validation de la commande.
        private void btnPanier_Click(object sender, EventArgs e)
        {
            if (SessionPanier.Articles.Count == 0)
            {
                MessageBox.Show("Votre panier est vide !");
                return;
            }

            if (idAcheteur <= 0 || idCommande <= 0)
            {
                MessageBox.Show("Identifiant acheteur ou commande manquant !");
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
                        SET id_statut = 1
                        WHERE id = @idCommande
                        AND id_1 = @idAcheteur
                        AND id_statut = 5";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@idAcheteur", idAcheteur);

                        cmd.Parameters.AddWithValue(
                            "@idCommande", idCommande);

                        int lignesAffectees = cmd.ExecuteNonQuery();

                        if (lignesAffectees > 0)
                        {
                            MessageBox.Show(
                                "Commande passée avec succès !");

                            // On vide seulement la liste en mémoire.
                            // Les lignes Achat restent dans la base
                            // pour conserver l'historique de la commande.
                            SessionPanier.Articles.Clear();

                            AfficherPanier();
                            FinaliserCommandes page = new FinaliserCommandes();
                            page.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Commande introuvable ou déjà validée.");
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

        private void pageSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}
