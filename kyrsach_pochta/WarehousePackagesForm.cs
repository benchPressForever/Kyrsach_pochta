using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
        DataGridViewRow selectedRow;
        public WarehousePackagesForm(ActionManagerForm form)
        {
            InitializeComponent();

            startForm = form;

            cmbStatusFilter.SelectedItem = "все";

            loadPackages();
        }

        private void loadPackages()
        {
            try
            {
                string status = cmbStatusFilter.SelectedItem.ToString();

                sqlCommand2.Parameters["@status"].Value = status;

                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand2.ExecuteReader());

                dgvWarehouse.DataSource = temp;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отправлений: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            startForm.Visible = true;
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                string status = cmbStatusFilter.SelectedItem.ToString();
                int id = Convert.ToInt32(txtSearch.Text);

                sqlCommand1.Parameters["@status"].Value = status;
                sqlCommand1.Parameters["@id"].Value = id;

                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand1.ExecuteReader());

                dgvWarehouse.DataSource = temp;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отправлений: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadPackages();
        }

        private void dgvWarehouse_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedRow = dgvWarehouse.Rows[e.RowIndex];

            string type = selectedRow.Cells["Вид_отправления"].Value.ToString();
            string tracknumber = selectedRow.Cells["Трек_номер"].Value.ToString();

            lblSelectedInfo.Text = type + " " + tracknumber;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedRow == null)
            {
                MessageBox.Show("Выберите отправление.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idPackage = Convert.ToInt32(selectedRow.Cells["Код_отправления"].Value);


            try
            {
                string location = txtDisposalLocation.Text;

                sqlCommand3.Parameters["@idPackage"].Value = idPackage;
                sqlCommand3.Parameters["@location"].Value = location;
                sqlCommand3.Parameters["@newStatus"].Value = "утилизировано";
                sqlCommand3.Parameters["@idSotr"].Value = CurrentSession.Employee.Id;

                mySqlConnection.Open();

                sqlCommand3.ExecuteNonQuery();

                MessageBox.Show($"Успешно: отправление успешно утилизировано!", "успешно",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
            loadPackages();
        }

        private void btnShowHistory_Click(object sender, EventArgs e)
        {
            if (selectedRow != null)
            {
                string status = selectedRow.Cells["Статус"].Value.ToString();
                string trackNumber = selectedRow.Cells["Трек_номер"].Value.ToString();

                Form form = new FormPackageDetails(trackNumber, status);
                form.Show();
            }
        }

        private void dgvWarehouse_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var val = dgvWarehouse.Rows[e.RowIndex].Cells["Дата_и_время"].Value;
            var status = dgvWarehouse.Rows[e.RowIndex].Cells["Статус"].Value?.ToString();

            if (val == null || val == DBNull.Value || status != "возвращено_отправителю")
                return;

            int days = (DateTime.Today - Convert.ToDateTime(val).Date).Days;

            if (days >= 15)
            {
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.ForeColor = Color.DarkRed;
            }
            else if (days >= 12)
            {
                e.CellStyle.BackColor = Color.LemonChiffon;
            }
        }
    }
}
