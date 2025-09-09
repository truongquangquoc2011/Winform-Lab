using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Lab04.QLSV;

namespace Lab04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += frmStudentManagement_Load;
        }

        private void frmStudentManagement_Load(object sender, EventArgs e)
        {
            try
            {
                StudentContextDB context = new StudentContextDB();
                List<Faculty> listFalcultys = context.Faculty.ToList();
                List<Student> listStudent = context.Student.ToList();
                FillFalcultyCombobox(listFalcultys);
                BindGrid(listStudent);
                UpdateGenderCount(listStudent);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load dữ liệu: {ex.Message}");
            }
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgv_dssv.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgv_dssv.Rows.Add();
                dgv_dssv.Rows[index].Cells[0].Value = item.StudentID;
                dgv_dssv.Rows[index].Cells[1].Value = item.FullName;
                dgv_dssv.Rows[index].Cells[2].Value = item.Faculty != null ? item.Faculty.FacultyName : "N/A";
                dgv_dssv.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        private void FillFalcultyCombobox(List<Faculty> listFalcultys)
        {
            this.cmb_Khoa.DataSource = listFalcultys;
            this.cmb_Khoa.DisplayMember = "FacultyName";
            this.cmb_Khoa.ValueMember = "FacultyID";
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                StudentContextDB db = new StudentContextDB();
                if (db.Student.Any(s => s.StudentID == txt_Mssv.Text))
                {
                    MessageBox.Show("Mã SV đã tồn tại. Vui lòng nhập mã khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txt_DiemTB.Text, out double diemTB))
                {
                    MessageBox.Show("Điểm trung bình không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmb_Khoa.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn khoa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var newStudent = new Student
                {
                    StudentID = txt_Mssv.Text,
                    FullName = txt_Hoten.Text,
                    Gender = rdo_Nam.Checked ? "Male" : "Female",
                    FacultyID = (int)cmb_Khoa.SelectedValue,
                    AverageScore = diemTB
                };

                db.Student.Add(newStudent);
                db.SaveChanges();

                var list = db.Student.ToList();
                BindGrid(list);
                UpdateGenderCount(list);

                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm dữ liệu: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                StudentContextDB db = new StudentContextDB();
                var student = db.Student.FirstOrDefault(s => s.StudentID == txt_Mssv.Text);
                if (student == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txt_DiemTB.Text, out double diemTB))
                {
                    MessageBox.Show("Điểm trung bình không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                student.FullName = txt_Hoten.Text;
                student.Gender = rdo_Nam.Checked ? "Male" : "Female";
                student.FacultyID = (int)cmb_Khoa.SelectedValue;
                student.AverageScore = diemTB;

                db.SaveChanges();

                var list = db.Student.ToList();
                BindGrid(list);
                UpdateGenderCount(list);

                MessageBox.Show("Sửa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa dữ liệu: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                StudentContextDB db = new StudentContextDB();
                var student = db.Student.FirstOrDefault(s => s.StudentID == txt_Mssv.Text);
                if (student == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    db.Student.Remove(student);
                    db.SaveChanges();

                    var list = db.Student.ToList();
                    BindGrid(list);
                    UpdateGenderCount(list);

                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa dữ liệu: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateGenderCount(List<Student> listStudent)
        {
            int countNam = listStudent.Count(s => s.Gender == "Male");
            int countNu = listStudent.Count(s => s.Gender == "Female");

            txt_TongNam.Text = $"Nam: {countNam}";
            txt_TongNu.Text = $"Nữ: {countNu}";
        }

        private void dgv_dssv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bỏ qua nếu click header hoặc ngoài dòng
            if (e.RowIndex < 0) return;

            // Lấy dòng hiện tại
            DataGridViewRow row = dgv_dssv.Rows[e.RowIndex];

            if (row.Cells[0].Value != null)
                txt_Mssv.Text = row.Cells[0].Value.ToString();

            if (row.Cells[1].Value != null)
                txt_Hoten.Text = row.Cells[1].Value.ToString();

            if (row.Cells[2].Value != null)
                cmb_Khoa.Text = row.Cells[2].Value.ToString();

            if (row.Cells[3].Value != null)
                txt_DiemTB.Text = row.Cells[3].Value.ToString();

            // Giới tính: dựa theo dữ liệu từ DB
            StudentContextDB db = new StudentContextDB();
            var student = db.Student.FirstOrDefault(s => s.StudentID == txt_Mssv.Text);
            if (student != null)
            {
                if (student.Gender == "Male")
                    rdo_Nam.Checked = true;
                else
                    rdo_Nu.Checked = true;
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            frmFalculty frmFalculty = new frmFalculty();
            frmFalculty.ShowDialog();
            Hide();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            frmSearch frmSearch = new frmSearch();
            frmSearch.ShowDialog();
            Hide();
        }
    }
}
