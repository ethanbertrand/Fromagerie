using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static Fromagerie.FromagesPanierSauvegarde;
using static Fromagerie.FromagesPanierSauvegarde.SessionPanier;

namespace Fromagerie
{
    public partial class PAgeFromage : Form
    //Afficher les info du fromage sélectionné dans le catalogue
    {
        NumericUpDown quantite = new NumericUpDown();
        private List<FromagesPanierSauvegarde> panierEnCours = new List<FromagesPanierSauvegarde>();
        //private int idFromage;
        private string nomFromage;
        private decimal prix_kg;
        private object numericUpDownQuantite;

        public int IdFromage { get; private set; }
        public decimal Poids { get; private set; }


        public PAgeFromage(string nomFromageRecu)
        {
            InitializeComponent();
            fromages.Dock = DockStyle.Top;
            fromages.AutoSize = true;
            fromages.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bool fromageTrouve = ChargerFromageDepuisBDD(nomFromageRecu);

            if (fromageTrouve)
            {
                ChargerFromages(nomFromage);
                InfoFromage(nomFromageRecu);
                BtnAjtAuPanier();
            }
            /*
            ChargerFromages(nomFromageRecu);
            InfoFromage(nomFromageRecu);
            BtnAjtAuPanier(nomFromageRecu);
            ChargerFromageDepuisBDD(nomFromageRecu);*/
            //BtnAjtPanier_Click(nomFromageRecu);

        }


        //à tester

        private bool ChargerFromageDepuisBDD(string nomFromageRecu)
        {
            DataTable dt = new DataTable();

            string requete =
                "SELECT id, nom, poids, prix_kg " +
                "FROM Fromage WHERE nom = @nom LIMIT 1";

            try
            {
                using (var connection = new MySqlConnection(Global.ConnectionString))
                using (var commande = new MySqlCommand(requete, connection))
                {
                    commande.Parameters.AddWithValue("@nom", nomFromageRecu);

                    using (var adapter = new MySqlDataAdapter(commande))
                    {
                        adapter.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    DataRow ligne = dt.Rows[0];

                    IdFromage = Convert.ToInt32(ligne["id"]);
                    nomFromage = ligne["nom"].ToString();
                    Poids = Convert.ToDecimal(ligne["poids"]);
                    prix_kg = Convert.ToDecimal(ligne["prix_kg"]);

                    return true;
                }
                else
                {
                    MessageBox.Show("Fromage introuvable !");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
                return false;
            }
        }





        private void ChargerFromages(string nomFromageRecu)
        {
            Button btnFromageForm2 = new Button();
            btnFromageForm2.Text = nomFromageRecu;
            /*btnFromageForm2.Size = new Size(200, 60);*/
            fromages.Controls.Add(btnFromageForm2);

        }

        private void InfoFromage(string nomFromageRecu)
        {
            Label InfosF = new Label();
            InfosF.Width = 300;
            InfosF.Height = 200;
            InfosF.Location = new Point(780, 223);
            //NumericUpDown quantite = new NumericUpDown();

            quantite.Minimum = 1;
            quantite.Value = 1;
            quantite.Size = new Size(100, 20);
            quantite.Location = new Point(780, 340);
            /*InfosF.Text = "Nom du fromage : " + nomFromageRecu + "\n" +
                          "Type de lait : " + "\n" +
                          "Pays d'origine : " + "\n" +
                          "Région : " + "\n" +
                          "Quantité : " + "\n"+
                          "prix/kg : ";*/
            InfosF.Text =
                    "ID : " + IdFromage + "\n" +
                    "Nom du fromage : " + nomFromage + "\n" +
                    "Poids : " + Poids + " kg\n" +
                    "Prix/kg : " + prix_kg.ToString("C2");


            fromages.Controls.Add(InfosF);
            fromages.Controls.Add(quantite);
            

        }

        private void BtnAjtAuPanier()
        {
            Button btnPanier = new Button();
            btnPanier.Text = "Ajouter au panier";
            btnPanier.Size = new Size(150, 30);
            btnPanier.Location = new Point(850, 300);
            btnPanier.Click += (s, e) => BtnAjtPanier_Click();
            fromages.Controls.Add(btnPanier);
        }

        private void BtnAjtPanier_Click()
        {
            

            SessionPanier.AjouterOuAugmenter(new FromagesPanierSauvegarde
            {
                IdFromage = IdFromage,
                nomDuFromage = nomFromage,
                Poids = Poids,
                prix_kg = prix_kg,
                Quantite = (int)quantite.Value
            });

            Panier Paniers = new Panier(nomFromage);
            Paniers.ShowDialog();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

       
    }
}
