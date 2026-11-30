using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace kyrsach_pochta
{
    public partial class WarehousePackagesForm : Form
    {

        ActionManagerForm startForm;
        public WarehousePackagesForm(ActionManagerForm form)
        {
            InitializeComponent();

            startForm = form;
        }

        private void WarehousePackagesForm_Load(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            startForm.Visible = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            sqlCommand1.Parameters["@trackNumber"].Value = txtSearch.Text;

            mySqlConnection.Open();

            var temp = new DataTable();

            temp.Load(sqlCommand1.ExecuteReader());

            dgvWarehouse.DataSource = temp;

            dgvWarehouse.Columns["Вес"].Visible = false;
            dgvWarehouse.Columns["Объявленная ценность"].Visible = false;

            mySqlConnection.Close();
        }
    }
}
