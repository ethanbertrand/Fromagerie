
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Fromagerie
{
    public partial class AjoutProducteur : Form
    {
        public AjoutProducteur()
        {
            InitializeComponent();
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
    }
}
