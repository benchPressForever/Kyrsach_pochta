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
    public partial class HandoverPackageForm : Form
    {
        Form parentForm;
        public HandoverPackageForm(Form form)
        {
            InitializeComponent();
            
            parentForm = form;
        }

        private void HandoverPackageForm_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }
    }
}
