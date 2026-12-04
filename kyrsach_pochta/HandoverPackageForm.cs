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
    public partial class HandoverPackageForm : Form
    {
        Form parentForm;
        ClientInfo clientInfo;
        int idPackage;
        public HandoverPackageForm(Form form,ClientInfo info)
        {
            InitializeComponent();
            
            parentForm = form;
            clientInfo = info;

            txtClient.Text = clientInfo.Fio;
            txtEmployee.Text = CurrentSession.Employee.Fio;

            loadPackages();
        }

        private void loadPackages()
        {
            try
            {
                sqlCommand1.Parameters["@idClient"].Value = clientInfo.Id;

                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand1.ExecuteReader());

                dataGridViewPackages.DataSource = temp;

                dataGridViewPackages.Columns["Вес"].Visible = false;
                dataGridViewPackages.Columns["Объявленная ценность"].Visible = false;
                dataGridViewPackages.Columns["Стоимость доставки"].Visible = false;

                mySqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке готовых к выдаче отправлений: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void HandoverPackageForm_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!checkBoxReady.Checked)
            {
                MessageBox.Show($"Получатель обязан подтвердить получение!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string location = txtLocation.Text;

                sqlCommand2.Parameters["@idPackage"].Value = idPackage;
                sqlCommand2.Parameters["@location"].Value = location;
                sqlCommand2.Parameters["@newStatus"].Value = "выдано";
                sqlCommand2.Parameters["@idSotr"].Value = CurrentSession.Employee.Id;

                mySqlConnection.Open();

                sqlCommand2.ExecuteNonQuery();

                MessageBox.Show($"Успешно: отправление успешно выдано!", "успешно",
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

        }

        private void dataGridViewPackages_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = Convert.ToInt32(dataGridViewPackages.Rows[e.RowIndex].Cells["Код отправления"].Value);
            string type = dataGridViewPackages.Rows[e.RowIndex].Cells["Вид отправления"].Value.ToString();
            string trackNumber = dataGridViewPackages.Rows[e.RowIndex].Cells["Трек номер"].Value.ToString();

            lblSelected.Text = type + " " + trackNumber;

            idPackage = id;
        }
    }
}
