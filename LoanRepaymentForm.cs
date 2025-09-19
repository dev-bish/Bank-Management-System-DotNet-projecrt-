using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp2
{
    public partial class LoanRepaymentForm : Form
    {
        private int currentUserId;
        private string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

        public LoanRepaymentForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
        }

        // ✅ Button: Fetch Loan Info
        private void btnFetch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbLoanID.Text.Trim(), out int loanId))
            {
                MessageBox.Show("❌ Enter a valid numeric Loan ID.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT Amount, InterestAmount, PaidAmount, Status 
                                 FROM loan_requests 
                                 WHERE LoanID = @loanId AND UserID = @userId AND Status IN ('Approved', 'Pending', 'Repaid')";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanId", loanId);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        decimal total = reader.GetDecimal("Amount") + reader.GetDecimal("InterestAmount");
                        decimal paid = reader.GetDecimal("PaidAmount");
                        string status = reader.GetString("Status");

                        decimal remaining = total - paid;

                        tbAmount.Text = remaining.ToString("N2");

                        if (status == "Repaid")
                        {
                            MessageBox.Show("✅ This loan is already fully repaid.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("❌ Loan not found for this user.");
                    }
                }
            }
        }

        private void tbLoanID_Leave(object sender, EventArgs e)
        {
            if (!int.TryParse(tbLoanID.Text.Trim(), out int loanId))
                return;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT Amount, InterestAmount, PaidAmount, Status 
                         FROM loan_requests 
                         WHERE LoanID = @loanId AND UserID = @userId";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanId", loanId);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        decimal total = reader.GetDecimal("Amount") + reader.GetDecimal("InterestAmount");
                        decimal paid = reader.GetDecimal("PaidAmount");

                        tbAmount.Text = (total - paid).ToString("N2");
                    }
                }
            }
        }

        private void btnRepay_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbLoanID.Text.Trim(), out int loanId))
            {
                MessageBox.Show("❌ Invalid Loan ID.");
                return;
            }

            if (!decimal.TryParse(tbAmount.Text.Trim(), out decimal payAmount) || payAmount <= 0)
            {
                MessageBox.Show("❌ Enter valid payment amount.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // 1. Fetch Loan Info
                string query = @"SELECT Amount, InterestAmount, PaidAmount 
                         FROM loan_requests 
                         WHERE LoanID = @loanId AND UserID = @userId";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanId", loanId);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                decimal total, paid;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        MessageBox.Show("❌ Loan not found.");
                        return;
                    }

                    total = reader.GetDecimal("Amount") + reader.GetDecimal("InterestAmount");
                    paid = reader.GetDecimal("PaidAmount");
                }

                decimal remaining = total - paid;

                if (paid >= total)
                {
                    MessageBox.Show("✅ This loan is already fully repaid.");
                    return;
                }

                decimal amountToUse = payAmount;
                decimal change = 0;

                if (payAmount > remaining)
                {
                    amountToUse = remaining;
                    change = payAmount - remaining;
                }


                // 2. Optional: Check User's Balance First
                string balanceQuery = "SELECT Balance FROM User_info WHERE Id = @userId";
                MySqlCommand balCmd = new MySqlCommand(balanceQuery, conn);
                balCmd.Parameters.AddWithValue("@userId", currentUserId);
                decimal currentBalance = Convert.ToDecimal(balCmd.ExecuteScalar());

                if (currentBalance < payAmount)
                {
                    MessageBox.Show("❌ Insufficient balance for repayment.");
                    return;
                }

                decimal newPaid = paid + payAmount;
                string newStatus = newPaid >= total ? "Repaid" : "Approved";

                // 3. Update loan_requests
                string update = @"UPDATE loan_requests 
                          SET PaidAmount = @paid, 
                              Status = @status, 
                              RepaidDate = IF(@status = 'Repaid', NOW(), NULL) 
                          WHERE LoanID = @loanId AND UserID = @userId";

                MySqlCommand updateCmd = new MySqlCommand(update, conn);
                updateCmd.Parameters.AddWithValue("@paid", newPaid);
                updateCmd.Parameters.AddWithValue("@status", newStatus);
                updateCmd.Parameters.AddWithValue("@loanId", loanId);
                updateCmd.Parameters.AddWithValue("@userId", currentUserId);
                updateCmd.ExecuteNonQuery();

                // 4. Deduct balance
                string deductBalance = @"UPDATE User_info 
                                 SET Balance = Balance - @payAmount 
                                 WHERE Id = @userId";

                MySqlCommand deductCmd = new MySqlCommand(deductBalance, conn);
                deductCmd.Parameters.AddWithValue("@payAmount", payAmount);
                deductCmd.Parameters.AddWithValue("@userId", currentUserId);
                deductCmd.ExecuteNonQuery();

                // 5. Log in Transactions table
                string logTxn = @"INSERT INTO Transactions (UserID, Type, Amount, Description) 
                          VALUES (@userId, 'Loan Repayment', @payAmount, CONCAT('Repayment for Loan ID: ', @loanId))";

                MySqlCommand logCmd = new MySqlCommand(logTxn, conn);
                logCmd.Parameters.AddWithValue("@userId", currentUserId);
                logCmd.Parameters.AddWithValue("@payAmount", payAmount);
                logCmd.Parameters.AddWithValue("@loanId", loanId);
                logCmd.ExecuteNonQuery();

                MessageBox.Show($"✅ Rs. {payAmount:N2} repaid successfully.\nRemaining: Rs. {total - newPaid:N2}");
                tbAmount.Clear();
                tbLoanID.Clear();
                LoadActiveLoanSummary(); // ⬅️ Refresh after repayment
                LoadUserBalance();  // 👈 Call after updating balance


            }
        }

        private void LoadActiveLoanSummary()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT LoanID, Amount, InterestAmount, PaidAmount 
                         FROM loan_requests 
                         WHERE UserID = @userId AND Status IN ('Approved', 'Pending')
                         ORDER BY LoanID DESC LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int loanId = reader.GetInt32("LoanID");
                        decimal amount = reader.GetDecimal("Amount");
                        decimal interest = reader.GetDecimal("InterestAmount");
                        decimal paid = reader.GetDecimal("PaidAmount");
                        decimal total = amount + interest;
                        decimal remaining = total - paid;

                        lblLoanID.Text = $"Loan ID: {loanId}";
                        lblLoanTotal.Text = $"Total Payable: Rs. {total:N2}";
                        lblRemaining.Text = $"Remaining: Rs. {remaining:N2}";
                        tbLoanID.Text = loanId.ToString(); // Optional pre-fill
                    }
                    else
                    {
                        lblLoanID.Text = "No active loan";
                        lblLoanTotal.Text = "N/A";
                        lblRemaining.Text = "";
                    }
                }
            }
        }


        private void LoadUserBalance()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string balanceQuery = "SELECT Balance FROM User_info WHERE Id = @userId";
                MySqlCommand cmd = new MySqlCommand(balanceQuery, conn);
                cmd.Parameters.AddWithValue("@userId", currentUserId);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    lblBalance.Text = $"Balance: Rs. {Convert.ToDecimal(result):N2}";
                }
            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            UserBankingMenu ub = new UserBankingMenu(currentUserId);
            ub.Show();
            this.Close();
        }

        private void LoanRepaymentForm_Load(object sender, EventArgs e)
        {
            LoadActiveLoanSummary();
            LoadUserBalance();

        }

        private void btnFetch_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void lblLoanID_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblBalance_Click(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
