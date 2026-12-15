
namespace Fromagerie
{
    partial class AjoutFromage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private TextBox NomFromageTB;
        private ComboBox ProducteurCB;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox TypeFromageCB;
        private TextBox PoidsFromageTB;
        private TextBox PrixKGFromageTB;
        private Label Poids;
        private Label label4;
        private Button EnregistrerFromage;
        private Label label5;

        private Panel sidebar;
        private Panel yellowLine;
        private Panel imagedefond;
        private Panel formCard;
        private Panel separator;

        private Label logoTitle;
        private Label logoSubtitle;
        private Label comptesLabel;
        private Label gestionLabel;
        private Label commandesLabel;
        private Label cardTitle;
        private PictureBox logo;

        private Button button2;

        private void InitializeComponent()
        {
            sidebar = new Panel();
            button3 = new Button();
            livrees = new Button();
            livraison_ = new Button();
            navCommandes = new Button();
            button1 = new Button();
            button5 = new Button();
            button4 = new Button();
            afficherlogs = new Button();
            unajoutanimal = new Button();
            Inscription = new Button();
            navInscription = new Button();
            logoIcon = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            comptesLabel = new Label();
            gestionLabel = new Label();
            commandesLabel = new Label();
            button2 = new Button();
            yellowLine = new Panel();
            imagedefond = new Panel();
            logo = new PictureBox();
            formCard = new Panel();
            cardTitle = new Label();
            label1 = new Label();
            NomFromageTB = new TextBox();
            label2 = new Label();
            ProducteurCB = new ComboBox();
            label3 = new Label();
            TypeFromageCB = new ComboBox();
            Poids = new Label();
            PoidsFromageTB = new TextBox();
            label4 = new Label();
            PrixKGFromageTB = new TextBox();
            label5 = new Label();
            EnregistrerFromage = new Button();
            sidebar.SuspendLayout();
            imagedefond.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            formCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(button3);
            sidebar.Controls.Add(livrees);
            sidebar.Controls.Add(livraison_);
            sidebar.Controls.Add(navCommandes);
            sidebar.Controls.Add(button1);
            sidebar.Controls.Add(button5);
            sidebar.Controls.Add(button4);
            sidebar.Controls.Add(afficherlogs);
            sidebar.Controls.Add(unajoutanimal);
            sidebar.Controls.Add(Inscription);
            sidebar.Controls.Add(navInscription);
            sidebar.Controls.Add(logoIcon);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(comptesLabel);
            sidebar.Controls.Add(gestionLabel);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Controls.Add(button2);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(316, 1023);
            sidebar.TabIndex = 2;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button3.BackColor = Color.FromArgb(65, 103, 39);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(20, 953);
            button3.Name = "button3";
            button3.Size = new Size(276, 46);
            button3.TabIndex = 26;
            button3.Text = "←   Déconnexion";
            button3.UseVisualStyleBackColor = false;
            // 
            // livrees
            // 
            livrees.BackColor = Color.FromArgb(65, 103, 39);
            livrees.Cursor = Cursors.Hand;
            livrees.FlatAppearance.BorderSize = 0;
            livrees.FlatStyle = FlatStyle.Flat;
            livrees.Font = new Font("Segoe UI", 11.5F);
            livrees.ForeColor = Color.White;
            livrees.Location = new Point(20, 752);
            livrees.Name = "livrees";
            livrees.Padding = new Padding(14, 0, 0, 0);
            livrees.Size = new Size(276, 44);
            livrees.TabIndex = 25;
            livrees.Text = "✔  Commandes livrées";
            livrees.TextAlign = ContentAlignment.MiddleLeft;
            livrees.UseVisualStyleBackColor = false;
            livrees.Click += livrees_Click;
            // 
            // livraison_
            // 
            livraison_.BackColor = Color.FromArgb(65, 103, 39);
            livraison_.Cursor = Cursors.Hand;
            livraison_.FlatAppearance.BorderSize = 0;
            livraison_.FlatStyle = FlatStyle.Flat;
            livraison_.Font = new Font("Segoe UI", 11.5F);
            livraison_.ForeColor = Color.White;
            livraison_.Location = new Point(20, 699);
            livraison_.Name = "livraison_";
            livraison_.Padding = new Padding(14, 0, 0, 0);
            livraison_.Size = new Size(276, 44);
            livraison_.TabIndex = 24;
            livraison_.Text = "🚚  En cours de livraison";
            livraison_.TextAlign = ContentAlignment.MiddleLeft;
            livraison_.UseVisualStyleBackColor = false;
            livraison_.Click += livraison__Click;
            // 
            // navCommandes
            // 
            navCommandes.BackColor = Color.FromArgb(65, 103, 39);
            navCommandes.Cursor = Cursors.Hand;
            navCommandes.FlatAppearance.BorderSize = 0;
            navCommandes.FlatStyle = FlatStyle.Flat;
            navCommandes.Font = new Font("Segoe UI", 11.5F);
            navCommandes.ForeColor = Color.White;
            navCommandes.Location = new Point(20, 649);
            navCommandes.Name = "navCommandes";
            navCommandes.Padding = new Padding(14, 0, 0, 0);
            navCommandes.Size = new Size(276, 44);
            navCommandes.TabIndex = 23;
            navCommandes.Text = "⚙️  Préparées";
            navCommandes.TextAlign = ContentAlignment.MiddleLeft;
            navCommandes.UseVisualStyleBackColor = false;
            navCommandes.Click += navCommandes_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(65, 103, 39);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11.5F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(20, 599);
            button1.Name = "button1";
            button1.Padding = new Padding(14, 0, 0, 0);
            button1.Size = new Size(276, 44);
            button1.TabIndex = 22;
            button1.Text = "⏳  Non préparées";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(65, 103, 39);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 11.5F);
            button5.ForeColor = Color.White;
            button5.Location = new Point(20, 493);
            button5.Name = "button5";
            button5.Padding = new Padding(14, 0, 0, 0);
            button5.RightToLeft = RightToLeft.No;
            button5.Size = new Size(276, 44);
            button5.TabIndex = 21;
            button5.Text = "🏢 Ajout entrepot";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(65, 103, 39);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 11.5F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(20, 443);
            button4.Name = "button4";
            button4.Padding = new Padding(14, 0, 0, 0);
            button4.RightToLeft = RightToLeft.No;
            button4.Size = new Size(276, 44);
            button4.TabIndex = 20;
            button4.Text = "℗ Ajouter Producteur";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // afficherlogs
            // 
            afficherlogs.BackColor = Color.FromArgb(65, 103, 39);
            afficherlogs.Cursor = Cursors.Hand;
            afficherlogs.FlatAppearance.BorderSize = 0;
            afficherlogs.FlatStyle = FlatStyle.Flat;
            afficherlogs.Font = new Font("Segoe UI", 11.5F);
            afficherlogs.ForeColor = Color.White;
            afficherlogs.Location = new Point(20, 318);
            afficherlogs.Name = "afficherlogs";
            afficherlogs.Padding = new Padding(14, 0, 0, 0);
            afficherlogs.Size = new Size(276, 44);
            afficherlogs.TabIndex = 11;
            afficherlogs.Text = "📄  Afficher les logs";
            afficherlogs.TextAlign = ContentAlignment.MiddleLeft;
            afficherlogs.UseVisualStyleBackColor = false;
            afficherlogs.Click += afficherlogs_Click;
            // 
            // unajoutanimal
            // 
            unajoutanimal.BackColor = Color.FromArgb(65, 103, 39);
            unajoutanimal.Cursor = Cursors.Hand;
            unajoutanimal.FlatAppearance.BorderSize = 0;
            unajoutanimal.FlatStyle = FlatStyle.Flat;
            unajoutanimal.Font = new Font("Segoe UI", 11.5F);
            unajoutanimal.ForeColor = Color.White;
            unajoutanimal.Location = new Point(20, 269);
            unajoutanimal.Name = "unajoutanimal";
            unajoutanimal.Padding = new Padding(14, 0, 0, 0);
            unajoutanimal.Size = new Size(276, 44);
            unajoutanimal.TabIndex = 10;
            unajoutanimal.Text = "🐄  Ajouter Animal";
            unajoutanimal.TextAlign = ContentAlignment.MiddleLeft;
            unajoutanimal.UseVisualStyleBackColor = false;
            unajoutanimal.Click += unajoutanimal_Click;
            // 
            // Inscription
            // 
            Inscription.BackColor = Color.White;
            Inscription.Cursor = Cursors.Hand;
            Inscription.FlatAppearance.BorderSize = 0;
            Inscription.FlatStyle = FlatStyle.Flat;
            Inscription.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            Inscription.ForeColor = Color.FromArgb(49, 83, 29);
            Inscription.Location = new Point(20, 381);
            Inscription.Name = "Inscription";
            Inscription.Padding = new Padding(14, 0, 0, 0);
            Inscription.Size = new Size(276, 46);
            Inscription.TabIndex = 9;
            Inscription.Text = "🧀 Ajouter Fromage";
            Inscription.TextAlign = ContentAlignment.MiddleLeft;
            Inscription.UseVisualStyleBackColor = false;
            // 
            // navInscription
            // 
            navInscription.BackColor = Color.FromArgb(65, 103, 39);
            navInscription.Cursor = Cursors.Hand;
            navInscription.FlatAppearance.BorderSize = 0;
            navInscription.FlatStyle = FlatStyle.Flat;
            navInscription.Font = new Font("Segoe UI", 11.5F);
            navInscription.ForeColor = Color.White;
            navInscription.Location = new Point(20, 170);
            navInscription.Name = "navInscription";
            navInscription.Padding = new Padding(14, 0, 0, 0);
            navInscription.Size = new Size(276, 44);
            navInscription.TabIndex = 8;
            navInscription.Text = "👤+  Inscription utilisateur";
            navInscription.TextAlign = ContentAlignment.MiddleLeft;
            navInscription.UseVisualStyleBackColor = false;
            navInscription.Click += navInscription_Click;
            // 
            // logoIcon
            // 
            logoIcon.BackColor = Color.FromArgb(232, 241, 211);
            logoIcon.Font = new Font("Segoe UI Emoji", 30F);
            logoIcon.Location = new Point(22, 22);
            logoIcon.Name = "logoIcon";
            logoIcon.Size = new Size(68, 68);
            logoIcon.TabIndex = 0;
            logoIcon.Text = "🧀";
            logoIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logoTitle
            // 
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
            gestionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gestionLabel.ForeColor = Color.FromArgb(182, 206, 162);
            gestionLabel.Location = new Point(20, 235);
            gestionLabel.Name = "gestionLabel";
            gestionLabel.Size = new Size(260, 20);
            gestionLabel.TabIndex = 5;
            gestionLabel.Text = "GESTION";
            // 
            // commandesLabel
            // 
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(22, 562);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(260, 20);
            commandesLabel.TabIndex = 6;
            commandesLabel.Text = "COMMANDES";
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button2.BackColor = Color.FromArgb(65, 103, 39);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(20, 1873);
            button2.Name = "button2";
            button2.Size = new Size(276, 46);
            button2.TabIndex = 7;
            button2.Text = "←   Déconnexion";
            button2.UseVisualStyleBackColor = false;
            // 
            // yellowLine
            // 
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Dock = DockStyle.Left;
            yellowLine.Location = new Point(316, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 1023);
            yellowLine.TabIndex = 1;
            // 
            // imagedefond
            // 
            imagedefond.BackColor = Color.FromArgb(250, 251, 249);
            imagedefond.BackgroundImage = Properties.Resources.fromage;
            imagedefond.BackgroundImageLayout = ImageLayout.Stretch;
            imagedefond.Controls.Add(logo);
            imagedefond.Controls.Add(formCard);
            imagedefond.Dock = DockStyle.Fill;
            imagedefond.Location = new Point(322, 0);
            imagedefond.Name = "imagedefond";
            imagedefond.Size = new Size(1451, 1023);
            imagedefond.TabIndex = 0;
            imagedefond.Resize += CentrerAjoutFromage;
            // 
            // logo
            // 
            logo.BackColor = Color.White;
            logo.Image = Properties.Resources.brandlogo;
            logo.Location = new Point(596, 22);
            logo.Name = "logo";
            logo.Size = new Size(251, 247);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // formCard
            // 
            formCard.BackColor = Color.White;
            formCard.BorderStyle = BorderStyle.FixedSingle;
            formCard.Controls.Add(cardTitle);
            formCard.Controls.Add(label1);
            formCard.Controls.Add(NomFromageTB);
            formCard.Controls.Add(label2);
            formCard.Controls.Add(ProducteurCB);
            formCard.Controls.Add(label3);
            formCard.Controls.Add(TypeFromageCB);
            formCard.Controls.Add(Poids);
            formCard.Controls.Add(PoidsFromageTB);
            formCard.Controls.Add(label4);
            formCard.Controls.Add(PrixKGFromageTB);
            formCard.Controls.Add(label5);
            formCard.Controls.Add(EnregistrerFromage);
            formCard.Location = new Point(270, 318);
            formCard.Name = "formCard";
            formCard.Size = new Size(900, 560);
            formCard.TabIndex = 1;
            // 
            // cardTitle
            // 
            cardTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(100, 25);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(700, 48);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "Ajouter un fromage";
            cardTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(35, 42, 32);
            label1.Location = new Point(90, 110);
            label1.Name = "label1";
            label1.Size = new Size(320, 24);
            label1.TabIndex = 1;
            label1.Text = "Nom du fromage";
            // 
            // NomFromageTB
            // 
            NomFromageTB.BackColor = Color.White;
            NomFromageTB.BorderStyle = BorderStyle.FixedSingle;
            NomFromageTB.Font = new Font("Segoe UI", 11.5F);
            NomFromageTB.Location = new Point(90, 140);
            NomFromageTB.Name = "NomFromageTB";
            NomFromageTB.PlaceholderText = "Nom du fromage";
            NomFromageTB.Size = new Size(320, 28);
            NomFromageTB.TabIndex = 2;
            NomFromageTB.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(35, 42, 32);
            label2.Location = new Point(90, 205);
            label2.Name = "label2";
            label2.Size = new Size(320, 24);
            label2.TabIndex = 3;
            label2.Text = "Producteur";
            // 
            // ProducteurCB
            // 
            ProducteurCB.BackColor = Color.LightGray;
            ProducteurCB.FlatStyle = FlatStyle.Flat;
            ProducteurCB.Font = new Font("Segoe UI", 11.5F);
            ProducteurCB.FormattingEnabled = true;
            ProducteurCB.Location = new Point(90, 235);
            ProducteurCB.Name = "ProducteurCB";
            ProducteurCB.Size = new Size(320, 28);
            ProducteurCB.TabIndex = 4;
            ProducteurCB.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(35, 42, 32);
            label3.Location = new Point(90, 300);
            label3.Name = "label3";
            label3.Size = new Size(320, 24);
            label3.TabIndex = 5;
            label3.Text = "Type de fromage";
            // 
            // TypeFromageCB
            // 
            TypeFromageCB.BackColor = Color.LightGray;
            TypeFromageCB.FlatStyle = FlatStyle.Flat;
            TypeFromageCB.Font = new Font("Segoe UI", 11.5F);
            TypeFromageCB.FormattingEnabled = true;
            TypeFromageCB.Location = new Point(90, 330);
            TypeFromageCB.Name = "TypeFromageCB";
            TypeFromageCB.Size = new Size(320, 28);
            TypeFromageCB.TabIndex = 6;
            TypeFromageCB.SelectedIndexChanged += TypeFromageCB_SelectedIndexChanged;
            // 
            // Poids
            // 
            Poids.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Poids.ForeColor = Color.FromArgb(35, 42, 32);
            Poids.Location = new Point(490, 110);
            Poids.Name = "Poids";
            Poids.Size = new Size(320, 24);
            Poids.TabIndex = 7;
            Poids.Text = "Poids";
            // 
            // PoidsFromageTB
            // 
            PoidsFromageTB.BackColor = Color.White;
            PoidsFromageTB.BorderStyle = BorderStyle.FixedSingle;
            PoidsFromageTB.Font = new Font("Segoe UI", 11.5F);
            PoidsFromageTB.Location = new Point(490, 140);
            PoidsFromageTB.Name = "PoidsFromageTB";
            PoidsFromageTB.PlaceholderText = "Poids du fromage";
            PoidsFromageTB.Size = new Size(320, 28);
            PoidsFromageTB.TabIndex = 8;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(35, 42, 32);
            label4.Location = new Point(490, 205);
            label4.Name = "label4";
            label4.Size = new Size(320, 24);
            label4.TabIndex = 9;
            label4.Text = "Prix / KG";
            // 
            // PrixKGFromageTB
            // 
            PrixKGFromageTB.BackColor = Color.White;
            PrixKGFromageTB.BorderStyle = BorderStyle.FixedSingle;
            PrixKGFromageTB.Font = new Font("Segoe UI", 11.5F);
            PrixKGFromageTB.Location = new Point(490, 235);
            PrixKGFromageTB.Name = "PrixKGFromageTB";
            PrixKGFromageTB.PlaceholderText = "Prix au kilogramme";
            PrixKGFromageTB.Size = new Size(320, 28);
            PrixKGFromageTB.TabIndex = 10;
            // 
            // label5
            // 
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 11;
            label5.Visible = false;
            // 
            // EnregistrerFromage
            // 
            EnregistrerFromage.BackColor = Color.FromArgb(92, 134, 48);
            EnregistrerFromage.Cursor = Cursors.Hand;
            EnregistrerFromage.FlatAppearance.BorderSize = 0;
            EnregistrerFromage.FlatStyle = FlatStyle.Flat;
            EnregistrerFromage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            EnregistrerFromage.ForeColor = Color.White;
            EnregistrerFromage.Location = new Point(90, 425);
            EnregistrerFromage.Name = "EnregistrerFromage";
            EnregistrerFromage.Size = new Size(720, 52);
            EnregistrerFromage.TabIndex = 12;
            EnregistrerFromage.Text = "✔   Enregistrer le fromage";
            EnregistrerFromage.UseVisualStyleBackColor = false;
            EnregistrerFromage.Click += button1_Click;
            // 
            // AjoutFromage
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(1773, 1023);
            Controls.Add(imagedefond);
            Controls.Add(yellowLine);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 750);
            Name = "AjoutFromage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administration - Ajout fromage";
            WindowState = FormWindowState.Maximized;
            sidebar.ResumeLayout(false);
            imagedefond.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            formCard.ResumeLayout(false);
            formCard.PerformLayout();
            ResumeLayout(false);
        }

        // STYLE DES BOUTONS DE LA BARRE LATÉRALE
        private Button CreerBoutonNav(string texte, int y, bool selected = false)
        {
            Button btn = new Button();

            btn.BackColor = selected
                ? Color.White
                : Color.FromArgb(65, 103, 39);

            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;

            btn.Font = new Font(
                "Segoe UI",
                11.5F,
                selected ? FontStyle.Bold : FontStyle.Regular
            );

            btn.ForeColor = selected
                ? Color.FromArgb(49, 83, 29)
                : Color.White;

            btn.Location = new Point(20, y);
            btn.Padding = new Padding(14, 0, 0, 0);
            btn.Size = new Size(276, 44);
            btn.Text = texte;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;

            return btn;
        }

        // CENTRAGE DU LOGO ET DU FORMULAIRE
        private void CentrerAjoutFromage(object? sender, EventArgs e)
        {
            if (imagedefond == null || formCard == null || logo == null)
                return;

            logo.Left = (imagedefond.ClientSize.Width - logo.Width) / 2;
            logo.Top = 15;

            formCard.Left = (imagedefond.ClientSize.Width - formCard.Width) / 2;
            formCard.Top = 220;
        }

        #endregion

        private Label logoIcon;
        private Button navInscription;
        private Button Inscription;
        private Button unajoutanimal;
        private Button afficherlogs;
        private Button button4;
        private Button button5;
        private Button button1;
        private Button navCommandes;
        private Button livraison_;
        private Button livrees;
        private Button button3;
    }
}
