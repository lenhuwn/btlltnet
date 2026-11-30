namespace QuanLyVanPhongPham
{
    partial class FrmHang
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocLoaiHang = new System.Windows.Forms.Label();
            this.cboLocLoaiHang = new System.Windows.Forms.ComboBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaHH = new System.Windows.Forms.Label();
            this.txtMaHH = new System.Windows.Forms.TextBox();
            this.lblTenHH = new System.Windows.Forms.Label();
            this.txtTenHH = new System.Windows.Forms.TextBox();
            this.lblLoaiHang = new System.Windows.Forms.Label();
            this.cboLoaiHang = new System.Windows.Forms.ComboBox();
            this.lblDVT = new System.Windows.Forms.Label();
            this.cboDVT = new System.Windows.Forms.ComboBox();
            this.lblGiaNhap = new System.Windows.Forms.Label();
            this.txtGiaNhap = new System.Windows.Forms.TextBox();
            this.lblGiaBan = new System.Windows.Forms.Label();
            this.txtGiaBan = new System.Windows.Forms.TextBox();
            this.lblSoLuongTon = new System.Windows.Forms.Label();
            this.txtSoLuongTon = new System.Windows.Forms.TextBox();
            this.lblThuongHieu = new System.Windows.Forms.Label();
            this.txtThuongHieu = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnThemMoi = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvHang = new System.Windows.Forms.DataGridView();
            this.colMaHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiaNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuongTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThuongHieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHang)).BeginInit();
            this.grpThongTin.SuspendLayout();
            this.SuspendLayout();
            // lblMaHH
            //
            this.lblMaHH.AutoSize = true;
            this.lblMaHH.Location = new System.Drawing.Point(15, 31);
            this.lblMaHH.Name = "lblMaHH";
            this.lblMaHH.TabIndex = 0;
            this.lblMaHH.Text = "Mã hàng";
            // txtMaHH
            //
            this.txtMaHH.Location = new System.Drawing.Point(103, 28);
            this.txtMaHH.Name = "txtMaHH";
            this.txtMaHH.Size = new System.Drawing.Size(180, 23);
            this.txtMaHH.TabIndex = 1;
            // lblTenHH
            //
            this.lblTenHH.AutoSize = true;
            this.lblTenHH.Location = new System.Drawing.Point(300, 31);
            this.lblTenHH.Name = "lblTenHH";
            this.lblTenHH.TabIndex = 2;
            this.lblTenHH.Text = "Tên hàng";
            // txtTenHH
            //
            this.txtTenHH.Location = new System.Drawing.Point(388, 28);
            this.txtTenHH.Name = "txtTenHH";
            this.txtTenHH.Size = new System.Drawing.Size(180, 23);
            this.txtTenHH.TabIndex = 3;
            // lblLoaiHang
            //
            this.lblLoaiHang.AutoSize = true;
            this.lblLoaiHang.Location = new System.Drawing.Point(585, 31);
            this.lblLoaiHang.Name = "lblLoaiHang";
            this.lblLoaiHang.TabIndex = 4;
            this.lblLoaiHang.Text = "Loại hàng";
            // cboLoaiHang
            //
            this.cboLoaiHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiHang.FormattingEnabled = true;
            this.cboLoaiHang.Location = new System.Drawing.Point(673, 28);
            this.cboLoaiHang.Name = "cboLoaiHang";
            this.cboLoaiHang.Size = new System.Drawing.Size(180, 23);
            this.cboLoaiHang.TabIndex = 5;
            // lblDVT
            //
            this.lblDVT.AutoSize = true;
            this.lblDVT.Location = new System.Drawing.Point(15, 71);
            this.lblDVT.Name = "lblDVT";
            this.lblDVT.TabIndex = 6;
            this.lblDVT.Text = "Đơn vị tính";
            // cboDVT
            //
            this.cboDVT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboDVT.FormattingEnabled = true;
            this.cboDVT.Items.AddRange(new object[] { "Cái", "Cây", "Chiếc", "Hộp", "Quyển", "Ram", "Cuộn", "Bộ", "Thùng" });
            this.cboDVT.Location = new System.Drawing.Point(103, 68);
            this.cboDVT.Name = "cboDVT";
            this.cboDVT.Size = new System.Drawing.Size(180, 23);
            this.cboDVT.TabIndex = 7;
            // lblGiaNhap
            //
            this.lblGiaNhap.AutoSize = true;
            this.lblGiaNhap.Location = new System.Drawing.Point(300, 71);
            this.lblGiaNhap.Name = "lblGiaNhap";
            this.lblGiaNhap.TabIndex = 8;
            this.lblGiaNhap.Text = "Giá nhập";
            // txtGiaNhap
            //
            this.txtGiaNhap.Location = new System.Drawing.Point(388, 68);
            this.txtGiaNhap.Name = "txtGiaNhap";
            this.txtGiaNhap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGiaNhap.Size = new System.Drawing.Size(180, 23);
            this.txtGiaNhap.TabIndex = 9;
            this.txtGiaNhap.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGia_KeyPress);
            // lblGiaBan
            //
            this.lblGiaBan.AutoSize = true;
            this.lblGiaBan.Location = new System.Drawing.Point(585, 71);
            this.lblGiaBan.Name = "lblGiaBan";
            this.lblGiaBan.TabIndex = 10;
            this.lblGiaBan.Text = "Giá bán";
            // txtGiaBan
            //
            this.txtGiaBan.Location = new System.Drawing.Point(673, 68);
            this.txtGiaBan.Name = "txtGiaBan";
            this.txtGiaBan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGiaBan.Size = new System.Drawing.Size(180, 23);
            this.txtGiaBan.TabIndex = 11;
            this.txtGiaBan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGia_KeyPress);
            // lblSoLuongTon
            //
            this.lblSoLuongTon.AutoSize = true;
            this.lblSoLuongTon.Location = new System.Drawing.Point(15, 111);
            this.lblSoLuongTon.Name = "lblSoLuongTon";
            this.lblSoLuongTon.TabIndex = 12;
            this.lblSoLuongTon.Text = "Số lượng tồn";
            // txtSoLuongTon
            //
            this.txtSoLuongTon.Location = new System.Drawing.Point(103, 108);
            this.txtSoLuongTon.Name = "txtSoLuongTon";
            this.txtSoLuongTon.ReadOnly = true;
            this.txtSoLuongTon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSoLuongTon.Size = new System.Drawing.Size(180, 23);
            this.txtSoLuongTon.TabIndex = 13;
            // lblThuongHieu
            //
            this.lblThuongHieu.AutoSize = true;
            this.lblThuongHieu.Location = new System.Drawing.Point(300, 111);
            this.lblThuongHieu.Name = "lblThuongHieu";
            this.lblThuongHieu.TabIndex = 14;
            this.lblThuongHieu.Text = "Thương hiệu";
            // txtThuongHieu
            //
            this.txtThuongHieu.Location = new System.Drawing.Point(388, 108);
            this.txtThuongHieu.Name = "txtThuongHieu";
            this.txtThuongHieu.Size = new System.Drawing.Size(180, 23);
            this.txtThuongHieu.TabIndex = 15;
            // lblTrangThai
            //
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(585, 111);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TabIndex = 16;
            this.lblTrangThai.Text = "Trạng thái";
            // cboTrangThai
            //
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] { "Đang kinh doanh", "Ngừng kinh doanh" });
            this.cboTrangThai.Location = new System.Drawing.Point(673, 108);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(180, 23);
            this.cboTrangThai.SelectedIndex = 0;
            this.cboTrangThai.TabIndex = 17;
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDe.Location = new System.Drawing.Point(12, 8);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ HÀNG HÓA";
            // lblTimKiem
            //
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(12, 52);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 1;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // txtTimKiem
            //
            this.txtTimKiem.Location = new System.Drawing.Point(80, 49);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(200, 23);
            this.txtTimKiem.TabIndex = 2;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // lblLocLoaiHang
            //
            this.lblLocLoaiHang.AutoSize = true;
            this.lblLocLoaiHang.Location = new System.Drawing.Point(300, 52);
            this.lblLocLoaiHang.Name = "lblLocLoaiHang";
            this.lblLocLoaiHang.TabIndex = 3;
            this.lblLocLoaiHang.Text = "Loại hàng:";
            // cboLocLoaiHang
            //
            this.cboLocLoaiHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLoaiHang.FormattingEnabled = true;
            this.cboLocLoaiHang.Items.AddRange(new object[] { "Tất cả" });
            this.cboLocLoaiHang.Location = new System.Drawing.Point(368, 49);
            this.cboLocLoaiHang.Name = "cboLocLoaiHang";
            this.cboLocLoaiHang.Size = new System.Drawing.Size(150, 23);
            this.cboLocLoaiHang.SelectedIndex = 0;
            this.cboLocLoaiHang.TabIndex = 4;
            this.cboLocLoaiHang.SelectedIndexChanged += new System.EventHandler(this.BoLoc_SelectedIndexChanged);
            // lblLocTrangThai
            //
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Location = new System.Drawing.Point(540, 52);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.TabIndex = 5;
            this.lblLocTrangThai.Text = "Trạng thái:";
            // cboLocTrangThai
            //
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang kinh doanh", "Ngừng kinh doanh" });
            this.cboLocTrangThai.Location = new System.Drawing.Point(612, 49);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(150, 23);
            this.cboLocTrangThai.SelectedIndex = 0;
            this.cboLocTrangThai.TabIndex = 6;
            this.cboLocTrangThai.SelectedIndexChanged += new System.EventHandler(this.BoLoc_SelectedIndexChanged);
            // grpThongTin
            //
            this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpThongTin.Location = new System.Drawing.Point(12, 86);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(876, 152);
            this.grpThongTin.TabIndex = 7;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin hàng hóa";
            this.grpThongTin.Controls.Add(this.lblMaHH);
            this.grpThongTin.Controls.Add(this.txtMaHH);
            this.grpThongTin.Controls.Add(this.lblTenHH);
            this.grpThongTin.Controls.Add(this.txtTenHH);
            this.grpThongTin.Controls.Add(this.lblLoaiHang);
            this.grpThongTin.Controls.Add(this.cboLoaiHang);
            this.grpThongTin.Controls.Add(this.lblDVT);
            this.grpThongTin.Controls.Add(this.cboDVT);
            this.grpThongTin.Controls.Add(this.lblGiaNhap);
            this.grpThongTin.Controls.Add(this.txtGiaNhap);
            this.grpThongTin.Controls.Add(this.lblGiaBan);
            this.grpThongTin.Controls.Add(this.txtGiaBan);
            this.grpThongTin.Controls.Add(this.lblSoLuongTon);
            this.grpThongTin.Controls.Add(this.txtSoLuongTon);
            this.grpThongTin.Controls.Add(this.lblThuongHieu);
            this.grpThongTin.Controls.Add(this.txtThuongHieu);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.cboTrangThai);
            // btnThemMoi
            //
            this.btnThemMoi.Location = new System.Drawing.Point(12, 248);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(100, 32);
            this.btnThemMoi.TabIndex = 8;
            this.btnThemMoi.Text = "Thêm mới";
            this.btnThemMoi.UseVisualStyleBackColor = true;
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            // btnSua
            //
            this.btnSua.Location = new System.Drawing.Point(120, 248);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 32);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // btnXoa
            //
            this.btnXoa.Location = new System.Drawing.Point(228, 248);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 32);
            this.btnXoa.TabIndex = 10;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // btnLamMoi
            //
            this.btnLamMoi.Location = new System.Drawing.Point(336, 248);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 32);
            this.btnLamMoi.TabIndex = 11;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // dgvHang
            //
            dgvKieuSo.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dgvKieuSo.Format = "N0";
            dgvKieuSo.NullValue = null;
            this.dgvHang.AllowUserToAddRows = false;
            this.dgvHang.AllowUserToDeleteRows = false;
            this.dgvHang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaHH,
                this.colTenHH,
                this.colMaLoai,
                this.colLoaiHang,
                this.colDVT,
                this.colGiaNhap,
                this.colGiaBan,
                this.colSoLuongTon,
                this.colThuongHieu,
                this.colTrangThai});
            this.dgvHang.Location = new System.Drawing.Point(12, 290);
            this.dgvHang.MultiSelect = false;
            this.dgvHang.Name = "dgvHang";
            this.dgvHang.ReadOnly = true;
            this.dgvHang.RowHeadersVisible = false;
            this.dgvHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHang.Size = new System.Drawing.Size(876, 258);
            this.dgvHang.TabIndex = 12;
            this.dgvHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHang_CellClick);
            // colMaHH
            this.colMaHH.DataPropertyName = "MaHH";
            this.colMaHH.FillWeight = 70;
            this.colMaHH.HeaderText = "Mã hàng";
            this.colMaHH.Name = "colMaHH";
            this.colMaHH.ReadOnly = true;
            // colTenHH
            this.colTenHH.DataPropertyName = "TenHH";
            this.colTenHH.FillWeight = 160;
            this.colTenHH.HeaderText = "Tên hàng";
            this.colTenHH.Name = "colTenHH";
            this.colTenHH.ReadOnly = true;
            // colMaLoai
            this.colMaLoai.DataPropertyName = "MaLoai";
            this.colMaLoai.FillWeight = 70;
            this.colMaLoai.HeaderText = "Mã loại";
            this.colMaLoai.Name = "colMaLoai";
            this.colMaLoai.ReadOnly = true;
            this.colMaLoai.Visible = false;
            // colLoaiHang
            this.colLoaiHang.DataPropertyName = "TenLoai";
            this.colLoaiHang.FillWeight = 100;
            this.colLoaiHang.HeaderText = "Loại hàng";
            this.colLoaiHang.Name = "colLoaiHang";
            this.colLoaiHang.ReadOnly = true;
            // colDVT
            this.colDVT.DataPropertyName = "DVT";
            this.colDVT.FillWeight = 60;
            this.colDVT.HeaderText = "ĐVT";
            this.colDVT.Name = "colDVT";
            this.colDVT.ReadOnly = true;
            // colGiaNhap
            this.colGiaNhap.DataPropertyName = "GiaNhap";
            this.colGiaNhap.DefaultCellStyle = dgvKieuSo;
            this.colGiaNhap.FillWeight = 80;
            this.colGiaNhap.HeaderText = "Giá nhập";
            this.colGiaNhap.Name = "colGiaNhap";
            this.colGiaNhap.ReadOnly = true;
            // colGiaBan
            this.colGiaBan.DataPropertyName = "GiaBan";
            this.colGiaBan.DefaultCellStyle = dgvKieuSo;
            this.colGiaBan.FillWeight = 80;
            this.colGiaBan.HeaderText = "Giá bán";
            this.colGiaBan.Name = "colGiaBan";
            this.colGiaBan.ReadOnly = true;
            // colSoLuongTon
            this.colSoLuongTon.DataPropertyName = "SoLuongTon";
            this.colSoLuongTon.DefaultCellStyle = dgvKieuSo;
            this.colSoLuongTon.FillWeight = 60;
            this.colSoLuongTon.HeaderText = "Tồn";
            this.colSoLuongTon.Name = "colSoLuongTon";
            this.colSoLuongTon.ReadOnly = true;
            // colThuongHieu
            this.colThuongHieu.DataPropertyName = "ThuongHieu";
            this.colThuongHieu.FillWeight = 100;
            this.colThuongHieu.HeaderText = "Thương hiệu";
            this.colThuongHieu.Name = "colThuongHieu";
            this.colThuongHieu.ReadOnly = true;
            // colTrangThai
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.FillWeight = 110;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // FrmHang
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTimKiem);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.lblLocLoaiHang);
            this.Controls.Add(this.cboLocLoaiHang);
            this.Controls.Add(this.lblLocTrangThai);
            this.Controls.Add(this.cboLocTrangThai);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.btnThemMoi);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.dgvHang);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(916, 599);
            this.Name = "FrmHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý hàng hóa";
            this.Load += new System.EventHandler(this.FrmHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHang)).EndInit();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocLoaiHang;
        private System.Windows.Forms.ComboBox cboLocLoaiHang;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaHH;
        private System.Windows.Forms.TextBox txtMaHH;
        private System.Windows.Forms.Label lblTenHH;
        private System.Windows.Forms.TextBox txtTenHH;
        private System.Windows.Forms.Label lblLoaiHang;
        private System.Windows.Forms.ComboBox cboLoaiHang;
        private System.Windows.Forms.Label lblDVT;
        private System.Windows.Forms.ComboBox cboDVT;
        private System.Windows.Forms.Label lblGiaNhap;
        private System.Windows.Forms.TextBox txtGiaNhap;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.Label lblSoLuongTon;
        private System.Windows.Forms.TextBox txtSoLuongTon;
        private System.Windows.Forms.Label lblThuongHieu;
        private System.Windows.Forms.TextBox txtThuongHieu;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDVT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThuongHieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
    }
}