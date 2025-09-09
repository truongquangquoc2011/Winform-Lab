using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using lab06_DAL;

namespace lab06
{
    public partial class Form1 : Form
    {
        QLCV context = new QLCV();   // tạo context dùng chung

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                List<TinhTrang> listTinhtrang = context.TinhTrang.ToList();
                List<BenhNhan> listBenhnhan = context.BenhNhan.ToList();

                FillTinhTrangCombobox(listTinhtrang);
                FillLaynhiemCombobox(listBenhnhan);
                BindGrid(listBenhnhan);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BindGrid(List<BenhNhan> listBenhnhan)
        {
            dgvQuanlyBN.Rows.Clear();
            Dictionary<string, string> cache = new Dictionary<string, string>();

            foreach (var item in listBenhnhan)
            {
                int index = dgvQuanlyBN.Rows.Add();
                dgvQuanlyBN.Rows[index].Cells[0].Value = item.MaBN;
                dgvQuanlyBN.Rows[index].Cells[1].Value = item.TenBN;
                dgvQuanlyBN.Rows[index].Cells[2].Value = item.TinhTrang?.TenTT;
                dgvQuanlyBN.Rows[index].Cells[3].Value = GetFLevel(item, listBenhnhan, cache);
            }
        }


        private void FillTinhTrangCombobox(List<TinhTrang> listTinhtrang)
        {
            cmbTInhtrang.DataSource = listTinhtrang;
            cmbTInhtrang.DisplayMember = "TenTT";
            cmbTInhtrang.ValueMember = "MaTT";
        }

        private void FillLaynhiemCombobox(List<BenhNhan> listBenhnhan)
        {
            // Tạo bản sao danh sách bệnh nhân
            List<BenhNhan> data = new List<BenhNhan>();

            // Thêm một bệnh nhân "ảo" để làm dòng trống
            data.Add(new BenhNhan
            {
                MaBN = null,     // không có mã
                TenBN = ""       // hiển thị trống
            });

            // Thêm toàn bộ bệnh nhân thật
            data.AddRange(listBenhnhan);

            // Gán vào combobox
            cmbLaynhiem.DataSource = data;
            cmbLaynhiem.DisplayMember = "TenBN";  // hiển thị tên bệnh nhân
            cmbLaynhiem.ValueMember = "MaBN";     // giá trị là mã bệnh nhân
        }


        // ================== CHỨC NĂNG ==================

        // Cập nhật hoặc thêm mới bệnh nhân
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string maBN = txtMaBN.Text.Trim();
                if (string.IsNullOrEmpty(maBN))
                {
                    MessageBox.Show("Mã bệnh nhân không được để trống!");
                    return;
                }

                // Kiểm tra bệnh nhân không thể lây từ chính mình
                if (cmbLaynhiem.SelectedValue != null && cmbLaynhiem.SelectedValue.ToString() == maBN)
                {
                    MessageBox.Show("Bệnh nhân không thể lây nhiễm từ chính mình!");
                    return;
                }

                // kiểm tra bệnh nhân đã tồn tại chưa
                BenhNhan bn = context.BenhNhan.FirstOrDefault(p => p.MaBN == maBN);
                if (bn == null) // thêm mới
                {
                    bn = new BenhNhan();
                    bn.MaBN = maBN;
                    context.BenhNhan.Add(bn);
                }

                // cập nhật thông tin
                bn.TenBN = txtTenBN.Text.Trim();
                bn.GhiChu = txtGhichu.Text.Trim();
                bn.MaTT = (int)cmbTInhtrang.SelectedValue;
                bn.BNTXG = cmbLaynhiem.SelectedValue?.ToString();

                context.SaveChanges();

                // load lại dữ liệu
                var listBN = context.BenhNhan.ToList();
                BindGrid(listBN);
                FillLaynhiemCombobox(listBN); //  load lại combobox "Lây nhiễm từ"

                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        // Thoát
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Khi click vào DataGridView thì load dữ liệu lên textbox/combobox
        private void dgvQuanlyBN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // đảm bảo không click vào header
            {
                string maBN = dgvQuanlyBN.Rows[e.RowIndex].Cells[0].Value?.ToString();
                if (string.IsNullOrEmpty(maBN)) return;

                BenhNhan bn = context.BenhNhan.FirstOrDefault(p => p.MaBN == maBN);
                if (bn != null)
                {
                    txtMaBN.Text = bn.MaBN;
                    txtTenBN.Text = bn.TenBN;
                    txtGhichu.Text = bn.GhiChu;
                    cmbTInhtrang.SelectedValue = bn.MaTT;

                    if (!string.IsNullOrEmpty(bn.BNTXG))
                        cmbLaynhiem.SelectedValue = bn.BNTXG;
                    else
                        cmbLaynhiem.SelectedIndex = 0; // chọn dòng trống
                }
            }
        }

        // Hàm tính F cho 1 bệnh nhân
        private string GetFLevel(BenhNhan bn, List<BenhNhan> allPatients, Dictionary<string, string> cache)
        {
            if (bn == null) return "";
            if (string.IsNullOrEmpty(bn.BNTXG))
                return "F0";  // không có nguồn lây => F0

            if (cache.ContainsKey(bn.MaBN)) return cache[bn.MaBN];

            BenhNhan source = allPatients.FirstOrDefault(p => p.MaBN == bn.BNTXG);
            if (source == null)
            {
                // nếu nguồn không tồn tại trong danh sách -> coi như F0
                cache[bn.MaBN] = "F0";
                return "F0";
            }

            string parentF = GetFLevel(source, allPatients, cache); // tính F của nguồn
            if (string.IsNullOrEmpty(parentF))
            {
                cache[bn.MaBN] = "F0";
                return "F0";
            }

            // Tăng cấp
            int level = int.Parse(parentF.Substring(1)) + 1;
            string result = "F" + level;
            cache[bn.MaBN] = result;
            return result;
        }

        private void thốngKêSáchTheoNămToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTruyVet frmTruyVet = new frmTruyVet();
            frmTruyVet.ShowDialog();
            Hide();
        }
    }
}
