using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fromagerie
{
    public partial class PageLivreur : Form
    {
        public PageLivreur()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VueCommande page = new VueCommande();
            page.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Livraison_commande page = new Livraison_commande();
            page.Show();
            this.Hide();
        }

        private void deconnexion_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Close();
        }

        private void PageLivreur_Load(object sender, EventArgs e)
        {

        }

        private void infoText_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 page = new Form1();
            page.Show();
            this.Hide();
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
        private void mainPanel_Resize(object sender, EventArgs e)
        {
            int largeur = mainPanel.ClientSize.Width;
            int hauteur = mainPanel.ClientSize.Height;

            // Dimensions du logo
            int logoWidth = 300;
            int logoHeight = 250;

            brandLogo.Size = new Size(logoWidth, logoHeight);
            brandLogo.SizeMode = PictureBoxSizeMode.Zoom;

            // Espacement entre les deux cartes
            int espace = 35;

            // Marges latérales
            int marge = 40;

            // Calcul de la largeur des cartes
            int cardWidth = (largeur - (marge * 2) - espace) / 2;

            // Limiter la largeur maximale
            cardWidth = Math.Min(cardWidth, 650);

            cardPreparees.Size = new Size(cardWidth, 250);
            cardLivraison.Size = new Size(cardWidth, 250);

            // Centrer le logo au-dessus des cartes
            brandLogo.Location = new Point(
                (largeur - logoWidth) / 2,
                175
            );

            // Centrer les deux cartes côte à côte
            int totalWidth = (cardWidth * 2) + espace;
            int debutX = (largeur - totalWidth) / 2;

            int cartesY = brandLogo.Bottom + 20;

            cardPreparees.Location = new Point(
                debutX,
                cartesY
            );

            cardLivraison.Location = new Point(
                debutX + cardWidth + espace,
                cartesY
            );

            // Adapter les boutons à la largeur des cartes
            button1.Location = new Point(24, 175);
            button2.Location = new Point(24, 175);

            // En-tête
            headerCard.Width = largeur - 44;

            roleBadgeLabel.Location = new Point(
                headerCard.Width - roleBadgeLabel.Width - 26,
                24
            );

            // Déconnexion
            button3.Location = new Point(
                38,
                hauteur - button3.Height - 30
            );
        }
    }
}
