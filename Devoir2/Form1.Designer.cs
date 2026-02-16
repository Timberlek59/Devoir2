namespace Devoir2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            controlesToolStripMenuItem = new ToolStripMenuItem();
            applicationsToolStripMenuItem = new ToolStripMenuItem();
            aideToolStripMenuItem = new ToolStripMenuItem();
            itemListe = new ToolStripMenuItem();
            itemProgression = new ToolStripMenuItem();
            itemQuitter = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            itemEditeur = new ToolStripMenuItem();
            itemApropos = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { controlesToolStripMenuItem, applicationsToolStripMenuItem, aideToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // controlesToolStripMenuItem
            // 
            controlesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { itemListe, itemProgression, toolStripSeparator1, itemQuitter });
            controlesToolStripMenuItem.Name = "controlesToolStripMenuItem";
            controlesToolStripMenuItem.Size = new Size(70, 20);
            controlesToolStripMenuItem.Text = "&Controles";
            // 
            // applicationsToolStripMenuItem
            // 
            applicationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { itemEditeur });
            applicationsToolStripMenuItem.Name = "applicationsToolStripMenuItem";
            applicationsToolStripMenuItem.Size = new Size(85, 20);
            applicationsToolStripMenuItem.Text = "&Applications";
            // 
            // aideToolStripMenuItem
            // 
            aideToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { itemApropos });
            aideToolStripMenuItem.Name = "aideToolStripMenuItem";
            aideToolStripMenuItem.Size = new Size(43, 20);
            aideToolStripMenuItem.Text = "&Aide";
            // 
            // itemListe
            // 
            itemListe.Name = "itemListe";
            itemListe.Size = new Size(182, 22);
            itemListe.Text = "&Liste";
            // 
            // itemProgression
            // 
            itemProgression.Name = "itemProgression";
            itemProgression.Size = new Size(182, 22);
            itemProgression.Text = "Barre de progression";
            // 
            // itemQuitter
            // 
            itemQuitter.Name = "itemQuitter";
            itemQuitter.ShortcutKeys = Keys.Alt | Keys.Q;
            itemQuitter.Size = new Size(182, 22);
            itemQuitter.Text = "&Quitter";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(179, 6);
            // 
            // itemEditeur
            // 
            itemEditeur.Name = "itemEditeur";
            itemEditeur.Size = new Size(180, 22);
            itemEditeur.Text = "&Editeur";
            // 
            // itemApropos
            // 
            itemApropos.Name = "itemApropos";
            itemApropos.Size = new Size(180, 22);
            itemApropos.Text = "&A propos";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem controlesToolStripMenuItem;
        private ToolStripMenuItem itemListe;
        private ToolStripMenuItem itemProgression;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem itemQuitter;
        private ToolStripMenuItem applicationsToolStripMenuItem;
        private ToolStripMenuItem itemEditeur;
        private ToolStripMenuItem aideToolStripMenuItem;
        private ToolStripMenuItem itemApropos;
    }
}
