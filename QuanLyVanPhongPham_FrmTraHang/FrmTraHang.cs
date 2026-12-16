using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

// Giữ nguyên dòng namespace của project bạn (phải trùng với FrmTraHang.Designer.cs)
namespace QuanLyVanPhongPham
{
    public partial class FrmTraHang : Form
    {
        // ===== CẤU HÌNH =====
        // Chuỗi kết nối tạm. Khi nhóm có chỗ dùng chung thì chỉ cần sửa đúng dòng này.
        private const string ChuoiKetNoi =
            @"Server=DYUHUONG;Database=QuanLyCuaHangVanPhongPham;Trusted_Connection=True;";

        // Trạng thái đơn bán được phép trả hàng (cả nhóm cần thống nhất đúng chuỗi này với Form Đơn bán)
        private const string DonDaXacNhan = "Đã xác nhận";

        // true khi đang nạp dữ liệu vào ComboBox bằng code, để không chạy sự kiện chọn đơn
        private bool DangTaiDuLieu = false;

        public FrmTraHang()
        {
            InitializeComponent();
            dgvChiTiet.AutoGenerateColumns = false;       // dùng các cột đã tạo sẵn trong Designer
            dgvPhieuTra.AutoGenerateColumns = false;
            dgvChiTietPhieu.AutoGenerateColumns = false;
        }

        private void FrmTraHang_Load(object sender, EventArgs e)
        {
            LoadDonBan();
            LamMoi();
        }

        // ===== TRUY CẬP CSDL =====

        // Đọc dữ liệu (SELECT) thành bảng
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

        // Hai hàm dưới chạy trong giao dịch: lập phiếu trả phải thành công cả các bước hoặc hủy hết
        private int ThucThiGiaoDich(SqlConnection ketNoi, SqlTransaction giaoDich, string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.AddRange(thamSo);
                return lenh.ExecuteNonQuery();
            }
        }

