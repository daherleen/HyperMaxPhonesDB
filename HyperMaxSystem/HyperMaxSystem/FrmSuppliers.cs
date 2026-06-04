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
    public partial class FrmSuppliers : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmSuppliers()
        {
            InitializeComponent();
        }

        // Load Form
        private void FrmSuppliers_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        // Load Suppliers
        private void LoadSuppliers()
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
                "SELECT * FROM Supplier",
                con
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView4.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView4.Rows.Add(
                        row["SupplierID"],
                        row["SupplierName"],
                        row["SupplierPhone"]
                    );
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Add Supplier
        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            if (txtSupplierID.Text == "" ||
                txtSupplierName.Text == "" ||
                txtSupplierPhone.Text == "")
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
                "INSERT INTO Supplier VALUES (@SupplierID,@SupplierName,@SupplierPhone)",
                con
                );

                cmd.Parameters.AddWithValue("@SupplierID", txtSupplierID.Text);
                cmd.Parameters.AddWithValue("@SupplierName", txtSupplierName.Text);
                cmd.Parameters.AddWithValue("@SupplierPhone", txtSupplierPhone.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Supplier Added Successfully");

                LoadSuppliers();

                ClearFields();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Update Supplier
        private void btnUpdateSupplier_Click(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count > 0)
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
                    "UPDATE Supplier SET SupplierName=@SupplierName,SupplierPhone=@SupplierPhone WHERE SupplierID=@SupplierID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@SupplierID", txtSupplierID.Text);
                    cmd.Parameters.AddWithValue("@SupplierName", txtSupplierName.Text);
                    cmd.Parameters.AddWithValue("@SupplierPhone", txtSupplierPhone.Text);

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Supplier Updated Successfully");

                    LoadSuppliers();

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

        // Delete Supplier
        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count > 0)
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
                    "DELETE FROM Supplier WHERE SupplierID=@SupplierID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@SupplierID",
                    dataGridView4.SelectedRows[0].Cells[0].Value.ToString());

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Supplier Deleted Successfully");

                    LoadSuppliers();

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

        // Search Supplier
        private void btnSearchSupplier_Click(object sender, EventArgs e)
        {
            // Show All
            if (txtSupplierID.Text == "")
            {
                foreach (DataGridViewRow row in dataGridView4.Rows)
                {
                    row.Visible = true;
                }

                return;
            }

            // Search In DataGridView
            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                row.Visible = false;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == txtSupplierID.Text)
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
                "SELECT * FROM Supplier WHERE SupplierID=@SupplierID",
                con
                );

                cmd.Parameters.AddWithValue("@SupplierID", txtSupplierID.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtSupplierName.Text = dr["SupplierName"].ToString();
                    txtSupplierPhone.Text = dr["SupplierPhone"].ToString();

                    MessageBox.Show("Supplier Found");
                }

                else
                {
                    MessageBox.Show("Supplier Not Found");
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Save Button
        private void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data Saved Successfully");
        }

        // DataGridView Click
        private void dataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Clear Fields
        private void ClearFields()
        {
            txtSupplierID.Clear();
            txtSupplierName.Clear();
            txtSupplierPhone.Clear();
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

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}