// FrmTimKiem.Designer.cs - giao diện form Tìm kiếm (hàng, đơn bán, khách hàng)
// Lưu ý: giữ nguyên dòng namespace của project bạn, chỉ thay phần bên trong.
namespace QuanLyVanPhongPham
{
    partial class FrmTimKiem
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
            System.Windows.Forms.DataGridViewCellStyle dgvKieuSo = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvKieuNgay = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvKieuTyLe = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.tabChinh = new System.Windows.Forms.TabControl();
            this.tabHang = new System.Windows.Forms.TabPage();
            this.tabDonBan = new System.Windows.Forms.TabPage();
            this.tabKhachHang = new System.Windows.Forms.TabPage();
            this.grpDieuKienHang = new System.Windows.Forms.GroupBox();
            this.lblTimMaTenHang = new System.Windows.Forms.Label();
            this.txtTimMaTenHang = new System.Windows.Forms.TextBox();
            this.lblTimLoaiHang = new System.Windows.Forms.Label();
            this.cboTimLoaiHang = new System.Windows.Forms.ComboBox();
            this.lblTimTrangThaiHang = new System.Windows.Forms.Label();
            this.cboTimTrangThaiHang = new System.Windows.Forms.ComboBox();
            this.btnTimHang = new System.Windows.Forms.Button();
            this.btnLamMoiHang = new System.Windows.Forms.Button();
            this.lblKetQuaHang = new System.Windows.Forms.Label();
            this.dgvKetQuaHang = new System.Windows.Forms.DataGridView();
            this.grpDieuKienDon = new System.Windows.Forms.GroupBox();
            this.lblTimMaDon = new System.Windows.Forms.Label();
            this.txtTimMaDon = new System.Windows.Forms.TextBox();
            this.lblTimKhachDon = new System.Windows.Forms.Label();
            this.txtTimKhachDon = new System.Windows.Forms.TextBox();
            this.lblTimTrangThaiDon = new System.Windows.Forms.Label();
            this.cboTimTrangThaiDon = new System.Windows.Forms.ComboBox();
            this.lblTimLoaiDon = new System.Windows.Forms.Label();
            this.cboTimLoaiDon = new System.Windows.Forms.ComboBox();
            this.chkLocNgay = new System.Windows.Forms.CheckBox();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnTimDon = new System.Windows.Forms.Button();
            this.btnLamMoiDon = new System.Windows.Forms.Button();
            this.lblKetQuaDon = new System.Windows.Forms.Label();
            this.dgvKetQuaDon = new System.Windows.Forms.DataGridView();
            this.lblChiTietDon = new System.Windows.Forms.Label();
            this.dgvChiTietDon = new System.Windows.Forms.DataGridView();
            this.grpDieuKienKhach = new System.Windows.Forms.GroupBox();
            this.lblTimMaTenKhach = new System.Windows.Forms.Label();
            this.txtTimMaTenKhach = new System.Windows.Forms.TextBox();
            this.lblTimSDT = new System.Windows.Forms.Label();
            this.txtTimSDT = new System.Windows.Forms.TextBox();
            this.btnTimKhach = new System.Windows.Forms.Button();
            this.btnLamMoiKhach = new System.Windows.Forms.Button();
            this.lblKetQuaKhach = new System.Windows.Forms.Label();
            this.dgvKetQuaKhach = new System.Windows.Forms.DataGridView();
            this.colHangMaHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangTenHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangTenLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangDVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangGiaNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangGiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangSoLuongTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangThuongHieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHangTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonMaDB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonTenKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonNgayBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonLoaiDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonTongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtMaHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtTenHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtChietKhau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhMaKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhTenKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaKhach)).BeginInit();
            this.tabChinh.SuspendLayout();
            this.tabHang.SuspendLayout();
            this.tabDonBan.SuspendLayout();
            this.tabKhachHang.SuspendLayout();
            this.grpDieuKienHang.SuspendLayout();
            this.grpDieuKienDon.SuspendLayout();
            this.grpDieuKienKhach.SuspendLayout();
            this.SuspendLayout();
            dgvKieuSo.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dgvKieuSo.Format = "N0";
            dgvKieuSo.NullValue = null;
            dgvKieuNgay.Format = "dd/MM/yyyy HH:mm";
            dgvKieuTyLe.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dgvKieuTyLe.Format = "0.##";
            // lblTimMaTenHang
            //
            this.lblTimMaTenHang.AutoSize = true;
            this.lblTimMaTenHang.Location = new System.Drawing.Point(15, 31);
            this.lblTimMaTenHang.Name = "lblTimMaTenHang";
            this.lblTimMaTenHang.TabIndex = 0;
            this.lblTimMaTenHang.Text = "Mã hoặc tên";
            // txtTimMaTenHang
            //
            this.txtTimMaTenHang.Location = new System.Drawing.Point(103, 28);
            this.txtTimMaTenHang.Name = "txtTimMaTenHang";
            this.txtTimMaTenHang.Size = new System.Drawing.Size(180, 23);
            this.txtTimMaTenHang.TabIndex = 1;
            // lblTimLoaiHang
            //
            this.lblTimLoaiHang.AutoSize = true;
            this.lblTimLoaiHang.Location = new System.Drawing.Point(300, 31);
            this.lblTimLoaiHang.Name = "lblTimLoaiHang";
            this.lblTimLoaiHang.TabIndex = 2;
            this.lblTimLoaiHang.Text = "Loại hàng";
            // cboTimLoaiHang
            //
            this.cboTimLoaiHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimLoaiHang.FormattingEnabled = true;
            this.cboTimLoaiHang.Location = new System.Drawing.Point(388, 28);
            this.cboTimLoaiHang.Name = "cboTimLoaiHang";
            this.cboTimLoaiHang.Size = new System.Drawing.Size(180, 23);
            this.cboTimLoaiHang.TabIndex = 3;
            // lblTimTrangThaiHang
            //
            this.lblTimTrangThaiHang.AutoSize = true;
            this.lblTimTrangThaiHang.Location = new System.Drawing.Point(585, 31);
            this.lblTimTrangThaiHang.Name = "lblTimTrangThaiHang";
            this.lblTimTrangThaiHang.TabIndex = 4;
            this.lblTimTrangThaiHang.Text = "Trạng thái";
            // cboTimTrangThaiHang
            //
            this.cboTimTrangThaiHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimTrangThaiHang.FormattingEnabled = true;
            this.cboTimTrangThaiHang.Location = new System.Drawing.Point(673, 28);
            this.cboTimTrangThaiHang.Name = "cboTimTrangThaiHang";
            this.cboTimTrangThaiHang.Size = new System.Drawing.Size(180, 23);
            this.cboTimTrangThaiHang.TabIndex = 5;
            // lblTimMaDon
            //
            this.lblTimMaDon.AutoSize = true;
            this.lblTimMaDon.Location = new System.Drawing.Point(15, 31);
            this.lblTimMaDon.Name = "lblTimMaDon";
            this.lblTimMaDon.TabIndex = 0;
            this.lblTimMaDon.Text = "Mã đơn";
            // txtTimMaDon
            //
            this.txtTimMaDon.Location = new System.Drawing.Point(103, 28);
            this.txtTimMaDon.Name = "txtTimMaDon";
            this.txtTimMaDon.Size = new System.Drawing.Size(180, 23);
            this.txtTimMaDon.TabIndex = 1;
            // lblTimKhachDon
            //
            this.lblTimKhachDon.AutoSize = true;
            this.lblTimKhachDon.Location = new System.Drawing.Point(300, 31);
            this.lblTimKhachDon.Name = "lblTimKhachDon";
            this.lblTimKhachDon.TabIndex = 2;
            this.lblTimKhachDon.Text = "Khách hàng";
            // txtTimKhachDon
            //
            this.txtTimKhachDon.Location = new System.Drawing.Point(388, 28);
            this.txtTimKhachDon.Name = "txtTimKhachDon";
            this.txtTimKhachDon.Size = new System.Drawing.Size(180, 23);
            this.txtTimKhachDon.TabIndex = 3;
            // lblTimTrangThaiDon
            //
            this.lblTimTrangThaiDon.AutoSize = true;
            this.lblTimTrangThaiDon.Location = new System.Drawing.Point(585, 31);
            this.lblTimTrangThaiDon.Name = "lblTimTrangThaiDon";
            this.lblTimTrangThaiDon.TabIndex = 4;
            this.lblTimTrangThaiDon.Text = "Trạng thái";
            // cboTimTrangThaiDon
            //
            this.cboTimTrangThaiDon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimTrangThaiDon.FormattingEnabled = true;
            this.cboTimTrangThaiDon.Location = new System.Drawing.Point(673, 28);
            this.cboTimTrangThaiDon.Name = "cboTimTrangThaiDon";
            this.cboTimTrangThaiDon.Size = new System.Drawing.Size(180, 23);
            this.cboTimTrangThaiDon.TabIndex = 5;
            // lblTimLoaiDon
            //
            this.lblTimLoaiDon.AutoSize = true;
            this.lblTimLoaiDon.Location = new System.Drawing.Point(15, 69);
            this.lblTimLoaiDon.Name = "lblTimLoaiDon";
            this.lblTimLoaiDon.TabIndex = 6;
            this.lblTimLoaiDon.Text = "Loại đơn";
            // cboTimLoaiDon
            //
            this.cboTimLoaiDon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTimLoaiDon.FormattingEnabled = true;
            this.cboTimLoaiDon.Location = new System.Drawing.Point(103, 66);
            this.cboTimLoaiDon.Name = "cboTimLoaiDon";
            this.cboTimLoaiDon.Size = new System.Drawing.Size(180, 23);
            this.cboTimLoaiDon.TabIndex = 7;
            // chkLocNgay
            //
            this.chkLocNgay.AutoSize = true;
            this.chkLocNgay.Location = new System.Drawing.Point(300, 68);
            this.chkLocNgay.Name = "chkLocNgay";
            this.chkLocNgay.TabIndex = 8;
            this.chkLocNgay.Text = "Lọc từ ngày";
            this.chkLocNgay.UseVisualStyleBackColor = true;
            this.chkLocNgay.CheckedChanged += new System.EventHandler(this.chkLocNgay_CheckedChanged);
            // dtpTuNgay
            //
            this.dtpTuNgay.Enabled = false;
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(400, 66);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(168, 23);
            this.dtpTuNgay.TabIndex = 9;
            // lblDenNgay
            //
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(585, 69);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.TabIndex = 10;
            this.lblDenNgay.Text = "đến ngày";
            // dtpDenNgay
            //
            this.dtpDenNgay.Enabled = false;
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(673, 66);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(180, 23);
            this.dtpDenNgay.TabIndex = 11;
            // lblTimMaTenKhach
            //
            this.lblTimMaTenKhach.AutoSize = true;
            this.lblTimMaTenKhach.Location = new System.Drawing.Point(15, 31);
            this.lblTimMaTenKhach.Name = "lblTimMaTenKhach";
            this.lblTimMaTenKhach.TabIndex = 0;
            this.lblTimMaTenKhach.Text = "Mã hoặc tên";
            // txtTimMaTenKhach
            //
            this.txtTimMaTenKhach.Location = new System.Drawing.Point(103, 28);
            this.txtTimMaTenKhach.Name = "txtTimMaTenKhach";
            this.txtTimMaTenKhach.Size = new System.Drawing.Size(180, 23);
            this.txtTimMaTenKhach.TabIndex = 1;
            // lblTimSDT
            //
            this.lblTimSDT.AutoSize = true;
            this.lblTimSDT.Location = new System.Drawing.Point(300, 31);
            this.lblTimSDT.Name = "lblTimSDT";
            this.lblTimSDT.TabIndex = 2;
            this.lblTimSDT.Text = "Số điện thoại";
            // txtTimSDT
            //
            this.txtTimSDT.Location = new System.Drawing.Point(388, 28);
            this.txtTimSDT.Name = "txtTimSDT";
            this.txtTimSDT.Size = new System.Drawing.Size(180, 23);
            this.txtTimSDT.TabIndex = 3;
            // grpDieuKienHang
            //
            this.grpDieuKienHang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpDieuKienHang.Location = new System.Drawing.Point(8, 8);
            this.grpDieuKienHang.Name = "grpDieuKienHang";
            this.grpDieuKienHang.Size = new System.Drawing.Size(952, 70);
            this.grpDieuKienHang.TabIndex = 0;
            this.grpDieuKienHang.TabStop = false;
            this.grpDieuKienHang.Text = "Điều kiện tìm kiếm";
            this.grpDieuKienHang.Controls.Add(this.lblTimMaTenHang);
            this.grpDieuKienHang.Controls.Add(this.txtTimMaTenHang);
            this.grpDieuKienHang.Controls.Add(this.lblTimLoaiHang);
            this.grpDieuKienHang.Controls.Add(this.cboTimLoaiHang);
            this.grpDieuKienHang.Controls.Add(this.lblTimTrangThaiHang);
            this.grpDieuKienHang.Controls.Add(this.cboTimTrangThaiHang);
            // btnTimHang
            //
            this.btnTimHang.Location = new System.Drawing.Point(8, 88);
            this.btnTimHang.Name = "btnTimHang";
            this.btnTimHang.Size = new System.Drawing.Size(100, 32);
            this.btnTimHang.TabIndex = 1;
            this.btnTimHang.Text = "Tìm kiếm";
            this.btnTimHang.UseVisualStyleBackColor = true;
            this.btnTimHang.Click += new System.EventHandler(this.btnTimHang_Click);
            // btnLamMoiHang
            //
            this.btnLamMoiHang.Location = new System.Drawing.Point(116, 88);
            this.btnLamMoiHang.Name = "btnLamMoiHang";
            this.btnLamMoiHang.Size = new System.Drawing.Size(100, 32);
            this.btnLamMoiHang.TabIndex = 2;
            this.btnLamMoiHang.Text = "Làm mới";
            this.btnLamMoiHang.UseVisualStyleBackColor = true;
            this.btnLamMoiHang.Click += new System.EventHandler(this.btnLamMoiHang_Click);
            // lblKetQuaHang
            //
            this.lblKetQuaHang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblKetQuaHang.AutoSize = false;
            this.lblKetQuaHang.Location = new System.Drawing.Point(660, 88);
            this.lblKetQuaHang.Name = "lblKetQuaHang";
            this.lblKetQuaHang.Size = new System.Drawing.Size(300, 32);
            this.lblKetQuaHang.TabIndex = 3;
            this.lblKetQuaHang.Text = "Tìm thấy: 0 mặt hàng";
            this.lblKetQuaHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // dgvKetQuaHang
            //
            this.dgvKetQuaHang.AllowUserToAddRows = false;
            this.dgvKetQuaHang.AllowUserToDeleteRows = false;
            this.dgvKetQuaHang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvKetQuaHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKetQuaHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQuaHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colHangMaHH,
                this.colHangTenHH,
                this.colHangTenLoai,
                this.colHangDVT,
                this.colHangGiaNhap,
                this.colHangGiaBan,
                this.colHangSoLuongTon,
                this.colHangThuongHieu,
                this.colHangTrangThai});
            this.dgvKetQuaHang.Location = new System.Drawing.Point(8, 130);
            this.dgvKetQuaHang.MultiSelect = false;
            this.dgvKetQuaHang.Name = "dgvKetQuaHang";
            this.dgvKetQuaHang.ReadOnly = true;
            this.dgvKetQuaHang.RowHeadersVisible = false;
            this.dgvKetQuaHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKetQuaHang.Size = new System.Drawing.Size(952, 412);
            this.dgvKetQuaHang.TabIndex = 4;
            // colHangMaHH
            this.colHangMaHH.DataPropertyName = "MaHH";
            this.colHangMaHH.FillWeight = 10;
            this.colHangMaHH.HeaderText = "Mã hàng";
            this.colHangMaHH.Name = "colHangMaHH";
            this.colHangMaHH.ReadOnly = true;
            // colHangTenHH
            this.colHangTenHH.DataPropertyName = "TenHH";
            this.colHangTenHH.FillWeight = 24;
            this.colHangTenHH.HeaderText = "Tên hàng";
            this.colHangTenHH.Name = "colHangTenHH";
            this.colHangTenHH.ReadOnly = true;
            // colHangTenLoai
            this.colHangTenLoai.DataPropertyName = "TenLoai";
            this.colHangTenLoai.FillWeight = 12;
            this.colHangTenLoai.HeaderText = "Loại hàng";
            this.colHangTenLoai.Name = "colHangTenLoai";
            this.colHangTenLoai.ReadOnly = true;
            // colHangDVT
            this.colHangDVT.DataPropertyName = "DVT";
            this.colHangDVT.FillWeight = 7;
            this.colHangDVT.HeaderText = "ĐVT";
            this.colHangDVT.Name = "colHangDVT";
            this.colHangDVT.ReadOnly = true;
            // colHangGiaNhap
            this.colHangGiaNhap.DataPropertyName = "GiaNhap";
            this.colHangGiaNhap.DefaultCellStyle = dgvKieuSo;
            this.colHangGiaNhap.FillWeight = 10;
            this.colHangGiaNhap.HeaderText = "Giá nhập";
            this.colHangGiaNhap.Name = "colHangGiaNhap";
            this.colHangGiaNhap.ReadOnly = true;
            // colHangGiaBan
            this.colHangGiaBan.DataPropertyName = "GiaBan";
            this.colHangGiaBan.DefaultCellStyle = dgvKieuSo;
            this.colHangGiaBan.FillWeight = 10;
            this.colHangGiaBan.HeaderText = "Giá bán";
            this.colHangGiaBan.Name = "colHangGiaBan";
            this.colHangGiaBan.ReadOnly = true;
            // colHangSoLuongTon
            this.colHangSoLuongTon.DataPropertyName = "SoLuongTon";
            this.colHangSoLuongTon.DefaultCellStyle = dgvKieuSo;
            this.colHangSoLuongTon.FillWeight = 7;
            this.colHangSoLuongTon.HeaderText = "Tồn";
            this.colHangSoLuongTon.Name = "colHangSoLuongTon";
            this.colHangSoLuongTon.ReadOnly = true;
            // colHangThuongHieu
            this.colHangThuongHieu.DataPropertyName = "ThuongHieu";
            this.colHangThuongHieu.FillWeight = 12;
            this.colHangThuongHieu.HeaderText = "Thương hiệu";
            this.colHangThuongHieu.Name = "colHangThuongHieu";
            this.colHangThuongHieu.ReadOnly = true;
            // colHangTrangThai
            this.colHangTrangThai.DataPropertyName = "TrangThai";
            this.colHangTrangThai.FillWeight = 13;
            this.colHangTrangThai.HeaderText = "Trạng thái";
            this.colHangTrangThai.Name = "colHangTrangThai";
            this.colHangTrangThai.ReadOnly = true;
            // grpDieuKienDon
            //
            this.grpDieuKienDon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpDieuKienDon.Location = new System.Drawing.Point(8, 8);
            this.grpDieuKienDon.Name = "grpDieuKienDon";
            this.grpDieuKienDon.Size = new System.Drawing.Size(952, 100);
            this.grpDieuKienDon.TabIndex = 0;
            this.grpDieuKienDon.TabStop = false;
            this.grpDieuKienDon.Text = "Điều kiện tìm kiếm";
            this.grpDieuKienDon.Controls.Add(this.lblTimMaDon);
            this.grpDieuKienDon.Controls.Add(this.txtTimMaDon);
            this.grpDieuKienDon.Controls.Add(this.lblTimKhachDon);
            this.grpDieuKienDon.Controls.Add(this.txtTimKhachDon);
            this.grpDieuKienDon.Controls.Add(this.lblTimTrangThaiDon);
            this.grpDieuKienDon.Controls.Add(this.cboTimTrangThaiDon);
            this.grpDieuKienDon.Controls.Add(this.lblTimLoaiDon);
            this.grpDieuKienDon.Controls.Add(this.cboTimLoaiDon);
            this.grpDieuKienDon.Controls.Add(this.chkLocNgay);
            this.grpDieuKienDon.Controls.Add(this.dtpTuNgay);
            this.grpDieuKienDon.Controls.Add(this.lblDenNgay);
            this.grpDieuKienDon.Controls.Add(this.dtpDenNgay);
            // btnTimDon
            //
            this.btnTimDon.Location = new System.Drawing.Point(8, 118);
            this.btnTimDon.Name = "btnTimDon";
            this.btnTimDon.Size = new System.Drawing.Size(100, 32);
            this.btnTimDon.TabIndex = 1;
            this.btnTimDon.Text = "Tìm kiếm";
            this.btnTimDon.UseVisualStyleBackColor = true;
            this.btnTimDon.Click += new System.EventHandler(this.btnTimDon_Click);
            // btnLamMoiDon
            //
            this.btnLamMoiDon.Location = new System.Drawing.Point(116, 118);
            this.btnLamMoiDon.Name = "btnLamMoiDon";
            this.btnLamMoiDon.Size = new System.Drawing.Size(100, 32);
            this.btnLamMoiDon.TabIndex = 2;
            this.btnLamMoiDon.Text = "Làm mới";
            this.btnLamMoiDon.UseVisualStyleBackColor = true;
            this.btnLamMoiDon.Click += new System.EventHandler(this.btnLamMoiDon_Click);
            // lblKetQuaDon
            //
            this.lblKetQuaDon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblKetQuaDon.AutoSize = false;
            this.lblKetQuaDon.Location = new System.Drawing.Point(660, 118);
            this.lblKetQuaDon.Name = "lblKetQuaDon";
            this.lblKetQuaDon.Size = new System.Drawing.Size(300, 32);
            this.lblKetQuaDon.TabIndex = 3;
            this.lblKetQuaDon.Text = "Tìm thấy: 0 đơn bán";
            this.lblKetQuaDon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // dgvKetQuaDon
            //
            this.dgvKetQuaDon.AllowUserToAddRows = false;
            this.dgvKetQuaDon.AllowUserToDeleteRows = false;
            this.dgvKetQuaDon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvKetQuaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKetQuaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQuaDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colDonMaDB,
                this.colDonTenKH,
                this.colDonNgayBan,
                this.colDonLoaiDon,
                this.colDonTongTien,
                this.colDonTrangThai});
            this.dgvKetQuaDon.Location = new System.Drawing.Point(8, 158);
            this.dgvKetQuaDon.MultiSelect = false;
            this.dgvKetQuaDon.Name = "dgvKetQuaDon";
            this.dgvKetQuaDon.ReadOnly = true;
            this.dgvKetQuaDon.RowHeadersVisible = false;
            this.dgvKetQuaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKetQuaDon.Size = new System.Drawing.Size(952, 180);
            this.dgvKetQuaDon.TabIndex = 5;
            this.dgvKetQuaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKetQuaDon_CellClick);
            // colDonMaDB
            this.colDonMaDB.DataPropertyName = "MaDB";
            this.colDonMaDB.FillWeight = 11;
            this.colDonMaDB.HeaderText = "Mã đơn";
            this.colDonMaDB.Name = "colDonMaDB";
            this.colDonMaDB.ReadOnly = true;
            // colDonTenKH
            this.colDonTenKH.DataPropertyName = "TenKH";
            this.colDonTenKH.FillWeight = 24;
            this.colDonTenKH.HeaderText = "Khách hàng";
            this.colDonTenKH.Name = "colDonTenKH";
            this.colDonTenKH.ReadOnly = true;
            // colDonNgayBan
            this.colDonNgayBan.DataPropertyName = "NgayBan";
            this.colDonNgayBan.DefaultCellStyle = dgvKieuNgay;
            this.colDonNgayBan.FillWeight = 17;
            this.colDonNgayBan.HeaderText = "Ngày bán";
            this.colDonNgayBan.Name = "colDonNgayBan";
            this.colDonNgayBan.ReadOnly = true;
            // colDonLoaiDon
            this.colDonLoaiDon.DataPropertyName = "LoaiDon";
            this.colDonLoaiDon.FillWeight = 13;
            this.colDonLoaiDon.HeaderText = "Loại đơn";
            this.colDonLoaiDon.Name = "colDonLoaiDon";
            this.colDonLoaiDon.ReadOnly = true;
            // colDonTongTien
            this.colDonTongTien.DataPropertyName = "TongTien";
            this.colDonTongTien.DefaultCellStyle = dgvKieuSo;
            this.colDonTongTien.FillWeight = 17;
            this.colDonTongTien.HeaderText = "Tổng tiền";
            this.colDonTongTien.Name = "colDonTongTien";
            this.colDonTongTien.ReadOnly = true;
            // colDonTrangThai
            this.colDonTrangThai.DataPropertyName = "TrangThai";
            this.colDonTrangThai.FillWeight = 18;
            this.colDonTrangThai.HeaderText = "Trạng thái";
            this.colDonTrangThai.Name = "colDonTrangThai";
            this.colDonTrangThai.ReadOnly = true;
            // lblChiTietDon
            //
            this.lblChiTietDon.AutoSize = true;
            this.lblChiTietDon.Location = new System.Drawing.Point(8, 348);
            this.lblChiTietDon.Name = "lblChiTietDon";
            this.lblChiTietDon.TabIndex = 4;
            this.lblChiTietDon.Text = "Chi tiết đơn bán đã chọn:";
            // dgvChiTietDon
            //
            this.dgvChiTietDon.AllowUserToAddRows = false;
            this.dgvChiTietDon.AllowUserToDeleteRows = false;
            this.dgvChiTietDon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvChiTietDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCtMaHH,
                this.colCtTenHH,
                this.colCtSoLuong,
                this.colCtDonGia,
                this.colCtChietKhau,
                this.colCtThanhTien});
            this.dgvChiTietDon.Location = new System.Drawing.Point(8, 370);
            this.dgvChiTietDon.MultiSelect = false;
            this.dgvChiTietDon.Name = "dgvChiTietDon";
            this.dgvChiTietDon.ReadOnly = true;
            this.dgvChiTietDon.RowHeadersVisible = false;
            this.dgvChiTietDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietDon.Size = new System.Drawing.Size(952, 172);
            this.dgvChiTietDon.TabIndex = 6;
            // colCtMaHH
            this.colCtMaHH.DataPropertyName = "MaHH";
            this.colCtMaHH.FillWeight = 12;
            this.colCtMaHH.HeaderText = "Mã hàng";
            this.colCtMaHH.Name = "colCtMaHH";
            this.colCtMaHH.ReadOnly = true;
            // colCtTenHH
            this.colCtTenHH.DataPropertyName = "TenHH";
            this.colCtTenHH.FillWeight = 30;
            this.colCtTenHH.HeaderText = "Tên hàng";
            this.colCtTenHH.Name = "colCtTenHH";
            this.colCtTenHH.ReadOnly = true;
            // colCtSoLuong
            this.colCtSoLuong.DataPropertyName = "SoLuong";
            this.colCtSoLuong.DefaultCellStyle = dgvKieuSo;
            this.colCtSoLuong.FillWeight = 11;
            this.colCtSoLuong.HeaderText = "Số lượng";
            this.colCtSoLuong.Name = "colCtSoLuong";
            this.colCtSoLuong.ReadOnly = true;
            // colCtDonGia
            this.colCtDonGia.DataPropertyName = "DonGia";
            this.colCtDonGia.DefaultCellStyle = dgvKieuSo;
            this.colCtDonGia.FillWeight = 15;
            this.colCtDonGia.HeaderText = "Đơn giá";
            this.colCtDonGia.Name = "colCtDonGia";
            this.colCtDonGia.ReadOnly = true;
            // colCtChietKhau
            this.colCtChietKhau.DataPropertyName = "ChietKhau";
            this.colCtChietKhau.DefaultCellStyle = dgvKieuTyLe;
            this.colCtChietKhau.FillWeight = 12;
            this.colCtChietKhau.HeaderText = "Chiết khấu";
            this.colCtChietKhau.Name = "colCtChietKhau";
            this.colCtChietKhau.ReadOnly = true;
            // colCtThanhTien
            this.colCtThanhTien.DataPropertyName = "ThanhTien";
            this.colCtThanhTien.DefaultCellStyle = dgvKieuSo;
            this.colCtThanhTien.FillWeight = 18;
            this.colCtThanhTien.HeaderText = "Thành tiền";
            this.colCtThanhTien.Name = "colCtThanhTien";
            this.colCtThanhTien.ReadOnly = true;
            // grpDieuKienKhach
            //
            this.grpDieuKienKhach.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpDieuKienKhach.Location = new System.Drawing.Point(8, 8);
            this.grpDieuKienKhach.Name = "grpDieuKienKhach";
            this.grpDieuKienKhach.Size = new System.Drawing.Size(952, 70);
            this.grpDieuKienKhach.TabIndex = 0;
            this.grpDieuKienKhach.TabStop = false;
            this.grpDieuKienKhach.Text = "Điều kiện tìm kiếm";
            this.grpDieuKienKhach.Controls.Add(this.lblTimMaTenKhach);
            this.grpDieuKienKhach.Controls.Add(this.txtTimMaTenKhach);
            this.grpDieuKienKhach.Controls.Add(this.lblTimSDT);
            this.grpDieuKienKhach.Controls.Add(this.txtTimSDT);
            // btnTimKhach
            //
            this.btnTimKhach.Location = new System.Drawing.Point(8, 88);
            this.btnTimKhach.Name = "btnTimKhach";
            this.btnTimKhach.Size = new System.Drawing.Size(100, 32);
            this.btnTimKhach.TabIndex = 1;
            this.btnTimKhach.Text = "Tìm kiếm";
            this.btnTimKhach.UseVisualStyleBackColor = true;
            this.btnTimKhach.Click += new System.EventHandler(this.btnTimKhach_Click);
            // btnLamMoiKhach
            //
            this.btnLamMoiKhach.Location = new System.Drawing.Point(116, 88);
            this.btnLamMoiKhach.Name = "btnLamMoiKhach";
            this.btnLamMoiKhach.Size = new System.Drawing.Size(100, 32);
            this.btnLamMoiKhach.TabIndex = 2;
            this.btnLamMoiKhach.Text = "Làm mới";
            this.btnLamMoiKhach.UseVisualStyleBackColor = true;
            this.btnLamMoiKhach.Click += new System.EventHandler(this.btnLamMoiKhach_Click);
            // lblKetQuaKhach
            //
            this.lblKetQuaKhach.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblKetQuaKhach.AutoSize = false;
            this.lblKetQuaKhach.Location = new System.Drawing.Point(660, 88);
            this.lblKetQuaKhach.Name = "lblKetQuaKhach";
            this.lblKetQuaKhach.Size = new System.Drawing.Size(300, 32);
            this.lblKetQuaKhach.TabIndex = 3;
            this.lblKetQuaKhach.Text = "Tìm thấy: 0 khách hàng";
            this.lblKetQuaKhach.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // dgvKetQuaKhach
            //
            this.dgvKetQuaKhach.AllowUserToAddRows = false;
            this.dgvKetQuaKhach.AllowUserToDeleteRows = false;
            this.dgvKetQuaKhach.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvKetQuaKhach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKetQuaKhach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQuaKhach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colKhMaKH,
                this.colKhTenKH,
                this.colKhSDT,
                this.colKhDiaChi,
                this.colKhEmail});
            this.dgvKetQuaKhach.Location = new System.Drawing.Point(8, 130);
            this.dgvKetQuaKhach.MultiSelect = false;
            this.dgvKetQuaKhach.Name = "dgvKetQuaKhach";
            this.dgvKetQuaKhach.ReadOnly = true;
            this.dgvKetQuaKhach.RowHeadersVisible = false;
            this.dgvKetQuaKhach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKetQuaKhach.Size = new System.Drawing.Size(952, 412);
            this.dgvKetQuaKhach.TabIndex = 4;
            // colKhMaKH
            this.colKhMaKH.DataPropertyName = "MaKH";
            this.colKhMaKH.FillWeight = 13;
            this.colKhMaKH.HeaderText = "Mã khách hàng";
            this.colKhMaKH.Name = "colKhMaKH";
            this.colKhMaKH.ReadOnly = true;
            // colKhTenKH
            this.colKhTenKH.DataPropertyName = "TenKH";
            this.colKhTenKH.FillWeight = 24;
            this.colKhTenKH.HeaderText = "Tên khách hàng";
            this.colKhTenKH.Name = "colKhTenKH";
            this.colKhTenKH.ReadOnly = true;
            // colKhSDT
            this.colKhSDT.DataPropertyName = "SDT";
            this.colKhSDT.FillWeight = 14;
            this.colKhSDT.HeaderText = "Số điện thoại";
            this.colKhSDT.Name = "colKhSDT";
            this.colKhSDT.ReadOnly = true;
            // colKhDiaChi
            this.colKhDiaChi.DataPropertyName = "DiaChi";
            this.colKhDiaChi.FillWeight = 28;
            this.colKhDiaChi.HeaderText = "Địa chỉ";
            this.colKhDiaChi.Name = "colKhDiaChi";
            this.colKhDiaChi.ReadOnly = true;
            // colKhEmail
            this.colKhEmail.DataPropertyName = "Email";
            this.colKhEmail.FillWeight = 21;
            this.colKhEmail.HeaderText = "Email";
            this.colKhEmail.Name = "colKhEmail";
            this.colKhEmail.ReadOnly = true;
            // tabHang
            //
            this.tabHang.Location = new System.Drawing.Point(4, 26);
            this.tabHang.Name = "tabHang";
            this.tabHang.Padding = new System.Windows.Forms.Padding(3);
            this.tabHang.Size = new System.Drawing.Size(968, 550);
            this.tabHang.TabIndex = 0;
            this.tabHang.Text = "Tìm hàng";
            this.tabHang.UseVisualStyleBackColor = true;
            this.tabHang.Controls.Add(this.grpDieuKienHang);
            this.tabHang.Controls.Add(this.btnTimHang);
            this.tabHang.Controls.Add(this.btnLamMoiHang);
            this.tabHang.Controls.Add(this.lblKetQuaHang);
            this.tabHang.Controls.Add(this.dgvKetQuaHang);
            // tabDonBan
            //
            this.tabDonBan.Location = new System.Drawing.Point(4, 26);
            this.tabDonBan.Name = "tabDonBan";
            this.tabDonBan.Padding = new System.Windows.Forms.Padding(3);
            this.tabDonBan.Size = new System.Drawing.Size(968, 550);
            this.tabDonBan.TabIndex = 1;
            this.tabDonBan.Text = "Tìm đơn bán";
            this.tabDonBan.UseVisualStyleBackColor = true;
            this.tabDonBan.Controls.Add(this.grpDieuKienDon);
            this.tabDonBan.Controls.Add(this.btnTimDon);
            this.tabDonBan.Controls.Add(this.btnLamMoiDon);
            this.tabDonBan.Controls.Add(this.lblKetQuaDon);
            this.tabDonBan.Controls.Add(this.dgvKetQuaDon);
            this.tabDonBan.Controls.Add(this.lblChiTietDon);
            this.tabDonBan.Controls.Add(this.dgvChiTietDon);
            // tabKhachHang
            //
            this.tabKhachHang.Location = new System.Drawing.Point(4, 26);
            this.tabKhachHang.Name = "tabKhachHang";
            this.tabKhachHang.Padding = new System.Windows.Forms.Padding(3);
            this.tabKhachHang.Size = new System.Drawing.Size(968, 550);
            this.tabKhachHang.TabIndex = 2;
            this.tabKhachHang.Text = "Tìm khách hàng";
            this.tabKhachHang.UseVisualStyleBackColor = true;
            this.tabKhachHang.Controls.Add(this.grpDieuKienKhach);
            this.tabKhachHang.Controls.Add(this.btnTimKhach);
            this.tabKhachHang.Controls.Add(this.btnLamMoiKhach);
            this.tabKhachHang.Controls.Add(this.lblKetQuaKhach);
            this.tabKhachHang.Controls.Add(this.dgvKetQuaKhach);
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDe.Location = new System.Drawing.Point(12, 8);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ TÌM KIẾM";
            // tabChinh
            //
            this.tabChinh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabChinh.Location = new System.Drawing.Point(12, 48);
            this.tabChinh.Name = "tabChinh";
            this.tabChinh.Size = new System.Drawing.Size(976, 580);
            this.tabChinh.TabIndex = 1;
            this.tabChinh.SelectedIndexChanged += new System.EventHandler(this.tabChinh_SelectedIndexChanged);
            this.tabChinh.Controls.Add(this.tabHang);
            this.tabChinh.Controls.Add(this.tabDonBan);
            this.tabChinh.Controls.Add(this.tabKhachHang);
            this.tabChinh.SelectedIndex = 0;
            // FrmTimKiem
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.tabChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1016, 679);
            this.Name = "FrmTimKiem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý tìm kiếm";
            this.Load += new System.EventHandler(this.FrmTimKiem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaKhach)).EndInit();
            this.tabChinh.ResumeLayout(false);
            this.tabHang.ResumeLayout(false);
            this.tabHang.PerformLayout();
            this.tabDonBan.ResumeLayout(false);
            this.tabDonBan.PerformLayout();
            this.tabKhachHang.ResumeLayout(false);
            this.tabKhachHang.PerformLayout();
            this.grpDieuKienHang.ResumeLayout(false);
            this.grpDieuKienHang.PerformLayout();
            this.grpDieuKienDon.ResumeLayout(false);
            this.grpDieuKienDon.PerformLayout();
            this.grpDieuKienKhach.ResumeLayout(false);
            this.grpDieuKienKhach.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TabControl tabChinh;
        private System.Windows.Forms.TabPage tabHang;
        private System.Windows.Forms.TabPage tabDonBan;
        private System.Windows.Forms.TabPage tabKhachHang;
        private System.Windows.Forms.GroupBox grpDieuKienHang;
        private System.Windows.Forms.Label lblTimMaTenHang;
        private System.Windows.Forms.TextBox txtTimMaTenHang;
        private System.Windows.Forms.Label lblTimLoaiHang;
        private System.Windows.Forms.ComboBox cboTimLoaiHang;
        private System.Windows.Forms.Label lblTimTrangThaiHang;
        private System.Windows.Forms.ComboBox cboTimTrangThaiHang;
        private System.Windows.Forms.Button btnTimHang;
        private System.Windows.Forms.Button btnLamMoiHang;
        private System.Windows.Forms.Label lblKetQuaHang;
        private System.Windows.Forms.DataGridView dgvKetQuaHang;
        private System.Windows.Forms.GroupBox grpDieuKienDon;
        private System.Windows.Forms.Label lblTimMaDon;
        private System.Windows.Forms.TextBox txtTimMaDon;
        private System.Windows.Forms.Label lblTimKhachDon;
        private System.Windows.Forms.TextBox txtTimKhachDon;
        private System.Windows.Forms.Label lblTimTrangThaiDon;
        private System.Windows.Forms.ComboBox cboTimTrangThaiDon;
        private System.Windows.Forms.Label lblTimLoaiDon;
        private System.Windows.Forms.ComboBox cboTimLoaiDon;
        private System.Windows.Forms.CheckBox chkLocNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnTimDon;
        private System.Windows.Forms.Button btnLamMoiDon;
        private System.Windows.Forms.Label lblKetQuaDon;
        private System.Windows.Forms.DataGridView dgvKetQuaDon;
        private System.Windows.Forms.Label lblChiTietDon;
        private System.Windows.Forms.DataGridView dgvChiTietDon;
        private System.Windows.Forms.GroupBox grpDieuKienKhach;
        private System.Windows.Forms.Label lblTimMaTenKhach;
        private System.Windows.Forms.TextBox txtTimMaTenKhach;
        private System.Windows.Forms.Label lblTimSDT;
        private System.Windows.Forms.TextBox txtTimSDT;
        private System.Windows.Forms.Button btnTimKhach;
        private System.Windows.Forms.Button btnLamMoiKhach;
        private System.Windows.Forms.Label lblKetQuaKhach;
        private System.Windows.Forms.DataGridView dgvKetQuaKhach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangMaHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangTenHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangTenLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangDVT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangGiaNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangSoLuongTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangThuongHieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonMaDB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonTenKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonNgayBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonLoaiDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonTongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtMaHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtTenHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtChietKhau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhMaKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhTenKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhEmail;
    }
}