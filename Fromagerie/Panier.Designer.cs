namespace Fromagerie
{
    partial class Panier
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebar, yellowLine, mainPanel, cartCard, separator;
        private Label logo, logoTitle, logoSubtitle, boutiqueLabel, commandesLabel;
        private Label pageTitle, pageSubtitle, cardTitle, roleBadgeLabel;
        private FlowLayoutPanel cmdPanier;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;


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
            button1 = new Button();
            navPanier = new Button();
            navAccueil = new Button();
            logo = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            boutiqueLabel = new Label();
            commandesLabel = new Label();
            yellowLine = new Panel();
            mainPanel = new Panel();
            btnPanier = new Button();
            pageTitle = new Label();
            pageSubtitle = new Label();
            roleBadgeLabel = new Label();
            cartCard = new Panel();
            cardTitle = new Label();
            cmdPanier = new FlowLayoutPanel();
            sidebar.SuspendLayout();
            mainPanel.SuspendLayout();
            cartCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(button1);
            sidebar.Controls.Add(navPanier);
            sidebar.Controls.Add(navAccueil);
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
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(49, 83, 29);
            button1.Location = new Point(12, 325);
            button1.Name = "button1";
            button1.Padding = new Padding(14, 0, 0, 0);
            button1.Size = new Size(248, 44);
            button1.TabIndex = 12;
            button1.Text = "\U0001f6d2  Mon panier";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            // 
            // navPanier
            // 
            navPanier.BackColor = Color.FromArgb(65, 103, 39);
            navPanier.Cursor = Cursors.Hand;
            navPanier.FlatAppearance.BorderSize = 0;
            navPanier.FlatStyle = FlatStyle.Flat;
            navPanier.Font = new Font("Segoe UI", 11.5F);
            navPanier.ForeColor = Color.White;
            navPanier.Location = new Point(12, 208);
            navPanier.Name = "navPanier";
            navPanier.Padding = new Padding(14, 0, 0, 0);
            navPanier.Size = new Size(248, 44);
            navPanier.TabIndex = 11;
            navPanier.Text = "🧀  Catalogue";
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
            navAccueil.Location = new Point(12, 158);
            navAccueil.Name = "navAccueil";
            navAccueil.Padding = new Padding(14, 0, 0, 0);
            navAccueil.Size = new Size(248, 44);
            navAccueil.TabIndex = 8;
            navAccueil.Text = "⌂  Accueil";
            navAccueil.TextAlign = ContentAlignment.MiddleLeft;
            navAccueil.UseVisualStyleBackColor = false;
            navAccueil.Click += navAccueil_Click;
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
            mainPanel.Controls.Add(btnPanier);
            mainPanel.Controls.Add(pageTitle);
            mainPanel.Controls.Add(pageSubtitle);
            mainPanel.Controls.Add(roleBadgeLabel);
            mainPanel.Controls.Add(cartCard);
            mainPanel.Location = new Point(286, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1050, 850);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += mainPanel_Paint;
            // 
            // btnPanier
            // 
            btnPanier.Anchor = AnchorStyles.None;
            btnPanier.BackColor = Color.FromArgb(65, 103, 39);
            btnPanier.Cursor = Cursors.Hand;
            btnPanier.FlatAppearance.BorderSize = 0;
            btnPanier.FlatStyle = FlatStyle.Flat;
            btnPanier.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPanier.ForeColor = Color.White;
            btnPanier.Location = new Point(441, 777);
            btnPanier.Name = "btnPanier";
            btnPanier.Size = new Size(183, 44);
            btnPanier.TabIndex = 4;
            btnPanier.Text = "✅ Valider Commande";
            btnPanier.UseVisualStyleBackColor = false;
            btnPanier.Click += btnPanier_Click;
            // 
            // pageTitle
            // 
            pageTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            pageTitle.ForeColor = Color.FromArgb(24, 28, 22);
            pageTitle.Location = new Point(40, 30);
            pageTitle.Name = "pageTitle";
            pageTitle.Size = new Size(600, 48);
            pageTitle.TabIndex = 0;
            pageTitle.Text = "Mon panier";
            // 
            // pageSubtitle
            // 
            pageSubtitle.Font = new Font("Segoe UI", 11.5F);
            pageSubtitle.ForeColor = Color.FromArgb(100, 110, 98);
            pageSubtitle.Location = new Point(43, 82);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(680, 28);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Modifiez les quantités et consultez le montant de votre commande";
            pageSubtitle.Click += pageSubtitle_Click;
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
            roleBadgeLabel.Text = "\U0001f6d2  Votre sélection";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cartCard
            // 
            cartCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cartCard.BackColor = Color.White;
            cartCard.BorderStyle = BorderStyle.FixedSingle;
            cartCard.Controls.Add(cardTitle);
            cartCard.Controls.Add(cmdPanier);
            cartCard.Location = new Point(40, 135);
            cartCard.Name = "cartCard";
            cartCard.Size = new Size(950, 616);
            cartCard.TabIndex = 3;
            // 
            // cardTitle
            // 
            cardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(24, 20);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(600, 32);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "📦  Articles sélectionnés";
            // 
            // cmdPanier
            // 
            cmdPanier.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cmdPanier.AutoScroll = true;
            cmdPanier.BackColor = Color.White;
            cmdPanier.FlowDirection = FlowDirection.TopDown;
            cmdPanier.Location = new Point(24, 71);
            cmdPanier.Name = "cmdPanier";
            cmdPanier.Padding = new Padding(8);
            cmdPanier.Size = new Size(896, 515);
            cmdPanier.TabIndex = 1;
            cmdPanier.WrapContents = false;
            cmdPanier.Paint += cmdPanier_Paint;
            // 
            // Panier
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
            Name = "Panier";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panier - Eure-et-Loir Fromage";
            sidebar.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            cartCard.ResumeLayout(false);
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
        private Button button1;
        private Button navPanier;
        private Button btnPanier;
    }
}