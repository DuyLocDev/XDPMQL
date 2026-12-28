namespace QuanLyKhoVPP
{
    partial class NguoiDungPage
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
            this.lblMaNguoiDung = new System.Windows.Forms.Label();
            this.txtMaNguoiDung = new System.Windows.Forms.TextBox();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.pnlNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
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
            this.pnlNhap.Controls.Add(this.lblMaNguoiDung);
            this.pnlNhap.Controls.Add(this.txtMaNguoiDung);
            this.pnlNhap.Controls.Add(this.lblTenDangNhap);
            this.pnlNhap.Controls.Add(this.txtTenDangNhap);
            this.pnlNhap.Controls.Add(this.lblHoTen);
            this.pnlNhap.Controls.Add(this.txtHoTen);
            this.pnlNhap.Controls.Add(this.lblVaiTro);
            this.pnlNhap.Controls.Add(this.cboVaiTro);
            this.pnlNhap.Controls.Add(this.lblMatKhau);
            this.pnlNhap.Controls.Add(this.txtMatKhau);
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
            // lblMaNguoiDung
            this.lblMaNguoiDung.Name = "lblMaNguoiDung";
            this.lblMaNguoiDung.AutoSize = true;
            this.lblMaNguoiDung.Text = "Mã người dùng";
            // txtMaNguoiDung
            this.txtMaNguoiDung.Name = "txtMaNguoiDung";
            this.txtMaNguoiDung.Size = new System.Drawing.Size(260, 23);
            this.txtMaNguoiDung.MaxLength = 20;
            // lblTenDangNhap
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            // txtTenDangNhap
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(260, 23);
            this.txtTenDangNhap.MaxLength = 50;
            // lblHoTen
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Text = "Họ tên";
            // txtHoTen
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(260, 23);
            this.txtHoTen.MaxLength = 100;
            // lblVaiTro
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.Text = "Vai trò";
            // cboVaiTro
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.Size = new System.Drawing.Size(260, 23);
            this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTro.Items.AddRange(new object[] { "NhanVienKho", "QuanLyKho", "QuanTriVien" });
            // lblMatKhau
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Text = "Mật khẩu (để trống nếu không đổi)";
            // txtMatKhau
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(260, 23);
            this.txtMatKhau.UseSystemPasswordChar = true;
            // chkTrangThai
            this.chkTrangThai.Name = "chkTrangThai";
            this.chkTrangThai.AutoSize = true;
            this.chkTrangThai.Text = "Đang hoạt động";
            this.chkTrangThai.Checked = true;
            // pnlNut
            this.pnlNut.Controls.Add(this.btnLamMoi);
            this.pnlNut.Controls.Add(this.btnThem);
            this.pnlNut.Controls.Add(this.btnSua);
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
            // NguoiDungPage
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlTim);
            this.Name = "NguoiDungPage";
            this.Size = new System.Drawing.Size(1150, 600);
            this.VisibleChanged += new System.EventHandler(this.NguoiDungPage_VisibleChanged);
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
        private System.Windows.Forms.Label lblMaNguoiDung;
        private System.Windows.Forms.TextBox txtMaNguoiDung;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.FlowLayoutPanel pnlNut;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
    }
}
