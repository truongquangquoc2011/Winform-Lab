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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                FromAddStudent add = new FromAddStudent();

                add.OnAdd = new AddStudenDelegate(AddStudent);

                add.ShowDialog();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AddStudent(string studenID, string fullName, string ave, string faculty)
        {
            try
            {
                int rowIndex = dgvStudents.Rows.Add();
                dgvStudents.Rows[rowIndex].Cells[0].Value = studenID;
                dgvStudents.Rows[rowIndex].Cells[1].Value = fullName;
                dgvStudents.Rows[rowIndex].Cells[2].Value = ave;
                dgvStudents.Rows[rowIndex].Cells[3].Value = faculty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.IsNewRow) continue; // bỏ qua dòng trống cuối cùng

                string fullName = row.Cells[1].Value?.ToString().ToLower() ?? "";

                // Nếu tên chứa keyword thì hiện, ngược lại ẩn
                row.Visible = fullName.Contains(keyword);
            }
        }
    }
}
   

