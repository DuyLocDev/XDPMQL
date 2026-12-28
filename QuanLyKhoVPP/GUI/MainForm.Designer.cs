namespace QuanLyKhoVPP
{
    partial class MainForm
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
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.menuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhomHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSanPham = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhaCungCap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhieuNhap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLapPhieu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhieuCuaToi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuXemXet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraCuu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraCuuPhieu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLichSu = new System.Windows.Forms.ToolStripMenuItem();
            this.SuspendLayout();
            // pnlNoiDung
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            // lblTieuDe
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Size = new System.Drawing.Size(1150, 32);
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            // menuChinh
            this.menuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuHeThong, this.mnuDanhMuc, this.mnuPhieuNhap, this.mnuTraCuu });
            this.menuChinh.Name = "menuChinh";
            // mnuHeThong
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTaiKhoan, this.mnuDangXuat });
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Text = "Hệ thống";
            // mnuTaiKhoan
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Text = "Tài khoản";
            this.mnuTaiKhoan.Click += new System.EventHandler(this.mnuTaiKhoan_Click);
            // mnuDangXuat
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // mnuDanhMuc
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuNhomHang, this.mnuSanPham, this.mnuNhaCungCap });
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Text = "Danh mục";
            // mnuNhomHang
            this.mnuNhomHang.Name = "mnuNhomHang";
            this.mnuNhomHang.Text = "Nhóm hàng";
            this.mnuNhomHang.Click += new System.EventHandler(this.mnuNhomHang_Click);
            // mnuSanPham
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Text = "Sản phẩm";
            this.mnuSanPham.Click += new System.EventHandler(this.mnuSanPham_Click);
            // mnuNhaCungCap
            this.mnuNhaCungCap.Name = "mnuNhaCungCap";
            this.mnuNhaCungCap.Text = "Nhà cung cấp";
            this.mnuNhaCungCap.Click += new System.EventHandler(this.mnuNhaCungCap_Click);
            // mnuPhieuNhap
            this.mnuPhieuNhap.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuLapPhieu, this.mnuPhieuCuaToi, this.mnuXemXet });
            this.mnuPhieuNhap.Name = "mnuPhieuNhap";
            this.mnuPhieuNhap.Text = "Phiếu nhập";
            // mnuLapPhieu
            this.mnuLapPhieu.Name = "mnuLapPhieu";
            this.mnuLapPhieu.Text = "Lập phiếu nhập";
            this.mnuLapPhieu.Click += new System.EventHandler(this.mnuLapPhieu_Click);
            // mnuPhieuCuaToi
            this.mnuPhieuCuaToi.Name = "mnuPhieuCuaToi";
            this.mnuPhieuCuaToi.Text = "Phiếu của tôi";
            this.mnuPhieuCuaToi.Click += new System.EventHandler(this.mnuPhieuCuaToi_Click);
            // mnuXemXet
            this.mnuXemXet.Name = "mnuXemXet";
            this.mnuXemXet.Text = "Xem xét phiếu";
            this.mnuXemXet.Click += new System.EventHandler(this.mnuXemXet_Click);
            // mnuTraCuu
            this.mnuTraCuu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTraCuuPhieu, this.mnuThongKe, this.mnuLichSu });
            this.mnuTraCuu.Name = "mnuTraCuu";
            this.mnuTraCuu.Text = "Tra cứu - Báo cáo";
            // mnuTraCuuPhieu
            this.mnuTraCuuPhieu.Name = "mnuTraCuuPhieu";
            this.mnuTraCuuPhieu.Text = "Tra cứu phiếu";
            this.mnuTraCuuPhieu.Click += new System.EventHandler(this.mnuTraCuuPhieu_Click);
            // mnuThongKe
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Text = "Thống kê nhập kho";
            this.mnuThongKe.Click += new System.EventHandler(this.mnuThongKe_Click);
            // mnuLichSu
            this.mnuLichSu.Name = "mnuLichSu";
            this.mnuLichSu.Text = "Lịch sử nhập";
            this.mnuLichSu.Click += new System.EventHandler(this.mnuLichSu_Click);
            // MainForm
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.menuChinh);
            this.Name = "MainForm";
            this.ClientSize = new System.Drawing.Size(1150, 680);
            this.Text = "Quản lý nhập kho VPP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MainMenuStrip = this.menuChinh;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.MenuStrip menuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuNhomHang;
        private System.Windows.Forms.ToolStripMenuItem mnuSanPham;
        private System.Windows.Forms.ToolStripMenuItem mnuNhaCungCap;
        private System.Windows.Forms.ToolStripMenuItem mnuPhieuNhap;
        private System.Windows.Forms.ToolStripMenuItem mnuLapPhieu;
        private System.Windows.Forms.ToolStripMenuItem mnuPhieuCuaToi;
        private System.Windows.Forms.ToolStripMenuItem mnuXemXet;
        private System.Windows.Forms.ToolStripMenuItem mnuTraCuu;
        private System.Windows.Forms.ToolStripMenuItem mnuTraCuuPhieu;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuLichSu;
    }
}
