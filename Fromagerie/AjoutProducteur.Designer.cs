
namespace Fromagerie
{
    partial class AjoutProducteur
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private Label label1, label2, label3;
        private TextBox NomTB, TelephoneTB, AdresseTB, ville;
        private Label villeproducteur;
        private Button EnregistrezB;

        private Panel sidebar, imagedefond, yellowLine, separator, formCard;
        private Label logoTitle, logoSubtitle, comptesLabel;
        private Label gestionLabel, commandesLabel, roleBadgeLabel;
        private Label cardTitle;
        private PictureBox logo;
        private Button button2;

        private void InitializeComponent()
        {
            sidebar = new Panel();
            livraison_ = new Button();
            deconnexion = new Button();
            navLivrees = new Button();
            actifNonPrepareBtn = new Button();
            navPreparees = new Button();
            unajoutdentrepot = new Button();
            nonprepare = new Button();
            navLogs = new Button();
            navAnimal = new Button();
            navInscription = new Button();
            label4 = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            comptesLabel = new Label();
            gestionLabel = new Label();
            commandesLabel = new Label();
            button2 = new Button();
            imagedefond = new Panel();
            panel1 = new Panel();
            button9 = new Button();
            button1 = new Button();
            navLivraison = new Button();
            navCommandes = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            actifAnimalBtn = new Button();
            button7 = new Button();
            button8 = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel2 = new Panel();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            logo = new PictureBox();
            roleBadgeLabel = new Label();
            formCard = new Panel();
            cardTitle = new Label();
            label1 = new Label();
            NomTB = new TextBox();
            label3 = new Label();
            TelephoneTB = new TextBox();
            label2 = new Label();
            AdresseTB = new TextBox();
            villeproducteur = new Label();
            ville = new TextBox();
            EnregistrezB = new Button();
            yellowLine = new Panel();
            button10 = new Button();
            sidebar.SuspendLayout();
            imagedefond.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            formCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(livraison_);
            sidebar.Controls.Add(deconnexion);
            sidebar.Controls.Add(navLivrees);
            sidebar.Controls.Add(actifNonPrepareBtn);
            sidebar.Controls.Add(navPreparees);
            sidebar.Controls.Add(unajoutdentrepot);
            sidebar.Controls.Add(nonprepare);
            sidebar.Controls.Add(navLogs);
            sidebar.Controls.Add(navAnimal);
            sidebar.Controls.Add(navInscription);
            sidebar.Controls.Add(label4);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(comptesLabel);
            sidebar.Controls.Add(gestionLabel);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Controls.Add(button2);
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(316, 1394);
            sidebar.TabIndex = 2;
            // 
            // livraison_
            // 
            livraison_.Location = new Point(0, 0);
            livraison_.Name = "livraison_";
            livraison_.Size = new Size(75, 23);
            livraison_.TabIndex = 0;
            // 
            // deconnexion
            // 
            deconnexion.Location = new Point(0, 0);
            deconnexion.Name = "deconnexion";
            deconnexion.Size = new Size(75, 23);
            deconnexion.TabIndex = 1;
            // 
            // navLivrees
            // 
            navLivrees.Location = new Point(0, 0);
            navLivrees.Name = "navLivrees";
            navLivrees.Size = new Size(75, 23);
            navLivrees.TabIndex = 2;
            // 
            // actifNonPrepareBtn
            // 
            actifNonPrepareBtn.BackColor = Color.White;
            actifNonPrepareBtn.Cursor = Cursors.Hand;
            actifNonPrepareBtn.FlatAppearance.BorderSize = 0;
            actifNonPrepareBtn.FlatStyle = FlatStyle.Flat;
            actifNonPrepareBtn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            actifNonPrepareBtn.ForeColor = Color.FromArgb(49, 83, 29);
            actifNonPrepareBtn.Location = new Point(22, 374);
            actifNonPrepareBtn.Name = "actifNonPrepareBtn";
            actifNonPrepareBtn.Padding = new Padding(14, 0, 0, 0);
            actifNonPrepareBtn.Size = new Size(276, 46);
            actifNonPrepareBtn.TabIndex = 26;
            actifNonPrepareBtn.Text = "℗ Ajouter Producteur";
            actifNonPrepareBtn.TextAlign = ContentAlignment.MiddleLeft;
            actifNonPrepareBtn.UseVisualStyleBackColor = false;
            // 
            // navPreparees
            // 
            navPreparees.Location = new Point(0, 0);
            navPreparees.Name = "navPreparees";
            navPreparees.Size = new Size(75, 23);
            navPreparees.TabIndex = 27;
            // 
            // unajoutdentrepot
            // 
            unajoutdentrepot.Location = new Point(0, 0);
            unajoutdentrepot.Name = "unajoutdentrepot";
            unajoutdentrepot.Size = new Size(75, 23);
            unajoutdentrepot.TabIndex = 28;
            // 
            // nonprepare
            // 
            nonprepare.Location = new Point(0, 0);
            nonprepare.Name = "nonprepare";
            nonprepare.Size = new Size(75, 23);
            nonprepare.TabIndex = 29;
            // 
            // navLogs
            // 
            navLogs.Location = new Point(0, 0);
            navLogs.Name = "navLogs";
            navLogs.Size = new Size(75, 23);
            navLogs.TabIndex = 30;
            // 
            // navAnimal
            // 
            navAnimal.Location = new Point(0, 0);
            navAnimal.Name = "navAnimal";
            navAnimal.Size = new Size(75, 23);
            navAnimal.TabIndex = 31;
            // 
            // navInscription
            // 
            navInscription.Location = new Point(0, 0);
            navInscription.Name = "navInscription";
            navInscription.Size = new Size(75, 23);
            navInscription.TabIndex = 32;
            // 
            // label4
            // 
            label4.BackColor = Color.FromArgb(232, 241, 211);
            label4.Font = new Font("Segoe UI Emoji", 30F);
            label4.Location = new Point(20, 16);
            label4.Name = "label4";
            label4.Size = new Size(68, 68);
            label4.TabIndex = 17;
            label4.Text = "🧀";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logoTitle
            // 
            logoTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            logoTitle.ForeColor = Color.White;
            logoTitle.Location = new Point(101, 16);
            logoTitle.Name = "logoTitle";
            logoTitle.Size = new Size(195, 55);
            logoTitle.TabIndex = 0;
            logoTitle.Text = "Eure-et-Loir\nFromage";
            // 
            // logoSubtitle
            // 
            logoSubtitle.Font = new Font("Segoe UI", 9.5F);
            logoSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            logoSubtitle.Location = new Point(101, 71);
            logoSubtitle.Name = "logoSubtitle";
            logoSubtitle.Size = new Size(195, 22);
            logoSubtitle.TabIndex = 1;
            logoSubtitle.Text = "Espace administrateur";
            // 
            // separator
            // 
            separator.BackColor = Color.FromArgb(120, 151, 99);
            separator.Location = new Point(20, 112);
            separator.Name = "separator";
            separator.Size = new Size(276, 1);
            separator.TabIndex = 2;
            // 
            // comptesLabel
            // 
            comptesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            comptesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            comptesLabel.Location = new Point(22, 132);
            comptesLabel.Name = "comptesLabel";
            comptesLabel.Size = new Size(260, 20);
            comptesLabel.TabIndex = 3;
            comptesLabel.Text = "COMPTES";
            // 
            // gestionLabel
            // 
            gestionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gestionLabel.ForeColor = Color.FromArgb(182, 206, 162);
            gestionLabel.Location = new Point(20, 235);
            gestionLabel.Name = "gestionLabel";
            gestionLabel.Size = new Size(260, 20);
            gestionLabel.TabIndex = 4;
            gestionLabel.Text = "GESTION";
            // 
            // commandesLabel
            // 
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(20, 490);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(260, 20);
            commandesLabel.TabIndex = 5;
            commandesLabel.Text = "COMMANDES";
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button2.BackColor = Color.FromArgb(65, 103, 39);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(20, 1321);
            button2.Name = "button2";
            button2.Size = new Size(276, 46);
            button2.TabIndex = 16;
            button2.Text = "⇥   Déconnexion";
            button2.UseVisualStyleBackColor = false;
            // 
            // imagedefond
            // 
            imagedefond.BackColor = Color.FromArgb(250, 251, 249);
            imagedefond.BackgroundImage = Properties.Resources.fromage;
            imagedefond.BackgroundImageLayout = ImageLayout.Stretch;
            imagedefond.Controls.Add(panel1);
            imagedefond.Controls.Add(logo);
            imagedefond.Controls.Add(roleBadgeLabel);
            imagedefond.Controls.Add(formCard);
            imagedefond.Dock = DockStyle.Fill;
            imagedefond.Location = new Point(6, 0);
            imagedefond.Name = "imagedefond";
            imagedefond.Size = new Size(1767, 1023);
            imagedefond.TabIndex = 0;
            imagedefond.Resize += imagedefond_Resize;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(65, 103, 39);
            panel1.Controls.Add(button10);
            panel1.Controls.Add(button9);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(navLivraison);
            panel1.Controls.Add(navCommandes);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(actifAnimalBtn);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label10);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(316, 1023);
            panel1.TabIndex = 3;
            // 
            // button9
            // 
            button9.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button9.BackColor = Color.FromArgb(65, 103, 39);
            button9.Cursor = Cursors.Hand;
            button9.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button9.ForeColor = Color.White;
            button9.Location = new Point(20, 954);
            button9.Name = "button9";
            button9.Size = new Size(276, 46);
            button9.TabIndex = 27;
            button9.Text = "←   Déconnexion";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(65, 103, 39);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11.5F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(20, 773);
            button1.Name = "button1";
            button1.Padding = new Padding(14, 0, 0, 0);
            button1.Size = new Size(276, 44);
            button1.TabIndex = 26;
            button1.Text = "✔  Commandes livrées";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            navCommandes.Location = new Point(20, 671);
            navCommandes.Name = "navCommandes";
            navCommandes.Padding = new Padding(14, 0, 0, 0);
            navCommandes.Size = new Size(276, 44);
            navCommandes.TabIndex = 24;
            navCommandes.Text = "⚙️  Préparées";
            navCommandes.TextAlign = ContentAlignment.MiddleLeft;
            navCommandes.UseVisualStyleBackColor = false;
            navCommandes.Click += navCommandes_Click;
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
            // button4
            // 
            button4.BackColor = Color.FromArgb(65, 103, 39);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 11.5F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(22, 257);
            button4.Name = "button4";
            button4.Padding = new Padding(14, 0, 0, 0);
            button4.RightToLeft = RightToLeft.No;
            button4.Size = new Size(276, 44);
            button4.TabIndex = 22;
            button4.Text = "🐄  Ajouter Animal";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(65, 103, 39);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 11.5F);
            button5.ForeColor = Color.White;
            button5.Location = new Point(20, 478);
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
            // button6
            // 
            button6.BackColor = Color.FromArgb(65, 103, 39);
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 11.5F);
            button6.ForeColor = Color.White;
            button6.Location = new Point(20, 307);
            button6.Name = "button6";
            button6.Padding = new Padding(14, 0, 0, 0);
            button6.Size = new Size(276, 44);
            button6.TabIndex = 19;
            button6.Text = "📄  Afficher les logs";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // actifAnimalBtn
            // 
            actifAnimalBtn.BackColor = Color.White;
            actifAnimalBtn.Cursor = Cursors.Hand;
            actifAnimalBtn.FlatAppearance.BorderSize = 0;
            actifAnimalBtn.FlatStyle = FlatStyle.Flat;
            actifAnimalBtn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            actifAnimalBtn.ForeColor = Color.FromArgb(49, 83, 29);
            actifAnimalBtn.Location = new Point(20, 419);
            actifAnimalBtn.Name = "actifAnimalBtn";
            actifAnimalBtn.Padding = new Padding(14, 0, 0, 0);
            actifAnimalBtn.Size = new Size(276, 46);
            actifAnimalBtn.TabIndex = 18;
            actifAnimalBtn.Text = "℗ Ajouter Producteur";
            actifAnimalBtn.TextAlign = ContentAlignment.MiddleLeft;
            actifAnimalBtn.UseVisualStyleBackColor = false;
            actifAnimalBtn.Click += actifAnimalBtn_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(65, 103, 39);
            button7.Cursor = Cursors.Hand;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 11.5F);
            button7.ForeColor = Color.White;
            button7.Location = new Point(20, 168);
            button7.Name = "button7";
            button7.Padding = new Padding(14, 0, 0, 0);
            button7.Size = new Size(276, 44);
            button7.TabIndex = 17;
            button7.Text = "👤+  Inscription utilisateur";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button8.BackColor = Color.FromArgb(65, 103, 39);
            button8.Cursor = Cursors.Hand;
            button8.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button8.ForeColor = Color.White;
            button8.Location = new Point(22, 1918);
            button8.Name = "button8";
            button8.Size = new Size(276, 46);
            button8.TabIndex = 0;
            button8.Text = "←   Déconnexion";
            button8.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.BackColor = Color.FromArgb(232, 241, 211);
            label5.Font = new Font("Segoe UI Emoji", 30F);
            label5.Location = new Point(22, 22);
            label5.Name = "label5";
            label5.Size = new Size(68, 68);
            label5.TabIndex = 10;
            label5.Text = "🧀";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(104, 9);
            label6.Name = "label6";
            label6.Size = new Size(195, 61);
            label6.TabIndex = 11;
            label6.Text = "Eure-et-Loir\nFromage";
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9.5F);
            label7.ForeColor = Color.FromArgb(196, 218, 177);
            label7.Location = new Point(104, 72);
            label7.Name = "label7";
            label7.Size = new Size(195, 22);
            label7.TabIndex = 12;
            label7.Text = "Espace administrateur";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(120, 151, 99);
            panel2.Location = new Point(20, 112);
            panel2.Name = "panel2";
            panel2.Size = new Size(276, 1);
            panel2.TabIndex = 13;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(182, 206, 162);
            label8.Location = new Point(22, 132);
            label8.Name = "label8";
            label8.Size = new Size(260, 20);
            label8.TabIndex = 14;
            label8.Text = "COMPTES";
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(182, 206, 162);
            label9.Location = new Point(20, 232);
            label9.Name = "label9";
            label9.Size = new Size(260, 20);
            label9.TabIndex = 15;
            label9.Text = "GESTION";
            // 
            // label10
            // 
            label10.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(182, 206, 162);
            label10.Location = new Point(22, 582);
            label10.Name = "label10";
            label10.Size = new Size(260, 20);
            label10.TabIndex = 16;
            label10.Text = "COMMANDES";
            // 
            // logo
            // 
            logo.BackColor = Color.White;
            logo.Image = Properties.Resources.brandlogo;
            logo.Location = new Point(842, 17);
            logo.Name = "logo";
            logo.Size = new Size(242, 238);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.White;
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(3110, 32);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(148, 38);
            roleBadgeLabel.TabIndex = 1;
            roleBadgeLabel.Text = "👤  Administrateur";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // formCard
            // 
            formCard.Anchor = AnchorStyles.None;
            formCard.BackColor = Color.White;
            formCard.BorderStyle = BorderStyle.FixedSingle;
            formCard.Controls.Add(cardTitle);
            formCard.Controls.Add(label1);
            formCard.Controls.Add(NomTB);
            formCard.Controls.Add(label3);
            formCard.Controls.Add(TelephoneTB);
            formCard.Controls.Add(label2);
            formCard.Controls.Add(AdresseTB);
            formCard.Controls.Add(villeproducteur);
            formCard.Controls.Add(ville);
            formCard.Controls.Add(EnregistrezB);
            formCard.Location = new Point(637, 285);
            formCard.Name = "formCard";
            formCard.Size = new Size(647, 691);
            formCard.TabIndex = 2;
            // 
            // cardTitle
            // 
            cardTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(70, 30);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(500, 48);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "Ajouter un producteur";
            cardTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(35, 42, 32);
            label1.Location = new Point(100, 105);
            label1.Name = "label1";
            label1.Size = new Size(436, 24);
            label1.TabIndex = 1;
            label1.Text = "Nom du producteur";
            // 
            // NomTB
            // 
            NomTB.BackColor = Color.White;
            NomTB.BorderStyle = BorderStyle.FixedSingle;
            NomTB.Font = new Font("Segoe UI", 11.5F);
            NomTB.Location = new Point(100, 133);
            NomTB.Name = "NomTB";
            NomTB.PlaceholderText = "Nom du producteur";
            NomTB.Size = new Size(436, 28);
            NomTB.TabIndex = 0;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(35, 42, 32);
            label3.Location = new Point(100, 180);
            label3.Name = "label3";
            label3.Size = new Size(436, 24);
            label3.TabIndex = 2;
            label3.Text = "Téléphone";
            // 
            // TelephoneTB
            // 
            TelephoneTB.BackColor = Color.White;
            TelephoneTB.BorderStyle = BorderStyle.FixedSingle;
            TelephoneTB.Font = new Font("Segoe UI", 11.5F);
            TelephoneTB.Location = new Point(100, 208);
            TelephoneTB.Name = "TelephoneTB";
            TelephoneTB.PlaceholderText = "Numéro de téléphone";
            TelephoneTB.Size = new Size(436, 28);
            TelephoneTB.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(35, 42, 32);
            label2.Location = new Point(100, 255);
            label2.Name = "label2";
            label2.Size = new Size(436, 24);
            label2.TabIndex = 3;
            label2.Text = "Adresse";
            // 
            // AdresseTB
            // 
            AdresseTB.BackColor = Color.White;
            AdresseTB.BorderStyle = BorderStyle.FixedSingle;
            AdresseTB.Font = new Font("Segoe UI", 11.5F);
            AdresseTB.Location = new Point(100, 283);
            AdresseTB.Name = "AdresseTB";
            AdresseTB.PlaceholderText = "Adresse du producteur";
            AdresseTB.Size = new Size(436, 28);
            AdresseTB.TabIndex = 2;
            // 
            // villeproducteur
            // 
            villeproducteur.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            villeproducteur.ForeColor = Color.FromArgb(35, 42, 32);
            villeproducteur.Location = new Point(100, 330);
            villeproducteur.Name = "villeproducteur";
            villeproducteur.Size = new Size(436, 24);
            villeproducteur.TabIndex = 4;
            villeproducteur.Text = "Ville";
            // 
            // ville
            // 
            ville.BackColor = Color.White;
            ville.BorderStyle = BorderStyle.FixedSingle;
            ville.Font = new Font("Segoe UI", 11.5F);
            ville.Location = new Point(100, 358);
            ville.Name = "ville";
            ville.PlaceholderText = "Ville du producteur";
            ville.Size = new Size(436, 28);
            ville.TabIndex = 3;
            // 
            // EnregistrezB
            // 
            EnregistrezB.BackColor = Color.FromArgb(92, 134, 48);
            EnregistrezB.Cursor = Cursors.Hand;
            EnregistrezB.FlatAppearance.BorderSize = 0;
            EnregistrezB.FlatStyle = FlatStyle.Flat;
            EnregistrezB.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            EnregistrezB.ForeColor = Color.White;
            EnregistrezB.Location = new Point(100, 455);
            EnregistrezB.Name = "EnregistrezB";
            EnregistrezB.Size = new Size(436, 52);
            EnregistrezB.TabIndex = 4;
            EnregistrezB.Text = "✔   Enregistrer le producteur";
            EnregistrezB.UseVisualStyleBackColor = false;
            EnregistrezB.Click += EnregistrezB_Click;
            // 
            // yellowLine
            // 
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Dock = DockStyle.Left;
            yellowLine.Location = new Point(0, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 1023);
            yellowLine.TabIndex = 1;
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
            button10.RightToLeft = RightToLeft.No;
            button10.Size = new Size(276, 44);
            button10.TabIndex = 28;
            button10.Text = "🧀 Ajouter Fromage";
            button10.TextAlign = ContentAlignment.MiddleLeft;
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // AjoutProducteur
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(1773, 1023);
            Controls.Add(imagedefond);
            Controls.Add(yellowLine);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 750);
            Name = "AjoutProducteur";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administration - Ajout producteur";
            WindowState = FormWindowState.Maximized;
            Load += AjoutProducteur_Load;
            sidebar.ResumeLayout(false);
            imagedefond.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            formCard.ResumeLayout(false);
            formCard.PerformLayout();
            ResumeLayout(false);


        }

        private void ConfigureNavButton(Button btn, string text, int y, bool selected = false)
        {
            btn.BackColor = selected ? Color.White : Color.FromArgb(65, 103, 39);
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 11.5F, selected ? FontStyle.Bold : FontStyle.Regular);
            btn.ForeColor = selected ? Color.FromArgb(49, 83, 29) : Color.White;
            btn.Location = new Point(20, y);
            btn.Padding = new Padding(14, 0, 0, 0);
            btn.Size = new Size(276, 40);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }

        private void CentrerFormulaire()
        {
            formCard.Left = (imagedefond.ClientSize.Width - formCard.Width) / 2;
            formCard.Top = (imagedefond.ClientSize.Height - formCard.Height) / 2;
        }

        #endregion

        private Label label4;
        private Button navInscription;
        private Button navAnimal;
        private Button navLogs;
        private Button nonprepare;
        private Button unajoutdentrepot;
        private Button navPreparees;
        private Button actifNonPrepareBtn;
        private Button navLivrees;
        private Button deconnexion;
        private Button livraison_;
        private Panel panel1;
        private Button button1;
        private Button navLivraison;
        private Button navCommandes;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button actifAnimalBtn;
        private Button button7;
        private Button button8;
        private Label label5;
        private Label label6;
        private Label label7;
        private Panel panel2;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button button9;
        private Button button10;
    }
}
