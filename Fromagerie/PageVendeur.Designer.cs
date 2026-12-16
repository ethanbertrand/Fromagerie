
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
        private Panel cardCommande;
        private Panel accentCommande;
        private Label commandeTitle;
        private Label commandeDesc;

        private Button button1;
        private Button AjoutCommande;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PageVendeur));
            mainPanel = new Panel();
            yellowLine = new Panel();
            headerPanel = new Panel();
            label6 = new Label();
            logo = new Label();
            brandTitle = new Label();
            brandSubtitle = new Label();
            btnDeconnexion = new Button();
            dataGridView1 = new DataGridView();
            brandLogo = new PictureBox();
            cardCommande = new Panel();
            accentCommande = new Panel();
            commandeTitle = new Label();
            commandeDesc = new Label();
            AjoutCommande = new Button();
            button1 = new Button();
            label4 = new Label();
            mainPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brandLogo).BeginInit();
            cardCommande.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.BackgroundImage = (Image)resources.GetObject("mainPanel.BackgroundImage");
            mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            mainPanel.Controls.Add(yellowLine);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Controls.Add(dataGridView1);
            mainPanel.Controls.Add(brandLogo);
            mainPanel.Controls.Add(cardCommande);
            mainPanel.Controls.Add(button1);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1670, 943);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += mainPanel_Paint;
            mainPanel.Resize += mainPanel_Resize;
            // 
            // yellowLine
            // 
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Dock = DockStyle.Top;
            yellowLine.Location = new Point(0, 117);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(1670, 6);
            yellowLine.TabIndex = 7;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(65, 103, 39);
            headerPanel.Controls.Add(label4);
            headerPanel.Controls.Add(label6);
            headerPanel.Controls.Add(logo);
            headerPanel.Controls.Add(brandTitle);
            headerPanel.Controls.Add(brandSubtitle);
            headerPanel.Controls.Add(btnDeconnexion);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1670, 117);
            headerPanel.TabIndex = 6;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.BackColor = Color.FromArgb(250, 251, 249);
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(35, 42, 32);
            label6.Location = new Point(2639, 17);
            label6.Name = "label6";
            label6.Size = new Size(170, 36);
            label6.TabIndex = 4;
            label6.Text = "👤 Client";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logo
            // 
            logo.BackColor = Color.FromArgb(232, 241, 211);
            logo.Font = new Font("Segoe UI Emoji", 28F);
            logo.Location = new Point(35, 17);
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
            brandTitle.Location = new Point(115, 15);
            brandTitle.Name = "brandTitle";
            brandTitle.Size = new Size(520, 38);
            brandTitle.TabIndex = 1;
            brandTitle.Text = "Page — Vendeur Eure-et-Loir Fromage";
            // 
            // brandSubtitle
            // 
            brandSubtitle.BackColor = Color.Transparent;
            brandSubtitle.Font = new Font("Segoe UI", 10.5F);
            brandSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            brandSubtitle.Location = new Point(115, 55);
            brandSubtitle.Name = "brandSubtitle";
            brandSubtitle.Size = new Size(520, 24);
            brandSubtitle.TabIndex = 2;
            brandSubtitle.Text = "Un objectif, une efficacité sans faille !";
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
            btnDeconnexion.Location = new Point(3860, 25);
            btnDeconnexion.Name = "btnDeconnexion";
            btnDeconnexion.Size = new Size(176, 44);
            btnDeconnexion.TabIndex = 3;
            btnDeconnexion.Text = "←  Déconnexion";
            btnDeconnexion.UseVisualStyleBackColor = false;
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
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.BackColor = Color.FromArgb(250, 251, 249);
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(35, 42, 32);
            label4.Location = new Point(1432, 21);
            label4.Name = "label4";
            label4.Size = new Size(170, 36);
            label4.TabIndex = 5;
            label4.Text = "🛍️  Livreur";
            label4.TextAlign = ContentAlignment.MiddleCenter;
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
            headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)brandLogo).EndInit();
            cardCommande.ResumeLayout(false);
            ResumeLayout(false);
        }

        private PictureBox brandLogo;
        private DataGridView dataGridView1;
        private Panel headerPanel;
        private Label label6;
        private Label logo;
        private Label brandTitle;
        private Label brandSubtitle;
        private Button btnDeconnexion;
        private Panel yellowLine;
        private Label label4;
    }
}
