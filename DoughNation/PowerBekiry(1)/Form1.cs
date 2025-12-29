using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PowerBekiry_1_
{
    public partial class Form1 : Form
    {
        // adjust your connection string
        private readonly MySqlConnection conn =
            new MySqlConnection("server=localhost;user id=root;database=power_bekiry");

        public Form1()
        {
            InitializeComponent();
        }

        private void login_Click(object sender, EventArgs e)
        {
            var user = tbUsername.Text.Trim();
            var pass = tbPassword.Text.Trim();

            // fixed admin
            if (user == "admin" && pass == "admin")
            {
                new Dashboard().Show();
                this.Hide();
                return;
            }

            // check staff table
            const string sql = @"SELECT Type FROM staff WHERE Username=@u AND Password=@p";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", user);
                    cmd.Parameters.AddWithValue("@p", pass);

                    conn.Open();
                    var typeObj = cmd.ExecuteScalar();
                    conn.Close();

                    if (typeObj == null)
                    {
                        MessageBox.Show("Invalid username/password");
                        return;
                    }

                    var type = typeObj.ToString().Trim().ToLower();

                    if (type == "staff")
                    {
                        new StaffDashboard().Show();      
                        this.Hide();
                    }
                    else if (type == "customer")
                    {
                        new CustomerDasboard().Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show($"Unknown user type: {type}");
                    }
                }
            }
            catch (Exception ex)
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                MessageBox.Show(ex.Message, "Login error");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Signup().Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}