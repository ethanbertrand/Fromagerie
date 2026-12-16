namespace Fromagerie
{
    partial class PAgeFromage
    {

        private System.ComponentModel.IContainer components = null;
        private Panel sidebar, yellowLine, mainPanel, detailCard, separator;
        private Label logo, logoTitle, logoSubtitle, boutiqueLabel, commandesLabel;
        private Label pageTitle, pageSubtitle, cardTitle, roleBadgeLabel;
        private Button btnAjouterPanier;
        private Label lblQuantite;
        private NumericUpDown quantite;
        private Panel fromages;
        //private FlowLayoutPanel fromages;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }



        private void InitializeComponent()
        {
            sidebar = new Panel();
            navPanier = new Button();
            navAccueil = new Button();
            navCatalogue = new Button();
            logo = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            boutiqueLabel = new Label();
            commandesLabel = new Label();
            yellowLine = new Panel();
            mainPanel = new Panel();
            pageTitle = new Label();
            pageSubtitle = new Label();
            roleBadgeLabel = new Label();
            detailCard = new Panel();
            cardTitle = new Label();
            fromages = new Panel();
            lblQuantite = new Label();
            quantite = new NumericUpDown();
            btnAjouterPanier = new Button();
            sidebar.SuspendLayout();
            mainPanel.SuspendLayout();
            detailCard.SuspendLayout();
            fromages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)quantite).BeginInit();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(navPanier);
            sidebar.Controls.Add(navAccueil);
            sidebar.Controls.Add(navCatalogue);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(boutiqueLabel);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(280, 850);
            sidebar.TabIndex = 2;
            // 
            // navPanier
            // 
            navPanier.BackColor = Color.FromArgb(65, 103, 39);
            navPanier.Cursor = Cursors.Hand;
            navPanier.FlatAppearance.BorderSize = 0;
            navPanier.FlatStyle = FlatStyle.Flat;
            navPanier.Font = new Font("Segoe UI", 11.5F);
            navPanier.ForeColor = Color.White;
            navPanier.Location = new Point(17, 308);
            navPanier.Name = "navPanier";
            navPanier.Padding = new Padding(14, 0, 0, 0);
            navPanier.Size = new Size(248, 44);
            navPanier.TabIndex = 10;
            navPanier.Text = "\U0001f6d2  Mon panier";
            navPanier.TextAlign = ContentAlignment.MiddleLeft;
            navPanier.UseVisualStyleBackColor = false;
            navPanier.Click += navPanier_Click;
            // 
            // navAccueil
            // 
            navAccueil.BackColor = Color.FromArgb(65, 103, 39);
            navAccueil.Cursor = Cursors.Hand;
            navAccueil.FlatAppearance.BorderSize = 0;
            navAccueil.FlatStyle = FlatStyle.Flat;
            navAccueil.Font = new Font("Segoe UI", 11.5F);
            navAccueil.ForeColor = Color.White;
            navAccueil.Location = new Point(12, 169);
            navAccueil.Name = "navAccueil";
            navAccueil.Padding = new Padding(14, 0, 0, 0);
            navAccueil.Size = new Size(248, 44);
            navAccueil.TabIndex = 8;
            navAccueil.Text = "⌂  Accueil";
            navAccueil.TextAlign = ContentAlignment.MiddleLeft;
            navAccueil.UseVisualStyleBackColor = false;
            navAccueil.Click += navAccueil_Click;
            // 
            // navCatalogue
            // 
            navCatalogue.BackColor = Color.White;
            navCatalogue.Cursor = Cursors.Hand;
            navCatalogue.FlatAppearance.BorderSize = 0;
            navCatalogue.FlatStyle = FlatStyle.Flat;
            navCatalogue.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            navCatalogue.ForeColor = Color.FromArgb(49, 83, 29);
            navCatalogue.Location = new Point(12, 219);
            navCatalogue.Name = "navCatalogue";
            navCatalogue.Padding = new Padding(14, 0, 0, 0);
            navCatalogue.Size = new Size(248, 44);
            navCatalogue.TabIndex = 9;
            navCatalogue.Text = "🧀  Catalogue";
            navCatalogue.TextAlign = ContentAlignment.MiddleLeft;
            navCatalogue.UseVisualStyleBackColor = false;
            navCatalogue.Click += navCatalogue_Click;
            // 
            // logo
            // 
            logo.BackColor = Color.FromArgb(232, 241, 211);
            logo.Font = new Font("Segoe UI Emoji", 30F);
            logo.Location = new Point(20, 22);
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
            logoTitle.Location = new Point(100, 9);
            logoTitle.Name = "logoTitle";
            logoTitle.Size = new Size(165, 69);
            logoTitle.TabIndex = 1;
            logoTitle.Text = "Eure-et-Loir\nFromage";
            // 
            // logoSubtitle
            // 
            logoSubtitle.BackColor = Color.Transparent;
            logoSubtitle.Font = new Font("Segoe UI", 9.5F);
            logoSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            logoSubtitle.Location = new Point(100, 78);
            logoSubtitle.Name = "logoSubtitle";
            logoSubtitle.Size = new Size(165, 22);
            logoSubtitle.TabIndex = 2;
            logoSubtitle.Text = "Boutique de fromages";
            logoSubtitle.Click += logoSubtitle_Click;
            // 
            // separator
            // 
            separator.BackColor = Color.FromArgb(120, 151, 99);
            separator.Location = new Point(20, 112);
            separator.Name = "separator";
            separator.Size = new Size(240, 1);
            separator.TabIndex = 3;
            // 
            // boutiqueLabel
            // 
            boutiqueLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            boutiqueLabel.ForeColor = Color.FromArgb(182, 206, 162);
            boutiqueLabel.Location = new Point(22, 135);
            boutiqueLabel.Name = "boutiqueLabel";
            boutiqueLabel.Size = new Size(230, 20);
            boutiqueLabel.TabIndex = 4;
            boutiqueLabel.Text = "BOUTIQUE";
            // 
            // commandesLabel
            // 
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(22, 285);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(230, 20);
            commandesLabel.TabIndex = 7;
            commandesLabel.Text = "COMMANDES";
            // 
            // yellowLine
            // 
            yellowLine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Location = new Point(280, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 850);
            yellowLine.TabIndex = 1;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.BackgroundImage = Properties.Resources.fromage;
            mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            mainPanel.Controls.Add(pageTitle);
            mainPanel.Controls.Add(pageSubtitle);
            mainPanel.Controls.Add(roleBadgeLabel);
            mainPanel.Controls.Add(detailCard);
            mainPanel.Location = new Point(286, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1050, 850);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += mainPanel_Paint;
            // 
            // pageTitle
            // 
            pageTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            pageTitle.ForeColor = Color.FromArgb(24, 28, 22);
            pageTitle.Location = new Point(40, 30);
            pageTitle.Name = "pageTitle";
            pageTitle.Size = new Size(650, 48);
            pageTitle.TabIndex = 0;
            pageTitle.Text = "Détail du fromage";
            pageTitle.Click += pageTitle_Click;
            // 
            // pageSubtitle
            // 
            pageSubtitle.Font = new Font("Segoe UI", 11.5F);
            pageSubtitle.ForeColor = Color.FromArgb(100, 110, 98);
            pageSubtitle.Location = new Point(43, 82);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(680, 28);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Consultez les informations et choisissez la quantité souhaitée";
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.White;
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(820, 34);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(170, 38);
            roleBadgeLabel.TabIndex = 2;
            roleBadgeLabel.Text = "🧀  Nos produits";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // detailCard
            // 
            detailCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            detailCard.BackColor = Color.White;
            detailCard.BorderStyle = BorderStyle.FixedSingle;
            detailCard.Controls.Add(cardTitle);
            detailCard.Controls.Add(fromages);
            detailCard.Location = new Point(40, 135);
            detailCard.Name = "detailCard";
            detailCard.Size = new Size(950, 675);
            detailCard.TabIndex = 3;
            // 
            // cardTitle
            // 
            cardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(24, 20);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(600, 32);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "🧀  Informations et sélection";
            // 
            // fromages
            // 
            fromages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            fromages.BackColor = Color.White;
            fromages.Controls.Add(lblQuantite);
            fromages.Controls.Add(quantite);
            fromages.Controls.Add(btnAjouterPanier);
            fromages.Location = new Point(24, 70);
            fromages.Name = "fromages";
            fromages.Size = new Size(896, 575);
            fromages.TabIndex = 1;
            fromages.Paint += fromages_Paint_1;
            // 
            // lblQuantite
            // 
            lblQuantite.AutoSize = true;
            lblQuantite.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblQuantite.ForeColor = Color.FromArgb(35, 42, 32);
            lblQuantite.Location = new Point(30, 245);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new Size(225, 25);
            lblQuantite.TabIndex = 0;
            lblQuantite.Text = "Quantité souhaitée (kg) :";
            // 
            // quantite
            // 
            quantite.DecimalPlaces = 3;
            quantite.Font = new Font("Segoe UI", 11F);
            quantite.Increment = new decimal(new int[] { 250, 0, 0, 196608 });
            quantite.Location = new Point(274, 245);
            quantite.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            quantite.Minimum = new decimal(new int[] { 250, 0, 0, 196608 });
            quantite.Name = "quantite";
            quantite.Size = new Size(130, 32);
            quantite.TabIndex = 1;
            quantite.Value = new decimal(new int[] { 500, 0, 0, 196608 });
            // 
            // btnAjouterPanier
            // 
            btnAjouterPanier.BackColor = Color.FromArgb(65, 103, 39);
            btnAjouterPanier.Cursor = Cursors.Hand;
            btnAjouterPanier.FlatAppearance.BorderSize = 0;
            btnAjouterPanier.FlatStyle = FlatStyle.Flat;
            btnAjouterPanier.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAjouterPanier.ForeColor = Color.White;
            btnAjouterPanier.Location = new Point(30, 310);
            btnAjouterPanier.Name = "btnAjouterPanier";
            btnAjouterPanier.Size = new Size(190, 46);
            btnAjouterPanier.TabIndex = 2;
            btnAjouterPanier.Text = "Ajouter au panier";
            btnAjouterPanier.UseVisualStyleBackColor = false;
            btnAjouterPanier.Click += BtnAjouterPanier_Click;
            // 
            // PAgeFromage
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1336, 850);
            Controls.Add(mainPanel);
            Controls.Add(yellowLine);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1050, 700);
            Name = "PAgeFromage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Détail du fromage - Eure-et-Loir Fromage";
            sidebar.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            detailCard.ResumeLayout(false);
            fromages.ResumeLayout(false);
            fromages.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)quantite).EndInit();
            ResumeLayout(false);

        }

        private void ConfigureNav(Button button, string caption, int top)
        {
            button.BackColor = Color.FromArgb(65, 103, 39);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 11.5F);
            button.ForeColor = Color.White;
            button.Location = new Point(16, top);
            button.Padding = new Padding(14, 0, 0, 0);
            button.Size = new Size(248, 44);
            button.Text = caption;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;
        }

        private Button navAccueil;
        private Button navCatalogue;
        private Button navPanier;
    }
}