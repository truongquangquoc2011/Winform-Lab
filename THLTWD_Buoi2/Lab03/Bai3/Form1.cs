using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //form load dùng để gán cái giá trị ban đầu
        private void Form1_Load(object sender, EventArgs e)
        {
            //gán event cho cá button 1-20
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                if (btn.Name != "btn_chon" &&
                    btn.Name != "btn_huy" &&
                    btn.Name != "btn_end")
                {
                    //lệnh gán event
                    btn.Click += new System.EventHandler(this.button_Click);
                }
            }
        }
        //tạo event
        private void button_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (button.BackColor == Color.White)
            {
                button.BackColor = Color.Blue;
            }
            else if (button.BackColor == Color.Blue)
            {
                button.BackColor = Color.White;
            }
            else if (button.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được bán", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //Tính Tiền
            int tongTien = 0, soGhe = 0;
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue)
                {
                    if (int.TryParse(btn.Text, out soGhe) == true)
                    {
                        if (soGhe >= 1 && soGhe <= 5)
                        {
                            tongTien += 30000;
                        }
                        else if (soGhe >= 6 && soGhe <= 10)
                        {
                            tongTien += 40000;
                        }
                        else if (soGhe >= 11 && soGhe <= 15)
                        {
                            tongTien += 50000;
                        }
                        else if (soGhe >= 16 && soGhe <= 20)
                        {
                            tongTien += 80000;
                        }
                    }
                }
            }
            txt_thanhtien.Text = tongTien.ToString();
        }

        private void btn_chon_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("So tien can thanh toan la: " + txt_thanhtien.Text,
                "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                foreach (Button btn in this.Controls.OfType<Button>())
                {
                    if (btn.BackColor == Color.Blue)
                    {
                        btn.BackColor = Color.Yellow;
                    }

                }
                txt_thanhtien.Text = "";
            }
        }
        private void btn_huy_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn hủy các vé đang chọn?",
                "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {
                foreach (Button btn in this.Controls.OfType<Button>())
                {
                    if (btn.BackColor == Color.Blue) //  đang chọn
                    {
                        btn.BackColor = Color.White; //  hủy chọn
                    }
                }
                txt_thanhtien.Text = "";
            }
        }

        private void btn_end_Click(object sender, EventArgs e)
        {   //THoát luôn
            Application.Exit();

            // chỉ đóng form
            //this.Close();
        }
    }
}

