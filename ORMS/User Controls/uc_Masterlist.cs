using ORMS.UI.Sub_Category;
using System;
using System.Windows.Forms;

namespace ORMS.UI.User_Controls
{
    public partial class uc_Masterlist : UserControl
    {
        private readonly sub_Customer _subCustomer;
        private readonly sub_OrderReceipt _subOrderReceipt;
        private readonly sub_Payment _subPayment;
        private readonly sub_Project _subProject;

        private UserControl _currentControl; // tracks whatever is currently shown in masterlistpnlMain

        public uc_Masterlist(sub_Customer subCustomer, sub_OrderReceipt subOrderReceipt, sub_Payment subPayment, sub_Project subProject)
        {
            InitializeComponent();
            _subCustomer = subCustomer;
            _subOrderReceipt = subOrderReceipt;
            _subPayment = subPayment;
            _subProject = subProject;
        }

        private void LoadControl(UserControl control)
        {
            if (_currentControl == control)
            {
                // Same tab clicked again — close it instead of reloading it
                masterlistpnlMain.Controls.Clear();
                _currentControl = null;
                return;
            }

            masterlistpnlMain.Controls.Clear();
            control.Dock = DockStyle.Fill;
            masterlistpnlMain.Controls.Add(control);
            _currentControl = control;
        }

        private void btnCustomer_Click(object sender, EventArgs e) => LoadControl(_subCustomer);
        private void btnProject_Click(object sender, EventArgs e) => LoadControl(_subProject);
        private void btnPayment_Click(object sender, EventArgs e) => LoadControl(_subPayment);
        private void btnOrderBooklet_Click(object sender, EventArgs e) => LoadControl(_subOrderReceipt);
    }
}