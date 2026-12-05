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
    public partial class CreatePackageForm : Form
    {
        
        ClientActionsForm parentForm;
        ClientInfo clientInfo;
        DataTable clientsTable;
        public CreatePackageForm(ClientActionsForm form,ClientInfo info)
        {
            InitializeComponent();

            parentForm = form;
            clientInfo = info;

            txtClientOtpr.Text = clientInfo.Fio;
            cmbType.SelectedIndex = 0;

            loadClients();
        }

        private void loadClients()
        {
            try
            {
                mySqlConnection.Open();

                clientsTable = new DataTable();
                clientsTable.Load(sqlCommand1.ExecuteReader());

                clientsTable.Columns.Add("DisplayText", typeof(string), "ФИО + ' (' + Телефон + ')'");

                cmbRecipient.DisplayMember = "DisplayText";
                cmbRecipient.ValueMember = "Код_клиента";
                cmbRecipient.DataSource = clientsTable;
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            parentForm.Visible = true;
        }

        private decimal calculateDeliveryCost()
        {
            string type = cmbType.SelectedItem?.ToString() ?? "";
            decimal weight = numWeight.Value;
            decimal declaredValue = numDeclaredValue.Value;
            decimal baseRate;

            switch (type)
            {
                case "письмо":
                    baseRate = 100;
                    break;
                case "бандероль":
                    baseRate = 180;
                    break;
                case "посылка":
                    baseRate = 250;
                    break;
                default:
                    baseRate = 150;
                    break;
            }

            decimal cost = baseRate + (weight * 60.00m) + (declaredValue * 0.02m);
            return Math.Round(cost, 2);
        }

        public static string GenerateTrackNumber(string packageType, int senderId, int recipientId, decimal weight, int salt = 0)
        {
            Random Rng = new Random();

            string prefix;

            switch (packageType)
            {
                case "посылка":
                    prefix = "CP";
                    break;
                case "бандероль":
                    prefix = "RB";
                    break;
                case "письмо":
                    prefix = "RR";
                    break;
                default:
                    prefix = "CP";
                    break;
            }

            int weightNum = (int)Math.Round(weight * 100m); 
            string datePart = DateTime.Now.ToString("ddHHmmss"); 
            int rnd = Rng.Next(10, 99);

            string combinedDigits = $"{senderId}{recipientId}{weightNum}{datePart}{rnd}{salt}";

            if (combinedDigits.Length > 9)
                combinedDigits = combinedDigits.Substring(combinedDigits.Length - 9);
            else
                combinedDigits = combinedDigits.PadLeft(9, '0');

            return $"{prefix}{combinedDigits}RU";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                decimal deliveryPrice = calculateDeliveryCost();
                string type = cmbType.Text.Trim();
                int idOtpr = clientInfo.Id;
                int idPol = Convert.ToInt32(cmbRecipient.SelectedValue);
                int idSotr = CurrentSession.Employee.Id;
                decimal weight = Convert.ToDecimal(numWeight.Value);

                string trackNumber = GenerateTrackNumber(type,idOtpr,idPol,weight);
                lblTrackNumber.Text = trackNumber;

                lblPrice.Text = deliveryPrice.ToString() + " руб.";

                sqlCommand2.Parameters["@idOtpr"].Value = idOtpr;
                sqlCommand2.Parameters["@idPol"].Value = idPol;
                sqlCommand2.Parameters["@adresOtpr"].Value = txtSenderAddress.Text.ToString();
                sqlCommand2.Parameters["@adresPol"].Value = txtRecipientAddress.Text.ToString();
                sqlCommand2.Parameters["@type"].Value = type;
                sqlCommand2.Parameters["@weight"].Value = weight;
                sqlCommand2.Parameters["@declaredValue"].Value = Convert.ToDecimal(numDeclaredValue.Value);
                sqlCommand2.Parameters["@trackNumber"].Value = trackNumber;
                sqlCommand2.Parameters["@deliveryPrice"].Value = deliveryPrice;
                sqlCommand2.Parameters["@idSotr"].Value = idSotr;
                sqlCommand2.Parameters["@location"].Value = "Отделение приёма";

                mySqlConnection.Open();

                sqlCommand2.ExecuteNonQuery();

                MessageBox.Show($"Успешно: отправление оформлено успешно!", "успешно",
                             MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void calculateCost_Click(object sender, EventArgs e)
        {
            lblPrice.Text = calculateDeliveryCost().ToString() + " руб.";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (clientsTable == null)
                return;

            string search = textClient.Text.Trim().Replace("'", "''");
            var view = new DataView(clientsTable);

            if (!string.IsNullOrEmpty(search))
            {
                view.RowFilter = $"DisplayText LIKE '%{search}%'";
            }

            cmbRecipient.DataSource = view;
            cmbRecipient.DisplayMember = "DisplayText";
            cmbRecipient.ValueMember = "Код_клиента";
            cmbRecipient.SelectedIndex = -1;
        }
    }
}
