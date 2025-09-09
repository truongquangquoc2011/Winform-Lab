using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using lab06_DAL;

namespace lab06
{
    public partial class frmTruyVet : Form
    {
        QLCV context = new QLCV();
        List<BenhNhan> allBN;
        List<TinhTrang> allTT;

        public frmTruyVet()
        {
            InitializeComponent();
        }

        private void frmTruyVet_Load(object sender, EventArgs e)
        {
            try
            {
                allBN = context.BenhNhan.ToList();
                allTT = context.TinhTrang.ToList();

                // Hiển thị combobox: "MaBN: TenBN"
                var ds = allBN.Select(p => new
                {
                    MaBN = p.MaBN,
                    Display = p.MaBN + ": " + p.TenBN
                }).ToList();

                cmbBenhNhan.DataSource = ds;
                cmbBenhNhan.DisplayMember = "Display";
                cmbBenhNhan.ValueMember = "MaBN";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbBenhNhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBenhNhan.SelectedValue == null) return;
            string maBN = cmbBenhNhan.SelectedValue.ToString();
            if (string.IsNullOrEmpty(maBN)) return;

            // Truy vết
            List<BenhNhan> result = new List<BenhNhan>();
            Dictionary<string, string> cache = new Dictionary<string, string>();

            // Tìm tất cả bệnh nhân bị lây từ nguồn này (và lan ra tiếp)
            FindTruyVet(maBN, result, cache);

            // Hiển thị lên DataGridView
            dgvTruyVet.Rows.Clear();
            foreach (var bn in result)
            {
                int index = dgvTruyVet.Rows.Add();
                dgvTruyVet.Rows[index].Cells[0].Value = bn.MaBN;
                dgvTruyVet.Rows[index].Cells[1].Value = bn.TenBN;
                dgvTruyVet.Rows[index].Cells[2].Value = bn.TinhTrang?.TenTT;
                dgvTruyVet.Rows[index].Cells[3].Value = cache[bn.MaBN]; // hiển thị F
            }
        }

        // Hàm đệ quy tìm tất cả F
        private void FindTruyVet(string sourceBN, List<BenhNhan> result, Dictionary<string, string> cache, string parentF = "F0")
        {
            // lấy danh sách bệnh nhân có BNTXG = sourceBN
            var children = allBN.Where(p => p.BNTXG == sourceBN).ToList();

            int parentLevel = int.Parse(parentF.Substring(1));

            foreach (var child in children)
            {
                string flevel = "F" + (parentLevel + 1);
                cache[child.MaBN] = flevel;
                result.Add(child);

                // tiếp tục truy xuống
                FindTruyVet(child.MaBN, result, cache, flevel);
            }
        }
    }
}
