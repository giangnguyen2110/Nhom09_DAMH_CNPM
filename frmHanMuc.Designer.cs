namespace Nhom09_DAMH_CNPM
{
    partial class frmHanMuc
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
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            lblHanMucHienTai = new Label();
            label6 = new Label();
            btnLuuHanMuc = new Button();
            btnHuyHanMuc = new Button();
            label5 = new Label();
            tbNhapHanMuc = new TextBox();
            label4 = new Label();
            label3 = new Label();
            dtpHienTai = new DateTimePicker();
            dgvLichSuHanMuc = new DataGridView();
            btnXemLichSuHanMuc = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuHanMuc).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(363, 32);
            label1.Margin = new Padding(8, 0, 8, 0);
            label1.Name = "label1";
            label1.Size = new Size(244, 35);
            label1.TabIndex = 2;
            label1.Text = "Quản Lý Chi Tiêu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(345, 77);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(267, 22);
            label2.TabIndex = 3;
            label2.Text = "Theo dõi thu chi cá nhân của bạn";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblHanMucHienTai);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnLuuHanMuc);
            groupBox1.Controls.Add(btnHuyHanMuc);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(tbNhapHanMuc);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpHienTai);
            groupBox1.Location = new Point(21, 129);
            groupBox1.Margin = new Padding(5, 4, 5, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5, 4, 5, 4);
            groupBox1.Size = new Size(396, 391);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Đặt hạn mức tháng";
            // 
            // lblHanMucHienTai
            // 
            lblHanMucHienTai.AutoSize = true;
            lblHanMucHienTai.Location = new Point(210, 116);
            lblHanMucHienTai.Name = "lblHanMucHienTai";
            lblHanMucHienTai.Size = new Size(141, 26);
            lblHanMucHienTai.TabIndex = 16;
            lblHanMucHienTai.Text = "Chưa thiết lập";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 116);
            label6.Name = "label6";
            label6.Size = new Size(175, 26);
            label6.TabIndex = 15;
            label6.Text = "Hạn mức hiện tại:";
            // 
            // btnLuuHanMuc
            // 
            btnLuuHanMuc.Location = new Point(244, 270);
            btnLuuHanMuc.Name = "btnLuuHanMuc";
            btnLuuHanMuc.Size = new Size(131, 54);
            btnLuuHanMuc.TabIndex = 14;
            btnLuuHanMuc.Text = "Lưu";
            btnLuuHanMuc.UseVisualStyleBackColor = true;
            btnLuuHanMuc.Click += btnLuuHanMuc_Click;
            // 
            // btnHuyHanMuc
            // 
            btnHuyHanMuc.Location = new Point(15, 270);
            btnHuyHanMuc.Name = "btnHuyHanMuc";
            btnHuyHanMuc.Size = new Size(131, 54);
            btnHuyHanMuc.TabIndex = 13;
            btnHuyHanMuc.Text = "Hủy";
            btnHuyHanMuc.UseVisualStyleBackColor = true;
            btnHuyHanMuc.Click += btnHuyHanMuc_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Info;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(8, 194);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(378, 44);
            label5.TabIndex = 5;
            label5.Text = "Bạn sẽ nhận được thông báo thời gian thực khi \r\nchi tiêu đạt 80% và 100% hạn mức này.";
            // 
            // tbNhapHanMuc
            // 
            tbNhapHanMuc.Location = new Point(210, 148);
            tbNhapHanMuc.Name = "tbNhapHanMuc";
            tbNhapHanMuc.Size = new Size(176, 34);
            tbNhapHanMuc.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 156);
            label4.Name = "label4";
            label4.Size = new Size(196, 26);
            label4.TabIndex = 2;
            label4.Text = "Nhập hạn mức mới:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 64);
            label3.Name = "label3";
            label3.Size = new Size(89, 26);
            label3.TabIndex = 1;
            label3.Text = "Hiện tại:";
            // 
            // dtpHienTai
            // 
            dtpHienTai.Location = new Point(110, 58);
            dtpHienTai.Name = "dtpHienTai";
            dtpHienTai.Size = new Size(278, 34);
            dtpHienTai.TabIndex = 0;
            // 
            // dgvLichSuHanMuc
            // 
            dgvLichSuHanMuc.AllowUserToAddRows = false;
            dgvLichSuHanMuc.AllowUserToDeleteRows = false;
            dgvLichSuHanMuc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuHanMuc.Location = new Point(507, 194);
            dgvLichSuHanMuc.Name = "dgvLichSuHanMuc";
            dgvLichSuHanMuc.ReadOnly = true;
            dgvLichSuHanMuc.RowHeadersVisible = false;
            dgvLichSuHanMuc.RowHeadersWidth = 51;
            dgvLichSuHanMuc.Size = new Size(416, 326);
            dgvLichSuHanMuc.TabIndex = 5;
            // 
            // btnXemLichSuHanMuc
            // 
            btnXemLichSuHanMuc.Location = new Point(596, 139);
            btnXemLichSuHanMuc.Name = "btnXemLichSuHanMuc";
            btnXemLichSuHanMuc.Size = new Size(265, 40);
            btnXemLichSuHanMuc.TabIndex = 15;
            btnXemLichSuHanMuc.Text = "Xem lịch sử hạn mức";
            btnXemLichSuHanMuc.UseVisualStyleBackColor = true;
            btnXemLichSuHanMuc.Click += btnXemLichSuHanMuc_Click;
            // 
            // frmHanMuc
            // 
            AutoScaleDimensions = new SizeF(13F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(941, 585);
            Controls.Add(btnXemLichSuHanMuc);
            Controls.Add(dgvLichSuHanMuc);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(label2);
            Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 4, 5, 4);
            MaximizeBox = false;
            Name = "frmHanMuc";
            Text = "HanMuc";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuHanMuc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private Label label3;
        private DateTimePicker dtpHienTai;
        private Label label5;
        private TextBox tbNhapHanMuc;
        private Label label4;
        private Button btnLuuHanMuc;
        private Button btnHuyHanMuc;
        private DataGridView dgvLichSuHanMuc;
        private Button btnXemLichSuHanMuc;
        private Label lblHanMucHienTai;
        private Label label6;
    }
}