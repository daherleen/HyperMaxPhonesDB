using System;
using System.Windows.Forms;

namespace HyperMaxSystem
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Empty Fields
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show(
                "Please enter Username and Password",
                "Login Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );

                return;
            }

            // Correct Login
            if
            (
                (txtUsername.Text == "leen" &&
                 txtPassword.Text == "1233")

                 ||

                (txtUsername.Text == "admin" &&
                 txtPassword.Text == "1234")
            )
            {
                FrmDashboard dashboard = new FrmDashboard();
                dashboard.Show();
                this.Hide();
            }

            // Wrong Login
            else
            {
                MessageBox.Show(
                "Incorrect Username or Password",
                "Login Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}