        private object LayGiaTriGiaoDich(SqlConnection ketNoi, SqlTransaction giaoDich, string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.AddRange(thamSo);
                return lenh.ExecuteScalar();
            }
        }

        // ===== PHÂN QUYỀN VÀ NGƯỜI ĐĂNG NHẬP =====
        // TODO (nhóm): thay bằng kiểm tra vai trò của người đăng nhập
        // (ví dụ chỉ Admin và nhân viên bán hàng được lập phiếu trả).
        private bool CoQuyen()
        {
            return true;
        }

        // TODO (nhóm): thay bằng mã tài khoản của người đang đăng nhập (phải có trong tblTaiKhoan)
        private string LayMaTKDangNhap()
        {
            return "TK01";
        }

        // ===== NẠP DỮ LIỆU =====

        // Danh sách đơn bán đã xác nhận để chọn
        private void LoadDonBan()
        {
            string sql = @"SELECT d.MaDB, k.TenKH,
                                  d.MaDB + N' - ' + k.TenKH + N' - ' + CONVERT(nvarchar(10), d.NgayBan, 103) AS HienThi
                           FROM tblDonBan d
                           JOIN tblKhachHang k ON d.MaKH = k.MaKH
                           WHERE d.TrangThai = @trangThai
                           ORDER BY d.NgayBan DESC, d.MaDB";
            DangTaiDuLieu = true;
            try
            {
                cboDonBan.DataSource = LayBang(sql, new SqlParameter("@trangThai", DonDaXacNhan));
                cboDonBan.DisplayMember = "HienThi";
                cboDonBan.ValueMember = "MaDB";
                cboDonBan.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách đơn bán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DangTaiDuLieu = false;
            }
        }

        // Các mặt hàng của đơn bán được chọn, kèm số lượng đã bán và đã trả trước đó
        private void LoadChiTietDonBan(string maDB)
        {
            // Đơn giá hoàn = đơn giá sau chiết khấu (giả định ChietKhau tính theo %), làm tròn đến đồng
            string sql = @"SELECT c.MaHH, h.TenHH, c.SoLuong AS SoLuongDaBan,
                                  ISNULL((SELECT SUM(t.SoLuong) FROM tblChiTietPhieuTra t
                                          WHERE t.MaDB = c.MaDB AND t.MaHH = c.MaHH), 0) AS SoLuongDaTra,
                                  ROUND(c.DonGia * (1 - c.ChietKhau / 100.0), 0) AS DonGiaHoan
                           FROM tblChiTietDonBan c
                           JOIN tblHang h ON c.MaHH = h.MaHH
                           WHERE c.MaDB = @maDB
                           ORDER BY c.MaHH";
            try
            {
                DataTable bang = LayBang(sql, new SqlParameter("@maDB", maDB));

                // Thêm 3 cột tính toán ở phía form
                bang.Columns.Add("ConLai", typeof(int));
                bang.Columns.Add("SoLuongTra", typeof(int));
                bang.Columns.Add("ThanhTien", typeof(double));
                foreach (DataRow dong in bang.Rows)
                {
                    dong["ConLai"] = Convert.ToInt32(dong["SoLuongDaBan"]) - Convert.ToInt32(dong["SoLuongDaTra"]);
                    dong["SoLuongTra"] = 0;
                    dong["ThanhTien"] = 0;
                }

                dgvChiTiet.DataSource = bang;
                dgvChiTiet.ClearSelection();
                TinhTongTien();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được chi tiết đơn bán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cộng cột Thành tiền của các dòng
        private void TinhTongTien()
        {
            double tong = 0;
            foreach (DataGridViewRow dong in dgvChiTiet.Rows)
            {
                tong += Convert.ToDouble(dong.Cells["colThanhTien"].Value);
            }
            txtTongTienHoan.Text = tong.ToString("N0");
        }

        // ===== LẬP PHIẾU TRẢ =====

        private void LapPhieuTra()
        {
            if (!CoQuyen()) return;
            dgvChiTiet.EndEdit();                       // chốt ô đang nhập dở
            if (!KiemTraNhapLieu()) return;

            string maDB = Convert.ToString(cboDonBan.SelectedValue);
            string maTK = LayMaTKDangNhap();
            string lyDo = txtLyDo.Text.Trim();
            DateTime ngayTra = DateTime.Now;

            double tongTienHoan = 0;
            foreach (DataGridViewRow dong in dgvChiTiet.Rows)
            {
                tongTienHoan += Convert.ToDouble(dong.Cells["colThanhTien"].Value);
            }

            string maPT = "";
            try
            {
                using (SqlConnection ketNoi = new SqlConnection(ChuoiKetNoi))
                {
                    ketNoi.Open();
                    using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                    {
                        try
                        {
                            // 1. Đơn bán phải còn ở trạng thái đã xác nhận
                            string trangThai = Convert.ToString(LayGiaTriGiaoDich(ketNoi, giaoDich,
                                "SELECT TrangThai FROM tblDonBan WHERE MaDB = @maDB",
                                new SqlParameter("@maDB", maDB)));
                            if (trangThai != DonDaXacNhan)
                            {
                                throw new InvalidOperationException(
                                    "Đơn bán " + maDB + " không còn ở trạng thái \"" + DonDaXacNhan + "\".");
                            }

                            // 2. Tạo phiếu trả
                            maPT = TaoMaPhieuTra(ketNoi, giaoDich);
                            ThucThiGiaoDich(ketNoi, giaoDich,
                                @"INSERT INTO tblPhieuTra(MaPT, MaDB, MaTK, NgayTra, LyDo, TongTienHoan)
                                  VALUES(@maPT, @maDB, @maTK, @ngayTra, @lyDo, @tong)",
                                new SqlParameter("@maPT", maPT),
                                new SqlParameter("@maDB", maDB),
                                new SqlParameter("@maTK", maTK),
                                new SqlParameter("@ngayTra", ngayTra),
                                new SqlParameter("@lyDo", lyDo),
                                new SqlParameter("@tong", tongTienHoan));

                            // 3. Từng mặt hàng được trả: kiểm tra, ghi chi tiết, cộng lại tồn kho
                            foreach (DataGridViewRow dong in dgvChiTiet.Rows)
                            {
                                int soLuongTra = Convert.ToInt32(dong.Cells["colSoLuongTra"].Value);
                                if (soLuongTra <= 0) continue;

                                string maHH = Convert.ToString(dong.Cells["colMaHH"].Value);
                                double donGiaHoan = Convert.ToDouble(dong.Cells["colDonGiaHoan"].Value);

                                // SoLuongTra <= SoLuongDaBan - SoLuongDaTraTruocDo (kiểm tra lại theo dữ liệu mới nhất)
                                int conLai = Convert.ToInt32(LayGiaTriGiaoDich(ketNoi, giaoDich,
                                    @"SELECT c.SoLuong - ISNULL((SELECT SUM(t.SoLuong) FROM tblChiTietPhieuTra t
                                                                 WHERE t.MaDB = c.MaDB AND t.MaHH = c.MaHH), 0)
                                      FROM tblChiTietDonBan c
                                      WHERE c.MaDB = @maDB AND c.MaHH = @maHH",
                                    new SqlParameter("@maDB", maDB),
                                    new SqlParameter("@maHH", maHH)));
                                if (soLuongTra > conLai)
                                {
                                    throw new InvalidOperationException(
                                        "Mặt hàng " + maHH + " chỉ còn có thể trả tối đa " + conLai + ".");
                                }

                                ThucThiGiaoDich(ketNoi, giaoDich,
                                    @"INSERT INTO tblChiTietPhieuTra(MaPT, MaDB, MaHH, SoLuong, DonGiaHoan)
                                      VALUES(@maPT, @maDB, @maHH, @soLuong, @donGiaHoan)",
                                    new SqlParameter("@maPT", maPT),
                                    new SqlParameter("@maDB", maDB),
                                    new SqlParameter("@maHH", maHH),
                                    new SqlParameter("@soLuong", soLuongTra),
                                    new SqlParameter("@donGiaHoan", donGiaHoan));

                                ThucThiGiaoDich(ketNoi, giaoDich,
                                    "UPDATE tblHang SET SoLuongTon = SoLuongTon + @soLuong WHERE MaHH = @maHH",
                                    new SqlParameter("@soLuong", soLuongTra),
                                    new SqlParameter("@maHH", maHH));
                            }

                            giaoDich.Commit();
                        }
                        catch
                        {
                            giaoDich.Rollback();       // có lỗi ở bước nào thì hủy toàn bộ
                            throw;
                        }
                    }
                }

                MessageBox.Show("Lập phiếu trả " + maPT + " thành công.\nTổng tiền hoàn: " +
                    tongTienHoan.ToString("N0") + " đ", "Thông báo");
                LamMoi();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lập phiếu trả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadChiTietDonBan(maDB);               // nạp lại để thấy số liệu mới nhất
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lập được phiếu trả: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mã phiếu trả dạng PT001, PT002, ... (lấy số lớn nhất hiện có cộng 1)
        private string TaoMaPhieuTra(SqlConnection ketNoi, SqlTransaction giaoDich)
        {
            object ketQua = LayGiaTriGiaoDich(ketNoi, giaoDich,
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaPT, 3, 18) AS int)), 0) + 1 FROM tblPhieuTra WHERE MaPT LIKE N'PT%'");
            return "PT" + Convert.ToInt32(ketQua).ToString("000");
        }

        private bool KiemTraNhapLieu()
        {
            if (cboDonBan.SelectedIndex < 0) return BaoLoi("Vui lòng chọn đơn bán cần trả hàng.", cboDonBan);
            if (txtLyDo.Text.Trim() == "") return BaoLoi("Vui lòng nhập lý do trả hàng.", txtLyDo);
            if (txtLyDo.Text.Trim().Length > 255) return BaoLoi("Lý do trả hàng tối đa 255 ký tự.", txtLyDo);

            bool coHangTra = false;
            foreach (DataGridViewRow dong in dgvChiTiet.Rows)
            {
                if (Convert.ToInt32(dong.Cells["colSoLuongTra"].Value) > 0) coHangTra = true;
            }
            if (!coHangTra) return BaoLoi("Vui lòng nhập số lượng trả cho ít nhất một mặt hàng.", dgvChiTiet);

            return true;
        }

        private bool BaoLoi(string noiDung, Control o)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            o.Focus();
            return false;
        }

        // Đưa form về trạng thái lập phiếu mới
        private void LamMoi()
        {
            DangTaiDuLieu = true;
            cboDonBan.SelectedIndex = -1;
            DangTaiDuLieu = false;

            txtMaPT.Text = "Tự sinh khi lập phiếu";
            txtNgayTra.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            txtKhachHang.Clear();
            txtLyDo.Clear();
            dgvChiTiet.DataSource = null;
            txtTongTienHoan.Text = "0";
        }

        // ===== LỊCH SỬ PHIẾU TRẢ =====

        private void LoadLichSu()
        {
            string sql = @"SELECT p.MaPT, p.MaDB, k.TenKH, p.NgayTra, p.LyDo, p.TongTienHoan
                           FROM tblPhieuTra p
                           JOIN tblDonBan d ON p.MaDB = d.MaDB
                           JOIN tblKhachHang k ON d.MaKH = k.MaKH
                           WHERE p.MaPT LIKE @tuKhoa OR p.MaDB LIKE @tuKhoa OR k.TenKH LIKE @tuKhoa
                           ORDER BY p.NgayTra DESC, p.MaPT DESC";
            try
            {
                dgvPhieuTra.DataSource = LayBang(sql, new SqlParameter("@tuKhoa", "%" + txtTimPhieu.Text.Trim() + "%"));
                dgvPhieuTra.ClearSelection();
                dgvChiTietPhieu.DataSource = null;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được lịch sử phiếu trả: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChiTietPhieuTra(string maPT)
        {
            string sql = @"SELECT c.MaHH, h.TenHH, c.SoLuong, c.DonGiaHoan, c.SoLuong * c.DonGiaHoan AS ThanhTien
                           FROM tblChiTietPhieuTra c
                           JOIN tblHang h ON c.MaHH = h.MaHH
                           WHERE c.MaPT = @maPT
                           ORDER BY c.MaHH";
            try
            {
                dgvChiTietPhieu.DataSource = LayBang(sql, new SqlParameter("@maPT", maPT));
                dgvChiTietPhieu.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được chi tiết phiếu trả: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== SỰ KIỆN =====

        private void cboDonBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DangTaiDuLieu || cboDonBan.SelectedIndex < 0) return;

            DataRowView dong = cboDonBan.SelectedItem as DataRowView;
            txtKhachHang.Text = Convert.ToString(dong["TenKH"]);
            LoadChiTietDonBan(Convert.ToString(dong["MaDB"]));
        }

        // Nhập xong số lượng trả của một dòng: kiểm tra và tính lại thành tiền
        private void dgvChiTiet_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colSoLuongTra.Index) return;

            DataGridViewRow dong = dgvChiTiet.Rows[e.RowIndex];
            int conLai = Convert.ToInt32(dong.Cells["colConLai"].Value);
            int soLuongTra;
            if (!int.TryParse(Convert.ToString(dong.Cells["colSoLuongTra"].Value), out soLuongTra))
            {
                soLuongTra = 0;                          // để trống hoặc không hợp lệ thì coi như 0
            }

            if (soLuongTra > conLai)
            {
                MessageBox.Show("Mặt hàng " + Convert.ToString(dong.Cells["colMaHH"].Value) +
                    " chỉ còn có thể trả tối đa " + conLai + ".", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                soLuongTra = 0;
            }

            dong.Cells["colSoLuongTra"].Value = soLuongTra;
            dong.Cells["colThanhTien"].Value = soLuongTra * Convert.ToDouble(dong.Cells["colDonGiaHoan"].Value);
            TinhTongTien();
        }

        // Ô số lượng trả: chỉ cho gõ chữ số
        private void dgvChiTiet_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox o = e.Control as TextBox;
            if (o == null) return;

            o.KeyPress -= SoLuongTra_KeyPress;
            if (dgvChiTiet.CurrentCell.ColumnIndex == colSoLuongTra.Index)
            {
                o.KeyPress += SoLuongTra_KeyPress;
            }
        }

        private void SoLuongTra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Giá trị nhập quá lớn hoặc sai kiểu thì báo lỗi gọn thay vì để chương trình dừng
        private void dgvChiTiet_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Số lượng trả không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.ThrowException = false;
        }

        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            LapPhieuTra();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDonBan();
            LamMoi();
        }

        private void tabChinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabChinh.SelectedTab == tabLichSu) LoadLichSu();
        }

        private void txtTimPhieu_TextChanged(object sender, EventArgs e)
        {
            LoadLichSu();
        }

        private void dgvPhieuTra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadChiTietPhieuTra(Convert.ToString(dgvPhieuTra.Rows[e.RowIndex].Cells["colLsMaPT"].Value));
        }
    }
}