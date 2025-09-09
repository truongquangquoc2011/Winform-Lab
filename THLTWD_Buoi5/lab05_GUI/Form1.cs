using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using bai5;
using lab05_BUS;
using lab05_DAL.Entities;

namespace lab05_GUI
{
    public partial class Form1 : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();

        private string avatarFilePath = string.Empty; // đường dẫn ảnh vừa upload (chưa copy vào thư mục Images)

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                setGridViewStyle(dgvStudent);

                var listFacultys = facultyService.GetAll();
                FillFacultyCombobox(listFacultys);

                var listStudents = studentService.GetAll();
                BindGrid(listStudents);

                // Chỉ gắn 1 event để đổ dữ liệu sang panel bên phải
                dgvStudent.CellClick -= dgvStudent_CellContentClick; // tránh gắn trùng
                dgvStudent.CellClick += dgvStudent_CellContentClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void setGridViewStyle(DataGridView dgview)
        {
            dgview.BorderStyle = BorderStyle.None;
            dgview.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgview.BackgroundColor = Color.White;
            dgview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgview.AllowUserToAddRows = false;
            dgview.RowHeadersVisible = false;
            dgview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void FillFacultyCombobox(List<Faculty> listFacultys)
        {
            // Thêm placeholder đầu danh sách
            if (listFacultys == null) listFacultys = new List<Faculty>();
            listFacultys.Insert(0, new Faculty { FacultyID = 0, FacultyName = "-- Chọn khoa --" });

            cmbFaculty.DataSource = null;
            cmbFaculty.DataSource = listFacultys;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            if (listStudent == null) return;

            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;                         // MSSV
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;                          // Họ tên
                dgvStudent.Rows[index].Cells[2].Value = item.Faculty?.FacultyName ?? "";       // Khoa
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore.ToString();          // ĐTB
                dgvStudent.Rows[index].Cells[4].Value = item.Major?.Name ?? "";                // Chuyên ngành
                // ❌ Không load avatar trong vòng lặp (tốn tài nguyên & sai tham số)
            }
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bỏ qua nếu click header hoặc ngoài dòng
            if (e.RowIndex < 0) return;

            var row = dgvStudent.Rows[e.RowIndex];
            var id = row.Cells[0].Value?.ToString(); // MSSV

            if (string.IsNullOrWhiteSpace(id)) return;

            // Lấy lại đầy đủ info từ DB để chắc dữ liệu và có FacultyID, Avatar
            var st = studentService.FindByID(id);
            if (st == null) return;

            // Đổ qua các control bên phải
            txtMaSV.Text = st.StudentID;
            txtTenSV.Text = st.FullName;
            txtDTB.Text = st.AverageScore.ToString();

            // Set combobox Khoa theo FacultyID (FillFacultyCombobox đã set ValueMember = FacultyID)
            if (st.FacultyID != 0)
                cmbFaculty.SelectedValue = st.FacultyID;
            else if (st.Faculty != null) // fallback nếu chưa có ID
                cmbFaculty.SelectedIndex = cmbFaculty.FindStringExact(st.Faculty.FacultyName);

            // Hiển thị avatar
            LoadAvatar(st.StudentID);

            // Khi chọn một dòng, bỏ đường dẫn upload tạm để tránh ghi đè ngoài ý muốn
            avatarFilePath = string.Empty;
        }

        private void LoadAvatar(string studentID)
        {
            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                var student = studentService.FindByID(studentID);
                if (student == null || string.IsNullOrEmpty(student.Avatar))
                {
                    SafeClearPicture();
                    return;
                }

                string filePath = Path.Combine(folderPath, student.Avatar);
                if (!File.Exists(filePath))
                {
                    SafeClearPicture();
                    return;
                }

                // Giải phóng ảnh cũ, tránh bị lock file
                SafeClearPicture();
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    picAvatar.Image = Image.FromStream(fs);
                }
                picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
                SafeClearPicture();
            }
        }

        private void SafeClearPicture()
        {
            if (picAvatar.Image != null)
            {
                picAvatar.Image.Dispose();
                picAvatar.Image = null;
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;

                    // Hiển thị preview, tránh lock file nguồn
                    SafeClearPicture();
                    using (var fs = new FileStream(avatarFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        picAvatar.Image = Image.FromStream(fs);
                    }
                    picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput(out double avg, out int facId)) return;

                var student = studentService.FindByID(txtMaSV.Text) ?? new Student();
                student.StudentID = txtMaSV.Text.Trim();
                student.FullName = txtTenSV.Text.Trim();
                student.AverageScore = avg;
                student.FacultyID = facId;

                if (!string.IsNullOrEmpty(avatarFilePath))
                {
                    string avatarFileName = SaveAvatar(avatarFilePath, student.StudentID);
                    if (!string.IsNullOrEmpty(avatarFileName))
                    {
                        student.Avatar = avatarFileName;
                    }
                }

                studentService.InsertUpdate(student);

                BindGrid(studentService.GetAll());
                ClearData();
                avatarFilePath = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding data:  {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput(out double avg, out int facId)
        {
            avg = 0; facId = 0;

            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng nhập MSSV."); return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenSV.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên."); return false;
            }
            if (!double.TryParse(txtDTB.Text, out avg))
            {
                MessageBox.Show("Điểm TB không hợp lệ."); return false;
            }
            if (cmbFaculty.SelectedValue == null || !int.TryParse(cmbFaculty.SelectedValue.ToString(), out facId) || facId == 0)
            {
                MessageBox.Show("Vui lòng chọn khoa."); return false;
            }
            return true;
        }

        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                if (!File.Exists(sourceFilePath))
                {
                    throw new FileNotFoundException($"Không tìm thấy file: {sourceFilePath}");
                }

                string ext = Path.GetExtension(sourceFilePath);
                if (string.IsNullOrWhiteSpace(ext)) ext = ".jpg";
                string targetFilePath = Path.Combine(folderPath, $"{studentID}{ext}");

                File.Copy(sourceFilePath, targetFilePath, true);
                return $"{studentID}{ext}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving avatar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void ClearData()
        {
            txtMaSV.Clear();
            txtTenSV.Clear();
            txtDTB.Clear();
            cmbFaculty.SelectedIndex = 0;

            avatarFilePath = string.Empty;
            SafeClearPicture();
        }

        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            var listStudents = this.chkUnregisterMajor.Checked
                ? studentService.GetAllHasNoMajor()
                : studentService.GetAll();

            BindGrid(listStudents);
        }

        private void đăngKíChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var students = studentService.GetAll();
                this.Hide();
                using (Form2 registerMajorForm = new Form2(students))
                {
                    registerMajorForm.ShowDialog();
                }
                this.Show();
                BindGrid(studentService.GetAll());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi mở form đăng ký chuyên ngành: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Show();
            }
        }
    }
}
