using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HyperMaxSystem
{
    public partial class FrmOrders : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmOrders()
        {
            InitializeComponent();
        }

        // Load Form
        private void FrmOrders_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        // Load Orders
        private void LoadOrders()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter
                (
                "SELECT * FROM Orders",
                con
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView3.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView3.Rows.Add(
                        row["OrderID"],
                        row["CustomerID"],
                        row["ProductID"],
                        row["Quantity"],
                        row["UnitPrice"],
                        row["OrderDate"]
                    );
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Add Order
        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            if (txtOrderID.Text == "" ||
                txtCustomerID.Text == "" ||
                txtProductID.Text == "" ||
                txtQuantity.Text == "" ||
                txtUnitPrice.Text == "")
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                SqlCommand cmd = new SqlCommand
                (
                "INSERT INTO Orders VALUES (@OrderID,@CustomerID,@ProductID,@Quantity,@UnitPrice,@OrderDate)",
                con
                );

                cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);
                cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
                cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);
                cmd.Parameters.AddWithValue("@UnitPrice", txtUnitPrice.Text);
                cmd.Parameters.AddWithValue("@OrderDate", dateTimePicker1.Value);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Order Added Successfully");

                LoadOrders();

                ClearFields();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Update Order
        private void btnUpdateOrder_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count > 0)
            {
                try
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }

                    con.Open();

                    SqlCommand cmd = new SqlCommand
                    (
                    "UPDATE Orders SET CustomerID=@CustomerID,ProductID=@ProductID,Quantity=@Quantity,UnitPrice=@UnitPrice,OrderDate=@OrderDate WHERE OrderID=@OrderID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);
                    cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
                    cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                    cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);
                    cmd.Parameters.AddWithValue("@UnitPrice", txtUnitPrice.Text);
                    cmd.Parameters.AddWithValue("@OrderDate", dateTimePicker1.Value);

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Order Updated Successfully");

                    LoadOrders();

                    ClearFields();
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            else
            {
                MessageBox.Show("Please select a row to update");
            }
        }

        // Delete Order
        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count > 0)
            {
                try
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }

                    con.Open();

                    SqlCommand cmd = new SqlCommand
                    (
                    "DELETE FROM Orders WHERE OrderID=@OrderID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@OrderID",
                    dataGridView3.SelectedRows[0].Cells[0].Value.ToString());

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Order Deleted Successfully");

                    LoadOrders();

                    ClearFields();
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            else
            {
                MessageBox.Show("Please select a row to delete");
            }
        }

        // Search Order
        private void btnSearchOrder_Click(object sender, EventArgs e)
        {
            // Show All
            if (txtOrderID.Text == "")
            {
                foreach (DataGridViewRow row in dataGridView3.Rows)
                {
                    row.Visible = true;
                }

                return;
            }

            // Search In DataGridView
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                row.Visible = false;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == txtOrderID.Text)
                {
                    row.Visible = true;
                }
            }

            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                SqlCommand cmd = new SqlCommand
                (
                "SELECT * FROM Orders WHERE OrderID=@OrderID",
                con
                );

                cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtCustomerID.Text = dr["CustomerID"].ToString();
                    txtProductID.Text = dr["ProductID"].ToString();
                    txtQuantity.Text = dr["Quantity"].ToString();
                    txtUnitPrice.Text = dr["UnitPrice"].ToString();

                    dateTimePicker1.Value =
                    Convert.ToDateTime(dr["OrderDate"]);

                    MessageBox.Show("Order Found");
                }

                else
                {
                    MessageBox.Show("Order Not Found");
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Save Button
        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data Saved Successfully");
        }

        // DataGridView Click
        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView3.Rows[e.RowIndex];

                txtOrderID.Text = row.Cells[0].Value?.ToString();
                txtCustomerID.Text = row.Cells[1].Value?.ToString();
                txtProductID.Text = row.Cells[2].Value?.ToString();
                txtQuantity.Text = row.Cells[3].Value?.ToString();
                txtUnitPrice.Text = row.Cells[4].Value?.ToString();

                dateTimePicker1.Value =
                Convert.ToDateTime(row.Cells[5].Value);
            }
        }

        // Clear Fields
        private void ClearFields()
        {
            txtOrderID.Clear();
            txtCustomerID.Clear();
            txtProductID.Clear();
            txtQuantity.Clear();
            txtUnitPrice.Clear();
        }

        // Back Button
        private void button14_Click(object sender, EventArgs e)
        {
            FrmDashboard dashboard = new FrmDashboard();
            dashboard.Show();
            this.Hide();
        }

        // Logout Button
        private void button13_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Hide();
        }
    }
}