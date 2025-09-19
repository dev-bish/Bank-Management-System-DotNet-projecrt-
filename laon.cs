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
    public partial class laon : Form
    {
        private string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";
        private int currentUserID;
        public laon(int userId)
        {
            InitializeComponent();
            currentUserID = userId;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private bool isLoanTypeLoaded = false;

        private void laon_Load(object sender, EventArgs e)
        {
            if (cbloantype.Items.Count == 0)
            {
                cbloantype.Items.AddRange(new string[]
                {
            "Study Loan",
            "Car Loan",
            "House Loan",
            "Business Loan",
            "Personal Loan"
                });

                cbloantype.SelectedIndex = 0;
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT LoanTypeID, TypeName FROM LoanTypes";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // ✅ Ensure no duplication
                    cbloantype.DataSource = null;         // clear any old source
                    cbloantype.Items.Clear();             // remove old manual items if any
                    cbloantype.DisplayMember = "TypeName";
                    cbloantype.ValueMember = "LoanTypeID";
                    cbloantype.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load loan types: " + ex.Message);
            }
        }



        private void applybtn_Click(object sender, EventArgs e)
        {
            if (cbloantype.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a loan type.");
                return;
            }

            if (!float.TryParse(amounttbox.Text, out float amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid loan amount.");
                return;
            }

            int selectedLoanTypeID = Convert.ToInt32(cbloantype.SelectedValue);
            string loanTypeName = ((DataRowView)cbloantype.SelectedItem)["TypeName"].ToString();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Check if user already has active loan
                    string checkQuery = "SELECT COUNT(*) FROM loan_requests WHERE UserID = @UserID AND Status IN ('Pending', 'Approved')";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@UserID", currentUserID);

                    int existingLoanCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (existingLoanCount > 0)
                    {
                        MessageBox.Show("You already have an active loan request.");
                        return;
                    }

                    // 2. Get interest rate
                    string rateQuery = "SELECT InterestRate FROM LoanTypes WHERE LoanTypeID = @LoanTypeID";
                    MySqlCommand rateCmd = new MySqlCommand(rateQuery, conn);
                    rateCmd.Parameters.AddWithValue("@LoanTypeID", selectedLoanTypeID);
                    float interestRate = Convert.ToSingle(rateCmd.ExecuteScalar());

                    // 3. Calculate interest
                    float interestAmount = (loanTypeName == "Study Loan" && amount > 30000)
                        ? amount * 0.05f
                        : amount * (interestRate / 100);

                    // 4. Decide status
                    string status = amount <= 30000 ? "Approved" : "Pending";

                    // 5. Insert loan request
                    string insertQuery = @"INSERT INTO loan_requests 
                (UserID, LoanTypeID, Amount, InterestAmount, Notes, Status, RequestDate) 
                VALUES 
                (@UserID, @LoanTypeID, @Amount, @InterestAmount, @Notes, @Status, NOW())";

                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@UserID", currentUserID);
                    insertCmd.Parameters.AddWithValue("@LoanTypeID", selectedLoanTypeID);
                    insertCmd.Parameters.AddWithValue("@Amount", amount);
                    insertCmd.Parameters.AddWithValue("@InterestAmount", interestAmount);
                    insertCmd.Parameters.AddWithValue("@Notes", "Auto-approval check applied");
                    insertCmd.Parameters.AddWithValue("@Status", status);
                    insertCmd.ExecuteNonQuery();

                    // 6. Auto update balance if approved
                    if (status == "Approved")
                    {
                        string balanceQuery = "UPDATE User_info SET Balance = Balance + @amount WHERE Id = @userId";
                        MySqlCommand balanceCmd = new MySqlCommand(balanceQuery, conn);
                        balanceCmd.Parameters.AddWithValue("@amount", amount);
                        balanceCmd.Parameters.AddWithValue("@userId", currentUserID);
                        balanceCmd.ExecuteNonQuery();
                    }

                    // 7. Log the transaction
                    string txnQuery = @"INSERT INTO Transactions (UserID, Type, Amount, Description) 
                VALUES (@UserID, 'Loan Taken', @Amount, CONCAT('Loan of Rs. ', @Amount, ' for ', @LoanType))";

                    MySqlCommand txnCmd = new MySqlCommand(txnQuery, conn);
                    txnCmd.Parameters.AddWithValue("@UserID", currentUserID);
                    txnCmd.Parameters.AddWithValue("@Amount", amount);
                    txnCmd.Parameters.AddWithValue("@LoanType", loanTypeName);
                    txnCmd.ExecuteNonQuery();

                    MessageBox.Show($"Loan request {status} successfully.\nInterest: Rs. {interestAmount:N2}", "Success");
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }


        // Optional helper to clear form
        private void ClearForm()
        {
            cbloantype.SelectedIndex = 0;
            amounttbox.Clear();
        }

        private void GoBackToUserMenu()
        {
            this.Hide(); // Close current loan form
            UserBankingMenu userMenu = new UserBankingMenu(currentUserID); // Open user menu
            userMenu.Show();
        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void backtouserMbtn_Click(object sender, EventArgs e)
        {
            UserBankingMenu userBankingMenu = new UserBankingMenu(currentUserID);
            userBankingMenu.Show();
            this.Hide(); // Close the current form
        }

        private void reset(object sender, EventArgs e)
        {

        }
    }
    }
   

