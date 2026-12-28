using QuanLyKhoVPP.BLL;
using QuanLyKhoVPP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    partial class MainForm : Form
    {
        public bool LoggedOut;

        public MainForm()
        {
            InitializeComponent();
            Text += " - " + Session.HoTen + " (" + Session.VaiTro + ")";
            PhanQuyen();
        }

        // An/hien menu theo vai tro va mo man hinh dau tien
        private void PhanQuyen()
        {
            bool admin = Session.VaiTro == "QuanTriVien";
            bool quanLy = Session.VaiTro == "QuanLyKho";
            bool nhanVien = Session.VaiTro == "NhanVienKho";

            mnuTaiKhoan.Visible = admin;
            mnuDanhMuc.Visible = quanLy;
            mnuPhieuNhap.Visible = mnuTraCuu.Visible = quanLy || nhanVien;
            mnuLapPhieu.Visible = mnuPhieuCuaToi.Visible = mnuLichSu.Visible = nhanVien;
            mnuXemXet.Visible = mnuThongKe.Visible = quanLy;

            if (admin) Mo("Tài khoản", new NguoiDungPage());
            else if (quanLy) Mo("Xem xét phiếu", new PhieuNhapPage("review"));
            else Mo("Phiếu của tôi", new PhieuNhapPage("mine"));
        }

        private void Mo(string tieuDe, Control trang)
        {
            while (pnlNoiDung.Controls.Count > 0) pnlNoiDung.Controls[0].Dispose();
            lblTieuDe.Text = tieuDe;
            trang.Dock = DockStyle.Fill;
            trang.Visible = false;
            pnlNoiDung.Controls.Add(trang);
            trang.Visible = true;
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Tài khoản", new NguoiDungPage())); }
        private void mnuDangXuat_Click(object sender, EventArgs e) { LoggedOut = true; Close(); }
        private void mnuNhomHang_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Nhóm hàng", new DanhMucPage())); }
        private void mnuSanPham_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Sản phẩm", new SanPhamPage())); }
        private void mnuNhaCungCap_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Nhà cung cấp", new NhaCungCapPage())); }
        private void mnuLapPhieu_Click(object sender, EventArgs e) { Ui.Try(() => { using (var f = new PhieuNhapForm(0)) f.ShowDialog(); }); }
        private void mnuPhieuCuaToi_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Phiếu của tôi", new PhieuNhapPage("mine"))); }
        private void mnuXemXet_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Xem xét phiếu", new PhieuNhapPage("review"))); }
        private void mnuTraCuuPhieu_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Tra cứu phiếu", new PhieuNhapPage("search"))); }
        private void mnuThongKe_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Thống kê nhập kho", new BaoCaoPage(false))); }
        private void mnuLichSu_Click(object sender, EventArgs e) { Ui.Try(() => Mo("Lịch sử nhập", new BaoCaoPage(true))); }
    }
}
