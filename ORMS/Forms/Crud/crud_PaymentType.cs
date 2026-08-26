using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Application.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ORMS.UI.Forms.Crud
{
    public partial class crud_PaymentType : Form
    {
        private readonly IPaymentTypeService _paymentTypeService;
        private readonly int? _editingPaymentId;

        public crud_PaymentType(IPaymentTypeService paymentTypeService, int? paymentId = null)
        {
            InitializeComponent();
            _paymentTypeService = paymentTypeService;
            _editingPaymentId = paymentId;

            this.Text = _editingPaymentId is null ? "Add Payment Type" : "Edit Payment Type";
        }

        private void crud_PaymentType_Load(object sender, EventArgs e)
        {
            if (_editingPaymentId != null)
            {
                LoadExistingPayment(_editingPaymentId.Value);
            }
        }

        private void LoadExistingPayment(int paymentId)
        {
            var payment = _paymentTypeService.GetById(paymentId);
            if (payment is null)
            {
                MessageBox.Show("Payment not found. It may have been deleted.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtPaymentType.Text = payment.PaymentName;
            txtPaymentCode.Text = payment.PaymentCode;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var paymentDto = new PaymentTypeDto
            {
                PaymentId = _editingPaymentId ?? 0,
                PaymentName = txtPaymentType.Text.Trim(),
                PaymentCode = txtPaymentCode.Text.Trim()
            };

            try
            {
                if (_editingPaymentId is null)
                    _paymentTypeService.Add(paymentDto);
                else _paymentTypeService.Update(paymentDto);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
