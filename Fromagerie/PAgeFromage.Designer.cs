namespace Fromagerie
{
    partial class PAgeFromage
    {

        private System.ComponentModel.IContainer components = null;
        private Panel sidebar, yellowLine, mainPanel, detailCard, separator;
        private Label logo, logoTitle, logoSubtitle, boutiqueLabel, commandesLabel;
        private Label pageTitle, pageSubtitle, cardTitle, roleBadgeLabel;
        private Button navAccueil, navCatalogue, navPanier;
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
            yellowLine = new Panel();
            mainPanel = new Panel();
            detailCard = new Panel();
            separator = new Panel();
            logo = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            boutiqueLabel = new Label();
            commandesLabel = new Label();
            pageTitle = new Label();
            pageSubtitle = new Label();
            cardTitle = new Label();
            roleBadgeLabel = new Label();
            navAccueil = new Button();
            navCatalogue = new Button();
            navPanier = new Button();
            btnAjouterPanier = new Button();
            lblQuantite = new Label();
            quantite = new NumericUpDown();
            fromages = new Panel();

            SuspendLayout();
            sidebar.SuspendLayout();
            mainPanel.SuspendLayout();
            detailCard.SuspendLayout();

            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(boutiqueLabel);
            sidebar.Controls.Add(navAccueil);
            sidebar.Controls.Add(navCatalogue);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Controls.Add(navPanier);
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(280, 850);

            logo.BackColor = Color.FromArgb(232, 241, 211);
            logo.Font = new Font("Segoe UI Emoji", 30F);
            logo.Location = new Point(20, 22);
            logo.Size = new Size(68, 68);
            logo.Text = "🧀";
            logo.TextAlign = ContentAlignment.MiddleCenter;

            logoTitle.BackColor = Color.Transparent;
            logoTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            logoTitle.ForeColor = Color.White;
            logoTitle.Location = new Point(100, 17);
            logoTitle.Size = new Size(165, 48);
            logoTitle.Text = "Eure-et-Loir\nFromage";

            logoSubtitle.BackColor = Color.Transparent;
            logoSubtitle.Font = new Font("Segoe UI", 9.5F);
            logoSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            logoSubtitle.Location = new Point(100, 68);
            logoSubtitle.Size = new Size(165, 22);
            logoSubtitle.Text = "Boutique de fromages";

            separator.BackColor = Color.FromArgb(120, 151, 99);
            separator.Location = new Point(20, 112);
            separator.Size = new Size(240, 1);

            boutiqueLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            boutiqueLabel.ForeColor = Color.FromArgb(182, 206, 162);
            boutiqueLabel.Location = new Point(22, 135);
            boutiqueLabel.Size = new Size(230, 20);
            boutiqueLabel.Text = "BOUTIQUE";

            ConfigureNav(navAccueil, "⌂  Accueil", 165);
            ConfigureNav(navCatalogue, "🧀  Catalogue", 215);
            navCatalogue.BackColor = Color.White;
            navCatalogue.ForeColor = Color.FromArgb(49, 83, 29);
            navCatalogue.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);

            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(22, 285);
            commandesLabel.Size = new Size(230, 20);
            commandesLabel.Text = "COMMANDES";

            ConfigureNav(navPanier, "🛒  Mon panier", 315);

            yellowLine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Location = new Point(280, 0);
            yellowLine.Size = new Size(6, 850);

            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.Controls.Add(pageTitle);
            mainPanel.Controls.Add(pageSubtitle);
            mainPanel.Controls.Add(roleBadgeLabel);
            mainPanel.Controls.Add(detailCard);
            mainPanel.Location = new Point(286, 0);
            mainPanel.Size = new Size(1050, 850);

            pageTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            pageTitle.ForeColor = Color.FromArgb(24, 28, 22);
            pageTitle.Location = new Point(40, 30);
            pageTitle.Size = new Size(650, 48);
            pageTitle.Text = "Détail du fromage";

            pageSubtitle.Font = new Font("Segoe UI", 11.5F);
            pageSubtitle.ForeColor = Color.FromArgb(100, 110, 98);
            pageSubtitle.Location = new Point(43, 82);
            pageSubtitle.Size = new Size(680, 28);
            pageSubtitle.Text = "Consultez les informations et choisissez la quantité souhaitée";

            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.White;
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(820, 34);
            roleBadgeLabel.Size = new Size(170, 38);
            roleBadgeLabel.Text = "🧀  Nos produits";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;

            detailCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            detailCard.BackColor = Color.White;
            detailCard.BorderStyle = BorderStyle.FixedSingle;
            detailCard.Controls.Add(cardTitle);
            detailCard.Controls.Add(fromages);
            detailCard.Location = new Point(40, 135);
            detailCard.Size = new Size(950, 675);

            cardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(24, 20);
            cardTitle.Size = new Size(600, 32);
            cardTitle.Text = "🧀  Informations et sélection";

            fromages.BackColor = Color.White;
            fromages.Location = new Point(24, 70);
            fromages.Name = "fromages";
            fromages.Size = new Size(896, 575);
            fromages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lblQuantite.AutoSize = true;
            lblQuantite.Location = new Point(30, 245);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new Size(190, 25);
            lblQuantite.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblQuantite.ForeColor = Color.FromArgb(35, 42, 32);
            lblQuantite.Text = "Quantité souhaitée (kg) :";

            quantite.DecimalPlaces = 3;
            quantite.Increment = 0.250M;
            quantite.Minimum = 0.250M;
            quantite.Maximum = 20M;
            quantite.Value = 0.500M;
            quantite.Location = new Point(220, 240);
            quantite.Name = "quantite";
            quantite.Size = new Size(130, 30);
            quantite.Font = new Font("Segoe UI", 11F);

            btnAjouterPanier.BackColor = Color.FromArgb(65, 103, 39);
            btnAjouterPanier.Cursor = Cursors.Hand;
            btnAjouterPanier.FlatAppearance.BorderSize = 0;
            btnAjouterPanier.FlatStyle = FlatStyle.Flat;
            btnAjouterPanier.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAjouterPanier.ForeColor = Color.White;
            btnAjouterPanier.Location = new Point(30, 310);
            btnAjouterPanier.Name = "btnAjouterPanier";
            btnAjouterPanier.Size = new Size(190, 46);
            btnAjouterPanier.Text = "Ajouter au panier";
            btnAjouterPanier.UseVisualStyleBackColor = false;
            btnAjouterPanier.Click += BtnAjouterPanier_Click;

            fromages.Controls.Add(lblQuantite);
            fromages.Controls.Add(quantite);
            fromages.Controls.Add(btnAjouterPanier);

            AutoScaleDimensions = new SizeF(7F, 17F);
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

            detailCard.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            sidebar.ResumeLayout(false);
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

    }
}