using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Lab04.QLSV;   // namespace chứa StudentContextDB, Student, Faculty

namespace Lab04
{
    public partial class frmSearch : Form
    {
        private StudentContextDB db = new StudentContextDB();

        public frmSearch()
        {
            InitializeComponent();
            this.Load += FrmSearch_Load;

            btnSearch.Click += BtnSearch_Click;
            btnClear.Click += BtnClear_Click;
            btnBack.Click += (s, e) => this.Close();
        }

        private void FrmSearch_Load(object sender, EventArgs e)
        {
            LoadFacultyCombobox();
        }

        private void LoadFacultyCombobox()
        {
            var listFaculty = db.Faculty.ToList();

            // Thêm option rỗng (Empty)
            listFaculty.Insert(0, new Faculty { FacultyID = -1, FacultyName = "" });

            cmbFaculty.DataSource = listFaculty;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string studentId = txtStudentID.Text.Trim();
                string fullName = txtFullName.Text.Trim();
                int facultyId = (int)cmbFaculty.SelectedValue;

                var query = db.Student.AsQueryable();

                if (!string.IsNullOrEmpty(studentId))
                {
                    query = query.Where(s => s.StudentID.Contains(studentId));
                }

                if (!string.IsNullOrEmpty(fullName))
                {
                    query = query.Where(s => s.FullName.Contains(fullName));
                }

                if (facultyId != -1) // -1 là option rỗng
                {
                    query = query.Where(s => s.FacultyID == facultyId);
                }

                var result = query.ToList();

                BindGrid(result);

                lblCountValue.Text = result.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            cmbFaculty.SelectedIndex = 0;

            dgvResult.Rows.Clear();
            lblCountValue.Text = "0";
        }

        private void BindGrid(List<Student> list)
        {
            dgvResult.Rows.Clear();

            foreach (var item in list)
            {
                int index = dgvResult.Rows.Add();
                dgvResult.Rows[index].Cells[0].Value = item.StudentID;
                dgvResult.Rows[index].Cells[1].Value = item.FullName;
                dgvResult.Rows[index].Cells[2].Value = item.Faculty != null ? item.Faculty.FacultyName : "N/A";
                dgvResult.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }
    }
}
