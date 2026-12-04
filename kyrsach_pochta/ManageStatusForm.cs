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

namespace kyrsach_pochta
{
    public partial class ManageStatusForm : Form
    {
        ActionEmployeeForm parentForm;
        int idPackage;
        DataGridViewRow selectedRow;
        public ManageStatusForm(ActionEmployeeForm form)
        {
            InitializeComponent();

            parentForm = form;
            cmbFilterStatus.SelectedItem = "все";
            cmbNewStatus.SelectedItem = "зарегистрировано";

            loadPackages();
        }

        private void loadPackages()
        {
            try
            {
                string status = cmbFilterStatus.SelectedItem.ToString();

                sqlCommand1.Parameters["@status"].Value = status;

                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand1.ExecuteReader());

                dgvPackages.DataSource = temp;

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

        private void searchPackages()
        {
            try
            {
                string status = cmbFilterStatus.SelectedItem.ToString();
                int id = Convert.ToInt32(txtSearch.Text);

                sqlCommand2.Parameters["@status"].Value = status;
                sqlCommand2.Parameters["@id"].Value = id;

                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand2.ExecuteReader());

                dgvPackages.DataSource = temp;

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

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            searchPackages();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if(idPackage <= 0)
            {
                MessageBox.Show($"Ошибка: отправление не выбрано! Выберите отправление.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            try
            {
                string location = txtLocation.Text;

                sqlCommand3.Parameters["@idPackage"].Value = idPackage;
                sqlCommand3.Parameters["@location"].Value = location;
                sqlCommand3.Parameters["@newStatus"].Value = cmbNewStatus.SelectedItem;
                sqlCommand3.Parameters["@idSotr"].Value = CurrentSession.Employee.Id;

                mySqlConnection.Open();

                sqlCommand3.ExecuteNonQuery();

                MessageBox.Show($"Успешно: статус отправления успешно изменён!", "успешно",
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
                loadPackages();
            }
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadPackages();
        }

        private void dgvPackages_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedRow = dgvPackages.Rows[e.RowIndex];

            string type = selectedRow.Cells["Вид_отправления"].Value.ToString();
            string tracknumber = selectedRow.Cells["Трек_номер"].Value.ToString();
            idPackage = Convert.ToInt32(selectedRow.Cells["Код_отправления"].Value);

            lblSelectedPkg.Text = type + " " + tracknumber;
        }

        

        private void buttonStatusHistory_Click(object sender, EventArgs e)
        {
            if (selectedRow != null)
            {
                string status = selectedRow.Cells["Статус"].Value.ToString();
                string trackNumber = selectedRow.Cells["Трек_номер"].Value.ToString();

                Form form = new FormPackageDetails(trackNumber, status);
                form.Show();
            }
        
        }

        private void dgvPackages_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if(e.RowIndex < 0) return;

            var rowView = dgvPackages.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (rowView == null) return;

            var val = rowView["Дата_и_время"];
            var status = rowView["Статус"]?.ToString();

            if (val == null || val == DBNull.Value || status != "готово_к_выдаче")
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
