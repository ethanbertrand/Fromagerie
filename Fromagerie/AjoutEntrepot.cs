using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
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

                            
                            string queryVille = "SELECT id_ville FROM Ville WHERE Nom = @Ville";

                            using (MySqlCommand cmdVille = new MySqlCommand(queryVille, conn, transaction))
                            {
                                cmdVille.Parameters.AddWithValue("@Ville", ville);

                                object resultat = cmdVille.ExecuteScalar();

                                if (resultat != null)
                                {
                                    
                                    idVille = Convert.ToInt32(resultat);
                                }
                                else
                                {
                                    string ajoutVille = "INSERT INTO Ville(Nom) VALUES (@Ville)";

                                    using (MySqlCommand cmdAjout = new MySqlCommand(ajoutVille, conn, transaction))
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

                            using (MySqlCommand cmd = new MySqlCommand(queryEntrepot, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Nom", nom);
                                cmd.Parameters.AddWithValue("@NbZone", nombreZone);
                                cmd.Parameters.AddWithValue("@Adresse", adresse);
                                cmd.Parameters.AddWithValue("@IdVille", idVille);

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Entrepôt ajouté avec succès !");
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

        }
    }
}
