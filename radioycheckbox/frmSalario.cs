using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Radio_y_CheckBox
{
    public partial class frmSalario : Form
    {
        public frmSalario()
        {
            InitializeComponent();
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            if(txtNombre.Text == "" || txtSalario.Text == "")
            {
                MessageBox.Show("Debe completar todos los" +
                    "campos", "Calcular salarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double salario = double.Parse(txtSalario.Text);
            double bono = 0;
            string tipo = "";

            if (rbtAdmin.Checked)
            {
                tipo = "Administrativo";
                bono = salario * 0.25;
            }
            else if (rbtOperador.Checked)
            {
                tipo = "Operador";
                bono = salario * 0.1;
            }
            else
            {
                MessageBox.Show("Seleccione el tipo" +
                    "de empleado", "Empleados", 
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            double total = salario + bono;
            MessageBox.Show("El empleado: " + txtNombre.Text +
                "/nEs de tipo: " + tipo + "/nCon un salario total de: "
                + total + "Lempiras", "/nSalario total", 
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtSalario.Text = "";
            rbtAdmin.Checked = false;
            rbtOperador.Checked = false;
            txtNombre.Focus(); 
        }
    }
}
