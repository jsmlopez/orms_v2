using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.UI.Forms.Crud;
using System;
using System.Windows.Forms;

namespace ORMS.UI.Sub_Category
{
    public partial class sub_OrderReceipt : UserControl
    {
        private readonly IOrderReceiptService _orderReceiptService;
        private int? _selectedOrId = null;

        public sub_OrderReceipt(IOrderReceiptService orderReceiptService)
        {
            InitializeComponent();
            _orderReceiptService = orderReceiptService;
        }

        private void sub_OrderReceipt_Load(object sender, EventArgs e)
        {
            LoadOrderReceipts();
        }

        private void LoadOrderReceipts()
        {
            dgvOrderReceipt.DataSource = _orderReceiptService.GetAll();

            dgvOrderReceipt.Columns["OrId"].Visible = false;

            dgvOrderReceipt.Columns["OrBatchNumber"].HeaderText = "Batch Number";
            dgvOrderReceipt.Columns["OrRangeFrom"].HeaderText = "Range From";
            dgvOrderReceipt.Columns["OrRangeTo"].HeaderText = "Range To";
            dgvOrderReceipt.Columns["OrPrefix"].HeaderText = "Prefix";
            dgvOrderReceipt.Columns["OrPostfix"].HeaderText = "Postfix";
        }

        private void dgvOrderReceipt_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ignore double-click on the header row

            int orId = (int)dgvOrderReceipt.Rows[e.RowIndex].Cells["OrId"].Value;
            _selectedOrId = orId;

            LoadOrderReceiptDetails(orId);
        }

        private void LoadOrderReceiptDetails(int orId)
        {
            dgvOrderReceiptDetails.DataSource = _orderReceiptService.GetDetailsByOrId(orId);

            dgvOrderReceiptDetails.Columns["OrDetId"].Visible = false;
            dgvOrderReceiptDetails.Columns["OrId"].Visible = false;

            dgvOrderReceiptDetails.Columns["OrDetNumber"].HeaderText = "OR Number";
            dgvOrderReceiptDetails.Columns["Status"].Visible = false;         // hide the raw enum column
            dgvOrderReceiptDetails.Columns["StatusText"].HeaderText = "Status"; // show the friendly text instead

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new crud_Booklet(_orderReceiptService);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadOrderReceipts();
            }
        }
    }
    }
