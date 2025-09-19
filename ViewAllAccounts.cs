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
using ClosedXML.Excel;
using System.Drawing.Printing;



namespace WindowsFormsApp2
{
   
    public partial class ViewAllAccounts : Form
    {
        private string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

        public ViewAllAccounts()
        {
            InitializeComponent();
            
        }

        private void ViewAllAccounts_Load(object sender, EventArgs e)
        {
            printDocument1.PrintPage += printDocument1_PrintPage;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT Id, Name, Email, PhoneNumber, Address, Gender, Age, Balance FROM User_info";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    accountsGrid.DataSource = dt;
                    accountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    accountsGrid.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading user accounts: " + ex.Message);
                }
            }
        }

        private void accountsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btapbtn_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbSearchID.Text.Trim(), out int searchId))
            {
                MessageBox.Show("❌ Please enter a valid numeric User ID.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT Id, Name, Email, PhoneNumber, Address, Gender, Age, Balance 
                             FROM User_info 
                             WHERE Id = @userId";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@userId", searchId);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("⚠️ No user found with that ID.");
                    }

                    accountsGrid.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching for user: " + ex.Message);
                }
            }
        }

        private void dbox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e); // reuse existing load all function
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (accountsGrid.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "AllUserAccounts.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Users");

                            int row = 1;

                            // Add Column Headers
                            for (int i = 0; i < accountsGrid.Columns.Count; i++)
                            {
                                worksheet.Cell(row, i + 1).Value = accountsGrid.Columns[i].HeaderText;
                                worksheet.Cell(row, i + 1).Style.Font.SetBold();
                                worksheet.Cell(row, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                            }

                            row++;

                            // Add Rows
                            foreach (DataGridViewRow dgRow in accountsGrid.Rows)
                            {
                                for (int i = 0; i < accountsGrid.Columns.Count; i++)
                                {
                                    worksheet.Cell(row, i + 1).Value = dgRow.Cells[i].Value?.ToString();
                                }
                                row++;
                            }

                            worksheet.Columns().AdjustToContents();

                            workbook.SaveAs(sfd.FileName);
                            MessageBox.Show("Excel exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting Excel file:\n" + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("No data available to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Font headerFont = new Font("Arial", 14, FontStyle.Bold);
                Font rowFont = new Font("Arial", 10);
                float y = 50;

                // Title
                e.Graphics.DrawString("All User Accounts", headerFont, Brushes.Black, 50, y);
                y += 30;

                // Column Headers
                string[] headers = { "ID", "Name", "Email", "Phone", "Address", "Gender", "Age", "Balance" };
                int[] colWidths = { 40, 80, 130, 90, 130, 60, 40, 60 };
                int startX = 50;

                int x = startX;
                foreach (string col in headers)
                {
                    e.Graphics.DrawString(col, new Font("Arial", 9, FontStyle.Bold), Brushes.Black, x, y);
                    x += colWidths[Array.IndexOf(headers, col)];
                }
                y += 25;

                // Table rows from DataGridView
                foreach (DataGridViewRow row in accountsGrid.Rows)
                {
                    if (row.IsNewRow) continue; // Skip the last empty row

                    x = startX;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        e.Graphics.DrawString(row.Cells[i].Value?.ToString(), rowFont, Brushes.Black, x, y);
                        x += colWidths[i];
                    }
                    y += 20;

                    // Prevent cutting off page content
                    if (y > e.MarginBounds.Bottom - 40)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }

                // Footer
                y += 20;
                e.Graphics.DrawString("Printed on: " + DateTime.Now.ToString("dd MMM yyyy hh:mm tt"),
                    new Font("Arial", 9, FontStyle.Italic), Brushes.Gray, startX, y);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Print failed: " + ex.Message);
            }
        }
    }
}
