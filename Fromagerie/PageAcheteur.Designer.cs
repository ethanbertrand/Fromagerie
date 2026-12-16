
using System.Drawing;
using System.Windows.Forms;

namespace Fromagerie
{
    partial class catalogue
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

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

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;

        private TableLayoutPanel imagefond;
        private TableLayoutPanel cardsLayout;
        private TableLayoutPanel histoireContent;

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

        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;

        private Button button1;
        private Button livraison;
        private Button livrer;
        private Button btnDeconnexion;
        private Button chemincatalogue;

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            label6 = new Label();
            logo = new Label();
            brandTitle = new Label();
            brandSubtitle = new Label();
            btnDeconnexion = new Button();
            yellowLine = new Panel();
            imagefond = new TableLayoutPanel();
            welcomeCard = new Panel();
            labelBienvenue = new Label();
            label2 = new Label();
            roleBadgeLabel = new Label();
            cardHistoire = new Panel();
            histoireContent = new TableLayoutPanel();
            button1 = new Button();
            histDesc = new Label();
            histTitle = new Label();
            accentHistoire = new Panel();
            cardsLayout = new TableLayoutPanel();
            panel1 = new Panel();
            button4 = new Button();
            label3 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            button5 = new Button();
            label5 = new Label();
            label4 = new Label();
            panel4 = new Panel();
            cardLivraison = new Panel();
            button6 = new Button();
            livraison = new Button();
            livDesc = new Label();
            livTitle = new Label();
            accentLivraison = new Panel();
            cardLivrees = new Panel();
            button7 = new Button();
            livrer = new Button();
            livreesDesc = new Label();
            livreesTitle = new Label();
            accentLivrees = new Panel();
            chemincatalogue = new Button();
            button2 = new Button();
            headerPanel.SuspendLayout();
            imagefond.SuspendLayout();
            welcomeCard.SuspendLayout();
            cardHistoire.SuspendLayout();
            histoireContent.SuspendLayout();
            cardsLayout.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            cardLivraison.SuspendLayout();
            cardLivrees.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(65, 103, 39);
            headerPanel.Controls.Add(label6);
            headerPanel.Controls.Add(logo);
            headerPanel.Controls.Add(brandTitle);
            headerPanel.Controls.Add(brandSubtitle);
            headerPanel.Controls.Add(btnDeconnexion);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1400, 100);
            headerPanel.TabIndex = 2;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.BackColor = Color.FromArgb(250, 251, 249);
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(35, 42, 32);
            label6.Location = new Point(1169, 17);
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
            brandTitle.Text = "Eure-et-Loir Fromage";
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
            btnDeconnexion.Location = new Point(2390, 25);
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
            yellowLine.Size = new Size(1400, 6);
            yellowLine.TabIndex = 1;
            // 
            // imagefond
            // 
            imagefond.BackColor = Color.FromArgb(250, 251, 249);
            imagefond.BackgroundImage = Properties.Resources.fromage;
            imagefond.BackgroundImageLayout = ImageLayout.Stretch;
            imagefond.ColumnCount = 1;
            imagefond.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            imagefond.Controls.Add(welcomeCard, 0, 0);
            imagefond.Controls.Add(cardHistoire, 0, 1);
            imagefond.Controls.Add(cardsLayout, 0, 2);
            imagefond.Controls.Add(chemincatalogue, 0, 3);
            imagefond.Controls.Add(button2, 0, 4);
            imagefond.Dock = DockStyle.Fill;
            imagefond.Location = new Point(0, 106);
            imagefond.Name = "imagefond";
            imagefond.Padding = new Padding(30, 20, 30, 20);
            imagefond.RowCount = 5;
            imagefond.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
            imagefond.RowStyles.Add(new RowStyle(SizeType.Absolute, 145F));
            imagefond.RowStyles.Add(new RowStyle(SizeType.Absolute, 320F));
            imagefond.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            imagefond.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            imagefond.Size = new Size(1400, 744);
            imagefond.TabIndex = 0;
            imagefond.Paint += mainLayout_Paint;
            // 
            // welcomeCard
            // 
            welcomeCard.BackColor = Color.White;
            welcomeCard.BorderStyle = BorderStyle.FixedSingle;
            welcomeCard.Controls.Add(labelBienvenue);
            welcomeCard.Controls.Add(label2);
            welcomeCard.Controls.Add(roleBadgeLabel);
            welcomeCard.Dock = DockStyle.Fill;
            welcomeCard.Location = new Point(30, 20);
            welcomeCard.Margin = new Padding(0, 0, 0, 12);
            welcomeCard.Name = "welcomeCard";
            welcomeCard.Size = new Size(1340, 93);
            welcomeCard.TabIndex = 0;
            // 
            // labelBienvenue
            // 
            labelBienvenue.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            labelBienvenue.ForeColor = Color.FromArgb(24, 28, 22);
            labelBienvenue.Location = new Point(22, 15);
            labelBienvenue.Name = "labelBienvenue";
            labelBienvenue.Size = new Size(850, 35);
            labelBienvenue.TabIndex = 0;
            labelBienvenue.Text = "Bienvenue sur le site Internet d'Eure-et-Loir Fromage !!!";
            labelBienvenue.Click += labelBienvenue_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(100, 110, 98);
            label2.Location = new Point(22, 55);
            label2.Name = "label2";
            label2.Size = new Size(2188, 35);
            label2.TabIndex = 1;
            label2.Text = "Découvrez notre histoire, suivez vos livraisons, retrouvez vos commandes livrées ainsi que le catalogue complet des fromages !";
            label2.Click += label2_Click;
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.FromArgb(250, 251, 249);
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(2318, 25);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(150, 36);
            roleBadgeLabel.TabIndex = 2;
            roleBadgeLabel.Text = "\U0001f6d2  Client";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardHistoire
            // 
            cardHistoire.BackColor = Color.White;
            cardHistoire.BorderStyle = BorderStyle.FixedSingle;
            cardHistoire.Controls.Add(histoireContent);
            cardHistoire.Controls.Add(histDesc);
            cardHistoire.Controls.Add(histTitle);
            cardHistoire.Controls.Add(accentHistoire);
            cardHistoire.Dock = DockStyle.Fill;
            cardHistoire.Location = new Point(30, 125);
            cardHistoire.Margin = new Padding(0, 0, 0, 12);
            cardHistoire.Name = "cardHistoire";
            cardHistoire.Size = new Size(1340, 133);
            cardHistoire.TabIndex = 1;
            // 
            // histoireContent
            // 
            histoireContent.ColumnCount = 1;
            histoireContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            histoireContent.Controls.Add(button1, 0, 0);
            histoireContent.Dock = DockStyle.Fill;
            histoireContent.Location = new Point(0, 73);
            histoireContent.Name = "histoireContent";
            histoireContent.RowCount = 1;
            histoireContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            histoireContent.Size = new Size(1338, 58);
            histoireContent.TabIndex = 0;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.FromArgb(92, 134, 48);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(569, 11);
            button1.Name = "button1";
            button1.Size = new Size(200, 36);
            button1.TabIndex = 0;
            button1.Text = "Découvrir l'histoire";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // histDesc
            // 
            histDesc.Dock = DockStyle.Top;
            histDesc.Font = new Font("Segoe UI", 9F);
            histDesc.ForeColor = Color.FromArgb(100, 110, 98);
            histDesc.Location = new Point(0, 43);
            histDesc.Name = "histDesc";
            histDesc.Size = new Size(1338, 30);
            histDesc.TabIndex = 1;
            histDesc.Text = "Plongez dans l'histoire d'Eure-et-Loir Fromage et découvrez notre fabrication artisanale.";
            histDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // histTitle
            // 
            histTitle.Dock = DockStyle.Top;
            histTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            histTitle.ForeColor = Color.FromArgb(24, 28, 22);
            histTitle.Location = new Point(0, 5);
            histTitle.Name = "histTitle";
            histTitle.Size = new Size(1338, 38);
            histTitle.TabIndex = 2;
            histTitle.Text = "📖  Notre histoire";
            histTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // accentHistoire
            // 
            accentHistoire.BackColor = Color.FromArgb(92, 134, 48);
            accentHistoire.Dock = DockStyle.Top;
            accentHistoire.Location = new Point(0, 0);
            accentHistoire.Name = "accentHistoire";
            accentHistoire.Size = new Size(1338, 5);
            accentHistoire.TabIndex = 3;
            // 
            // cardsLayout
            // 
            cardsLayout.BackColor = Color.Transparent;
            cardsLayout.ColumnCount = 4;
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.Controls.Add(panel1, 0, 0);
            cardsLayout.Controls.Add(panel3, 1, 0);
            cardsLayout.Controls.Add(cardLivraison, 2, 0);
            cardsLayout.Controls.Add(cardLivrees, 3, 0);
            cardsLayout.Dock = DockStyle.Fill;
            cardsLayout.Location = new Point(33, 273);
            cardsLayout.Name = "cardsLayout";
            cardsLayout.Padding = new Padding(0, 35, 0, 0);
            cardsLayout.RowCount = 1;
            cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardsLayout.Size = new Size(1334, 314);
            cardsLayout.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(6, 41);
            panel1.Margin = new Padding(6);
            panel1.Name = "panel1";
            panel1.Size = new Size(321, 267);
            panel1.TabIndex = 0;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.None;
            button4.BackColor = Color.FromArgb(92, 134, 48);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(56, 154);
            button4.Name = "button4";
            button4.Size = new Size(200, 46);
            button4.TabIndex = 4;
            button4.Text = "Voir commandes non préparées";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("Segoe UI", 8F);
            label3.ForeColor = Color.FromArgb(100, 110, 98);
            label3.Location = new Point(0, 43);
            label3.Name = "label3";
            label3.Padding = new Padding(8, 2, 8, 2);
            label3.Size = new Size(319, 45);
            label3.TabIndex = 1;
            label3.Text = "Vos commandes en attente de préparation.";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(24, 28, 22);
            label1.Location = new Point(0, 5);
            label1.Name = "label1";
            label1.Padding = new Padding(6, 2, 6, 0);
            label1.Size = new Size(319, 38);
            label1.TabIndex = 2;
            label1.Text = "⏳  Commandes non préparées";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(92, 134, 48);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(319, 5);
            panel2.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(button5);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(339, 41);
            panel3.Margin = new Padding(6);
            panel3.Name = "panel3";
            panel3.Size = new Size(321, 267);
            panel3.TabIndex = 1;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.None;
            button5.BackColor = Color.FromArgb(92, 134, 48);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(62, 154);
            button5.Name = "button5";
            button5.Size = new Size(200, 46);
            button5.TabIndex = 5;
            button5.Text = "Voir commandes préparées";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Segoe UI", 8F);
            label5.ForeColor = Color.FromArgb(100, 110, 98);
            label5.Location = new Point(0, 43);
            label5.Name = "label5";
            label5.Padding = new Padding(8, 2, 8, 2);
            label5.Size = new Size(319, 45);
            label5.TabIndex = 1;
            label5.Text = "Vos commandes prêtes à être expédiées.";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(24, 28, 22);
            label4.Location = new Point(0, 5);
            label4.Name = "label4";
            label4.Padding = new Padding(6, 2, 6, 0);
            label4.Size = new Size(319, 38);
            label4.TabIndex = 2;
            label4.Text = "📦  Commandes préparées";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(92, 134, 48);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(319, 5);
            panel4.TabIndex = 3;
            // 
            // cardLivraison
            // 
            cardLivraison.BackColor = Color.White;
            cardLivraison.BorderStyle = BorderStyle.FixedSingle;
            cardLivraison.Controls.Add(button6);
            cardLivraison.Controls.Add(livraison);
            cardLivraison.Controls.Add(livDesc);
            cardLivraison.Controls.Add(livTitle);
            cardLivraison.Controls.Add(accentLivraison);
            cardLivraison.Dock = DockStyle.Fill;
            cardLivraison.Location = new Point(672, 41);
            cardLivraison.Margin = new Padding(6);
            cardLivraison.Name = "cardLivraison";
            cardLivraison.Size = new Size(321, 267);
            cardLivraison.TabIndex = 2;
            // 
            // button6
            // 
            button6.Anchor = AnchorStyles.None;
            button6.BackColor = Color.FromArgb(92, 134, 48);
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(58, 154);
            button6.Name = "button6";
            button6.Size = new Size(200, 46);
            button6.TabIndex = 5;
            button6.Text = "Voir commandes en cours de livraison";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // livraison
            // 
            livraison.Anchor = AnchorStyles.Bottom;
            livraison.BackColor = Color.FromArgb(92, 134, 48);
            livraison.Cursor = Cursors.Hand;
            livraison.FlatAppearance.BorderSize = 0;
            livraison.FlatStyle = FlatStyle.Flat;
            livraison.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            livraison.ForeColor = Color.White;
            livraison.Location = new Point(124, 380);
            livraison.Name = "livraison";
            livraison.Size = new Size(175, 34);
            livraison.TabIndex = 0;
            livraison.Text = "Suivre ma livraison";
            livraison.UseVisualStyleBackColor = false;
            livraison.Click += livraison_Click;
            // 
            // livDesc
            // 
            livDesc.Dock = DockStyle.Top;
            livDesc.Font = new Font("Segoe UI", 8F);
            livDesc.ForeColor = Color.FromArgb(100, 110, 98);
            livDesc.Location = new Point(0, 43);
            livDesc.Name = "livDesc";
            livDesc.Padding = new Padding(8, 2, 8, 2);
            livDesc.Size = new Size(319, 45);
            livDesc.TabIndex = 1;
            livDesc.Text = "Suivez l'acheminement de vos commandes.";
            livDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // livTitle
            // 
            livTitle.Dock = DockStyle.Top;
            livTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            livTitle.ForeColor = Color.FromArgb(24, 28, 22);
            livTitle.Location = new Point(0, 5);
            livTitle.Name = "livTitle";
            livTitle.Padding = new Padding(6, 2, 6, 0);
            livTitle.Size = new Size(319, 38);
            livTitle.TabIndex = 2;
            livTitle.Text = "🚚  Suivi de livraison";
            livTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // accentLivraison
            // 
            accentLivraison.BackColor = Color.FromArgb(92, 134, 48);
            accentLivraison.Dock = DockStyle.Top;
            accentLivraison.Location = new Point(0, 0);
            accentLivraison.Name = "accentLivraison";
            accentLivraison.Size = new Size(319, 5);
            accentLivraison.TabIndex = 3;
            // 
            // cardLivrees
            // 
            cardLivrees.BackColor = Color.White;
            cardLivrees.BorderStyle = BorderStyle.FixedSingle;
            cardLivrees.Controls.Add(button7);
            cardLivrees.Controls.Add(livrer);
            cardLivrees.Controls.Add(livreesDesc);
            cardLivrees.Controls.Add(livreesTitle);
            cardLivrees.Controls.Add(accentLivrees);
            cardLivrees.Dock = DockStyle.Fill;
            cardLivrees.Location = new Point(1005, 41);
            cardLivrees.Margin = new Padding(6);
            cardLivrees.Name = "cardLivrees";
            cardLivrees.Size = new Size(323, 267);
            cardLivrees.TabIndex = 3;
            // 
            // button7
            // 
            button7.Anchor = AnchorStyles.None;
            button7.BackColor = Color.FromArgb(92, 134, 48);
            button7.Cursor = Cursors.Hand;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button7.ForeColor = Color.White;
            button7.Location = new Point(63, 154);
            button7.Name = "button7";
            button7.Size = new Size(200, 46);
            button7.TabIndex = 5;
            button7.Text = "Voir commandes livrées";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // livrer
            // 
            livrer.Anchor = AnchorStyles.Bottom;
            livrer.BackColor = Color.FromArgb(92, 134, 48);
            livrer.Cursor = Cursors.Hand;
            livrer.FlatAppearance.BorderSize = 0;
            livrer.FlatStyle = FlatStyle.Flat;
            livrer.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            livrer.ForeColor = Color.White;
            livrer.Location = new Point(125, 380);
            livrer.Name = "livrer";
            livrer.Size = new Size(175, 34);
            livrer.TabIndex = 0;
            livrer.Text = "Commandes livrées";
            livrer.UseVisualStyleBackColor = false;
            livrer.Click += livrer_Click;
            // 
            // livreesDesc
            // 
            livreesDesc.Dock = DockStyle.Top;
            livreesDesc.Font = new Font("Segoe UI", 8F);
            livreesDesc.ForeColor = Color.FromArgb(100, 110, 98);
            livreesDesc.Location = new Point(0, 43);
            livreesDesc.Name = "livreesDesc";
            livreesDesc.Padding = new Padding(8, 2, 8, 2);
            livreesDesc.Size = new Size(321, 45);
            livreesDesc.TabIndex = 1;
            livreesDesc.Text = "Retrouvez vos commandes déjà reçues.";
            livreesDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // livreesTitle
            // 
            livreesTitle.Dock = DockStyle.Top;
            livreesTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            livreesTitle.ForeColor = Color.FromArgb(24, 28, 22);
            livreesTitle.Location = new Point(0, 5);
            livreesTitle.Name = "livreesTitle";
            livreesTitle.Padding = new Padding(6, 2, 6, 0);
            livreesTitle.Size = new Size(321, 38);
            livreesTitle.TabIndex = 2;
            livreesTitle.Text = "✔  Commandes livrées";
            livreesTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // accentLivrees
            // 
            accentLivrees.BackColor = Color.FromArgb(92, 134, 48);
            accentLivrees.Dock = DockStyle.Top;
            accentLivrees.Location = new Point(0, 0);
            accentLivrees.Name = "accentLivrees";
            accentLivrees.Size = new Size(321, 5);
            accentLivrees.TabIndex = 3;
            // 
            // chemincatalogue
            // 
            chemincatalogue.Location = new Point(33, 593);
            chemincatalogue.Name = "chemincatalogue";
            chemincatalogue.Size = new Size(75, 23);
            chemincatalogue.TabIndex = 3;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.None;
            button2.BackColor = Color.FromArgb(92, 134, 48);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(600, 663);
            button2.Name = "button2";
            button2.Size = new Size(200, 36);
            button2.TabIndex = 4;
            button2.Text = "Découvrir l'histoire";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // catalogue
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 251, 249);
            ClientSize = new Size(1400, 850);
            Controls.Add(imagefond);
            Controls.Add(yellowLine);
            Controls.Add(headerPanel);
            MinimumSize = new Size(1050, 700);
            Name = "catalogue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Eure-et-Loir Fromage";
            Load += PageAjoutCommande_Load;
            headerPanel.ResumeLayout(false);
            imagefond.ResumeLayout(false);
            welcomeCard.ResumeLayout(false);
            cardHistoire.ResumeLayout(false);
            histoireContent.ResumeLayout(false);
            cardsLayout.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            cardLivraison.ResumeLayout(false);
            cardLivrees.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Label label6;
        private Button button2;
    }
}
