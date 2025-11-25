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
    public partial class frmOperaciones : Form
    {
        public frmOperaciones()
        {
            InitializeComponent();
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            double  resultadoSuma;
            int num1 = int.Parse(txt1.Text);
            int num2 = int.Parse(txt2.Text);
            int num3 = int.Parse(txt3.Text);
            int num4 = int.Parse(txt4.Text);
            int num5 = int.Parse(txt5.Text);
            int num6 = int.Parse(txt6.Text);
            resultadoSuma = num1 + num2 + num3 + num4 + num5 + num6;
            MessageBox.Show("El resultado de la suma es:" + resultadoSuma);

            
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            txt4.Clear();
            txt5.Clear();
            txt6.Clear();
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            double resultadoResta;
            int num1 = int.Parse(txt1.Text);
            int num2 = int.Parse(txt2.Text);
            int num3 = int.Parse(txt3.Text);
            int num4 = int.Parse(txt4.Text);
            int num5 = int.Parse(txt5.Text);
            int num6 = int.Parse(txt6.Text);
            resultadoResta = num1 - num2 - num3 - num4 - num5 - num6;
            MessageBox.Show("El resultado de la suma es:" + resultadoResta);
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            double resultadoMultiplicacion;
            int num1 = int.Parse(txt1.Text);
            int num2 = int.Parse(txt2.Text);
            int num3 = int.Parse(txt3.Text);
            int num4 = int.Parse(txt4.Text);
            int num5 = int.Parse(txt5.Text);
            int num6 = int.Parse(txt6.Text);
            resultadoMultiplicacion = num1 * num2 * num3 * num4 * num5* num6;
            MessageBox.Show("El resultado de la suma es:" + resultadoMultiplicacion);
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            double resultadoDivision;
            int num1 = int.Parse(txt1.Text);
            int num2 = int.Parse(txt2.Text);
            int num3 = int.Parse(txt3.Text);
            int num4 = int.Parse(txt4.Text);
            int num5 = int.Parse(txt5.Text);
            int num6 = int.Parse(txt6.Text);
            resultadoDivision = num1 / num2 / num3 / num4 / num5 / num6;
            MessageBox.Show("El resultado de la suma es:" + resultadoDivision);
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            frmMenu frmMenu = new frmMenu();
            frmMenu.Show(this);
            this.Hide();
        }
    }
}
