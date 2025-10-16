namespace Mdi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        /*
        private void menuUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuUsuario formuser = new MenuUsuario();
            formuser.MdiParent = this;
            formuser.Show();
        }
        */
        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {



            MenuUsuario formclientes = new MenuUsuario();
            formclientes.MdiParent = this;
            formclientes.Show();        
        }



        /*

        private void menuUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuUsuario formuser = new MenuUsuario();
            formuser.MdiParent = this;
            formuser.Show();
         }
        */
    }
}