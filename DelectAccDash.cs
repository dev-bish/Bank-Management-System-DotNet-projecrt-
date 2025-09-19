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
    public partial class DelectAccDash : Form
    {
        public DelectAccDash()
        {
            InitializeComponent();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(deleteIdtb.Text))
            {
                MessageBox.Show("Please enter a valid User ID.");
                return;
            }

            int userId;
            if (!int.TryParse(deleteIdtb.Text.Trim(), out userId))
            {
                MessageBox.Show("User ID must be a number.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No)
                return;

            using (MySqlConnection conn = new MySqlConnection("server=localhost;uid=root;pwd=wasd123!@;database=BankManagementSystem;"))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM User_info WHERE Id = @Id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", userId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("User account deleted successfully.");
                        deleteIdtb.Clear();

                        //// Optional: Refresh user list
                        //ViewAccbtn_Click.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("No user found with the provided ID.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message);
                }
            }
        }

        private void DelectAccDash_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void deleteIdtb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
