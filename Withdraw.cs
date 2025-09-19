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
    public partial class Withdraw : Form
    {
        private int currentUserId;
        public Withdraw(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dbtn_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(wbox.Text.Trim(), out decimal withdrawAmount) || withdrawAmount <= 0)
            {
                MessageBox.Show("❌ Please enter a valid withdraw amount.");
                return;
            }

            string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Check current balance first
                    string balanceQuery = "SELECT Balance FROM User_info WHERE Id = @id";
                    MySqlCommand balanceCmd = new MySqlCommand(balanceQuery, conn);
                    balanceCmd.Parameters.AddWithValue("@id", currentUserId);

                    object result = balanceCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("❌ Account not found.");
                        return;
                    }

                    decimal currentBalance = Convert.ToDecimal(result);

                    if (withdrawAmount > currentBalance)
                    {
                        MessageBox.Show("⚠️ Insufficient balance.");
                        return;
                    }

                    // 2. Proceed to withdraw
                    string updateQuery = "UPDATE User_info SET Balance = Balance - @amount WHERE Id = @id";
                    MySqlCommand withdrawCmd = new MySqlCommand(updateQuery, conn);
                    withdrawCmd.Parameters.AddWithValue("@amount", withdrawAmount);
                    withdrawCmd.Parameters.AddWithValue("@id", currentUserId);

                    int rowsAffected = withdrawCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        string txnQuery = "INSERT INTO Transactions (UserID, Type, Amount, Description) VALUES (@userId, 'Withdraw', @amount, 'User withdrew money')";
                        MySqlCommand txnCmd = new MySqlCommand(txnQuery, conn);
                        txnCmd.Parameters.AddWithValue("@userId", currentUserId);
                        txnCmd.Parameters.AddWithValue("@amount", withdrawAmount);
                        txnCmd.ExecuteNonQuery();

                        MessageBox.Show("✅ Withdrawal successful.");
                        wbox.Clear();
                    }
                    else
                    {
                        MessageBox.Show("❌ Withdrawal failed.");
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
