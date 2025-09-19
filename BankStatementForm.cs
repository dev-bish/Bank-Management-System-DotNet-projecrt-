using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using iTextSharp.text;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using ClosedXML.Excel;
using System.Drawing.Printing;




namespace WindowsFormsApp2
{
    public partial class BankStatementForm : Form
    {
        private int userId;
        private string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";
        private Bitmap memoryImage; // To capture the panel/screen


        public BankStatementForm(int currentUserId)
        {
            InitializeComponent();
            userId = currentUserId;
        }

        private void BankStatementForm_Load(object sender, EventArgs e)
        {
            LoadUserInfo();
            LoadTransactions();
          

        }



        private void LoadUserInfo()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Name, Email, PhoneNumber, Address FROM User_info WHERE Id = @userId";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblName.Text = reader["Name"].ToString();
                            lblId.Text = userId.ToString();
                            lblEmail.Text = reader["Email"].ToString();
                            lblPhone.Text = reader["PhoneNumber"].ToString();
                            lblAddress.Text = reader["Address"].ToString();
                            lblDate.Text = "Date: " + DateTime.Now.ToString("dd MMM yyyy"); // e.g., 25 Jun 2025
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading user info: " + ex.Message);
                }
            }
        }

        private void LoadTransactions()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Type, Amount, Date, Description FROM transactions WHERE UserID = @userId ORDER BY Date DESC";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvTransactions.DataSource = dt;

                    decimal totalCredit = 0, totalDebit = 0, startingBalance = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        string type = row["Type"].ToString().ToLower();
                        decimal amount = Convert.ToDecimal(row["Amount"]);

                        if (type == "deposit" || type == "credit")
                            totalCredit += amount;
                        else if (type == "withdraw" || type == "debit")
                            totalDebit += amount;
                    }

                    // Assuming starting balance was 0 for now
                    decimal endingBalance = startingBalance + totalCredit - totalDebit;

                    // Show in labels
                    lblStartingBalance.Text = $"Starting Balance: Rs. {startingBalance}";
                    lblTotalCredit.Text = $"Total Credit: Rs. {totalCredit}";
                    lblTotalDebit.Text = $"Total Debit: Rs. {totalDebit}";
                    lblEndingBalance.Text = $"Ending Balance: Rs. {endingBalance}";

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading transactions: " + ex.Message);
                }
            }
        }


        private void btnExportPdf_Click(object sender, EventArgs e)
        {
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            UserBankingMenu userBankingMenu = new UserBankingMenu(userId);
            userBankingMenu.Show();
            this.Hide();
        }

        private void dgvTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblAddressTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void btnExportPDF_Click_1(object sender, EventArgs e)
        {
            DataTable dt = GetFilteredTransactions(); // Get filtered data
            CalculateSummary(dt); // Update summary

            if (dt.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "BankStatement.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                        PdfWriter writer = PdfWriter.GetInstance(pdfDoc, new FileStream(sfd.FileName, FileMode.Create));
                        pdfDoc.Open();

                        // Title
                        Paragraph title = new Paragraph("Bank Statement\n\n",
                        FontFactory.GetFont("Arial", BaseFont.CP1252, 17f, iTextSharp.text.Font.BOLD)
        );

                        // User Info
                        string userInfo = $"Name: {lblName.Text}   ID: {lblId.Text}\n" +
                                          $"Email: {lblEmail.Text}   Phone: {lblPhone.Text}\n" +
                                          $"Address: {lblAddress.Text}\n{lblDate.Text}\n\n";
                        pdfDoc.Add(new Paragraph(userInfo));

                        // Table Headers
                        PdfPTable pdfTable = new PdfPTable(4); // 4 columns: Type, Amount, Date, Description
                        pdfTable.WidthPercentage = 100;
                        string[] headers = { "Type", "Amount", "Date", "Description" };
                        foreach (string header in headers)
                        {
                            PdfPCell headerCell = new PdfPCell(new Phrase(header));
                            headerCell.BackgroundColor = new BaseColor(240, 240, 240);
                            pdfTable.AddCell(headerCell);
                        }

                        // Table Rows
                        foreach (DataRow row in dt.Rows)
                        {
                            pdfTable.AddCell(row["Type"].ToString());
                            pdfTable.AddCell(row["Amount"].ToString());
                            pdfTable.AddCell(Convert.ToDateTime(row["Date"]).ToString("dd-MM-yyyy"));
                            pdfTable.AddCell(row["Description"].ToString());
                        }

                        pdfDoc.Add(pdfTable);

                        // Summary
                        pdfDoc.Add(new Paragraph($"\n{lblStartingBalance.Text}"));
                        pdfDoc.Add(new Paragraph($"{lblTotalCredit.Text}"));
                        pdfDoc.Add(new Paragraph($"{lblTotalDebit.Text}"));
                        pdfDoc.Add(new Paragraph($"{lblEndingBalance.Text}"));

                        // Footer
                        Paragraph footer = new Paragraph(
                 "This is a system-generated bank statement.",
                 FontFactory.GetFont("Arial", 10f, iTextSharp.text.Font.ITALIC)
             );
                        pdfDoc.Close();
                        writer.Close();

                        MessageBox.Show("PDF Exported Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting PDF:\n" + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("No records to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "BankStatement.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Statement");

                            int row = 1;

                            // 1. Header
                            worksheet.Cell(row++, 1).Value = "Bank Statement";
                            worksheet.Range(row - 1, 1, row - 1, 5).Merge().Style
                                .Font.SetBold()
                                .Font.SetFontSize(16)
                                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                            // 2. User Info
                            worksheet.Cell(row++, 1).Value = $"Name: {lblName.Text}";
                            worksheet.Cell(row++, 1).Value = $"ID: {lblId.Text}";
                            worksheet.Cell(row++, 1).Value = $"Email: {lblEmail.Text}";
                            worksheet.Cell(row++, 1).Value = $"Phone: {lblPhone.Text}";
                            worksheet.Cell(row++, 1).Value = $"Address: {lblAddress.Text}";
                            worksheet.Cell(row++, 1).Value = $"{lblDate.Text}";
                            row++; // Empty row

                            // 3. Table Headers
                            for (int i = 0; i < dgvTransactions.Columns.Count; i++)
                            {
                                worksheet.Cell(row, i + 1).Value = dgvTransactions.Columns[i].HeaderText;
                                worksheet.Cell(row, i + 1).Style.Font.SetBold();
                                worksheet.Cell(row, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                            }

                            row++;

                            // 4. Data Rows
                            foreach (DataGridViewRow dgRow in dgvTransactions.Rows)
                            {
                                for (int i = 0; i < dgvTransactions.Columns.Count; i++)
                                {
                                    worksheet.Cell(row, i + 1).Value = dgRow.Cells[i].Value?.ToString();
                                }
                                row++;
                            }

                            // 5. Summary
                            row++;
                            worksheet.Cell(row++, 1).Value = lblStartingBalance.Text;
                            worksheet.Cell(row++, 1).Value = lblTotalCredit.Text;
                            worksheet.Cell(row++, 1).Value = lblTotalDebit.Text;
                            worksheet.Cell(row++, 1).Value = lblEndingBalance.Text;

                            // 6. Footer
                            row += 2;
                            worksheet.Cell(row++, 1).Value = "This is a system-generated bank statement.";
                            worksheet.Cell(row++, 1).Value = "Thank you for banking with us.";

                            // Auto-size columns
                            worksheet.Columns().AdjustToContents();

                            // Save file
                            workbook.SaveAs(sfd.FileName);
                            MessageBox.Show("Excel file exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("No records to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private DataTable GetFilteredTransactions()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT Type, Amount, Date, Description 
                         FROM transactions 
                         WHERE UserID = @userId AND Date BETWEEN @start AND @end 
                         ORDER BY Date DESC";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@start", startDatePicker.Value.Date);
                cmd.Parameters.AddWithValue("@end", endDatePicker.Value.Date.AddDays(1).AddSeconds(-1));

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        private void LoadFilteredTransactions()
        {
            DataTable dt = GetFilteredTransactions();
            dgvTransactions.DataSource = dt;
            CalculateSummary(dt); // Optional: Update summary based on filtered data
        }


        private void CalculateSummary(DataTable dt)
        {
            decimal totalCredit = 0, totalDebit = 0, startingBalance = 0;

            foreach (DataRow row in dt.Rows)
            {
                string type = row["Type"].ToString().ToLower();
                decimal amount = Convert.ToDecimal(row["Amount"]);

                if (type == "deposit" || type == "credit")
                    totalCredit += amount;
                else if (type == "withdraw" || type == "debit")
                    totalDebit += amount;
            }

            decimal endingBalance = startingBalance + totalCredit - totalDebit;

            lblStartingBalance.Text = $"Starting Balance: Rs. {startingBalance}";
            lblTotalCredit.Text = $"Total Credit: Rs. {totalCredit}";
            lblTotalDebit.Text = $"Total Debit: Rs. {totalDebit}";
            lblEndingBalance.Text = $"Ending Balance: Rs. {endingBalance}";
        }

        private void endDatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadFilteredTransactions();
        }

        private void startDatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadTransactions();
        }



        private void CaptureScreen()
        {
            Graphics myGraphics = this.CreateGraphics();
            Size s = this.Size;
            memoryImage = new Bitmap(s.Width, s.Height, myGraphics);
            Graphics memoryGraphics = Graphics.FromImage(memoryImage);
            memoryGraphics.CopyFromScreen(this.Location.X, this.Location.Y, 0, 0, s);
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                // Set font for title
                System.Drawing.Font titleFont = new System.Drawing.Font("Arial", 20, FontStyle.Bold);
                e.Graphics.DrawString("Bank Statement", titleFont, Brushes.Black, new PointF(50, 50));

                // Draw user info
                System.Drawing.Font infoFont = new System.Drawing.Font("Arial", 10, FontStyle.Regular);
                float y = 90;
                e.Graphics.DrawString($"Name: {lblName.Text}", infoFont, Brushes.Black, 50, y); y += 20;
                e.Graphics.DrawString($"ID: {lblId.Text}", infoFont, Brushes.Black, 50, y); y += 20;
                e.Graphics.DrawString($"Email: {lblEmail.Text}", infoFont, Brushes.Black, 50, y); y += 20;
                e.Graphics.DrawString($"Phone: {lblPhone.Text}", infoFont, Brushes.Black, 50, y); y += 20;
                e.Graphics.DrawString($"Address: {lblAddress.Text}", infoFont, Brushes.Black, 50, y); y += 30;

                // Draw column headers
                System.Drawing.Font headerFont = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
                int startX = 50, startY = (int)y, colSpacing = 150;
                e.Graphics.DrawString("Type", headerFont, Brushes.Black, startX, startY);
                e.Graphics.DrawString("Amount", headerFont, Brushes.Black, startX + colSpacing, startY);
                e.Graphics.DrawString("Date", headerFont, Brushes.Black, startX + colSpacing * 2, startY);
                e.Graphics.DrawString("Description", headerFont, Brushes.Black, startX + colSpacing * 3, startY);

                y += 25;
                System.Drawing.Font rowFont = new System.Drawing.Font("Arial", 9);
                DataTable dt = GetFilteredTransactions();

                // Loop through filtered transactions
                foreach (DataRow row in dt.Rows)
                {
                    e.Graphics.DrawString(row["Type"].ToString(), rowFont, Brushes.Black, startX, y);
                    e.Graphics.DrawString(row["Amount"].ToString(), rowFont, Brushes.Black, startX + colSpacing, y);
                    e.Graphics.DrawString(Convert.ToDateTime(row["Date"]).ToString("dd-MM-yyyy"), rowFont, Brushes.Black, startX + colSpacing * 2, y);
                    e.Graphics.DrawString(row["Description"].ToString(), rowFont, Brushes.Black, startX + colSpacing * 3, y);
                    y += 20;
                }

                // Summary
                y += 20;
                e.Graphics.DrawString(lblStartingBalance.Text, infoFont, Brushes.Black, 50, y); y += 20;
                e.Graphics.DrawString(lblTotalCredit.Text, infoFont, Brushes.Black, 50, y); y += 20;
                e.Graphics.DrawString(lblTotalDebit.Text, infoFont, Brushes.Black, 50, y); y += 20;
                e.Graphics.DrawString(lblEndingBalance.Text, infoFont, Brushes.Black, 50, y); y += 30;

                // Footer
                e.Graphics.DrawString("This is a system-generated bank statement.", infoFont, Brushes.Gray, 50, y);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Printing failed: " + ex.Message);
            }
        }
      
        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Clear filters (reset date pickers to a default range)
            startDatePicker.Value = DateTime.Now.AddMonths(-1); // Example: 1 month ago
            endDatePicker.Value = DateTime.Now;

            // Reload all transactions (not filtered)
            LoadTransactions();
        }

        private void lblStartingBalance_Click(object sender, EventArgs e)
        {

        }

        private void lblEndingBalance_Click(object sender, EventArgs e)
        {

        }

        private void lblId_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalDebit_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalCredit_Click(object sender, EventArgs e)
        {

        }
    }
}

