using System.Data;

namespace Nhom09_DAMH_CNPM
{
    public partial class frmMain : Form
    {

        // 🔑 2 BIẾN STATIC (TOÀN CỤC) - "Két sắt dùng chung" của cả 2 Form
        public static decimal HanMucThang = 0;
        public static DataTable DtLichSuHanMuc = new DataTable();
        public static DataTable DtLichSuGiaoDich = new DataTable();

        public frmMain()
        {
            InitializeComponent();
        }

        // Sự kiện Form Load: Khởi tạo các cột cho bảng lịch sử hạn mức
        private void frmMain_Load(object sender, EventArgs e)
        {
            if (DtLichSuHanMuc.Columns.Count == 0)
            {
                DtLichSuHanMuc.Columns.Add("Ngày thay đổi");
                DtLichSuHanMuc.Columns.Add("Hạn mức cũ");
                DtLichSuHanMuc.Columns.Add("Hạn mức mới");
            }
        }
        private void btnXemLichSuGiaoDich_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem trong kho đã có giao dịch nào chưa
            if (DtLichSuGiaoDich.Rows.Count == 0)
            {
                MessageBox.Show("Hiện tại chưa có lịch sử giao dịch nào được lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ép lưới nạp dữ liệu và vẽ lại giao diện
            dgvGiaoDich.DataSource = null;
            dgvGiaoDich.DataSource = DtLichSuGiaoDich;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            MessageBox.Show("Đã cập nhật danh sách lịch sử giao dịch mới nhất!", "Thành công");
        }
        // Bấm nút Hạn Mức để chuyển sang Form cấu hình
        private void btnHanMuc_Click(object sender, EventArgs e)
        {
            frmHanMuc fHanMuc = new frmHanMuc();
            this.Hide();           // Ẩn màn hình chính đi
            fHanMuc.ShowDialog();  // Mở màn hình Hạn mức dạng Pop-up
            this.Show();           // Khi tắt màn hình Hạn mức thì hiện lại màn hình chính
        }

        // Logic nút THÊM GIAO DỊCH (US05 & Cảnh báo hạn mức US-06)
        private void btnThemGiaoDich_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Chặn lỗi để trống số tiền
                if (string.IsNullOrWhiteSpace(tbSoTien.Text))
                {
                    MessageBox.Show("Vui lòng nhập số tiền giao dịch!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbSoTien.Focus();
                    return;
                }

                // 2. Chặn bug nhập chữ, nhập số âm hoặc số 0 (Sửa lỗi BG01)
                if (!decimal.TryParse(tbSoTien.Text, out decimal soTien) || soTien <= 0)
                {
                    MessageBox.Show("Số tiền phải là ký tự số và lớn hơn 0!", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbSoTien.Clear();
                    tbSoTien.Focus();
                    return;
                }

                // 3. Logic kiểm tra cảnh báo vượt hạn mức (Chỉ xét khi chọn loại "Chi")
                // Nếu có cài hạn mức (HanMucThang > 0) và số tiền chi lớn hơn hạn mức đó thì cảnh báo
                if (radChi.Checked && HanMucThang > 0 && soTien > HanMucThang)
                {
                    MessageBox.Show("CẢNH BÁO: Khoản chi này đã vượt quá hạn mức chi tiêu cho phép của tháng!",
                                    "Cảnh báo hạn mức", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // 4. Thực hiện mô phỏng lưu dữ liệu thành công
                string loaiGD = radChi.Checked ? "Chi" : "Thu";

                // Khởi tạo cột cho bảng Giao dịch (nếu nó chưa được tạo cột lần nào)
                if (DtLichSuGiaoDich.Columns.Count == 0)
                {
                    DtLichSuGiaoDich.Columns.Add("Thời gian");
                    DtLichSuGiaoDich.Columns.Add("Loại GD");
                    DtLichSuGiaoDich.Columns.Add("Số tiền");
                    DtLichSuGiaoDich.Columns.Add("Mô tả");
                }

                // Thêm dữ liệu thực tế người dùng vừa nhập vào kho ngầm
                DtLichSuGiaoDich.Rows.Add(
                    dtpNgayGiaoDich.Value.ToString("dd/MM/yyyy"),
                    loaiGD,
                    soTien.ToString("N0") + " đ",
                    rtbGhiChu.Text // Lấy nội dung ô ghi chú của Giang
                );
                MessageBox.Show($"Thêm giao dịch [{loaiGD}] thành công!\nSố tiền: {soTien.ToString("N0")} VNĐ", "Thông báo");

                // Reset lại ô nhập để nhập tiếp
                tbSoTien.Clear();
                rtbGhiChu.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi");
            }
        }

        private void btnHuyGiaoDich_Click(object sender, EventArgs e)
        {
            tbSoTien.Clear();
            rtbGhiChu.Clear();
            tbSoTien.Focus();
            MessageBox.Show("Đã hủy yêu cầu giao dịch!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
