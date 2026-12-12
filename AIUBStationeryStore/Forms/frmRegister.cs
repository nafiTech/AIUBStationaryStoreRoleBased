using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using AIUBStationeryStore.DataAccess;
using AIUBStationeryStore.Models;
using AIUBStationeryStore.Services;

namespace AIUBStationeryStore.Forms
{
    public partial class frmRegister : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string RegisteredUsername { get; private set; }

        public frmRegister()
        {
            InitializeComponent();
            cboRole.SelectedIndex = 0; // Customer by default
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Replace(" ", "").Replace("-", "");
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (fullName.Length == 0)
            {
                Warn("Please enter your full name.", txtFullName);
                return;
            }

            if (!Validator.IsValidPhone(phone))
            {
                Warn("Please enter a valid phone number (10 to 15 digits).", txtPhone);
                return;
            }

            if (!Validator.IsValidUsername(username))
            {
                Warn("Username must be 3 to 30 characters: letters, numbers, underscore or dot.", txtUsername);
                return;
            }

            if (!Validator.IsValidPassword(password))
            {
                Warn("Password must be at least 6 characters.", txtPassword);
                return;
            }

            if (password != confirm)
            {
                Warn("Password and confirm password do not match.", txtConfirm);
                return;
            }

            if (cboRole.SelectedItem == null)
            {
                Warn("Please select a role (Customer or Admin).", cboRole);
                return;
            }

            string role = cboRole.SelectedItem.ToString();

            var user = new User
            {
                FullName = fullName,
                Phone = phone,
                Username = username,
                PasswordHash = PasswordHasher.Hash(password),
                Role = role
            };

            try
            {
                UserRepository.Insert(user);

                MessageBox.Show("Account created successfully. You can now log in.", "Sign up",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RegisteredUsername = username;
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                Warn("This username is already taken. Please choose another one.", txtUsername);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Sign up",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Warn(string message, Control focusTarget)
        {
            MessageBox.Show(message, "Sign up", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusTarget.Focus();
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}