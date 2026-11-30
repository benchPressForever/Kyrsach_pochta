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
    public partial class ActionEmployeeForm : Form
    {
        StartForm startForm;
        public ActionEmployeeForm(StartForm startForm)
        {
            InitializeComponent();
            this.startForm = startForm;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            CurrentSession.Logout();
            startForm.Show();
            this.Hide();
        }

        private void ActionEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new CreatePackageForm(this);
            form.Show();
            this.Hide();
        }
    }
}
