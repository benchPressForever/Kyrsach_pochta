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
    public partial class CreateClientForm : Form
    {
        Form parentForm;
        public CreateClientForm(Form form)
        {
            InitializeComponent();

            parentForm = form;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                sqlCommand1.Parameters["@fio"].Value = txtFio.Text.ToString();
                sqlCommand1.Parameters["@email"].Value = txtEmail.Text.ToString();
                sqlCommand1.Parameters["@phone"].Value = txtPhone.Text.ToString();

                if (txtNewPassword.Text == txtConfirmPassword.Text)
                {
                    string hashNewPassword = BCrypt.Net.BCrypt.HashPassword(txtNewPassword.Text.ToString());
                    sqlCommand1.Parameters["@password"].Value = hashNewPassword;
                }
                else
                {
                    MessageBox.Show($"Ошибка: пароли должны совпадать!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                mySqlConnection.Open();

                sqlCommand1.ExecuteNonQuery();

                MessageBox.Show($"Успешно: пользователь успешно создан!", "успешно",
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }
    }
}
