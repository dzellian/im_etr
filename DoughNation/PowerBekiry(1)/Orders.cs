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
    public partial class Orders : Form
    {
        public Orders()
        {
            InitializeComponent();
            conn.Open();
            displayOrders();
        }

        MySqlCommand comm = new MySqlCommand();
        MySqlConnection conn = new MySqlConnection("server=localhost; user id=root; database=power_bekiry");
        MySqlDataAdapter adapter = new MySqlDataAdapter();
        MySqlDataReader dr;
        string sql = "";
        string transno = "";
        void displayOrders()
        {
            sql = @"
        SELECT trans_no, product_id, customer.cust_id,
               CONCAT(customer.fname, ' ', customer.lname) AS name,
               quantity, price, order_date, status
        FROM order_details
        JOIN customer ON order_details.cust_id = customer.cust_id
        ORDER BY CASE WHEN LOWER(status) = 'pending' THEN 0 ELSE 1 END,
                 order_date ASC";   // or DESC if you want latest first

            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                using (var dr = cmd.ExecuteReader())
                {
                    dgvOrders.Rows.Clear();
                    while (dr.Read())
                    {
                        dgvOrders.Rows.Add(
                            dr["trans_no"].ToString(),
                            dr["product_id"].ToString(),
                            dr["cust_id"].ToString(),
                            dr["name"].ToString(),
                            dr["quantity"].ToString(),
                            dr["price"].ToString(),
                            dr["order_date"].ToString(),
                            dr["status"].ToString()
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Customers cust = new Customers();
            cust.Show();
            this.Hide();
        }

        private void dgvOrders_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            transno = (dgvOrders.Rows[e.RowIndex].Cells[0].Value.ToString());
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = tbSearch.Text.Trim().ToLower();
            string sql = @"
        SELECT trans_no, product_id, customer.cust_id,
               CONCAT(customer.fname, ' ', customer.lname) AS name,
               quantity, price, order_date, status
        FROM order_details
        JOIN customer ON order_details.cust_id = customer.cust_id
        WHERE LOWER(fname) LIKE @searchTerm
           OR LOWER(lname) LIKE @searchTerm
           OR LOWER(status) LIKE @searchTerm
           OR trans_no LIKE @searchTerm
        ORDER BY CASE WHEN LOWER(status) = 'pending' THEN 0 ELSE 1 END,
                 order_date ASC";   // or DESC for latest first

            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                    using (var dr = cmd.ExecuteReader())
                    {
                        dgvOrders.Rows.Clear();
                        while (dr.Read())
                        {
                            dgvOrders.Rows.Add(
                                dr["trans_no"].ToString(),
                                dr["product_id"].ToString(),
                                dr["cust_id"].ToString(),
                                dr["name"].ToString(),
                                dr["quantity"].ToString(),
                                dr["price"].ToString(),
                                dr["order_date"].ToString(),
                                dr["status"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void updateStatus_Click(object sender, EventArgs e)
        {
            if (cbSelectStatus.Text == "") {
                MessageBox.Show("Please pick an order status");
            }
            else {
                try
                {
                    sql = @"UPDATE order_details 
                    SET status = @status
                    WHERE trans_no = @trans_no";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {

                        cmd.Parameters.AddWithValue("trans_no", int.Parse(transno));
                        cmd.Parameters.AddWithValue("status", cbSelectStatus.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }

                    cbSelectStatus.ResetText();
                    displayOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
           
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void product_Click(object sender, EventArgs e)
        {
            Products prod = new Products();
            prod.Show();
            this.Hide();
        }

        private void home_Click(object sender, EventArgs e)
        {
            Dashboard dBoard = new Dashboard();
            dBoard.Show();
            this.Hide();
        }

        private void stock_Click(object sender, EventArgs e)
        {
            Stock stock = new Stock();
            stock.Show();
            this.Hide();
        }

        private void deleteOrder_Click(object sender, EventArgs e)
        {
            try
            {
                sql = @"DELETE FROM order_details WHERE trans_no = @trans_no";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {

                    cmd.Parameters.AddWithValue("trans_no", int.Parse(transno));
                    cmd.ExecuteNonQuery();
                }

                displayOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Orders_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "All", "Pending", "Processing", "To Be Claim", "Claimed" });
            comboBox1.SelectedIndex = 0; // All
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string statusFilter = comboBox1.SelectedItem?.ToString();

            // Base query; add WHERE if a specific status is selected
            string sql = @"
        SELECT trans_no, product_id, customer.cust_id,
               CONCAT(customer.fname, ' ', customer.lname) AS name,
               quantity, price, order_date, status
        FROM order_details
        JOIN customer ON order_details.cust_id = customer.cust_id
    ";

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                sql += " WHERE LOWER(order_details.status) = @statusFilter";
            }

            sql += @"
        ORDER BY CASE WHEN LOWER(status) = 'pending' THEN 0 ELSE 1 END,
                 order_date ASC"; // or DESC for latest first

            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                        cmd.Parameters.AddWithValue("@statusFilter", statusFilter.ToLower());

                    using (var dr = cmd.ExecuteReader())
                    {
                        dgvOrders.Rows.Clear();
                        while (dr.Read())
                        {
                            dgvOrders.Rows.Add(
                                dr["trans_no"].ToString(),
                                dr["product_id"].ToString(),
                                dr["cust_id"].ToString(),
                                dr["name"].ToString(),
                                dr["quantity"].ToString(),
                                dr["price"].ToString(),
                                dr["order_date"].ToString(),
                                dr["status"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void cbSelectStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
