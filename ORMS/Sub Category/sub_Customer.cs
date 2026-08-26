using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.UI.Forms.Crud;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;


namespace ORMS.UI.Sub_Category
{
    public partial class sub_Customer : UserControl
    {
        private readonly ICustomerService _customerService;
        private readonly IProjectService _projectService;

        public sub_Customer(ICustomerService customerService, IProjectService projectService)
        {
            InitializeComponent();
            _customerService = customerService;
            _projectService = projectService;
        }

        private void sub_Customer_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        //to share column formatting logic, hindi lang sa pag load ng form (fixed: pag nag txtSearch.txt = "" is magdidisplay yung mga unecessary column; id)
        private void LoadCustomers() => BindCustomerGrid(_customerService.GetAll());

        private void BindCustomerGrid(IEnumerable<CustomerDto> customers)
        {
            dgvCustomer.DataSource = customers.ToList();

            dgvCustomer.Columns["CustomerId"].Visible = false;
            dgvCustomer.Columns["ProjectId"].Visible = false;
            dgvCustomer.Columns["CustomerLastname"].Visible = false;
            dgvCustomer.Columns["CustomerFirstname"].Visible = false;
            dgvCustomer.Columns["CustomerMiddlename"].Visible = false;
            dgvCustomer.Columns["CustomerSuffix"].Visible = false;

            dgvCustomer.Columns["FullName"].HeaderText = "Full Name";
            dgvCustomer.Columns["CustomerCode"].HeaderText = "Customer Code";
            dgvCustomer.Columns["ProjectName"].HeaderText = "Project Name";
            dgvCustomer.Columns["CustomerAddress"].HeaderText = "Address";
            dgvCustomer.Columns["Comcode"].HeaderText = "COM Code";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new crud_Customer(_customerService, _projectService);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomers();
                }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCustomer.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = (int)dgvCustomer.CurrentRow.Cells["CustomerId"].Value;

            using var form = new crud_Customer(_customerService, _projectService, customerId);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomers();
                }
            }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomer.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = (int)dgvCustomer.CurrentRow.Cells["CustomerId"].Value;
            string customerName = dgvCustomer.CurrentRow.Cells["FullName"].Value.ToString();

            var confirm = MessageBox.Show($"Delete customer '{customerName}'? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _customerService.Delete(customerId);
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete customer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim();

            var customers = string.IsNullOrEmpty(filter)
                ? _customerService.GetAll()
                : _customerService.GetAll().Where(c =>
                    c.FullName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    c.CustomerCode.Contains(filter, StringComparison.OrdinalIgnoreCase));

            BindCustomerGrid(customers);
        }
    }
}
