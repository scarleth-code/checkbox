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
    public partial class frmcheckbox : Form
    {
        public frmcheckbox()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            int total = 0;
            string servicios = "";
            if (chkagua.Checked)
            {
                total += 15;
                servicios += "agua";

            }
            if (chkrefresco.Checked)
            {
                total += 25;
                servicios += "refresco";

            }
            if (chkchocolate.Checked)
            {
                total += 35;
                servicios += "chocolate";

            }

            MessageBox.Show("servicios seleccionados" 
                + servicios + "\ntotal a pagar" +
                total, " uso checkbox",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);
            
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            chkagua.Checked = false;
            chkrefresco.Checked = false;
            chkchocolate.Checked = false;
        }
    }
}
