using System;
using System.Linq;
using System.Windows.Forms;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;



namespace ORMS.UI.Forms.Crud
{
    public partial class crud_User : Form

    {
        private readonly IUserService _userService;
        private readonly long? _editingUserId;
        public crud_User(IUserService userService, long? userId = null)
        {
            InitializeComponent();
            _userService = userService;
            _editingUserId = userId;
        }

        private void crud_User_Load(object sender, EventArgs e)
        {
            if (_editingUserId != null)
            {
                LoadExistingUser(_editingUserId.Value);
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private void LoadExistingUser(long userId)
        {
            var user = _userService.GetAll().FirstOrDefault(u => u.UserID == userId);
            if (user is null)
            {
                MessageBox.Show("User not found.", "Not found", MessageBoxButtons.OK);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtUsername.Text = user.UserName;
            txtFullname.Text = user.UserFullname;
            txtTellercode.Text = user.UserTellerCode;
            chkIsActive.Checked = user.IsActive;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirmpassword.Text)
            {
                MessageBox.Show("Password do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userDto = new UserDto
            {
                UserID = _editingUserId ?? 0,
                UserName = txtUsername.Text.Trim(),
                UserFullname = txtFullname.Text.Trim(),
                UserTellerCode = txtTellercode.Text.Trim(),
                IsActive = chkIsActive.Checked,
                Password = txtPassword.Text
            };

            try
            {
                if (_editingUserId is null)
                    _userService.Add(userDto);
                else
                    _userService.Update(userDto);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save user: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    } 
}
