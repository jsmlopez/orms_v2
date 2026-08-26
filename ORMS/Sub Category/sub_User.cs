using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.UI.Forms.Crud;

namespace ORMS.UI.Sub_Category
{
    public partial class sub_User : UserControl
    {
        private readonly IUserService _userService;

        public sub_User(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private void sub_User_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            BindUserGrid(_userService.GetAll());
        }

        private void BindUserGrid(IEnumerable<UserDto> users)
        {
            dgvUser.DataSource = users.ToList();

            dgvUser.Columns["UserID"].Visible = false;
            dgvUser.Columns["Password"].Visible = false;

            dgvUser.Columns["UserName"].HeaderText = "Username";
            dgvUser.Columns["UserFullname"].HeaderText = "Full Name";
            dgvUser.Columns["UserTellerCode"].HeaderText = "Teller Code";
            dgvUser.Columns["IsActive"].HeaderText = "Active";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new crud_User(_userService);
            form.chkIsActive.Checked = true;
            form.chkIsActive.Visible = false;
            form.lblUpdatepassword.Visible = false;

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUser.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long userId = (long)dgvUser.CurrentRow.Cells["UserID"].Value;

            using var form = new crud_User(_userService, userId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUser.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long userId = (long)dgvUser.CurrentRow.Cells["UserID"].Value;
            string userName = dgvUser.CurrentRow.Cells["UserName"].Value.ToString();

            var confirm = MessageBox.Show($"Delete user '{userName}'? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _userService.Delete(userId);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete user: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim();

            var users = string.IsNullOrEmpty(filter)
                ? _userService.GetAll()
                : _userService.GetAll().Where(u =>
                    u.UserName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    u.UserFullname.Contains(filter, StringComparison.OrdinalIgnoreCase));

            BindUserGrid(users);
        }
    }
}