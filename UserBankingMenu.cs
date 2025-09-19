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
    public partial class UserBankingMenu : Form
    {
        string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";
        private int currentUserId;

        public UserBankingMenu(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
        }


        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void UserBankingMenu_Load(object sender, EventArgs e)
        {
            LoadUserSummary();
        }

        private void dbtn_Click(object sender, EventArgs e)
        {
            //if (!decimal.TryParse(dbox.Text.Trim(), out decimal depositAmount) || depositAmount <= 0)
            //{
            //    MessageBox.Show("❌ Please enter a valid deposit amount.");
            //    return;
            //}

            //string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            //try
            //{
            //    using (MySqlConnection conn = new MySqlConnection(connectionString))
            //    {
            //        conn.Open();

            //        string updateQuery = "UPDATE User_info SET Balance = Balance + @amount WHERE Id = @id";
            //        MySqlCommand cmd = new MySqlCommand(updateQuery, conn);
            //        cmd.Parameters.AddWithValue("@amount", depositAmount);
            //        cmd.Parameters.AddWithValue("@id", currentUserId); // currentUserId should be passed when form opens

            //        int rowsAffected = cmd.ExecuteNonQuery();

            //        if (rowsAffected > 0)
            //        {
            //            string txnQuery = "INSERT INTO Transactions (UserID, Type, Amount, Description) VALUES (@userId, 'Deposit', @amount, 'User deposited money')";
            //            MySqlCommand txnCmd = new MySqlCommand(txnQuery, conn);
            //            txnCmd.Parameters.AddWithValue("@userId", currentUserId);
            //            txnCmd.Parameters.AddWithValue("@amount", depositAmount);
            //            txnCmd.ExecuteNonQuery();

            //            MessageBox.Show("✅ Deposit successful!");
            //            dbox.Clear();
            //        }
            //        else
            //        {
            //            MessageBox.Show("❌ Deposit failed. Please try again.");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("❌ Error: " + ex.Message);
            //}

            Deposit deposit = new Deposit(currentUserId);
            deposit.ShowDialog(); // Modal, waits for close
            this.Hide(); // Hide current form after deposit
        }

        private void maskedTextBox1_MaskInputRejected_1(object sender, MaskInputRejectedEventArgs e)
        {

        }



        private void wbtn_Click_1(object sender, EventArgs e)
        {
            //if (!decimal.TryParse(wbox.Text.Trim(), out decimal withdrawAmount) || withdrawAmount <= 0)
            //{
            //    MessageBox.Show("❌ Please enter a valid withdraw amount.");
            //    return;
            //}

            //string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;"

            //try
            //{
            //    using (MySqlConnection conn = new MySqlConnection(connectionString))
            //    {
            //        conn.Open();

            //        // 1. Check current balance first
            //        string balanceQuery = "SELECT Balance FROM User_info WHERE Id = @id";
            //        MySqlCommand balanceCmd = new MySqlCommand(balanceQuery, conn);
            //        balanceCmd.Parameters.AddWithValue("@id", currentUserId);

            //        object result = balanceCmd.ExecuteScalar();

            //        if (result == null)
            //        {
            //            MessageBox.Show("❌ Account not found.");
            //            return;
            //        }

            //        decimal currentBalance = Convert.ToDecimal(result);

            //        if (withdrawAmount > currentBalance)
            //        {
            //            MessageBox.Show("⚠️ Insufficient balance.");
            //            return;
            //        }

            //        // 2. Proceed to withdraw
            //        string updateQuery = "UPDATE User_info SET Balance = Balance - @amount WHERE Id = @id";
            //        MySqlCommand withdrawCmd = new MySqlCommand(updateQuery, conn);
            //        withdrawCmd.Parameters.AddWithValue("@amount", withdrawAmount);
            //        withdrawCmd.Parameters.AddWithValue("@id", currentUserId);

            //        int rowsAffected = withdrawCmd.ExecuteNonQuery();

            //        if (rowsAffected > 0)
            //        {
            //            string txnQuery = "INSERT INTO Transactions (UserID, Type, Amount, Description) VALUES (@userId, 'Withdraw', @amount, 'User withdrew money')";
            //            MySqlCommand txnCmd = new MySqlCommand(txnQuery, conn);
            //            txnCmd.Parameters.AddWithValue("@userId", currentUserId);
            //            txnCmd.Parameters.AddWithValue("@amount", withdrawAmount);
            //            txnCmd.ExecuteNonQuery();

            //            MessageBox.Show("✅ Withdrawal successful.");
            //            wbox.Clear();
            //        }
            //        else
            //        {
            //            MessageBox.Show("❌ Withdrawal failed.");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("❌ Error: " + ex.Message);
            //}

            Withdraw withdraw = new Withdraw(currentUserId);
            withdraw.ShowDialog(); // Modal, waits for close
            this.Hide();
        }

        private void sbbtn_Click_1(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT Balance FROM User_info WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    // Replace this with the actual ID of the logged-in user
                    cmd.Parameters.AddWithValue("@id", currentUserId);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        decimal balance = Convert.ToDecimal(result);
                        MessageBox.Show($"💰 Your Current Balance: Rs. {balance:N2}", "Account Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("❌ User not found in the system.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error fetching balance: " + ex.Message);
            }
        }

        private void tmbox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void tbtn_Click(object sender, EventArgs e)
        {
            Transfer transferForm = new Transfer(currentUserId);
            transferForm.ShowDialog(); // Modal, waits for close
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void aflbtn_Click(object sender, EventArgs e)
        {
            if (HasActiveLoan(currentUserId))
            {
                MessageBox.Show("You already have an active or pending loan. You can't apply for another loan right now.", "Loan Not Allowed");
                return;
            }

            laon loanform = new laon(currentUserId);
            loanform.ShowDialog(); // Modal, waits for close
            this.Hide();
        }

        private bool HasActiveLoan(int userId)
        {
            string connStr = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT COUNT(*) FROM loan_requests 
                             WHERE UserID = @UserID AND Status IN ('Pending', 'Approved')";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error checking loan status: " + ex.Message);
                    return true; // Default to true to be safe
                }
            }
        }

        private void LoadUserSummary()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Name, Id, Balance FROM User_info WHERE Id = @userId";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string name = reader["Name"].ToString();
                        string userIdStr = "U" + reader["Id"].ToString().PadLeft(6, '0'); // ID like U000123
                        decimal balance = Convert.ToDecimal(reader["Balance"]);

                        lblUserName.Text = $"      Welcome, {name}";
                        lblUserID.Text = $"ID: {userIdStr}";
                        lblUserBalance.Text = $"      Balance: Rs. {balance:N2}";
                    }
                }
            }
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            BankStatementForm bankStatementForm = new BankStatementForm(currentUserId);
            bankStatementForm.ShowDialog(); // Modal, waits for close
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoanRepaymentForm repayForm = new LoanRepaymentForm(currentUserId);
            repayForm.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            LoanRepaymentForm loanRepaymentForm = new LoanRepaymentForm(currentUserId);
            loanRepaymentForm.ShowDialog(); // Modal, waits for close
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }
    }
}
