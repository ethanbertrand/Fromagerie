
namespace Fromagerie
{
    partial class AjoutProducteur
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private Label label1, label2, label3;
        private TextBox NomTB, TelephoneTB, AdresseTB, ville;
        private Label villeproducteur;
        private Button EnregistrezB;

        private Panel sidebar, mainPanel, yellowLine, separator, formCard;
        private Label logoTitle, logoSubtitle, comptesLabel;
        private Label gestionLabel, commandesLabel, roleBadgeLabel;
        private Label cardTitle;
        private PictureBox logo;
        private Button button2;

        private void InitializeComponent()
        {
            sidebar = new Panel();
            livraison_ = new Button();
            deconnexion = new Button();
            navLivrees = new Button();
            actifNonPrepareBtn = new Button();
            navPreparees = new Button();
            unajoutdentrepot = new Button();
            nonprepare = new Button();
            navLogs = new Button();
            navAnimal = new Button();
            navInscription = new Button();
            label4 = new Label();
            logoTitle = new Label();
            logoSubtitle = new Label();
            separator = new Panel();
            comptesLabel = new Label();
            gestionLabel = new Label();
            commandesLabel = new Label();
            button2 = new Button();
            mainPanel = new Panel();
            logo = new PictureBox();
            roleBadgeLabel = new Label();
            formCard = new Panel();
            cardTitle = new Label();
            label1 = new Label();
            NomTB = new TextBox();
            label3 = new Label();
            TelephoneTB = new TextBox();
            label2 = new Label();
            AdresseTB = new TextBox();
            villeproducteur = new Label();
            ville = new TextBox();
            EnregistrezB = new Button();
            yellowLine = new Panel();
            sidebar.SuspendLayout();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            formCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = Color.FromArgb(65, 103, 39);
            sidebar.Controls.Add(livraison_);
            sidebar.Controls.Add(deconnexion);
            sidebar.Controls.Add(navLivrees);
            sidebar.Controls.Add(actifNonPrepareBtn);
            sidebar.Controls.Add(navPreparees);
            sidebar.Controls.Add(unajoutdentrepot);
            sidebar.Controls.Add(nonprepare);
            sidebar.Controls.Add(navLogs);
            sidebar.Controls.Add(navAnimal);
            sidebar.Controls.Add(navInscription);
            sidebar.Controls.Add(label4);
            sidebar.Controls.Add(logoTitle);
            sidebar.Controls.Add(logoSubtitle);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(comptesLabel);
            sidebar.Controls.Add(gestionLabel);
            sidebar.Controls.Add(commandesLabel);
            sidebar.Controls.Add(button2);
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(316, 1082);
            sidebar.TabIndex = 2;
            // 
            // livraison_
            // 
            livraison_.BackColor = Color.FromArgb(65, 103, 39);
            livraison_.Cursor = Cursors.Hand;
            livraison_.FlatAppearance.BorderSize = 0;
            livraison_.FlatStyle = FlatStyle.Flat;
            livraison_.Font = new Font("Segoe UI", 11.5F);
            livraison_.ForeColor = Color.White;
            livraison_.Location = new Point(20, 641);
            livraison_.Name = "livraison_";
            livraison_.Padding = new Padding(14, 0, 0, 0);
            livraison_.Size = new Size(276, 44);
            livraison_.TabIndex = 30;
            livraison_.Text = "🚚  En cours de livraison";
            livraison_.TextAlign = ContentAlignment.MiddleLeft;
            livraison_.UseVisualStyleBackColor = false;
            livraison_.Click += livraison__Click;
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
            deconnexion.Location = new Point(20, 903);
            deconnexion.Name = "deconnexion";
            deconnexion.Size = new Size(276, 52);
            deconnexion.TabIndex = 29;
            deconnexion.Text = "←  Déconnexion";
            deconnexion.UseVisualStyleBackColor = false;
            deconnexion.Click += deconnexion_Click;
            // 
            // navLivrees
            // 
            navLivrees.BackColor = Color.FromArgb(65, 103, 39);
            navLivrees.Cursor = Cursors.Hand;
            navLivrees.FlatAppearance.BorderSize = 0;
            navLivrees.FlatStyle = FlatStyle.Flat;
            navLivrees.Font = new Font("Segoe UI", 11.5F);
            navLivrees.ForeColor = Color.White;
            navLivrees.Location = new Point(20, 691);
            navLivrees.Name = "navLivrees";
            navLivrees.Padding = new Padding(14, 0, 0, 0);
            navLivrees.Size = new Size(276, 44);
            navLivrees.TabIndex = 28;
            navLivrees.Text = "✔  Commandes livrées";
            navLivrees.TextAlign = ContentAlignment.MiddleLeft;
            navLivrees.UseVisualStyleBackColor = false;
            navLivrees.Click += navLivrees_Click;
            // 
            // actifNonPrepareBtn
            // 
            actifNonPrepareBtn.BackColor = Color.White;
            actifNonPrepareBtn.Cursor = Cursors.Hand;
            actifNonPrepareBtn.FlatAppearance.BorderSize = 0;
            actifNonPrepareBtn.FlatStyle = FlatStyle.Flat;
            actifNonPrepareBtn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            actifNonPrepareBtn.ForeColor = Color.FromArgb(49, 83, 29);
            actifNonPrepareBtn.Location = new Point(22, 374);
            actifNonPrepareBtn.Name = "actifNonPrepareBtn";
            actifNonPrepareBtn.Padding = new Padding(14, 0, 0, 0);
            actifNonPrepareBtn.Size = new Size(276, 46);
            actifNonPrepareBtn.TabIndex = 26;
            actifNonPrepareBtn.Text = "℗ Ajouter Producteur";
            actifNonPrepareBtn.TextAlign = ContentAlignment.MiddleLeft;
            actifNonPrepareBtn.UseVisualStyleBackColor = false;
            // 
            // navPreparees
            // 
            navPreparees.BackColor = Color.FromArgb(65, 103, 39);
            navPreparees.Cursor = Cursors.Hand;
            navPreparees.FlatAppearance.BorderSize = 0;
            navPreparees.FlatStyle = FlatStyle.Flat;
            navPreparees.Font = new Font("Segoe UI", 11.5F);
            navPreparees.ForeColor = Color.White;
            navPreparees.Location = new Point(20, 584);
            navPreparees.Name = "navPreparees";
            navPreparees.Padding = new Padding(14, 0, 0, 0);
            navPreparees.Size = new Size(276, 44);
            navPreparees.TabIndex = 25;
            navPreparees.Text = "📦  Préparé";
            navPreparees.TextAlign = ContentAlignment.MiddleLeft;
            navPreparees.UseVisualStyleBackColor = false;
            navPreparees.Click += navPreparees_Click;
            // 
            // unajoutdentrepot
            // 
            unajoutdentrepot.BackColor = Color.FromArgb(65, 103, 39);
            unajoutdentrepot.Cursor = Cursors.Hand;
            unajoutdentrepot.FlatAppearance.BorderSize = 0;
            unajoutdentrepot.FlatStyle = FlatStyle.Flat;
            unajoutdentrepot.Font = new Font("Segoe UI", 11.5F);
            unajoutdentrepot.ForeColor = Color.White;
            unajoutdentrepot.Location = new Point(20, 426);
            unajoutdentrepot.Name = "unajoutdentrepot";
            unajoutdentrepot.Padding = new Padding(14, 0, 0, 0);
            unajoutdentrepot.RightToLeft = RightToLeft.No;
            unajoutdentrepot.Size = new Size(276, 44);
            unajoutdentrepot.TabIndex = 24;
            unajoutdentrepot.Text = "🏢 Ajout entrepot";
            unajoutdentrepot.TextAlign = ContentAlignment.MiddleLeft;
            unajoutdentrepot.UseVisualStyleBackColor = false;
            unajoutdentrepot.Click += unajoutdentrepot_Click;
            // 
            // nonprepare
            // 
            nonprepare.BackColor = Color.FromArgb(65, 103, 39);
            nonprepare.Cursor = Cursors.Hand;
            nonprepare.FlatAppearance.BorderSize = 0;
            nonprepare.FlatStyle = FlatStyle.Flat;
            nonprepare.Font = new Font("Segoe UI", 11.5F);
            nonprepare.ForeColor = Color.White;
            nonprepare.Location = new Point(20, 534);
            nonprepare.Name = "nonprepare";
            nonprepare.Padding = new Padding(14, 0, 0, 0);
            nonprepare.RightToLeft = RightToLeft.No;
            nonprepare.Size = new Size(276, 44);
            nonprepare.TabIndex = 23;
            nonprepare.Text = "⏳  Non préparé";
            nonprepare.TextAlign = ContentAlignment.MiddleLeft;
            nonprepare.UseVisualStyleBackColor = false;
            nonprepare.Click += button1_Click;
            // 
            // navLogs
            // 
            navLogs.BackColor = Color.FromArgb(65, 103, 39);
            navLogs.Cursor = Cursors.Hand;
            navLogs.FlatAppearance.BorderSize = 0;
            navLogs.FlatStyle = FlatStyle.Flat;
            navLogs.Font = new Font("Segoe UI", 11.5F);
            navLogs.ForeColor = Color.White;
            navLogs.Location = new Point(20, 308);
            navLogs.Name = "navLogs";
            navLogs.Padding = new Padding(14, 0, 0, 0);
            navLogs.Size = new Size(276, 44);
            navLogs.TabIndex = 20;
            navLogs.Text = "📄  Afficher les logs";
            navLogs.TextAlign = ContentAlignment.MiddleLeft;
            navLogs.UseVisualStyleBackColor = false;
            navLogs.Click += navLogs_Click;
            // 
            // navAnimal
            // 
            navAnimal.BackColor = Color.FromArgb(65, 103, 39);
            navAnimal.Cursor = Cursors.Hand;
            navAnimal.FlatAppearance.BorderSize = 0;
            navAnimal.FlatStyle = FlatStyle.Flat;
            navAnimal.Font = new Font("Segoe UI", 11.5F);
            navAnimal.ForeColor = Color.White;
            navAnimal.Location = new Point(20, 258);
            navAnimal.Name = "navAnimal";
            navAnimal.Padding = new Padding(14, 0, 0, 0);
            navAnimal.Size = new Size(276, 44);
            navAnimal.TabIndex = 19;
            navAnimal.Text = "🐄  Ajouter Animal";
            navAnimal.TextAlign = ContentAlignment.MiddleLeft;
            navAnimal.UseVisualStyleBackColor = false;
            navAnimal.Click += navAnimal_Click;
            // 
            // navInscription
            // 
            navInscription.BackColor = Color.FromArgb(65, 103, 39);
            navInscription.Cursor = Cursors.Hand;
            navInscription.FlatAppearance.BorderSize = 0;
            navInscription.FlatStyle = FlatStyle.Flat;
            navInscription.Font = new Font("Segoe UI", 11.5F);
            navInscription.ForeColor = Color.White;
            navInscription.Location = new Point(21, 169);
            navInscription.Name = "navInscription";
            navInscription.Padding = new Padding(14, 0, 0, 0);
            navInscription.Size = new Size(276, 44);
            navInscription.TabIndex = 18;
            navInscription.Text = "👤+  Inscription utilisateur";
            navInscription.TextAlign = ContentAlignment.MiddleLeft;
            navInscription.UseVisualStyleBackColor = false;
            navInscription.Click += navInscription_Click;
            // 
            // label4
            // 
            label4.BackColor = Color.FromArgb(232, 241, 211);
            label4.Font = new Font("Segoe UI Emoji", 30F);
            label4.Location = new Point(20, 16);
            label4.Name = "label4";
            label4.Size = new Size(68, 68);
            label4.TabIndex = 17;
            label4.Text = "🧀";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logoTitle
            // 
            logoTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            logoTitle.ForeColor = Color.White;
            logoTitle.Location = new Point(101, 16);
            logoTitle.Name = "logoTitle";
            logoTitle.Size = new Size(195, 55);
            logoTitle.TabIndex = 0;
            logoTitle.Text = "Eure-et-Loir\nFromage";
            // 
            // logoSubtitle
            // 
            logoSubtitle.Font = new Font("Segoe UI", 9.5F);
            logoSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            logoSubtitle.Location = new Point(101, 71);
            logoSubtitle.Name = "logoSubtitle";
            logoSubtitle.Size = new Size(195, 22);
            logoSubtitle.TabIndex = 1;
            logoSubtitle.Text = "Espace administrateur";
            // 
            // separator
            // 
            separator.BackColor = Color.FromArgb(120, 151, 99);
            separator.Location = new Point(20, 112);
            separator.Name = "separator";
            separator.Size = new Size(276, 1);
            separator.TabIndex = 2;
            // 
            // comptesLabel
            // 
            comptesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            comptesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            comptesLabel.Location = new Point(22, 132);
            comptesLabel.Name = "comptesLabel";
            comptesLabel.Size = new Size(260, 20);
            comptesLabel.TabIndex = 3;
            comptesLabel.Text = "COMPTES";
            // 
            // gestionLabel
            // 
            gestionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gestionLabel.ForeColor = Color.FromArgb(182, 206, 162);
            gestionLabel.Location = new Point(20, 235);
            gestionLabel.Name = "gestionLabel";
            gestionLabel.Size = new Size(260, 20);
            gestionLabel.TabIndex = 4;
            gestionLabel.Text = "GESTION";
            // 
            // commandesLabel
            // 
            commandesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            commandesLabel.ForeColor = Color.FromArgb(182, 206, 162);
            commandesLabel.Location = new Point(20, 490);
            commandesLabel.Name = "commandesLabel";
            commandesLabel.Size = new Size(260, 20);
            commandesLabel.TabIndex = 5;
            commandesLabel.Text = "COMMANDES";
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button2.BackColor = Color.FromArgb(65, 103, 39);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(166, 192, 143);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(20, 1009);
            button2.Name = "button2";
            button2.Size = new Size(276, 46);
            button2.TabIndex = 16;
            button2.Text = "⇥   Déconnexion";
            button2.UseVisualStyleBackColor = false;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = Color.FromArgb(250, 251, 249);
            mainPanel.Controls.Add(logo);
            mainPanel.Controls.Add(roleBadgeLabel);
            mainPanel.Controls.Add(formCard);
            mainPanel.Location = new Point(319, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1753, 1082);
            mainPanel.TabIndex = 0;
            // 
            // logo
            // 
            logo.BackColor = Color.White;
            logo.Image = Properties.Resources.brandlogo;
            logo.Location = new Point(623, 32);
            logo.Name = "logo";
            logo.Size = new Size(275, 238);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.White;
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(1543, 32);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(148, 38);
            roleBadgeLabel.TabIndex = 1;
            roleBadgeLabel.Text = "👤  Administrateur";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // formCard
            // 
            formCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            formCard.BackColor = Color.White;
            formCard.BorderStyle = BorderStyle.FixedSingle;
            formCard.Controls.Add(cardTitle);
            formCard.Controls.Add(label1);
            formCard.Controls.Add(NomTB);
            formCard.Controls.Add(label3);
            formCard.Controls.Add(TelephoneTB);
            formCard.Controls.Add(label2);
            formCard.Controls.Add(AdresseTB);
            formCard.Controls.Add(villeproducteur);
            formCard.Controls.Add(ville);
            formCard.Controls.Add(EnregistrezB);
            formCard.Location = new Point(451, 291);
            formCard.Name = "formCard";
            formCard.Size = new Size(647, 691);
            formCard.TabIndex = 2;
            // 
            // cardTitle
            // 
            cardTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(24, 28, 22);
            cardTitle.Location = new Point(70, 30);
            cardTitle.Name = "cardTitle";
            cardTitle.Size = new Size(500, 48);
            cardTitle.TabIndex = 0;
            cardTitle.Text = "Ajouter un producteur";
            cardTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(35, 42, 32);
            label1.Location = new Point(100, 105);
            label1.Name = "label1";
            label1.Size = new Size(436, 24);
            label1.TabIndex = 1;
            label1.Text = "Nom du producteur";
            // 
            // NomTB
            // 
            NomTB.BackColor = Color.White;
            NomTB.BorderStyle = BorderStyle.FixedSingle;
            NomTB.Font = new Font("Segoe UI", 11.5F);
            NomTB.Location = new Point(100, 133);
            NomTB.Name = "NomTB";
            NomTB.PlaceholderText = "Nom du producteur";
            NomTB.Size = new Size(436, 28);
            NomTB.TabIndex = 0;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(35, 42, 32);
            label3.Location = new Point(100, 180);
            label3.Name = "label3";
            label3.Size = new Size(436, 24);
            label3.TabIndex = 2;
            label3.Text = "Téléphone";
            // 
            // TelephoneTB
            // 
            TelephoneTB.BackColor = Color.White;
            TelephoneTB.BorderStyle = BorderStyle.FixedSingle;
            TelephoneTB.Font = new Font("Segoe UI", 11.5F);
            TelephoneTB.Location = new Point(100, 208);
            TelephoneTB.Name = "TelephoneTB";
            TelephoneTB.PlaceholderText = "Numéro de téléphone";
            TelephoneTB.Size = new Size(436, 28);
            TelephoneTB.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(35, 42, 32);
            label2.Location = new Point(100, 255);
            label2.Name = "label2";
            label2.Size = new Size(436, 24);
            label2.TabIndex = 3;
            label2.Text = "Adresse";
            // 
            // AdresseTB
            // 
            AdresseTB.BackColor = Color.White;
            AdresseTB.BorderStyle = BorderStyle.FixedSingle;
            AdresseTB.Font = new Font("Segoe UI", 11.5F);
            AdresseTB.Location = new Point(100, 283);
            AdresseTB.Name = "AdresseTB";
            AdresseTB.PlaceholderText = "Adresse du producteur";
            AdresseTB.Size = new Size(436, 28);
            AdresseTB.TabIndex = 2;
            // 
            // villeproducteur
            // 
            villeproducteur.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            villeproducteur.ForeColor = Color.FromArgb(35, 42, 32);
            villeproducteur.Location = new Point(100, 330);
            villeproducteur.Name = "villeproducteur";
            villeproducteur.Size = new Size(436, 24);
            villeproducteur.TabIndex = 4;
            villeproducteur.Text = "Ville";
            // 
            // ville
            // 
            ville.BackColor = Color.White;
            ville.BorderStyle = BorderStyle.FixedSingle;
            ville.Font = new Font("Segoe UI", 11.5F);
            ville.Location = new Point(100, 358);
            ville.Name = "ville";
            ville.PlaceholderText = "Ville du producteur";
            ville.Size = new Size(436, 28);
            ville.TabIndex = 3;
            // 
            // EnregistrezB
            // 
            EnregistrezB.BackColor = Color.FromArgb(92, 134, 48);
            EnregistrezB.Cursor = Cursors.Hand;
            EnregistrezB.FlatAppearance.BorderSize = 0;
            EnregistrezB.FlatStyle = FlatStyle.Flat;
            EnregistrezB.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            EnregistrezB.ForeColor = Color.White;
            EnregistrezB.Location = new Point(100, 455);
            EnregistrezB.Name = "EnregistrezB";
            EnregistrezB.Size = new Size(436, 52);
            EnregistrezB.TabIndex = 4;
            EnregistrezB.Text = "✔   Enregistrer le producteur";
            EnregistrezB.UseVisualStyleBackColor = false;
            EnregistrezB.Click += EnregistrezB_Click;
            // 
            // yellowLine
            // 
            yellowLine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            yellowLine.BackColor = Color.FromArgb(241, 187, 30);
            yellowLine.Location = new Point(316, 0);
            yellowLine.Name = "yellowLine";
            yellowLine.Size = new Size(6, 1082);
            yellowLine.TabIndex = 1;
            // 
            // AjoutProducteur
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(2072, 1082);
            Controls.Add(mainPanel);
            Controls.Add(yellowLine);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 750);
            Name = "AjoutProducteur";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administration - Ajout producteur";
            Load += AjoutProducteur_Load;
            sidebar.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            formCard.ResumeLayout(false);
            formCard.PerformLayout();
            ResumeLayout(false);
        }

        private void ConfigureNavButton(Button btn, string text, int y, bool selected = false)
        {
            btn.BackColor = selected ? Color.White : Color.FromArgb(65, 103, 39);
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 11.5F, selected ? FontStyle.Bold : FontStyle.Regular);
            btn.ForeColor = selected ? Color.FromArgb(49, 83, 29) : Color.White;
            btn.Location = new Point(20, y);
            btn.Padding = new Padding(14, 0, 0, 0);
            btn.Size = new Size(276, 40);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }

        
        private void CentrerFormulaire()
        {
            formCard.Left = (mainPanel.ClientSize.Width - formCard.Width) / 2;
            formCard.Top = (mainPanel.ClientSize.Height - formCard.Height) / 2;

        }
        #endregion

        private Label label4;
        private Button navInscription;
        private Button navAnimal;
        private Button navLogs;
        private Button nonprepare;
        private Button unajoutdentrepot;
        private Button navPreparees;
        private Button actifNonPrepareBtn;
        private Button navLivrees;
        private Button deconnexion;
        private Button livraison_;
    }
}
