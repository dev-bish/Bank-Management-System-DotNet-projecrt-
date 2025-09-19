using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using MySql.Data.MySqlClient;
using ClosedXML.Excel;
using System.Drawing.Printing;

namespace WindowsFormsApp2
{
    public partial class LoanApprovalForm : Form
    {
        public LoanApprovalForm()
        {
            InitializeComponent();
        }

        private void LoanApprovalForm_Load(object sender, EventArgs e)
        {
            printDocument1.PrintPage += printDocument1_PrintPage;
            string connectionString = "server=localhost;uid=root;pwd=wasd123!@;database=BankManagementSystem;";
            string query = "SELECT * FROM loan_requests WHERE Status = 'Pending'";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                loanGridView.DataSource = dt;
            }
        }
             private void approveBtn_Click(object sender, EventArgs e)
        {
            if (loanGridView.SelectedRows.Count == 0) return;

            int loanId = Convert.ToInt32(loanGridView.SelectedRows[0].Cells["LoanID"].Value);
            int userId = Convert.ToInt32(loanGridView.SelectedRows[0].Cells["UserID"].Value);
            decimal amount = Convert.ToDecimal(loanGridView.SelectedRows[0].Cells["Amount"].Value);

            string connectionString = "server=localhost;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // 1. Update loan status to Approved
                string updateLoan = "UPDATE loan_requests SET Status = 'Approved' WHERE LoanID = @loanId";
                MySqlCommand cmd1 = new MySqlCommand(updateLoan, conn);
                cmd1.Parameters.AddWithValue("@loanId", loanId);
                cmd1.ExecuteNonQuery();

                // 2. Add loan amount to user's balance
                string updateBalance = "UPDATE User_info SET Balance = Balance + @amount WHERE Id = @userId";
                MySqlCommand cmd2 = new MySqlCommand(updateBalance, conn);
                cmd2.Parameters.AddWithValue("@amount", amount);
                cmd2.Parameters.AddWithValue("@userId", userId);
                cmd2.ExecuteNonQuery();
            }

