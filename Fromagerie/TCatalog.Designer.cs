namespace Fromagerie
{
    partial class TCatalog
    {
        
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Panel sidebar;
        private Panel yellowLine;
        private Panel mainPanel;
        private Panel catalogCard;
        private Panel separator;
        private Label logo;
        private Label logoTitle;
        private Label logoSubtitle;
        private Label catalogueLabel;
        private Label commandesLabel;
        private Label pageTitle;
        private Label pageSubtitle;
        private Label cardTitle;
        private Label roleBadgeLabel;
        private FlowLayoutPanel catalog;
        private Button navCatalogue;
        private Button navPanier;
        private Button btnPanier;
        private Button navAccueil;


        private void InitializeComponent()
        {
            sidebar = new Panel();
            logo = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            catalogueLabel = new Label();
            navAccueil = new Button();
            navCatalogue = new Button();
            commandesLabel = new Label();
            navPanier = new Button();
            yellowLine = new Panel();
            mainPanel = new Panel();
            pageTitle = new Label();
            pageSubtitle = new Label();
            roleBadgeLabel = new Label();
            catalogCard = new Panel();
            cardTitle = new Label();
            btnPanier = new Button();
            catalog = new FlowLayoutPanel();
            sidebar.SuspendLayout();
            mainPanel.SuspendLayout();
            catalogCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(catalogueLabel);
            sidebar.Controls.Add(navAccueil);
            sidebar.Controls.Add(navCatalogue);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Controls.Add(navPanier);
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(280, 850);
            sidebar.TabIndex = 0;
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
            logoTitle.Location = new Point(100, 17);
            logoTitle.Name = "logoTitle";
            logoTitle.Size = new Size(165, 48);
            logoTitle.TabIndex = 1;
            logoTitle.Text = "Eure-et-Loir\nFromage";
            // 
            // logoSubtitle
            // 
            logoSubtitle.BackColor = Color.Transparent;
            logoSubtitle.Font = new Font("Segoe UI", 9.5F);
            logoSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            logoSubtitle.Location = new Point(100, 68);
            logoSubtitle.Name = "logoSubtitle";
            logoSubtitle.Size = new Size(165, 22);
            logoSubtitle.TabIndex = 2;
            logoSubtitle.Text = "Boutique de fromages";
            // 
            // separator
            // 
            separator.BackColor = Color.FromArgb(120, 151, 99);
            separator.Location = new Point(20, 112);
            separator.Name = "separator";
            separator.Size = new Size(240, 1);
            separator.TabIndex = 3;
            // 
            // catalogueLabel
            // 
            catalogueLabel.BackColor = Color.Transparent;
            catalogueLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            catalogueLabel.ForeColor = Color.FromArgb(182, 206, 162);
            catalogueLabel.Location = new Point(22, 135);
            catalogueLabel.Name = "catalogueLabel";
            catalogueLabel.Size = new Size(230, 20);
            catalogueLabel.TabIndex = 4;
            catalogueLabel.Text = "BOUTIQUE";
            // 
            // navAccueil
            // 
            navAccueil.BackColor = Color.FromArgb(65, 103, 39);
            navAccueil.Cursor = Cursors.Hand;
            navAccueil.FlatAppearance.BorderSize = 0;
            navAccueil.FlatStyle = FlatStyle.Flat;
            navAccueil.Font = new Font("Segoe UI", 11.5F);
            navAccueil.ForeColor = Color.White;
            navAccueil.Location = new Point(16, 165);
            navAccueil.Name = "navAccueil";
            navAccueil.Padding = new Padding(14, 0, 0, 0);
            navAccueil.Size = new Size(248, 44);
            navAccueil.TabIndex = 5;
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
            navCatalogue.Location = new Point(16, 215);
            navCatalogue.Name = "navCatalogue";
            navCatalogue.Padding = new Padding(14, 0, 0, 0);
            navCatalogue.Size = new Size(248, 44);
            navCatalogue.TabIndex = 6;
            navCatalogue.Text = "🧀  Catalogue";
            navCatalogue.TextAlign = ContentAlignment.MiddleLeft;
            navCatalogue.UseVisualStyleBackColor = false;
            navCatalogue.Click += navCatalogue_Click;
            // 
            // commandesLabel
            // 
            commandesLabel.BackColor = Color.Transparent;
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(22, 285);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(230, 20);
            commandesLabel.TabIndex = 7;
            commandesLabel.Text = "COMMANDES";
            // 
            // navPanier
            // 
            navPanier.BackColor = Color.FromArgb(65, 103, 39);
            navPanier.Cursor = Cursors.Hand;
            navPanier.FlatAppearance.BorderSize = 0;
            navPanier.FlatStyle = FlatStyle.Flat;
            navPanier.Font = new Font("Segoe UI", 11.5F);
            navPanier.ForeColor = Color.White;
            navPanier.Location = new Point(16, 315);
            navPanier.Name = "navPanier";
            navPanier.Padding = new Padding(14, 0, 0, 0);
            navPanier.Size = new Size(248, 44);
            navPanier.TabIndex = 8;
            navPanier.Text = "\U0001f6d2  Mon panier";
            navPanier.TextAlign = ContentAlignment.MiddleLeft;
            navPanier.UseVisualStyleBackColor = false;
            navPanier.Click += BtnPanier_Click;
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
            mainPanel.Controls.Add(catalogCard);
            mainPanel.Location = new Point(286, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1050, 850);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += mainPanel_Paint;
            // 
            // pageTitle
            // 
            pageTitle.BackColor = Color.Transparent;
            pageTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            pageTitle.ForeColor = Color.FromArgb(24, 28, 22);
            pageTitle.Location = new Point(40, 30);
            pageTitle.Name = "pageTitle";
            pageTitle.Size = new Size(600, 48);
            pageTitle.TabIndex = 0;
            pageTitle.Text = "Catalogue des fromages";
            // 
            // pageSubtitle
            // 
            pageSubtitle.BackColor = Color.Transparent;
            pageSubtitle.Font = new Font("Segoe UI", 11.5F);
            pageSubtitle.ForeColor = Color.FromArgb(100, 110, 98);
            pageSubtitle.Location = new Point(43, 82);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(650, 28);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Découvrez nos fromages et sélectionnez vos produits préférés";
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
            // catalogCard
            // 
            catalogCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            catalogCard.BackColor = Color.White;
            catalogCard.BorderStyle = BorderStyle.FixedSingle;
            catalogCard.Controls.Add(cardTitle);
            catalogCard.Controls.Add(btnPanier);
            catalogCard.Controls.Add(catalog);
            catalogCard.Location = new Point(40, 135);
            catalogCard.Name = "catalogCard";
            catalogCard.Size = new Size(950, 675);
            catalogCard.TabIndex = 3;
            catalogCard.Paint += catalogCard_Paint;
            // 
            // cardTitle
            // 
            cardTitle.BackColor = Color.Transparent;
            cardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(24, 20);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(500, 32);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "🧀  Tous nos fromages";
            // 
            // btnPanier
            // 
            btnPanier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPanier.BackColor = Color.FromArgb(65, 103, 39);
            btnPanier.Cursor = Cursors.Hand;
            btnPanier.FlatAppearance.BorderSize = 0;
            btnPanier.FlatStyle = FlatStyle.Flat;
            btnPanier.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPanier.ForeColor = Color.White;
            btnPanier.Location = new Point(736, 17);
            btnPanier.Name = "btnPanier";
            btnPanier.Size = new Size(194, 40);
            btnPanier.TabIndex = 1;
            btnPanier.Text = "\U0001f6d2  Voir mon panier";
            btnPanier.UseVisualStyleBackColor = false;
            btnPanier.Click += BtnPanier_Click;
            // 
            // catalog
            // 
            catalog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            catalog.AutoScroll = true;
            catalog.BackColor = Color.White;
            catalog.Location = new Point(24, 79);
            catalog.Name = "catalog";
            catalog.Padding = new Padding(8);
            catalog.Size = new Size(896, 566);
            catalog.TabIndex = 2;
            catalog.Paint += catalog_Paint_2;
            // 
            // TCatalog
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
            Name = "TCatalog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Catalogue - Eure-et-Loir Fromage";
            sidebar.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            catalogCard.ResumeLayout(false);
            ResumeLayout(false);
        }



    }
}