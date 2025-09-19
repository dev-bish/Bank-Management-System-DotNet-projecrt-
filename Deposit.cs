using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp2
{
    public partial class Deposit : Form
    {
        private int currentUserId;

        public Deposit(int userId)
        {
            InitializeComponent();
            currentUserId = userId;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Deposit_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tabtn_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(dbox.Text.Trim(), out decimal depositAmount) || depositAmount <= 0)
            {
                MessageBox.Show("❌ Please enter a valid deposit amount.");
                return;
            }

            string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string updateQuery = "UPDATE User_info SET Balance = Balance + @amount WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@amount", depositAmount);
                    cmd.Parameters.AddWithValue("@id", currentUserId); // currentUserId should be passed when form opens

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        string txnQuery = "INSERT INTO Transactions (UserID, Type, Amount, Description) VALUES (@userId, 'Deposit', @amount, 'User deposited money')";
                        MySqlCommand txnCmd = new MySqlCommand(txnQuery, conn);
                        txnCmd.Parameters.AddWithValue("@userId", currentUserId);
                        txnCmd.Parameters.AddWithValue("@amount", depositAmount);
                        txnCmd.ExecuteNonQuery();

                        MessageBox.Show("✅ Deposit successful!");
                        dbox.Clear();
                    }
                    else
                    {
                        MessageBox.Show("❌ Deposit failed. Please try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }

        private void backbtnn_Click(object sender, EventArgs e)
        {
            UserBankingMenu userBankingMenu = new UserBankingMenu(currentUserId);
            userBankingMenu.Show();
            this.Hide();
        }
    }
}
