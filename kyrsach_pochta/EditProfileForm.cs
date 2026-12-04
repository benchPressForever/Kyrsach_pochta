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
    public partial class EditProfileForm : Form
    {
        ClientInfo clientInfo;
        ActionClientForm startForm;
        public EditProfileForm(ActionClientForm form)
        {
            InitializeComponent();

            startForm = form;
            clientInfo = CurrentSession.Client;

            txtEmail.Text = clientInfo.Email;
            txtFio.Text = clientInfo.Fio;
            txtPhone.Text = clientInfo.Phone;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            startForm.Visible = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
         
            try
            {
                sqlCommand1.Parameters["@userId"].Value = clientInfo.Id;
                sqlCommand1.Parameters["@fio"].Value = txtFio.Text.ToString();
                sqlCommand1.Parameters["@email"].Value = txtEmail.Text.ToString();
                sqlCommand1.Parameters["@phone"].Value = txtPhone.Text.ToString();
                sqlCommand1.Parameters["@newPassword"].Value = "";

                if (chkChangePassword.Checked)
                {

                    if (txtNewPassword.Text == txtConfirmPassword.Text)
                    {
                        string hashNewPassword = BCrypt.Net.BCrypt.HashPassword(txtNewPassword.Text.ToString());
                        sqlCommand1.Parameters["@newPassword"].Value = hashNewPassword;
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка: пароли должны совпадать!", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                }

                mySqlConnection.Open();

                sqlCommand1.ExecuteNonQuery();

                MessageBox.Show($"Успешно: данные профиля успешно обновлены!", "успешно",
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

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
