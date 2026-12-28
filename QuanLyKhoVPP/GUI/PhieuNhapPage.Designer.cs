namespace QuanLyKhoVPP
{
    partial class PhieuNhapPage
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
            this.pnlNut = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLoc = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMaPhieu = new System.Windows.Forms.Label();
            this.txtMaPhieu = new System.Windows.Forms.TextBox();
            this.lblTu = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblSoCT = new System.Windows.Forms.Label();
            this.txtSoCT = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnLapPhieu = new System.Windows.Forms.Button();
            this.btnGuiDuyet = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnTuChoi = new System.Windows.Forms.Button();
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
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
            // pnlNut
            this.pnlNut.Controls.Add(this.btnXem);
            this.pnlNut.Controls.Add(this.btnLapPhieu);
            this.pnlNut.Controls.Add(this.btnGuiDuyet);
            this.pnlNut.Controls.Add(this.btnHuy);
            this.pnlNut.Controls.Add(this.btnXacNhan);
            this.pnlNut.Controls.Add(this.btnTuChoi);
            this.pnlNut.Name = "pnlNut";
            this.pnlNut.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNut.AutoSize = true;
            this.pnlNut.Padding = new System.Windows.Forms.Padding(4);
            // pnlLoc
            this.pnlLoc.Controls.Add(this.lblMaPhieu);
            this.pnlLoc.Controls.Add(this.txtMaPhieu);
            this.pnlLoc.Controls.Add(this.lblTu);
            this.pnlLoc.Controls.Add(this.dtpTu);
            this.pnlLoc.Controls.Add(this.lblDen);
            this.pnlLoc.Controls.Add(this.dtpDen);
            this.pnlLoc.Controls.Add(this.lblTrangThai);
            this.pnlLoc.Controls.Add(this.cboTrangThai);
            this.pnlLoc.Controls.Add(this.lblSoCT);
            this.pnlLoc.Controls.Add(this.txtSoCT);
            this.pnlLoc.Controls.Add(this.btnTim);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.AutoSize = true;
            this.pnlLoc.Padding = new System.Windows.Forms.Padding(4);
            // lblMaPhieu
            this.lblMaPhieu.Name = "lblMaPhieu";
            this.lblMaPhieu.AutoSize = true;
            this.lblMaPhieu.Text = "Mã phiếu";
            this.lblMaPhieu.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // txtMaPhieu
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.Size = new System.Drawing.Size(90, 23);
            // lblTu
            this.lblTu.Name = "lblTu";
            this.lblTu.AutoSize = true;
            this.lblTu.Text = "Từ";
            this.lblTu.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // dtpTu
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.CustomFormat = "dd/MM/yyyy";
            this.dtpTu.Size = new System.Drawing.Size(110, 23);
            // lblDen
            this.lblDen.Name = "lblDen";
            this.lblDen.AutoSize = true;
            this.lblDen.Text = "Đến";
            this.lblDen.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // dtpDen
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.CustomFormat = "dd/MM/yyyy";
            this.dtpDen.Size = new System.Drawing.Size(110, 23);
            // lblTrangThai
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Text = "Trạng thái";
            this.lblTrangThai.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // cboTrangThai
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Size = new System.Drawing.Size(110, 23);
            this.cboTrangThai.Items.AddRange(new object[] { "(Tất cả)", "Nháp", "Chờ duyệt", "Đã xác nhận", "Từ chối", "Đã hủy" });
            // lblSoCT
            this.lblSoCT.Name = "lblSoCT";
            this.lblSoCT.AutoSize = true;
            this.lblSoCT.Text = "Số CT";
            this.lblSoCT.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // txtSoCT
            this.txtSoCT.Name = "txtSoCT";
            this.txtSoCT.Size = new System.Drawing.Size(100, 23);
            // btnTim
            this.btnTim.Name = "btnTim";
            this.btnTim.Text = "Tìm";
            this.btnTim.AutoSize = true;
            this.btnTim.Size = new System.Drawing.Size(90, 28);
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // btnXem
            this.btnXem.Name = "btnXem";
            this.btnXem.Text = "Xem / In";
            this.btnXem.AutoSize = true;
            this.btnXem.Size = new System.Drawing.Size(90, 28);
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // btnLapPhieu
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Text = "Lập phiếu mới";
            this.btnLapPhieu.AutoSize = true;
            this.btnLapPhieu.Size = new System.Drawing.Size(90, 28);
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // btnGuiDuyet
            this.btnGuiDuyet.Name = "btnGuiDuyet";
            this.btnGuiDuyet.Text = "Gửi duyệt";
            this.btnGuiDuyet.AutoSize = true;
            this.btnGuiDuyet.Size = new System.Drawing.Size(90, 28);
            this.btnGuiDuyet.Click += new System.EventHandler(this.btnGuiDuyet_Click);
            // btnHuy
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Text = "Hủy phiếu";
            this.btnHuy.AutoSize = true;
            this.btnHuy.Size = new System.Drawing.Size(90, 28);
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // btnXacNhan
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Text = "Xác nhận nhập kho";
            this.btnXacNhan.AutoSize = true;
            this.btnXacNhan.Size = new System.Drawing.Size(90, 28);
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // btnTuChoi
            this.btnTuChoi.Name = "btnTuChoi";
            this.btnTuChoi.Text = "Từ chối";
            this.btnTuChoi.AutoSize = true;
            this.btnTuChoi.Size = new System.Drawing.Size(90, 28);
            this.btnTuChoi.Click += new System.EventHandler(this.btnTuChoi_Click);
            // PhieuNhapPage
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlNut);
            this.Controls.Add(this.pnlLoc);
            this.Name = "PhieuNhapPage";
            this.Size = new System.Drawing.Size(1150, 600);
            this.VisibleChanged += new System.EventHandler(this.PhieuNhapPage_VisibleChanged);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.FlowLayoutPanel pnlNut;
        private System.Windows.Forms.FlowLayoutPanel pnlLoc;
        private System.Windows.Forms.Label lblMaPhieu;
        private System.Windows.Forms.TextBox txtMaPhieu;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblSoCT;
        private System.Windows.Forms.TextBox txtSoCT;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.Button btnGuiDuyet;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnTuChoi;
    }
}
