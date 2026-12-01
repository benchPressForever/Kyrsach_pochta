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
    public partial class ClientActionsForm : Form
    {
        ActionEmployeeForm parentForm;
        public ClientActionsForm(ActionEmployeeForm form)
        {
            InitializeComponent();
            parentForm = form;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form form = new CreatePackageForm(this);
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form form = new SubscriptionForm(this);
            form.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new SelectClientForm(parentForm);
            form.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form form = new HandoverPackageForm(parentForm);
            form.Show();
            this.Close();
        }
    }
}
