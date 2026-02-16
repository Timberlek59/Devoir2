namespace Devoir2
{
    partial class Form2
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
            pnlCadre = new Panel();
            picLogo = new PictureBox();
            lblTitre = new Label();
            lblVersion = new Label();
            lblCopyright = new Label();
            lblDescription = new Label();
            btnConfirmer = new Button();
            pnlCadre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlCadre
            // 
            pnlCadre.BorderStyle = BorderStyle.FixedSingle;
            pnlCadre.Controls.Add(btnConfirmer);
            pnlCadre.Controls.Add(lblDescription);
            pnlCadre.Controls.Add(lblCopyright);
            pnlCadre.Controls.Add(lblVersion);
            pnlCadre.Controls.Add(lblTitre);
            pnlCadre.Controls.Add(picLogo);
            pnlCadre.Location = new Point(155, 28);
            pnlCadre.Name = "pnlCadre";
            pnlCadre.Size = new Size(486, 369);
            pnlCadre.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Capture_d_écran_2026_02_10_112057;
            picLogo.Location = new Point(60, 74);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(100, 50);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Location = new Point(224, 74);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(138, 15);
            lblTitre.TabIndex = 1;
            lblTitre.Text = "Premières Manipulations";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(224, 110);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(131, 15);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "Version sous alpha 1.0.0";
            // 
            // lblCopyright
            // 
            lblCopyright.AutoSize = true;
            lblCopyright.Location = new Point(179, 185);
            lblCopyright.Name = "lblCopyright";
            lblCopyright.Size = new Size(99, 15);
            lblCopyright.TabIndex = 3;
            lblCopyright.Text = "CopyRight NADA";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(81, 230);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(333, 15);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Et l'application se dit un truc j'ai la flemme de tout écrire mdrr";
            // 
            // btnConfirmer
            // 
            btnConfirmer.Location = new Point(203, 291);
            btnConfirmer.Name = "btnConfirmer";
            btnConfirmer.Size = new Size(75, 23);
            btnConfirmer.TabIndex = 5;
            btnConfirmer.Text = "Confirmer";
            btnConfirmer.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlCadre);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form2";
            Text = "Form2";
            pnlCadre.ResumeLayout(false);
            pnlCadre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCadre;
        private Label lblTitre;
        private PictureBox picLogo;
        private Label lblCopyright;
        private Label lblVersion;
        private Button btnConfirmer;
        private Label lblDescription;
    }
}