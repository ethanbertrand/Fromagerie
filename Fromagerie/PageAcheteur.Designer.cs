namespace Fromagerie
{
    partial class PageAjoutCommande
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

        private Panel headerPanel;
        private Panel yellowLine;
        private Panel welcomeCard;
        private Panel cardHistoire;
        private Panel cardLivraison;
        private Panel cardLivrees;
        private Panel accentHistoire;
        private Panel accentLivraison;
        private Panel accentLivrees;

        private Label logo;
        private Label brandTitle;
        private Label brandSubtitle;
        private Label roleBadgeLabel;
        private Label labelBienvenue;
        private Label label2;
        private Label histTitle;
        private Label histDesc;
        private Label livTitle;
        private Label livDesc;
        private Label livreesTitle;
        private Label livreesDesc;

        private Button button1;
        private Button livraison;
        private Button livrer;
        private Button btnDeconnexion;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PageAjoutCommande));
            headerPanel = new Panel();
            logo = new Label();
            brandTitle = new Label();
            brandSubtitle = new Label();
            btnDeconnexion = new Button();
            yellowLine = new Panel();
            welcomeCard = new Panel();
            labelBienvenue = new Label();
            label2 = new Label();
            roleBadgeLabel = new Label();
            cardHistoire = new Panel();
            accentHistoire = new Panel();
            histTitle = new Label();
            histDesc = new Label();
            button1 = new Button();
            cardLivraison = new Panel();
            accentLivraison = new Panel();
            livTitle = new Label();
            livDesc = new Label();
            livraison = new Button();
            cardLivrees = new Panel();
            accentLivrees = new Panel();
            livreesTitle = new Label();
            livreesDesc = new Label();
            livrer = new Button();
            headerPanel.SuspendLayout();
            welcomeCard.SuspendLayout();
            cardHistoire.SuspendLayout();
            cardLivraison.SuspendLayout();
            cardLivrees.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(65, 103, 39);
            headerPanel.Controls.Add(logo);
            headerPanel.Controls.Add(brandTitle);
            headerPanel.Controls.Add(brandSubtitle);
            headerPanel.Controls.Add(btnDeconnexion);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1280, 100);
            headerPanel.TabIndex = 0;
            // 
            // logo
            // 
            logo.BackColor = Color.FromArgb(232, 241, 211);
            logo.Font = new Font("Segoe UI Emoji", 28F);
            logo.Location = new Point(44, 18);
            logo.Name = "logo";
            logo.Size = new Size(64, 64);
            logo.TabIndex = 0;
            logo.Text = "🧀";
            logo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // brandTitle
            // 
            brandTitle.BackColor = Color.Transparent;
            brandTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            brandTitle.ForeColor = Color.White;
            brandTitle.Location = new Point(124, 16);
            brandTitle.Name = "brandTitle";
            brandTitle.Size = new Size(520, 38);
            brandTitle.TabIndex = 1;
            brandTitle.Text = "Eure-et-Loir Fromage";
            // 
            // brandSubtitle
            // 
            brandSubtitle.BackColor = Color.Transparent;
            brandSubtitle.Font = new Font("Segoe UI", 10.5F);
            brandSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            brandSubtitle.Location = new Point(124, 56);
            brandSubtitle.Name = "brandSubtitle";
            brandSubtitle.Size = new Size(520, 24);
            brandSubtitle.TabIndex = 2;
            brandSubtitle.Text = "Espace client";
            // 
            // btnDeconnexion
            // 
            btnDeconnexion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeconnexion.BackColor = Color.FromArgb(65, 103, 39);
            btnDeconnexion.Cursor = Cursors.Hand;
            btnDeconnexion.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            btnDeconnexion.FlatStyle = FlatStyle.Flat;
            btnDeconnexion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeconnexion.ForeColor = Color.White;
            btnDeconnexion.Location = new Point(1060, 28);
            btnDeconnexion.Name = "btnDeconnexion";
            btnDeconnexion.Size = new Size(176, 44);
            btnDeconnexion.TabIndex = 3;
            btnDeconnexion.Text = "←  Déconnexion";
            btnDeconnexion.UseVisualStyleBackColor = false;
            btnDeconnexion.Click += button1_Click_1;
            // 
            // yellowLine
            // 
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Dock = DockStyle.Top;
            yellowLine.Location = new Point(0, 100);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(1280, 6);
            yellowLine.TabIndex = 1;
            // 
            // welcomeCard
            // 
            welcomeCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            welcomeCard.BackColor = Color.White;
            welcomeCard.BorderStyle = BorderStyle.FixedSingle;
            welcomeCard.Controls.Add(labelBienvenue);
            welcomeCard.Controls.Add(label2);
            welcomeCard.Controls.Add(roleBadgeLabel);
            welcomeCard.Location = new Point(44, 134);
            welcomeCard.Name = "welcomeCard";
            welcomeCard.Size = new Size(1192, 121);
            welcomeCard.TabIndex = 2;
            // 
            // labelBienvenue
            // 
            labelBienvenue.BackColor = Color.Transparent;
            labelBienvenue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            labelBienvenue.ForeColor = Color.FromArgb(24, 28, 22);
            labelBienvenue.Location = new Point(28, 20);
            labelBienvenue.Name = "labelBienvenue";
            labelBienvenue.Size = new Size(940, 38);
            labelBienvenue.TabIndex = 0;
            labelBienvenue.Text = "Bienvenue sur le site Internet d'Eure-et-Loir Fromage !!!";
            labelBienvenue.Click += labelBienvenue_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10.5F);
            label2.ForeColor = Color.FromArgb(100, 110, 98);
            label2.Location = new Point(28, 62);
            label2.Name = "label2";
            label2.Size = new Size(960, 72);
            label2.TabIndex = 1;
            label2.Text = "Découvrez notre histoire , suivez vos livraisons, retrouvez vos commandes livrées ainsi que le catalogue complet des fromages !";
            label2.Click += label2_Click;
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.FromArgb(250, 251, 249);
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(994, 24);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(168, 38);
            roleBadgeLabel.TabIndex = 2;
            roleBadgeLabel.Text = "\U0001f6d2  Acheteur";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardHistoire
            // 
            cardHistoire.BackColor = Color.White;
            cardHistoire.BorderStyle = BorderStyle.FixedSingle;
            cardHistoire.Controls.Add(accentHistoire);
            cardHistoire.Controls.Add(histTitle);
            cardHistoire.Controls.Add(histDesc);
            cardHistoire.Controls.Add(button1);
            cardHistoire.Location = new Point(44, 272);
            cardHistoire.Name = "cardHistoire";
            cardHistoire.Size = new Size(378, 250);
            cardHistoire.TabIndex = 3;
            // 
            // accentHistoire
            // 
            accentHistoire.BackColor = Color.FromArgb(241, 187, 30);
            accentHistoire.Dock = DockStyle.Top;
            accentHistoire.Location = new Point(0, 0);
            accentHistoire.Name = "accentHistoire";
            accentHistoire.Size = new Size(376, 6);
            accentHistoire.TabIndex = 0;
            // 
            // histTitle
            // 
            histTitle.BackColor = Color.Transparent;
            histTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            histTitle.ForeColor = Color.FromArgb(24, 28, 22);
            histTitle.Location = new Point(24, 26);
            histTitle.Name = "histTitle";
            histTitle.Size = new Size(328, 30);
            histTitle.TabIndex = 1;
            histTitle.Text = "📖  Notre histoire";
            // 
            // histDesc
            // 
            histDesc.BackColor = Color.Transparent;
            histDesc.Font = new Font("Segoe UI", 10F);
            histDesc.ForeColor = Color.FromArgb(100, 110, 98);
            histDesc.Location = new Point(24, 66);
            histDesc.Name = "histDesc";
            histDesc.Size = new Size(328, 66);
            histDesc.TabIndex = 2;
            histDesc.Text = "Plongez dans l'histoire d'Eure-et-Loir Fromage et découvrez notre fabrication artisanale.";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(92, 134, 48);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(24, 174);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(240, 48);
            button1.TabIndex = 0;
            button1.Text = "Découvrir l'histoire";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // cardLivraison
            // 
            cardLivraison.BackColor = Color.White;
            cardLivraison.BorderStyle = BorderStyle.FixedSingle;
            cardLivraison.Controls.Add(accentLivraison);
            cardLivraison.Controls.Add(livTitle);
            cardLivraison.Controls.Add(livDesc);
            cardLivraison.Controls.Add(livraison);
            cardLivraison.Location = new Point(451, 272);
            cardLivraison.Name = "cardLivraison";
            cardLivraison.Size = new Size(378, 250);
            cardLivraison.TabIndex = 4;
            // 
            // accentLivraison
            // 
            accentLivraison.BackColor = Color.FromArgb(65, 103, 39);
            accentLivraison.Dock = DockStyle.Top;
            accentLivraison.Location = new Point(0, 0);
            accentLivraison.Name = "accentLivraison";
            accentLivraison.Size = new Size(376, 6);
            accentLivraison.TabIndex = 0;
            // 
            // livTitle
            // 
            livTitle.BackColor = Color.Transparent;
            livTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            livTitle.ForeColor = Color.FromArgb(24, 28, 22);
            livTitle.Location = new Point(24, 26);
            livTitle.Name = "livTitle";
            livTitle.Size = new Size(328, 30);
            livTitle.TabIndex = 1;
            livTitle.Text = "🚚  Suivi de livraison";
            // 
            // livDesc
            // 
            livDesc.BackColor = Color.Transparent;
            livDesc.Font = new Font("Segoe UI", 10F);
            livDesc.ForeColor = Color.FromArgb(100, 110, 98);
            livDesc.Location = new Point(24, 66);
            livDesc.Name = "livDesc";
            livDesc.Size = new Size(328, 66);
            livDesc.TabIndex = 2;
            livDesc.Text = "Suivez en temps réel l'acheminement de vos commandes en cours de livraison.";
            // 
            // livraison
            // 
            livraison.BackColor = Color.FromArgb(65, 103, 39);
            livraison.Cursor = Cursors.Hand;
            livraison.FlatAppearance.BorderSize = 0;
            livraison.FlatStyle = FlatStyle.Flat;
            livraison.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            livraison.ForeColor = Color.White;
            livraison.Location = new Point(24, 174);
            livraison.Margin = new Padding(3, 4, 3, 4);
            livraison.Name = "livraison";
            livraison.Size = new Size(240, 48);
            livraison.TabIndex = 1;
            livraison.Text = "Suivre ma livraison";
            livraison.UseVisualStyleBackColor = false;
            livraison.Click += livraison_Click;
            // 
            // cardLivrees
            // 
            cardLivrees.BackColor = Color.White;
            cardLivrees.BorderStyle = BorderStyle.FixedSingle;
            cardLivrees.Controls.Add(accentLivrees);
            cardLivrees.Controls.Add(livreesTitle);
            cardLivrees.Controls.Add(livreesDesc);
            cardLivrees.Controls.Add(livrer);
            cardLivrees.Location = new Point(858, 272);
            cardLivrees.Name = "cardLivrees";
            cardLivrees.Size = new Size(378, 250);
            cardLivrees.TabIndex = 5;
            // 
            // accentLivrees
            // 
            accentLivrees.BackColor = Color.FromArgb(92, 134, 48);
            accentLivrees.Dock = DockStyle.Top;
            accentLivrees.Location = new Point(0, 0);
            accentLivrees.Name = "accentLivrees";
            accentLivrees.Size = new Size(376, 6);
            accentLivrees.TabIndex = 0;
            // 
            // livreesTitle
            // 
            livreesTitle.BackColor = Color.Transparent;
            livreesTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            livreesTitle.ForeColor = Color.FromArgb(24, 28, 22);
            livreesTitle.Location = new Point(24, 26);
            livreesTitle.Name = "livreesTitle";
            livreesTitle.Size = new Size(328, 30);
            livreesTitle.TabIndex = 1;
            livreesTitle.Text = "✔  Commandes livrées";
            // 
            // livreesDesc
            // 
            livreesDesc.BackColor = Color.Transparent;
            livreesDesc.Font = new Font("Segoe UI", 10F);
            livreesDesc.ForeColor = Color.FromArgb(100, 110, 98);
            livreesDesc.Location = new Point(24, 66);
            livreesDesc.Name = "livreesDesc";
            livreesDesc.Size = new Size(328, 66);
            livreesDesc.TabIndex = 2;
            livreesDesc.Text = "Retrouvez l'ensemble de vos commandes déjà reçues et livrées.";
            // 
            // livrer
            // 
            livrer.BackColor = Color.FromArgb(92, 134, 48);
            livrer.Cursor = Cursors.Hand;
            livrer.FlatAppearance.BorderSize = 0;
            livrer.FlatStyle = FlatStyle.Flat;
            livrer.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            livrer.ForeColor = Color.White;
            livrer.Location = new Point(24, 174);
            livrer.Margin = new Padding(3, 4, 3, 4);
            livrer.Name = "livrer";
            livrer.Size = new Size(240, 48);
            livrer.TabIndex = 2;
            livrer.Text = "Commandes livrées";
            livrer.UseVisualStyleBackColor = false;
            livrer.Click += livrer_Click;
            // 
            // PageAjoutCommande
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 251, 249);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1280, 738);
            Controls.Add(cardLivrees);
            Controls.Add(cardLivraison);
            Controls.Add(cardHistoire);
            Controls.Add(welcomeCard);
            Controls.Add(yellowLine);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1050, 580);
            Name = "PageAjoutCommande";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PageAjoutCommande";
            Load += PageAjoutCommande_Load;
            headerPanel.ResumeLayout(false);
            welcomeCard.ResumeLayout(false);
            cardHistoire.ResumeLayout(false);
            cardLivraison.ResumeLayout(false);
            cardLivrees.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}