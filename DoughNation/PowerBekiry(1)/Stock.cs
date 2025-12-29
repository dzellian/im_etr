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
    public partial class Stock : Form
    {
        public Stock()
        {
            InitializeComponent();
            conn.Open();
            displayStock();
        }
        MySqlCommand comm = new MySqlCommand();
        MySqlConnection conn = new MySqlConnection("server=localhost; user id=root; database=power_bekiry");
        MySqlDataAdapter adapter = new MySqlDataAdapter();
        MySqlDataReader dr;
        string sql = "";
        string inv_id = "";

        void displayStock()
        {

            sql = @"SELECT product_inventory.prod_inv_id, product.product_id, 
                product.product_name, stock FROM product_inventory 
                JOIN product ON product_inventory.product_id = product.product_id";

            try
            {

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    using (var dr = cmd.ExecuteReader())
                    {

                        dgvStock.Rows.Clear();

                        while (dr.Read())
                        {
                            dgvStock.Rows.Add(
                                dr[0].ToString(),
                                dr[1].ToString(),
                                dr[2].ToString(),
                                dr[3].ToString()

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

        private void Stock_Load(object sender, EventArgs e)
        {

        }

        private void customers_Click(object sender, EventArgs e)
        {
            Customers cust = new Customers();
            cust.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Orders order = new Orders();
            order.Show();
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

        private void logout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void dgvStock_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            inv_id = (dgvStock.Rows[e.RowIndex].Cells[0].Value.ToString());
        }

        private void updateStock_Click(object sender, EventArgs e)
        {
            if (tbStock.Text == "")
            {
                MessageBox.Show("Please input valid stock quantity");
            }
            else
            {
                try
                {
                    sql = @"UPDATE product_inventory 
                    SET stock = @stock
                    WHERE prod_inv_id = @prod_inv_id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {

                        cmd.Parameters.AddWithValue("prod_inv_id", int.Parse(inv_id));
                        cmd.Parameters.AddWithValue("stock", tbStock.Text);
                        cmd.ExecuteNonQuery();
                    }

                    tbStock.Clear();
                    displayStock();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = textBox1.Text.Trim().ToLower();

            sql = @"SELECT product_inventory.prod_inv_id, product.product_id, 
                product.product_name, stock FROM product_inventory 
                JOIN product ON product_inventory.product_id = product.product_id
                 WHERE LOWER(product.product_name) LIKE @searchTerm";

            try
            {

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                    using (var dr = cmd.ExecuteReader())
                    {

                        dgvStock.Rows.Clear();

                        while (dr.Read())
                        {
                            dgvStock.Rows.Add(
                                dr[0].ToString(),
                                dr[1].ToString(),
                                dr[2].ToString(),
                                dr[3].ToString()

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

        private void button3_Click(object sender, EventArgs e)
        {
            new Staff().Show();
            this.Hide();
        }
    }
}
