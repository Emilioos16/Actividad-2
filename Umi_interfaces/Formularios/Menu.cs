using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Umi_interfaces.Formularios
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormSaludo ventanaSaludo = new FormSaludo();
            ventanaSaludo.Show(); // Abre la ventana de saludo
            this.Hide(); // Oculta el menú principal
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Umi_interfaces.Formularios.FormDatosPersonales ventanaDatos = new Umi_interfaces.Formularios.FormDatosPersonales();
            ventanaDatos.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormOperaciones ventanaOp = new FormOperaciones(); // O Umi_interfaces.Formularios.FormOperaciones
            ventanaOp.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
