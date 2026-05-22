namespace Nhom09_DAMH_CNPM
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            btnHanMuc = new Button();
            btnGiaoDich = new Button();
            groupBox1 = new GroupBox();
            radChi = new RadioButton();
            radThu = new RadioButton();
            btnLuuGiaoDich = new Button();
            btnHuyGiaoDich = new Button();
            rtbGhiChu = new RichTextBox();
            dtpNgayGiaoDich = new DateTimePicker();
            label7 = new Label();
            label6 = new Label();
            cbbDanhMuc = new ComboBox();
            label5 = new Label();
            tbSoTien = new TextBox();
            label4 = new Label();
            label3 = new Label();
            dgvGiaoDich = new DataGridView();
            btnXemGiaoDich = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(368, 18);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(244, 35);
            label1.TabIndex = 0;
            label1.Text = "Quản Lý Chi Tiêu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(357, 53);
            label2.Name = "label2";
            label2.Size = new Size(267, 22);
            label2.TabIndex = 1;
            label2.Text = "Theo dõi thu chi cá nhân của bạn";
            // 
            // btnHanMuc
            // 
            btnHanMuc.AccessibleName = "";
            btnHanMuc.Location = new Point(520, 78);
            btnHanMuc.Name = "btnHanMuc";
            btnHanMuc.Size = new Size(142, 47);
            btnHanMuc.TabIndex = 3;
            btnHanMuc.Text = "Hạn mức";
            btnHanMuc.UseVisualStyleBackColor = true;
            btnHanMuc.Click += btnHanMuc_Click;
            // 
            // btnGiaoDich
            // 
            btnGiaoDich.AccessibleName = "";
            btnGiaoDich.Location = new Point(337, 78);
            btnGiaoDich.Name = "btnGiaoDich";
            btnGiaoDich.Size = new Size(142, 47);
            btnGiaoDich.TabIndex = 4;
            btnGiaoDich.Text = "Giao dịch";
            btnGiaoDich.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radChi);
            groupBox1.Controls.Add(radThu);
            groupBox1.Controls.Add(btnLuuGiaoDich);
            groupBox1.Controls.Add(btnHuyGiaoDich);
            groupBox1.Controls.Add(rtbGhiChu);
            groupBox1.Controls.Add(dtpNgayGiaoDich);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(cbbDanhMuc);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(tbSoTien);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 141);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(497, 412);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thêm giao dịch mới";
            // 
            // radChi
            // 
            radChi.AutoSize = true;
            radChi.Location = new Point(337, 38);
            radChi.Name = "radChi";
            radChi.Size = new Size(66, 30);
            radChi.TabIndex = 14;
            radChi.TabStop = true;
            radChi.Text = "Chi";
            radChi.UseVisualStyleBackColor = true;
            // 
            // radThu
            // 
            radThu.AutoSize = true;
            radThu.Location = new Point(213, 38);
            radThu.Name = "radThu";
            radThu.Size = new Size(71, 30);
            radThu.TabIndex = 13;
            radThu.TabStop = true;
            radThu.Text = "Thu";
            radThu.UseVisualStyleBackColor = true;
            // 
            // btnLuuGiaoDich
            // 
            btnLuuGiaoDich.Location = new Point(261, 342);
            btnLuuGiaoDich.Name = "btnLuuGiaoDich";
            btnLuuGiaoDich.Size = new Size(183, 57);
            btnLuuGiaoDich.TabIndex = 12;
            btnLuuGiaoDich.Text = "Lưu";
            btnLuuGiaoDich.UseVisualStyleBackColor = true;
            btnLuuGiaoDich.Click += btnThemGiaoDich_Click;
            // 
            // btnHuyGiaoDich
            // 
            btnHuyGiaoDich.Location = new Point(32, 342);
            btnHuyGiaoDich.Name = "btnHuyGiaoDich";
            btnHuyGiaoDich.Size = new Size(183, 57);
            btnHuyGiaoDich.TabIndex = 11;
            btnHuyGiaoDich.Text = "Hủy";
            btnHuyGiaoDich.UseVisualStyleBackColor = true;
            btnHuyGiaoDich.Click += btnHuyGiaoDich_Click;
            // 
            // rtbGhiChu
            // 
            rtbGhiChu.Location = new Point(190, 231);
            rtbGhiChu.Name = "rtbGhiChu";
            rtbGhiChu.Size = new Size(273, 66);
            rtbGhiChu.TabIndex = 10;
            rtbGhiChu.Text = "";
            // 
            // dtpNgayGiaoDich
            // 
            dtpNgayGiaoDich.Location = new Point(190, 181);
            dtpNgayGiaoDich.Name = "dtpNgayGiaoDich";
            dtpNgayGiaoDich.Size = new Size(273, 34);
            dtpNgayGiaoDich.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(4, 250);
            label7.Name = "label7";
            label7.Size = new Size(92, 26);
            label7.TabIndex = 8;
            label7.Text = "Ghi chú:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(4, 187);
            label6.Name = "label6";
            label6.Size = new Size(158, 26);
            label6.TabIndex = 7;
            label6.Text = "Ngày giao dịch:";
            // 
            // cbbDanhMuc
            // 
            cbbDanhMuc.FormattingEnabled = true;
            cbbDanhMuc.Items.AddRange(new object[] { "Ăn uống", "Di chuyển", "Học tập" });
            cbbDanhMuc.Location = new Point(190, 129);
            cbbDanhMuc.Name = "cbbDanhMuc";
            cbbDanhMuc.Size = new Size(273, 34);
            cbbDanhMuc.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 132);
            label5.Name = "label5";
            label5.Size = new Size(114, 26);
            label5.TabIndex = 5;
            label5.Text = "Danh mục:";
            // 
            // tbSoTien
            // 
            tbSoTien.Location = new Point(190, 79);
            tbSoTien.Name = "tbSoTien";
            tbSoTien.Size = new Size(277, 34);
            tbSoTien.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 87);
            label4.Name = "label4";
            label4.Size = new Size(83, 26);
            label4.TabIndex = 3;
            label4.Text = "Số tiền:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 40);
            label3.Name = "label3";
            label3.Size = new Size(156, 26);
            label3.TabIndex = 0;
            label3.Text = "Loại giao dịch: ";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AllowUserToDeleteRows = false;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Location = new Point(571, 205);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.RowHeadersVisible = false;
            dgvGiaoDich.RowHeadersWidth = 51;
            dgvGiaoDich.Size = new Size(373, 285);
            dgvGiaoDich.TabIndex = 6;
            // 
            // btnXemGiaoDich
            // 
            btnXemGiaoDich.Location = new Point(643, 159);
            btnXemGiaoDich.Name = "btnXemGiaoDich";
            btnXemGiaoDich.Size = new Size(265, 40);
            btnXemGiaoDich.TabIndex = 16;
            btnXemGiaoDich.Text = "Xem lịch sử giao dịch";
            btnXemGiaoDich.UseVisualStyleBackColor = true;
            btnXemGiaoDich.Click += btnXemLichSuGiaoDich_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(13F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(956, 584);
            Controls.Add(btnXemGiaoDich);
            Controls.Add(dgvGiaoDich);
            Controls.Add(label1);
            Controls.Add(btnGiaoDich);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(btnHanMuc);
            Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GiaoDich";
            Load += frmMain_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnHanMuc;
        private Button btnGiaoDich;
        private GroupBox groupBox1;
        private Label label5;
        private TextBox tbSoTien;
        private Label label4;
        private Label label3;
        private DataGridView dgvGiaoDich;
        private Button btnLuuGiaoDich;
        private Button btnHuyGiaoDich;
        private RichTextBox rtbGhiChu;
        private DateTimePicker dtpNgayGiaoDich;
        private Label label7;
        private Label label6;
        private ComboBox cbbDanhMuc;
        private Button btnXemGiaoDich;
        private RadioButton radChi;
        private RadioButton radThu;
    }
}
