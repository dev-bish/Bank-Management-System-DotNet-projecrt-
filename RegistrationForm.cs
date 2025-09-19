using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Spreadsheet;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp2
{
    public partial class RegistrationForm : Form
    {


        public RegistrationForm()
        {
            InitializeComponent();
            genderComboBox.Items.AddRange(new string[] { "Male", "Female", "Other" }); // Items are added here
            genderComboBox.SelectedIndex = 0; // This selects the first item
        }

        private void button1_Click(object sender, EventArgs e)
        {


            // 1. Get inputs from your Registration Form's TextBoxes
            // Ensure these match the actual names of your TextBoxes on the form!
            string name = Tbname.Text.Trim();
            string passwordString = Tbp.Text.Trim(); // <-- Changed from Rpawd to Tbp
            string id = Tbi.Text.Trim(); // Assuming 'ID' is also a string/varchar in your database
            int age = (int)numericUpDown1.Value;
            string gender = genderComboBox.SelectedItem?.ToString() ?? "";
            string email = tbEmail.Text.Trim();
            string address = tbAddress.Text.Trim();
            string fatherName = tbFatherName.Text.Trim();
            string phone = tbPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10)
            {

                MessageBox.Show("Please enter a valid phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
                tbPhone.Clear();
                tbPhone.Focus();
            }

            if (!int.TryParse(id, out int numericId) || id.Length != 3)
            {
                MessageBox.Show("❌ User ID must be exactly 4 numeric digits (e.g., 1001).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Tbi.Clear();
                Tbi.Focus();
                return;
            }



            if (age < 18)
            {
                MessageBox.Show("Only users aged 18 or above can register.", "Age Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown1.Focus();
                return;
               
            }
            // ... (existing basic validation for empty name and id fields)

            // --- Code for Integer Password/PIN Conversion and Validation ---
            int passwordInt; // This variable will hold the integer value of the password

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(passwordString) || string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Name, Password, and ID are all required for registration. Please fill all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Tbname.Clear();
                Tbp.Clear(); // <-- Changed from Rpawd to Tbp
                return;
            }

            // Try to parse the string from the password textbox into an integer
            if (!int.TryParse(passwordString, out passwordInt))
            {
                MessageBox.Show("Invalid Password/PIN: Please enter a numeric value (e.g., 1234).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Tbp.Clear(); // <-- Changed from Rpawd to Tbp
                Tbp.Focus(); // <-- Changed from Rpawd to Tbp
                return; // Stop the registration process
            }

            // Optional: Add specific length validation if your PIN/numeric password has a fixed length
            // For example, if it must be exactly 4 digits:
            if (passwordString.Length != 4)
            {
                MessageBox.Show("Invalid Password/PIN: Must be exactly 4 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Tbp.Clear(); // <-- Changed from Rpawd to Tbp
                Tbp.Focus(); // <-- Changed from Rpawd to Tbp
                return;
            }


            // Your MySQL Connection String (make sure the password is correct for your root user)
            string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";

            // --- Database Registration Logic ---
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 2. Check for Duplicate User (by ID or Name/Username)
                    // It's crucial to prevent duplicate registrations for unique fields like ID or Username.
                    string checkQuery = "SELECT COUNT(*) FROM User_info WHERE ID = @id OR Name = @name";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@id", id);
                    checkCmd.Parameters.AddWithValue("@name", name);

                    // ExecuteScalar retrieves a single value (the count in this case)
                    int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (existingCount > 0)
                    {
                        MessageBox.Show("Registration failed: A user with this ID or Name already exists. Please choose a different ID/Name.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Stop the registration process
                    }

                    // 3. Insert New User Data
                    // WARNING: Storing passwords in plain text is a MAJOR SECURITY VULNERABILITY!
                    // For a real application, you MUST hash and salt passwords before storing them.
                    // Example: using BCrypt, Argon2, or PBKDF2 (requires additional libraries/logic).
                    // This example stores it in plain text to match your current login implementation,
                    // but be aware of the security risk.

                    string insertQuery = "INSERT INTO User_info (ID, Name, Password, Age, Gender, Email, Address, FatherName, PhoneNumber) " +
                                         "VALUES (@id, @name, @password, @age, @gender, @email, @address, @fatherName, @phone)";

                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@id", id);
                    insertCmd.Parameters.AddWithValue("@name", name);
                    insertCmd.Parameters.AddWithValue("@password", passwordInt);
                    insertCmd.Parameters.AddWithValue("@age", age);
                    insertCmd.Parameters.AddWithValue("@gender", gender);
                    insertCmd.Parameters.AddWithValue("@email", email);
                    insertCmd.Parameters.AddWithValue("@address", address);
                    insertCmd.Parameters.AddWithValue("@fatherName", fatherName);
                    insertCmd.Parameters.AddWithValue("@phone", phone);



                    // ExecuteNonQuery returns the number of rows affected (should be 1 for a successful insert)
                    int rowsAffected = insertCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("✅ Registration Successful! You can now log in with your new credentials.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Optionally, clear the input fields after successful registration
                        Tbname.Clear();
                        Tbp.Clear();
                        Tbi.Clear();
                        numericUpDown1.Value = numericUpDown1.Minimum; // Reset to minimum value
                        genderComboBox.SelectedIndex = 0; // Reset to first item
                        tbEmail.Clear();
                        tbAddress.Clear();
                        tbFatherName.Clear();
                        tbPhone.Clear();
                        tbAddress.Clear();

                        label1.Text = "Registration Successful! You can now log in with your new credentials.";
                        LoginForm loginForm = new LoginForm();
                        loginForm.Show();
                        this.Hide(); // Hide the registration form after successful registration
                        // Optionally, you can redirect the user to the login form
                        // Or close the registration form to return to the login screen
                        // this.Close();
                    }
                    else
                    {

                        MessageBox.Show("❌ Registration failed. No new user was added to the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                // Catch any database-related errors (e.g., connection issues, table schema mismatches)
                MessageBox.Show("❌ Error during registration: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void Rpawd_Click(object sender, EventArgs e)
        {

        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void genderComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}