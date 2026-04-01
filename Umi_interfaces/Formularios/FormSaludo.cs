using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Umi_interfaces.Formularios
{
    public partial class FormSaludo : Form
    {
        public FormSaludo()
        {
            InitializeComponent();
        }

        private void btnSaludar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            MessageBox.Show($"Hola {nombre}, ¿Qué tal va tu día?");
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Form menuPrincipal = Application.OpenForms["Menu"];

            if (menuPrincipal != null)
            {
                menuPrincipal.Show(); // Lo volvemos a mostrar
                this.Close();         // Cerramos la ventana de saludo
            }
            else
            {
                // Por si acaso el menú se cerró por error, esto evita que el programa falle
                MessageBox.Show("No se encontró el menú principal.");
            }
    }
}
}
