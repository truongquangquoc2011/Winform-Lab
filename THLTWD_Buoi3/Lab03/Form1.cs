using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
         
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Video Files|*.avi;*.mp4;*.mkv;*.wmv";

            if(ofd.ShowDialog() == DialogResult.OK) { 
                axWindowsMediaPlayer1.URL = ofd.FileName; }
        }

    

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {


            var date = DateTime.Now.ToString("dd/MM/yyyyy");
             
               var time = DateTime.Now.ToString("hh:mm:ss tt");

            this.toolStripStatusLabel1.Text = String.Format($"Hôm nay là ngày: { date} + - Bây giờ là {time }");

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
