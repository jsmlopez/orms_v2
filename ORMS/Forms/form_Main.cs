using ORMS.UI.User_Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ORMS.UI
{
    public partial class form_Main : Form
    {
        private readonly uc_Masterlist _ucMasterlist;
        private readonly uc_Transaction _ucTransaction;
        private readonly uc_Reports _ucReports;
        private readonly uc_Settings _ucSettings;

        //monitor kung may nakabukas na User Control sa pnlMain
        private UserControl _currentControl;

        public form_Main(
            uc_Masterlist ucMasterlist,
            uc_Transaction ucTransaction,
            uc_Reports ucReports,
            uc_Settings ucSettings)
        {
            InitializeComponent();
            _ucMasterlist = ucMasterlist;
            _ucTransaction = ucTransaction;
            _ucReports = ucReports;
            _ucSettings = ucSettings;
        }

        private void LoadControl(UserControl control)
        {
            if (_currentControl == control)
            {
                pnlMain.Controls.Clear();
                _currentControl = null;
                return;
            }

            pnlMain.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(control);
            _currentControl = control;
        }
  
        private void btnMasterlist_Click(object sender, EventArgs e) => LoadControl(_ucMasterlist);
        private void btnTransaction_Click(object sender, EventArgs e) => LoadControl(_ucTransaction);
        private void btnReports_Click(object sender, EventArgs e) => LoadControl(_ucReports);
        private void btnSettings_Click(object sender, EventArgs e) => LoadControl(_ucSettings);
    }
}
