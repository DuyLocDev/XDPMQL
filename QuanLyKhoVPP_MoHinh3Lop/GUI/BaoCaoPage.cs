using QuanLyKhoVPP.BLL;
using QuanLyKhoVPP.DTO;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    class BaoCaoPage : UserControl
    {
        // historyOnly: chi tra cuu lich su nhap (nhan vien kho)
        public BaoCaoPage(bool historyOnly)
        {
            Dock = DockStyle.Fill;
            var grid = Ui.Grid();
            var kind = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            kind.Items.AddRange(new object[] { "Chi tiết nhập kho", "Theo nhóm hàng", "Theo nhà cung cấp", "Theo tháng" });
            kind.SelectedIndex = 0;
            kind.Enabled = !historyOnly;
            var from = Ui.Date(new DateTime(DateTime.Today.Year, 1, 1));
            var to = Ui.Date(DateTime.Today);
            var supplier = new ComboBox { Width = 220 };
            var group = new ComboBox { Width = 160 };
            var product = new ComboBox { Width = 220 };
            var total = new Label { Dock = DockStyle.Bottom, Height = 25 };

            var bar = Ui.Bar();
            Ui.Add(bar, "Loại", kind);
            Ui.Add(bar, "Từ", from);
            Ui.Add(bar, "Đến", to);
            Ui.Add(bar, "NCC", supplier);
            Ui.Add(bar, "Nhóm", group);
            Ui.Add(bar, "Sản phẩm", product);
            Ui.Button(bar, "Xem", () =>
            {
                var bll = new BaoCaoBLL();
                var t = bll.Xem(kind.SelectedIndex, from.Value.Date, to.Value.Date,
                    supplier.SelectedValue as string, group.SelectedValue as string, product.SelectedValue as string);
                grid.DataSource = t;
                total.Text = "Tổng giá trị: " + bll.TongGiaTri(t).ToString("N0") + " đ";
            });
            Ui.Button(bar, "Xuất Excel", () => Ui.ExportExcel(grid));
            Ui.Button(bar, "In / Xuất PDF", () =>
            {
                var t = grid.DataSource as System.Data.DataTable;
                if (t == null) throw new Exception("Bấm Xem trước khi in.");
                var columns = grid.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName)
                    .Where(c => c != "MaPhieuNhap" && c != "TenDanhMuc" || t.Columns.Count < 8)
                    .Where(c => c != "SoLuongTheoChungTu" && c != "ChenhLechSoLuong" && c != "Nam" && c != "Thang").ToArray();
                Printer.Print("BÁO CÁO NHẬP KHO",
                    new[] { "Từ ngày " + from.Value.ToString("dd/MM/yyyy") + " đến ngày " + to.Value.ToString("dd/MM/yyyy") },
                    t, columns, new[] { total.Text });
            });
            kind.SelectedIndexChanged += (s, e) => supplier.Enabled = group.Enabled = product.Enabled = kind.SelectedIndex == 0;

            Controls.Add(grid);
            Controls.Add(total);
            Controls.Add(bar);
            VisibleChanged += (s, e) =>
            {
                if (Visible) Ui.Try(() =>
                {
                    Ui.Fill(supplier, new NhaCungCapBLL().DanhSach(null), "MaNCC", "TenNCC", "(Tất cả)");
                    Ui.Fill(group, new DanhMucBLL().DanhSach(null), "MaDanhMuc", "TenDanhMuc", "(Tất cả)");
                    Ui.Fill(product, new SanPhamBLL().DanhSach(null), "MaSanPham", "TenSanPham", "(Tất cả)");
                });
            };
        }
    }
}
