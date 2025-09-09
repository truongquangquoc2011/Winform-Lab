using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
        private void btn_cong_Click(object sender, EventArgs e)
        {
            try {
                err.Clear();
                bool check = true;
                if (string.IsNullOrEmpty(txt_Number1.Text))
                {
                    err.SetError(txt_Number1, "Số thứ nhất không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if (string.IsNullOrEmpty(txt_Number2.Text))
                {
                    err.SetError(txt_Number2, "Số thứ hai không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if(check)
                {
                    float number1 = float.Parse(txt_Number1.Text);
                    float number2 = float.Parse(txt_Number2.Text);
                    float ketqua = number1 + number2;
                    txt_Ketqua.Text = ketqua.ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btn_tru_Click(object sender, EventArgs e)
        {
            try
            {
                err.Clear();
                bool check = true;
                if (string.IsNullOrEmpty(txt_Number1.Text))
                {
                    err.SetError(txt_Number1, "Số thứ nhất không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if (string.IsNullOrEmpty(txt_Number2.Text))
                {
                    err.SetError(txt_Number2, "Số thứ hai không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if (check)
                {
                    float number1 = float.Parse(txt_Number1.Text);
                    float number2 = float.Parse(txt_Number2.Text);
                    float ketqua = number1 - number2;
                    txt_Ketqua.Text = ketqua.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void btn_nhan_Click(object sender, EventArgs e)
        {
            try
            {
                err.Clear();
                bool check = true;
                if (string.IsNullOrEmpty(txt_Number1.Text))
                {
                    err.SetError(txt_Number1, "Số thứ nhất không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if (string.IsNullOrEmpty(txt_Number2.Text))
                {
                    err.SetError(txt_Number2, "Số thứ hai không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if (check)
                {
                    float number1 = float.Parse(txt_Number1.Text);
                    float number2 = float.Parse(txt_Number2.Text);
                    float ketqua = number1 * number2;
                    txt_Ketqua.Text = ketqua.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void btn_chia_Click(object sender, EventArgs e)
        {
            try
            {
                err.Clear();
                bool check = true;
                if (string.IsNullOrEmpty(txt_Number1.Text))
                {
                    err.SetError(txt_Number1, "Số thứ nhất không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if (string.IsNullOrEmpty(txt_Number2.Text))
                {
                    err.SetError(txt_Number2, "Số thứ hai không được bỏ trống. Vui lòng nhập lại");
                    check = false;
                }
                if (check)
                {
                    float number1 = float.Parse(txt_Number1.Text);
                    float number2 = float.Parse(txt_Number2.Text);
                    float ketqua = number1 / number2;
                    txt_Ketqua.Text = ketqua.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void txt_Ketqua_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
               e.Handled = true;
            }
        }

        private bool isNumberic(string txtNumb)
        {
            float tmp;
            return float.TryParse(txtNumb, out tmp);
        }
        private void txt_Number1_TextChanged(object sender, EventArgs e)
        {
            if (!isNumberic(txt_Number1.Text))
            {
                err.SetError(txt_Number1, "Giá trị nhập không phải số!");
            }
            else
            {
                err.Clear();
            }
        }
    }
}
