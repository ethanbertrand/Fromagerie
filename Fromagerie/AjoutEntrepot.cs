
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Fromagerie
{
    public partial class AjoutEntrepot : Form
    {
        public AjoutEntrepot()
        {
            InitializeComponent();
        }

        private void EnregistrerB_Click(object sender, EventArgs e)
        {
            string nom = NomTB.Text.Trim();
            string nbzone = NbZoneTB.Text.Trim();
            string adresse = adresseentrepot.Text.Trim();
            string ville = villeentrepot.Text.Trim();

            if (nom == "" || nbzone == "" || adresse == "" || ville == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            if (!int.TryParse(nbzone, out int nombreZone) || nombreZone <= 0)
            {
                MessageBox.Show("Veuillez saisir un nombre de zones valide.");
                return;
            }

            using (MySqlConnection conn =
                new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            int idVille;

                            string queryVille =
                                "SELECT id_ville FROM Ville WHERE Nom = @Ville";

                            using (MySqlCommand cmdVille =
                                new MySqlCommand(queryVille, conn, transaction))
                            {
                                cmdVille.Parameters.AddWithValue("@Ville", ville);

                                object resultat = cmdVille.ExecuteScalar();

                                if (resultat != null)
                                {
                                    idVille = Convert.ToInt32(resultat);
                                }
                                else
                                {
                                    string ajoutVille =
                                        "INSERT INTO Ville(Nom) VALUES (@Ville)";

                                    using (MySqlCommand cmdAjout =
                                        new MySqlCommand(ajoutVille, conn, transaction))
                                    {
                                        cmdAjout.Parameters.AddWithValue("@Ville", ville);
                                        cmdAjout.ExecuteNonQuery();

                                        idVille = Convert.ToInt32(cmdAjout.LastInsertedId);
                                    }
                                }
                            }

                            string queryEntrepot =
                                "INSERT INTO Entrepot(nom, nombre_zone, Adresse, id_ville) " +
                                "VALUES (@Nom, @NbZone, @Adresse, @IdVille)";

                            using (MySqlCommand cmd =
                                new MySqlCommand(queryEntrepot, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Nom", nom);
                                cmd.Parameters.AddWithValue("@NbZone", nombreZone);
                                cmd.Parameters.AddWithValue("@Adresse", adresse);
                                cmd.Parameters.AddWithValue("@IdVille", idVille);

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Entrepôt ajouté avec succès !");

                            NomTB.Clear();
                            NbZoneTB.Clear();
                            adresseentrepot.Clear();
                            villeentrepot.Clear();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        private void AjoutEntrepot_Load(object sender, EventArgs e)
        {
            AdapterInterface();
        }

       

        private void villeentrepot_TextChanged(object sender, EventArgs e) { }

        private void navInscription_Click_1(object sender, EventArgs e)
        {
            PageAdmin page = new PageAdmin();
            page.Show();
            Hide();
        }

        private void ajoutproducteur_Click(object sender, EventArgs e)
        {
            AjoutProducteur page = new AjoutProducteur();
            page.Show();
            Hide();
        }

        private void navAnimal_Click(object sender, EventArgs e)
        {
            AjoutAnimal page = new AjoutAnimal();
            page.Show();
            Hide();
        }

        private void navLogs_Click(object sender, EventArgs e)
        {
            logs page = new logs();
            page.Show();
            Hide();
        }

        private void pageentreepots_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            FinaliserCommandes page = new FinaliserCommandes();
            page.Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            Hide();
        }

        private void navCommandes_Click(object sender, EventArgs e)
        {
            VueCommande page = new VueCommande();
            page.Show();
            Hide();
        }

        private void navLivraison_Click(object sender, EventArgs e)
        {
            Livraison_commande page = new Livraison_commande();
            page.Show();
            Hide();
        }

        private void navLivrees_Click(object sender, EventArgs e)
        {
            commandeslivrees page = new commandeslivrees();
            page.Show();
            Hide();
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e) { }
        private void imagefond_Paint(object sender, PaintEventArgs e) { }
        private void imagefond_Paint_1(object sender, PaintEventArgs e) { }

        private void navLivrees_Click_1(object sender, EventArgs e)
        {
            commandeslivrees page = new commandeslivrees();
            page.Show();
            Hide();
        }

        private void navLivraison_Click_1(object sender, EventArgs e)
        {
            Livraison_commande page = new Livraison_commande();
            page.Show();
            Hide();
        }

        private void navCommandes_Click_1(object sender, EventArgs e)
        {
            VueCommande page = new VueCommande();
            page.Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FinaliserCommandes page = new FinaliserCommandes();
            page.Show();
            Hide();
        }

        private void actifAnimalBtn_Click(object sender, EventArgs e) { }

        private void ajoutproducteur_Click_1(object sender, EventArgs e)
        {
            AjoutProducteur page = new AjoutProducteur();
            page.Show();
            Hide();
        }

        private void navLogs_Click_1(object sender, EventArgs e)
        {
            logs page = new logs();
            page.Show();
            Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            AjoutAnimal page = new AjoutAnimal();
            page.Show();
            Hide();
        }

        private void navInscription_Click(object sender, EventArgs e)
        {
            PageAdmin page = new PageAdmin();
            page.Show();
            Hide();
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            AjoutFromage page = new AjoutFromage();
            page.Show();
            Hide();
        }

        private void labelLogo_Click(object sender, EventArgs e) { }
    }
}
