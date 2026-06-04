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
    public partial class FrmProducts : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmProducts()
        {
            InitializeComponent();
        }

        // Load Form
        private void FrmProducts_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // Load Products
        private void LoadProducts()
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
                "SELECT * FROM Product",
                con
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView2.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView2.Rows.Add(
                        row["ProductID"],
                        row["ProductName"],
                        row["Brand"],
                        row["Model"],
                        row["Price"],
                        row["Description"],
                        row["CategoryID"],
                        row["SupplierID"]
                    );
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Add Product
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (txtProductID.Text == "" ||
                txtProductName.Text == "" ||
                txtBrand.Text == "" ||
                txtModel.Text == "" ||
                txtPrice.Text == "" ||
                txtDescription.Text == "" ||
                txtCategoryID.Text == "" ||
                txtSupplierID.Text == "")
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
                "INSERT INTO Product VALUES (@ProductID,@ProductName,@Brand,@Model,@Price,@Description,@CategoryID,@SupplierID)",
                con
                );

                cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text);
                cmd.Parameters.AddWithValue("@Brand", txtBrand.Text);
                cmd.Parameters.AddWithValue("@Model", txtModel.Text);
                cmd.Parameters.AddWithValue("@Price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@CategoryID", txtCategoryID.Text);
                cmd.Parameters.AddWithValue("@SupplierID", txtSupplierID.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Product Added Successfully");

                LoadProducts();

                ClearFields();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Update Product
        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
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
                    "UPDATE Product SET ProductName=@ProductName,Brand=@Brand,Model=@Model,Price=@Price,Description=@Description,CategoryID=@CategoryID,SupplierID=@SupplierID WHERE ProductID=@ProductID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                    cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@Brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@Model", txtModel.Text);
                    cmd.Parameters.AddWithValue("@Price", txtPrice.Text);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@CategoryID", txtCategoryID.Text);
                    cmd.Parameters.AddWithValue("@SupplierID", txtSupplierID.Text);

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Product Updated Successfully");

                    LoadProducts();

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

        // Delete Product
        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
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
                    "DELETE FROM Product WHERE ProductID=@ProductID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@ProductID",
                    dataGridView2.SelectedRows[0].Cells[0].Value.ToString());

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Product Deleted Successfully");

                    LoadProducts();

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

        // Search Product
       
           private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            // Show All
            if (txtProductID.Text == "")
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    row.Visible = true;
                }

                return;
            }

            // Search In DataGridView
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Visible = false;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == txtProductID.Text)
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
                "SELECT * FROM Product WHERE ProductID=@ProductID",
                con
                );

                cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtProductName.Text = dr["ProductName"].ToString();
                    txtBrand.Text = dr["Brand"].ToString();
                    txtModel.Text = dr["Model"].ToString();
                    txtPrice.Text = dr["Price"].ToString();
                    txtDescription.Text = dr["Description"].ToString();
                    txtCategoryID.Text = dr["CategoryID"].ToString();
                    txtSupplierID.Text = dr["SupplierID"].ToString();

                    MessageBox.Show("Product Found");
                }

                else
                {
                    MessageBox.Show("Product Not Found");
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Save Button
        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data Saved Successfully");
        }

        // DataGridView Click
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];

                txtProductID.Text = row.Cells[0].Value?.ToString();
                txtProductName.Text = row.Cells[1].Value?.ToString();
                txtBrand.Text = row.Cells[2].Value?.ToString();
                txtModel.Text = row.Cells[3].Value?.ToString();
                txtPrice.Text = row.Cells[4].Value?.ToString();
                txtDescription.Text = row.Cells[5].Value?.ToString();
                txtCategoryID.Text = row.Cells[6].Value?.ToString();
                txtSupplierID.Text = row.Cells[7].Value?.ToString();
            }
        }

        // Clear Fields
        private void ClearFields()
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            txtPrice.Clear();
            txtDescription.Clear();
            txtCategoryID.Clear();
            txtSupplierID.Clear();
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