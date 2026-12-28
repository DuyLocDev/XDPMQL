namespace QuanLyKhoVPP
{
    partial class PhieuNhapForm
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
            this.pnlDong = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlDau = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTong = new System.Windows.Forms.Label();
            this.pnlNut = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNgayNhap = new System.Windows.Forms.Label();
            this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.lblNCC = new System.Windows.Forms.Label();
            this.cboNCC = new System.Windows.Forms.ComboBox();
            this.lblSoCT = new System.Windows.Forms.Label();
            this.txtSoCT = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.lblSLChungTu = new System.Windows.Forms.Label();
            this.numSLChungTu = new System.Windows.Forms.NumericUpDown();
            this.lblSLThucNhap = new System.Windows.Forms.Label();
            this.numSLThucNhap = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.btnThemDong = new System.Windows.Forms.Button();
            this.btnXoaDong = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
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
            this.dgv.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgv_RowPrePaint);
            // pnlDong
            this.pnlDong.Controls.Add(this.lblSanPham);
            this.pnlDong.Controls.Add(this.cboSanPham);
            this.pnlDong.Controls.Add(this.lblSLChungTu);
            this.pnlDong.Controls.Add(this.numSLChungTu);
            this.pnlDong.Controls.Add(this.lblSLThucNhap);
            this.pnlDong.Controls.Add(this.numSLThucNhap);
            this.pnlDong.Controls.Add(this.lblDonGia);
            this.pnlDong.Controls.Add(this.numDonGia);
            this.pnlDong.Controls.Add(this.btnThemDong);
            this.pnlDong.Controls.Add(this.btnXoaDong);
            this.pnlDong.Name = "pnlDong";
            this.pnlDong.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDong.AutoSize = true;
            this.pnlDong.Padding = new System.Windows.Forms.Padding(4);
            // pnlDau
            this.pnlDau.Controls.Add(this.lblNgayNhap);
            this.pnlDau.Controls.Add(this.dtpNgayNhap);
            this.pnlDau.Controls.Add(this.lblNCC);
            this.pnlDau.Controls.Add(this.cboNCC);
            this.pnlDau.Controls.Add(this.lblSoCT);
            this.pnlDau.Controls.Add(this.txtSoCT);
            this.pnlDau.Controls.Add(this.lblGhiChu);
            this.pnlDau.Controls.Add(this.txtGhiChu);
            this.pnlDau.Name = "pnlDau";
            this.pnlDau.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDau.AutoSize = true;
            this.pnlDau.Padding = new System.Windows.Forms.Padding(4);
            // lblTong
            this.lblTong.Name = "lblTong";
            this.lblTong.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTong.Size = new System.Drawing.Size(950, 45);
            this.lblTong.Padding = new System.Windows.Forms.Padding(6);
            // pnlNut
            this.pnlNut.Controls.Add(this.btnDong);
            this.pnlNut.Controls.Add(this.btnLuu);
            this.pnlNut.Controls.Add(this.btnIn);
            this.pnlNut.Name = "pnlNut";
            this.pnlNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNut.AutoSize = true;
            this.pnlNut.Padding = new System.Windows.Forms.Padding(4);
            this.pnlNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            // lblNgayNhap
            this.lblNgayNhap.Name = "lblNgayNhap";
            this.lblNgayNhap.AutoSize = true;
            this.lblNgayNhap.Text = "Ngày nhập";
            this.lblNgayNhap.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // dtpNgayNhap
            this.dtpNgayNhap.Name = "dtpNgayNhap";
            this.dtpNgayNhap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayNhap.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayNhap.Size = new System.Drawing.Size(110, 23);
            // lblNCC
            this.lblNCC.Name = "lblNCC";
            this.lblNCC.AutoSize = true;
            this.lblNCC.Text = "Nhà cung cấp";
            this.lblNCC.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // cboNCC
            this.cboNCC.Name = "cboNCC";
            this.cboNCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNCC.Size = new System.Drawing.Size(320, 23);
            // lblSoCT
            this.lblSoCT.Name = "lblSoCT";
            this.lblSoCT.AutoSize = true;
            this.lblSoCT.Text = "Số chứng từ";
            this.lblSoCT.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // txtSoCT
            this.txtSoCT.Name = "txtSoCT";
            this.txtSoCT.Size = new System.Drawing.Size(120, 23);
            this.txtSoCT.MaxLength = 30;
            // lblGhiChu
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Text = "Ghi chú";
            this.lblGhiChu.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // txtGhiChu
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(320, 23);
            this.txtGhiChu.MaxLength = 255;
            // lblSanPham
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.AutoSize = true;
            this.lblSanPham.Text = "Sản phẩm";
            this.lblSanPham.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // cboSanPham
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Size = new System.Drawing.Size(260, 23);
            // lblSLChungTu
            this.lblSLChungTu.Name = "lblSLChungTu";
            this.lblSLChungTu.AutoSize = true;
            this.lblSLChungTu.Text = "SL chứng từ";
            this.lblSLChungTu.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // numSLChungTu
            this.numSLChungTu.Name = "numSLChungTu";
            this.numSLChungTu.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSLChungTu.ThousandsSeparator = true;
            this.numSLChungTu.Size = new System.Drawing.Size(90, 23);
            // lblSLThucNhap
            this.lblSLThucNhap.Name = "lblSLThucNhap";
            this.lblSLThucNhap.AutoSize = true;
            this.lblSLThucNhap.Text = "SL thực nhập";
            this.lblSLThucNhap.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // numSLThucNhap
            this.numSLThucNhap.Name = "numSLThucNhap";
            this.numSLThucNhap.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSLThucNhap.ThousandsSeparator = true;
            this.numSLThucNhap.Size = new System.Drawing.Size(90, 23);
            // lblDonGia
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Text = "Đơn giá";
            this.lblDonGia.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // numDonGia
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numDonGia.ThousandsSeparator = true;
            this.numDonGia.Size = new System.Drawing.Size(90, 23);
            // btnThemDong
            this.btnThemDong.Name = "btnThemDong";
            this.btnThemDong.Text = "Thêm / Cập nhật dòng";
            this.btnThemDong.AutoSize = true;
            this.btnThemDong.Size = new System.Drawing.Size(90, 28);
            this.btnThemDong.Click += new System.EventHandler(this.btnThemDong_Click);
            // btnXoaDong
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Text = "Xóa dòng";
            this.btnXoaDong.AutoSize = true;
            this.btnXoaDong.Size = new System.Drawing.Size(90, 28);
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            // btnDong
            this.btnDong.Name = "btnDong";
            this.btnDong.Text = "Đóng";
            this.btnDong.AutoSize = true;
            this.btnDong.Size = new System.Drawing.Size(90, 28);
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // btnLuu
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Text = "Lưu phiếu";
            this.btnLuu.AutoSize = true;
            this.btnLuu.Size = new System.Drawing.Size(90, 28);
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // btnIn
            this.btnIn.Name = "btnIn";
            this.btnIn.Text = "In phiếu";
            this.btnIn.AutoSize = true;
            this.btnIn.Size = new System.Drawing.Size(90, 28);
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // PhieuNhapForm
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlDong);
            this.Controls.Add(this.pnlDau);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.pnlNut);
            this.Name = "PhieuNhapForm";
            this.ClientSize = new System.Drawing.Size(950, 560);
            this.Text = "Phiếu nhập kho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.FlowLayoutPanel pnlDong;
        private System.Windows.Forms.FlowLayoutPanel pnlDau;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.FlowLayoutPanel pnlNut;
        private System.Windows.Forms.Label lblNgayNhap;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap;
        private System.Windows.Forms.Label lblNCC;
        private System.Windows.Forms.ComboBox cboNCC;
        private System.Windows.Forms.Label lblSoCT;
        private System.Windows.Forms.TextBox txtSoCT;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblSLChungTu;
        private System.Windows.Forms.NumericUpDown numSLChungTu;
        private System.Windows.Forms.Label lblSLThucNhap;
        private System.Windows.Forms.NumericUpDown numSLThucNhap;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private System.Windows.Forms.Button btnThemDong;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnIn;
    }
}
