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
    public partial class Transfer : Form
    {
        private int senderId; // Store the logged-in user ID
        string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

        public Transfer(int currentUserId) // constructor
        {
            InitializeComponent();
            senderId = currentUserId;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Transfer_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabtn_Click(object sender, EventArgs e)
        {
            int receiverId;
            decimal transferAmount;

            if (!int.TryParse(ubox.Text.Trim(), out receiverId))
            {
                MessageBox.Show("❌ Please enter a valid numeric Receiver ID.");
                return;
            }

            if (!decimal.TryParse(abox.Text.Trim(), out transferAmount) || transferAmount <= 0)
            {
                MessageBox.Show("❌ Please enter a valid amount greater than 0.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Check sender balance
                    string balanceQuery = "SELECT Balance FROM User_info WHERE Id = @senderId";
                    MySqlCommand balCmd = new MySqlCommand(balanceQuery, conn);
                    balCmd.Parameters.AddWithValue("@senderId", senderId);
                    object result = balCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("❌ Sender not found.");
                        return;
                    }

                    decimal senderBalance = Convert.ToDecimal(result);

                    if (senderBalance < transferAmount)
                    {
                        MessageBox.Show("❌ Insufficient balance.");
                        return;
                    }

                    // Start transaction
                    MySqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Deduct from sender
                        string deductQuery = "UPDATE User_info SET Balance = Balance - @amount WHERE Id = @senderId";
                        MySqlCommand deductCmd = new MySqlCommand(deductQuery, conn, transaction);
                        deductCmd.Parameters.AddWithValue("@amount", transferAmount);
                        deductCmd.Parameters.AddWithValue("@senderId", senderId);
                        deductCmd.ExecuteNonQuery();

                        // Add to receiver
                        string addQuery = "UPDATE User_info SET Balance = Balance + @amount WHERE Id = @receiverId";
                        MySqlCommand addCmd = new MySqlCommand(addQuery, conn, transaction);
                        addCmd.Parameters.AddWithValue("@amount", transferAmount);
                        addCmd.Parameters.AddWithValue("@receiverId", receiverId);
                        int rowsAffected = addCmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("Receiver not found.");
                        }


                        transaction.Commit();

                        // 5. Log transactions for sender and receiver
                        string logSender = @"INSERT INTO Transactions (UserID, Type, Amount, Description) 
                    VALUES (@senderId, 'Transfer Out', @amount, @desc)";
                        MySqlCommand senderTxn = new MySqlCommand(logSender, conn, transaction);
                        senderTxn.Parameters.AddWithValue("@senderId", senderId);
                        senderTxn.Parameters.AddWithValue("@amount", transferAmount);
                        senderTxn.Parameters.AddWithValue("@desc", $"Transferred to UserID {receiverId}");
                        senderTxn.ExecuteNonQuery();

                        string logReceiver = @"INSERT INTO Transactions (UserID, Type, Amount, Description) 
                      VALUES (@receiverId, 'Transfer In', @amount, @desc)";
                        MySqlCommand receiverTxn = new MySqlCommand(logReceiver, conn, transaction);
                        receiverTxn.Parameters.AddWithValue("@receiverId", receiverId);
                        receiverTxn.Parameters.AddWithValue("@amount", transferAmount);
                        receiverTxn.Parameters.AddWithValue("@desc", $"Received from UserID {senderId}");
                        receiverTxn.ExecuteNonQuery();


                        MessageBox.Show("✅ Transfer successful!");
                        this.Close(); // Close the form after success
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("❌ Transfer failed: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Database error: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void backbtnn_Click(object sender, EventArgs e)
        {
            UserBankingMenu userBankingMenu = new UserBankingMenu(senderId);
            userBankingMenu.Show();
            this.Hide(); // Close the current form
        }
    }
}
    

