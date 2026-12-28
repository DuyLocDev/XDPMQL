namespace QuanLyKhoVPP
{
    partial class SanPhamPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnlNhap = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTim = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.lblMaSanPham = new System.Windows.Forms.Label();
            this.txtMaSanPham = new System.Windows.Forms.TextBox();
            this.lblTenSanPham = new System.Windows.Forms.Label();
            this.txtTenSanPham = new System.Windows.Forms.TextBox();
            this.lblMaDanhMuc = new System.Windows.Forms.Label();
            this.cboMaDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.txtDonViTinh = new System.Windows.Forms.TextBox();
            this.lblSoLuongTon = new System.Windows.Forms.Label();
            this.numSoLuongTon = new System.Windows.Forms.NumericUpDown();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.pnlNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // dgv
            this.dgv.Name = "dgv";
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.MultiSelect = false;
            this.dgv.RowHeadersVisible = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv_DataBindingComplete);
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlNhap
            this.pnlNhap.Controls.Add(this.lblMaSanPham);
            this.pnlNhap.Controls.Add(this.txtMaSanPham);
            this.pnlNhap.Controls.Add(this.lblTenSanPham);
            this.pnlNhap.Controls.Add(this.txtTenSanPham);
            this.pnlNhap.Controls.Add(this.lblMaDanhMuc);
            this.pnlNhap.Controls.Add(this.cboMaDanhMuc);
            this.pnlNhap.Controls.Add(this.lblDonViTinh);
            this.pnlNhap.Controls.Add(this.txtDonViTinh);
            this.pnlNhap.Controls.Add(this.lblSoLuongTon);
            this.pnlNhap.Controls.Add(this.numSoLuongTon);
            this.pnlNhap.Controls.Add(this.chkTrangThai);
            this.pnlNhap.Controls.Add(this.pnlNut);
            this.pnlNhap.Name = "pnlNhap";
            this.pnlNhap.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlNhap.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlNhap.WrapContents = false;
            this.pnlNhap.AutoScroll = true;
            this.pnlNhap.Size = new System.Drawing.Size(290, 560);
            // pnlTim
            this.pnlTim.Controls.Add(this.lblTim);
            this.pnlTim.Controls.Add(this.txtTim);
            this.pnlTim.Controls.Add(this.btnTim);
            this.pnlTim.Name = "pnlTim";
            this.pnlTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTim.AutoSize = true;
            this.pnlTim.Padding = new System.Windows.Forms.Padding(4);
            // lblTim
            this.lblTim.Name = "lblTim";
            this.lblTim.AutoSize = true;
            this.lblTim.Text = "Tìm:";
            this.lblTim.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // txtTim
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(220, 23);
            // btnTim
            this.btnTim.Name = "btnTim";
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.AutoSize = true;
            this.btnTim.Size = new System.Drawing.Size(90, 28);
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // lblMaSanPham
            this.lblMaSanPham.Name = "lblMaSanPham";
            this.lblMaSanPham.AutoSize = true;
            this.lblMaSanPham.Text = "Mã sản phẩm";
            // txtMaSanPham
            this.txtMaSanPham.Name = "txtMaSanPham";
            this.txtMaSanPham.Size = new System.Drawing.Size(260, 23);
            this.txtMaSanPham.MaxLength = 20;
            // lblTenSanPham
            this.lblTenSanPham.Name = "lblTenSanPham";
            this.lblTenSanPham.AutoSize = true;
            this.lblTenSanPham.Text = "Tên sản phẩm";
            // txtTenSanPham
            this.txtTenSanPham.Name = "txtTenSanPham";
            this.txtTenSanPham.Size = new System.Drawing.Size(260, 23);
            this.txtTenSanPham.MaxLength = 150;
            // lblMaDanhMuc
            this.lblMaDanhMuc.Name = "lblMaDanhMuc";
            this.lblMaDanhMuc.AutoSize = true;
            this.lblMaDanhMuc.Text = "Nhóm hàng";
            // cboMaDanhMuc
            this.cboMaDanhMuc.Name = "cboMaDanhMuc";
            this.cboMaDanhMuc.Size = new System.Drawing.Size(260, 23);
            this.cboMaDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblDonViTinh
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.AutoSize = true;
            this.lblDonViTinh.Text = "Đơn vị tính";
            // txtDonViTinh
            this.txtDonViTinh.Name = "txtDonViTinh";
            this.txtDonViTinh.Size = new System.Drawing.Size(260, 23);
            this.txtDonViTinh.MaxLength = 30;
            // lblSoLuongTon
            this.lblSoLuongTon.Name = "lblSoLuongTon";
            this.lblSoLuongTon.AutoSize = true;
            this.lblSoLuongTon.Text = "Tồn đầu kỳ (chỉ khi thêm)";
            // numSoLuongTon
            this.numSoLuongTon.Name = "numSoLuongTon";
            this.numSoLuongTon.Size = new System.Drawing.Size(260, 23);
            this.numSoLuongTon.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            // chkTrangThai
            this.chkTrangThai.Name = "chkTrangThai";
            this.chkTrangThai.AutoSize = true;
            this.chkTrangThai.Text = "Đang hoạt động";
            this.chkTrangThai.Checked = true;
            // pnlNut
            this.pnlNut.Controls.Add(this.btnLamMoi);
            this.pnlNut.Controls.Add(this.btnThem);
            this.pnlNut.Controls.Add(this.btnSua);
            this.pnlNut.Controls.Add(this.btnXoa);
            this.pnlNut.Name = "pnlNut";
            this.pnlNut.AutoSize = true;
            this.pnlNut.Size = new System.Drawing.Size(270, 70);
            // btnLamMoi
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.AutoSize = true;
            this.btnLamMoi.Size = new System.Drawing.Size(90, 28);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // btnThem
            this.btnThem.Name = "btnThem";
            this.btnThem.Text = "Thêm";
            this.btnThem.AutoSize = true;
            this.btnThem.Size = new System.Drawing.Size(90, 28);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // btnSua
            this.btnSua.Name = "btnSua";
            this.btnSua.Text = "Sửa";
            this.btnSua.AutoSize = true;
            this.btnSua.Size = new System.Drawing.Size(90, 28);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // btnXoa
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Text = "Xóa";
            this.btnXoa.AutoSize = true;
            this.btnXoa.Size = new System.Drawing.Size(90, 28);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // SanPhamPage
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlTim);
            this.Name = "SanPhamPage";
            this.Size = new System.Drawing.Size(1150, 600);
            this.VisibleChanged += new System.EventHandler(this.SanPhamPage_VisibleChanged);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.FlowLayoutPanel pnlNhap;
        private System.Windows.Forms.FlowLayoutPanel pnlTim;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Label lblMaSanPham;
        private System.Windows.Forms.TextBox txtMaSanPham;
        private System.Windows.Forms.Label lblTenSanPham;
        private System.Windows.Forms.TextBox txtTenSanPham;
        private System.Windows.Forms.Label lblMaDanhMuc;
        private System.Windows.Forms.ComboBox cboMaDanhMuc;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.TextBox txtDonViTinh;
        private System.Windows.Forms.Label lblSoLuongTon;
        private System.Windows.Forms.NumericUpDown numSoLuongTon;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.FlowLayoutPanel pnlNut;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
