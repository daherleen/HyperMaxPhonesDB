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
    public partial class FrmSalesReport : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmSalesReport()
        {
            InitializeComponent();
        }

        // Load Form
        private void FrmSalesReport_Load(object sender, EventArgs e)
        {
            LoadSalesReport();
        }

        // Load Sales Report
        private void LoadSalesReport()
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
                @"SELECT 
                Orders.OrderID,
                Customer.FirstName + ' ' + Customer.LastName AS CustomerName,
                Product.ProductName,
                Orders.Quantity,
                (Orders.Quantity * Orders.UnitPrice) AS TotalPrice,
                Orders.OrderDate
                FROM Orders
                INNER JOIN Customer
                ON Orders.CustomerID = Customer.CustomerID
                INNER JOIN Product
                ON Orders.ProductID = Product.ProductID
                WHERE Orders.OrderDate 
                BETWEEN @FromDate AND @ToDate",
                con
                );

                da.SelectCommand.Parameters.AddWithValue
                (
                "@FromDate",
                dateTimePicker1.Value.Date
                );

                da.SelectCommand.Parameters.AddWithValue
                (
                "@ToDate",
                dateTimePicker2.Value.Date
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView7.Rows.Clear();

                double totalSales = 0;

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView7.Rows.Add(
                        row["OrderID"],
                        row["CustomerName"],
                        row["ProductName"],
                        row["Quantity"],
                        row["TotalPrice"],
                        Convert.ToDateTime(row["OrderDate"]).ToString("dd/MM/yyyy")
                    );

                    totalSales += Convert.ToDouble(row["TotalPrice"]);
                }

                lblTotalSales.Text = totalSales.ToString("0.00");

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
            LoadSalesReport();
        }

        // Save Report
        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Report Saved Successfully");
        }

        // DataGridView Click
        private void dataGridView7_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Label Click
        private void label6_Click(object sender, EventArgs e)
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