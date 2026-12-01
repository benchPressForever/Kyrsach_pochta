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
        EmployeeInfo info;
        public ActionEmployeeForm(StartForm startForm)
        {
            InitializeComponent();
            this.startForm = startForm;

            info = CurrentSession.Employee;

            txtEmployee.Text = info.Fio + " (" + info.Role + ")";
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

        private void button3_Click(object sender, EventArgs e)
        {
            Form form = new ManageStatusForm(this);
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form form = new SelectClientForm(this);
            form.Show();
            this.Hide();
        }
    }
}
