
namespace Fromagerie
{
    partial class PageVendeur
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
        private Panel cardCommande;
        private Panel accentCommande;

        private Label labelv;
        private Label pageSubtitle;
        private Label roleBadgeLabel;
        private Label commandeTitle;
        private Label commandeDesc;

        private Button button1;
        private Button AjoutCommande;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PageVendeur));
            mainPanel = new Panel();
            brandLogo = new PictureBox();
            headerCard = new Panel();
            labelv = new Label();
            pageSubtitle = new Label();
            roleBadgeLabel = new Label();
            cardCommande = new Panel();
            accentCommande = new Panel();
            commandeTitle = new Label();
            commandeDesc = new Label();
            AjoutCommande = new Button();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            mainPanel.Resize += mainPanel_Resize;
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)brandLogo).BeginInit();
            headerCard.SuspendLayout();
            cardCommande.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.BackgroundImage = (Image)resources.GetObject("mainPanel.BackgroundImage");
            mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            mainPanel.Resize += mainPanel_Resize;
            mainPanel.Controls.Add(dataGridView1);
            mainPanel.Controls.Add(brandLogo);
            mainPanel.Controls.Add(headerCard);
            mainPanel.Controls.Add(cardCommande);
            mainPanel.Controls.Add(button1);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1670, 943);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += mainPanel_Paint;
            // 
            // brandLogo
            // 
            brandLogo.BackColor = Color.Transparent;
            brandLogo.Image = Properties.Resources.brandlogo;
            brandLogo.Location = new Point(56, 168);
            brandLogo.Name = "brandLogo";
            brandLogo.Size = new Size(374, 315);
            brandLogo.SizeMode = PictureBoxSizeMode.Zoom;
            brandLogo.TabIndex = 4;
            brandLogo.TabStop = false;
            // 
            // headerCard
            // 
            headerCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            headerCard.BackColor = Color.White;
            headerCard.BorderStyle = BorderStyle.FixedSingle;
            headerCard.Controls.Add(labelv);
            headerCard.Controls.Add(pageSubtitle);
            headerCard.Controls.Add(roleBadgeLabel);
            headerCard.Location = new Point(41, 35);
            headerCard.Name = "headerCard";
            headerCard.Size = new Size(1597, 104);
            headerCard.TabIndex = 0;
            // 
            // labelv
            // 
            labelv.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            labelv.ForeColor = Color.FromArgb(24, 28, 22);
            labelv.Location = new Point(24, 0);
            labelv.Name = "labelv";
            labelv.Size = new Size(560, 58);
            labelv.TabIndex = 0;
            labelv.Text = "Page vendeur";
            // 
            // pageSubtitle
            // 
            pageSubtitle.Font = new Font("Segoe UI", 10.5F);
            pageSubtitle.ForeColor = Color.FromArgb(100, 110, 98);
            pageSubtitle.Location = new Point(24, 58);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(620, 24);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Gérez les commandes de votre fromagerie.";
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.FromArgb(250, 251, 249);
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(1401, 24);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(170, 36);
            roleBadgeLabel.TabIndex = 2;
            roleBadgeLabel.Text = "🏪  Vendeur";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardCommande
            // 
            cardCommande.BackColor = Color.White;
            cardCommande.BorderStyle = BorderStyle.FixedSingle;
            cardCommande.Controls.Add(accentCommande);
            cardCommande.Controls.Add(commandeTitle);
            cardCommande.Controls.Add(commandeDesc);
            cardCommande.Controls.Add(AjoutCommande);
            cardCommande.Location = new Point(465, 682);
            cardCommande.Name = "cardCommande";
            cardCommande.Size = new Size(458, 232);
            cardCommande.TabIndex = 1;
            // 
            // accentCommande
            // 
            accentCommande.BackColor = Color.FromArgb(241, 187, 30);
            accentCommande.Dock = DockStyle.Top;
            accentCommande.Location = new Point(0, 0);
            accentCommande.Name = "accentCommande";
            accentCommande.Size = new Size(456, 6);
            accentCommande.TabIndex = 0;
            // 
            // commandeTitle
            // 
            commandeTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            commandeTitle.ForeColor = Color.FromArgb(24, 28, 22);
            commandeTitle.Location = new Point(24, 24);
            commandeTitle.Name = "commandeTitle";
            commandeTitle.Size = new Size(408, 30);
            commandeTitle.TabIndex = 1;
            commandeTitle.Text = "📦  Commandes non préparées";
            // 
            // commandeDesc
            // 
            commandeDesc.Font = new Font("Segoe UI", 10F);
            commandeDesc.ForeColor = Color.FromArgb(100, 110, 98);
            commandeDesc.Location = new Point(24, 62);
            commandeDesc.Name = "commandeDesc";
            commandeDesc.Size = new Size(408, 56);
            commandeDesc.TabIndex = 2;
            commandeDesc.Text = "Consultez les commandes reçues et accédez à leur préparation.";
            // 
            // AjoutCommande
            // 
            AjoutCommande.BackColor = Color.FromArgb(92, 134, 48);
            AjoutCommande.Cursor = Cursors.Hand;
            AjoutCommande.FlatAppearance.BorderSize = 0;
            AjoutCommande.FlatStyle = FlatStyle.Flat;
            AjoutCommande.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            AjoutCommande.ForeColor = Color.White;
            AjoutCommande.Location = new Point(24, 156);
            AjoutCommande.Name = "AjoutCommande";
            AjoutCommande.Size = new Size(280, 48);
            AjoutCommande.TabIndex = 3;
            AjoutCommande.Text = "Commandes non préparées";
            AjoutCommande.UseVisualStyleBackColor = false;
            AjoutCommande.Click += AjoutCommande_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(65, 103, 39);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(41, 804);
            button1.Name = "button1";
            button1.Size = new Size(190, 48);
            button1.TabIndex = 3;
            button1.Text = "←  Déconnexion";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(511, 168);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1127, 465);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // PageVendeur
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 251, 249);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1670, 943);
            Controls.Add(mainPanel);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 720);
            Name = "PageVendeur";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Page vendeur";
            Load += PageVendeur_Load;
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)brandLogo).EndInit();
            headerCard.ResumeLayout(false);
            cardCommande.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private PictureBox brandLogo;
        private DataGridView dataGridView1;
    }
}
