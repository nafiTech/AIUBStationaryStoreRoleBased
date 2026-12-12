using System;
using System.Windows.Forms;
using AIUBStationeryStore.Services;

namespace AIUBStationeryStore.Forms
{
    /// <summary>
    /// Base form that provides role-based access control via inheritance.
    /// Derived forms override <see cref="RequiresAdmin"/> and/or
    /// <see cref="ApplyRoleBasedAccess"/> instead of hard-coding role checks.
    /// </summary>
    public class BaseForm : Form
    {
        /// <summary>
        /// When true, only users with the Admin role may open this form.
        /// Override in derived forms that are admin-only.
        /// </summary>
        protected virtual bool RequiresAdmin => false;

        protected override void OnLoad(EventArgs e)
        {
            // Access checks run BEFORE the Load event and derived initialization.
            if (Session.CurrentUser == null)
            {
                MessageBox.Show(
                    "You must be logged in to access this form.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                BeginInvoke(new Action(Close));
                return;
            }

            if (RequiresAdmin && !Session.IsAdmin)
            {
                MessageBox.Show(
                    "You do not have permission to access this form.\nAdmin role is required.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                BeginInvoke(new Action(Close));
                return;
            }

            // Apply role-based UI before raising the Load event.
            ApplyRoleBasedAccess();

            // Now raise Load so derived forms can load data safely.
            base.OnLoad(e);
        }

        /// <summary>
        /// Override in derived forms to show/hide or enable/disable controls
        /// based on the current user's role. Called after the access check passes.
        /// </summary>
        protected virtual void ApplyRoleBasedAccess()
        {
            // Default: no extra UI changes. Derived forms implement their own logic.
        }

        /// <summary>
        /// Convenience property so derived forms do not need to reference Session directly
        /// for the common admin check.
        /// </summary>
        protected bool IsAdmin => Session.IsAdmin;
    }
}
