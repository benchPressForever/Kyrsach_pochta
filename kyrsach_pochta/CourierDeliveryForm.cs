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
    public partial class CourierDeliveryForm : Form
    {
        ClientInfo clientInfo;
        ActionClientForm startForm;
        public CourierDeliveryForm(ActionClientForm form)
        {
            InitializeComponent();
            startForm = form;
            clientInfo = CurrentSession.Client;

            dateTimePicker1.MinDate = DateTime.Now;

            loadAllCourierDelivery();
            loadPackages();
        }

        private void loadPackages()
        {
            try
            {
                sqlCommand2.Parameters["@userId"].Value = clientInfo.Id;

                mySqlConnection.Open();

                var temp = new DataTable();
                temp.Load(sqlCommand2.ExecuteReader());

                mySqlConnection.Close();

                cmbPackage.DataSource = temp;
                cmbPackage.DisplayMember = "Трек_номер";
                cmbPackage.ValueMember = "Код_отправления";
                cmbPackage.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbPackage.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке доставок: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void loadAllCourierDelivery()
        {
            try
            {
                sqlCommand1.Parameters["@userId"].Value = clientInfo.Id;

                mySqlConnection.Open();

                var temp = new DataTable();
                temp.Load(sqlCommand1.ExecuteReader());

                dgvCourierOrders.DataSource = temp;

                mySqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке доставок: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbPackage.SelectedValue == null)
            {
                if (cmbPackage.Items.Count == 0)
                {
                    MessageBox.Show("У вас нет отправлений, на которые можно оформить доставку!", "Информация",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите отправление!", "Внимание",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            try
            {
                int idPackage = Convert.ToInt32(cmbPackage.SelectedValue);
                DateTime desiredTime = dateTimePicker1.Value;

                sqlCommand3.Parameters.Clear();
                sqlCommand3.Parameters.Add("@idPackage", SqlDbType.Int).Value = idPackage;
                sqlCommand3.Parameters.Add("@dateTime", SqlDbType.DateTime).Value = desiredTime;

                mySqlConnection.Open();

                sqlCommand3.ExecuteNonQuery();

                mySqlConnection.Close();

                loadAllCourierDelivery();
                loadPackages();

                MessageBox.Show($"Курьерский заказ успешно создан!");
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

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
            startForm.Visible = true;
        }
    }
}
