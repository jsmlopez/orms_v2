using System;
using System.Linq;
using System.Windows.Forms;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;

namespace ORMS.UI.Forms.Crud
{
    public partial class crud_Customer : Form
    {
        private readonly ICustomerService _customerService;
        private readonly IProjectService _projectService;
        private readonly int? _editingCustomerId;

        public crud_Customer(ICustomerService customerService, IProjectService projectService, int? customerId = null)
        {
            InitializeComponent();
            _customerService = customerService;
            _projectService = projectService;
            _editingCustomerId = customerId;

            this.Text = _editingCustomerId == null ? "Add Customer" : "Edit Customer";
        }

        private void crud_Customer_Load(object sender, EventArgs e)
        {
            LoadProjectDropdown();

            if (_editingCustomerId != null)
            {
                LoadExistingCustomer(_editingCustomerId.Value);
            }
        }

        private void LoadProjectDropdown()
        {
            var projects = _projectService.GetAll().ToList();

            cbProject.DataSource = null;
            cbProject.DataSource = projects;
            cbProject.DisplayMember = "ProjectName";
            cbProject.ValueMember = "ProjectId";
        }

        private void LoadExistingCustomer(int customerId)
        {
            var customer = _customerService.GetById(customerId);
            if (customer == null)
            {
                MessageBox.Show("Customer not found. It may have been deleted.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtLastname.Text = customer.CustomerLastname;
            txtFirstname.Text = customer.CustomerFirstname;
            txtMiddlename.Text = customer.CustomerMiddlename;
            txtSuffix.Text = customer.CustomerSuffix;
            txtCustomercode.Text = customer.CustomerCode;
            txtAddress.Text = customer.CustomerAddress;
            txtComcode.Text = customer.Comcode;
            cbProject.SelectedValue = customer.ProjectId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var customerDto = new CustomerDto
            {
                CustomerId = _editingCustomerId ?? 0,
                CustomerLastname = txtLastname.Text.Trim(),
                CustomerFirstname = txtFirstname.Text.Trim(),
                CustomerMiddlename = txtMiddlename.Text.Trim(),
                CustomerSuffix = txtSuffix.Text.Trim(),
                CustomerCode = txtCustomercode.Text.Trim(),
                ProjectId = (int)cbProject.SelectedValue,
                CustomerAddress = txtAddress.Text.Trim(),
                Comcode = txtComcode.Text.Trim()
            };

            try
            {
                if (_editingCustomerId == null)
                    _customerService.Add(customerDto);
                else
                    _customerService.Update(customerDto);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save customer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}