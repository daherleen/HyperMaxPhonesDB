using System;
using System.Windows.Forms;

namespace HyperMaxSystem
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        // Open Customer Management Form
        private void button1_Click(object sender, EventArgs e)
        {
            FrmCustomers customers = new FrmCustomers();
            customers.Show();
            this.Hide();
        }

        // Back Button
        private void button14_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Hide();
        }

        // Logout Button
        private void button13_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            FrmProducts frm = new FrmProducts();
            frm.Show();
            this.Hide();
        }

       

        private void button8_Click(object sender, EventArgs e)
        {
            FrmOrders frm = new FrmOrders();
            frm.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            FrmSuppliers frm = new FrmSuppliers();
            frm.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {

            FrmInventory frm = new FrmInventory();
            frm.Show();
            this.Hide();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            FrmReportsDashboard frm = new FrmReportsDashboard();
            frm.Show();
            this.Hide();
        }
    }
}