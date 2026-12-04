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
    public partial class ManageEmployeesForm : Form
    {

        ActionManagerForm startForm;
        DataGridViewRow selectedRow;
        public ManageEmployeesForm(ActionManagerForm form)
        {
            InitializeComponent();

            startForm = form;
            cmbRole.SelectedItem = "Оператор";

            loadEmployeers();
        }

        private void loadEmployeers()
        {
            try
            {
                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand1.ExecuteReader());

                dgvEmployees.DataSource = temp;
                dgvEmployees.Columns["Пароль"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сотрудников: {ex.Message}", "Ошибка",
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
            startForm.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int idSotr = Convert.ToInt32(txtSearchEmployee.Text.Trim());

                sqlCommand2.Parameters["@idSotr"].Value = idSotr;

                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand2.ExecuteReader());

                dgvEmployees.DataSource = temp;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сотрудников: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string fio = txtFio.Text.Trim();
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Text.Trim();
                string role = cmbRole.SelectedItem?.ToString()??"";

                sqlCommand3.Parameters["@fio"].Value = fio;
                sqlCommand3.Parameters["@login"].Value = login;
                sqlCommand3.Parameters["@password"].Value = BCrypt.Net.BCrypt.HashPassword(password);
                sqlCommand3.Parameters["@role"].Value = role;

                mySqlConnection.Open();

                sqlCommand3.ExecuteNonQuery();

                MessageBox.Show($"Сотрудник успешно добавлен!", "Успешно",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка! Не удалось добавить сотрудника. {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
            loadEmployeers();
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedRow = dgvEmployees.Rows[e.RowIndex];

            txtFio.Text = selectedRow.Cells["ФИО"].Value.ToString();
            txtLogin.Text = selectedRow.Cells["Логин"].Value.ToString();
            cmbRole.SelectedItem = selectedRow.Cells["Должность"].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadEmployeers();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedRow = null;
            txtFio.Text = "";
            txtLogin.Text = "";
            cmbRole.SelectedItem = "Оператор";
            txtPassword.Text = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(selectedRow == null)
            {
                MessageBox.Show($"Сотрудник не выбран!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            try
            {
                int id = Convert.ToInt32(selectedRow.Cells["Код"].Value);
                string fio = txtFio.Text.Trim();
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Text.Trim();
                string role = cmbRole.SelectedItem?.ToString() ?? "";

                sqlCommand4.Parameters["@idSotr"].Value = id;
                sqlCommand4.Parameters["@fio"].Value = fio;
                sqlCommand4.Parameters["@login"].Value = login;
                sqlCommand4.Parameters["@password"].Value = BCrypt.Net.BCrypt.HashPassword(password);
                sqlCommand4.Parameters["@role"].Value = role;

                mySqlConnection.Open();

                sqlCommand4.ExecuteNonQuery();

                MessageBox.Show($"Данные сотрудника успешно обновлены!", "Успешно",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка! Не удалось обновить данные сотрудника. {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
            loadEmployeers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRow == null)
            {
                MessageBox.Show($"Сотрудник не выбран!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            try
            {
                int id = Convert.ToInt32(selectedRow.Cells["Код"].Value);

                sqlCommand5.Parameters["@idSotr"].Value = id;

                mySqlConnection.Open();

                sqlCommand5.ExecuteNonQuery();

                MessageBox.Show($"Сотрудник успешно удалён!", "Успешно",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка! Не удалось удалить сотрудника. {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
            loadEmployeers();
        }
    }
}
