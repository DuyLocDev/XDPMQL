namespace QuanLyKhoVPP
{
    partial class LoginForm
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
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTen
            this.lblTen.Name = "lblTen";
            this.lblTen.AutoSize = true;
            this.lblTen.Text = "Tên đăng nhập";
            this.lblTen.Location = new System.Drawing.Point(20, 28);
            // txtTen
            this.txtTen.Name = "txtTen";
            this.txtTen.Location = new System.Drawing.Point(120, 25);
            this.txtTen.Size = new System.Drawing.Size(190, 23);
            // lblMatKhau
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Text = "Mật khẩu";
            this.lblMatKhau.Location = new System.Drawing.Point(20, 68);
            // txtMatKhau
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Location = new System.Drawing.Point(120, 65);
            this.txtMatKhau.Size = new System.Drawing.Size(190, 23);
            this.txtMatKhau.UseSystemPasswordChar = true;
            // btnDangNhap
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.Location = new System.Drawing.Point(120, 110);
            this.btnDangNhap.Size = new System.Drawing.Size(100, 30);
            this.btnDangNhap.AutoSize = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // LoginForm
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.btnDangNhap);
            this.Name = "LoginForm";
            this.ClientSize = new System.Drawing.Size(340, 160);
            this.Text = "Đăng nhập";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.AcceptButton = this.btnDangNhap;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
    }
}
