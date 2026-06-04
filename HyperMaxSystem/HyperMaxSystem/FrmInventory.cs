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
    public partial class FrmInventory : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmInventory()
        {
            InitializeComponent();
        }

        // Load Form
        private void FrmInventory_Load(object sender, EventArgs e)
        {
            LoadInventory();
        }

        // Load Inventory
        private void LoadInventory()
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
                "SELECT * FROM Inventory",
                con
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView5.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView5.Rows.Add(
                        row["InventoryID"],
                        row["ProductID"],
                        row["StockQuantity"]
                    );
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Add Inventory
        private void btnAddInventory_Click(object sender, EventArgs e)
        {
            if (txtInventoryID.Text == "" ||
                txtProductID.Text == "" ||
                txtStockQuantity.Text == "")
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
                "INSERT INTO Inventory VALUES (@InventoryID,@ProductID,@StockQuantity)",
                con
                );

                cmd.Parameters.AddWithValue("@InventoryID", txtInventoryID.Text);
                cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                cmd.Parameters.AddWithValue("@StockQuantity", txtStockQuantity.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Inventory Added Successfully");

                LoadInventory();

                ClearFields();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Update Inventory
        private void btnUpdateInventory_Click(object sender, EventArgs e)
        {
            if (dataGridView5.SelectedRows.Count > 0)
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
                    "UPDATE Inventory SET ProductID=@ProductID,StockQuantity=@StockQuantity WHERE InventoryID=@InventoryID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@InventoryID", txtInventoryID.Text);
                    cmd.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                    cmd.Parameters.AddWithValue("@StockQuantity", txtStockQuantity.Text);

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Inventory Updated Successfully");

                    LoadInventory();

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

        // Delete Inventory
        private void btnDeleteInventory_Click(object sender, EventArgs e)
        {
            if (dataGridView5.SelectedRows.Count > 0)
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
                    "DELETE FROM Inventory WHERE InventoryID=@InventoryID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@InventoryID",
                    dataGridView5.SelectedRows[0].Cells[0].Value.ToString());

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Inventory Deleted Successfully");

                    LoadInventory();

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

        // Search Inventory
        private void btnSearchInventory_Click(object sender, EventArgs e)
        {
            // Show All
            if (txtInventoryID.Text == "")
            {
                foreach (DataGridViewRow row in dataGridView5.Rows)
                {
                    row.Visible = true;
                }

                return;
            }

            // Search In DataGridView
            foreach (DataGridViewRow row in dataGridView5.Rows)
            {
                row.Visible = false;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == txtInventoryID.Text)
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
                "SELECT * FROM Inventory WHERE InventoryID=@InventoryID",
                con
                );

                cmd.Parameters.AddWithValue("@InventoryID", txtInventoryID.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtProductID.Text = dr["ProductID"].ToString();
                    txtStockQuantity.Text = dr["StockQuantity"].ToString();

                    MessageBox.Show("Inventory Found");
                }

                else
                {
                    MessageBox.Show("Inventory Not Found");
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Save Button
        private void btnSaveInventory_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data Saved Successfully");
        }

        // DataGridView Click
        private void dataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView5.Rows[e.RowIndex];

                txtInventoryID.Text = row.Cells[0].Value?.ToString();
                txtProductID.Text = row.Cells[1].Value?.ToString();
                txtStockQuantity.Text = row.Cells[2].Value?.ToString();
            }
        }

        // Clear Fields
        private void ClearFields()
        {
            txtInventoryID.Clear();
            txtProductID.Clear();
            txtStockQuantity.Clear();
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