using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kyrsach_pochta
{
    public partial class SelectClientForm : Form
    {
        ActionEmployeeForm parentForm;
        public SelectClientForm(ActionEmployeeForm form)
        {
            InitializeComponent();

            parentForm = form;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form form = new ClientActionsForm(parentForm);
            form.Show();
            this.Close();
        }
    }
}
