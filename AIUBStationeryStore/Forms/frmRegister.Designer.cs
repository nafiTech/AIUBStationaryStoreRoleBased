namespace AIUBStationeryStore.Forms
{
    partial class frmRegister
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblFullName = new System.Windows.Forms.Label();
            txtFullName = new System.Windows.Forms.TextBox();
            lblPhone = new System.Windows.Forms.Label();
            txtPhone = new System.Windows.Forms.TextBox();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblConfirm = new System.Windows.Forms.Label();
            txtConfirm = new System.Windows.Forms.TextBox();
            chkShowPassword = new System.Windows.Forms.CheckBox();
            lblRole = new System.Windows.Forms.Label();
            cboRole = new System.Windows.Forms.ComboBox();
            btnRegister = new System.Windows.Forms.Button();
            lblHaveAccount = new System.Windows.Forms.Label();
            lnkLogin = new System.Windows.Forms.LinkLabel();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(31, 78, 140);
            lblTitle.Location = new System.Drawing.Point(224, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(380, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Create Account";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new System.Drawing.Point(264, 77);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new System.Drawing.Size(59, 15);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full name";
            // 
            // txtFullName
            // 
            txtFullName.Location = new System.Drawing.Point(264, 97);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new System.Drawing.Size(300, 23);
            txtFullName.TabIndex = 0;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new System.Drawing.Point(264, 133);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(41, 15);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new System.Drawing.Point(264, 153);
            txtPhone.MaxLength = 20;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new System.Drawing.Size(300, 23);
            txtPhone.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(264, 189);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(60, 15);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new System.Drawing.Point(264, 209);
            txtUsername.MaxLength = 30;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(300, 23);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(264, 245);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(57, 15);
            lblPassword.TabIndex = 7;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(264, 265);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(300, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new System.Drawing.Point(264, 301);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new System.Drawing.Size(104, 15);
            lblConfirm.TabIndex = 9;
            lblConfirm.Text = "Confirm password";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new System.Drawing.Point(264, 321);
            txtConfirm.MaxLength = 100;
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new System.Drawing.Size(300, 23);
            txtConfirm.TabIndex = 4;
            txtConfirm.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new System.Drawing.Point(264, 357);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(30, 15);
            lblRole.TabIndex = 11;
            lblRole.Text = "Role";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "Customer", "Admin" });
            cboRole.Location = new System.Drawing.Point(264, 377);
            cboRole.Name = "cboRole";
            cboRole.Size = new System.Drawing.Size(300, 23);
            cboRole.TabIndex = 5;
            // 
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new System.Drawing.Point(264, 413);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new System.Drawing.Size(108, 19);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = System.Drawing.Color.FromArgb(31, 78, 140);
            btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRegister.ForeColor = System.Drawing.Color.White;
            btnRegister.Location = new System.Drawing.Point(264, 445);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new System.Drawing.Size(300, 36);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblHaveAccount
            // 
            lblHaveAccount.AutoSize = true;
            lblHaveAccount.ForeColor = System.Drawing.Color.DimGray;
            lblHaveAccount.Location = new System.Drawing.Point(306, 501);
            lblHaveAccount.Name = "lblHaveAccount";
            lblHaveAccount.Size = new System.Drawing.Size(142, 15);
            lblHaveAccount.TabIndex = 14;
            lblHaveAccount.Text = "Already have an account?";
            // 
            // lnkLogin
            // 
            lnkLogin.AutoSize = true;
            lnkLogin.Location = new System.Drawing.Point(453, 501);
            lnkLogin.Name = "lnkLogin";
            lnkLogin.Size = new System.Drawing.Size(76, 15);
            lnkLogin.TabIndex = 8;
            lnkLogin.TabStop = true;
            lnkLogin.Text = "Back to login";
            lnkLogin.LinkClicked += lnkLogin_LinkClicked;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(899, 560);
            Controls.Add(lnkLogin);
            Controls.Add(lblHaveAccount);
            Controls.Add(btnRegister);
            Controls.Add(chkShowPassword);
            Controls.Add(cboRole);
            Controls.Add(lblRole);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmRegister";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "AIUB Stationery Store - Sign Up";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblHaveAccount;
        private System.Windows.Forms.LinkLabel lnkLogin;
    }
}