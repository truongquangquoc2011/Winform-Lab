using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbo_Chuyennganh.Items.Add("CNTT");
            cbo_Chuyennganh.Items.Add("QTKD");
            cbo_Chuyennganh.Items.Add("NNA");
            cbo_Chuyennganh.SelectedIndex = 1;

        }

        private void GenerateAndBindData()
        {
            Random random = new Random();
            for (int i = 1; i <= 10; i++)
            {
                int id = i;
                string name = "Student " + i;
                string gender = random.Next(0, 2) == 0 ? "Male" : "Female";
                int dtb = random.Next(3, 10);
                string faculty = random.Next(0, 2) == 0 ? "CNTT" : "QTKD";
                dgv_dssv.Rows.Add(id, name, gender, dtb, faculty);
            }
        }

        public void SetGridViewStyle(DataGridView dgview)
        {
            // Loại bỏ viền của DataGridView để tạo cảm giác nhẹ nhàng hơn
            dgview.BorderStyle = BorderStyle.None;

            // Đặt màu nền khi chọn dòng là màu DarkTurquoise để nổi bật lựa chọn
            dgview.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;

            // Sử dụng viền đơn giữa các ô, tạo cảm giác thanh thoát và đơn giản
            dgview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Đặt màu nền chính của DataGridView là màu trắng, tạo độ tương phản cao với các hàng dữ liệu
            dgview.BackgroundColor = Color.White;

            // Đặt chế độ chọn toàn bộ hàng khi người dùng nhấp vào một ô, cải thiện trải nghiệm sử dụng
            dgview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private int GetSelectedRow(string massv)
        {
            for (int i = 0; i < dgv_dssv.Rows.Count; i++)
            {
                if (dgv_dssv.Rows[i].Cells[0].Value.ToString() == massv)
                {
                    return i;
                }
            }
            return -1;
        }


        private void InsertUpdate(int selectedRow)
        {
            dgv_dssv.Rows[selectedRow].Cells[0].Value = txt_msv.Text;
            dgv_dssv.Rows[selectedRow].Cells[1].Value = txt_hoten.Text;
            dgv_dssv.Rows[selectedRow].Cells[2].Value = rdo_Nu.Checked ? "Female" : "Male";
            dgv_dssv.Rows[selectedRow].Cells[3].Value =
            float.Parse(txt_dtb.Text).ToString();
            dgv_dssv.Rows[selectedRow].Cells[4].Value = cbo_Chuyennganh.Text;
        }

        private int Tim_maso(String MaSo)
        {
            for (int i = 0; i < dgv_dssv.Rows.Count; i++)
            {
                if (dgv_dssv.Rows[i].Cells[0].Value != null &&
                    dgv_dssv.Rows[i].Cells[0].Value.ToString() == MaSo)
                {
                    return i;
                }
            }
            return -1;
        }
        private void btn_them_Click(object sender, EventArgs e)
        {
            String MaSV = txt_msv.Text;
            String Hoten = txt_hoten.Text;
            String Giotinh = rdo_Nam.Checked ? "Nam" : "Nữ";
            String Cnganh = cbo_Chuyennganh.Text;
            // Kiểm tra nhập liệu bắt buộc
            if (string.IsNullOrEmpty(MaSV) || string.IsNullOrEmpty(Hoten) || string.IsNullOrEmpty(txt_dtb.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double dtb;
            if (double.TryParse(txt_dtb.Text, out dtb) == false)
            {
                MessageBox.Show("Điểm trung bình không đúng định dạng", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm trung bình phải nằm từ 0 - 10", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int i = Tim_maso(MaSV);
            if (i == -1) // chưa có → thêm mới
            {
                i = dgv_dssv.Rows.Add();
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else // đã có → cập nhật
            {
                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            dgv_dssv.Rows[i].Cells[0].Value = MaSV;
            dgv_dssv.Rows[i].Cells[1].Value = Hoten;
            dgv_dssv.Rows[i].Cells[2].Value = Giotinh;
            dgv_dssv.Rows[i].Cells[3].Value = dtb;
            dgv_dssv.Rows[i].Cells[4].Value = Cnganh;
            UpdateStudentCount();
        }

        private void dgv_dssv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i < dgv_dssv.Rows.Count)
            {
                txt_msv.Text = dgv_dssv.Rows[i].Cells[0].Value.ToString();
                txt_hoten.Text = dgv_dssv.Rows[i].Cells[1].Value.ToString();
                if (dgv_dssv.Rows[i].Cells[2].Value.ToString() == "Nam")
                {
                    rdo_Nam.Checked = true;
                }
                else
                {
                    rdo_Nu.Checked = true;
                }
                txt_dtb.Text = dgv_dssv.Rows[i].Cells[3].Value.ToString();
                cbo_Chuyennganh.Text = dgv_dssv.Rows[i].Cells[4].Value.ToString();

            }
        }

        private void Form1_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Bạn có muốn thoát chương trình hay không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
        }

        private void txt_msv_Click(object sender, EventArgs e)
        {
            try
            {
                err.Clear();
                bool check = true;
                if (string.IsNullOrEmpty(txt_msv.Text))
                {
                    err.SetError(txt_msv, "Vui long nhap lai day du thong tin");
                    check = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            var message = MessageBox.Show("ban co muon thoat hay khong", "Thong Bao", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (message == DialogResult.Yes)
            {
                this.Close();
            }
        }

        
       
        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string mssv = txt_msv.Text;
            DataGridViewRow rowToDelete = null;

            foreach (DataGridViewRow row in dgv_dssv.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == mssv)
                {
                    rowToDelete = row;
                    break;
                }
            }

            if (rowToDelete == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                dgv_dssv.Rows.Remove(rowToDelete);
                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            UpdateStudentCount();
        }
        private void UpdateStudentCount()
        {
            int countNam = 0;
            int countNu = 0;

            foreach (DataGridViewRow row in dgv_dssv.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    string gioiTinh = row.Cells[2].Value.ToString();
                    if (gioiTinh == "Nam")
                        countNam++;
                    else if (gioiTinh == "Nữ")
                        countNu++;
                }
            }

            txt_TongsvNam.Text = countNam.ToString();
            txt_Nu.Text = countNu.ToString();
        }

    }
}

