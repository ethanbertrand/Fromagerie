namespace Fromagerie
{
    partial class AjoutProducteur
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
            label3 = new Label();
            NomTB = new TextBox();
            TelephoneTB = new TextBox();
            AdresseTB = new TextBox();
            EnregistrezB = new Button();
            ville = new TextBox();
            villeproducteur = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 126);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 0;
            label1.Text = "Nom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(617, 126);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 1;
            label2.Text = "Adresse";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(331, 126);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 2;
            label3.Text = "Téléphone";
            // 
            // NomTB
            // 
            NomTB.Location = new Point(49, 161);
            NomTB.Margin = new Padding(3, 2, 3, 2);
            NomTB.Name = "NomTB";
            NomTB.Size = new Size(133, 23);
            NomTB.TabIndex = 3;
            // 
            // TelephoneTB
            // 
            TelephoneTB.Location = new Point(298, 161);
            TelephoneTB.Margin = new Padding(3, 2, 3, 2);
            TelephoneTB.Name = "TelephoneTB";
            TelephoneTB.Size = new Size(133, 23);
            TelephoneTB.TabIndex = 4;
            // 
            // AdresseTB
            // 
            AdresseTB.Location = new Point(557, 161);
            AdresseTB.Margin = new Padding(3, 2, 3, 2);
            AdresseTB.Name = "AdresseTB";
            AdresseTB.Size = new Size(201, 23);
            AdresseTB.TabIndex = 5;
            // 
            // EnregistrezB
            // 
            EnregistrezB.Location = new Point(396, 341);
            EnregistrezB.Margin = new Padding(3, 2, 3, 2);
            EnregistrezB.Name = "EnregistrezB";
            EnregistrezB.Size = new Size(82, 22);
            EnregistrezB.TabIndex = 6;
            EnregistrezB.Text = "Enregistrez";
            EnregistrezB.UseVisualStyleBackColor = true;
            EnregistrezB.Click += EnregistrezB_Click;
            // 
            // ville
            // 
            ville.Location = new Point(331, 280);
            ville.Margin = new Padding(3, 2, 3, 2);
            ville.Name = "ville";
            ville.Size = new Size(201, 23);
            ville.TabIndex = 7;
            // 
            // villeproducteur
            // 
            villeproducteur.AutoSize = true;
            villeproducteur.Location = new Point(420, 251);
            villeproducteur.Name = "villeproducteur";
            villeproducteur.Size = new Size(29, 15);
            villeproducteur.TabIndex = 8;
            villeproducteur.Text = "Ville";
            // 
            // AjoutProducteur
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 664);
            Controls.Add(villeproducteur);
            Controls.Add(ville);
            Controls.Add(EnregistrezB);
            Controls.Add(AdresseTB);
            Controls.Add(TelephoneTB);
            Controls.Add(NomTB);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "AjoutProducteur";
            Text = "AjoutProducteur";
            Load += AjoutProducteur_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox NomTB;
        private TextBox TelephoneTB;
        private TextBox AdresseTB;
        private Button EnregistrezB;
        private TextBox ville;
        private Label villeproducteur;
    }
}