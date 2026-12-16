
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static Fromagerie.FromagesPanierSauvegarde;

namespace Fromagerie
{
    public partial class PAgeFromage : Form
    {
        private string nomFromage;
        private decimal prix_kg;

        public int IdFromage { get; private set; }
        public decimal Poids { get; private set; }

        public PAgeFromage(string nomFromageRecu)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            if (ChargerFromageDepuisBDD(nomFromageRecu))
            {
                ChargerFromages(nomFromage);
                InfoFromage();
            }
        }

        private bool ChargerFromageDepuisBDD(string nomFromageRecu)
        {
            string requete = @"
                SELECT id, nom, poids, prix_kg
                FROM Fromage
                WHERE nom = @nom
                LIMIT 1";

            try
            {
                using (var connection =
                    new MySqlConnection(Global.ConnectionString))
                using (var commande =
                    new MySqlCommand(requete, connection))
                {
                    commande.Parameters.AddWithValue("@nom", nomFromageRecu);

                    connection.Open();

                    using (var reader = commande.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Fromage introuvable !");
                            return false;
                        }

                        IdFromage = Convert.ToInt32(reader["id"]);
                        nomFromage = Convert.ToString(reader["nom"]);
                        Poids = Convert.ToDecimal(reader["poids"]);
                        prix_kg = Convert.ToDecimal(reader["prix_kg"]);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du fromage : " + ex.Message);
                return false;
            }
        }

        private bool VerifierOuCreerCommande()
        {
            try
            {
                using (var connection =
                    new MySqlConnection(Global.ConnectionString))
                {
                    connection.Open();

                    string recherche = @"
                        SELECT id
                        FROM Commande
                        WHERE id_1 = @idAcheteur
                        AND id_statut = 5
                        ORDER BY id DESC
                        LIMIT 1";

                    using (var cmd = new MySqlCommand(recherche, connection))
                    {
                        cmd.Parameters.AddWithValue(
                            "@idAcheteur", Global.idAcheteur);

                        object resultat = cmd.ExecuteScalar();

                        if (resultat != null && resultat != DBNull.Value)
                        {
                            Global.idCommande = Convert.ToInt32(resultat);
                            return true;
                        }
                    }

                    string insertion = @"
                        INSERT INTO Commande
                        (prix_total, id_1, id_2, dateheure, id_statut)
                        VALUES (0, @idAcheteur, @idAcheteur, NOW(), 5)";

                    using (var cmd = new MySqlCommand(insertion, connection))
                    {
                        cmd.Parameters.AddWithValue(
                            "@idAcheteur", Global.idAcheteur);

                        cmd.ExecuteNonQuery();

                        Global.idCommande = Convert.ToInt32(cmd.LastInsertedId);
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la création de la commande : " + ex.Message);

                return false;
            }
        }

        // Enregistre le fromage dans Achat et recalcule le prix de la commande.
        private bool EnregistrerAchat(decimal quantiteAjoutee)
        {
            using (var connection =
                new MySqlConnection(Global.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string insertion = @"
                            INSERT INTO Achat
                            (id, id_1, Quantite)
                            VALUES
                            (@idCommande, @idFromage, @quantite)
                            ON DUPLICATE KEY UPDATE
                            Quantite = Quantite + @quantite";

                        using (var cmd =
                            new MySqlCommand(insertion, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@idCommande", Global.idCommande);

                            cmd.Parameters.AddWithValue(
                                "@idFromage", IdFromage);

                            cmd.Parameters.AddWithValue(
                                "@quantite", quantiteAjoutee);

                            cmd.ExecuteNonQuery();
                        }

                        RecalculerPrixTotal(connection, transaction);

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Erreur lors de l'enregistrement du fromage : " +
                            ex.Message);

                        return false;
                    }
                }
            }
        }

        private void RecalculerPrixTotal(
            MySqlConnection connection,
            MySqlTransaction transaction)
        {
            string requete = @"
                UPDATE Commande
                SET prix_total = (
                    SELECT COALESCE(SUM(a.Quantite * f.prix_kg), 0)
                    FROM Achat a
                    INNER JOIN Fromage f ON f.id = a.id_1
                    WHERE a.id = @idCommande
                )
                WHERE id = @idCommande
                AND id_1 = @idAcheteur
                AND id_statut = 5";

            using (var cmd =
                new MySqlCommand(requete, connection, transaction))
            {
                cmd.Parameters.AddWithValue(
                    "@idCommande", Global.idCommande);

                cmd.Parameters.AddWithValue(
                    "@idAcheteur", Global.idAcheteur);

                cmd.ExecuteNonQuery();
            }
        }

        private void ChargerFromages(string nomFromageRecu)
        {
            Button btnFromageForm2 = new Button
            {
                Text = nomFromageRecu,
                Location = new Point(30, 25),
                Size = new Size(300, 55),
                BackColor = Color.FromArgb(232, 241, 211),
                ForeColor = Color.FromArgb(49, 83, 29),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnFromageForm2.FlatAppearance.BorderSize = 0;
            fromages.Controls.Add(btnFromageForm2);
        }

        private void InfoFromage()
        {
            Label infosF = new Label
            {
                Width = 600,
                Height = 110,
                Location = new Point(30, 105),
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(35, 42, 32),
                Text =
                    "Nom du fromage : " + nomFromage + "\n" +
                    "Poids indiqué : " + Poids + " kg\n" +
                    "Prix au kilogramme : " + prix_kg.ToString("C2")
            };

            fromages.Controls.Add(infosF);
            infosF.BringToFront();
        }

        private void BtnAjouterPanier_Click(object sender, EventArgs e)
        {
            BtnAjtPanier_Click();
        }

        private void BtnAjtPanier_Click()
        {
            if (!Session.EstConnecte)
            {
                MessageBox.Show(
                    "Vous devez être connecté pour ajouter des articles au panier.");
                return;
            }

            if (Global.idAcheteur <= 0)
            {
                MessageBox.Show("Identifiant acheteur invalide.");
                return;
            }

            if (quantite.Value <= 0)
            {
                MessageBox.Show("Veuillez saisir une quantité valide.");
                return;
            }

            if (!VerifierOuCreerCommande())
                return;

            // Enregistrement dans la base avant la mise à jour de la liste mémoire.
            if (!EnregistrerAchat(quantite.Value))
                return;

            SessionPanier.AjouterOuAugmenter(
                new FromagesPanierSauvegarde
                {
                    IdFromage = IdFromage,
                    nomDuFromage = nomFromage,
                    Poids = Poids,
                    prix_kg = prix_kg,
                    Quantite = quantite.Value
                });

            MessageBox.Show("Fromage ajouté au panier !");

            using (Panier paniers = new Panier(
                nomFromage,
                Global.idAcheteur,
                Global.idCommande))
            {
                paniers.ShowDialog();
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void fromages_Paint(object sender, PaintEventArgs e)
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

        private void fromages_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void logoSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void pageTitle_Click(object sender, EventArgs e)
        {

        }

        private void navPanier_Click(object sender, EventArgs e)
        {
            Panier page = new Panier("");
            this.Hide();
            page.Show();
        }

        private void navAccueil_Click(object sender, EventArgs e)
        {
           
        }
    }
}
