
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Fromagerie
{
    public partial class PageAdmin : Form
    {
        public PageAdmin()
        {
            InitializeComponent();
            RemplirVendeur();
            ChargerUtilisateurs();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void inscrire_Click(object sender, EventArgs e)
        {
            string nom = Inscriptionvendeur.Text.Trim();
            string motDePasse = UnInscripMDPUser.Text;

            if (string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(motDePasse) ||
                RoleCB.SelectedValue == null)
            {
                MessageBox.Show("Veuillez remplir tous les champs !");
                return;
            }
            // Vérification du format de l'adresse e-mail
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                nom,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Veuillez entrer une adresse e-mail valide !");
                return;
            }

            // Vérification du mot de passe
            if (motDePasse.Length < 8)
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 8 caractères !");
                return;
            }

            if (!motDePasse.Any(char.IsUpper))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins une majuscule !");
                return;
            }

            if (!motDePasse.Any(char.IsLower))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins une minuscule !");
                return;
            }

            if (!motDePasse.Any(char.IsDigit))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins un chiffre !");
                return;
            }

            if (!motDePasse.Any(c => !char.IsLetterOrDigit(c)))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins un caractère spécial (!, @, #, etc.) !");
                return;
            }


            string mdp = BCrypt.Net.BCrypt.HashPassword(
                motDePasse, workFactor: 12);

            int role = Convert.ToInt32(RoleCB.SelectedValue);

            using (MySqlConnection conn =
                   new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    using (MySqlCommand cmd =
                           new MySqlCommand("AjouterUtilisateur", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@p_nom", nom);
                        cmd.Parameters.AddWithValue("@p_mdp", mdp);
                        cmd.Parameters.AddWithValue("@p_role", role);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show(
                            nom + " a été ajouté avec succès !");

                        Inscriptionvendeur.Clear();
                        UnInscripMDPUser.Clear();

                        ChargerUtilisateurs();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        private void RemplirVendeur()
        {
            using (MySqlConnection conn =
                   new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT id, libelle FROM Role";

                    using (MySqlCommand cmd =
                           new MySqlCommand(query, conn))
                    using (MySqlDataAdapter adapter =
                           new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        RoleCB.DataSource = dt;
                        RoleCB.DisplayMember = "libelle";
                        RoleCB.ValueMember = "id";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erreur lors du chargement des rôles : " + ex.Message);
                }
            }
        }

        // Charger les utilisateurs actifs dans comboBox1
        private void ChargerUtilisateurs()
        {
            using (MySqlConnection conn =
                   new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query =
                        "SELECT nom FROM Utilisateur WHERE estActif = TRUE ORDER BY nom ASC;";

                    using (MySqlCommand cmd =
                           new MySqlCommand(query, conn))
                    using (MySqlDataAdapter adapter =
                           new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        comboBox1.DataSource = dt;
                        comboBox1.DisplayMember = "nom";
                        comboBox1.ValueMember = "nom";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erreur lors du chargement des utilisateurs : " + ex.Message);
                }
            }
        }

        // Désactiver l'utilisateur sélectionné
        private void DesactiverUtilisateur()
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur.");
                return;
            }

            string nom = comboBox1.SelectedValue.ToString();

            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment désactiver " + nom + " ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using (MySqlConnection conn =
                   new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query =
                        "UPDATE Utilisateur SET estActif = FALSE WHERE nom = @nom";

                    using (MySqlCommand cmd =
                           new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nom", nom);

                        int lignesModifiees = cmd.ExecuteNonQuery();

                        if (lignesModifiees > 0)
                        {
                            MessageBox.Show(
                                nom + " a été désactivé avec succès !");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Aucun utilisateur n'a été désactivé.");
                        }
                    }

                    ChargerUtilisateurs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        private void PageAdmin_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            UnInscripMDPUser.PasswordChar = '•';
        }

        private void RoleCB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void formTitle_Click(object sender, EventArgs e)
        {

        }

        private void pagevendeur_Click_1(object sender, EventArgs e)
        {
            PageVendeur page = new PageVendeur();
            page.Show();
            this.Close();
        }

        private void unajoutanimal_Click(object sender, EventArgs e)
        {
            AjoutAnimal page = new AjoutAnimal();
            page.Show();
            this.Close();
        }

        private void afficherlogs_Click_1(object sender, EventArgs e)
        {
            logs page = new logs();
            page.Show();
            this.Close();
        }

        private void livraison__Click_1(object sender, EventArgs e)
        {
            Livraison_commande page = new Livraison_commande();
            page.Show();
            this.Close();
        }

        private void livrees_Click_1(object sender, EventArgs e)
        {
            commandeslivrees page = new commandeslivrees();
            page.Show();
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Hide();
        }

        private void commandesLabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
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

        private void mainPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            AjoutFromage page = new AjoutFromage();
            page.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AjoutProducteur page = new AjoutProducteur();
            page.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AjoutEntrepot page = new AjoutEntrepot();
            page.Show();
            this.Hide();
        }

        private void pagevendeur_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Hide();
        }

        private void Inscription_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            DesactiverUtilisateur();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
