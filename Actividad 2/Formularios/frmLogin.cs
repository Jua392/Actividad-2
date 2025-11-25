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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtClave.Text == "")
            {
                MessageBox.Show("Porfavor ingresa una contraseña.");
                return;
            }
            else if (txtClave.Text == "123456")
            {
                frmMenu frmMenu = new frmMenu();
                frmMenu.Show(this);
                this.Hide();
            }
            else
            {
                MessageBox.Show("La contraseña que olvidaste es incorrecta");
                txtClave.Clear();
            }

        }
    }
}
