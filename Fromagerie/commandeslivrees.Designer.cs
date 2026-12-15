
namespace Fromagerie
{
    partial class commandeslivrees
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private DataGridView dataGridView1;
        private Label label1;

        private Panel unajoutproducteur;
        private Panel yellowLine;
        private Panel mainPanel;
        private Panel tableCard;
        private Panel separator;

        private Label logo;
        private Label logoTitle;
        private Label logoSubtitle;
        private Label comptesLabel;
        private Label gestionLabel;
        private Label commandesLabel;
        private Label pageSubtitle;
        private Label roleBadgeLabel;
        private Label cardTitle;

        private Button navInscription;
        private Button navAnimal;
        private Button navLogs;
        private Button navLivraison;

        private Button preparation;
        private Button button1;
        private Button actifNonPrepareBtn;
        private Button deconnexion;
        private Button ajoutproducteur;
        private Button unajoutentrepot;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(commandeslivrees));
            dataGridView1 = new DataGridView();
            label1 = new Label();
            unajoutproducteur = new Panel();
            button10 = new Button();
            unajoutentrepot = new Button();
            ajoutproducteur = new Button();
            deconnexion = new Button();
            actifNonPrepareBtn = new Button();
            button1 = new Button();
            preparation = new Button();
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
            navLivraison = new Button();
            yellowLine = new Panel();
            mainPanel = new Panel();
            pictureBox1 = new PictureBox();
            pageSubtitle = new Label();
            roleBadgeLabel = new Label();
            tableCard = new Panel();
            cardTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            unajoutproducteur.SuspendLayout();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableCard.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 246);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(65, 103, 39);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(65, 103, 39);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 44;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(35, 42, 32);
            dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 241, 211);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(49, 83, 29);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(234, 238, 231);
            dataGridView1.Location = new Point(28, 88);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.Size = new Size(1490, 570);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(48, 36);
            label1.Margin = new Padding(3, 4, 3, 4);
            label1.Name = "label1";
            label1.Size = new Size(560, 44);
            label1.TabIndex = 0;
            label1.Text = "Commandes livrées";
            label1.Click += label1_Click;
            // 
            // unajoutproducteur
            // 
            unajoutproducteur.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            unajoutproducteur.BackColor = Color.FromArgb(65, 103, 39);
            unajoutproducteur.Controls.Add(button10);
            unajoutproducteur.Controls.Add(unajoutentrepot);
            unajoutproducteur.Controls.Add(ajoutproducteur);
            unajoutproducteur.Controls.Add(deconnexion);
            unajoutproducteur.Controls.Add(actifNonPrepareBtn);
            unajoutproducteur.Controls.Add(button1);
            unajoutproducteur.Controls.Add(preparation);
            unajoutproducteur.Controls.Add(logo);
            unajoutproducteur.Controls.Add(logoTitle);
            unajoutproducteur.Controls.Add(logoSubtitle);
            unajoutproducteur.Controls.Add(separator);
            unajoutproducteur.Controls.Add(comptesLabel);
            unajoutproducteur.Controls.Add(navInscription);
            unajoutproducteur.Controls.Add(gestionLabel);
            unajoutproducteur.Controls.Add(navAnimal);
            unajoutproducteur.Controls.Add(navLogs);
            unajoutproducteur.Controls.Add(commandesLabel);
            unajoutproducteur.Controls.Add(navLivraison);
            unajoutproducteur.Location = new Point(0, 0);
            unajoutproducteur.Name = "unajoutproducteur";
            unajoutproducteur.Size = new Size(316, 977);
            unajoutproducteur.TabIndex = 0;
            unajoutproducteur.Paint += unajoutproducteur_Paint;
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
            // unajoutentrepot
            // 
            unajoutentrepot.BackColor = Color.FromArgb(65, 103, 39);
            unajoutentrepot.Cursor = Cursors.Hand;
            unajoutentrepot.FlatAppearance.BorderSize = 0;
            unajoutentrepot.FlatStyle = FlatStyle.Flat;
            unajoutentrepot.Font = new Font("Segoe UI", 11.5F);
            unajoutentrepot.ForeColor = Color.White;
            unajoutentrepot.Location = new Point(20, 416);
            unajoutentrepot.Name = "unajoutentrepot";
            unajoutentrepot.Padding = new Padding(14, 0, 0, 0);
            unajoutentrepot.RightToLeft = RightToLeft.No;
            unajoutentrepot.Size = new Size(276, 44);
            unajoutentrepot.TabIndex = 22;
            unajoutentrepot.Text = "🏢 Ajout entrepot";
            unajoutentrepot.TextAlign = ContentAlignment.MiddleLeft;
            unajoutentrepot.UseVisualStyleBackColor = false;
            unajoutentrepot.Click += unajoutentrepot_Click;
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
            ajoutproducteur.TabIndex = 21;
            ajoutproducteur.Text = "℗ Ajouter Producteur";
            ajoutproducteur.TextAlign = ContentAlignment.MiddleLeft;
            ajoutproducteur.UseVisualStyleBackColor = false;
            ajoutproducteur.Click += ajoutproducteur_Click;
            // 
            // deconnexion
            // 
            deconnexion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deconnexion.BackColor = Color.FromArgb(65, 103, 39);
            deconnexion.Cursor = Cursors.Hand;
            deconnexion.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            deconnexion.FlatStyle = FlatStyle.Flat;
            deconnexion.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            deconnexion.ForeColor = Color.White;
            deconnexion.Location = new Point(20, 862);
            deconnexion.Name = "deconnexion";
            deconnexion.Size = new Size(276, 52);
            deconnexion.TabIndex = 18;
            deconnexion.Text = "←  Déconnexion";
            deconnexion.UseVisualStyleBackColor = false;
            deconnexion.Click += deconnexion_Click;
            // 
            // actifNonPrepareBtn
            // 
            actifNonPrepareBtn.BackColor = Color.White;
            actifNonPrepareBtn.Cursor = Cursors.Hand;
            actifNonPrepareBtn.FlatAppearance.BorderSize = 0;
            actifNonPrepareBtn.FlatStyle = FlatStyle.Flat;
            actifNonPrepareBtn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            actifNonPrepareBtn.ForeColor = Color.FromArgb(49, 83, 29);
            actifNonPrepareBtn.Location = new Point(20, 669);
            actifNonPrepareBtn.Name = "actifNonPrepareBtn";
            actifNonPrepareBtn.Padding = new Padding(14, 0, 0, 0);
            actifNonPrepareBtn.Size = new Size(276, 46);
            actifNonPrepareBtn.TabIndex = 17;
            actifNonPrepareBtn.Text = "✔  Commandes livrées";
            actifNonPrepareBtn.TextAlign = ContentAlignment.MiddleLeft;
            actifNonPrepareBtn.UseVisualStyleBackColor = false;
            actifNonPrepareBtn.Click += actifNonPrepareBtn_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(65, 103, 39);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11.5F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(20, 522);
            button1.Name = "button1";
            button1.Padding = new Padding(14, 0, 0, 0);
            button1.Size = new Size(276, 44);
            button1.TabIndex = 15;
            button1.Text = "⏳  Non préparé";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // preparation
            // 
            preparation.BackColor = Color.FromArgb(65, 103, 39);
            preparation.Cursor = Cursors.Hand;
            preparation.FlatAppearance.BorderSize = 0;
            preparation.FlatStyle = FlatStyle.Flat;
            preparation.Font = new Font("Segoe UI", 11.5F);
            preparation.ForeColor = Color.White;
            preparation.Location = new Point(20, 563);
            preparation.Name = "preparation";
            preparation.Padding = new Padding(14, 0, 0, 0);
            preparation.Size = new Size(284, 44);
            preparation.TabIndex = 14;
            preparation.Text = "📦 Préparé";
            preparation.TextAlign = ContentAlignment.MiddleLeft;
            preparation.UseVisualStyleBackColor = false;
            preparation.Click += preparation_Click;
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
            logoTitle.Size = new Size(195, 63);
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
            logoSubtitle.Text = "Suivi des commandes";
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
            gestionLabel.Location = new Point(22, 232);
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
            commandesLabel.Location = new Point(20, 488);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(260, 20);
            commandesLabel.TabIndex = 10;
            commandesLabel.Text = "COMMANDES";
            // 
            // navLivraison
            // 
            navLivraison.BackColor = Color.FromArgb(65, 103, 39);
            navLivraison.Cursor = Cursors.Hand;
            navLivraison.FlatAppearance.BorderSize = 0;
            navLivraison.FlatStyle = FlatStyle.Flat;
            navLivraison.Font = new Font("Segoe UI", 11.5F);
            navLivraison.ForeColor = Color.White;
            navLivraison.Location = new Point(20, 613);
            navLivraison.Name = "navLivraison";
            navLivraison.Padding = new Padding(14, 0, 0, 0);
            navLivraison.Size = new Size(276, 44);
            navLivraison.TabIndex = 11;
            navLivraison.Text = "🚚  En cours de livraison";
            navLivraison.TextAlign = ContentAlignment.MiddleLeft;
            navLivraison.UseVisualStyleBackColor = false;
            navLivraison.Click += navLivraison_Click;
            // 
            // yellowLine
            // 
            yellowLine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Location = new Point(316, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 977);
            yellowLine.TabIndex = 1;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.BackgroundImage = (Image)resources.GetObject("mainPanel.BackgroundImage");
            mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            mainPanel.Controls.Add(pictureBox1);
            mainPanel.Controls.Add(label1);
            mainPanel.Controls.Add(pageSubtitle);
            mainPanel.Controls.Add(roleBadgeLabel);
            mainPanel.Controls.Add(tableCard);
            mainPanel.Location = new Point(322, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1620, 977);
            mainPanel.TabIndex = 2;
            mainPanel.Paint += mainPanel_Paint_1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = Properties.Resources.brandlogo;
            pictureBox1.Location = new Point(758, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(205, 198);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // pageSubtitle
            // 
            pageSubtitle.BackColor = Color.Transparent;
            pageSubtitle.Font = new Font("Segoe UI", 11.5F);
            pageSubtitle.ForeColor = Color.White;
            pageSubtitle.Location = new Point(48, 89);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(650, 24);
            pageSubtitle.TabIndex = 1;
            pageSubtitle.Text = "Consultez l'historique des commandes livrées ainsi que le détail des fromages";
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.White;
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(1426, 32);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(148, 38);
            roleBadgeLabel.TabIndex = 2;
            roleBadgeLabel.Text = "✔  Livrées";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableCard
            // 
            tableCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableCard.BackColor = Color.White;
            tableCard.BorderStyle = BorderStyle.FixedSingle;
            tableCard.Controls.Add(cardTitle);
            tableCard.Controls.Add(dataGridView1);
            tableCard.Location = new Point(48, 226);
            tableCard.Name = "tableCard";
            tableCard.Size = new Size(1546, 688);
            tableCard.TabIndex = 3;
            // 
            // cardTitle
            // 
            cardTitle.BackColor = Color.Transparent;
            cardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(28, 22);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(460, 28);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "📦  Détail des commandes livrées";
            // 
            // commandeslivrees
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1942, 977);
            Controls.Add(mainPanel);
            Controls.Add(yellowLine);
            Controls.Add(unajoutproducteur);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1100, 750);
            Name = "commandeslivrees";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Commandes livrées - Eure-et-Loir Fromage";
            Load += commandeslivrees_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            unajoutproducteur.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button10;
        private PictureBox pictureBox1;
    }
}
