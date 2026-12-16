
namespace Fromagerie
{
    partial class Histoire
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
        private Panel yellowLine;
        private Panel storyCard;
        private Panel cardAccent;
        private Label label1;
        private Button button1;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Histoire));
            yellowLine = new Panel();
            storyCard = new Panel();
            cardAccent = new Panel();
            label1 = new Label();
            button1 = new Button();
            pageSubtitle = new Label();
            pageTitle = new Label();
            logo = new Label();
            headerPanel = new Panel();
            roleBadgeLabel = new Label();
            storyCard.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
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
            // storyCard
            // 
            storyCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            storyCard.BackColor = Color.White;
            storyCard.BorderStyle = BorderStyle.FixedSingle;
            storyCard.Controls.Add(cardAccent);
            storyCard.Controls.Add(label1);
            storyCard.Location = new Point(44, 134);
            storyCard.Name = "storyCard";
            storyCard.Size = new Size(1192, 590);
            storyCard.TabIndex = 2;
            // 
            // cardAccent
            // 
            cardAccent.BackColor = Color.FromArgb(241, 187, 30);
            cardAccent.Dock = DockStyle.Top;
            cardAccent.Location = new Point(0, 0);
            cardAccent.Name = "cardAccent";
            cardAccent.Size = new Size(1190, 6);
            cardAccent.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.FromArgb(45, 52, 39);
            label1.Location = new Point(32, 26);
            label1.Name = "label1";
            label1.Padding = new Padding(8);
            label1.Size = new Size(1126, 540);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom;
            button1.BackColor = Color.FromArgb(92, 134, 48);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(515, 748);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(275, 52);
            button1.TabIndex = 3;
            button1.Text = "←  Retour à la page acheteur";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pageSubtitle
            // 
            pageSubtitle.BackColor = Color.Transparent;
            pageSubtitle.Font = new Font("Segoe UI", 10.5F);
            pageSubtitle.ForeColor = Color.FromArgb(196, 218, 177);
            pageSubtitle.Location = new Point(126, 58);
            pageSubtitle.Name = "pageSubtitle";
            pageSubtitle.Size = new Size(820, 24);
            pageSubtitle.TabIndex = 2;
            pageSubtitle.Text = "Notre terroir, notre savoir-faire et l'histoire de nos fromages";
            // 
            // pageTitle
            // 
            pageTitle.BackColor = Color.Transparent;
            pageTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            pageTitle.ForeColor = Color.White;
            pageTitle.Location = new Point(126, 16);
            pageTitle.Name = "pageTitle";
            pageTitle.Size = new Size(820, 40);
            pageTitle.TabIndex = 1;
            pageTitle.Text = "Histoire — Eure-et-Loir Fromage";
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
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(65, 103, 39);
            headerPanel.Controls.Add(roleBadgeLabel);
            headerPanel.Controls.Add(logo);
            headerPanel.Controls.Add(pageTitle);
            headerPanel.Controls.Add(pageSubtitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1280, 100);
            headerPanel.TabIndex = 0;
            // 
            // roleBadgeLabel
            // 
            roleBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleBadgeLabel.BackColor = Color.FromArgb(250, 251, 249);
            roleBadgeLabel.BorderStyle = BorderStyle.FixedSingle;
            roleBadgeLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            roleBadgeLabel.ForeColor = Color.FromArgb(35, 42, 32);
            roleBadgeLabel.Location = new Point(1088, 24);
            roleBadgeLabel.Name = "roleBadgeLabel";
            roleBadgeLabel.Size = new Size(170, 36);
            roleBadgeLabel.TabIndex = 3;
            roleBadgeLabel.Text = "📜 Histoire";
            roleBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Histoire
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(250, 251, 249);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1280, 826);
            Controls.Add(button1);
            Controls.Add(storyCard);
            Controls.Add(yellowLine);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(900, 620);
            Name = "Histoire";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Histoire";
            Load += Histoire_Load;
            storyCard.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label pageSubtitle;
        private Label pageTitle;
        private Label logo;
        private Panel headerPanel;
        private Label roleBadgeLabel;
    }
}
