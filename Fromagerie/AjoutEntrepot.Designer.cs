namespace Fromagerie
{
    partial class AjoutEntrepot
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            NomTB = new TextBox();
            NbZoneTB = new TextBox();
            EnregistrerB = new Button();
            adresseentrepot = new TextBox();
            villeentrepot = new TextBox();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(122, 85);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 0;
            label1.Text = "Nom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(277, 85);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 1;
            label2.Text = "Nombre de zone";
            // 
            // NomTB
            // 
            NomTB.Location = new Point(84, 109);
            NomTB.Margin = new Padding(3, 2, 3, 2);
            NomTB.Name = "NomTB";
            NomTB.Size = new Size(110, 23);
            NomTB.TabIndex = 2;
            // 
            // NbZoneTB
            // 
            NbZoneTB.Location = new Point(259, 109);
            NbZoneTB.Margin = new Padding(3, 2, 3, 2);
            NbZoneTB.Name = "NbZoneTB";
            NbZoneTB.Size = new Size(139, 23);
            NbZoneTB.TabIndex = 3;
            // 
            // EnregistrerB
            // 
            EnregistrerB.Location = new Point(310, 264);
            EnregistrerB.Margin = new Padding(3, 2, 3, 2);
            EnregistrerB.Name = "EnregistrerB";
            EnregistrerB.Size = new Size(121, 27);
            EnregistrerB.TabIndex = 4;
            EnregistrerB.Text = "Enregistrer";
            EnregistrerB.UseVisualStyleBackColor = true;
            EnregistrerB.Click += EnregistrerB_Click;
            // 
            // adresseentrepot
            // 
            adresseentrepot.Location = new Point(465, 109);
            adresseentrepot.Name = "adresseentrepot";
            adresseentrepot.Size = new Size(139, 23);
            adresseentrepot.TabIndex = 5;
            // 
            // villeentrepot
            // 
            villeentrepot.Location = new Point(658, 109);
            villeentrepot.Name = "villeentrepot";
            villeentrepot.Size = new Size(139, 23);
            villeentrepot.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(518, 85);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 7;
            label3.Text = "Adresse";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(719, 85);
            label4.Name = "label4";
            label4.Size = new Size(29, 15);
            label4.TabIndex = 8;
            label4.Text = "Ville";
            // 
            // AjoutEntrepot
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 734);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(villeentrepot);
            Controls.Add(adresseentrepot);
            Controls.Add(EnregistrerB);
            Controls.Add(NbZoneTB);
            Controls.Add(NomTB);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "AjoutEntrepot";
            Text = "AjoutEntrepot";
            Load += AjoutEntrepot_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox NomTB;
        private TextBox NbZoneTB;
        private Button EnregistrerB;
        private TextBox adresseentrepot;
        private TextBox villeentrepot;
        private Label label3;
        private Label label4;
    }
}