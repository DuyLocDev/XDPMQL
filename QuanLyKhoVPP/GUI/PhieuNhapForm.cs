using QuanLyKhoVPP.BLL;
using QuanLyKhoVPP.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    class PhieuNhapForm : Form
    {
        readonly PhieuNhapBLL bll = new PhieuNhapBLL();
        int id;
        bool editable;
        readonly DateTimePicker date = Ui.Date(DateTime.Today);
        readonly ComboBox supplier = new ComboBox { Width = 320 };
        readonly ComboBox product = new ComboBox { Width = 260 };
        readonly TextBox number = new TextBox { Width = 120, MaxLength = 30 };
        readonly TextBox note = new TextBox { Width = 320, MaxLength = 255 };
        readonly NumericUpDown qtyDoc = Num(1000000), qty = Num(1000000), price = Num(1000000000);
        readonly Label info = new Label { Dock = DockStyle.Bottom, Height = 45, Padding = new Padding(6) };
        readonly DataGridView grid = Ui.Grid();
        readonly DataTable lines = new DataTable();

        static NumericUpDown Num(int max) { return new NumericUpDown { Maximum = max, Width = 90, ThousandsSeparator = true }; }

        public PhieuNhapForm(int maPhieu)
        {
            id = maPhieu;
            Text = "Phiếu nhập kho";
            ClientSize = new Size(950, 560);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9F);
            lines.Columns.Add("MaSanPham");
            lines.Columns.Add("TenSanPham");
            lines.Columns.Add("SoLuongTheoChungTu", typeof(int));
            lines.Columns.Add("SoLuongThucNhap", typeof(int));
            lines.Columns.Add("DonGia", typeof(decimal));
            lines.Columns.Add("ThanhTien", typeof(decimal), "SoLuongThucNhap * DonGia");
            Ui.Try(LoadData);
        }

        void LoadData()
        {
            DataRow head = null;
            DataTable details = null;
            if (id > 0)
            {
                var ds = bll.LayChiTiet(id);
                head = ds.Tables[0].Rows[0];
                details = ds.Tables[1];
                foreach (DataRow r in details.Rows)
                    lines.Rows.Add(r["MaSanPham"], r["TenSanPham"], r["SoLuongTheoChungTu"], r["SoLuongThucNhap"], r["DonGia"]);
            }
            editable = Session.VaiTro == "NhanVienKho" && (head == null ||
                ((string)head["MaNguoiLap"] == Session.Ma && ((string)head["TrangThai"] == "Nháp" || (string)head["TrangThai"] == "Từ chối")));

            var top = Ui.Bar();
            Ui.Add(top, "Ngày nhập", date);
            Ui.Add(top, "Nhà cung cấp", supplier);
            Ui.Add(top, "Số chứng từ", number);
            Ui.Add(top, "Ghi chú", note);
            var add = Ui.Bar();
            Ui.Add(add, "Sản phẩm", product);
            Ui.Add(add, "SL chứng từ", qtyDoc);
            Ui.Add(add, "SL thực nhập", qty);
            Ui.Add(add, "Đơn giá", price);
            Ui.Button(add, "Thêm / Cập nhật dòng", AddLine);
            Ui.Button(add, "Xóa dòng", () => { if (grid.CurrentRow != null) lines.Rows.Remove(((DataRowView)grid.CurrentRow.DataBoundItem).Row); ShowTotal(head); });
            var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
            Ui.Button(bottom, "Đóng", Close);
            if (editable) Ui.Button(bottom, "Lưu phiếu", Save);

            if (id > 0) Ui.Button(bottom, "In phiếu", PrintSlip);
            // Lam noi dong lech so luong chung tu / thuc nhap
            grid.RowPrePaint += (s, e) =>
            {
                var row = grid.Rows[e.RowIndex];
                var r = ((DataRowView)row.DataBoundItem).Row;
                row.DefaultCellStyle.BackColor = (int)r["SoLuongTheoChungTu"] != (int)r["SoLuongThucNhap"] ? Color.Khaki : Color.White;
            };

            Controls.Add(grid);
            if (editable) Controls.Add(add);
            Controls.Add(top);
            Controls.Add(info);
            Controls.Add(bottom);

            // Phieu chi xem: lay ca NCC da ngung giao dich
            Ui.Fill(supplier, editable ? new NhaCungCapBLL().DangGiaoDich() : new NhaCungCapBLL().DanhSach(null), "MaNCC", "TenNCC");
            Ui.Fill(product, new SanPhamBLL().DangKinhDoanh(), "MaSanPham", "TenSanPham");
            grid.DataSource = lines;
            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = ((DataRowView)grid.Rows[e.RowIndex].DataBoundItem).Row;
                product.SelectedValue = r["MaSanPham"];
                qtyDoc.Value = (int)r["SoLuongTheoChungTu"];
                qty.Value = (int)r["SoLuongThucNhap"];
                price.Value = (decimal)r["DonGia"];
            };
            if (head != null)
            {
                Text += " " + head["MaPhieuHienThi"];
                date.Value = (DateTime)head["NgayNhap"];
                supplier.SelectedValue = head["MaNCC"];
                number.Text = Convert.ToString(head["SoChungTu"]);
                note.Text = Convert.ToString(head["GhiChu"]);
            }
            date.Enabled = supplier.Enabled = editable;
            number.ReadOnly = note.ReadOnly = !editable;
            ShowTotal(head);
        }

        // In du lieu da luu trong database
        void PrintSlip()
        {
            var ds = bll.LayChiTiet(id);
            var h = ds.Tables[0].Rows[0];
            Printer.Print("PHIẾU NHẬP KHO " + h["MaPhieuHienThi"],
                new[] {
                    "Đơn vị: Đại lý văn phòng phẩm - Kho Hà Nội",
                    "Ngày nhập: " + ((DateTime)h["NgayNhap"]).ToString("dd/MM/yyyy") + "     Số chứng từ: " + h["SoChungTu"],
                    "Nhà cung cấp: " + h["TenNCC"],
                    "Địa chỉ: " + h["DiaChiNCC"] + "     Điện thoại: " + h["DienThoaiNCC"],
                    "Trạng thái: " + h["TrangThai"] + "     Ghi chú: " + h["GhiChu"]
                },
                ds.Tables[1],
                new[] { "STT", "MaSanPham", "TenSanPham", "DonViTinh", "SoLuongTheoChungTu", "SoLuongThucNhap", "DonGia", "ThanhTien" },
                new[] {
                    "Tổng tiền: " + Convert.ToDecimal(h["TongTien"]).ToString("N0") + " đ", "",
                    "Người lập phiếu            Người giao hàng            Thủ kho            Người xác nhận",
                    "", "", "Người lập: " + h["TenNguoiLap"] + "          Người xác nhận: " + h["TenNguoiXacNhan"]
                });
        }

        void ShowTotal(DataRow head)
        {
            var total = lines.Compute("SUM(ThanhTien)", "");
            info.Text = "Tổng tiền: " + (total == DBNull.Value ? "0" : ((decimal)total).ToString("N0")) + " đ";
            if (head != null)
                info.Text += "   |   " + head["TrangThai"] + "   |   Người lập: " + head["TenNguoiLap"]
                    + "\nNgười xử lý: " + head["TenNguoiXacNhan"] + "   " + head["LyDoTuChoi"];
        }

        void AddLine()
        {
            if (product.SelectedValue == null) throw new Exception("Chọn sản phẩm.");
            string ma = (string)product.SelectedValue;
            bll.KiemTraDong(new ChiTietPhieuNhapDTO { MaSanPham = ma, SoLuongTheoChungTu = (int)qtyDoc.Value,
                SoLuongThucNhap = (int)qty.Value, DonGia = price.Value });
            var found = lines.Select("MaSanPham = '" + ma.Replace("'", "''") + "'");
            var r = found.Length > 0 ? found[0] : lines.NewRow();
            r["MaSanPham"] = ma;
            r["TenSanPham"] = product.Text;
            r["SoLuongTheoChungTu"] = (int)qtyDoc.Value;
            r["SoLuongThucNhap"] = (int)qty.Value;
            r["DonGia"] = price.Value;
            if (found.Length == 0) lines.Rows.Add(r);
            ShowTotal(null);
        }

        // Gom du lieu thanh DTO roi chuyen cho BLL
        void Save()
        {
            var p = new PhieuNhapDTO { MaPhieuNhap = id, NgayNhap = date.Value.Date, MaNCC = supplier.SelectedValue as string,
                SoChungTu = number.Text.Trim(), MaNguoiLap = Session.Ma, GhiChu = note.Text.Trim() };
            foreach (DataRow r in lines.Rows)
                p.ChiTiet.Add(new ChiTietPhieuNhapDTO { MaSanPham = (string)r["MaSanPham"], SoLuongTheoChungTu = (int)r["SoLuongTheoChungTu"],
                    SoLuongThucNhap = (int)r["SoLuongThucNhap"], DonGia = (decimal)r["DonGia"] });
            id = bll.Luu(p);
            MessageBox.Show("Đã lưu phiếu.");
            Close();
        }
    }
}
