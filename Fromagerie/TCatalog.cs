
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Reflection.PortableExecutable;

namespace Fromagerie
{
    public partial class TCatalog : Form
    {
        public TCatalog()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            catalog.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ChargerTypesFromages();
        }

        private void ChargerTypesFromages()
        {
            DataTable dt = new DataTable();

            using (var connection = new MySqlConnection(Global.ConnectionString))
            using (var adapter = new MySqlDataAdapter("SELECT nom, Poids, prix_kg FROM Fromage ", connection))
            {
                adapter.Fill(dt);
            }

            catalog.SuspendLayout();
            catalog.Controls.Clear();

            foreach (DataRow row in dt.Rows)
            {
                var btn = new Button
                {
                    Text = $"{row["nom"]} - {row["Poids"]} kg \n {row["prix_kg"]} €/kg",
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Padding = new Padding(10, 5, 10, 5),
                    Margin = new Padding(5),
                    Tag = row["nom"]
                };

                btn.Click += BoutonFromage_Click;
                catalog.Controls.Add(btn);
            }

            catalog.ResumeLayout();
        }

        private void BoutonFromage_Click(object sender, EventArgs e)
        {
            Button btnFromage = (Button)sender;
            string nomFromage = btnFromage.Tag.ToString();

            PAgeFromage pageDetails = new PAgeFromage(nomFromage);
            pageDetails.ShowDialog();
        }

        private void BtnPanier_Click(object sender, EventArgs e)
        {
            this.Hide();

            Panier pagePanier = new Panier(
                "",
                Global.idAcheteur,
                Global.idCommande
            );

            pagePanier.Show();
            
        }

        private void TCatalog_Load(object sender, EventArgs e)
        {
        }

        private void catalog_Paint(object sender, PaintEventArgs e)
        {
        }

        private void catalog_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void navCatalogue_Click(object sender, EventArgs e)
        {
        }

        private void navAccueil_Click(object sender, EventArgs e)
        {
            catalogue page = new catalogue();
            page.Show();
            this.Hide();
        }

        private void catalog_Paint_2(object sender, PaintEventArgs e)
        {
        }

        private void catalogCard_Paint(object sender, PaintEventArgs e)
        {
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
