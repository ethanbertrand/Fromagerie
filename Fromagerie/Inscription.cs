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
    public partial class Inscription : Form
    {
        public Inscription()
        {
            InitializeComponent();
        }




        private void TestMDP_Click(object sender, EventArgs e)
        {
            string nom = EmailTB.Text.Trim();
            string motDePasse = mdp.Text;

            // Vérification des champs
            if (string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(motDePasse))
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

            // Hashage du mot de passe
            string mdpHash = BCrypt.Net.BCrypt.HashPassword(
                motDePasse, workFactor: 12);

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
                        cmd.Parameters.AddWithValue("@p_mdp", mdpHash);
                        cmd.Parameters.AddWithValue("@p_role", 1);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Inscription réussie !");

                        EmailTB.Clear();
                        mdp.Clear();
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.SqlState == "45000" || ex.Number == 1062)
                    {
                        MessageBox.Show(
                            "Erreur : Ce nom d'utilisateur existe déjà !");
                    }
                    else
                    {
                        MessageBox.Show("Erreur MySQL : " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }




        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            mdpinscription.PasswordChar = '•';
        }

        private void welcomeTitle_Click(object sender, EventArgs e)
        {

        }

        private void EmailTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void LienConnexion_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (Form1 connexion = new Form1())
            {
                connexion.ShowDialog();
            }

            this.Close();
        }

        private void Inscription_Load(object sender, EventArgs e)
        {

        }
    }
}
