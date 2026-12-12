using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using AIUBStationeryStore.DataAccess;
using AIUBStationeryStore.Models;
using AIUBStationeryStore.Services;

namespace AIUBStationeryStore.Forms
{
    public partial class frmMain : BaseForm
    {
        private const int LowStockLimit = 5;

        private int _selectedProductId = 0;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool LoggedOut { get; private set; }

        public frmMain()
        {
            InitializeComponent();
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        }

        /// <summary>
        /// Main form is available to every authenticated user.
        /// Admin-only UI is controlled in <see cref="ApplyRoleBasedAccess"/>.
        /// </summary>
        protected override bool RequiresAdmin => false;

        /// <summary>
        /// Role-based UI adjustments via inheritance instead of hard-coded checks
        /// scattered through the form.
        /// </summary>
        protected override void ApplyRoleBasedAccess()
        {
            User user = Session.CurrentUser;
            lblUser.Text = user.FullName + "  (" + user.Role + ")";

            // Admin-only input panel (Add / Update / Delete / Categories)
            pnlInput.Visible = IsAdmin;

            if (IsAdmin)
            {
                LoadCategories();
                ClearInputs();
            }

            LoadProducts();
        }

        private void LoadCategories()
        {
            try
            {
                DataTable categories = CategoryRepository.GetAll();
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
                cboCategory.DataSource = categories;
                cboCategory.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void LoadProducts()
        {
            try
            {
                dgvProducts.DataSource = ProductRepository.GetAll(txtSearch.Text.Trim());

                dgvProducts.Columns["ProductId"].Visible = false;
                dgvProducts.Columns["CategoryId"].Visible = false;
                dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
                dgvProducts.Columns["StockQuantity"].HeaderText = "Stock";
                dgvProducts.Columns["Description"].FillWeight = 200;

                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
                dgvProducts.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvProducts.Columns["StockQuantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dgvProducts.ClearSelection();
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Only admins can populate the edit panel
            if (e.RowIndex < 0 || !IsAdmin) return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            _selectedProductId = Convert.ToInt32(row.Cells["ProductId"].Value);
            txtName.Text = row.Cells["ProductName"].Value.ToString();
            cboCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
            txtPrice.Text = Convert.ToDecimal(row.Cells["Price"].Value).ToString("0.00", CultureInfo.CurrentCulture);
            txtStock.Text = Convert.ToInt32(row.Cells["StockQuantity"].Value).ToString();
            txtDescription.Text = row.Cells["Description"].Value == DBNull.Value
                ? ""
                : row.Cells["Description"].Value.ToString();

            SetButtonState();
        }

        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;

            if (dgvProducts.Columns[e.ColumnIndex].Name == "StockQuantity"
                && Convert.ToInt32(e.Value) <= LowStockLimit)
            {
                e.CellStyle.ForeColor = Color.Firebrick;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;

            Product product;
            if (!TryReadInputs(out product)) return;

            try
            {
                ProductRepository.Insert(product);
                LoadProducts();
                ClearInputs();
                MessageBox.Show("Product added.", "AIUB Stationery Store",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;

            if (_selectedProductId == 0)
            {
                MessageBox.Show("Select a product from the grid first.", "AIUB Stationery Store",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Product product;
            if (!TryReadInputs(out product)) return;
            product.ProductId = _selectedProductId;

            try
            {
                ProductRepository.Update(product);
                LoadProducts();
                ClearInputs();
                MessageBox.Show("Product updated.", "AIUB Stationery Store",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;

            if (_selectedProductId == 0)
            {
                MessageBox.Show("Select a product from the grid first.", "AIUB Stationery Store",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete the product \"" + txtName.Text + "\"?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                ProductRepository.Delete(_selectedProductId);
                LoadProducts();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            dgvProducts.ClearSelection();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;

            using (var form = new frmCategories())
            {
                form.ShowDialog(this);
            }

            // The category list may have changed, so reload it and the grid.
            LoadCategories();
            ClearInputs();
            LoadProducts();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }

        private void ClearInputs()
        {
            _selectedProductId = 0;
            txtName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            txtStock.Clear();
            txtDescription.Clear();
            SetButtonState();
            txtName.Focus();
        }

        private void SetButtonState()
        {
            btnUpdate.Enabled = _selectedProductId > 0;
            btnDelete.Enabled = _selectedProductId > 0;
        }

        private bool TryReadInputs(out Product product)
        {
            product = null;

            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                Warn("Please enter the product name.", txtName);
                return false;
            }

            if (cboCategory.SelectedValue == null)
            {
                Warn("Please select a category.", cboCategory);
                return false;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price)
                || price < 0 || price > 99999999.99m)
            {
                Warn("Please enter a valid price (0 or more).", txtPrice);
                return false;
            }

            int stock;
            if (!int.TryParse(txtStock.Text.Trim(), NumberStyles.None, CultureInfo.CurrentCulture, out stock))
            {
                Warn("Please enter a valid stock quantity (a whole number, 0 or more).", txtStock);
                return false;
            }

            product = new Product
            {
                ProductName = name,
                CategoryId = Convert.ToInt32(cboCategory.SelectedValue),
                Price = Math.Round(price, 2),
                StockQuantity = stock,
                Description = txtDescription.Text.Trim()
            };
            return true;
        }

        private void Warn(string message, Control focusTarget)
        {
            MessageBox.Show(message, "AIUB Stationery Store", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusTarget.Focus();
        }

        private void ShowDbError(SqlException ex)
        {
            MessageBox.Show("Database error: " + ex.Message, "AIUB Stationery Store",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
