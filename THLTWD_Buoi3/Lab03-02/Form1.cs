using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{

    public partial class frmSoanVanBan : Form
    {
        private string currentFilePath = string.Empty;

        public frmSoanVanBan()
        {
            InitializeComponent();
        }



        private void loadFont()
        {
            foreach (FontFamily fontFamily in new InstalledFontCollection().Families)
            {
                cmbFont.Items.Add(fontFamily.Name);
            }

            cmbFont.SelectedItem = "Tahoma";
        }

        private void loadSize()
        {
            int[] sizeValues = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 71 };

            cmbSize.ComboBox.DataSource = sizeValues;
            cmbSize.SelectedIndex = 14 ;
        }

        private void frmSoanVanBan_Load_1(object sender, EventArgs e)
        {
            loadFont();
            loadSize();
            rtbVanBan.Font = new Font("Tahoma", 14, FontStyle.Regular);
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.CheckPathExists = true;
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|RichText files (*.rft)|*.rft";
            openFileDialog.Multiselect =false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)

            {
                string selectedFileName = openFileDialog.FileName;
                try
                {
                    if (Path.GetExtension(selectedFileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        rtbVanBan.LoadFile(selectedFileName, RichTextBoxStreamType.PlainText);
                    }

                    else
                    {
                        rtbVanBan.LoadFile(selectedFileName, RichTextBoxStreamType.RichText);
                    }

                    MessageBox.Show("Tập tin đã được mở thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi trong quá trình mở tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                FontStyle style = rtbVanBan.SelectionFont.Style;
                if (rtbVanBan.SelectionFont.Bold)
                {
                    style &= ~FontStyle.Bold;
                }
                else
                {
                    style |= FontStyle.Bold;
                }
                rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, style);
            }
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                FontStyle style = rtbVanBan.SelectionFont.Style;
                if (rtbVanBan.SelectionFont.Italic)
                {
                    style &= ~FontStyle.Italic;
                }
                else
                {
                    style |= FontStyle.Italic;
                }
                rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, style);
            }

        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                FontStyle style = rtbVanBan.SelectionFont.Style;
                if (rtbVanBan.SelectionFont.Underline)
                {
                    style &= ~FontStyle.Underline;
                }
                else
                {
                    style |= FontStyle.Underline;
                }
                rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, style);
            }

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            rtbVanBan.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt",
                    Title = "Lưu văn bản"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog.FileName;

                    // Lưu theo phần mở rộng
                    if (Path.GetExtension(currentFilePath).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    }

                    MessageBox.Show("Văn bản đã được lưu thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                // Lưu vào file đã tồn tại
                if (Path.GetExtension(currentFilePath).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                }
                else
                {
                    rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                }

                MessageBox.Show("Văn bản đã được lưu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();

            // Hiển thị thêm lựa chọn màu chữ, effects, apply...
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            // Gán font và màu hiện tại của RichTextBox vào hộp thoại
            fontDlg.Font = rtbVanBan.SelectionFont ?? rtbVanBan.Font;
            fontDlg.Color = rtbVanBan.SelectionColor;

            // Nếu người dùng chọn OK thì áp dụng
            if (fontDlg.ShowDialog() == DialogResult.OK)
            {
                // Nếu có đoạn text đang chọn thì chỉ áp dụng cho Selection
                if (rtbVanBan.SelectionLength > 0)
                {
                    rtbVanBan.SelectionFont = fontDlg.Font;
                    rtbVanBan.SelectionColor = fontDlg.Color;
                }
                else // Không chọn gì thì áp dụng toàn bộ
                {
                    rtbVanBan.Font = fontDlg.Font;
                    rtbVanBan.ForeColor = fontDlg.Color;
                }
            }
        }
    }
    }


    

