using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PowerBekiry_1_
{
    public partial class Staff : Form
    {
        public Staff()
        {
            InitializeComponent();
        }

        // Connection
        private readonly MySqlConnection conn =
            new MySqlConnection("server=localhost;user id=root;database=power_bekiry");

        private string sql = "";

        // Load all staff records into the grid
        private void LoadStaff()
        {
            sql = @"SELECT id, Firstname, Lastname, Address, Username, Password, Status FROM staff WHERE type = 'Staff'";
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
                                dr["id"].ToString(),
                                dr["Firstname"].ToString(),
                                dr["Lastname"].ToString(),
                                dr["Address"].ToString(),
                                dr["Username"].ToString(),
                                dr["Password"].ToString(),
                                dr["Status"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
        }

        private void Staff_Load(object sender, EventArgs e)
        {
            // Use the manual loader; remove the TableAdapter fill
            LoadStaff();
        }


        private void add_Click(object sender, EventArgs e)
        {
            sql = @"INSERT INTO staff (id, Firstname, Lastname, Address, Username, Password, Type, Status)
                    VALUES (@id, @fname, @lname, @addr, @uname, @pwd,'Staff', 'Active')";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());
                    cmd.Parameters.AddWithValue("@fname", tbFname.Text.Trim());
                    cmd.Parameters.AddWithValue("@lname", tbLname.Text.Trim());
                    cmd.Parameters.AddWithValue("@addr", tbAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@uname", tbUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pwd", tbPassword.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadStaff();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            sql = @"UPDATE staff
                    SET Firstname=@fname, Lastname=@lname, Address=@addr, Username=@uname, Password=@pwd
                    WHERE id=@id";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@fname", tbFname.Text.Trim());
                    cmd.Parameters.AddWithValue("@lname", tbLname.Text.Trim());
                    cmd.Parameters.AddWithValue("@addr", tbAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@uname", tbUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pwd", tbPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadStaff();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbProdID.Text)) return;

            sql = @"DELETE FROM staff WHERE id=@id";
            try
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbProdID.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadStaff();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string term = tbSearch.Text.Trim().ToLower();
            sql = @"SELECT id, Firstname, Lastname, Address, Username, Password
                    FROM staff
                    WHERE LOWER(Firstname) LIKE @term
                       OR LOWER(Lastname) LIKE @term
                       OR LOWER(Username) LIKE @term
                       OR LOWER(Address) LIKE @term
                       OR id LIKE @term";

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
                                dr["id"].ToString(),
                                dr["Firstname"].ToString(),
                                dr["Lastname"].ToString(),
                                dr["Address"].ToString(),
                                dr["Username"].ToString(),
                                dr["Password"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
        }

        private void ClearInputs()
        {
            tbProdID.Clear();
            tbFname.Clear();
            tbLname.Clear();
            tbAddress.Clear();
            tbUsername.Clear();
            tbPassword.Clear();
        }

        // Empty handlers (keep for designer)
        private void button2_Click(object sender, EventArgs e) {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }
        private void label1_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void tbProdID_TextChanged(object sender, EventArgs e) { }

        private void home_Click(object sender, EventArgs e)
        {
            Dashboard staff = new Dashboard();
            staff.Show();
            this.Hide();
        }

        private void product_Click(object sender, EventArgs e)
        {
            Products staff = new Products();
            staff.Show();
            this.Hide();
        }

        private void orders_Click(object sender, EventArgs e)
        {
            Orders staff = new Orders();
            staff.Show();
            this.Hide();
        }

        private void customers_Click(object sender, EventArgs e)
        {
            Customers staff = new Customers();
            staff.Show();
            this.Hide();
        }

        private void stock_Click(object sender, EventArgs e)
        {
            Stock staff = new Stock();
            staff.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void tbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvProducts_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            tbProdID.Text = dgvProducts.Rows[e.RowIndex].Cells[0].Value.ToString();
            tbFname.Text = dgvProducts.Rows[e.RowIndex].Cells[1].Value.ToString();
            tbLname.Text = dgvProducts.Rows[e.RowIndex].Cells[2].Value.ToString();
            tbAddress.Text = dgvProducts.Rows[e.RowIndex].Cells[3].Value.ToString();
            tbUsername.Text = dgvProducts.Rows[e.RowIndex].Cells[4].Value.ToString();
            tbPassword.Text = dgvProducts.Rows[e.RowIndex].Cells[5].Value.ToString();
            tbStatus.Text = dgvProducts.Rows[e.RowIndex].Cells[6].Value.ToString();
        }
    }
}