
namespace Fromagerie
{
    partial class PageLivreur
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private Panel mainPanel;
        private Panel headerCard;
        private Panel cardPreparees;
        private Panel cardLivraison;
        private Panel accentPreparees;
        private Panel accentLivraison;

        private Label label1;
        private Label pageSubtitle;
        private Label roleBadgeLabel;
        private Label prepTitle;
        private Label prepDesc;
        private Label livTitle;
        private Label livDesc;

        private Button button1;
        private Button button2;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PageLivreur));
            mainPanel = new Panel();
            button3 = new Button();
            brandLogo = new PictureBox();
            headerCard = new Panel();
            label1 = new Label();
            pageSubtitle = new Label();
            roleBadgeLabel = new Label();
            cardPreparees = new Panel();
            accentPreparees = new Panel();
            prepTitle = new Label();
            prepDesc = new Label();
            button1 = new Button();
            cardLivraison = new Panel();
            accentLivraison = new Panel();
            livTitle = new Label();
            livDesc = new Label();
            button2 = new Button();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)brandLogo).BeginInit();
            headerCard.SuspendLayout();
            cardPreparees.SuspendLayout();
            cardLivraison.SuspendLayout();
            mainPanel.Resize += mainPanel_Resize;
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.BackgroundImage = (Image)resources.GetObject("mainPanel.BackgroundImage");
            mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            mainPanel.Controls.Add(button3);
            mainPanel.Controls.Add(brandLogo);
            mainPanel.Controls.Add(headerCard);
            mainPanel.Controls.Add(cardPreparees);
            mainPanel.Controls.Add(cardLivraison);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1337, 809);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += mainPanel_Paint;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(65, 103, 39);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(38, 711);
            button3.Name = "button3";
            button3.Size = new Size(190, 48);
            button3.TabIndex = 5;
            button3.Text = "←  Déconnexion";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // brandLogo
            // 
            brandLogo.BackColor = Color.Transparent;
            brandLogo.Image = Properties.Resources.brandlogo;
            brandLogo.Location = new Point(168, 262);
            brandLogo.Name = "brandLogo";
            brandLogo.Size = new Size(380, 369);
            brandLogo.SizeMode = PictureBoxSizeMode.Zoom;
            brandLogo.TabIndex = 4;
            brandLogo.TabStop = false;
            // 
            // headerCard
            // 
            headerCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            headerCard.BackColor = Color.White;
            headerCard.BorderStyle = BorderStyle.FixedSingle;
            headerCard.Controls.Add(label1);
            headerCard.Controls.Add(pageSubtitle);
            headerCard.Controls.Add(roleBadgeLabel);
            headerCard.Location = new Point(22, 60);
            headerCard.Name = "headerCard";
            headerCard.Size = new Size(1271, 104);
            headerCard.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(24, 28, 22);
            label1.Location = new Point(24, 0);
            label1.Name = "label1";
            label1.Size = new Size(560, 56);
            label1.TabIndex = 0;
            label1.Text = "Page livreur";
            // 
            // pageSubtitle
            // 
            pageSubtitle.Font = new Font("Segoe UI", 10.5F);
            pageSubtitle.ForeColor = Color.FromArgb(100, 110, 98);
            pageSubtitle.Location = new Point(24, 58);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(620, 24);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Prenez en charge les commandes et suivez vos livraisons.";
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.FromArgb(250, 251, 249);
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(1075, 24);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(170, 36);
            roleBadgeLabel.TabIndex = 2;
            roleBadgeLabel.Text = "🚚  Livreur";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardPreparees
            // 
            cardPreparees.BackColor = Color.White;
            cardPreparees.BorderStyle = BorderStyle.FixedSingle;
            cardPreparees.Controls.Add(accentPreparees);
            cardPreparees.Controls.Add(prepTitle);
            cardPreparees.Controls.Add(prepDesc);
            cardPreparees.Controls.Add(button1);
            cardPreparees.Location = new Point(735, 210);
            cardPreparees.Name = "cardPreparees";
            cardPreparees.Size = new Size(458, 232);
            cardPreparees.TabIndex = 1;
            // 
            // accentPreparees
            // 
            accentPreparees.BackColor = Color.FromArgb(241, 187, 30);
            accentPreparees.Dock = DockStyle.Top;
            accentPreparees.Location = new Point(0, 0);
            accentPreparees.Name = "accentPreparees";
            accentPreparees.Size = new Size(456, 6);
            accentPreparees.TabIndex = 0;
            // 
            // prepTitle
            // 
            prepTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            prepTitle.ForeColor = Color.FromArgb(24, 28, 22);
            prepTitle.Location = new Point(24, 24);
            prepTitle.Name = "prepTitle";
            prepTitle.Size = new Size(408, 30);
            prepTitle.TabIndex = 1;
            prepTitle.Text = "📦  Commandes préparées";
            // 
            // prepDesc
            // 
            prepDesc.Font = new Font("Segoe UI", 10F);
            prepDesc.ForeColor = Color.FromArgb(100, 110, 98);
            prepDesc.Location = new Point(24, 62);
            prepDesc.Name = "prepDesc";
            prepDesc.Size = new Size(408, 56);
            prepDesc.TabIndex = 2;
            prepDesc.Text = "Consultez les commandes prêtes à partir et lancez leur prise en charge en livraison.";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(92, 134, 48);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(24, 156);
            button1.Name = "button1";
            button1.Size = new Size(240, 48);
            button1.TabIndex = 3;
            button1.Text = "Commandes préparées";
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
            cardLivraison.Controls.Add(button2);
            cardLivraison.Location = new Point(736, 466);
            cardLivraison.Name = "cardLivraison";
            cardLivraison.Size = new Size(458, 232);
            cardLivraison.TabIndex = 2;
            // 
            // accentLivraison
            // 
            accentLivraison.BackColor = Color.FromArgb(65, 103, 39);
            accentLivraison.Dock = DockStyle.Top;
            accentLivraison.Location = new Point(0, 0);
            accentLivraison.Name = "accentLivraison";
            accentLivraison.Size = new Size(456, 6);
            accentLivraison.TabIndex = 0;
            // 
            // livTitle
            // 
            livTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            livTitle.ForeColor = Color.FromArgb(24, 28, 22);
            livTitle.Location = new Point(24, 24);
            livTitle.Name = "livTitle";
            livTitle.Size = new Size(408, 30);
            livTitle.TabIndex = 1;
            livTitle.Text = "🚚  En cours de livraison";
            // 
            // livDesc
            // 
            livDesc.Font = new Font("Segoe UI", 10F);
            livDesc.ForeColor = Color.FromArgb(100, 110, 98);
            livDesc.Location = new Point(24, 62);
            livDesc.Name = "livDesc";
            livDesc.Size = new Size(408, 56);
            livDesc.TabIndex = 2;
            livDesc.Text = "Suivez les commandes actuellement en livraison et validez leur remise.";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(65, 103, 39);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(24, 156);
            button2.Name = "button2";
            button2.Size = new Size(280, 48);
            button2.TabIndex = 3;
            button2.Text = "Commandes en cours de Livraison";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // PageLivreur
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 251, 249);
            ClientSize = new Size(1337, 809);
            Controls.Add(mainPanel);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 720);
            Name = "PageLivreur";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Page livreur";
            Load += PageLivreur_Load;
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)brandLogo).EndInit();
            headerCard.ResumeLayout(false);
            cardPreparees.ResumeLayout(false);
            cardLivraison.ResumeLayout(false);
            ResumeLayout(false);
        }

        private PictureBox brandLogo;
        private Button button3;
    }
}
