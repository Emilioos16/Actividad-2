using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Umi_interfaces.Formularios
{
    public partial class FormOperaciones : Form
    {
        public FormOperaciones()
        {
            InitializeComponent();
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtN1.Text);
                double n2 = double.Parse(txtN2.Text);
                double n3 = double.Parse(txtN3.Text);
                double n4 = double.Parse(txtN4.Text);
                double n5 = double.Parse(txtN5.Text);
                double n6 = double.Parse(txtN6.Text);

                double suma = n1 + n2 + n3 + n4 + n5 + n6;
                txtResultado.Text = suma.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, ingrese números válidos en todos los campos.");
            }
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtN1.Text);
                double n2 = double.Parse(txtN2.Text);
                double n3 = double.Parse(txtN3.Text);
                double n4 = double.Parse(txtN4.Text);
                double n5 = double.Parse(txtN5.Text);
                double n6 = double.Parse(txtN6.Text);

                double resta = n1 - n2 - n3 - n4 - n5 - n6;
                txtResultado.Text = resta.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, ingrese números válidos en todos los campos.");
            }
        }

        private void btnMulti_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtN1.Text);
                double n2 = double.Parse(txtN2.Text);
                double n3 = double.Parse(txtN3.Text);
                double n4 = double.Parse(txtN4.Text);
                double n5 = double.Parse(txtN5.Text);
                double n6 = double.Parse(txtN6.Text);

                double multi = n1 * n2 * n3 * n4 * n5 * n6;
                txtResultado.Text = multi.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, ingrese números válidos en todos los campos.");
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtN1.Text);
                double n2 = double.Parse(txtN2.Text);
                double n3 = double.Parse(txtN3.Text);
                double n4 = double.Parse(txtN4.Text);
                double n5 = double.Parse(txtN5.Text);
                double n6 = double.Parse(txtN6.Text);

                double div = n1 / n2 / n3 / n4 / n5 / n6;
                txtResultado.Text = div.ToString();
            }
            catch
            {
                MessageBox.Show("Por favor, ingrese números válidos en todos los campos.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtN1.Clear(); txtN2.Clear(); txtN3.Clear();
            txtN4.Clear(); txtN5.Clear(); txtN6.Clear();
            txtResultado.Clear();
            txtN1.Focus(); // Pone el cursor en el primer cuadro
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form menuPrincipal = Application.OpenForms["Menu"];
            if (menuPrincipal != null) menuPrincipal.Show();
            this.Close();
        }
    }
}
