using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Lab04.QLSV;  

namespace Lab04
{
    public partial class frmFalculty : Form
    {
        StudentContextDB db = new StudentContextDB();

        public frmFalculty()
        {
            InitializeComponent();
            this.Load += FrmFalculty_Load;
            dgvFaculty.CellClick += dgvFaculty_CellClick;

            btnAddEdit.Click += btnAddEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnClose.Click += (s, e) => this.Close();
        }

        private void FrmFalculty_Load(object sender, EventArgs e)
        {
            LoadFaculty();
        }

        private void LoadFaculty()
        {
            dgvFaculty.Rows.Clear();
            List<Faculty> list = db.Faculty.ToList();
            foreach (var f in list)
            {
                int index = dgvFaculty.Rows.Add();
                dgvFaculty.Rows[index].Cells[0].Value = f.FacultyID;
                dgvFaculty.Rows[index].Cells[1].Value = f.FacultyName;
                dgvFaculty.Rows[index].Cells[2].Value = f.TotalProfessor;
            }
        }

        private void btnAddEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtTotalProfessor.Text, out int total))
                {
                    MessageBox.Show("Tổng số GS phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra nếu FacultyID đã tồn tại thì update, ngược lại thì thêm mới
                if (int.TryParse(txtFacultyID.Text, out int id))
                {
                    var faculty = db.Faculty.FirstOrDefault(f => f.FacultyID == id);
                    if (faculty != null)
                    {
                        // update
                        faculty.FacultyName = txtFacultyName.Text;
                        faculty.TotalProfessor = total;
                        db.SaveChanges();
                        MessageBox.Show("Cập nhật thành công!", "Thông báo");
                    }
                    else
                    {
                        // insert
                        var newFaculty = new Faculty
                        {
                            FacultyID = id,
                            FacultyName = txtFacultyName.Text,
                            TotalProfessor = total
                        };
                        db.Faculty.Add(newFaculty);
                        db.SaveChanges();
                        MessageBox.Show("Thêm mới thành công!", "Thông báo");
                    }

                    LoadFaculty();
                }
                else
                {
                    MessageBox.Show("Mã khoa không hợp lệ!", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm/sửa: {ex.Message}", "Lỗi");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtFacultyID.Text, out int id))
                {
                    MessageBox.Show("Mã khoa không hợp lệ!", "Lỗi");
                    return;
                }

                var faculty = db.Faculty.FirstOrDefault(f => f.FacultyID == id);
                if (faculty == null)
                {
                    MessageBox.Show("Không tìm thấy khoa để xóa!", "Thông báo");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa khoa này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    db.Faculty.Remove(faculty);
                    db.SaveChanges();
                    LoadFaculty();
                    MessageBox.Show("Xóa thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa: {ex.Message}", "Lỗi");
            }
        }

        private void dgvFaculty_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvFaculty.Rows[e.RowIndex];
            if (row.Cells[0].Value != null) txtFacultyID.Text = row.Cells[0].Value.ToString();
            if (row.Cells[1].Value != null) txtFacultyName.Text = row.Cells[1].Value.ToString();
            if (row.Cells[2].Value != null) txtTotalProfessor.Text = row.Cells[2].Value.ToString();
        }
    }
}
