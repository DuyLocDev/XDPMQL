using QuanLyKhoVPP.BLL;
using QuanLyKhoVPP.DTO;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    class LoginForm : Form
    {
        public LoginForm()
        {
            Text = "Đăng nhập";
            ClientSize = new Size(340, 160);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);
            var user = new TextBox { Left = 120, Top = 25, Width = 190 };
            var pass = new TextBox { Left = 120, Top = 65, Width = 190, UseSystemPasswordChar = true };
            var ok = new Button { Text = "Đăng nhập", Left = 120, Top = 110, Width = 100, Height = 30 };
            Controls.AddRange(new Control[] {
                new Label { Text = "Tên đăng nhập", Left = 20, Top = 28, AutoSize = true }, user,
                new Label { Text = "Mật khẩu", Left = 20, Top = 68, AutoSize = true }, pass, ok });
            AcceptButton = ok;
            ok.Click += (s, e) => Ui.Try(() =>
            {
                Session.User = new NguoiDungBLL().DangNhap(user.Text, pass.Text);
                DialogResult = DialogResult.OK;
            });
        }
    }

    class MainForm : Form
    {
        public bool LoggedOut;

        public MainForm()
        {
            Text = "Quản lý nhập kho VPP - " + Session.HoTen + " (" + Session.VaiTro + ")";
            ClientSize = new Size(1150, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F);
            var menu = new MenuStrip();
            var system = AddMenu(menu, "Hệ thống");
            if (Session.VaiTro == "QuanTriVien")
                Page(system, "Tài khoản", () => CatalogPage.NguoiDung());
            Item(system, "Đăng xuất", () => { LoggedOut = true; Close(); });
            if (Session.VaiTro == "QuanLyKho")
            {
                var list = AddMenu(menu, "Danh mục");
                Page(list, "Nhóm hàng", () => CatalogPage.DanhMuc(true));
                Page(list, "Sản phẩm", () => CatalogPage.SanPham(true));
                Page(list, "Nhà cung cấp", () => CatalogPage.NhaCungCap(true));
                Page(AddMenu(menu, "Phiếu nhập"), "Xem xét phiếu", () => new PhieuNhapPage("review"));
                var report = AddMenu(menu, "Tra cứu - Báo cáo");
                Page(report, "Tra cứu phiếu", () => new PhieuNhapPage("search"));
                Page(report, "Thống kê nhập kho", () => new BaoCaoPage(false));
            }
            if (Session.VaiTro == "NhanVienKho")
            {
                var slip = AddMenu(menu, "Phiếu nhập");
                Item(slip, "Lập phiếu nhập", () => { using (var f = new PhieuNhapForm(0)) f.ShowDialog(); });
                Page(slip, "Phiếu của tôi", () => new PhieuNhapPage("mine"));
                var report = AddMenu(menu, "Tra cứu");
                Page(report, "Tra cứu phiếu", () => new PhieuNhapPage("search"));
                Page(report, "Lịch sử nhập", () => new BaoCaoPage(true));
            }
            Controls.Add(body);
            Controls.Add(title);
            Controls.Add(menu);
            MainMenuStrip = menu;

            // Man hinh mo dau theo vai tro
            if (Session.VaiTro == "QuanTriVien") Open("Tài khoản", CatalogPage.NguoiDung());
            else if (Session.VaiTro == "QuanLyKho") Open("Xem xét phiếu", new PhieuNhapPage("review"));
            else Open("Phiếu của tôi", new PhieuNhapPage("mine"));
        }

        readonly Panel body = new Panel { Dock = DockStyle.Fill };
        readonly Label title = new Label { Dock = DockStyle.Top, Height = 32, Padding = new Padding(8, 6, 0, 0), Font = new Font("Segoe UI", 11F, FontStyle.Bold) };

        static ToolStripMenuItem AddMenu(MenuStrip menu, string text)
        {
            var m = new ToolStripMenuItem(text);
            menu.Items.Add(m);
            return m;
        }

        static void Item(ToolStripMenuItem parent, string text, System.Action click)
        {
            parent.DropDownItems.Add(text, null, (s, e) => Ui.Try(click));
        }

        void Page(ToolStripMenuItem parent, string text, System.Func<Control> create)
        {
            Item(parent, text, () => Open(text, create()));
        }

        void Open(string text, Control page)
        {
            while (body.Controls.Count > 0) body.Controls[0].Dispose();
            title.Text = text;
            page.Visible = false;
            body.Controls.Add(page);
            page.Visible = true;
        }
    }
}
