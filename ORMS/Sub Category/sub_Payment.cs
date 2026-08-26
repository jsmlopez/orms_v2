using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Application.Services;
using ORMS.UI.Forms.Crud;
using System;
using System.Windows.Forms;
namespace ORMS.UI.Sub_Category
{
    public partial class sub_Payment : UserControl
    {
        private readonly IPaymentTypeService _paymentTypeService;
        private int? _selectedPaymentId = null;

        public sub_Payment(IPaymentTypeService paymentTypeService)
        {
            InitializeComponent();
            _paymentTypeService = paymentTypeService;
        }

        private void sub_Payment_Load(object sender, EventArgs e)
        {
            LoadPayments();
        }

        private void LoadPayments()
        {
            BindPaymentGrid(_paymentTypeService.GetAll());
        }

        private void BindPaymentGrid(IEnumerable<PaymentTypeDto> paymentTypes)
        {
            dgvPayment.DataSource = _paymentTypeService.GetAll();

            dgvPayment.Columns["PaymentId"].Visible = false;

            dgvPayment.Columns["PaymentName"].HeaderText = "Payment Name";
            dgvPayment.Columns["PaymentCode"].HeaderText = "Payment Code";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new crud_PaymentType(_paymentTypeService);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPayments();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPayment.CurrentRow is null)
            {
                MessageBox.Show("Please select a payment type to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int paymentId = (int)dgvPayment.CurrentRow.Cells["PaymentId"].Value;

            using var form = new crud_PaymentType(_paymentTypeService, paymentId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPayments();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPayment.CurrentRow is null)
            {
                MessageBox.Show("Please select a payment type to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int paymentId = (int)dgvPayment.CurrentRow.Cells["PaymentId"].Value;
            string paymentName = dgvPayment.CurrentRow.Cells["PaymentName"].Value.ToString();

            var confirm = MessageBox.Show($"Delete payment type '{paymentName}'? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _paymentTypeService.Delete(paymentId);
                LoadPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete payment type: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim();

            var projects = string.IsNullOrEmpty(filter)
                ? _paymentTypeService.GetAll()
                : _paymentTypeService.GetAll().Where(p =>
                    p.PaymentName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    p.PaymentCode.Contains(filter, StringComparison.OrdinalIgnoreCase));

            BindPaymentGrid(projects);
        }
    }
}