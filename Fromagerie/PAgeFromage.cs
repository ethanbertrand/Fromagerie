using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static Fromagerie.FromagesPanierSauvegarde;
using static Fromagerie.FromagesPanierSauvegarde.SessionPanier;
using System.Reflection.PortableExecutable;


namespace Fromagerie
{
    public partial class PAgeFromage : Form
    //Afficher les info du fromage sélectionné dans le catalogue
    {

        private List<FromagesPanierSauvegarde> panierEnCours = new List<FromagesPanierSauvegarde>();
        private string nomFromage;
        private decimal prix_kg;

        public int IdFromage { get; private set; }
        public decimal Poids { get; private set; }

        public PAgeFromage(string nomFromageRecu)
        {
            InitializeComponent();

            if (ChargerFromageDepuisBDD(nomFromageRecu))
            {
                ChargerFromages(nomFromage);
                InfoFromage();

            }
        }

        private bool ChargerFromageDepuisBDD(string nomFromageRecu)
        {
            DataTable dt = new DataTable();
            string requete = "SELECT id, nom, poids, prix_kg FROM Fromage WHERE nom = @nom LIMIT 1";

            try
            {
                using (var connection = new MySqlConnection(Global.ConnectionString))
                using (var commande = new MySqlCommand(requete, connection))
                {
                    commande.Parameters.AddWithValue("@nom", nomFromageRecu);
                    using (var adapter = new MySqlDataAdapter(commande))
                        adapter.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Fromage introuvable !");
                    return false;
                }

                DataRow ligne = dt.Rows[0];
                IdFromage = Convert.ToInt32(ligne["id"]);
                nomFromage = Convert.ToString(ligne["nom"]);
                Poids = Convert.ToDecimal(ligne["poids"]);
                prix_kg = Convert.ToDecimal(ligne["prix_kg"]);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
                return false;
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

        // L'événement du bouton est relié dans le Designer.
        private void BtnAjouterPanier_Click(object sender, EventArgs e)
        {
            BtnAjtPanier_Click();
        }


        private void BtnAjtPanier_Click()
        {
            if (Session.EstConnecte)
            {
                SessionPanier.AjouterOuAugmenter(new FromagesPanierSauvegarde
                {
                    IdFromage = IdFromage,
                    nomDuFromage = nomFromage,
                    Poids = Poids,
                    prix_kg = prix_kg,
                    Quantite = quantite.Value
                });

                if (Global.idAcheteur <= 0 || Global.idCommande <= 0)
                {
                    MessageBox.Show(
                        "Identifiants manquants !\n" +
                        "Acheteur : " + Global.idAcheteur + "\n" +
                        "Commande : " + Global.idCommande
                    );
                    return;
                }

                using (Panier paniers = new Panier(
                    nomFromage,
                    Global.idAcheteur,
                    Global.idCommande))
                {
                    paniers.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vous devez être connecté pour ajouter des articles au panier.");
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
    }
}
