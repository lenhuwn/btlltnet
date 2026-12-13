using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

// Giữ nguyên dòng namespace của project bạn (phải trùng với FrmTimKiem.Designer.cs)
namespace QuanLyVanPhongPham
{
    public partial class FrmTimKiem : Form
    {
        // ===== CẤU HÌNH =====
        // Chuỗi kết nối tạm. Khi nhóm có chỗ dùng chung thì chỉ cần sửa đúng dòng này.
        private const string ChuoiKetNoi =
            @"Server=DYUHUONG;Database=QuanLyCuaHangVanPhongPham;Trusted_Connection=True;";

        // Mục đầu tiên của các ComboBox lọc: chọn mục này nghĩa là không lọc
        private const string TatCa = "Tất cả";

        public FrmTimKiem()
        {
            InitializeComponent();
            dgvKetQuaHang.AutoGenerateColumns = false;     // dùng các cột đã tạo sẵn trong Designer
            dgvKetQuaDon.AutoGenerateColumns = false;
            dgvChiTietDon.AutoGenerateColumns = false;
            dgvKetQuaKhach.AutoGenerateColumns = false;
        }

        private void FrmTimKiem_Load(object sender, EventArgs e)
        {
            try
            {
                LoadLoaiHang();
                NapComboDistinct(cboTimTrangThaiHang, "SELECT DISTINCT TrangThai FROM tblHang ORDER BY TrangThai");
                NapComboDistinct(cboTimLoaiDon, "SELECT DISTINCT LoaiDon FROM tblDonBan ORDER BY LoaiDon");
                NapComboDistinct(cboTimTrangThaiDon, "SELECT DISTINCT TrangThai FROM tblDonBan ORDER BY TrangThai");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách lọc: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CapNhatNutEnter();
            TimHang(false);          // hiện toàn bộ dữ liệu khi mở form
            TimDonBan(false);
            TimKhachHang(false);
        }

        // ===== TRUY CẬP CSDL =====

        private DataTable LayBang(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = new SqlConnection(ChuoiKetNoi))
            using (SqlDataAdapter boDoc = new SqlDataAdapter(sql, ketNoi))
            {
                boDoc.SelectCommand.Parameters.AddRange(thamSo);
                DataTable bang = new DataTable();
                boDoc.Fill(bang);
                return bang;
            }
        }

        // ===== NẠP DỮ LIỆU CHO CÁC Ô LỌC =====

        // Loại hàng: có thêm dòng "Tất cả" ở đầu
        private void LoadLoaiHang()
        {
            DataTable bang = LayBang("SELECT MaLoai, TenLoai FROM tblLoaiHang ORDER BY TenLoai");
            DataRow tatCa = bang.NewRow();
            tatCa["MaLoai"] = "";
            tatCa["TenLoai"] = TatCa;
            bang.Rows.InsertAt(tatCa, 0);

            cboTimLoaiHang.DataSource = bang;
            cboTimLoaiHang.DisplayMember = "TenLoai";
            cboTimLoaiHang.ValueMember = "MaLoai";
            cboTimLoaiHang.SelectedIndex = 0;
        }

        // Lấy các giá trị đang có trong CSDL (trạng thái, loại đơn) để làm danh sách lọc,
        // nên không phụ thuộc vào chữ cụ thể của form khác
        private void NapComboDistinct(ComboBox cbo, string sql)
        {
            DataTable bang = LayBang(sql);
            DataRow tatCa = bang.NewRow();
            tatCa[0] = TatCa;
            bang.Rows.InsertAt(tatCa, 0);

            cbo.DataSource = bang;
            cbo.DisplayMember = bang.Columns[0].ColumnName;
            cbo.SelectedIndex = 0;
        }

        // Giá trị lọc của ComboBox: chọn "Tất cả" thì trả về chuỗi rỗng (không lọc)
        private string GiaTriLoc(ComboBox cbo)
        {
            return cbo.SelectedIndex > 0 ? cbo.Text : "";
        }

        // ===== TÌM HÀNG =====

