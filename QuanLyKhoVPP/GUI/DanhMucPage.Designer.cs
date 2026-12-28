namespace QuanLyKhoVPP
{
    partial class DanhMucPage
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
            this.lblMaDanhMuc = new System.Windows.Forms.Label();
            this.txtMaDanhMuc = new System.Windows.Forms.TextBox();
            this.lblTenDanhMuc = new System.Windows.Forms.Label();
            this.txtTenDanhMuc = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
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
            this.pnlNhap.Controls.Add(this.lblMaDanhMuc);
            this.pnlNhap.Controls.Add(this.txtMaDanhMuc);
            this.pnlNhap.Controls.Add(this.lblTenDanhMuc);
            this.pnlNhap.Controls.Add(this.txtTenDanhMuc);
            this.pnlNhap.Controls.Add(this.lblMoTa);
            this.pnlNhap.Controls.Add(this.txtMoTa);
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
            // lblMaDanhMuc
            this.lblMaDanhMuc.Name = "lblMaDanhMuc";
            this.lblMaDanhMuc.AutoSize = true;
            this.lblMaDanhMuc.Text = "Mã nhóm";
            // txtMaDanhMuc
            this.txtMaDanhMuc.Name = "txtMaDanhMuc";
            this.txtMaDanhMuc.Size = new System.Drawing.Size(260, 23);
            this.txtMaDanhMuc.MaxLength = 20;
            // lblTenDanhMuc
            this.lblTenDanhMuc.Name = "lblTenDanhMuc";
            this.lblTenDanhMuc.AutoSize = true;
            this.lblTenDanhMuc.Text = "Tên nhóm";
            // txtTenDanhMuc
            this.txtTenDanhMuc.Name = "txtTenDanhMuc";
            this.txtTenDanhMuc.Size = new System.Drawing.Size(260, 23);
            this.txtTenDanhMuc.MaxLength = 100;
            // lblMoTa
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Text = "Mô tả";
            // txtMoTa
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(260, 23);
            this.txtMoTa.MaxLength = 255;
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
            // DanhMucPage
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlTim);
            this.Name = "DanhMucPage";
            this.Size = new System.Drawing.Size(1150, 600);
            this.VisibleChanged += new System.EventHandler(this.DanhMucPage_VisibleChanged);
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
        private System.Windows.Forms.Label lblMaDanhMuc;
        private System.Windows.Forms.TextBox txtMaDanhMuc;
        private System.Windows.Forms.Label lblTenDanhMuc;
        private System.Windows.Forms.TextBox txtTenDanhMuc;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.FlowLayoutPanel pnlNut;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
