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
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
            conn.Open();
            displayCustomers();
        }

        MySqlCommand comm = new MySqlCommand();
        MySqlConnection conn = new MySqlConnection("server=localhost; user id=root; database=power_bekiry");
        MySqlDataAdapter adapter = new MySqlDataAdapter();
        MySqlDataReader dr;
        string sql = "";
        string cust_id = "";
        void displayCustomers()
        {

            sql = @"SELECT cust_id, CONCAT(customer.fname, ' ', customer.lname) AS name, 
                username, sex, mobile_no FROM customer";

            try
            {

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    using (var dr = cmd.ExecuteReader())
                    {

                        dgvCustomers.Rows.Clear();

                        while (dr.Read())
                        {
                            dgvCustomers.Rows.Add(
                                dr[0].ToString(),
                                dr[1].ToString(),
                                dr[2].ToString(),
                                dr[3].ToString(),
                                dr[4].ToString()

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

        private void home_Click(object sender, EventArgs e)
        {
            Dashboard dBoard = new Dashboard();
            dBoard.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Products prod = new Products();
            prod.Show();
            this.Hide();
        }

        private void orders_Click(object sender, EventArgs e)
        {
            Orders order = new Orders();
            order.Show();
            this.Hide();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = tbSearch.Text.Trim().ToLower();


            string sql = $@"SELECT cust_id, CONCAT(customer.fname, ' ', customer.lname) AS name, 
                username, sex, mobile_no FROM customer
                WHERE LOWER(fname) LIKE @searchTerm OR LOWER(lname) LIKE @searchTerm
                OR LOWER(username) LIKE @searchTerm";

            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                    using (var dr = cmd.ExecuteReader())
                    {
                        dgvCustomers.Rows.Clear();
                        while (dr.Read())
                        {
                            dgvCustomers.Rows.Add(
                                dr["cust_id"].ToString(),
                                dr["username"].ToString(),
                                dr["name"].ToString(),
                                dr["sex"].ToString(),
                                dr["mobile_no"].ToString()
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

        private void deleteOrder_Click(object sender, EventArgs e)
        {
            try
            {
                sql = @"DELETE FROM customer WHERE cust_id = @cust_id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {

                    cmd.Parameters.AddWithValue("cust_id", int.Parse(cust_id));
                    cmd.ExecuteNonQuery();
                }

                displayCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvCustomers_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            cust_id = (dgvCustomers.Rows[e.RowIndex].Cells[0].Value.ToString());
        }

        private void stock_Click(object sender, EventArgs e)
        {
            Stock stock = new Stock();
            stock.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new Staff().Show();
            this.Hide();
        }
    }
}
