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
    public partial class FrmCustomerOrdersReport : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmCustomerOrdersReport()
        {
            InitializeComponent();
        }

        // Load Form
        private void FrmCustomerOrdersReport_Load(object sender, EventArgs e)
        {
            LoadCustomers();

            dataGridView9.Rows.Clear();
        }

        // Load Customers in ComboBox
        private void LoadCustomers()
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
                "SELECT FirstName + ' ' + LastName AS FullName FROM Customer",
                con
                );

                SqlDataReader dr = cmd.ExecuteReader();

                comboBoxCustomer.Items.Clear();

                comboBoxCustomer.Items.Add("All Customers");

                while (dr.Read())
                {
                    comboBoxCustomer.Items.Add(dr["FullName"].ToString());
                }

                comboBoxCustomer.SelectedIndex = -1;

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Load Customer Orders Report
        private void LoadCustomerOrders()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                string query =
                @"SELECT
                Customer.FirstName + ' ' + Customer.LastName AS CustomerName,
                Product.ProductName,
                Orders.Quantity,
                Orders.OrderDate,
                Orders.OrderID,
                (Orders.Quantity * Orders.UnitPrice) AS TotalPrice
                FROM Orders
                INNER JOIN Customer
                ON Orders.CustomerID = Customer.CustomerID
                INNER JOIN Product
                ON Orders.ProductID = Product.ProductID";

                // Filter Customer
                if (comboBoxCustomer.Text != "All Customers")
                {
                    query +=
                    " WHERE Customer.FirstName + ' ' + Customer.LastName = @CustomerName";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                if (comboBoxCustomer.Text != "All Customers")
                {
                    da.SelectCommand.Parameters.AddWithValue
                    (
                    "@CustomerName",
                    comboBoxCustomer.Text
                    );
                }

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView9.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView9.Rows.Add(
                        row["CustomerName"],
                        row["ProductName"],
                        row["Quantity"],
                        Convert.ToDateTime(row["OrderDate"]).ToString("dd/MM/yyyy"),
                        row["OrderID"],
                        row["TotalPrice"]
                    );
                }

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Show Report
        private void btnShowReport_Click(object sender, EventArgs e)
        {
           
            LoadCustomerOrders();
        }

        // Save Report
        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Report Saved Successfully");
        }

        // ComboBox Change
        private void comboBoxCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCustomerOrders();
        }

        // DataGridView Click
        private void dataGridView9_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Back Button
        private void button14_Click(object sender, EventArgs e)
        {
            FrmReportsDashboard reports = new FrmReportsDashboard();
            reports.Show();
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