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
    public partial class FrmCustomers : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmCustomers()
        {
            InitializeComponent();
        }

        // Load Data From SQL
        private void FrmCustomers_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        // Load Customers
        private void LoadCustomers()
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
                "SELECT * FROM Customer",
                con
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView1.Rows.Add(
                        row["CustomerID"],
                        row["FirstName"],
                        row["LastName"],
                        row["PhoneNumber"],
                        row["Email"],
                        row["Country"],
                        row["City"],
                        row["District"]
                    );
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Add Customer
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (txtCustomerID.Text == "" ||
                txtFirstName.Text == "" ||
                txtLastName.Text == "" ||
                txtPhone.Text == "" ||
                txtEmail.Text == "" ||
                txtCountry.Text == "" ||
                txtCity.Text == "" ||
                txtDistrict.Text == "")
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }
            // Phone Validation
            if (!txtPhone.Text.All(Char.IsDigit))
            {
                MessageBox.Show(
                "Phone Number must contain numbers only"
                );

                return;
            }

            if (txtPhone.Text.Length != 10)
            {
                MessageBox.Show(
                "Phone Number must be exactly 10 digits"
                );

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
                "INSERT INTO Customer VALUES (@CustomerID,@FirstName,@LastName,@PhoneNumber,@Email,@District,@City,@Country)",
                con
                );

                cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@District", txtDistrict.Text);
                cmd.Parameters.AddWithValue("@City", txtCity.Text);
                cmd.Parameters.AddWithValue("@Country", txtCountry.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Customer Added Successfully");

                LoadCustomers();

                ClearFields();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Delete Customer
        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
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
                    "DELETE FROM Customer WHERE CustomerID=@CustomerID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@CustomerID",
                    dataGridView1.SelectedRows[0].Cells[0].Value.ToString());

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Customer Deleted Successfully");

                    LoadCustomers();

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

        // Search Customer
        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            // Show All
            if (txtCustomerID.Text == "")
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Visible = true;
                }

                return;
            }

            // Search In DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Visible = false;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == txtCustomerID.Text)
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
                "SELECT * FROM Customer WHERE CustomerID=@CustomerID",
                con
                );

                cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtFirstName.Text = dr["FirstName"].ToString();
                    txtLastName.Text = dr["LastName"].ToString();
                    txtPhone.Text = dr["PhoneNumber"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                    txtCountry.Text = dr["Country"].ToString();
                    txtCity.Text = dr["City"].ToString();
                    txtDistrict.Text = dr["District"].ToString();

                    MessageBox.Show("Customer Found");
                }

                else
                {
                    MessageBox.Show("Customer Not Found");
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Update Customer
        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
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
                    "UPDATE Customer SET FirstName=@FirstName,LastName=@LastName,PhoneNumber=@PhoneNumber,Email=@Email,District=@District,City=@City,Country=@Country WHERE CustomerID=@CustomerID",
                    con
                    );

                    cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@PhoneNumber", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@District", txtDistrict.Text);
                    cmd.Parameters.AddWithValue("@City", txtCity.Text);
                    cmd.Parameters.AddWithValue("@Country", txtCountry.Text);

                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Customer Updated Successfully");

                    LoadCustomers();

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

        // DataGridView Click
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtCustomerID.Text = row.Cells[0].Value?.ToString();
                txtFirstName.Text = row.Cells[1].Value?.ToString();
                txtLastName.Text = row.Cells[2].Value?.ToString();
                txtPhone.Text = row.Cells[3].Value?.ToString();
                txtEmail.Text = row.Cells[4].Value?.ToString();
                txtCountry.Text = row.Cells[5].Value?.ToString();
                txtCity.Text = row.Cells[6].Value?.ToString();
                txtDistrict.Text = row.Cells[7].Value?.ToString();
            }
        }

        // Clear Fields
        private void ClearFields()
        {
            txtCustomerID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCountry.Clear();
            txtCity.Clear();
            txtDistrict.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data Saved Successfully");
        }
    }
}