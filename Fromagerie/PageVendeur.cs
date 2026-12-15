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
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            mainPanel_Resize(mainPanel, EventArgs.Empty);
        }
        private void mainPanel_Resize(object sender, EventArgs e)
        {
            int largeur = mainPanel.ClientSize.Width;
            int hauteur = mainPanel.ClientSize.Height;

            // LOGO : agrandi et descendu
            int logoWidth = 400;
            int logoHeight = 245;

            brandLogo.Size = new Size(logoWidth, logoHeight);
            brandLogo.SizeMode = PictureBoxSizeMode.Zoom;
            brandLogo.Location = new Point(
                (largeur - logoWidth) / 2,
                155
            );

            // DISPOSITION
            int marge = 35;
            int espace = 25;

            // Décalage vers le bas du tableau et de la box
            int contenuY = brandLogo.Bottom + 35;

            // TABLEAU
            int tableauHeight = Math.Min(380, hauteur - contenuY - 100);
            tableauHeight = Math.Max(220, tableauHeight);

            int contenuWidth = largeur - (marge * 2);

            // BOX COMMANDES : légèrement agrandie
            int cardWidth = 380;
            int cardHeight = 260;

            cardCommande.Size = new Size(cardWidth, cardHeight);

            int tableauX = marge + cardWidth + espace;
            int tableauWidth = largeur - tableauX - marge;

            dataGridView1.Location = new Point(tableauX, contenuY);
            dataGridView1.Size = new Size(tableauWidth, tableauHeight);

            // BOX centrée verticalement par rapport au tableau
            cardCommande.Location = new Point(
                marge,
                dataGridView1.Top + (dataGridView1.Height - cardHeight) / 2
            );

            // CONTENU DE LA BOX
            commandeTitle.Location = new Point(24, 25);
            commandeTitle.Size = new Size(cardWidth - 48, 40);

            commandeDesc.Location = new Point(24, 85);
            commandeDesc.Size = new Size(cardWidth - 48, 70);

            AjoutCommande.Location = new Point(
                24,
                cardHeight - AjoutCommande.Height - 25
            );

            // STYLE DU TABLEAU
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(230, 230, 230);

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersHeight = 48;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dataGridView1.RowTemplate.Height = 42;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToResizeRows = false;

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 238, 230);

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(40, 60, 45);

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 249, 246);

            // EN-TÊTE
            headerCard.Width = largeur - 82;

            roleBadgeLabel.Location = new Point(
                headerCard.Width - roleBadgeLabel.Width - 26,
                24
            );

            // DÉCONNEXION
            button1.Location = new Point(
                41,
                hauteur - button1.Height - 15
            );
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
