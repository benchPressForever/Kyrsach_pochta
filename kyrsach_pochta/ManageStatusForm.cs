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
    public partial class ManageStatusForm : Form
    {
        ActionEmployeeForm parentForm;
        public ManageStatusForm(ActionEmployeeForm form)
        {
            InitializeComponent();

            parentForm = form;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }
    }
}
