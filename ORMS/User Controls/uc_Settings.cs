using ORMS.UI.Sub_Category;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ORMS.UI.User_Controls
{
    public partial class uc_Settings : UserControl
    {
        private readonly sub_User _subUser;

        private UserControl _currentControl;

        public uc_Settings(sub_User subUser)
        {
            InitializeComponent();
            _subUser = subUser;
        }

        private void LoadControl(UserControl control)
        {
            if (_currentControl == control)
            {
                // Same tab clicked again — close it instead of reloading it
                settingspnlMain.Controls.Clear();
                _currentControl = null;
                return;
            }

            settingspnlMain.Controls.Clear();
            control.Dock = DockStyle.Fill;
            settingspnlMain.Controls.Add(control);
            _currentControl = control;
        }

        private void btnUsers_Click(object sender, EventArgs e) => LoadControl(_subUser);
    }
}
