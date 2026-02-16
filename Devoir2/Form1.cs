namespace Devoir2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            itemQuitter.Click += (s, e) => this.Close();

            itemApropos.Click += ItemApropos_Click;

            itemListe.Click += MethodeParDefaut;
            itemProgression.Click += MethodeParDefaut;
            itemEditeur.Click += MethodeParDefaut;
        }

        private void MethodeParDefaut(object sender, EventArgs e)
        {
            MessageBox.Show("Erreur : La méthode associée n'est pas encore implémentée.",
                        "Non implémenté", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ItemApropos_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();
        }


    }
}
