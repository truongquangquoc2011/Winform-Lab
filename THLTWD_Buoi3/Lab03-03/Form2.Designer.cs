namespace Lab03_03
{
    partial class FromAddStudent
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtMssv = new System.Windows.Forms.TextBox();
            this.txtTensv = new System.Windows.Forms.TextBox();
            this.txtdtb = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_Themmoi = new System.Windows.Forms.Button();
            this.btn_Thoat = new System.Windows.Forms.Button();
            this.cmbFacylty = new System.Windows.Forms.ComboBox();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMssv
            // 
            this.txtMssv.Location = new System.Drawing.Point(219, 46);
            this.txtMssv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMssv.Name = "txtMssv";
            this.txtMssv.Size = new System.Drawing.Size(390, 22);
            this.txtMssv.TabIndex = 0;
            this.txtMssv.TextChanged += new System.EventHandler(this.txtMssv_TextChanged);
            // 
            // txtTensv
            // 
            this.txtTensv.Location = new System.Drawing.Point(219, 116);
            this.txtTensv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTensv.Name = "txtTensv";
            this.txtTensv.Size = new System.Drawing.Size(390, 22);
            this.txtTensv.TabIndex = 1;
            // 
            // txtdtb
            // 
            this.txtdtb.Location = new System.Drawing.Point(219, 266);
            this.txtdtb.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtdtb.Name = "txtdtb";
            this.txtdtb.Size = new System.Drawing.Size(89, 22);
            this.txtdtb.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(62, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Mã số sv";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(62, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Tên sv";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(70, 194);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Khoa";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(62, 270);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Điểm TB";
            // 
            // btn_Themmoi
            // 
            this.btn_Themmoi.BackColor = System.Drawing.Color.LightYellow;
            this.btn_Themmoi.Location = new System.Drawing.Point(437, 326);
            this.btn_Themmoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Themmoi.Name = "btn_Themmoi";
            this.btn_Themmoi.Size = new System.Drawing.Size(84, 24);
            this.btn_Themmoi.TabIndex = 8;
            this.btn_Themmoi.Text = "Thêm mới";
            this.btn_Themmoi.UseVisualStyleBackColor = false;
            this.btn_Themmoi.Click += new System.EventHandler(this.btn_Themmoi_Click);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btn_Thoat.Location = new System.Drawing.Point(560, 326);
            this.btn_Thoat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(77, 24);
            this.btn_Thoat.TabIndex = 9;
            this.btn_Thoat.Text = "Thoát";
            this.btn_Thoat.UseVisualStyleBackColor = false;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // cmbFacylty
            // 
            this.cmbFacylty.FormattingEnabled = true;
            this.cmbFacylty.Items.AddRange(new object[] {
            "Công nghệ thông tin",
            "Ngôn ngữ Anh",
            "Quản trị kinh doanh"});
            this.cmbFacylty.Location = new System.Drawing.Point(219, 194);
            this.cmbFacylty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbFacylty.Name = "cmbFacylty";
            this.cmbFacylty.Size = new System.Drawing.Size(390, 24);
            this.cmbFacylty.TabIndex = 10;
            // 
            // FromAddStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.cmbFacylty);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.btn_Themmoi);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtdtb);
            this.Controls.Add(this.txtTensv);
            this.Controls.Add(this.txtMssv);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FromAddStudent";
            this.Text = "Thêm sinh viên";
            this.Click += new System.EventHandler(this.btbAdd_Click);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMssv;
        private System.Windows.Forms.TextBox txtTensv;
        private System.Windows.Forms.TextBox txtdtb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_Themmoi;
        private System.Windows.Forms.Button btn_Thoat;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.ComboBox cmbFacylty;
    }
}