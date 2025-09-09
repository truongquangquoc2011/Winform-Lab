using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_03
{
    public delegate void AddStudenDelegate(string  studenID, string fullName, string ave, string faculty);
    public partial class FromAddStudent : Form
    {
        public AddStudenDelegate OnAdd;
        public FromAddStudent()
        {
            InitializeComponent();
        }

        private void btbAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string studentID = txtMssv.Text.Trim();
                string fullName = txtTensv.Text.Trim();
                string aveText = txtdtb.Text.Trim();
                string faculty = cmbFacylty.SelectedItem?.ToString() ?? "";

                //  Kiểm tra trống
                if (string.IsNullOrEmpty(studentID) || string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(aveText))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  Kiểm tra điểm hợp lệ
                double ave;
                if (!double.TryParse(aveText, out ave))
                {
                    MessageBox.Show("Điểm trung bình không đúng định dạng!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (ave < 0 || ave > 10)
                {
                    MessageBox.Show("Điểm trung bình phải nằm trong khoảng 0 - 10!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  Kiểm tra khoa
                if (string.IsNullOrEmpty(faculty))
                {
                    MessageBox.Show("Vui lòng chọn khoa!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //  Nếu hợp lệ thì gọi delegate
                OnAdd?.Invoke(studentID, fullName, ave.ToString(), faculty);

                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Themmoi_Click(object sender, EventArgs e)
        {
            string MaSV = txtMssv.Text.Trim();
            string Hoten = txtTensv.Text.Trim();
            string Cnganh = cmbFacylty.Text;

            if (string.IsNullOrEmpty(MaSV) || string.IsNullOrEmpty(Hoten) || string.IsNullOrEmpty(txtdtb.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double dtb;
            if (!double.TryParse(txtdtb.Text, out dtb))
            {
                MessageBox.Show("Điểm trung bình không đúng định dạng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm trung bình phải nằm từ 0 - 10", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(Cnganh))
            {
                MessageBox.Show("Vui lòng chọn khoa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Gọi delegate để gửi dữ liệu ra ngoài
            OnAdd?.Invoke(MaSV, Hoten, dtb.ToString(), Cnganh);

            MessageBox.Show("Thêm mới sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }



        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            var message = MessageBox.Show("ban co muon thoat hay khong", "Thong Bao", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (message == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void txtMssv_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
