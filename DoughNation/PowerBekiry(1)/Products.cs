using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PowerBekiry_1_
{
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();

            // Populate filters (adjust items as needed)
            category.Items.Clear();
            category.Items.AddRange(new object[] { "All", "Bread", "Cakes", "Pastries" });
            category.SelectedIndex = 0;

            stockss.Items.Clear();
            stockss.Items.AddRange(new object[] { "All", "No Stocks", "Low Stocks" });
            stockss.SelectedIndex = 0;

            DisplayProducts();
        }

        private readonly MySqlConnection conn =
            new MySqlConnection("server=localhost; user id=root; database=power_bekiry");
        private string sql = "";

        private void Products_Load(object sender, EventArgs e)
        {
            DisplayProducts();
        }

        private void DisplayProducts()
        {
            sql = @"SELECT p.product_id, p.product_name, p.category, p.description,
                           p.price, p.image_url, pi.stock
                    FROM product p
                    JOIN product_inventory pi ON p.product_id = pi.product_id";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        dgvProducts.Rows.Clear();
                        while (dr.Read())
                        {
                            dgvProducts.Rows.Add(
                                dr["product_id"].ToString(),
                                dr["product_name"].ToString(),
                                dr["category"].ToString(),
                                dr["description"].ToString(),
                                dr["price"].ToString(),
                                dr["image_url"].ToString(),
                                dr["stock"].ToString()
                            );
                        }
                    }
                }
                ApplyStockColors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        private void ApplyStockColors()
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.IsNewRow) continue;
                int stock;
                if (int.TryParse(row.Cells[6].Value?.ToString(), out stock))
                {
                    if (stock == 0)
                        row.DefaultCellStyle.BackColor = Color.LightCoral; // out of stock
                    else if (stock < 5)
                        row.DefaultCellStyle.BackColor = Color.Khaki;      // low stock
                    else
                        row.DefaultCellStyle.BackColor = Color.White;      // normal
                }
            }
        }

        private void ClearForm()
        {
            tbProdID.Clear();
            tbProdName.Clear();
            tbDesc.Clear();
            tbPrice.Clear();
            tbImageUrl.Clear();
            tbStock.Clear();
            if (category.Items.Count > 0) category.SelectedIndex = 0;
        }

        private void dgvProducts_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            tbProdID.Text = row.Cells[0].Value.ToString();
            tbProdName.Text = row.Cells[1].Value.ToString();
            comboBox1.SelectedItem = row.Cells[2].Value.ToString();
            tbDesc.Text = row.Cells[3].Value.ToString();
            tbPrice.Text = row.Cells[4].Value.ToString();
            tbImageUrl.Text = row.Cells[5].Value.ToString();
            tbStock.Text = row.Cells[6].Value.ToString();
        }

        // Add product
        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Add Product?", "Add", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            sql = @"INSERT INTO product (product_id, product_name, category, description, price, image_url)
                    VALUES (@id, @name, @cat, @desc, @price, @img)";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());
                    cmd.Parameters.AddWithValue("@name", tbProdName.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", comboBox1.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@desc", tbDesc.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", double.Parse(tbPrice.Text));
                    cmd.Parameters.AddWithValue("@img", tbImageUrl.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                sql = @"INSERT INTO product_inventory (product_id, stock) VALUES (@id, @stock)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());
                    cmd.Parameters.AddWithValue("@stock", tbStock.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClearForm();
                DisplayProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally {}
        }

        // Update product
        private void update_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Update Product Details?", "Update", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                sql = @"UPDATE product
                        SET product_name = @name,
                            category = @cat,
                            description = @desc,
                            price = @price,
                            image_url = @img
                        WHERE product_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());
                    cmd.Parameters.AddWithValue("@name", tbProdName.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", comboBox1.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@desc", tbDesc.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", double.Parse(tbPrice.Text));
                    cmd.Parameters.AddWithValue("@img", tbImageUrl.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                sql = @"UPDATE product_inventory SET stock = @stock WHERE product_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    int stock;
                    if (!int.TryParse(tbStock.Text, out stock))
                    {
                        MessageBox.Show("Invalid stock format.");
                        return;
                    }
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());
                    cmd.Parameters.AddWithValue("@stock", stock);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClearForm();
                DisplayProducts();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { }
        }

        // Delete product
        private void delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbProdID.Text)) return;
            if (MessageBox.Show("Delete Product?", "Delete", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            sql = "DELETE FROM product WHERE product_id = @id";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                DisplayProducts();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        // Search
        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string term = tbSearch.Text.Trim().ToLower();
            sql = @"SELECT p.product_id, p.product_name, p.category, p.description,
                           p.price, p.image_url, pi.stock
                    FROM product p
                    JOIN product_inventory pi ON p.product_id = pi.product_id
                    WHERE LOWER(p.product_id) LIKE @term
                       OR LOWER(p.product_name) LIKE @term
                       OR LOWER(p.category) LIKE @term";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@term", "%" + term + "%");
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        dgvProducts.Rows.Clear();
                        while (dr.Read())
                        {
                            dgvProducts.Rows.Add(
                                dr["product_id"].ToString(),
                                dr["product_name"].ToString(),
                                dr["category"].ToString(),
                                dr["description"].ToString(),
                                dr["price"].ToString(),
                                dr["image_url"].ToString(),
                                dr["stock"].ToString()
                            );
                        }
                    }
                }
                ApplyStockColors();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        // Category filter
        private void category_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sel = category.SelectedItem?.ToString();
            sql = @"SELECT p.product_id, p.product_name, p.category, p.description,
                           p.price, p.image_url, pi.stock
                    FROM product p
                    JOIN product_inventory pi ON p.product_id = pi.product_id";
            if (!string.IsNullOrEmpty(sel) && sel != "All")
            {
                sql += " WHERE p.category = @cat";
            }

            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (!string.IsNullOrEmpty(sel) && sel != "All")
                        cmd.Parameters.AddWithValue("@cat", sel);
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        dgvProducts.Rows.Clear();
                        while (dr.Read())
                        {
                            dgvProducts.Rows.Add(
                                dr["product_id"].ToString(),
                                dr["product_name"].ToString(),
                                dr["category"].ToString(),
                                dr["description"].ToString(),
                                dr["price"].ToString(),
                                dr["image_url"].ToString(),
                                dr["stock"].ToString()
                            );
                        }
                    }
                }
                ApplyStockColors();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        // Stock filter
        private void stockss_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sel = stockss.SelectedItem?.ToString();
            sql = @"SELECT p.product_id, p.product_name, p.category, p.description,
                           p.price, p.image_url, pi.stock
                    FROM product p
                    JOIN product_inventory pi ON p.product_id = pi.product_id";
            if (!string.IsNullOrEmpty(sel) && sel != "All")
            {
                if (sel == "No Stocks")
                    sql += " WHERE pi.stock = 0";
                else if (sel == "Low Stocks")
                    sql += " WHERE pi.stock > 0 AND pi.stock < 5";
            }

            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        dgvProducts.Rows.Clear();
                        while (dr.Read())
                        {
                            dgvProducts.Rows.Add(
                                dr["product_id"].ToString(),
                                dr["product_name"].ToString(),
                                dr["category"].ToString(),
                                dr["description"].ToString(),
                                dr["price"].ToString(),
                                dr["image_url"].ToString(),
                                dr["stock"].ToString()
                            );
                        }
                    }
                }
                ApplyStockColors();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        // Navigation
        private void logout_Click(object sender, EventArgs e) { new Form1().Show(); this.Hide(); }
        private void home_Click(object sender, EventArgs e) { new Dashboard().Show(); this.Hide(); }
        private void customers_Click(object sender, EventArgs e) { new Customers().Show(); this.Hide(); }
        private void orders_Click(object sender, EventArgs e) { new Orders().Show(); this.Hide(); }
        private void stock_Click(object sender, EventArgs e) { new Stock().Show(); this.Hide(); }
        private void button2_Click_1(object sender, EventArgs e) { new Staff().Show(); this.Hide(); }

        // Empty handlers
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}