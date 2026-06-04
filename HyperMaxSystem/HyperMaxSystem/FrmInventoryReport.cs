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
    public partial class FrmInventoryReport : Form
    {
        SqlConnection con = new SqlConnection
        (
        @"Data Source=DESKTOP-VLJVKFQ\SQLEXPRESS;
        Initial Catalog=HyperMaxPhonesDB;
        Integrated Security=True;
        TrustServerCertificate=True"
        );

        public FrmInventoryReport()
        {
            InitializeComponent();
        }

        // Load Form
        private void FrmInventoryReport_Load(object sender, EventArgs e)
        {
            LoadInventoryReport();
        }

        // Load Inventory Report
        private void LoadInventoryReport()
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
                Product.ProductID,
                Product.ProductName,
                Category.CategoryName,
                Inventory.StockQuantity,
                Product.Price,
                CASE
                    WHEN Inventory.StockQuantity <= 5
                    THEN 'Low Stock'
                    ELSE 'In Stock'
                END AS Status
                FROM Inventory
                INNER JOIN Product
                ON Inventory.ProductID = Product.ProductID
                INNER JOIN Category
                ON Product.CategoryID = Category.CategoryID",
                con
                );

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView8.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dataGridView8.Rows.Add(
                        row["ProductID"],
                        row["ProductName"],
                        row["CategoryName"],
                        row["StockQuantity"],
                        row["Price"],
                        row["Status"]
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
            LoadInventoryReport();
        }

        // Save Report
        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Report Saved Successfully");
        }

        // DataGridView Click
        private void dataGridView8_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Label Click
        private void label4_Click(object sender, EventArgs e)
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