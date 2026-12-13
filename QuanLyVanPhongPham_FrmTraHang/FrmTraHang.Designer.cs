namespace QuanLyVanPhongPham
{
    partial class FrmTraHang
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
            System.Windows.Forms.DataGridViewCellStyle dgvKieuNhap = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.tabChinh = new System.Windows.Forms.TabControl();
            this.tabLapPhieu = new System.Windows.Forms.TabPage();
            this.tabLichSu = new System.Windows.Forms.TabPage();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaPT = new System.Windows.Forms.Label();
            this.txtMaPT = new System.Windows.Forms.TextBox();
            this.lblDonBan = new System.Windows.Forms.Label();
            this.cboDonBan = new System.Windows.Forms.ComboBox();
            this.lblNgayTra = new System.Windows.Forms.Label();
            this.txtNgayTra = new System.Windows.Forms.TextBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.btnLapPhieu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblTongTienHoan = new System.Windows.Forms.Label();
            this.txtTongTienHoan = new System.Windows.Forms.TextBox();
            this.lblTimPhieu = new System.Windows.Forms.Label();
            this.txtTimPhieu = new System.Windows.Forms.TextBox();
            this.dgvPhieuTra = new System.Windows.Forms.DataGridView();
            this.lblChiTietPhieu = new System.Windows.Forms.Label();
            this.dgvChiTietPhieu = new System.Windows.Forms.DataGridView();
            this.colMaHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuongDaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuongDaTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuongTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGiaHoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLsMaPT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLsMaDB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLsTenKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLsNgayTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLsLyDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLsTongTienHoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtMaHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtTenHH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtDonGiaHoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuTra)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietPhieu)).BeginInit();
            this.tabChinh.SuspendLayout();
            this.tabLapPhieu.SuspendLayout();
            this.tabLichSu.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            this.SuspendLayout();
            dgvKieuSo.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dgvKieuSo.Format = "N0";
            dgvKieuSo.NullValue = null;
            dgvKieuNgay.Format = "dd/MM/yyyy HH:mm";
            dgvKieuNhap.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dgvKieuNhap.BackColor = System.Drawing.Color.LightYellow;
            dgvKieuNhap.SelectionBackColor = System.Drawing.Color.Gold;
            dgvKieuNhap.SelectionForeColor = System.Drawing.Color.Black;
            // lblMaPT
            //
            this.lblMaPT.AutoSize = true;
            this.lblMaPT.Location = new System.Drawing.Point(15, 31);
            this.lblMaPT.Name = "lblMaPT";
            this.lblMaPT.TabIndex = 0;
            this.lblMaPT.Text = "Mã phiếu trả";
            // txtMaPT
            //
            this.txtMaPT.Location = new System.Drawing.Point(103, 28);
            this.txtMaPT.Name = "txtMaPT";
            this.txtMaPT.ReadOnly = true;
            this.txtMaPT.Size = new System.Drawing.Size(180, 23);
            this.txtMaPT.TabIndex = 1;
            // lblDonBan
            //
            this.lblDonBan.AutoSize = true;
            this.lblDonBan.Location = new System.Drawing.Point(300, 31);
            this.lblDonBan.Name = "lblDonBan";
            this.lblDonBan.TabIndex = 2;
            this.lblDonBan.Text = "Đơn bán";
            // cboDonBan
            //
            this.cboDonBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDonBan.FormattingEnabled = true;
            this.cboDonBan.Location = new System.Drawing.Point(388, 28);
            this.cboDonBan.Name = "cboDonBan";
            this.cboDonBan.Size = new System.Drawing.Size(540, 23);
            this.cboDonBan.TabIndex = 3;
            this.cboDonBan.SelectedIndexChanged += new System.EventHandler(this.cboDonBan_SelectedIndexChanged);
            // lblNgayTra
            //
            this.lblNgayTra.AutoSize = true;
            this.lblNgayTra.Location = new System.Drawing.Point(15, 69);
            this.lblNgayTra.Name = "lblNgayTra";
            this.lblNgayTra.TabIndex = 4;
            this.lblNgayTra.Text = "Ngày trả";
            // txtNgayTra
            //
            this.txtNgayTra.Location = new System.Drawing.Point(103, 66);
            this.txtNgayTra.Name = "txtNgayTra";
            this.txtNgayTra.ReadOnly = true;
            this.txtNgayTra.Size = new System.Drawing.Size(180, 23);
            this.txtNgayTra.TabIndex = 5;
            // lblKhachHang
            //
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(300, 69);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.TabIndex = 6;
            this.lblKhachHang.Text = "Khách hàng";
            // txtKhachHang
            //
            this.txtKhachHang.Location = new System.Drawing.Point(388, 66);
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.ReadOnly = true;
            this.txtKhachHang.Size = new System.Drawing.Size(300, 23);
            this.txtKhachHang.TabIndex = 7;
            // lblLyDo
            //
            this.lblLyDo.AutoSize = true;
            this.lblLyDo.Location = new System.Drawing.Point(15, 107);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.TabIndex = 8;
            this.lblLyDo.Text = "Lý do trả";
            // txtLyDo
            //
            this.txtLyDo.Location = new System.Drawing.Point(103, 104);
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Size = new System.Drawing.Size(825, 23);
            this.txtLyDo.TabIndex = 9;
            // dgvChiTiet
            //
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaHH,
                this.colTenHH,
                this.colSoLuongDaBan,
                this.colSoLuongDaTra,
                this.colConLai,
                this.colSoLuongTra,
                this.colDonGiaHoan,
                this.colThanhTien});
            this.dgvChiTiet.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvChiTiet.Location = new System.Drawing.Point(10, 22);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.Size = new System.Drawing.Size(932, 296);
            this.dgvChiTiet.TabIndex = 0;
            this.dgvChiTiet.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTiet_CellEndEdit);
            this.dgvChiTiet.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvChiTiet_DataError);
            this.dgvChiTiet.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvChiTiet_EditingControlShowing);
            // colMaHH
            this.colMaHH.DataPropertyName = "MaHH";
            this.colMaHH.FillWeight = 12;
            this.colMaHH.HeaderText = "Mã hàng";
            this.colMaHH.Name = "colMaHH";
            this.colMaHH.ReadOnly = true;
            // colTenHH
            this.colTenHH.DataPropertyName = "TenHH";
            this.colTenHH.FillWeight = 26;
            this.colTenHH.HeaderText = "Tên hàng";
            this.colTenHH.Name = "colTenHH";
            this.colTenHH.ReadOnly = true;
            // colSoLuongDaBan
            this.colSoLuongDaBan.DataPropertyName = "SoLuongDaBan";
            this.colSoLuongDaBan.DefaultCellStyle = dgvKieuSo;
            this.colSoLuongDaBan.FillWeight = 10;
            this.colSoLuongDaBan.HeaderText = "Đã bán";
            this.colSoLuongDaBan.Name = "colSoLuongDaBan";
            this.colSoLuongDaBan.ReadOnly = true;
            // colSoLuongDaTra
            this.colSoLuongDaTra.DataPropertyName = "SoLuongDaTra";
            this.colSoLuongDaTra.DefaultCellStyle = dgvKieuSo;
            this.colSoLuongDaTra.FillWeight = 12;
            this.colSoLuongDaTra.HeaderText = "Đã trả trước";
            this.colSoLuongDaTra.Name = "colSoLuongDaTra";
            this.colSoLuongDaTra.ReadOnly = true;
            // colConLai
            this.colConLai.DataPropertyName = "ConLai";
            this.colConLai.DefaultCellStyle = dgvKieuSo;
            this.colConLai.FillWeight = 11;
            this.colConLai.HeaderText = "Có thể trả";
            this.colConLai.Name = "colConLai";
            this.colConLai.ReadOnly = true;
            // colSoLuongTra
            this.colSoLuongTra.DataPropertyName = "SoLuongTra";
            this.colSoLuongTra.DefaultCellStyle = dgvKieuNhap;
            this.colSoLuongTra.FillWeight = 12;
            this.colSoLuongTra.HeaderText = "Số lượng trả";
            this.colSoLuongTra.Name = "colSoLuongTra";
            // colDonGiaHoan
            this.colDonGiaHoan.DataPropertyName = "DonGiaHoan";
            this.colDonGiaHoan.DefaultCellStyle = dgvKieuSo;
            this.colDonGiaHoan.FillWeight = 13;
            this.colDonGiaHoan.HeaderText = "Đơn giá hoàn";
            this.colDonGiaHoan.Name = "colDonGiaHoan";
            this.colDonGiaHoan.ReadOnly = true;
            // colThanhTien
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.DefaultCellStyle = dgvKieuSo;
            this.colThanhTien.FillWeight = 14;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // grpThongTin
            //
            this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpThongTin.Location = new System.Drawing.Point(8, 8);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(952, 138);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin phiếu trả";
            this.grpThongTin.Controls.Add(this.lblMaPT);
            this.grpThongTin.Controls.Add(this.txtMaPT);
            this.grpThongTin.Controls.Add(this.lblDonBan);
            this.grpThongTin.Controls.Add(this.cboDonBan);
            this.grpThongTin.Controls.Add(this.lblNgayTra);
            this.grpThongTin.Controls.Add(this.txtNgayTra);
            this.grpThongTin.Controls.Add(this.lblKhachHang);
            this.grpThongTin.Controls.Add(this.txtKhachHang);
            this.grpThongTin.Controls.Add(this.lblLyDo);
            this.grpThongTin.Controls.Add(this.txtLyDo);
            // grpChiTiet
            //
            this.grpChiTiet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpChiTiet.Location = new System.Drawing.Point(8, 154);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(952, 328);
            this.grpChiTiet.TabIndex = 1;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết hàng trả (nhập số lượng trả ở cột màu vàng)";
            this.grpChiTiet.Controls.Add(this.dgvChiTiet);
            // btnLapPhieu
            //
            this.btnLapPhieu.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnLapPhieu.Location = new System.Drawing.Point(8, 492);
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Size = new System.Drawing.Size(120, 32);
            this.btnLapPhieu.TabIndex = 2;
            this.btnLapPhieu.Text = "Lập phiếu trả";
            this.btnLapPhieu.UseVisualStyleBackColor = true;
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // btnLamMoi
            //
            this.btnLamMoi.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnLamMoi.Location = new System.Drawing.Point(136, 492);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 32);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // lblTongTienHoan
            //
            this.lblTongTienHoan.AutoSize = true;
            this.lblTongTienHoan.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.lblTongTienHoan.Location = new System.Drawing.Point(590, 500);
            this.lblTongTienHoan.Name = "lblTongTienHoan";
            this.lblTongTienHoan.TabIndex = 4;
            this.lblTongTienHoan.Text = "Tổng tiền hoàn (đ):";
            // txtTongTienHoan
            //
            this.txtTongTienHoan.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.txtTongTienHoan.Location = new System.Drawing.Point(720, 497);
            this.txtTongTienHoan.Name = "txtTongTienHoan";
            this.txtTongTienHoan.ReadOnly = true;
            this.txtTongTienHoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTongTienHoan.Size = new System.Drawing.Size(240, 23);
            this.txtTongTienHoan.TabIndex = 5;
            // lblTimPhieu
            //
            this.lblTimPhieu.AutoSize = true;
            this.lblTimPhieu.Location = new System.Drawing.Point(8, 14);
            this.lblTimPhieu.Name = "lblTimPhieu";
            this.lblTimPhieu.TabIndex = 0;
            this.lblTimPhieu.Text = "Tìm phiếu trả:";
            // txtTimPhieu
            //
            this.txtTimPhieu.Location = new System.Drawing.Point(110, 11);
            this.txtTimPhieu.Name = "txtTimPhieu";
            this.txtTimPhieu.Size = new System.Drawing.Size(250, 23);
            this.txtTimPhieu.TabIndex = 1;
            this.txtTimPhieu.TextChanged += new System.EventHandler(this.txtTimPhieu_TextChanged);
            // dgvPhieuTra
            //
            this.dgvPhieuTra.AllowUserToAddRows = false;
            this.dgvPhieuTra.AllowUserToDeleteRows = false;
            this.dgvPhieuTra.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvPhieuTra.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuTra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuTra.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colLsMaPT,
                this.colLsMaDB,
                this.colLsTenKH,
                this.colLsNgayTra,
                this.colLsLyDo,
                this.colLsTongTienHoan});
            this.dgvPhieuTra.Location = new System.Drawing.Point(8, 44);
            this.dgvPhieuTra.MultiSelect = false;
            this.dgvPhieuTra.Name = "dgvPhieuTra";
            this.dgvPhieuTra.ReadOnly = true;
            this.dgvPhieuTra.RowHeadersVisible = false;
            this.dgvPhieuTra.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuTra.Size = new System.Drawing.Size(952, 230);
            this.dgvPhieuTra.TabIndex = 3;
            this.dgvPhieuTra.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuTra_CellClick);
            // colLsMaPT
            this.colLsMaPT.DataPropertyName = "MaPT";
            this.colLsMaPT.FillWeight = 10;
            this.colLsMaPT.HeaderText = "Mã phiếu";
            this.colLsMaPT.Name = "colLsMaPT";
            this.colLsMaPT.ReadOnly = true;
            // colLsMaDB
            this.colLsMaDB.DataPropertyName = "MaDB";
            this.colLsMaDB.FillWeight = 11;
            this.colLsMaDB.HeaderText = "Mã đơn bán";
            this.colLsMaDB.Name = "colLsMaDB";
            this.colLsMaDB.ReadOnly = true;
            // colLsTenKH
            this.colLsTenKH.DataPropertyName = "TenKH";
            this.colLsTenKH.FillWeight = 20;
            this.colLsTenKH.HeaderText = "Khách hàng";
            this.colLsTenKH.Name = "colLsTenKH";
            this.colLsTenKH.ReadOnly = true;
            // colLsNgayTra
            this.colLsNgayTra.DataPropertyName = "NgayTra";
            this.colLsNgayTra.DefaultCellStyle = dgvKieuNgay;
            this.colLsNgayTra.FillWeight = 15;
            this.colLsNgayTra.HeaderText = "Ngày trả";
            this.colLsNgayTra.Name = "colLsNgayTra";
            this.colLsNgayTra.ReadOnly = true;
            // colLsLyDo
            this.colLsLyDo.DataPropertyName = "LyDo";
            this.colLsLyDo.FillWeight = 28;
            this.colLsLyDo.HeaderText = "Lý do";
            this.colLsLyDo.Name = "colLsLyDo";
            this.colLsLyDo.ReadOnly = true;
            // colLsTongTienHoan
            this.colLsTongTienHoan.DataPropertyName = "TongTienHoan";
            this.colLsTongTienHoan.DefaultCellStyle = dgvKieuSo;
            this.colLsTongTienHoan.FillWeight = 16;
            this.colLsTongTienHoan.HeaderText = "Tổng tiền hoàn";
            this.colLsTongTienHoan.Name = "colLsTongTienHoan";
            this.colLsTongTienHoan.ReadOnly = true;
            // lblChiTietPhieu
            //
            this.lblChiTietPhieu.AutoSize = true;
            this.lblChiTietPhieu.Location = new System.Drawing.Point(8, 284);
            this.lblChiTietPhieu.Name = "lblChiTietPhieu";
            this.lblChiTietPhieu.TabIndex = 2;
            this.lblChiTietPhieu.Text = "Chi tiết phiếu trả đã chọn:";
            // dgvChiTietPhieu
            //
            this.dgvChiTietPhieu.AllowUserToAddRows = false;
            this.dgvChiTietPhieu.AllowUserToDeleteRows = false;
            this.dgvChiTietPhieu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvChiTietPhieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietPhieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietPhieu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCtMaHH,
                this.colCtTenHH,
                this.colCtSoLuong,
                this.colCtDonGiaHoan,
                this.colCtThanhTien});
            this.dgvChiTietPhieu.Location = new System.Drawing.Point(8, 306);
            this.dgvChiTietPhieu.MultiSelect = false;
            this.dgvChiTietPhieu.Name = "dgvChiTietPhieu";
            this.dgvChiTietPhieu.ReadOnly = true;
            this.dgvChiTietPhieu.RowHeadersVisible = false;
            this.dgvChiTietPhieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietPhieu.Size = new System.Drawing.Size(952, 236);
            this.dgvChiTietPhieu.TabIndex = 4;
            // colCtMaHH
            this.colCtMaHH.DataPropertyName = "MaHH";
            this.colCtMaHH.FillWeight = 14;
            this.colCtMaHH.HeaderText = "Mã hàng";
            this.colCtMaHH.Name = "colCtMaHH";
            this.colCtMaHH.ReadOnly = true;
            // colCtTenHH
            this.colCtTenHH.DataPropertyName = "TenHH";
            this.colCtTenHH.FillWeight = 34;
            this.colCtTenHH.HeaderText = "Tên hàng";
            this.colCtTenHH.Name = "colCtTenHH";
            this.colCtTenHH.ReadOnly = true;
            // colCtSoLuong
            this.colCtSoLuong.DataPropertyName = "SoLuong";
            this.colCtSoLuong.DefaultCellStyle = dgvKieuSo;
            this.colCtSoLuong.FillWeight = 14;
            this.colCtSoLuong.HeaderText = "Số lượng trả";
            this.colCtSoLuong.Name = "colCtSoLuong";
            this.colCtSoLuong.ReadOnly = true;
            // colCtDonGiaHoan
            this.colCtDonGiaHoan.DataPropertyName = "DonGiaHoan";
            this.colCtDonGiaHoan.DefaultCellStyle = dgvKieuSo;
            this.colCtDonGiaHoan.FillWeight = 18;
            this.colCtDonGiaHoan.HeaderText = "Đơn giá hoàn";
            this.colCtDonGiaHoan.Name = "colCtDonGiaHoan";
            this.colCtDonGiaHoan.ReadOnly = true;
            // colCtThanhTien
            this.colCtThanhTien.DataPropertyName = "ThanhTien";
            this.colCtThanhTien.DefaultCellStyle = dgvKieuSo;
            this.colCtThanhTien.FillWeight = 20;
            this.colCtThanhTien.HeaderText = "Thành tiền";
            this.colCtThanhTien.Name = "colCtThanhTien";
            this.colCtThanhTien.ReadOnly = true;
            // tabLapPhieu
            //
            this.tabLapPhieu.Location = new System.Drawing.Point(4, 26);
            this.tabLapPhieu.Name = "tabLapPhieu";
            this.tabLapPhieu.Padding = new System.Windows.Forms.Padding(3);
            this.tabLapPhieu.Size = new System.Drawing.Size(968, 550);
            this.tabLapPhieu.TabIndex = 0;
            this.tabLapPhieu.Text = "Lập phiếu trả";
            this.tabLapPhieu.UseVisualStyleBackColor = true;
            this.tabLapPhieu.Controls.Add(this.grpThongTin);
            this.tabLapPhieu.Controls.Add(this.grpChiTiet);
            this.tabLapPhieu.Controls.Add(this.btnLapPhieu);
            this.tabLapPhieu.Controls.Add(this.btnLamMoi);
            this.tabLapPhieu.Controls.Add(this.lblTongTienHoan);
            this.tabLapPhieu.Controls.Add(this.txtTongTienHoan);
            // tabLichSu
            //
            this.tabLichSu.Location = new System.Drawing.Point(4, 26);
            this.tabLichSu.Name = "tabLichSu";
            this.tabLichSu.Padding = new System.Windows.Forms.Padding(3);
            this.tabLichSu.Size = new System.Drawing.Size(968, 550);
            this.tabLichSu.TabIndex = 1;
            this.tabLichSu.Text = "Lịch sử phiếu trả";
            this.tabLichSu.UseVisualStyleBackColor = true;
            this.tabLichSu.Controls.Add(this.lblTimPhieu);
            this.tabLichSu.Controls.Add(this.txtTimPhieu);
            this.tabLichSu.Controls.Add(this.dgvPhieuTra);
            this.tabLichSu.Controls.Add(this.lblChiTietPhieu);
            this.tabLichSu.Controls.Add(this.dgvChiTietPhieu);
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDe.Location = new System.Drawing.Point(12, 8);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ TRẢ HÀNG";
            // tabChinh
            //
            this.tabChinh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabChinh.Location = new System.Drawing.Point(12, 48);
            this.tabChinh.Name = "tabChinh";
            this.tabChinh.Size = new System.Drawing.Size(976, 580);
            this.tabChinh.TabIndex = 1;
            this.tabChinh.SelectedIndexChanged += new System.EventHandler(this.tabChinh_SelectedIndexChanged);
            this.tabChinh.Controls.Add(this.tabLapPhieu);
            this.tabChinh.Controls.Add(this.tabLichSu);
            this.tabChinh.SelectedIndex = 0;
            // FrmTraHang
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.tabChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1016, 679);
            this.Name = "FrmTraHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý trả hàng";
            this.Load += new System.EventHandler(this.FrmTraHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuTra)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietPhieu)).EndInit();
            this.tabChinh.ResumeLayout(false);
            this.tabLapPhieu.ResumeLayout(false);
            this.tabLapPhieu.PerformLayout();
            this.tabLichSu.ResumeLayout(false);
            this.tabLichSu.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TabControl tabChinh;
        private System.Windows.Forms.TabPage tabLapPhieu;
        private System.Windows.Forms.TabPage tabLichSu;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaPT;
        private System.Windows.Forms.TextBox txtMaPT;
        private System.Windows.Forms.Label lblDonBan;
        private System.Windows.Forms.ComboBox cboDonBan;
        private System.Windows.Forms.Label lblNgayTra;
        private System.Windows.Forms.TextBox txtNgayTra;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTongTienHoan;
        private System.Windows.Forms.TextBox txtTongTienHoan;
        private System.Windows.Forms.Label lblTimPhieu;
        private System.Windows.Forms.TextBox txtTimPhieu;
        private System.Windows.Forms.DataGridView dgvPhieuTra;
        private System.Windows.Forms.Label lblChiTietPhieu;
        private System.Windows.Forms.DataGridView dgvChiTietPhieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongDaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongDaTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConLai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGiaHoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLsMaPT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLsMaDB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLsTenKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLsNgayTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLsLyDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLsTongTienHoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtMaHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtTenHH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtDonGiaHoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtThanhTien;
    }
}