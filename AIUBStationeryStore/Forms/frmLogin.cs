using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using AIUBStationeryStore.DataAccess;
using AIUBStationeryStore.Models;
using AIUBStationeryStore.Services;

namespace AIUBStationeryStore.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0)
            {
                MessageBox.Show("Please enter your username.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (password.Length == 0)
            {
                MessageBox.Show("Please enter your password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                User user = UserRepository.GetByUsername(username);

                if (user != null && PasswordHasher.Verify(password, user.PasswordHash))
                {
                    Session.CurrentUser = user;
                    DialogResult = DialogResult.OK;   
                }
                else
                {
                    MessageBox.Show("Incorrect username or password.", "Login failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Could not connect to the database.\n\n" +
                    "Check that SQL Server Express is running, the database script was executed, " +
                    "and the connection string in App.config is correct.\n\nDetails: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var register = new frmRegister())
            {
                if (register.ShowDialog(this) == DialogResult.OK)
                {
                    
                    txtUsername.Text = register.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblSubtitle_Click(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }
        private void lblNoAccount_Click(object sender, EventArgs e) { }
        private void frmLogin_Load(object sender, EventArgs e) { }
    }
}