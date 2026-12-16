using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyVanPhongPham
{
    public partial class FrmLoaiHang : Form
    {
        // ===== CẤU HÌNH =====
        // Chuỗi kết nối tạm. Khi nhóm có chỗ dùng chung thì chỉ cần sửa đúng dòng này.
        private const string ChuoiKetNoi =
            @"Server=DYUHUONG;Database=QuanLyCuaHangVanPhongPham;Trusted_Connection=True;";

        
        private bool DangTaiDuLieu = false;

        public FrmLoaiHang()
        {
            InitializeComponent();
            dgvLoaiHang.AutoGenerateColumns = false;   
        }

        private void FrmLoaiHang_Load(object sender, EventArgs e)
        {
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

        

        
        private void LoadDuLieu()
        {
            string sql = @"SELECT l.MaLoai, l.TenLoai, COUNT(h.MaHH) AS SoMatHang
                           FROM tblLoaiHang l
                           LEFT JOIN tblHang h ON h.MaLoai = l.MaLoai
                           WHERE l.MaLoai LIKE @tuKhoa OR l.TenLoai LIKE @tuKhoa
                           GROUP BY l.MaLoai, l.TenLoai
                           ORDER BY l.MaLoai";
            try
            {
                dgvLoaiHang.DataSource = LayBang(sql,
                    new SqlParameter("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%"));
                dgvLoaiHang.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách loại hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void ThemLoaiHang()
        {
            if (!CoQuyen()) return;
            if (!KiemTraNhapLieu()) return;

            string ma = txtMaLoai.Text.Trim();
            try
            {
                if ((int)LayGiaTri("SELECT COUNT(*) FROM tblLoaiHang WHERE MaLoai = @ma",
                        new SqlParameter("@ma", ma)) > 0)
                {
                    BaoLoi("Mã loại hàng đã tồn tại.", txtMaLoai);
                    return;
                }

                ThucThi("INSERT INTO tblLoaiHang(MaLoai, TenLoai) VALUES(@ma, @ten)",
                    new SqlParameter("@ma", ma),
                    new SqlParameter("@ten", txtTenLoai.Text.Trim()));

                MessageBox.Show("Thêm loại hàng thành công.", "Thông báo");
                LamMoi();
                LoadDuLieu();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thêm được loại hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SuaLoaiHang()
        {
            if (!CoQuyen()) return;
            if (!KiemTraNhapLieu()) return;

            try
            {
                int soDong = ThucThi("UPDATE tblLoaiHang SET TenLoai = @ten WHERE MaLoai = @ma",
                    new SqlParameter("@ten", txtTenLoai.Text.Trim()),
                    new SqlParameter("@ma", txtMaLoai.Text.Trim()));

                if (soDong == 0)
                {
                    MessageBox.Show("Không tìm thấy loại hàng để sửa.", "Thông báo");
                    return;
                }

                MessageBox.Show("Sửa loại hàng thành công.", "Thông báo");
                LamMoi();
                LoadDuLieu();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không sửa được loại hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaLoaiHang()
        {
            if (!CoQuyen()) return;

            string ma = txtMaLoai.Text.Trim();
            try
            {
                
                int soMatHang = (int)LayGiaTri("SELECT COUNT(*) FROM tblHang WHERE MaLoai = @ma",
                    new SqlParameter("@ma", ma));
                if (soMatHang > 0)
                {
                    MessageBox.Show("Loại hàng này còn " + soMatHang + " mặt hàng nên không thể xóa.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa loại hàng " + ma + "?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                ThucThi("DELETE FROM tblLoaiHang WHERE MaLoai = @ma", new SqlParameter("@ma", ma));
                MessageBox.Show("Xóa loại hàng thành công.", "Thông báo");
                LamMoi();
                LoadDuLieu();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không xóa được loại hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        
        private bool KiemTraNhapLieu()
        {
            if (txtMaLoai.Text.Trim() == "") return BaoLoi("Vui lòng nhập mã loại hàng.", txtMaLoai);
            if (txtMaLoai.Text.Trim().Length > 20) return BaoLoi("Mã loại hàng tối đa 20 ký tự.", txtMaLoai);
            if (txtTenLoai.Text.Trim() == "") return BaoLoi("Vui lòng nhập tên loại hàng.", txtTenLoai);
            if (txtTenLoai.Text.Trim().Length > 100) return BaoLoi("Tên loại hàng tối đa 100 ký tự.", txtTenLoai);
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
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtMaLoai.ReadOnly = false;    
            btnSua.Enabled = false;        
            btnXoa.Enabled = false;
            txtMaLoai.Focus();
        }


        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            ThemLoaiHang();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SuaLoaiHang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaLoaiHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DangTaiDuLieu = true;          
            txtTimKiem.Clear();
            DangTaiDuLieu = false;

            LamMoi();
            LoadDuLieu();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!DangTaiDuLieu) LoadDuLieu();
        }

        private void dgvLoaiHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow dong = dgvLoaiHang.Rows[e.RowIndex];
            txtMaLoai.Text = Convert.ToString(dong.Cells["colMaLoai"].Value);
            txtTenLoai.Text = Convert.ToString(dong.Cells["colTenLoai"].Value);

            txtMaLoai.ReadOnly = true;     
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
    }
}