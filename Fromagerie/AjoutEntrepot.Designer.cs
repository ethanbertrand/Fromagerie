
namespace Fromagerie
{
    partial class AjoutEntrepot
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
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
        private Panel mainPanel;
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            sidebar = new Panel();
            button1 = new Button();
            navLivrees = new Button();
            navLivraison = new Button();
            navCommandes = new Button();
            button2 = new Button();
            pageentreepots = new Button();
            navLogs = new Button();
            navAnimal = new Button();
            ajoutproducteur = new Button();
            navInscription = new Button();
            logo = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            comptesLabel = new Label();
            gestionLabel = new Label();
            commandesLabel = new Label();
            yellowLine = new Panel();
            mainPanel = new Panel();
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
            mainPanel.SuspendLayout();
            entrepotCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(button1);
            sidebar.Controls.Add(navLivrees);
            sidebar.Controls.Add(navLivraison);
            sidebar.Controls.Add(navCommandes);
            sidebar.Controls.Add(button2);
            sidebar.Controls.Add(pageentreepots);
            sidebar.Controls.Add(navLogs);
            sidebar.Controls.Add(navAnimal);
            sidebar.Controls.Add(ajoutproducteur);
            sidebar.Controls.Add(navInscription);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(comptesLabel);
            sidebar.Controls.Add(gestionLabel);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(316, 918);
            sidebar.TabIndex = 2;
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
            button1.Location = new Point(22, 850);
            button1.Name = "button1";
            button1.Size = new Size(276, 46);
            button1.TabIndex = 30;
            button1.Text = "←   Déconnexion";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // navLivrees
            // 
            navLivrees.BackColor = Color.FromArgb(65, 103, 39);
            navLivrees.Cursor = Cursors.Hand;
            navLivrees.FlatAppearance.BorderSize = 0;
            navLivrees.FlatStyle = FlatStyle.Flat;
            navLivrees.Font = new Font("Segoe UI", 11.5F);
            navLivrees.ForeColor = Color.White;
            navLivrees.Location = new Point(20, 685);
            navLivrees.Name = "navLivrees";
            navLivrees.Padding = new Padding(14, 0, 0, 0);
            navLivrees.Size = new Size(276, 44);
            navLivrees.TabIndex = 29;
            navLivrees.Text = "✔  Commandes livrées";
            navLivrees.TextAlign = ContentAlignment.MiddleLeft;
            navLivrees.UseVisualStyleBackColor = false;
            navLivrees.Click += navLivrees_Click;
            // 
            // navLivraison
            // 
            navLivraison.BackColor = Color.FromArgb(65, 103, 39);
            navLivraison.Cursor = Cursors.Hand;
            navLivraison.FlatAppearance.BorderSize = 0;
            navLivraison.FlatStyle = FlatStyle.Flat;
            navLivraison.Font = new Font("Segoe UI", 11.5F);
            navLivraison.ForeColor = Color.White;
            navLivraison.Location = new Point(20, 635);
            navLivraison.Name = "navLivraison";
            navLivraison.Padding = new Padding(14, 0, 0, 0);
            navLivraison.Size = new Size(276, 44);
            navLivraison.TabIndex = 28;
            navLivraison.Text = "🚚  En cours de livraison";
            navLivraison.TextAlign = ContentAlignment.MiddleLeft;
            navLivraison.UseVisualStyleBackColor = false;
            navLivraison.Click += navLivraison_Click;
            // 
            // navCommandes
            // 
            navCommandes.BackColor = Color.FromArgb(65, 103, 39);
            navCommandes.Cursor = Cursors.Hand;
            navCommandes.FlatAppearance.BorderSize = 0;
            navCommandes.FlatStyle = FlatStyle.Flat;
            navCommandes.Font = new Font("Segoe UI", 11.5F);
            navCommandes.ForeColor = Color.White;
            navCommandes.Location = new Point(20, 596);
            navCommandes.Name = "navCommandes";
            navCommandes.Padding = new Padding(14, 0, 0, 0);
            navCommandes.Size = new Size(274, 44);
            navCommandes.TabIndex = 27;
            navCommandes.Text = "⚙️  Préparé";
            navCommandes.TextAlign = ContentAlignment.MiddleLeft;
            navCommandes.UseVisualStyleBackColor = false;
            navCommandes.Click += navCommandes_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(65, 103, 39);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11.5F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(20, 546);
            button2.Name = "button2";
            button2.Padding = new Padding(14, 0, 0, 0);
            button2.Size = new Size(276, 44);
            button2.TabIndex = 26;
            button2.Text = "⏳  Non préparé";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pageentreepots
            // 
            pageentreepots.BackColor = Color.White;
            pageentreepots.Cursor = Cursors.Hand;
            pageentreepots.FlatAppearance.BorderSize = 0;
            pageentreepots.FlatStyle = FlatStyle.Flat;
            pageentreepots.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            pageentreepots.ForeColor = Color.FromArgb(49, 83, 29);
            pageentreepots.Location = new Point(20, 407);
            pageentreepots.Name = "pageentreepots";
            pageentreepots.Padding = new Padding(14, 0, 0, 0);
            pageentreepots.Size = new Size(276, 46);
            pageentreepots.TabIndex = 25;
            pageentreepots.Text = "🏢 Ajout entrepot";
            pageentreepots.TextAlign = ContentAlignment.MiddleLeft;
            pageentreepots.UseVisualStyleBackColor = false;
            pageentreepots.Click += pageentreepots_Click;
            // 
            // navLogs
            // 
            navLogs.BackColor = Color.FromArgb(65, 103, 39);
            navLogs.Cursor = Cursors.Hand;
            navLogs.FlatAppearance.BorderSize = 0;
            navLogs.FlatStyle = FlatStyle.Flat;
            navLogs.Font = new Font("Segoe UI", 11.5F);
            navLogs.ForeColor = Color.White;
            navLogs.Location = new Point(20, 319);
            navLogs.Name = "navLogs";
            navLogs.Padding = new Padding(14, 0, 0, 0);
            navLogs.Size = new Size(276, 44);
            navLogs.TabIndex = 24;
            navLogs.Text = "📄  Afficher les logs";
            navLogs.TextAlign = ContentAlignment.MiddleLeft;
            navLogs.UseVisualStyleBackColor = false;
            navLogs.Click += navLogs_Click;
            // 
            // navAnimal
            // 
            navAnimal.BackColor = Color.FromArgb(65, 103, 39);
            navAnimal.Cursor = Cursors.Hand;
            navAnimal.FlatAppearance.BorderSize = 0;
            navAnimal.FlatStyle = FlatStyle.Flat;
            navAnimal.Font = new Font("Segoe UI", 11.5F);
            navAnimal.ForeColor = Color.White;
            navAnimal.Location = new Point(20, 269);
            navAnimal.Name = "navAnimal";
            navAnimal.Padding = new Padding(14, 0, 0, 0);
            navAnimal.Size = new Size(276, 44);
            navAnimal.TabIndex = 23;
            navAnimal.Text = "🐄  Ajouter Animal";
            navAnimal.TextAlign = ContentAlignment.MiddleLeft;
            navAnimal.UseVisualStyleBackColor = false;
            navAnimal.Click += navAnimal_Click;
            // 
            // ajoutproducteur
            // 
            ajoutproducteur.BackColor = Color.FromArgb(65, 103, 39);
            ajoutproducteur.Cursor = Cursors.Hand;
            ajoutproducteur.FlatAppearance.BorderSize = 0;
            ajoutproducteur.FlatStyle = FlatStyle.Flat;
            ajoutproducteur.Font = new Font("Segoe UI", 11.5F);
            ajoutproducteur.ForeColor = Color.White;
            ajoutproducteur.Location = new Point(20, 360);
            ajoutproducteur.Name = "ajoutproducteur";
            ajoutproducteur.Padding = new Padding(14, 0, 0, 0);
            ajoutproducteur.RightToLeft = RightToLeft.No;
            ajoutproducteur.Size = new Size(276, 44);
            ajoutproducteur.TabIndex = 22;
            ajoutproducteur.Text = "℗ Ajouter Producteur";
            ajoutproducteur.TextAlign = ContentAlignment.MiddleLeft;
            ajoutproducteur.UseVisualStyleBackColor = false;
            ajoutproducteur.Click += ajoutproducteur_Click;
            // 
            // navInscription
            // 
            navInscription.BackColor = Color.FromArgb(65, 103, 39);
            navInscription.Cursor = Cursors.Hand;
            navInscription.FlatAppearance.BorderSize = 0;
            navInscription.FlatStyle = FlatStyle.Flat;
            navInscription.Font = new Font("Segoe UI", 11.5F);
            navInscription.ForeColor = Color.White;
            navInscription.Location = new Point(20, 166);
            navInscription.Name = "navInscription";
            navInscription.Padding = new Padding(14, 0, 0, 0);
            navInscription.Size = new Size(276, 44);
            navInscription.TabIndex = 10;
            navInscription.Text = "👤+  Inscription utilisateur";
            navInscription.TextAlign = ContentAlignment.MiddleLeft;
            navInscription.UseVisualStyleBackColor = false;
            navInscription.Click += navInscription_Click_1;
            // 
            // logo
            // 
            logo.BackColor = Color.FromArgb(232, 241, 211);
            logo.Font = new Font("Segoe UI Emoji", 30F);
            logo.Location = new Point(22, 22);
            logo.Name = "logo";
            logo.Size = new Size(68, 68);
            logo.TabIndex = 0;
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
            logoTitle.TabIndex = 1;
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
            logoSubtitle.TabIndex = 2;
            logoSubtitle.Text = "Espace administrateur";
            // 
            // separator
            // 
            separator.BackColor = Color.FromArgb(120, 151, 99);
            separator.Location = new Point(20, 112);
            separator.Name = "separator";
            separator.Size = new Size(276, 1);
            separator.TabIndex = 3;
            // 
            // comptesLabel
            // 
            comptesLabel.BackColor = Color.Transparent;
            comptesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            comptesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            comptesLabel.Location = new Point(22, 132);
            comptesLabel.Name = "comptesLabel";
            comptesLabel.Size = new Size(260, 20);
            comptesLabel.TabIndex = 4;
            comptesLabel.Text = "COMPTES";
            // 
            // gestionLabel
            // 
            gestionLabel.BackColor = Color.Transparent;
            gestionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gestionLabel.ForeColor = Color.FromArgb(182, 206, 162);
            gestionLabel.Location = new Point(20, 232);
            gestionLabel.Name = "gestionLabel";
            gestionLabel.Size = new Size(260, 20);
            gestionLabel.TabIndex = 6;
            gestionLabel.Text = "GESTION";
            // 
            // commandesLabel
            // 
            commandesLabel.BackColor = Color.Transparent;
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(20, 490);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(260, 20);
            commandesLabel.TabIndex = 9;
            commandesLabel.Text = "COMMANDES";
            // 
            // yellowLine
            // 
            yellowLine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Location = new Point(316, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 918);
            yellowLine.TabIndex = 1;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.Controls.Add(labelLogo);
            mainPanel.Controls.Add(adminLabel);
            mainPanel.Controls.Add(entrepotCard);
            mainPanel.Location = new Point(322, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1213, 918);
            mainPanel.TabIndex = 0;
            // 
            // labelLogo
            // 
            labelLogo.BackColor = Color.FromArgb(232, 241, 211);
            labelLogo.Font = new Font("Segoe UI Emoji", 30F);
            labelLogo.Image = Properties.Resources.brandlogo;
            labelLogo.Location = new Point(349, 32);
            labelLogo.Name = "labelLogo";
            labelLogo.Size = new Size(260, 268);
            labelLogo.TabIndex = 0;
            labelLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // adminLabel
            // 
            adminLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            adminLabel.BackColor = Color.White;
            adminLabel.BorderStyle = BorderStyle.FixedSingle;
            adminLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            adminLabel.ForeColor = Color.FromArgb(35, 42, 32);
            adminLabel.Location = new Point(1017, 32);
            adminLabel.Name = "adminLabel";
            adminLabel.Size = new Size(148, 38);
            adminLabel.TabIndex = 1;
            adminLabel.Text = "👤  Administrateur";
            adminLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // entrepotCard
            // 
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
            entrepotCard.Location = new Point(90, 350);
            entrepotCard.Name = "entrepotCard";
            entrepotCard.Size = new Size(850, 420);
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
            label1.Text = "NexHub";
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
            label4.Text = "Ex: Chartres";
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
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(1535, 918);
            Controls.Add(mainPanel);
            Controls.Add(yellowLine);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 750);
            Name = "AjoutEntrepot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ajout entrepôt";
            Load += AjoutEntrepot_Load;
            sidebar.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            entrepotCard.ResumeLayout(false);
            entrepotCard.PerformLayout();
            ResumeLayout(false);
        }

        // STYLE COMMUN DES BOUTONS DU MENU
        private void StyleMenuButton(Button btn, int y, int width = 276)
        {
            btn.BackColor = Color.FromArgb(65, 103, 39);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 11.5F);
            btn.ForeColor = Color.White;
            btn.Location = new Point(20, y);
            btn.Padding = new Padding(14, 0, 0, 0);
            btn.Size = new Size(width, 44);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }

        #endregion

        private Button navInscription;
        private Button ajoutproducteur;
        private Button navAnimal;
        private Button navLogs;
        private Button pageentreepots;
        private Button button2;
        private Button navCommandes;
        private Button navLivraison;
        private Button navLivrees;
        private Button button1;
    }
}
