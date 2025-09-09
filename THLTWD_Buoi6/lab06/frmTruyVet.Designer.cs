namespace lab06
{
    partial class frmTruyVet
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbBenhNhan = new System.Windows.Forms.ComboBox();
            this.dgvTruyVet = new System.Windows.Forms.DataGridView();
            this.colMaBN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenBN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTruyVet)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbBenhNhan);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(25, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(600, 80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Truy vết theo nguồn lây nhiễm từ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bệnh nhân:";
            // 
            // cmbBenhNhan
            // 
            this.cmbBenhNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBenhNhan.FormattingEnabled = true;
            this.cmbBenhNhan.Location = new System.Drawing.Point(130, 33);
            this.cmbBenhNhan.Name = "cmbBenhNhan";
            this.cmbBenhNhan.Size = new System.Drawing.Size(400, 28);
            this.cmbBenhNhan.TabIndex = 1;
            this.cmbBenhNhan.SelectedIndexChanged += new System.EventHandler(this.cmbBenhNhan_SelectedIndexChanged);
            // 
            // dgvTruyVet
            // 
            this.dgvTruyVet.AllowUserToAddRows = false;
            this.dgvTruyVet.AllowUserToDeleteRows = false;
            this.dgvTruyVet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTruyVet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaBN,
            this.colTenBN,
            this.colTinhTrang,
            this.colF});
            this.dgvTruyVet.Location = new System.Drawing.Point(25, 120);
            this.dgvTruyVet.Name = "dgvTruyVet";
            this.dgvTruyVet.ReadOnly = true;
            this.dgvTruyVet.RowHeadersWidth = 62;
            this.dgvTruyVet.RowTemplate.Height = 28;
            this.dgvTruyVet.Size = new System.Drawing.Size(700, 300);
            this.dgvTruyVet.TabIndex = 2;
            // 
            // colMaBN
            // 
            this.colMaBN.HeaderText = "Mã BN";
            this.colMaBN.MinimumWidth = 8;
            this.colMaBN.Name = "colMaBN";
            this.colMaBN.ReadOnly = true;
            this.colMaBN.Width = 120;
            // 
            // colTenBN
            // 
            this.colTenBN.HeaderText = "Tên BN";
            this.colTenBN.MinimumWidth = 8;
            this.colTenBN.Name = "colTenBN";
            this.colTenBN.ReadOnly = true;
            this.colTenBN.Width = 200;
            // 
            // colTinhTrang
            // 
            this.colTinhTrang.HeaderText = "Tình trạng";
            this.colTinhTrang.MinimumWidth = 8;
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.ReadOnly = true;
            this.colTinhTrang.Width = 200;
            // 
            // colF
            // 
            this.colF.HeaderText = "F";
            this.colF.MinimumWidth = 8;
            this.colF.Name = "colF";
            this.colF.ReadOnly = true;
            this.colF.Width = 80;
            // 
            // frmTruyVet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 450);
            this.Controls.Add(this.dgvTruyVet);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmTruyVet";
            this.Text = "Truy vết";
            this.Load += new System.EventHandler(this.frmTruyVet_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTruyVet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbBenhNhan;
        private System.Windows.Forms.DataGridView dgvTruyVet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaBN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colF;
    }
}