        private void TimHang(bool baoKhongThay)
        {
            string maLoai = cboTimLoaiHang.SelectedIndex > 0 ? Convert.ToString(cboTimLoaiHang.SelectedValue) : "";

            string sql = @"SELECT h.MaHH, h.TenHH, l.TenLoai, h.DVT, h.GiaNhap, h.GiaBan,
                                  h.SoLuongTon, h.ThuongHieu, h.TrangThai
                           FROM tblHang h
                           JOIN tblLoaiHang l ON h.MaLoai = l.MaLoai
                           WHERE (h.MaHH LIKE @tuKhoa OR h.TenHH LIKE @tuKhoa)
                             AND (@maLoai = '' OR h.MaLoai = @maLoai)
                             AND (@trangThai = '' OR h.TrangThai = @trangThai)
                           ORDER BY h.MaHH";
            try
            {
                DataTable bang = LayBang(sql,
                    new SqlParameter("@tuKhoa", "%" + txtTimMaTenHang.Text.Trim() + "%"),
                    new SqlParameter("@maLoai", maLoai),
                    new SqlParameter("@trangThai", GiaTriLoc(cboTimTrangThaiHang)));

                dgvKetQuaHang.DataSource = bang;
                dgvKetQuaHang.ClearSelection();
                lblKetQuaHang.Text = "Tìm thấy: " + bang.Rows.Count + " mặt hàng";
                if (bang.Rows.Count == 0 && baoKhongThay)
                {
                    MessageBox.Show("Không tìm thấy mặt hàng nào phù hợp.", "Thông báo");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tìm được mặt hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiHang()
        {
            txtTimMaTenHang.Clear();
            cboTimLoaiHang.SelectedIndex = 0;
            cboTimTrangThaiHang.SelectedIndex = 0;
            TimHang(false);
        }

        // ===== TÌM ĐƠN BÁN =====

        private void TimDonBan(bool baoKhongThay)
        {
            if (chkLocNgay.Checked && dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpTuNgay.Focus();
                return;
            }

            // Ngày kết thúc tính đến hết ngày đó: lấy nhỏ hơn 0 giờ của ngày hôm sau
            string sql = @"SELECT d.MaDB, k.TenKH, d.NgayBan, d.LoaiDon, d.TongTien, d.TrangThai
                           FROM tblDonBan d
                           JOIN tblKhachHang k ON d.MaKH = k.MaKH
                           WHERE d.MaDB LIKE @maDon
                             AND (d.MaKH LIKE @khach OR k.TenKH LIKE @khach)
                             AND (@loaiDon = '' OR d.LoaiDon = @loaiDon)
                             AND (@trangThai = '' OR d.TrangThai = @trangThai)
                             AND (@locNgay = 0 OR (d.NgayBan >= @tuNgay AND d.NgayBan < @denNgay))
                           ORDER BY d.NgayBan DESC, d.MaDB";
            try
            {
                DataTable bang = LayBang(sql,
                    new SqlParameter("@maDon", "%" + txtTimMaDon.Text.Trim() + "%"),
                    new SqlParameter("@khach", "%" + txtTimKhachDon.Text.Trim() + "%"),
                    new SqlParameter("@loaiDon", GiaTriLoc(cboTimLoaiDon)),
                    new SqlParameter("@trangThai", GiaTriLoc(cboTimTrangThaiDon)),
                    new SqlParameter("@locNgay", chkLocNgay.Checked),
                    new SqlParameter("@tuNgay", dtpTuNgay.Value.Date),
                    new SqlParameter("@denNgay", dtpDenNgay.Value.Date.AddDays(1)));

                dgvKetQuaDon.DataSource = bang;
                dgvKetQuaDon.ClearSelection();
                dgvChiTietDon.DataSource = null;          // kết quả mới thì bỏ chi tiết của đơn cũ
                lblKetQuaDon.Text = "Tìm thấy: " + bang.Rows.Count + " đơn bán";
                if (bang.Rows.Count == 0 && baoKhongThay)
                {
                    MessageBox.Show("Không tìm thấy đơn bán nào phù hợp.", "Thông báo");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tìm được đơn bán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Các mặt hàng của đơn bán đang chọn
        // (thành tiền tính theo giả định ChietKhau là %, giống FrmTraHang)
        private void LoadChiTietDonBan(string maDB)
        {
            string sql = @"SELECT c.MaHH, h.TenHH, c.SoLuong, c.DonGia, c.ChietKhau,
                                  c.SoLuong * c.DonGia * (1 - c.ChietKhau / 100.0) AS ThanhTien
                           FROM tblChiTietDonBan c
                           JOIN tblHang h ON c.MaHH = h.MaHH
                           WHERE c.MaDB = @maDB
                           ORDER BY c.MaHH";
            try
            {
                dgvChiTietDon.DataSource = LayBang(sql, new SqlParameter("@maDB", maDB));
                dgvChiTietDon.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được chi tiết đơn bán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiDon()
        {
            txtTimMaDon.Clear();
            txtTimKhachDon.Clear();
            cboTimLoaiDon.SelectedIndex = 0;
            cboTimTrangThaiDon.SelectedIndex = 0;
            chkLocNgay.Checked = false;
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;
            TimDonBan(false);
        }

        // ===== TÌM KHÁCH HÀNG =====

        private void TimKhachHang(bool baoKhongThay)
        {
            string sql = @"SELECT MaKH, TenKH, SDT, DiaChi, Email
                           FROM tblKhachHang
                           WHERE (MaKH LIKE @tuKhoa OR TenKH LIKE @tuKhoa)
                             AND SDT LIKE @sdt
                           ORDER BY MaKH";
            try
            {
                DataTable bang = LayBang(sql,
                    new SqlParameter("@tuKhoa", "%" + txtTimMaTenKhach.Text.Trim() + "%"),
                    new SqlParameter("@sdt", "%" + txtTimSDT.Text.Trim() + "%"));

                dgvKetQuaKhach.DataSource = bang;
                dgvKetQuaKhach.ClearSelection();
                lblKetQuaKhach.Text = "Tìm thấy: " + bang.Rows.Count + " khách hàng";
                if (bang.Rows.Count == 0 && baoKhongThay)
                {
                    MessageBox.Show("Không tìm thấy khách hàng nào phù hợp.", "Thông báo");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tìm được khách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiKhach()
        {
            txtTimMaTenKhach.Clear();
            txtTimSDT.Clear();
            TimKhachHang(false);
        }

        // ===== PHÍM ENTER =====

        // Nhấn Enter ở tab nào thì chạy nút Tìm kiếm của tab đó
        private void CapNhatNutEnter()
        {
            if (tabChinh.SelectedTab == tabHang) AcceptButton = btnTimHang;
            else if (tabChinh.SelectedTab == tabDonBan) AcceptButton = btnTimDon;
            else AcceptButton = btnTimKhach;
        }

        // ===== SỰ KIỆN =====

        private void tabChinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatNutEnter();
        }

        private void btnTimHang_Click(object sender, EventArgs e)
        {
            TimHang(true);
        }

        private void btnLamMoiHang_Click(object sender, EventArgs e)
        {
            LamMoiHang();
        }

        private void btnTimDon_Click(object sender, EventArgs e)
        {
            TimDonBan(true);
        }

        private void btnLamMoiDon_Click(object sender, EventArgs e)
        {
            LamMoiDon();
        }

        private void btnTimKhach_Click(object sender, EventArgs e)
        {
            TimKhachHang(true);
        }

        private void btnLamMoiKhach_Click(object sender, EventArgs e)
        {
            LamMoiKhach();
        }

        // Tích chọn thì mới cho chọn ngày
        private void chkLocNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpTuNgay.Enabled = chkLocNgay.Checked;
            dtpDenNgay.Enabled = chkLocNgay.Checked;
        }

        // Bấm vào một đơn bán thì hiện các mặt hàng của đơn đó
        private void dgvKetQuaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadChiTietDonBan(Convert.ToString(dgvKetQuaDon.Rows[e.RowIndex].Cells["colDonMaDB"].Value));
        }
    }
}