using System;
using System.Windows.Forms;

namespace DakshJewels
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "admin")
            {
                // Hide this form and show the main form
                this.Hide();
                MainForm mainForm = new MainForm();
                mainForm.ShowDialog(); // or mainForm.Show();
                this.Close(); // Close login form after MainForm closes
            }
            else
            {
                MessageBox.Show("Invalid Password, try again!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                txtPassword.SelectAll();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Close entire app
        }
    }
}
