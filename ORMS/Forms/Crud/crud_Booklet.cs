using System;
using System.Windows.Forms;
using ORMS.Application.Interfaces;
using ORMS.UI.Helpers;

namespace ORMS.UI.Forms.Crud
{
    public partial class crud_Booklet : Form
    {
        private readonly IOrderReceiptService _orderReceiptService;

        public crud_Booklet(IOrderReceiptService orderReceiptService)
        {
            InitializeComponent();
            _orderReceiptService = orderReceiptService;

            txtRangeTo.KeyPress += Helper.NumericOnly;
            txtRangeFrom.KeyPress += Helper.NumericOnly;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(txtRangeFrom.Text.Trim(), out long rangeFrom) ||
                !long.TryParse(txtRangeTo.Text.Trim(), out long rangeTo))
            {
                MessageBox.Show("Range From and Range To must be valid numbers.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _orderReceiptService.GenerateBooklet(
                    txtBatchNumber.Text.Trim(),
                    rangeFrom,
                    rangeTo,
                    txtPrefix.Text.Trim(),
                    txtPostfix.Text.Trim());

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not generate booklet: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}