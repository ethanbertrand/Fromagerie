
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Fromagerie
{
    public partial class AjoutProducteur : Form
    {
        public AjoutProducteur()
        {
            InitializeComponent();
        }
        private void imagedefond_Resize(object sender, EventArgs e)
        {
            // Centrer le formulaire
            CentrerFormulaire();

            // Centrer le logo horizontalement
            logo.Left = (imagedefond.ClientSize.Width - logo.Width) / 2;

            // Garder le badge administrateur à droite
            roleBadgeLabel.Left =
                imagedefond.ClientSize.Width - roleBadgeLabel.Width - 40;
        }
        private void EnregistrezB_Click(object sender, EventArgs e)
        {
            string nom = NomTB.Text.Trim();
            string telephone = TelephoneTB.Text.Trim();
            string adresse = AdresseTB.Text.Trim();
            string villeSaisie = ville.Text.Trim();

            if (nom == "" || telephone == "" || adresse == "" || villeSaisie == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            int idVille;

                            // Vérifier si la ville existe
                            string queryVille =
                                "SELECT id_ville FROM Ville WHERE Nom = @Ville";

                            using (MySqlCommand cmdVille = new MySqlCommand(queryVille, conn, transaction))
                            {
                                cmdVille.Parameters.AddWithValue("@Ville", villeSaisie);

                                object resultat = cmdVille.ExecuteScalar();

                                if (resultat != null)
                                {
                                    idVille = Convert.ToInt32(resultat);
                                }
                                else
                                {
                                    // Ajouter la ville si elle n'existe pas
                                    string ajoutVille =
                                        "INSERT INTO Ville(Nom) VALUES (@Ville)";

                                    using (MySqlCommand cmdAjout = new MySqlCommand(ajoutVille, conn, transaction))
                                    {
                                        cmdAjout.Parameters.AddWithValue("@Ville", villeSaisie);
                                        cmdAjout.ExecuteNonQuery();

                                        idVille = Convert.ToInt32(cmdAjout.LastInsertedId);
                                    }
                                }
                            }

                            // Ajouter le producteur
                            string query =
                                "INSERT INTO Producteur(Nom, Telephone, Adresse, id_ville) " +
                                "VALUES (@Nom, @Telephone, @Adresse, @IdVille)";

                            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Nom", nom);
                                cmd.Parameters.AddWithValue("@Telephone", telephone);
                                cmd.Parameters.AddWithValue("@Adresse", adresse);
                                cmd.Parameters.AddWithValue("@IdVille", idVille);

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Producteur ajouté avec succès !");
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

        private void AjoutProducteur_Load(object sender, EventArgs e)
        {

        }



        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void imagefond_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            PageAdmin page = new PageAdmin();
            page.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AjoutAnimal page = new AjoutAnimal();
            page.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            logs page = new logs();
            page.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AjoutEntrepot page = new AjoutEntrepot();
            page.Show();
            this.Hide();
        }

        private void actifAnimalBtn_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            FinaliserCommandes page = new FinaliserCommandes();
            page.Show();
            this.Hide();
        }

        private void navCommandes_Click(object sender, EventArgs e)
        {
            VueCommande page = new VueCommande();
            page.Show();
            this.Hide();
        }

        private void navLivraison_Click(object sender, EventArgs e)
        {
            Livraison_commande page = new Livraison_commande();
            page.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            commandeslivrees page = new commandeslivrees();
            page.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            AjoutFromage page = new AjoutFromage();
            page.Show();
            this.Hide();
        }
    }
}
