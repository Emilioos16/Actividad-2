namespace Umi_interfaces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
           
            string passwordCorrecta = "1234";

            if (txtPassword.Text == passwordCorrecta)
            {
                MessageBox.Show("¡Bienvenido al sistema!", "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Aquí abrirías tu siguiente formulario
                Umi_interfaces.Formularios.Menu ventanaMenu = new Umi_interfaces.Formularios.Menu();
                ventanaMenu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta. Intente de nuevo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
