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

namespace PowerBekiry_1_
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            conn.Open();
            displayCustomers();
            displayTotalOrders();
            displayPending();
            displayProcessing();
            displayToBeClaimed();
            displayClaimed();
        }

        MySqlCommand comm = new MySqlCommand();
        MySqlConnection conn = new MySqlConnection("server=localhost; user id=root; database=power_bekiry");
        MySqlDataAdapter adapter = new MySqlDataAdapter();
        MySqlDataReader dr;
        string sql = "";
        string totalCustomers = "";
        string totalOrders = "";
        string totalPending = "";
        string totalProcessing = "";
        string totalToBeClaimed = "";
        string totalClaimed = "";

        void displayCustomers()
        {
            sql = @"SELECT COUNT(*) FROM customer";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.CommandText = sql;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            totalCustomers = dr[0].ToString();
                         
                        }
                    }
                }
                lblCustomers.Text = totalCustomers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void displayTotalOrders()
        {
            sql = @"SELECT COUNT(*) FROM order_details";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.CommandText = sql;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            totalOrders = dr[0].ToString();

                        }
                    }
                }
                lblTotalOrders.Text = totalOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void displayPending()
        {
            string status = "Pending";

            sql = $@"SELECT COUNT(status) FROM order_details WHERE status = '{status}'";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.CommandText = sql;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            totalPending = dr[0].ToString();

                        }
                    }
                }
                pendingLabel.Text = totalPending;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void displayProcessing()
        {
            string status = "Processing";

            sql = $@"SELECT COUNT(status) FROM order_details WHERE status = '{status}'";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.CommandText = sql;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            totalProcessing = dr[0].ToString();

                        }
                    }
                }
                processingLabel.Text = totalProcessing;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void displayToBeClaimed()
        {
            string status = "To Be Claimed";

            sql = $@"SELECT COUNT(status) FROM order_details WHERE status = '{status}'";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.CommandText = sql;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            totalToBeClaimed = dr[0].ToString();

                        }
                    }
                }
                tobeclaimedLabel.Text = totalToBeClaimed;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void displayClaimed()
        {
            string status = "Claimed";

            sql = $@"SELECT COUNT(status) FROM order_details WHERE status = '{status}'";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.CommandText = sql;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            totalClaimed = dr[0].ToString();

                        }
                    }
                }
                claimedLabel.Text = totalClaimed;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void stock_Click(object sender, EventArgs e)
        {
            Stock stock = new Stock();
            stock.Show();
            this.Hide();
        }

        private void products_Click(object sender, EventArgs e)
        {
            Products prod = new Products();
            prod.Show();
            this.Hide();
        }

        private void customers_Click(object sender, EventArgs e)
        {
            Customers cust = new Customers();
            cust.Show();
            this.Hide();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void orders_Click(object sender, EventArgs e)
        {
            Orders order = new Orders();
            order.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void lblCustomers_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Staff().Show();
            this.Hide();
        }
    }
}
