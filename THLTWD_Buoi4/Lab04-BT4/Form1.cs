using System;
using System.Linq;
using System.Windows.Forms;
using Lab04_BT4.Models;

namespace Lab04_BT4
{
    public partial class Form1 : Form
    {
        private readonly ProductContextDB db = new ProductContextDB();

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;

            chkAllMonth.CheckedChanged += ChkAllMonth_CheckedChanged;
            dtpFrom.ValueChanged += DateFilter_ValueChanged;
            dtpTo.ValueChanged += DateFilter_ValueChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // mặc định load theo ngày hôm nay
            DateTime today = DateTime.Today;
            dtpFrom.Value = today;
            dtpTo.Value = today;

            LoadData();
        }

        private void ChkAllMonth_CheckedChanged(object sender, EventArgs e)
        {
            DateTime now = DateTime.Today;

            if (chkAllMonth.Checked)
            {
                // lấy ngày đầu tháng và cuối tháng hiện tại
                dtpFrom.Value = new DateTime(now.Year, now.Month, 1);
                dtpTo.Value = dtpFrom.Value.AddMonths(1).AddDays(-1);
            }
            else
            {
                // nếu bỏ chọn thì về lại ngày hôm nay
                dtpFrom.Value = now;
                dtpTo.Value = now;
            }

            LoadData();
        }

        private void DateFilter_ValueChanged(object sender, EventArgs e)
        {
            // chỉ load lại nếu đang không chọn "xem tất cả trong tháng"
            if (!chkAllMonth.Checked)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            try
            {
                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date;

                var invoices = db.Invoice
                                 .Where(inv => inv.DeliveryDate >= from && inv.DeliveryDate <= to)
                                 .Select(inv => new
                                 {
                                     inv.InvoiceNo,
                                     inv.OrderDate,
                                     inv.DeliveryDate,
                                     Total = inv.Order.Sum(o => o.Price * o.Quantity)
                                 })
                                 .ToList();

                dgvInvoice.Rows.Clear();
                int stt = 1;
                decimal tongCong = 0;

                foreach (var inv in invoices)
                {
                    int row = dgvInvoice.Rows.Add();
                    dgvInvoice.Rows[row].Cells[0].Value = stt++;
                    dgvInvoice.Rows[row].Cells[1].Value = inv.InvoiceNo;
                    dgvInvoice.Rows[row].Cells[2].Value = inv.OrderDate.ToShortDateString();
                    dgvInvoice.Rows[row].Cells[3].Value = inv.DeliveryDate.ToShortDateString();
                    dgvInvoice.Rows[row].Cells[4].Value = inv.Total.ToString("N0");

                    tongCong += inv.Total;
                }

                txtTotal.Text = tongCong.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load dữ liệu: {ex.Message}",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
