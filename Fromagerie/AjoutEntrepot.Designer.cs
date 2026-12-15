

using System;
using System.Drawing;
using System.Windows.Forms;

namespace Fromagerie
{
    partial class AjoutEntrepot
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private Label label1;
        private Label label2;
        private TextBox NomTB;
        private TextBox NbZoneTB;
        private Button EnregistrerB;
        private TextBox adresseentrepot;
        private TextBox villeentrepot;
        private Label label3;
        private Label label4;

        private Panel sidebar;
        private Panel yellowLine;
        private Panel imagefond;
        private Panel entrepotCard;
        private Panel separator;

        private Label logo;
        private Label logoTitle;
        private Label logoSubtitle;
        private Label comptesLabel;
        private Label gestionLabel;
        private Label commandesLabel;
        private Label adminLabel;
        private Label cardTitle;
        private Label cardSubtitle;
        private Label labelLogo;

        private Button button1;
        private Button button10;
        private Button navInscription;
        private Button actifAnimalBtn;
        private Button navLogs;
        private Button button2;
        private Button ajoutproducteur;
        private Button button3;
        private Button navCommandes;
        private Button navLivraison;
        private Button navLivrees;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            sidebar = new Panel();
            button10 = new Button();
            navLivrees = new Button();
            navLivraison = new Button();
            navCommandes = new Button();
            button3 = new Button();
            button2 = new Button();
            ajoutproducteur = new Button();
            navLogs = new Button();
            actifAnimalBtn = new Button();
            navInscription = new Button();
            button1 = new Button();
            logo = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            comptesLabel = new Label();
            gestionLabel = new Label();
            commandesLabel = new Label();
            yellowLine = new Panel();
            imagefond = new Panel();
            labelLogo = new Label();
            adminLabel = new Label();
            entrepotCard = new Panel();
            cardTitle = new Label();
            cardSubtitle = new Label();
            label1 = new Label();
            NomTB = new TextBox();
            label2 = new Label();
            NbZoneTB = new TextBox();
            label3 = new Label();
            adresseentrepot = new TextBox();
            label4 = new Label();
            villeentrepot = new TextBox();
            EnregistrerB = new Button();
            sidebar.SuspendLayout();
            imagefond.SuspendLayout();
            entrepotCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(button10);
            sidebar.Controls.Add(navLivrees);
            sidebar.Controls.Add(navLivraison);
            sidebar.Controls.Add(navCommandes);
            sidebar.Controls.Add(button3);
            sidebar.Controls.Add(button2);
            sidebar.Controls.Add(ajoutproducteur);
            sidebar.Controls.Add(navLogs);
            sidebar.Controls.Add(actifAnimalBtn);
            sidebar.Controls.Add(navInscription);
            sidebar.Controls.Add(button1);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(comptesLabel);
            sidebar.Controls.Add(gestionLabel);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(316, 1063);
            sidebar.TabIndex = 2;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(65, 103, 39);
            button10.Cursor = Cursors.Hand;
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI", 11.5F);
            button10.ForeColor = Color.White;
            button10.Location = new Point(20, 357);
            button10.Name = "button10";
            button10.Padding = new Padding(14, 0, 0, 0);
            button10.Size = new Size(276, 44);
            button10.TabIndex = 30;
            button10.Text = "🧀 Ajouter Fromage";
            button10.TextAlign = ContentAlignment.MiddleLeft;
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click_1;
            // 
            // navLivrees
            // 
            navLivrees.BackColor = Color.FromArgb(65, 103, 39);
            navLivrees.Cursor = Cursors.Hand;
            navLivrees.FlatAppearance.BorderSize = 0;
            navLivrees.FlatStyle = FlatStyle.Flat;
            navLivrees.Font = new Font("Segoe UI", 11.5F);
            navLivrees.ForeColor = Color.White;
            navLivrees.Location = new Point(20, 773);
            navLivrees.Name = "navLivrees";
            navLivrees.Padding = new Padding(14, 0, 0, 0);
            navLivrees.Size = new Size(276, 44);
            navLivrees.TabIndex = 26;
            navLivrees.Text = "✔  Commandes livrées";
            navLivrees.TextAlign = ContentAlignment.MiddleLeft;
            navLivrees.UseVisualStyleBackColor = false;
            navLivrees.Click += navLivrees_Click_1;
            // 
            // navLivraison
            // 
            navLivraison.BackColor = Color.FromArgb(65, 103, 39);
            navLivraison.Cursor = Cursors.Hand;
            navLivraison.FlatAppearance.BorderSize = 0;
            navLivraison.FlatStyle = FlatStyle.Flat;
            navLivraison.Font = new Font("Segoe UI", 11.5F);
            navLivraison.ForeColor = Color.White;
            navLivraison.Location = new Point(20, 721);
            navLivraison.Name = "navLivraison";
            navLivraison.Padding = new Padding(14, 0, 0, 0);
            navLivraison.Size = new Size(276, 44);
            navLivraison.TabIndex = 25;
            navLivraison.Text = "🚚  En cours de livraison";
            navLivraison.TextAlign = ContentAlignment.MiddleLeft;
            navLivraison.UseVisualStyleBackColor = false;
            navLivraison.Click += navLivraison_Click_1;
            // 
            // navCommandes
            // 
            navCommandes.BackColor = Color.FromArgb(65, 103, 39);
            navCommandes.Cursor = Cursors.Hand;
            navCommandes.FlatAppearance.BorderSize = 0;
            navCommandes.FlatStyle = FlatStyle.Flat;
            navCommandes.Font = new Font("Segoe UI", 11.5F);
            navCommandes.ForeColor = Color.White;
            navCommandes.Location = new Point(20, 671);
            navCommandes.Name = "navCommandes";
            navCommandes.Padding = new Padding(14, 0, 0, 0);
            navCommandes.Size = new Size(276, 44);
            navCommandes.TabIndex = 24;
            navCommandes.Text = "⚙️  Préparées";
            navCommandes.TextAlign = ContentAlignment.MiddleLeft;
            navCommandes.UseVisualStyleBackColor = false;
            navCommandes.Click += navCommandes_Click_1;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(65, 103, 39);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 11.5F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(20, 621);
            button3.Name = "button3";
            button3.Padding = new Padding(14, 0, 0, 0);
            button3.Size = new Size(276, 44);
            button3.TabIndex = 23;
            button3.Text = "⏳  Non préparé";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(65, 103, 39);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11.5F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(22, 257);
            button2.Name = "button2";
            button2.Padding = new Padding(14, 0, 0, 0);
            button2.Size = new Size(276, 44);
            button2.TabIndex = 22;
            button2.Text = "🐄  Ajouter Animal";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // ajoutproducteur
            // 
            ajoutproducteur.BackColor = Color.FromArgb(65, 103, 39);
            ajoutproducteur.Cursor = Cursors.Hand;
            ajoutproducteur.FlatAppearance.BorderSize = 0;
            ajoutproducteur.FlatStyle = FlatStyle.Flat;
            ajoutproducteur.Font = new Font("Segoe UI", 11.5F);
            ajoutproducteur.ForeColor = Color.White;
            ajoutproducteur.Location = new Point(20, 407);
            ajoutproducteur.Name = "ajoutproducteur";
            ajoutproducteur.Padding = new Padding(14, 0, 0, 0);
            ajoutproducteur.Size = new Size(276, 44);
            ajoutproducteur.TabIndex = 21;
            ajoutproducteur.Text = "℗ Ajouter Producteur";
            ajoutproducteur.TextAlign = ContentAlignment.MiddleLeft;
            ajoutproducteur.UseVisualStyleBackColor = false;
            ajoutproducteur.Click += ajoutproducteur_Click_1;
            // 
            // navLogs
            // 
            navLogs.BackColor = Color.FromArgb(65, 103, 39);
            navLogs.Cursor = Cursors.Hand;
            navLogs.FlatAppearance.BorderSize = 0;
            navLogs.FlatStyle = FlatStyle.Flat;
            navLogs.Font = new Font("Segoe UI", 11.5F);
            navLogs.ForeColor = Color.White;
            navLogs.Location = new Point(20, 307);
            navLogs.Name = "navLogs";
            navLogs.Padding = new Padding(14, 0, 0, 0);
            navLogs.Size = new Size(276, 44);
            navLogs.TabIndex = 19;
            navLogs.Text = "📄  Afficher les logs";
            navLogs.TextAlign = ContentAlignment.MiddleLeft;
            navLogs.UseVisualStyleBackColor = false;
            navLogs.Click += navLogs_Click_1;
            // 
            // actifAnimalBtn
            // 
            actifAnimalBtn.BackColor = Color.White;
            actifAnimalBtn.Cursor = Cursors.Hand;
            actifAnimalBtn.FlatAppearance.BorderSize = 0;
            actifAnimalBtn.FlatStyle = FlatStyle.Flat;
            actifAnimalBtn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            actifAnimalBtn.ForeColor = Color.FromArgb(49, 83, 29);
            actifAnimalBtn.Location = new Point(20, 469);
            actifAnimalBtn.Name = "actifAnimalBtn";
            actifAnimalBtn.Padding = new Padding(14, 0, 0, 0);
            actifAnimalBtn.Size = new Size(276, 46);
            actifAnimalBtn.TabIndex = 18;
            actifAnimalBtn.Text = "🏢 Ajout entrepot";
            actifAnimalBtn.TextAlign = ContentAlignment.MiddleLeft;
            actifAnimalBtn.UseVisualStyleBackColor = false;
            actifAnimalBtn.Click += actifAnimalBtn_Click;
            // 
            // navInscription
            // 
            navInscription.BackColor = Color.FromArgb(65, 103, 39);
            navInscription.Cursor = Cursors.Hand;
            navInscription.FlatAppearance.BorderSize = 0;
            navInscription.FlatStyle = FlatStyle.Flat;
            navInscription.Font = new Font("Segoe UI", 11.5F);
            navInscription.ForeColor = Color.White;
            navInscription.Location = new Point(20, 168);
            navInscription.Name = "navInscription";
            navInscription.Padding = new Padding(14, 0, 0, 0);
            navInscription.Size = new Size(276, 44);
            navInscription.TabIndex = 17;
            navInscription.Text = "👤+  Inscription utilisateur";
            navInscription.TextAlign = ContentAlignment.MiddleLeft;
            navInscription.UseVisualStyleBackColor = false;
            navInscription.Click += navInscription_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.BackColor = Color.FromArgb(65, 103, 39);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(22, 995);
            button1.Name = "button1";
            button1.Size = new Size(276, 46);
            button1.TabIndex = 0;
            button1.Text = "←   Déconnexion";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // logo
            // 
            logo.BackColor = Color.FromArgb(232, 241, 211);
            logo.Font = new Font("Segoe UI Emoji", 30F);
            logo.Location = new Point(22, 22);
            logo.Name = "logo";
            logo.Size = new Size(68, 68);
            logo.TabIndex = 10;
            logo.Text = "🧀";
            logo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logoTitle
            // 
            logoTitle.BackColor = Color.Transparent;
            logoTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            logoTitle.ForeColor = Color.White;
            logoTitle.Location = new Point(104, 9);
            logoTitle.Name = "logoTitle";
            logoTitle.Size = new Size(195, 61);
            logoTitle.TabIndex = 11;
            logoTitle.Text = "Eure-et-Loir\nFromage";
            // 
            // logoSubtitle
            // 
            logoSubtitle.BackColor = Color.Transparent;
            logoSubtitle.Font = new Font("Segoe UI", 9.5F);
            logoSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            logoSubtitle.Location = new Point(104, 72);
            logoSubtitle.Name = "logoSubtitle";
            logoSubtitle.Size = new Size(195, 22);
            logoSubtitle.TabIndex = 12;
            logoSubtitle.Text = "Espace administrateur";
            // 
            // separator
            // 
            separator.BackColor = Color.FromArgb(120, 151, 99);
            separator.Location = new Point(20, 112);
            separator.Name = "separator";
            separator.Size = new Size(276, 1);
            separator.TabIndex = 13;
            // 
            // comptesLabel
            // 
            comptesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            comptesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            comptesLabel.Location = new Point(22, 132);
            comptesLabel.Name = "comptesLabel";
            comptesLabel.Size = new Size(260, 20);
            comptesLabel.TabIndex = 14;
            comptesLabel.Text = "COMPTES";
            // 
            // gestionLabel
            // 
            gestionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gestionLabel.ForeColor = Color.FromArgb(182, 206, 162);
            gestionLabel.Location = new Point(20, 232);
            gestionLabel.Name = "gestionLabel";
            gestionLabel.Size = new Size(260, 20);
            gestionLabel.TabIndex = 15;
            gestionLabel.Text = "GESTION";
            // 
            // commandesLabel
            // 
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(22, 582);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(260, 20);
            commandesLabel.TabIndex = 16;
            commandesLabel.Text = "COMMANDES";
            // 
            // yellowLine
            // 
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Dock = DockStyle.Left;
            yellowLine.Location = new Point(316, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 1063);
            yellowLine.TabIndex = 1;
            // 
            // imagefond
            // 
            imagefond.BackColor = Color.FromArgb(250, 251, 249);
            imagefond.BackgroundImage = Properties.Resources.fromage;
            imagefond.BackgroundImageLayout = ImageLayout.Stretch;
            imagefond.Controls.Add(labelLogo);
            imagefond.Controls.Add(adminLabel);
            imagefond.Controls.Add(entrepotCard);
            imagefond.Dock = DockStyle.Fill;
            imagefond.Location = new Point(322, 0);
            imagefond.Name = "imagefond";
            imagefond.Size = new Size(1396, 1063);
            imagefond.TabIndex = 0;
            imagefond.Paint += imagefond_Paint_1;
            // 
            // labelLogo
            // 
            labelLogo.BackColor = Color.Transparent;
            labelLogo.BackgroundImageLayout = ImageLayout.Zoom;
            labelLogo.Font = new Font("Segoe UI Emoji", 30F);
            labelLogo.Image = Properties.Resources.brandlogo;
            labelLogo.Location = new Point(498, 43);
            labelLogo.Name = "labelLogo";
            labelLogo.Size = new Size(379, 358);
            labelLogo.TabIndex = 0;
            labelLogo.TextAlign = ContentAlignment.TopCenter;
            labelLogo.Click += labelLogo_Click;
            // 
            // adminLabel
            // 
            adminLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            adminLabel.BackColor = Color.White;
            adminLabel.BorderStyle = BorderStyle.FixedSingle;
            adminLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            adminLabel.ForeColor = Color.FromArgb(35, 42, 32);
            adminLabel.Location = new Point(3409, 32);
            adminLabel.Name = "adminLabel";
            adminLabel.Size = new Size(148, 38);
            adminLabel.TabIndex = 1;
            adminLabel.Text = "👤  Administrateur";
            adminLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // entrepotCard
            // 
            entrepotCard.Anchor = AnchorStyles.None;
            entrepotCard.BackColor = Color.White;
            entrepotCard.BorderStyle = BorderStyle.FixedSingle;
            entrepotCard.Controls.Add(cardTitle);
            entrepotCard.Controls.Add(cardSubtitle);
            entrepotCard.Controls.Add(label1);
            entrepotCard.Controls.Add(NomTB);
            entrepotCard.Controls.Add(label2);
            entrepotCard.Controls.Add(NbZoneTB);
            entrepotCard.Controls.Add(label3);
            entrepotCard.Controls.Add(adresseentrepot);
            entrepotCard.Controls.Add(label4);
            entrepotCard.Controls.Add(villeentrepot);
            entrepotCard.Controls.Add(EnregistrerB);
            entrepotCard.Location = new Point(257, 469);
            entrepotCard.Name = "entrepotCard";
            entrepotCard.Size = new Size(850, 500);
            entrepotCard.TabIndex = 2;
            // 
            // cardTitle
            // 
            cardTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(32, 25);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(400, 28);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "🏭  Nouvel entrepôt";
            // 
            // cardSubtitle
            // 
            cardSubtitle.Font = new Font("Segoe UI", 10F);
            cardSubtitle.ForeColor = Color.FromArgb(110, 120, 108);
            cardSubtitle.Location = new Point(32, 56);
            cardSubtitle.Name = "cardSubtitle";
            cardSubtitle.Size = new Size(600, 22);
            cardSubtitle.TabIndex = 1;
            cardSubtitle.Text = "Renseignez les informations du nouvel entrepôt.";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(49, 83, 29);
            label1.Location = new Point(32, 105);
            label1.Name = "label1";
            label1.Size = new Size(180, 25);
            label1.TabIndex = 2;
            label1.Text = "Nom de l'entrepôt";
            // 
            // NomTB
            // 
            NomTB.BackColor = Color.White;
            NomTB.BorderStyle = BorderStyle.FixedSingle;
            NomTB.Font = new Font("Segoe UI", 11F);
            NomTB.ForeColor = Color.FromArgb(35, 42, 32);
            NomTB.Location = new Point(32, 132);
            NomTB.Name = "NomTB";
            NomTB.PlaceholderText = "Ex : NexHub";
            NomTB.Size = new Size(350, 27);
            NomTB.TabIndex = 3;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(49, 83, 29);
            label2.Location = new Point(425, 105);
            label2.Name = "label2";
            label2.Size = new Size(250, 25);
            label2.TabIndex = 4;
            label2.Text = "Nombre de zones";
            // 
            // NbZoneTB
            // 
            NbZoneTB.BackColor = Color.White;
            NbZoneTB.BorderStyle = BorderStyle.FixedSingle;
            NbZoneTB.Font = new Font("Segoe UI", 11F);
            NbZoneTB.ForeColor = Color.FromArgb(35, 42, 32);
            NbZoneTB.Location = new Point(425, 132);
            NbZoneTB.Name = "NbZoneTB";
            NbZoneTB.PlaceholderText = "Ex. 10";
            NbZoneTB.Size = new Size(350, 27);
            NbZoneTB.TabIndex = 5;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(49, 83, 29);
            label3.Location = new Point(32, 195);
            label3.Name = "label3";
            label3.Size = new Size(180, 25);
            label3.TabIndex = 6;
            label3.Text = "Adresse";
            // 
            // adresseentrepot
            // 
            adresseentrepot.BackColor = Color.White;
            adresseentrepot.BorderStyle = BorderStyle.FixedSingle;
            adresseentrepot.Font = new Font("Segoe UI", 11F);
            adresseentrepot.ForeColor = Color.FromArgb(35, 42, 32);
            adresseentrepot.Location = new Point(32, 222);
            adresseentrepot.Name = "adresseentrepot";
            adresseentrepot.PlaceholderText = "Ex : rue de saint Chéron";
            adresseentrepot.Size = new Size(350, 27);
            adresseentrepot.TabIndex = 7;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(49, 83, 29);
            label4.Location = new Point(425, 195);
            label4.Name = "label4";
            label4.Size = new Size(180, 25);
            label4.TabIndex = 8;
            label4.Text = "Ville";
            // 
            // villeentrepot
            // 
            villeentrepot.BackColor = Color.White;
            villeentrepot.BorderStyle = BorderStyle.FixedSingle;
            villeentrepot.Font = new Font("Segoe UI", 11F);
            villeentrepot.ForeColor = Color.FromArgb(35, 42, 32);
            villeentrepot.Location = new Point(425, 222);
            villeentrepot.Name = "villeentrepot";
            villeentrepot.PlaceholderText = "Ex : Chartres";
            villeentrepot.Size = new Size(350, 27);
            villeentrepot.TabIndex = 9;
            // 
            // EnregistrerB
            // 
            EnregistrerB.BackColor = Color.FromArgb(92, 134, 48);
            EnregistrerB.Cursor = Cursors.Hand;
            EnregistrerB.FlatAppearance.BorderSize = 0;
            EnregistrerB.FlatStyle = FlatStyle.Flat;
            EnregistrerB.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            EnregistrerB.ForeColor = Color.White;
            EnregistrerB.Location = new Point(32, 310);
            EnregistrerB.Name = "EnregistrerB";
            EnregistrerB.Size = new Size(743, 52);
            EnregistrerB.TabIndex = 10;
            EnregistrerB.Text = "🏭   Enregistrer l'entrepôt";
            EnregistrerB.UseVisualStyleBackColor = false;
            EnregistrerB.Click += EnregistrerB_Click;
            // 
            // AjoutEntrepot
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1718, 1063);
            Controls.Add(imagefond);
            Controls.Add(yellowLine);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 600);
            Name = "AjoutEntrepot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ajout entrepôt";
            WindowState = FormWindowState.Maximized;
            Load += AjoutEntrepot_Load;
            Shown += AjoutEntrepot_Shown;
            Resize += AjoutEntrepot_Resize;
            sidebar.ResumeLayout(false);
            imagefond.ResumeLayout(false);
            entrepotCard.ResumeLayout(false);
            entrepotCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // ADAPTATION AUTOMATIQUE DE L'INTERFACE
        private void AdapterInterface()
        {
            if (imagefond == null || sidebar == null ||
                entrepotCard == null || labelLogo == null)
                return;

            int largeur = imagefond.ClientSize.Width;
            int hauteur = imagefond.ClientSize.Height;

            if (largeur <= 0 || hauteur <= 0)
                return;

            // BARRE LATERALE
            int largeurSidebar = Math.Max(
                210,
                Math.Min(316, (int)(ClientSize.Width * 0.19))
            );

            sidebar.Width = largeurSidebar;
            yellowLine.Width = 6;

            int largeurBouton = largeurSidebar - 40;

            Button[] boutons =
            {
                navInscription,
                button2,
                navLogs,
                button10,
                ajoutproducteur,
                actifAnimalBtn,
                button3,
                navCommandes,
                navLivraison,
                navLivrees
            };

            foreach (Button bouton in boutons)
            {
                bouton.Width = largeurBouton;
                bouton.Left = 20;
            }

            button1.Width = largeurBouton;
            button1.Left = 20;
            button1.Top = sidebar.ClientSize.Height - button1.Height - 20;

            logoTitle.Left = 104;
            logoSubtitle.Left = 104;
            separator.Width = largeurSidebar - 40;

            comptesLabel.Width = largeurSidebar - 40;
            gestionLabel.Width = largeurSidebar - 40;
            commandesLabel.Width = largeurSidebar - 40;

            // POSITIONS VERTICALES DE LA BARRE LATERALE
            float facteurHauteur = Math.Min(
                1f,
                (float)sidebar.ClientSize.Height / 1063f
            );

            navInscription.Top = (int)(168 * facteurHauteur);
            button2.Top = (int)(257 * facteurHauteur);
            navLogs.Top = (int)(307 * facteurHauteur);
            button10.Top = (int)(357 * facteurHauteur);
            ajoutproducteur.Top = (int)(407 * facteurHauteur);
            actifAnimalBtn.Top = (int)(469 * facteurHauteur);

            button3.Top = (int)(621 * facteurHauteur);
            navCommandes.Top = (int)(671 * facteurHauteur);
            navLivraison.Top = (int)(721 * facteurHauteur);
            navLivrees.Top = (int)(773 * facteurHauteur);

            // ZONE PRINCIPALE
            largeur = imagefond.ClientSize.Width;
            hauteur = imagefond.ClientSize.Height;

            if (largeur <= 0 || hauteur <= 0)
                return;

            // DIMENSIONS DE LA CARTE
            int carteLargeur = Math.Min(850, largeur - 40);
            carteLargeur = Math.Max(360, carteLargeur);

            bool deuxColonnes = carteLargeur >= 650;
            int carteHauteur = deuxColonnes ? 420 : 470;

            // LOGO
            int margeHaut = 20;
            int espaceLogoCarte = 45;
            int margeBas = 25;

            int logoMaxLargeur = Math.Min(
                450,
                (int)(largeur * 0.40)
            );

            int logoMaxHauteur = Math.Min(
                300,
                (int)(hauteur * 0.35)
            );

            int imageLargeur = Properties.Resources.brandlogo.Width;
            int imageHauteur = Properties.Resources.brandlogo.Height;

            float ratio = (float)imageLargeur / imageHauteur;

            int logoLargeur = logoMaxLargeur;
            int logoHauteur = (int)(logoLargeur / ratio);

            if (logoHauteur > logoMaxHauteur)
            {
                logoHauteur = logoMaxHauteur;
                logoLargeur = (int)(logoHauteur * ratio);
            }

            // HAUTEUR DISPONIBLE POUR LE LOGO
            int hauteurDisponibleLogo =
                hauteur - margeHaut - espaceLogoCarte
                - carteHauteur - margeBas;

            if (hauteurDisponibleLogo < 50)
                hauteurDisponibleLogo = 50;

            if (logoHauteur > hauteurDisponibleLogo)
            {
                logoHauteur = hauteurDisponibleLogo;
                logoLargeur = (int)(logoHauteur * ratio);
            }

            labelLogo.Size = new Size(
                logoLargeur,
                logoHauteur
            );

            labelLogo.Location = new Point(
                (largeur - logoLargeur) / 2,
                margeHaut
            );

            // ADMINISTRATEUR
            adminLabel.Location = new Point(
                largeur - adminLabel.Width - 20,
                20
            );

            // CARTE
            entrepotCard.Size = new Size(
                carteLargeur,
                carteHauteur
            );

            entrepotCard.Location = new Point(
                (largeur - carteLargeur) / 2,
                labelLogo.Bottom + espaceLogoCarte
            );

            // CHAMPS
            int marge = 32;
            int largeurChamp = carteLargeur - marge * 2;

            if (deuxColonnes)
            {
                int espace = 35;
                int largeurColonne =
                    (largeurChamp - espace) / 2;

                int colonne2 = marge + largeurColonne + espace;

                // COLONNE GAUCHE
                label1.Location = new Point(marge, 105);
                label1.Width = largeurColonne;

                NomTB.Location = new Point(marge, 132);
                NomTB.Size = new Size(largeurColonne, 32);

                label3.Location = new Point(marge, 195);
                label3.Width = largeurColonne;

                adresseentrepot.Location = new Point(marge, 222);
                adresseentrepot.Size = new Size(largeurColonne, 32);

                // COLONNE DROITE
                label2.Location = new Point(colonne2, 105);
                label2.Width = largeurColonne;

                NbZoneTB.Location = new Point(colonne2, 132);
                NbZoneTB.Size = new Size(largeurColonne, 32);

                label4.Location = new Point(colonne2, 195);
                label4.Width = largeurColonne;

                villeentrepot.Location = new Point(colonne2, 222);
                villeentrepot.Size = new Size(largeurColonne, 32);

                // BOUTON ENREGISTRER
                EnregistrerB.Location = new Point(marge, 310);
                EnregistrerB.Size = new Size(largeurChamp, 52);
            }
            else
            {
                // UNE SEULE COLONNE
                label1.Location = new Point(marge, 85);
                label1.Width = largeurChamp;

                NomTB.Location = new Point(marge, 112);
                NomTB.Size = new Size(largeurChamp, 32);

                label2.Location = new Point(marge, 165);
                label2.Width = largeurChamp;

                NbZoneTB.Location = new Point(marge, 192);
                NbZoneTB.Size = new Size(largeurChamp, 32);

                label3.Location = new Point(marge, 245);
                label3.Width = largeurChamp;

                adresseentrepot.Location = new Point(marge, 272);
                adresseentrepot.Size = new Size(largeurChamp, 32);

                label4.Location = new Point(marge, 325);
                label4.Width = largeurChamp;

                villeentrepot.Location = new Point(marge, 352);
                villeentrepot.Size = new Size(largeurChamp, 32);

                EnregistrerB.Location = new Point(marge, 405);
                EnregistrerB.Size = new Size(largeurChamp, 45);
            }

            cardTitle.Width = carteLargeur - 64;
            cardSubtitle.Width = carteLargeur - 64;
        }

        // REDIMENSIONNEMENT
        private void AjoutEntrepot_Resize(object sender, EventArgs e)
        {
            AdapterInterface();
        }

        // OUVERTURE DE LA FENETRE
        private void AjoutEntrepot_Shown(object sender, EventArgs e)
        {
            AdapterInterface();
        }
    }
}
