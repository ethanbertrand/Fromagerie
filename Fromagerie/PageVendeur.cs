using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Fromagerie
{
    public partial class PageVendeur : Form
    {
        public PageVendeur()
        {
            InitializeComponent();
            Chargerfromages();
        }

        private void Chargerfromages()
        {
            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(Global.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT id, nom, Poids, prix_kg
                FROM Fromage";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            dataGridView1.Rows.Clear();
                            dataGridView1.Columns.Clear();

                            dataGridView1.Columns.Add("id", "Numéro Fromage");
                            dataGridView1.Columns.Add("nom", "Fromage");
                            dataGridView1.Columns.Add("Poids", "Poids restant");
                            dataGridView1.Columns.Add("prix_kg", "Prix/kg");

                            dataGridView1.AutoSizeColumnsMode =
                                DataGridViewAutoSizeColumnsMode.Fill;

                            dataGridView1.ReadOnly = true;
                            dataGridView1.AllowUserToAddRows = false;

                            while (reader.Read())
                            {
                                dataGridView1.Rows.Add(
                                    reader["id"].ToString(),
                                    reader["nom"].ToString(),
                                    reader["Poids"].ToString(),
                                    reader["prix_kg"].ToString() + " €"
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }
        private void PageVendeur_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Close();
        }

        private void AjoutCommande_Click(object sender, EventArgs e)
        {
            FinaliserCommandes page = new FinaliserCommandes();
            page.Show();
            this.Close();
        }



        private void pageadmin_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        
    }
}
