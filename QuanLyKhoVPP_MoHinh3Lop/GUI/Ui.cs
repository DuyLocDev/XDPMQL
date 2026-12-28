using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Packaging;
using System.Globalization;
using System.Security;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    static class Ui
    {
        static readonly Dictionary<string, string> Headers = new Dictionary<string, string>
        {
            {"MaDanhMuc","Mã nhóm"},{"TenDanhMuc","Nhóm hàng"},{"MoTa","Mô tả"},{"TrangThai","Trạng thái"},
            {"MaNCC","Mã NCC"},{"TenNCC","Nhà cung cấp"},{"DiaChi","Địa chỉ"},{"SoDienThoai","Điện thoại"},
            {"NguoiLienHe","Người liên hệ"},{"MaSanPham","Mã SP"},{"TenSanPham","Tên sản phẩm"},{"DonViTinh","ĐVT"},
            {"SoLuongTon","Tồn kho"},{"MaNguoiDung","Mã ND"},{"TenDangNhap","Tên đăng nhập"},{"HoTen","Họ tên"},
            {"VaiTro","Vai trò"},{"MaPhieuHienThi","Số phiếu"},{"NgayNhap","Ngày nhập"},{"SoChungTu","Số chứng từ"},
            {"TenNguoiLap","Người lập"},{"TenNguoiXacNhan","Người xử lý"},{"NgayXacNhan","Ngày xử lý"},
            {"LyDoTuChoi","Lý do từ chối"},{"GhiChu","Ghi chú"},{"TongTien","Tổng tiền"},
            {"SoLuongTheoChungTu","SL chứng từ"},{"SoLuongThucNhap","SL thực nhập"},{"ChenhLechSoLuong","Chênh lệch"},
            {"DonGia","Đơn giá"},{"ThanhTien","Thành tiền"},{"TongSoLuongNhap","Tổng SL nhập"},
            {"TongGiaTriNhap","Tổng giá trị"},{"SoPhieuDaXacNhan","Số phiếu"},{"ThangNam","Tháng"},{"STT","STT"},{"Nam","Năm"},{"Thang","Tháng số"},{"MaPhieuNhap","Mã phiếu"}
        };

        public static string Header(string column)
        {
            string h;
            return Headers.TryGetValue(column, out h) ? h : column;
        }

        public static DataGridView Grid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, BackgroundColor = Color.White
            };
            g.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn c in g.Columns)
                {
                    string h;
                    if (Headers.TryGetValue(c.DataPropertyName, out h)) c.HeaderText = h;
                    if (new[] { "DonGia", "ThanhTien", "TongTien", "TongGiaTriNhap" }.Contains(c.DataPropertyName))
                        c.DefaultCellStyle.Format = "N0";
                }
            };
            return g;
        }

        public static FlowLayoutPanel Bar()
        {
            return new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
        }

        public static Button Button(Control parent, string text, Action click)
        {
            var b = new Button { Text = text, AutoSize = true, Height = 28 };
            b.Click += (s, e) => Try(click);
            parent.Controls.Add(b);
            return b;
        }

        public static T Add<T>(Control bar, string label, T c) where T : Control
        {
            bar.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(6, 8, 0, 0) });
            bar.Controls.Add(c);
            return c;
        }

        public static DateTimePicker Date(DateTime value)
        {
            return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 110, Value = value };
        }

        // Nap du lieu vao combobox; all != null thi them dong "tat ca" (gia tri NULL)
        public static void Fill(ComboBox c, DataTable t, string value, string text, string all = null)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            if (all != null)
            {
                var r = t.NewRow();
                r[value] = DBNull.Value;
                r[text] = all;
                t.Rows.InsertAt(r, 0);
            }
            c.DisplayMember = text;
            c.ValueMember = value;
            c.BindingContext = new BindingContext();
            c.DataSource = t;
        }

        public static void Try(Action a)
        {
            try { a(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        public static bool Confirm(string msg)
        {
            return MessageBox.Show(msg, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void ExportExcel(DataGridView g)
        {
            using (var d = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "BaoCaoNhapKho.xlsx" })
            {
                if (d.ShowDialog() != DialogResult.OK) return;
                var cols = g.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
                var rows = new StringBuilder();
                Action<IEnumerable<object>> row = values =>
                {
                    rows.Append("<row>");
                    foreach (var v in values)
                        if (v is int || v is long || v is decimal)
                            rows.Append("<c><v>" + Convert.ToString(v, CultureInfo.InvariantCulture) + "</v></c>");
                        else
                        {
                            var text = v is DateTime ? ((DateTime)v).ToString("dd/MM/yyyy") : Convert.ToString(v);
                            rows.Append("<c t=\"inlineStr\"><is><t>" + SecurityElement.Escape(text) + "</t></is></c>");
                        }
                    rows.Append("</row>");
                };
                row(cols.Select(c => (object)c.HeaderText));
                foreach (DataGridViewRow r in g.Rows) row(cols.Select(c => r.Cells[c.Index].Value));

                const string main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                const string rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
                const string type = "application/vnd.openxmlformats-officedocument.spreadsheetml.";
                using (var zip = Package.Open(d.FileName, FileMode.Create))
                {
                    var book = Part(zip, "/xl/workbook.xml", type + "sheet.main+xml",
                        "<workbook xmlns=\"" + main + "\" xmlns:r=\"" + rel + "\"><sheets><sheet name=\"BaoCao\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                    Part(zip, "/xl/worksheets/sheet1.xml", type + "worksheet+xml",
                        "<worksheet xmlns=\"" + main + "\"><sheetData>" + rows + "</sheetData></worksheet>");
                    zip.CreateRelationship(book.Uri, TargetMode.Internal, rel + "/officeDocument");
                    book.CreateRelationship(new Uri("worksheets/sheet1.xml", UriKind.Relative), TargetMode.Internal, rel + "/worksheet", "rId1");
                }
                MessageBox.Show("Đã xuất file Excel.");
            }
        }

        static PackagePart Part(Package zip, string path, string contentType, string xml)
        {
            var part = zip.CreatePart(new Uri(path, UriKind.Relative), contentType);
            using (var w = new StreamWriter(part.GetStream(), new UTF8Encoding(false))) w.Write(xml);
            return part;
        }
    }
}
