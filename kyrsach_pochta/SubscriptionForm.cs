using System;
using System.Collections;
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
    public partial class SubscriptionForm : Form
    {
        Form startForm;
        DataGridViewRow selectedRow;

        private bool isEmployeeMode;
        private int currentClientId;

        public SubscriptionForm(ActionClientForm form)
        {
            InitializeComponent();

            isEmployeeMode = false;
            startForm = form;
            currentClientId = CurrentSession.Client.Id;

            InitForm();
        }

        public SubscriptionForm(Form form, int clientId)
        {
            InitializeComponent();

            isEmployeeMode = true;
            startForm = form;
            currentClientId = clientId;

            InitForm();
        }

        private void InitForm()
        {
            dtpStartDate.Value = DateTime.Today;
            dtpStartDate.MinDate = DateTime.Today;
            dtpStartDate.MaxDate = DateTime.Today.AddYears(2);

            loadAllEditions();
            loadClientSubs();
        }

        private void endingSubs()
        {
            try
            {
                mySqlConnection.Open();
                sqlCommand5.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при завершении подписок: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void loadClientSubs()
        {
            endingSubs();

            try
            {
                sqlCommand3.Parameters["@userId"].Value = currentClientId;

                mySqlConnection.Open();

                var temp = new DataTable();
                temp.Load(sqlCommand3.ExecuteReader());

                dataGridViewMySubs.DataSource = temp;
                dataGridViewMySubs.Columns["Код_подписки"].Visible = false;

                mySqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке подписок: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }


        private void loadAllEditions()
        {
            try
            {
                mySqlConnection.Open();

                var temp = new DataTable();

                temp.Load(sqlCommand2.ExecuteReader());

                dataGridViewAllEditions.DataSource = temp;
                dataGridViewAllEditions.Columns["Код_издания"].Visible = false;

                mySqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке изданий: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void buttonSub_Click(object sender, EventArgs e)
        {
            try
            {
                int idE = Convert.ToInt32(selectedRow.Cells["Код_издания"].Value);
                int mounts = Convert.ToInt32(numMonths.Value);

                sqlCommand1.Parameters["@userId"].Value = currentClientId;
                sqlCommand1.Parameters["@idEdition"].Value = idE;
                sqlCommand1.Parameters["@startDate"].Value = dtpStartDate.Value.Date;
                sqlCommand1.Parameters["@endDate"].Value = dtpStartDate.Value.Date.AddMonths(mounts);

                mySqlConnection.Open();

                sqlCommand1.ExecuteNonQuery();

                mySqlConnection.Close();

                loadClientSubs();

                MessageBox.Show($"Успешно: подписка успешно оформлена!", "успешно",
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

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
            startForm.Visible = true;
        }

        private void btnExtend_Click(object sender, EventArgs e)
        {
            try
            {
                DataGridViewRow row = dataGridViewMySubs.CurrentRow;
                int idSub = Convert.ToInt32(row.Cells["Код_подписки"].Value);

                object cellValue = row.Cells["Код_подписки"].Value;

                if (cellValue == null || cellValue == DBNull.Value)
                {
                    MessageBox.Show("Код подписки пустой!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int mounts = Convert.ToInt32(numExtendMonths.Value);

                sqlCommand4.Parameters["@mounts"].Value = mounts;
                sqlCommand4.Parameters["@idSub"].Value = idSub;

                mySqlConnection.Open();

                sqlCommand4.ExecuteNonQuery();

                mySqlConnection.Close();

                loadClientSubs();

                MessageBox.Show($"Успешно: подписка успешно продлена на {mounts} месяцев!", "успешно",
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

        private void recalculatePrice()
        {
            if (selectedRow == null)
                selectedRow = dataGridViewAllEditions.CurrentRow;

            if (selectedRow == null || selectedRow.IsNewRow)
            {
                labelTotalPrice.Text = "0 руб.";
                return;
            }


            decimal price = Convert.ToDecimal(selectedRow.Cells["Стоимость_за_месяц"].Value);
            int mounts = Convert.ToInt32(numMonths.Value);

            labelTotalPrice.Text = Convert.ToString(price * mounts) + " руб.";
        }

        private void dataGridViewAllEditions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedRow = dataGridViewAllEditions.Rows[e.RowIndex];

            recalculatePrice();
        }

        private void numMonths_ValueChanged(object sender, EventArgs e)
        {
            recalculatePrice();
        }
    }
}
