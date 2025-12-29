using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PowerBekiry_1_
{
    public partial class Signup : Form
    {
        // Adjust your connection string as needed
        private readonly MySqlConnection conn =
            new MySqlConnection("server=localhost;user id=root;database=power_bekiry");

        public Signup()
        {
            InitializeComponent();
        }

        // Sign up / create account
        private void button1_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if(
                string.IsNullOrWhiteSpace(tbFname.Text) ||
                string.IsNullOrWhiteSpace(tbLname.Text) ||
                string.IsNullOrWhiteSpace(tbAddress.Text) ||
                string.IsNullOrWhiteSpace(tbPassword.Text) ||
                string.IsNullOrWhiteSpace(tbUsername.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Optional: check if username already exists
            const string checkSql = "SELECT COUNT(*) FROM staff WHERE Username = @uname";
            const string insertSql = @"INSERT INTO staff ( Firstname, Lastname, Address, Username, Password,Type)
                                       VALUES (@fname, @lname, @addr, @uname, @pwd,'Customer')";

            try
            {
                conn.Open();
                using (var checkCmd = new MySqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@uname", tbUsername.Text.Trim());
                    var count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Username already exists. Please choose another.");
                        return;
                    }
                }

                using (var cmd = new MySqlCommand(insertSql, conn))
                {
               
                    cmd.Parameters.AddWithValue("@fname", tbFname.Text.Trim());
                    cmd.Parameters.AddWithValue("@lname", tbLname.Text.Trim());
                    cmd.Parameters.AddWithValue("@addr", tbAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@uname", tbUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pwd", tbPassword.Text.Trim()); // consider hashing

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Account created successfully.");
                ClearInputs();
                Form1 log = new Form1();
                log.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sign up failed");
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
        }

        private void ClearInputs()
        {
       
            tbFname.Clear();
            tbLname.Clear();
            tbAddress.Clear();
            tbPassword.Clear();
            tbUsername.Clear();
        }

        // Optional: go back to login form
        private void login_Click(object sender, EventArgs e)
        {
            var login = new Form1();
            login.Show();
            this.Hide();
        }

        // Empty handlers (keep if used in designer)
        private void label3_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}