            MessageBox.Show("✅ Loan Approved & Balance Updated.");
            LoanApprovalForm_Load(sender, e); // Reload data
        }

        private void rejectBtn_Click(object sender, EventArgs e)
        {
            if (loanGridView.SelectedRows.Count == 0) return;

            int loanId = Convert.ToInt32(loanGridView.SelectedRows[0].Cells["LoanID"].Value);

            string connectionString = "server=localhost;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE loan_requests SET Status = 'Rejected' WHERE LoanID = @loanId";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanId", loanId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("❌ Loan Rejected.");
            LoanApprovalForm_Load(sender, e); // Refresh
        }

        private void back_Click(object sender, EventArgs e)
        {
            MainSystemMenu mainSystemMenu = new MainSystemMenu();
            mainSystemMenu.Show();
            this.Hide();
        }

        private void approveBtn_Click_1(object sender, EventArgs e)
        {
            if (loanGridView.SelectedRows.Count == 0) return;

            int loanId = Convert.ToInt32(loanGridView.SelectedRows[0].Cells["LoanID"].Value);
            int userId = Convert.ToInt32(loanGridView.SelectedRows[0].Cells["UserID"].Value);
            decimal amount = Convert.ToDecimal(loanGridView.SelectedRows[0].Cells["Amount"].Value);

            string connectionString = "server=localhost;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // 1. Update loan status to Approved
                string updateLoan = "UPDATE loan_requests SET Status = 'Approved' WHERE LoanID = @loanId";
                MySqlCommand cmd1 = new MySqlCommand(updateLoan, conn);
                cmd1.Parameters.AddWithValue("@loanId", loanId);
                cmd1.ExecuteNonQuery();

                // 2. Add loan amount to user's balance
                string updateBalance = "UPDATE User_info SET Balance = Balance + @amount WHERE Id = @userId";
                MySqlCommand cmd2 = new MySqlCommand(updateBalance, conn);
                cmd2.Parameters.AddWithValue("@amount", amount);
                cmd2.Parameters.AddWithValue("@userId", userId);
                cmd2.ExecuteNonQuery();
            }

            MessageBox.Show("✅ Loan Approved & Balance Updated.");
            LoanApprovalForm_Load(sender, e); // Reload data
        }

        private void rejectBtn_Click_1(object sender, EventArgs e)
        {
            if (loanGridView.SelectedRows.Count == 0) return;

            int loanId = Convert.ToInt32(loanGridView.SelectedRows[0].Cells["LoanID"].Value);

            string connectionString = "server=localhost;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE loan_requests SET Status = 'Rejected' WHERE LoanID = @loanId";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanId", loanId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("❌ Loan Rejected.");
            LoanApprovalForm_Load(sender, e); // Refresh
        }

        private void back_Click_1(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (loanGridView.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "PendingLoans.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Loans");

                            // Headers
                            for (int i = 0; i < loanGridView.Columns.Count; i++)
                            {
                                worksheet.Cell(1, i + 1).Value = loanGridView.Columns[i].HeaderText;
                                worksheet.Cell(1, i + 1).Style.Font.SetBold();
                            }

                            // Data
                            for (int i = 0; i < loanGridView.Rows.Count; i++)
                            {
                                for (int j = 0; j < loanGridView.Columns.Count; j++)
                                {
                                    worksheet.Cell(i + 2, j + 1).Value = loanGridView.Rows[i].Cells[j].Value?.ToString();
                                }
                            }

                            worksheet.Columns().AdjustToContents(); // Auto-fit
                            workbook.SaveAs(sfd.FileName);
                            MessageBox.Show("✅ Excel Exported Successfully!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("❌ Error exporting: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ No data to export.");
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printPreviewDialog1_Load(object sender, PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            Font rowFont = new Font("Arial", 10);
            int x = 50, y = 50;

            e.Graphics.DrawString("Pending Loan Requests", titleFont, Brushes.Black, x, y);
            y += 40;

            // Draw headers
            for (int i = 0; i < loanGridView.Columns.Count; i++)
            {
                e.Graphics.DrawString(loanGridView.Columns[i].HeaderText, rowFont, Brushes.Black, x + (i * 100), y);
            }
            y += 25;

            // Draw rows
            for (int i = 0; i < loanGridView.Rows.Count; i++)
            {
                for (int j = 0; j < loanGridView.Columns.Count; j++)
                {
                    object value = loanGridView.Rows[i].Cells[j].Value;
                    e.Graphics.DrawString(value?.ToString(), rowFont, Brushes.Black, x + (j * 100), y);
                }
                y += 20;
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Font titleFont = new Font("Arial", 16, FontStyle.Bold);
                Font headerFont = new Font("Arial", 10, FontStyle.Bold);
                Font rowFont = new Font("Arial", 10);
                int x = 50, y = 50;
                int colWidth = 100;

                // Title
                e.Graphics.DrawString("Pending Loan Requests", titleFont, Brushes.Black, x, y);
                y += 40;

                // Draw Column Headers
                for (int i = 0; i < loanGridView.Columns.Count; i++)
                {
                    string header = loanGridView.Columns[i].HeaderText;
                    e.Graphics.DrawString(header, headerFont, Brushes.Black, x + (i * colWidth), y);
                }

                y += 25;

                // Draw Rows
                for (int i = 0; i < loanGridView.Rows.Count; i++)
                {
                    for (int j = 0; j < loanGridView.Columns.Count; j++)
                    {
                        var value = loanGridView.Rows[i].Cells[j].Value?.ToString();
                        e.Graphics.DrawString(value, rowFont, Brushes.Black, x + (j * colWidth), y);
                    }
                    y += 20;
                }

                e.HasMorePages = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Printing failed: " + ex.Message);
            }
        }

        private void loanGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }

