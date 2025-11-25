using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2.Formularios
{
    public partial class frmSaludo : Form
    {
        public frmSaludo()
        {
            InitializeComponent();
        }

        private void btnSaludar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Por favor ingresa tu nombre: ");
            }
            else
            { 
                Clases.clsSaludo saludo = new Clases.clsSaludo();
            string Saludo = saludo.Saludar(txtNombre.Text);
            MessageBox.Show(Saludo);
            
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
           frmMenu frmMenu = new frmMenu();
            frmMenu.Show(this);
            this.Hide();
           
        }
    }
}
