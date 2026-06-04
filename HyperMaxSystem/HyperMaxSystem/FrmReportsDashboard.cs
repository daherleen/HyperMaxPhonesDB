using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HyperMaxSystem
{
    public partial class FrmReportsDashboard : Form
    {
        public FrmReportsDashboard()
        {
            InitializeComponent();
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            FrmSalesReport frm = new FrmSalesReport();
            frm.Show();
            this.Hide();
        }

        private void btnInventoryReport_Click(object sender, EventArgs e)
        {
            FrmInventoryReport frm = new FrmInventoryReport();
            frm.Show();
            this.Hide();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            FrmDashboard dashboard = new FrmDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnCustomerOrdersReport_Click(object sender, EventArgs e)
        {
            FrmCustomerOrdersReport frm = new FrmCustomerOrdersReport();
            frm.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Hide();
        }
    }
}
