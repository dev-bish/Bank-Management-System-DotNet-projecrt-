using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void sgin_up_Click(object sender, EventArgs e)
        {


        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Name_label2_Click(object sender, EventArgs e)
        {

        }

        private void Login_link_Click(object sender, EventArgs e)
        {
            string name = LoginName_textBox1.Text.Trim();
            string password = LoginPawd_textBox2.Text.Trim();

            string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM User_info WHERE Name = @name AND Password = @password";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@password", password);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        MessageBox.Show("✅ Login Successful! Welcome, " + reader["Name"]);
                        int userId = Convert.ToInt32(reader["Id"]);

                        UserBankingMenu userMenu = new UserBankingMenu(userId);
                        userMenu.Show();
                        this.Hide();


                    }
                    else
                    {

                        MessageBox.Show("❌ Invalid name or password");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                LoginPawd_textBox2.Text = string.Empty; // Clear the password field on error
                LoginName_textBox1.Text = string.Empty; // Clear the name field on error
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }

        private void btmm_Click(object sender, EventArgs e)
        {
            MainSystemMenu mainSystemMenu = new MainSystemMenu();
            mainSystemMenu.Show();
            this.Hide();
        }


    }
}
