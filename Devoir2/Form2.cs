using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Devoir2
{
    public partial class Form2 : Form
    {
        private Cursor curseurFenetre;
        public Form2()
        {
            InitializeComponent();

            curseurFenetre = this.Cursor;

            btnConfirmer.MouseEnter += Control_MouseEnter;
            btnConfirmer.MouseLeave += Control_MouseLeave;
            btnConfirmer.Click += (s, e) => this.Close();

            pnlCadre.MouseEnter += Control_MouseEnter;
            pnlCadre.MouseLeave += Control_MouseLeave;
        }

        private void Control_MouseEnter(object sender, EventArgs e)
        {
            curseurFenetre = this.Cursor;

            if(sender is Button)
            {
                this.Cursor = Cursors.Hand;
            }
            else if(sender is Panel)
            {
                this.Cursor = Cursors.Help;
            }

        }

        private void Control_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = curseurFenetre;
        }

    }
}
