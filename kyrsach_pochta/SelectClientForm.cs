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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace kyrsach_pochta
{
    public partial class SelectClientForm : Form
    {
        ActionEmployeeForm parentForm;
        ClientInfo clientInfo;
        public SelectClientForm(ActionEmployeeForm form)
        {
            InitializeComponent();

            parentForm = form;

            clientInfo = new ClientInfo();

            loadClients();
        }

        private void loadClients()
        {
            try
            {
                mySqlConnection.Open();

                var temp = new DataTable();
                temp.Load(sqlCommand1.ExecuteReader());

                dataGridViewClients.DataSource = temp;

                mySqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке клиентов: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (clientInfo.Id > 0)
            {
                Form form = new ClientActionsForm(parentForm, clientInfo);
                form.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show($"Ошибка: клиент не выбран! Нужно выбрать клиента.", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
          
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = Convert.ToInt32(dataGridViewClients.Rows[e.RowIndex].Cells["Код"].Value);
            string fio = dataGridViewClients.Rows[e.RowIndex].Cells["ФИО"].Value.ToString();
            string phone = dataGridViewClients.Rows[e.RowIndex].Cells["Телефон"].Value.ToString();
            string email = dataGridViewClients.Rows[e.RowIndex].Cells["Электронная почта"].Value.ToString();

            clientInfo.Id = id;
            clientInfo.Fio = fio;
            clientInfo.Phone = phone;
            clientInfo.Email = email;

            lblSelect.Text = fio + " (" + phone + " )";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string q = searchTextBox.Text.Trim().Replace("'", "''");
            string filter = string.IsNullOrEmpty(q)
                ? ""
                : $"ФИО LIKE '%{q}%' OR Convert(Код, 'System.String') LIKE '%{q}%'";

            if (dataGridViewClients.DataSource is BindingSource bs)
                bs.Filter = filter;
            else if (dataGridViewClients.DataSource is DataTable dt)
                dt.DefaultView.RowFilter = filter;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form form = new CreateClientForm(this);
            form.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            loadClients();
        }
    }
}
