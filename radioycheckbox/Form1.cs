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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            if(rbtFemenino.Checked)
            {
                MessageBox.Show("Ha seleccionado " +
                    "sexo FEMENINO", "Uso de" +
                    "Radio Botones", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            if (rbtMasculino.Checked)
            {
                MessageBox.Show("Ha seleccionado " +
                    "sexo MASCULINO", "Uso de" +
                    "Radio Botones", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

        }
    }
}
