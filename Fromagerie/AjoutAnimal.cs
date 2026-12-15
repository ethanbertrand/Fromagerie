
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
    public partial class AjoutAnimal : Form
    {
        public AjoutAnimal()
        {
            InitializeComponent();

            this.Shown += (s, e) => CentrerElements();
            mainPanel.Resize += (s, e) => CentrerElements();
        }




        private void CentrerElements()
        {
            if (mainPanel == null || animalCard == null)
                return;

            // Décalage proportionnel vers la gauche
            int decalageGauche =
                (int)(mainPanel.ClientSize.Width * 0.11);

            // Centrer la carte avec un léger décalage
            animalCard.Left =
                (mainPanel.ClientSize.Width - animalCard.Width) / 2
                - decalageGauche;

            animalCard.Top =
                (mainPanel.ClientSize.Height - animalCard.Height) / 2;

            // Centrer le logo
            label2.Left =
                (mainPanel.ClientSize.Width - label2.Width) / 2
                - decalageGauche;

            // Centrer le titre
            label1.Left =
                (mainPanel.ClientSize.Width - label1.Width) / 2
                - decalageGauche;
        }


        private void animal_TextChanged(object sender, EventArgs e)
        {
        }



        private void button1_Click(object sender, EventArgs e)
        {
            string libelle = animal.Text.Trim();

            if (string.IsNullOrEmpty(libelle))
            {
                MessageBox.Show("Veuillez saisir un libellé d'animal.");
                return;
            }

            using (MySqlConnection conn =
                new MySqlConnection(Global.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query =
                        "INSERT INTO Animal(libelle) VALUES (@Libelle)";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Libelle", libelle);

                        int lignesAffectees = cmd.ExecuteNonQuery();

                        if (lignesAffectees > 0)
                        {
                            MessageBox.Show(
                                "Enregistrement ajouté avec succès !");

                            animal.Clear();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }



        private void retouradmin_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Hide();
        }

        private void AjoutAnimal_Load(object sender, EventArgs e)
        {
            CentrerElements();
        }



        private void actifAnimalBtn_Click(object sender, EventArgs e)
        {
        }

        private void navInscription_Click(object sender, EventArgs e)
        {
            PageAdmin page = new PageAdmin();
            page.Show();
            this.Hide();
        }

        private void navVendeur_Click(object sender, EventArgs e)
        {
            PageVendeur page = new PageVendeur();
            page.Show();
            this.Hide();
        }

        private void navLogs_Click(object sender, EventArgs e)
        {
            logs page = new logs();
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

        private void navLivrees_Click(object sender, EventArgs e)
        {
            commandeslivrees page = new commandeslivrees();
            page.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FinaliserCommandes page = new FinaliserCommandes();
            page.Show();
            this.Hide();
        }

        private void ajoutproducteur_Click(object sender, EventArgs e)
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


        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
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
            Form1 page = new Form1();
            page.Show();
            this.Hide();
        }
    }
}
