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
    public partial class FormPackageDetails : Form
    {
        string trackNum;
        string status;
        public FormPackageDetails(string trackNumber,string status)
        {
            InitializeComponent();

            trackNum = trackNumber;
            this.status = status;

            loadPackage();
        }

        private void loadPackage()
        {
            try
            {
                sqlCommand2.Parameters["@trackNumber"].Value = trackNum;

                mySqlConnection.Open();

                var temp = new DataTable();
                temp.Load(sqlCommand2.ExecuteReader());

                if (temp.Rows.Count > 0)
                {
                    DataRow r = temp.Rows[0];

                    TrackNumber.Text = trackNum;
                    Type.Text = r["Вид_отправления"].ToString();
                    Date.Text = Convert.ToDateTime(r["Дата_приёма"]).ToShortDateString();
                    Sender.Text = r["Адрес_отправителя"].ToString();
                    Recipient.Text = r["Адрес_получателя"].ToString();
                    labelWeight.Text = r["Вес"].ToString() + " кг";
                    labelPrice.Text = r["Объявленная_ценность"].ToString() + " руб.";
                    currentStatus.Text = status;
                    lblDeliveryCost.Text = r["Стоимость_доставки"].ToString() + " руб.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке информации об отправлении: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void loadStatuses()
        {
            try
            {
                sqlCommand1.Parameters["@trackNumber"].Value = trackNum;

                mySqlConnection.Open();

                var temp = new DataTable();
                temp.Load(sqlCommand1.ExecuteReader());

                dataGridViewStatus.DataSource = temp;

                mySqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории статусов: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (mySqlConnection.State == ConnectionState.Open)
                    mySqlConnection.Close();
            }
        }

        private void FormPackageDetails_Load(object sender, EventArgs e)
        {
            loadStatuses();
        }

        private void currentStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
