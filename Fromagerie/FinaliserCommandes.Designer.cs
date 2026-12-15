namespace Fromagerie
{
    partial class FinaliserCommandes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }
        private Button pagevendeur;

        private Panel sidebar;
        private Panel yellowLine;
        private Panel separator;

        private Label logo;
        private Label logoTitle;
        private Label logoSubtitle;
        private Label comptesLabel;
        private Label gestionLabel;
        private Label commandesLabel;

        private Button navInscription;
        private Button navAnimal;
        private Button navLogs;
        private Button actifNonPrepareBtn;
        private Button navPreparees;
        private Button navLivraison;
        private Button navLivrees;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pagevendeur = new Button();
            sidebar = new Panel();
            button10 = new Button();
            unajoutdentrepot = new Button();
            ajoutproducteur = new Button();
            logo = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            comptesLabel = new Label();
            navInscription = new Button();
            gestionLabel = new Label();
            navAnimal = new Button();
            navLogs = new Button();
            commandesLabel = new Label();
            actifNonPrepareBtn = new Button();
            navPreparees = new Button();
            navLivraison = new Button();
            navLivrees = new Button();
            yellowLine = new Panel();
            actionCard = new Panel();
            button1 = new Button();
            NumeroCommande = new ComboBox();
            label3 = new Label();
            RoleVendeur = new ComboBox();
            label2 = new Label();
            actionTitle = new Label();
            tableCard = new Panel();
            dataGridView1 = new DataGridView();
            cardTitle = new Label();
            roleBadgeLabel = new Label();
            pageSubtitle = new Label();
            label1 = new Label();
            mainPanel = new Panel();
            pictureBox1 = new PictureBox();
            sidebar.SuspendLayout();
            actionCard.SuspendLayout();
            tableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pagevendeur
            // 
            pagevendeur.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pagevendeur.BackColor = Color.FromArgb(65, 103, 39);
            pagevendeur.Cursor = Cursors.Hand;
            pagevendeur.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            pagevendeur.FlatStyle = FlatStyle.Flat;
            pagevendeur.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            pagevendeur.ForeColor = Color.White;
            pagevendeur.Location = new Point(20, 844);
            pagevendeur.Name = "pagevendeur";
            pagevendeur.Size = new Size(276, 52);
            pagevendeur.TabIndex = 15;
            pagevendeur.Text = "←  Déconnexion";
            pagevendeur.UseVisualStyleBackColor = false;
            pagevendeur.Click += button2_Click;
            // 
            // sidebar
            // 
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(button10);
            sidebar.Controls.Add(unajoutdentrepot);
            sidebar.Controls.Add(ajoutproducteur);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(comptesLabel);
            sidebar.Controls.Add(navInscription);
            sidebar.Controls.Add(gestionLabel);
            sidebar.Controls.Add(navAnimal);
            sidebar.Controls.Add(navLogs);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Controls.Add(actifNonPrepareBtn);
            sidebar.Controls.Add(navPreparees);
            sidebar.Controls.Add(navLivraison);
            sidebar.Controls.Add(navLivrees);
            sidebar.Controls.Add(pagevendeur);
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(316, 916);
            sidebar.TabIndex = 0;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(65, 103, 39);
            button10.Cursor = Cursors.Hand;
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI", 11.5F);
            button10.ForeColor = Color.White;
            button10.Location = new Point(20, 337);
            button10.Name = "button10";
            button10.Padding = new Padding(14, 0, 0, 0);
            button10.RightToLeft = RightToLeft.No;
            button10.Size = new Size(276, 44);
            button10.TabIndex = 29;
            button10.Text = "🧀 Ajouter Fromage";
            button10.TextAlign = ContentAlignment.MiddleLeft;
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // unajoutdentrepot
            // 
            unajoutdentrepot.BackColor = Color.FromArgb(65, 103, 39);
            unajoutdentrepot.Cursor = Cursors.Hand;
            unajoutdentrepot.FlatAppearance.BorderSize = 0;
            unajoutdentrepot.FlatStyle = FlatStyle.Flat;
            unajoutdentrepot.Font = new Font("Segoe UI", 11.5F);
            unajoutdentrepot.ForeColor = Color.White;
            unajoutdentrepot.Location = new Point(20, 415);
            unajoutdentrepot.Name = "unajoutdentrepot";
            unajoutdentrepot.Padding = new Padding(14, 0, 0, 0);
            unajoutdentrepot.RightToLeft = RightToLeft.No;
            unajoutdentrepot.Size = new Size(276, 44);
            unajoutdentrepot.TabIndex = 23;
            unajoutdentrepot.Text = "🏢 Ajout entrepot";
            unajoutdentrepot.TextAlign = ContentAlignment.MiddleLeft;
            unajoutdentrepot.UseVisualStyleBackColor = false;
            unajoutdentrepot.Click += unajoutdentrepot_Click;
            // 
            // ajoutproducteur
            // 
            ajoutproducteur.BackColor = Color.FromArgb(65, 103, 39);
            ajoutproducteur.Cursor = Cursors.Hand;
            ajoutproducteur.FlatAppearance.BorderSize = 0;
            ajoutproducteur.FlatStyle = FlatStyle.Flat;
            ajoutproducteur.Font = new Font("Segoe UI", 11.5F);
            ajoutproducteur.ForeColor = Color.White;
            ajoutproducteur.Location = new Point(20, 376);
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
            logoTitle.Size = new Size(195, 65);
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
            logoSubtitle.Text = "Non préparé";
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
            // navInscription
            // 
            navInscription.BackColor = Color.FromArgb(65, 103, 39);
            navInscription.Cursor = Cursors.Hand;
            navInscription.FlatAppearance.BorderSize = 0;
            navInscription.FlatStyle = FlatStyle.Flat;
            navInscription.Font = new Font("Segoe UI", 11.5F);
            navInscription.ForeColor = Color.White;
            navInscription.Location = new Point(20, 160);
            navInscription.Name = "navInscription";
            navInscription.Padding = new Padding(14, 0, 0, 0);
            navInscription.Size = new Size(276, 44);
            navInscription.TabIndex = 5;
            navInscription.Text = "👤+  Inscription utilisateur";
            navInscription.TextAlign = ContentAlignment.MiddleLeft;
            navInscription.UseVisualStyleBackColor = false;
            navInscription.Click += navInscription_Click;
            // 
            // gestionLabel
            // 
            gestionLabel.BackColor = Color.Transparent;
            gestionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gestionLabel.ForeColor = Color.FromArgb(182, 206, 162);
            gestionLabel.Location = new Point(22, 224);
            gestionLabel.Name = "gestionLabel";
            gestionLabel.Size = new Size(260, 20);
            gestionLabel.TabIndex = 6;
            gestionLabel.Text = "GESTION";
            // 
            // navAnimal
            // 
            navAnimal.BackColor = Color.FromArgb(65, 103, 39);
            navAnimal.Cursor = Cursors.Hand;
            navAnimal.FlatAppearance.BorderSize = 0;
            navAnimal.FlatStyle = FlatStyle.Flat;
            navAnimal.Font = new Font("Segoe UI", 11.5F);
            navAnimal.ForeColor = Color.White;
            navAnimal.Location = new Point(20, 257);
            navAnimal.Name = "navAnimal";
            navAnimal.Padding = new Padding(14, 0, 0, 0);
            navAnimal.Size = new Size(276, 44);
            navAnimal.TabIndex = 8;
            navAnimal.Text = "🐄  Ajouter Animal";
            navAnimal.TextAlign = ContentAlignment.MiddleLeft;
            navAnimal.UseVisualStyleBackColor = false;
            navAnimal.Click += navAnimal_Click;
            // 
            // navLogs
            // 
            navLogs.BackColor = Color.FromArgb(65, 103, 39);
            navLogs.Cursor = Cursors.Hand;
            navLogs.FlatAppearance.BorderSize = 0;
            navLogs.FlatStyle = FlatStyle.Flat;
            navLogs.Font = new Font("Segoe UI", 11.5F);
            navLogs.ForeColor = Color.White;
            navLogs.Location = new Point(20, 297);
            navLogs.Name = "navLogs";
            navLogs.Padding = new Padding(14, 0, 0, 0);
            navLogs.Size = new Size(276, 44);
            navLogs.TabIndex = 9;
            navLogs.Text = "📄  Afficher les logs";
            navLogs.TextAlign = ContentAlignment.MiddleLeft;
            navLogs.UseVisualStyleBackColor = false;
            navLogs.Click += navLogs_Click;
            // 
            // commandesLabel
            // 
            commandesLabel.BackColor = Color.Transparent;
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(20, 475);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(260, 20);
            commandesLabel.TabIndex = 10;
            commandesLabel.Text = "COMMANDES";
            // 
            // actifNonPrepareBtn
            // 
            actifNonPrepareBtn.BackColor = Color.White;
            actifNonPrepareBtn.Cursor = Cursors.Hand;
            actifNonPrepareBtn.FlatAppearance.BorderSize = 0;
            actifNonPrepareBtn.FlatStyle = FlatStyle.Flat;
            actifNonPrepareBtn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            actifNonPrepareBtn.ForeColor = Color.FromArgb(49, 83, 29);
            actifNonPrepareBtn.Location = new Point(20, 518);
            actifNonPrepareBtn.Name = "actifNonPrepareBtn";
            actifNonPrepareBtn.Padding = new Padding(14, 0, 0, 0);
            actifNonPrepareBtn.Size = new Size(276, 46);
            actifNonPrepareBtn.TabIndex = 11;
            actifNonPrepareBtn.Text = "⏳  Non préparé";
            actifNonPrepareBtn.TextAlign = ContentAlignment.MiddleLeft;
            actifNonPrepareBtn.UseVisualStyleBackColor = false;
            actifNonPrepareBtn.Click += actifNonPrepareBtn_Click;
            // 
            // navPreparees
            // 
            navPreparees.BackColor = Color.FromArgb(65, 103, 39);
            navPreparees.Cursor = Cursors.Hand;
            navPreparees.FlatAppearance.BorderSize = 0;
            navPreparees.FlatStyle = FlatStyle.Flat;
            navPreparees.Font = new Font("Segoe UI", 11.5F);
            navPreparees.ForeColor = Color.White;
            navPreparees.Location = new Point(20, 570);
            navPreparees.Name = "navPreparees";
            navPreparees.Padding = new Padding(14, 0, 0, 0);
            navPreparees.Size = new Size(276, 44);
            navPreparees.TabIndex = 12;
            navPreparees.Text = "📦  Préparé";
            navPreparees.TextAlign = ContentAlignment.MiddleLeft;
            navPreparees.UseVisualStyleBackColor = false;
            navPreparees.Click += navPreparees_Click;
            // 
            // navLivraison
            // 
            navLivraison.BackColor = Color.FromArgb(65, 103, 39);
            navLivraison.Cursor = Cursors.Hand;
            navLivraison.FlatAppearance.BorderSize = 0;
            navLivraison.FlatStyle = FlatStyle.Flat;
            navLivraison.Font = new Font("Segoe UI", 11.5F);
            navLivraison.ForeColor = Color.White;
            navLivraison.Location = new Point(20, 612);
            navLivraison.Name = "navLivraison";
            navLivraison.Padding = new Padding(14, 0, 0, 0);
            navLivraison.Size = new Size(276, 44);
            navLivraison.TabIndex = 13;
            navLivraison.Text = "🚚  En cours de livraison";
            navLivraison.TextAlign = ContentAlignment.MiddleLeft;
            navLivraison.UseVisualStyleBackColor = false;
            navLivraison.Click += navLivraison_Click;
            // 
            // navLivrees
            // 
            navLivrees.BackColor = Color.FromArgb(65, 103, 39);
            navLivrees.Cursor = Cursors.Hand;
            navLivrees.FlatAppearance.BorderSize = 0;
            navLivrees.FlatStyle = FlatStyle.Flat;
            navLivrees.Font = new Font("Segoe UI", 11.5F);
            navLivrees.ForeColor = Color.White;
            navLivrees.Location = new Point(20, 662);
            navLivrees.Name = "navLivrees";
            navLivrees.Padding = new Padding(14, 0, 0, 0);
            navLivrees.Size = new Size(276, 44);
            navLivrees.TabIndex = 14;
            navLivrees.Text = "✔  Commandes livrées";
            navLivrees.TextAlign = ContentAlignment.MiddleLeft;
            navLivrees.UseVisualStyleBackColor = false;
            navLivrees.Click += navLivrees_Click;
            // 
            // yellowLine
            // 
            yellowLine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Location = new Point(316, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 916);
            yellowLine.TabIndex = 1;
            // 
            // actionCard
            // 
            actionCard.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            actionCard.BackColor = Color.White;
            actionCard.BorderStyle = BorderStyle.FixedSingle;
            actionCard.Controls.Add(actionTitle);
            actionCard.Controls.Add(label2);
            actionCard.Controls.Add(RoleVendeur);
            actionCard.Controls.Add(label3);
            actionCard.Controls.Add(NumeroCommande);
            actionCard.Controls.Add(button1);
            actionCard.Location = new Point(35, 714);
            actionCard.Name = "actionCard";
            actionCard.Size = new Size(1098, 165);
            actionCard.TabIndex = 4;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(92, 134, 48);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(844, 82);
            button1.Name = "button1";
            button1.Size = new Size(230, 46);
            button1.TabIndex = 6;
            button1.Text = "✔  Finaliser Commande";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // NumeroCommande
            // 
            NumeroCommande.BackColor = Color.LightGray;
            NumeroCommande.DropDownStyle = ComboBoxStyle.DropDownList;
            NumeroCommande.FlatStyle = FlatStyle.Flat;
            NumeroCommande.Font = new Font("Segoe UI", 10.5F);
            NumeroCommande.ForeColor = Color.FromArgb(35, 42, 32);
            NumeroCommande.FormattingEnabled = true;
            NumeroCommande.Location = new Point(304, 98);
            NumeroCommande.Name = "NumeroCommande";
            NumeroCommande.Size = new Size(210, 27);
            NumeroCommande.TabIndex = 5;
            NumeroCommande.SelectedIndexChanged += NumeroCommande_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(35, 42, 32);
            label3.Location = new Point(304, 72);
            label3.Name = "label3";
            label3.Size = new Size(230, 22);
            label3.TabIndex = 4;
            label3.Text = "Numéro de la Commande";
            // 
            // RoleVendeur
            // 
            RoleVendeur.BackColor = Color.LightGray;
            RoleVendeur.DropDownStyle = ComboBoxStyle.DropDownList;
            RoleVendeur.FlatStyle = FlatStyle.Flat;
            RoleVendeur.Font = new Font("Segoe UI", 10.5F);
            RoleVendeur.ForeColor = Color.FromArgb(35, 42, 32);
            RoleVendeur.FormattingEnabled = true;
            RoleVendeur.Location = new Point(24, 98);
            RoleVendeur.Name = "RoleVendeur";
            RoleVendeur.Size = new Size(250, 27);
            RoleVendeur.TabIndex = 3;
            RoleVendeur.SelectedIndexChanged += RoleVendeur_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(35, 42, 32);
            label2.Location = new Point(24, 72);
            label2.Name = "label2";
            label2.Size = new Size(220, 22);
            label2.TabIndex = 2;
            label2.Text = "Vendeur";
            // 
            // actionTitle
            // 
            actionTitle.BackColor = Color.Transparent;
            actionTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            actionTitle.ForeColor = Color.FromArgb(24, 28, 22);
            actionTitle.Location = new Point(24, 16);
            actionTitle.Name = "actionTitle";
            actionTitle.Size = new Size(460, 24);
            actionTitle.TabIndex = 0;
            actionTitle.Text = "Finaliser une commande";
            // 
            // tableCard
            // 
            tableCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableCard.BackColor = Color.White;
            tableCard.BorderStyle = BorderStyle.FixedSingle;
            tableCard.Controls.Add(cardTitle);
            tableCard.Controls.Add(dataGridView1);
            tableCard.Location = new Point(35, 210);
            tableCard.Name = "tableCard";
            tableCard.Size = new Size(1098, 496);
            tableCard.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle4.BackColor = Color.FromArgb(250, 251, 249);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(241, 245, 238);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(49, 83, 29);
            dataGridViewCellStyle5.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(241, 245, 238);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(49, 83, 29);
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView1.ColumnHeadersHeight = 42;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(35, 42, 32);
            dataGridViewCellStyle6.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(232, 241, 211);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(24, 28, 22);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(234, 238, 231);
            dataGridView1.Location = new Point(24, 76);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1050, 396);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // cardTitle
            // 
            cardTitle.BackColor = Color.Transparent;
            cardTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(24, 18);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(490, 36);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "⏳  Tableau des commandes non préparées";
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.White;
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(970, 30);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(172, 38);
            roleBadgeLabel.TabIndex = 2;
            roleBadgeLabel.Text = "🏪  Vendeur";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pageSubtitle
            // 
            pageSubtitle.BackColor = Color.Transparent;
            pageSubtitle.Font = new Font("Segoe UI", 11F);
            pageSubtitle.ForeColor = Color.FromArgb(100, 110, 98);
            pageSubtitle.Location = new Point(44, 76);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(680, 24);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Consultez les commandes en statut Commandée et passez-les en préparation";
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(24, 28, 22);
            label1.Location = new Point(44, 13);
            label1.Name = "label1";
            label1.Size = new Size(620, 55);
            label1.TabIndex = 0;
            label1.Text = "Commandes non préparées";
            label1.Click += label1_Click;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.BackgroundImage = Properties.Resources.fromage;
            mainPanel.BackgroundImageLayout = ImageLayout.Zoom;
            mainPanel.Controls.Add(pictureBox1);
            mainPanel.Controls.Add(label1);
            mainPanel.Controls.Add(pageSubtitle);
            mainPanel.Controls.Add(roleBadgeLabel);
            mainPanel.Controls.Add(tableCard);
            mainPanel.Controls.Add(actionCard);
            mainPanel.Location = new Point(322, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1176, 916);
            mainPanel.TabIndex = 2;
            mainPanel.Paint += mainPanel_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = Properties.Resources.brandlogo;
            pictureBox1.Location = new Point(693, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(155, 161);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // FinaliserCommandes
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 251, 249);
            BackgroundImage = Properties.Resources.fromage;
            ClientSize = new Size(1498, 916);
            Controls.Add(mainPanel);
            Controls.Add(yellowLine);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1100, 750);
            Name = "FinaliserCommandes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FinaliserCommandes";
            Load += FinaliserCommandes_Load_1;
            sidebar.ResumeLayout(false);
            actionCard.ResumeLayout(false);
            tableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button ajoutproducteur;
        private Button unajoutdentrepot;
        private Button button10;
        private Panel actionCard;
        private Label actionTitle;
        private Label label2;
        private ComboBox RoleVendeur;
        private Label label3;
        private ComboBox NumeroCommande;
        private Button button1;
        private Panel tableCard;
        private Label cardTitle;
        private DataGridView dataGridView1;
        private Label roleBadgeLabel;
        private Label pageSubtitle;
        private Label label1;
        private Panel mainPanel;
        private PictureBox pictureBox1;
    }
}