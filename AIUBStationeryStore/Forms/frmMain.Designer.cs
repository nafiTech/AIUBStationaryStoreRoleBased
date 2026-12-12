namespace AIUBStationeryStore.Forms
{
    partial class frmMain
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
            pnlHeader = new System.Windows.Forms.Panel();
            btnLogout = new System.Windows.Forms.Button();
            lblUser = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            pnlInput = new System.Windows.Forms.Panel();
            btnCategories = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            txtDescription = new System.Windows.Forms.TextBox();
            lblDescription = new System.Windows.Forms.Label();
            txtStock = new System.Windows.Forms.TextBox();
            lblStock = new System.Windows.Forms.Label();
            txtPrice = new System.Windows.Forms.TextBox();
            lblPrice = new System.Windows.Forms.Label();
            cboCategory = new System.Windows.Forms.ComboBox();
            lblCategory = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblName = new System.Windows.Forms.Label();
            pnlSearch = new System.Windows.Forms.Panel();
            txtSearch = new System.Windows.Forms.TextBox();
            lblSearch = new System.Windows.Forms.Label();
            dgvProducts = new System.Windows.Forms.DataGridView();
            label1 = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlInput.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 78, 140);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(980, 60);
            pnlHeader.TabIndex = 3;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLogout.BackColor = System.Drawing.Color.White;
            btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.ForeColor = System.Drawing.Color.FromArgb(31, 78, 140);
            btnLogout.Location = new System.Drawing.Point(876, 14);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new System.Drawing.Size(90, 32);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblUser
            // 
            lblUser.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblUser.ForeColor = System.Drawing.Color.White;
            lblUser.Location = new System.Drawing.Point(500, 19);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(366, 22);
            lblUser.TabIndex = 1;
            lblUser.Text = "Logged in as";
            lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(16, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(220, 28);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "AIUB Stationery Store";
            // 
            // pnlInput
            // 
            pnlInput.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            pnlInput.Controls.Add(btnCategories);
            pnlInput.Controls.Add(btnClear);
            pnlInput.Controls.Add(btnDelete);
            pnlInput.Controls.Add(btnUpdate);
            pnlInput.Controls.Add(btnAdd);
            pnlInput.Controls.Add(txtDescription);
            pnlInput.Controls.Add(lblDescription);
            pnlInput.Controls.Add(txtStock);
            pnlInput.Controls.Add(lblStock);
            pnlInput.Controls.Add(txtPrice);
            pnlInput.Controls.Add(lblPrice);
            pnlInput.Controls.Add(cboCategory);
            pnlInput.Controls.Add(lblCategory);
            pnlInput.Controls.Add(txtName);
            pnlInput.Controls.Add(lblName);
            pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            pnlInput.Location = new System.Drawing.Point(0, 60);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new System.Drawing.Size(980, 184);
            pnlInput.TabIndex = 2;
            // 
            // btnCategories
            // 
            btnCategories.BackColor = System.Drawing.Color.White;
            btnCategories.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCategories.Location = new System.Drawing.Point(456, 136);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new System.Drawing.Size(140, 32);
            btnCategories.TabIndex = 14;
            btnCategories.Text = "Manage Categories";
            btnCategories.UseVisualStyleBackColor = false;
            btnCategories.Click += btnCategories_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.Color.White;
            btnClear.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClear.Location = new System.Drawing.Point(346, 136);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(100, 32);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = System.Drawing.Color.FromArgb(178, 34, 34);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location = new System.Drawing.Point(236, 136);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(100, 32);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = System.Drawing.Color.FromArgb(31, 78, 140);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdate.ForeColor = System.Drawing.Color.White;
            btnUpdate.Location = new System.Drawing.Point(126, 136);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(100, 32);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.FromArgb(31, 78, 140);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location = new System.Drawing.Point(16, 136);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(100, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtDescription
            // 
            txtDescription.Location = new System.Drawing.Point(16, 96);
            txtDescription.MaxLength = 500;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new System.Drawing.Size(740, 23);
            txtDescription.TabIndex = 4;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new System.Drawing.Point(16, 76);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(67, 15);
            lblDescription.TabIndex = 8;
            lblDescription.Text = "Description";
            // 
            // txtStock
            // 
            txtStock.Location = new System.Drawing.Point(646, 38);
            txtStock.MaxLength = 9;
            txtStock.Name = "txtStock";
            txtStock.Size = new System.Drawing.Size(110, 23);
            txtStock.TabIndex = 3;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new System.Drawing.Point(646, 18);
            lblStock.Name = "lblStock";
            lblStock.Size = new System.Drawing.Size(83, 15);
            lblStock.TabIndex = 6;
            lblStock.Text = "Stock quantity";
            // 
            // txtPrice
            // 
            txtPrice.Location = new System.Drawing.Point(516, 38);
            txtPrice.MaxLength = 12;
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new System.Drawing.Size(110, 23);
            txtPrice.TabIndex = 2;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new System.Drawing.Point(516, 18);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new System.Drawing.Size(33, 15);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "Price";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new System.Drawing.Point(296, 38);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new System.Drawing.Size(200, 23);
            cboCategory.TabIndex = 1;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new System.Drawing.Point(296, 18);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(55, 15);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category";
            // 
            // txtName
            // 
            txtName.Location = new System.Drawing.Point(16, 38);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(260, 23);
            txtName.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new System.Drawing.Point(16, 18);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(82, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Product name";
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = System.Drawing.Color.White;
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSearch.Location = new System.Drawing.Point(0, 244);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new System.Drawing.Size(980, 46);
            pnlSearch.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new System.Drawing.Point(70, 11);
            txtSearch.MaxLength = 100;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by product or category";
            txtSearch.Size = new System.Drawing.Size(300, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new System.Drawing.Point(16, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new System.Drawing.Size(42, 15);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search";
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = System.Drawing.Color.White;
            dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvProducts.Location = new System.Drawing.Point(0, 290);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new System.Drawing.Size(980, 350);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.Color.DeepSkyBlue;
            label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.Color.Transparent;
            label1.Location = new System.Drawing.Point(395, 606);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(176, 25);
            label1.TabIndex = 4;
            label1.Text = "Developed by Nafi";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(980, 640);
            Controls.Add(label1);
            Controls.Add(dgvProducts);
            Controls.Add(pnlSearch);
            Controls.Add(pnlInput);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(900, 560);
            Name = "frmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "AIUB Stationery Store";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label label1;
    }
}
