using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using AIUBStationeryStore.DataAccess;
using AIUBStationeryStore.Models;

namespace AIUBStationeryStore.Forms
{
    public partial class frmCategories : BaseForm
    {
        private int _selectedId = 0;

        public frmCategories()
        {
            InitializeComponent();
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        }

        /// <summary>
        /// Categories management is admin-only. Access is enforced by the base form
        /// via inheritance (RequiresAdmin) instead of hard-coded checks.
        /// </summary>
        protected override bool RequiresAdmin => true;

        private void frmCategories_Load(object sender, EventArgs e)
        {
            // BaseForm.OnLoad already ran the role check.
            // Only load data if the form is still open (i.e. access was granted).
            if (!IsDisposed)
                LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                dgvCategories.DataSource = CategoryRepository.GetAll();
                dgvCategories.Columns["CategoryId"].Visible = false;
                dgvCategories.Columns["CategoryName"].HeaderText = "Category";
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
            ClearInputs();
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            txtCategoryName.Clear();
            dgvCategories.ClearSelection();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            txtCategoryName.Focus();
        }

        private bool TryReadName(out string name)
        {
            name = txtCategoryName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Please enter a category name.", "Categories",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name;
            if (!TryReadName(out name)) return;

            try
            {
                CategoryRepository.Insert(new Category { CategoryName = name });
                LoadCategories();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("This category already exists.", "Categories",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;

            string name;
            if (!TryReadName(out name)) return;

            try
            {
                CategoryRepository.Update(new Category { CategoryId = _selectedId, CategoryName = name });
                LoadCategories();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Another category already has this name.", "Categories",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;

            DialogResult answer = MessageBox.Show(
                "Delete the category \"" + txtCategoryName.Text + "\"?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                CategoryRepository.Delete(_selectedId);
                LoadCategories();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This category cannot be deleted because products are using it.\n" +
                    "Move or delete those products first.",
                    "Categories", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["CategoryId"].Value);
            txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ShowDbError(SqlException ex)
        {
            MessageBox.Show("Database error: " + ex.Message, "Categories",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
