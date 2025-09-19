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
    public partial class AdminDashboard : Form
    {
        private string connectionString = "server=localhost;port=3306;uid=root;pwd=wasd123!@;database=BankManagementSystem;";
        public AdminDashboard()
        {
            InitializeComponent();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DelectAccDash delectAccDash = new DelectAccDash();
            delectAccDash.Show();
            Hide();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }



        private void ViewAccbtn_Click(object sender, EventArgs e)
        {
            ViewAllAccounts viewAllAccounts = new ViewAllAccounts();
            viewAllAccounts.Show();
            Hide();


        }

        private void bankManagementSystemDataSetBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void accountsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void bb_Click(object sender, EventArgs e)
        {
            MainSystemMenu mainSystemMenu = new MainSystemMenu();
            mainSystemMenu.Show();
            Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            LoanApprovalForm loanApprovalForm = new LoanApprovalForm();
            loanApprovalForm.Show();
            this.Hide();
        }
    }
}
