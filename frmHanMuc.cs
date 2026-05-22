using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom09_DAMH_CNPM
{
    public partial class frmHanMuc : Form
    {
        public frmHanMuc()
        {
            InitializeComponent();
        }

        // Sự kiện khi vừa mở Form Hạn mức lên 
        private void frmHanMuc_Load(object sender, EventArgs e)
        {
            // Nếu chưa thiết lập hạn mức (mặc định bằng 0)
            if (frmMain.HanMucThang == 0)
            {
                tbNhapHanMuc.Text = "Chưa thiết lập";
            }
            else
            {
                lblHanMucHienTai.Text = "Hạn mức hiện tại: " + frmMain.HanMucThang.ToString("N0") + " VNĐ";
            }

            // Tự động nạp dữ liệu lịch sử vào DataGridView từ cái két sắt chung bên frmMain
            dgvLichSuHanMuc.DataSource = frmMain.DtLichSuHanMuc;
            dgvLichSuHanMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Giãn đều cột cho đẹp
        }

        // Bấm nút Giao Dịch để đóng Form này và quay về Form chính
        private void btnTabGiaoDich_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Logic nút CẬP NHẬT HẠN MỨC (Có ghi nhận lịch sử thay đổi)
        private void btnLuuHanMuc_Click(object sender, EventArgs e)
        {
            // 1. Chặn lỗi trống
            if (string.IsNullOrWhiteSpace(tbNhapHanMuc.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiền hạn mức mới!", "Thông báo");
                return;
            }

            // 2. Chặn bug hạn mức âm hoặc nhập ký tự chữ (Sửa lỗi BG02)
            if (!decimal.TryParse(tbNhapHanMuc.Text, out decimal hanMucMoi) || hanMucMoi < 0)
            {
                MessageBox.Show("Hạn mức chi tiêu không được là số âm và phải là ký tự số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbNhapHanMuc.Clear();
                return;
            }

            // 3. Lấy giá trị cũ để ghi vào lịch sử trước khi cập nhật giá trị mới
            decimal hanMucCu = frmMain.HanMucThang;

            // 4. Đẩy thẳng giá trị mới vào biến static bên frmMain
            frmMain.HanMucThang = hanMucMoi;

            // 5. Thêm một dòng lịch sử mới vào bảng tạm DataTable static
            string stringHanMucCu = (hanMucCu == 0) ? "Chưa thiết lập" : hanMucCu.ToString("N0") + " đ";
            frmMain.DtLichSuHanMuc.Rows.Add(
                DateTime.Now.ToString("dd/MM/yyyy HH:mm"), // Ngày giờ sửa
                stringHanMucCu,                            // Giá trị cũ
                hanMucMoi.ToString("N0") + " đ"            // Giá trị mới
            );

            // 6. Cập nhật lại giao diện hiển thị tức thì
            lblHanMucHienTai.Text = frmMain.HanMucThang.ToString("N0") + " VNĐ";
            tbNhapHanMuc.Clear();

            dgvLichSuHanMuc.DataSource = null;
            dgvLichSuHanMuc.DataSource = frmMain.DtLichSuHanMuc;

            MessageBox.Show("Cập nhật hạn mức tháng và ghi lịch sử thành công!", "Thông báo");
        }

        private void btnXemLichSuHanMuc_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem trong kho đã có dòng lịch sử nào chưa
            if (frmMain.DtLichSuHanMuc.Rows.Count == 0)
            {
                MessageBox.Show("Hiện tại chưa có lịch sử thay đổi hạn mức nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ép lưới load dữ liệu từ két sắt chung
            dgvLichSuHanMuc.DataSource = null;
            dgvLichSuHanMuc.DataSource = frmMain.DtLichSuHanMuc;
            dgvLichSuHanMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            MessageBox.Show("Đã cập nhật danh sách lịch sử hạn mức mới nhất!", "Thành công");
        }

        private void btnHuyHanMuc_Click(object sender, EventArgs e)
        {
            // 1. Xóa sạch chữ trong ô nhập hạn mức
            tbNhapHanMuc.Clear();

            // 2. Đưa con trỏ chuột tự động nhấp nháy lại vào ô nhập để người dùng gõ lại nếu muốn
            tbNhapHanMuc.Focus();

            // 3. Thông báo nhẹ một cái cho người dùng biết đã hủy thao tác thành công
            MessageBox.Show("Đã hủy thao tác nhập hạn mức!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

