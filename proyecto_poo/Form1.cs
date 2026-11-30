namespace proyecto_poo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void mantenimientoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Vista.Agregar forma = new Vista.Agregar();
            forma.MdiParent = this;
            forma.Show();
        }
    }
}
