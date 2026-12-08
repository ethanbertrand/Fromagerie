namespace Fromagerie
{
    partial class catalogue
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(catalogue));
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
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            label3 = new Label();
            button2 = new Button();
            panel3 = new Panel();
            panel4 = new Panel();
            label4 = new Label();
            label5 = new Label();
            button3 = new Button();
            chemincatalogue = new Button();
            headerPanel.SuspendLayout();
            welcomeCard.SuspendLayout();
            cardHistoire.SuspendLayout();
            cardLivraison.SuspendLayout();
            cardLivrees.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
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
            headerPanel.Size = new Size(1754, 100);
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
            btnDeconnexion.Location = new Point(1534, 28);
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
            yellowLine.Size = new Size(1754, 6);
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
            welcomeCard.Size = new Size(1648, 121);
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
            roleBadgeLabel.Location = new Point(1450, 24);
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
            cardHistoire.Size = new Size(1648, 182);
            cardHistoire.TabIndex = 3;
            // 
            // accentHistoire
            // 
            accentHistoire.BackColor = Color.FromArgb(92, 134, 48);
            accentHistoire.Dock = DockStyle.Top;
            accentHistoire.Location = new Point(0, 0);
            accentHistoire.Name = "accentHistoire";
            accentHistoire.Size = new Size(1646, 6);
            accentHistoire.TabIndex = 0;
            // 
            // histTitle
            // 
            histTitle.BackColor = Color.Transparent;
            histTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            histTitle.ForeColor = Color.FromArgb(24, 28, 22);
            histTitle.Location = new Point(-1, 19);
            histTitle.Name = "histTitle";
            histTitle.Size = new Size(1648, 30);
            histTitle.TabIndex = 1;
            histTitle.Text = "📖  Notre histoire";
            histTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // histDesc
            // 
            histDesc.BackColor = Color.Transparent;
            histDesc.Font = new Font("Segoe UI", 10F);
            histDesc.ForeColor = Color.FromArgb(100, 110, 98);
            histDesc.Location = new Point(-1, 58);
            histDesc.Name = "histDesc";
            histDesc.Size = new Size(1647, 29);
            histDesc.TabIndex = 2;
            histDesc.Text = "Plongez dans l'histoire d'Eure-et-Loir Fromage et découvrez notre fabrication artisanale.";
            histDesc.TextAlign = ContentAlignment.TopCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(92, 134, 48);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(714, 108);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(230, 48);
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
            cardLivraison.Location = new Point(875, 514);
            cardLivraison.Name = "cardLivraison";
            cardLivraison.Size = new Size(378, 252);
            cardLivraison.TabIndex = 4;
            // 
            // accentLivraison
            // 
            accentLivraison.BackColor = Color.FromArgb(92, 134, 48);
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
            livraison.BackColor = Color.FromArgb(92, 134, 48);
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
            cardLivrees.Location = new Point(1313, 515);
            cardLivrees.Name = "cardLivrees";
            cardLivrees.Size = new Size(378, 249);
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
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(45, 512);
            panel1.Name = "panel1";
            panel1.Size = new Size(378, 252);
            panel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(92, 134, 48);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(376, 6);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(24, 28, 22);
            label1.Location = new Point(24, 26);
            label1.Name = "label1";
            label1.Size = new Size(328, 30);
            label1.TabIndex = 1;
            label1.Text = "⏳  Commandes non préparé";
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(100, 110, 98);
            label3.Location = new Point(24, 66);
            label3.Name = "label3";
            label3.Size = new Size(328, 66);
            label3.TabIndex = 2;
            label3.Text = "Retrouvez l'ensemble de vos comamndes passées mais pas préparé par nos vendeurs.";
            label3.Click += label3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(92, 134, 48);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(24, 174);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(240, 48);
            button2.TabIndex = 2;
            button2.Text = "Commandes non préparées";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(button3);
            panel3.Location = new Point(445, 513);
            panel3.Name = "panel3";
            panel3.Size = new Size(378, 251);
            panel3.TabIndex = 7;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(92, 134, 48);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(376, 6);
            panel4.TabIndex = 0;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(24, 28, 22);
            label4.Location = new Point(24, 26);
            label4.Name = "label4";
            label4.Size = new Size(328, 30);
            label4.TabIndex = 1;
            label4.Text = "📦  Commandes préparées";
            // 
            // label5
            // 
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(100, 110, 98);
            label5.Location = new Point(24, 66);
            label5.Name = "label5";
            label5.Size = new Size(328, 66);
            label5.TabIndex = 2;
            label5.Text = "Retrouvez l'ensemble de vos commandes préparées mais pas encore prises en charge par nos livreurs.";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(92, 134, 48);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(24, 174);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(240, 48);
            button3.TabIndex = 2;
            button3.Text = "Commandes préparées";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // chemincatalogue
            // 
            chemincatalogue.BackColor = Color.FromArgb(92, 134, 48);
            chemincatalogue.Cursor = Cursors.Hand;
            chemincatalogue.FlatAppearance.BorderSize = 0;
            chemincatalogue.FlatStyle = FlatStyle.Flat;
            chemincatalogue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            chemincatalogue.ForeColor = Color.White;
            chemincatalogue.Location = new Point(713, 833);
            chemincatalogue.Margin = new Padding(3, 4, 3, 4);
            chemincatalogue.Name = "chemincatalogue";
            chemincatalogue.Size = new Size(300, 91);
            chemincatalogue.TabIndex = 8;
            chemincatalogue.Text = "Catalogue";
            chemincatalogue.UseVisualStyleBackColor = false;
            chemincatalogue.Click += button4_Click;
            // 
            // catalogue
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 251, 249);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1754, 998);
            Controls.Add(chemincatalogue);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(cardLivrees);
            Controls.Add(cardLivraison);
            Controls.Add(cardHistoire);
            Controls.Add(welcomeCard);
            Controls.Add(yellowLine);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1050, 580);
            Name = "catalogue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PageAjoutCommande";
            Load += PageAjoutCommande_Load;
            headerPanel.ResumeLayout(false);
            welcomeCard.ResumeLayout(false);
            cardHistoire.ResumeLayout(false);
            cardLivraison.ResumeLayout(false);
            cardLivrees.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label3;
        private Button button2;
        private Panel panel3;
        private Panel panel4;
        private Label label4;
        private Label label5;
        private Button button3;
        private Button chemincatalogue;
    }
}