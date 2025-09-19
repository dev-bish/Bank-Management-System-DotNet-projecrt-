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
    public partial class Admin : Form
    {
        string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";
        public Admin()
        {
            InitializeComponent();
            //loginbtn.Click += new EventHandler(loginbtn_Click);
        }

        private void btmm_Click(object sender, EventArgs e)
        {
            MainSystemMenu mainSystemMenu = new MainSystemMenu();
            mainSystemMenu.Show();
            this.Hide();
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(idtb.Text) || string.IsNullOrWhiteSpace(pintb.Text))
            {
                MessageBox.Show("Please enter both Admin ID and PIN.");
                return;
            }

            int adminID;
            if (!int.TryParse(idtb.Text, out adminID))
            {
                MessageBox.Show("Admin ID must be a number.");
                return;
            }

            string pin = pintb.Text.Trim();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM Admins WHERE AdminID = @AdminID AND PinCode = @PinCode";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@AdminID", adminID);
                    cmd.Parameters.AddWithValue("@PinCode", pin);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            MessageBox.Show("Login successful!", "Welcome Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Open Admin Panel
                            AdminDashboard adminDashboard = new AdminDashboard();
                            adminDashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Admin ID or PIN.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void idtb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
