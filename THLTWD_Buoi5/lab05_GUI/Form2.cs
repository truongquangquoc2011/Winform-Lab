using lab05_BUS;
using lab05_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace bai5
{
    public partial class Form2 : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();
        private readonly List<Student> selectedStudents;

        public Form2(List<Student> students)
        {
            InitializeComponent();
            selectedStudents = students ?? new List<Student>();
            // Designer đã gắn event Form2_Load và btn/cmb rồi, không cần gắn lại ở đây
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                SetGridViewStyle(dgvStudent);

                // Load khoa
                var faculties = facultyService.GetAll();
                FillFalcultyCombobox(faculties);

                // Nếu có khoa => load chuyên ngành + SV chưa có chuyên ngành
                if (cmbFaculty.SelectedItem is Faculty fac)
                {
                    // Tên hàm trong service của bạn đang là GetAllByFacuty (chính tả).
                    var majors = majorService.GetAllByFacuty(fac.FacultyID);
                    FillMajorCombobox(majors);

                    var students = studentService.GetAllHasNoMajor(fac.FacultyID);
                    BindGrid(students);
                }
                else
                {
                    dgvStudent.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}");
            }
        }

        private void SetGridViewStyle(DataGridView gv)
        {
            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.MultiSelect = false;
            gv.AllowUserToAddRows = false;
            gv.RowHeadersVisible = false;
        }

        private void FillMajorCombobox(List<Major> listMajor)
        {
            cmbMajor.DataSource = null;
            cmbMajor.DataSource = listMajor;
            cmbMajor.DisplayMember = "Name";
            cmbMajor.ValueMember = "MajorID";
        }

        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            cmbFaculty.DataSource = null;
            cmbFaculty.DataSource = listFacultys;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            if (listStudent == null) return;

            foreach (var s in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = false;                    // Chọn
                dgvStudent.Rows[index].Cells[1].Value = s.StudentID;              // MSSV
                dgvStudent.Rows[index].Cells[2].Value = s.FullName;               // Họ tên
                dgvStudent.Rows[index].Cells[3].Value = s.Faculty?.FacultyName;   // Khoa
                dgvStudent.Rows[index].Cells[4].Value = s.AverageScore.ToString();// DTB
                dgvStudent.Rows[index].Cells[5].Value = s.Major?.Name;            // Column6 (đang ẩn)
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMajor.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyên ngành để đăng ký.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedMajor = (Major)cmbMajor.SelectedItem;
                var studentsToRegister = new List<Student>();

                foreach (DataGridViewRow row in dgvStudent.Rows)
                {
                    bool isChecked = row.Cells[0].Value is bool b && b;
                    if (!isChecked) continue;

                    var studentId = row.Cells[1]?.Value?.ToString();
                    if (string.IsNullOrWhiteSpace(studentId)) continue;

                    var st = studentService.FindByID(studentId);
                    if (st != null)
                    {
                        st.MajorID = selectedMajor.MajorID;
                        studentsToRegister.Add(st);
                    }
                }

                if (studentsToRegister.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một sinh viên để đăng ký.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                foreach (var st in studentsToRegister)
                {
                    studentService.InsertUpdate(st);
                }

                MessageBox.Show(
                    $"Đăng ký chuyên ngành {selectedMajor.Name} thành công cho {studentsToRegister.Count} sinh viên.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (cmbFaculty.SelectedItem is Faculty fac)
                {
                    var listStudents = studentService.GetAllHasNoMajor(fac.FacultyID);
                    BindGrid(listStudents);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFaculty.SelectedItem is Faculty fac)
            {
                var majors = majorService.GetAllByFacuty(fac.FacultyID); // giữ đúng tên hàm trong BUS của bạn
                FillMajorCombobox(majors);

                var students = studentService.GetAllHasNoMajor(fac.FacultyID);
                BindGrid(students);
            }
        }
    }
}
