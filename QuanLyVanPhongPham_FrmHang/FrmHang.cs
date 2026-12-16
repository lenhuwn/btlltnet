using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyVanPhongPham
{
    public partial class FrmHang : Form
    {
        // ===== CẤU HÌNH =====
        // Chuỗi kết nối tạm. Khi nhóm có chỗ dùng chung thì chỉ cần sửa đúng dòng này.
        private const string ChuoiKetNoi =
            @"Server=DYUHUONG;Database=QuanLyCuaHangVanPhongPham;Trusted_Connection=True;";
       
        private const string DangKinhDoanh = "Đang kinh doanh";
        private const string NgungKinhDoanh = "Ngừng kinh doanh";

        private bool DangTaiDuLieu = false;

        public FrmHang()
        {
            InitializeComponent();
            dgvHang.AutoGenerateColumns = false;   
        }

        private void FrmHang_Load(object sender, EventArgs e)
        {
            LoadLoaiHang();
            LamMoi();
            LoadDuLieu();
        }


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

        private int ThucThi(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.AddRange(thamSo);
                ketNoi.Open();
                return lenh.ExecuteNonQuery();
            }
        }

        private object LayGiaTri(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.AddRange(thamSo);
                ketNoi.Open();
                return lenh.ExecuteScalar();
            }
        }

        private bool CoQuyen()
        {
            return true;
        }

        private void LoadLoaiHang()
        {
            DangTaiDuLieu = true;
            try
            {
                DataTable bang = LayBang("SELECT MaLoai, TenLoai FROM tblLoaiHang ORDER BY TenLoai");

                cboLoaiHang.DataSource = bang;
                cboLoaiHang.DisplayMember = "TenLoai";
                cboLoaiHang.ValueMember = "MaLoai";
                cboLoaiHang.SelectedIndex = -1;

                DataTable bangLoc = bang.Copy();
                DataRow tatCa = bangLoc.NewRow();
                tatCa["MaLoai"] = "";
                tatCa["TenLoai"] = "Tất cả";
                bangLoc.Rows.InsertAt(tatCa, 0);

                cboLocLoaiHang.DataSource = bangLoc;
                cboLocLoaiHang.DisplayMember = "TenLoai";
                cboLocLoaiHang.ValueMember = "MaLoai";
                cboLocLoaiHang.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được loại hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DangTaiDuLieu = false;
            }
        }

        private void LoadDuLieu()
        {
            string maLoai = cboLocLoaiHang.SelectedIndex > 0 ? Convert.ToString(cboLocLoaiHang.SelectedValue) : "";
            string trangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : "";

            string sql = @"SELECT h.MaHH, h.TenHH, h.MaLoai, l.TenLoai, h.DVT, h.GiaNhap, h.GiaBan,
                                  h.SoLuongTon, h.ThuongHieu, h.TrangThai
                           FROM tblHang h
                           JOIN tblLoaiHang l ON h.MaLoai = l.MaLoai
                           WHERE (h.MaHH LIKE @tuKhoa OR h.TenHH LIKE @tuKhoa)
                             AND (@maLoai = '' OR h.MaLoai = @maLoai)
                             AND (@trangThai = '' OR h.TrangThai = @trangThai)
                           ORDER BY h.MaHH";
            try
            {
                dgvHang.DataSource = LayBang(sql,
                    new SqlParameter("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%"),
                    new SqlParameter("@maLoai", maLoai),
                    new SqlParameter("@trangThai", trangThai));
                dgvHang.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ThemHang()
        {
            if (!CoQuyen()) return;

            double giaNhap, giaBan;
            if (!KiemTraNhapLieu(out giaNhap, out giaBan)) return;

            try
            {
                if (TonTaiMaHang(txtMaHH.Text.Trim()))
                {
                    BaoLoi("Mã hàng đã tồn tại.", txtMaHH);
                    return;
                }

                ThucThi(@"INSERT INTO tblHang(MaHH, MaLoai, TenHH, DVT, ThuongHieu, GiaNhap, GiaBan, SoLuongTon, TrangThai)
                          VALUES(@ma, @loai, @ten, @dvt, @thuongHieu, @giaNhap, @giaBan, 0, @trangThai)",
                        ThamSoHang(giaNhap, giaBan));

                MessageBox.Show("Thêm hàng thành công.", "Thông báo");
                LamMoi();
                LoadDuLieu();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thêm được hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SuaHang()
        {
            if (!CoQuyen()) return;

            double giaNhap, giaBan;
            if (!KiemTraNhapLieu(out giaNhap, out giaBan)) return;

            try
            {
                int soDong = ThucThi(@"UPDATE tblHang
                                       SET MaLoai = @loai, TenHH = @ten, DVT = @dvt, ThuongHieu = @thuongHieu,
                                           GiaNhap = @giaNhap, GiaBan = @giaBan, TrangThai = @trangThai
                                       WHERE MaHH = @ma",
                                     ThamSoHang(giaNhap, giaBan));

                if (soDong == 0)
                {
                    MessageBox.Show("Không tìm thấy mặt hàng để sửa.", "Thông báo");
                    return;
                }

                MessageBox.Show("Sửa hàng thành công.", "Thông báo");
                LamMoi();
                LoadDuLieu();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không sửa được hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaHang()
        {
            if (!CoQuyen()) return;

            string ma = txtMaHH.Text.Trim();
            try
            {
                if (DaPhatSinhGiaoDich(ma))
                {
                    DialogResult chon = MessageBox.Show(
                        "Mặt hàng này đã phát sinh giao dịch nên không thể xóa.\nBạn có muốn chuyển sang \"" + NgungKinhDoanh + "\" không?",
                        "Không thể xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (chon == DialogResult.Yes)
                    {
                        ThucThi("UPDATE tblHang SET TrangThai = @trangThai WHERE MaHH = @ma",
                            new SqlParameter("@trangThai", NgungKinhDoanh),
                            new SqlParameter("@ma", ma));
                        LamMoi();
                        LoadDuLieu();
                    }
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa mặt hàng " + ma + "?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                ThucThi("DELETE FROM tblHang WHERE MaHH = @ma", new SqlParameter("@ma", ma));
                MessageBox.Show("Xóa hàng thành công.", "Thông báo");
                LamMoi();
                LoadDuLieu();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không xóa được hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool TonTaiMaHang(string ma)
        {
            return (int)LayGiaTri("SELECT COUNT(*) FROM tblHang WHERE MaHH = @ma",
                new SqlParameter("@ma", ma)) > 0;
        }

        private bool DaPhatSinhGiaoDich(string ma)
        {
            string sql = @"SELECT COUNT(*) FROM (
                               SELECT MaHH FROM tblChiTietBaoGia   WHERE MaHH = @ma
                               UNION ALL
                               SELECT MaHH FROM tblChiTietDonBan   WHERE MaHH = @ma
                               UNION ALL
                               SELECT MaHH FROM tblChiTietPhieuNhap WHERE MaHH = @ma) t";
            return (int)LayGiaTri(sql, new SqlParameter("@ma", ma)) > 0;
        }

        private SqlParameter[] ThamSoHang(double giaNhap, double giaBan)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@ma", txtMaHH.Text.Trim()),
                new SqlParameter("@loai", Convert.ToString(cboLoaiHang.SelectedValue)),
                new SqlParameter("@ten", txtTenHH.Text.Trim()),
                new SqlParameter("@dvt", cboDVT.Text.Trim()),
                new SqlParameter("@thuongHieu", txtThuongHieu.Text.Trim()),
                new SqlParameter("@giaNhap", giaNhap),
                new SqlParameter("@giaBan", giaBan),
                new SqlParameter("@trangThai", cboTrangThai.Text)
            };
        }

        private bool KiemTraNhapLieu(out double giaNhap, out double giaBan)
        {
            giaNhap = 0;
            giaBan = 0;

            if (txtMaHH.Text.Trim() == "") return BaoLoi("Vui lòng nhập mã hàng.", txtMaHH);
            if (txtMaHH.Text.Trim().Length > 20) return BaoLoi("Mã hàng tối đa 20 ký tự.", txtMaHH);
            if (txtTenHH.Text.Trim() == "") return BaoLoi("Vui lòng nhập tên hàng.", txtTenHH);
            if (txtTenHH.Text.Trim().Length > 150) return BaoLoi("Tên hàng tối đa 150 ký tự.", txtTenHH);
            if (cboLoaiHang.SelectedIndex < 0) return BaoLoi("Vui lòng chọn loại hàng.", cboLoaiHang);
            if (cboDVT.Text.Trim() == "") return BaoLoi("Vui lòng nhập đơn vị tính.", cboDVT);
            if (cboDVT.Text.Trim().Length > 30) return BaoLoi("Đơn vị tính tối đa 30 ký tự.", cboDVT);
            if (!double.TryParse(txtGiaNhap.Text, out giaNhap) || giaNhap < 0)
                return BaoLoi("Giá nhập phải là số không âm.", txtGiaNhap);
            if (!double.TryParse(txtGiaBan.Text, out giaBan) || giaBan < 0)
                return BaoLoi("Giá bán phải là số không âm.", txtGiaBan);
            if (txtThuongHieu.Text.Trim() == "") return BaoLoi("Vui lòng nhập thương hiệu.", txtThuongHieu);
            if (txtThuongHieu.Text.Trim().Length > 50) return BaoLoi("Thương hiệu tối đa 50 ký tự.", txtThuongHieu);
            if (cboTrangThai.SelectedIndex < 0) return BaoLoi("Vui lòng chọn trạng thái.", cboTrangThai);

            return true;
        }

        private bool BaoLoi(string noiDung, Control o)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            o.Focus();
            return false;
        }

        private void LamMoi()
        {
            txtMaHH.Clear();
            txtTenHH.Clear();
            cboLoaiHang.SelectedIndex = -1;
            cboDVT.SelectedIndex = -1;
            cboDVT.Text = "";
            txtGiaNhap.Clear();
            txtGiaBan.Clear();
            txtSoLuongTon.Text = "0";
            txtThuongHieu.Clear();
            cboTrangThai.Text = DangKinhDoanh;

            txtMaHH.ReadOnly = false;      
            btnSua.Enabled = false;       
            btnXoa.Enabled = false;
            txtMaHH.Focus();
        }


        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            ThemHang();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SuaHang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DangTaiDuLieu = true;         
            txtTimKiem.Clear();
            cboLocLoaiHang.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            DangTaiDuLieu = false;

            LamMoi();
            LoadDuLieu();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!DangTaiDuLieu) LoadDuLieu();
        }

        private void BoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!DangTaiDuLieu) LoadDuLieu();
        }

        private void dgvHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow dong = dgvHang.Rows[e.RowIndex];
            txtMaHH.Text = Convert.ToString(dong.Cells["colMaHH"].Value);
            txtTenHH.Text = Convert.ToString(dong.Cells["colTenHH"].Value);
            cboLoaiHang.SelectedValue = Convert.ToString(dong.Cells["colMaLoai"].Value);
            cboDVT.Text = Convert.ToString(dong.Cells["colDVT"].Value);
            txtGiaNhap.Text = Convert.ToDouble(dong.Cells["colGiaNhap"].Value).ToString("0");
            txtGiaBan.Text = Convert.ToDouble(dong.Cells["colGiaBan"].Value).ToString("0");
            txtSoLuongTon.Text = Convert.ToString(dong.Cells["colSoLuongTon"].Value);
            txtThuongHieu.Text = Convert.ToString(dong.Cells["colThuongHieu"].Value);
            cboTrangThai.Text = Convert.ToString(dong.Cells["colTrangThai"].Value);

            txtMaHH.ReadOnly = true;       
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void txtGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}