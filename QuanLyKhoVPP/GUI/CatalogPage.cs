using QuanLyKhoVPP.BLL;
using QuanLyKhoVPP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    class Field
    {
        public string Name, Label;
        public Control Input;
        public bool OnAdd = true, OnEdit = true, IsKey;
    }

    // Man hinh danh muc dung chung: luoi + o nhap + Them/Sua/Xoa
    class CatalogPage : UserControl
    {
        readonly List<Field> fields = new List<Field>();
        readonly DataGridView grid = Ui.Grid();
        readonly TextBox search = new TextBox { Width = 220 };
        readonly FlowLayoutPanel editor = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 290, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        Func<string, DataTable> load;
        Action<Dictionary<string, object>, bool> store;
        Action<string> remove;

        CatalogPage() { Dock = DockStyle.Fill; }

        Field Add(string name, string label, Control input, bool onAdd = true, bool onEdit = true)
        {
            var f = new Field { Name = name, Label = label, Input = input, OnAdd = onAdd, OnEdit = onEdit, IsKey = fields.Count == 0 };
            input.Width = 260;
            editor.Controls.Add(new Label { Text = label, AutoSize = true });
            editor.Controls.Add(input);
            fields.Add(f);
            return f;
        }

        static TextBox Box(int max) { return new TextBox { MaxLength = max }; }
        static CheckBox Active() { return new CheckBox { Text = "Đang hoạt động", Checked = true }; }

        void Build(bool canEdit)
        {
            var bar = Ui.Bar();
            Ui.Add(bar, "Tìm:", search);
            Ui.Button(bar, "Tìm kiếm", Reload);
            Controls.Add(grid);
            if (canEdit)
            {
                var buttons = new FlowLayoutPanel { AutoSize = true };
                Ui.Button(buttons, "Làm mới", Clear);
                Ui.Button(buttons, "Thêm", () => Save(true));
                Ui.Button(buttons, "Sửa", () => Save(false));
                if (remove != null) Ui.Button(buttons, "Xóa", Delete);
                editor.Controls.Add(buttons);
                Controls.Add(editor);
            }
            Controls.Add(bar);
            grid.CellClick += (s, e) => { if (e.RowIndex >= 0) Ui.Try(() => Show(((DataRowView)grid.Rows[e.RowIndex].DataBoundItem).Row)); };
            VisibleChanged += (s, e) => { if (Visible) Ui.Try(Reload); };
        }

        void Reload() { grid.DataSource = load(search.Text); }

        void Show(DataRow r)
        {
            foreach (var f in fields)
            {
                if (!r.Table.Columns.Contains(f.Name)) continue;
                if (f.Input is CheckBox) ((CheckBox)f.Input).Checked = (bool)r[f.Name];
                else if (f.Input is ComboBox && ((ComboBox)f.Input).DataSource != null) ((ComboBox)f.Input).SelectedValue = r[f.Name];
                else f.Input.Text = Convert.ToString(r[f.Name]);
                if (f.IsKey || !f.OnEdit) f.Input.Enabled = false;
            }
        }

        void Clear()
        {
            foreach (var f in fields)
            {
                f.Input.Enabled = true;
                if (f.Input is CheckBox) ((CheckBox)f.Input).Checked = true;
                else if (f.Input is TextBox || f.Input is NumericUpDown) f.Input.Text = f.Input is TextBox ? "" : "0";
            }
            grid.ClearSelection();
        }

        object Value(Field f)
        {
            if (f.Input is CheckBox) return ((CheckBox)f.Input).Checked;
            if (f.Input is NumericUpDown) return (int)((NumericUpDown)f.Input).Value;
            var combo = f.Input as ComboBox;
            if (combo != null) return combo.DataSource != null ? combo.SelectedValue : combo.Text;
            var s = f.Input.Text.Trim();
            if (f.Name == "MatKhau") return f.Input.Text;
            return s == "" ? null : s;
        }

        // Lay du lieu tren form, viec kiem tra do BLL dam nhan
        void Save(bool isNew)
        {
            store(fields.ToDictionary(f => f.Name, f => Value(f)), isNew);
            Reload();
            Clear();
        }

        void Delete()
        {
            var key = fields[0];
            if (key.Input.Enabled) throw new Exception("Hãy chọn một dòng trên lưới.");
            if (!Ui.Confirm("Xóa " + key.Input.Text + "? (Nếu đã phát sinh dữ liệu sẽ chuyển sang ngừng hoạt động)")) return;
            remove(key.Input.Text);
            Reload();
            Clear();
        }

        static string S(Dictionary<string, object> v, string key) { return v[key] as string; }

        public static CatalogPage DanhMuc(bool canEdit)
        {
            var bll = new DanhMucBLL();
            var p = new CatalogPage { load = bll.DanhSach, remove = bll.Xoa };
            p.store = (v, isNew) => bll.Luu(new DanhMucDTO {
                MaDanhMuc = S(v, "MaDanhMuc"), TenDanhMuc = S(v, "TenDanhMuc"), MoTa = S(v, "MoTa"), TrangThai = (bool)v["TrangThai"] }, isNew);
            p.Add("MaDanhMuc", "Mã nhóm", Box(20));
            p.Add("TenDanhMuc", "Tên nhóm", Box(100));
            p.Add("MoTa", "Mô tả", Box(255));
            p.Add("TrangThai", "Trạng thái", Active(), false);
            p.Build(canEdit);
            return p;
        }

        public static CatalogPage NhaCungCap(bool canEdit)
        {
            var bll = new NhaCungCapBLL();
            var p = new CatalogPage { load = bll.DanhSach, remove = bll.Xoa };
            p.store = (v, isNew) => bll.Luu(new NhaCungCapDTO {
                MaNCC = S(v, "MaNCC"), TenNCC = S(v, "TenNCC"), DiaChi = S(v, "DiaChi"), SoDienThoai = S(v, "SoDienThoai"),
                Email = S(v, "Email"), NguoiLienHe = S(v, "NguoiLienHe"), TrangThai = (bool)v["TrangThai"] }, isNew);
            p.Add("MaNCC", "Mã NCC", Box(20));
            p.Add("TenNCC", "Tên NCC", Box(150));
            p.Add("DiaChi", "Địa chỉ", Box(255));
            p.Add("SoDienThoai", "Điện thoại", Box(15));
            p.Add("Email", "Email", Box(100));
            p.Add("NguoiLienHe", "Người liên hệ", Box(100));
            p.Add("TrangThai", "Trạng thái", Active(), false);
            p.Build(canEdit);
            return p;
        }

        public static CatalogPage SanPham(bool canEdit)
        {
            var bll = new SanPhamBLL();
            var p = new CatalogPage { load = bll.DanhSach, remove = bll.Xoa };
            p.store = (v, isNew) => bll.Luu(new SanPhamDTO {
                MaSanPham = S(v, "MaSanPham"), TenSanPham = S(v, "TenSanPham"), MaDanhMuc = S(v, "MaDanhMuc"),
                DonViTinh = S(v, "DonViTinh"), SoLuongTon = (int)v["SoLuongTon"], TrangThai = (bool)v["TrangThai"] }, isNew);
            p.Add("MaSanPham", "Mã sản phẩm", Box(20));
            p.Add("TenSanPham", "Tên sản phẩm", Box(150));
            var group = new ComboBox();
            p.Add("MaDanhMuc", "Nhóm hàng", group);
            p.Add("DonViTinh", "Đơn vị tính", Box(30));
            p.Add("SoLuongTon", "Tồn đầu kỳ (chỉ khi thêm)", new NumericUpDown { Maximum = 1000000 }, true, false);
            p.Add("TrangThai", "Trạng thái", Active(), false);
            p.Build(canEdit);
            p.VisibleChanged += (s, e) =>
            {
                if (p.Visible) Ui.Try(() => Ui.Fill(group, new DanhMucBLL().DanhSach(null), "MaDanhMuc", "TenDanhMuc"));
            };
            return p;
        }

        public static CatalogPage NguoiDung()
        {
            var bll = new NguoiDungBLL();
            var p = new CatalogPage { load = bll.DanhSach };
            p.store = (v, isNew) => bll.Luu(new NguoiDungDTO {
                MaNguoiDung = S(v, "MaNguoiDung"), TenDangNhap = S(v, "TenDangNhap"), HoTen = S(v, "HoTen"),
                VaiTro = S(v, "VaiTro"), MatKhau = S(v, "MatKhau"), TrangThai = (bool)v["TrangThai"] }, isNew);
            p.Add("MaNguoiDung", "Mã người dùng", Box(20));
            p.Add("TenDangNhap", "Tên đăng nhập", Box(50), true, false);
            p.Add("HoTen", "Họ tên", Box(100));
            var role = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            role.Items.AddRange(new object[] { "NhanVienKho", "QuanLyKho", "QuanTriVien" });
            role.SelectedIndex = 0;
            p.Add("VaiTro", "Vai trò", role);
            p.Add("MatKhau", "Mật khẩu (để trống nếu không đổi)", new TextBox { UseSystemPasswordChar = true });
            p.Add("TrangThai", "Trạng thái", Active(), false);
            p.Build(true);
            return p;
        }
    }
}
