namespace QuanLyKhoVPP
{
    partial class BaoCaoPage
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
            this.lblTong = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lblTu = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.lblNCC = new System.Windows.Forms.Label();
            this.cboNCC = new System.Windows.Forms.ComboBox();
            this.lblNhom = new System.Windows.Forms.Label();
            this.cboNhom = new System.Windows.Forms.ComboBox();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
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
            // lblTong
            this.lblTong.Name = "lblTong";
            this.lblTong.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTong.Size = new System.Drawing.Size(1150, 25);
            // pnlLoc
            this.pnlLoc.Controls.Add(this.lblLoai);
            this.pnlLoc.Controls.Add(this.cboLoai);
            this.pnlLoc.Controls.Add(this.lblTu);
            this.pnlLoc.Controls.Add(this.dtpTu);
            this.pnlLoc.Controls.Add(this.lblDen);
            this.pnlLoc.Controls.Add(this.dtpDen);
            this.pnlLoc.Controls.Add(this.lblNCC);
            this.pnlLoc.Controls.Add(this.cboNCC);
            this.pnlLoc.Controls.Add(this.lblNhom);
            this.pnlLoc.Controls.Add(this.cboNhom);
            this.pnlLoc.Controls.Add(this.lblSanPham);
            this.pnlLoc.Controls.Add(this.cboSanPham);
            this.pnlLoc.Controls.Add(this.btnXem);
            this.pnlLoc.Controls.Add(this.btnExcel);
            this.pnlLoc.Controls.Add(this.btnIn);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.AutoSize = true;
            this.pnlLoc.Padding = new System.Windows.Forms.Padding(4);
            // lblLoai
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.AutoSize = true;
            this.lblLoai.Text = "Loại";
            this.lblLoai.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // cboLoai
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Size = new System.Drawing.Size(180, 23);
            this.cboLoai.SelectedIndexChanged += new System.EventHandler(this.cboLoai_SelectedIndexChanged);
            this.cboLoai.Items.AddRange(new object[] { "Chi tiết nhập kho", "Theo nhóm hàng", "Theo nhà cung cấp", "Theo tháng" });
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
            // lblNCC
            this.lblNCC.Name = "lblNCC";
            this.lblNCC.AutoSize = true;
            this.lblNCC.Text = "NCC";
            this.lblNCC.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // cboNCC
            this.cboNCC.Name = "cboNCC";
            this.cboNCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNCC.Size = new System.Drawing.Size(220, 23);
            // lblNhom
            this.lblNhom.Name = "lblNhom";
            this.lblNhom.AutoSize = true;
            this.lblNhom.Text = "Nhóm";
            this.lblNhom.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // cboNhom
            this.cboNhom.Name = "cboNhom";
            this.cboNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhom.Size = new System.Drawing.Size(160, 23);
            // lblSanPham
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.AutoSize = true;
            this.lblSanPham.Text = "Sản phẩm";
            this.lblSanPham.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            // cboSanPham
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Size = new System.Drawing.Size(220, 23);
            // btnXem
            this.btnXem.Name = "btnXem";
            this.btnXem.Text = "Xem";
            this.btnXem.AutoSize = true;
            this.btnXem.Size = new System.Drawing.Size(90, 28);
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // btnExcel
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.AutoSize = true;
            this.btnExcel.Size = new System.Drawing.Size(90, 28);
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // btnIn
            this.btnIn.Name = "btnIn";
            this.btnIn.Text = "In / Xuất PDF";
            this.btnIn.AutoSize = true;
            this.btnIn.Size = new System.Drawing.Size(90, 28);
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // BaoCaoPage
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.pnlLoc);
            this.Name = "BaoCaoPage";
            this.Size = new System.Drawing.Size(1150, 600);
            this.VisibleChanged += new System.EventHandler(this.BaoCaoPage_VisibleChanged);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.FlowLayoutPanel pnlLoc;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Label lblNCC;
        private System.Windows.Forms.ComboBox cboNCC;
        private System.Windows.Forms.Label lblNhom;
        private System.Windows.Forms.ComboBox cboNhom;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnIn;
    }
}
