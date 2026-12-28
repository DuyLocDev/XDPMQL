namespace QuanLyKhoVPP
{
    partial class NhaCungCapPage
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
            this.lblMaNCC = new System.Windows.Forms.Label();
            this.txtMaNCC = new System.Windows.Forms.TextBox();
            this.lblTenNCC = new System.Windows.Forms.Label();
            this.txtTenNCC = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblNguoiLienHe = new System.Windows.Forms.Label();
            this.txtNguoiLienHe = new System.Windows.Forms.TextBox();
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
            this.pnlNhap.Controls.Add(this.lblMaNCC);
            this.pnlNhap.Controls.Add(this.txtMaNCC);
            this.pnlNhap.Controls.Add(this.lblTenNCC);
            this.pnlNhap.Controls.Add(this.txtTenNCC);
            this.pnlNhap.Controls.Add(this.lblDiaChi);
            this.pnlNhap.Controls.Add(this.txtDiaChi);
            this.pnlNhap.Controls.Add(this.lblSoDienThoai);
            this.pnlNhap.Controls.Add(this.txtSoDienThoai);
            this.pnlNhap.Controls.Add(this.lblEmail);
            this.pnlNhap.Controls.Add(this.txtEmail);
            this.pnlNhap.Controls.Add(this.lblNguoiLienHe);
            this.pnlNhap.Controls.Add(this.txtNguoiLienHe);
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
            // lblMaNCC
            this.lblMaNCC.Name = "lblMaNCC";
            this.lblMaNCC.AutoSize = true;
            this.lblMaNCC.Text = "Mã NCC";
            // txtMaNCC
            this.txtMaNCC.Name = "txtMaNCC";
            this.txtMaNCC.Size = new System.Drawing.Size(260, 23);
            this.txtMaNCC.MaxLength = 20;
            // lblTenNCC
            this.lblTenNCC.Name = "lblTenNCC";
            this.lblTenNCC.AutoSize = true;
            this.lblTenNCC.Text = "Tên NCC";
            // txtTenNCC
            this.txtTenNCC.Name = "txtTenNCC";
            this.txtTenNCC.Size = new System.Drawing.Size(260, 23);
            this.txtTenNCC.MaxLength = 150;
            // lblDiaChi
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Text = "Địa chỉ";
            // txtDiaChi
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(260, 23);
            this.txtDiaChi.MaxLength = 255;
            // lblSoDienThoai
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Text = "Điện thoại";
            // txtSoDienThoai
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(260, 23);
            this.txtSoDienThoai.MaxLength = 15;
            // lblEmail
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Text = "Email";
            // txtEmail
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(260, 23);
            this.txtEmail.MaxLength = 100;
            // lblNguoiLienHe
            this.lblNguoiLienHe.Name = "lblNguoiLienHe";
            this.lblNguoiLienHe.AutoSize = true;
            this.lblNguoiLienHe.Text = "Người liên hệ";
            // txtNguoiLienHe
            this.txtNguoiLienHe.Name = "txtNguoiLienHe";
            this.txtNguoiLienHe.Size = new System.Drawing.Size(260, 23);
            this.txtNguoiLienHe.MaxLength = 100;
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
            // NhaCungCapPage
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlTim);
            this.Name = "NhaCungCapPage";
            this.Size = new System.Drawing.Size(1150, 600);
            this.VisibleChanged += new System.EventHandler(this.NhaCungCapPage_VisibleChanged);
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
        private System.Windows.Forms.Label lblMaNCC;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.Label lblTenNCC;
        private System.Windows.Forms.TextBox txtTenNCC;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblNguoiLienHe;
        private System.Windows.Forms.TextBox txtNguoiLienHe;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.FlowLayoutPanel pnlNut;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
